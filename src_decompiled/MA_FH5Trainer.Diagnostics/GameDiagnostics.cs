using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace MA_FH5Trainer.Diagnostics;

internal static class GameDiagnostics
{
	private sealed class Bucket
	{
		public long Count;

		public object? Sample;
	}

	private static readonly ConcurrentDictionary<(int Pid, string Stage, string Reason), Bucket> Buckets = new ConcurrentDictionary<(int, string, string), Bucket>();

	private static Action<string, object>? _sink;

	public static bool Enabled => Volatile.Read(ref _sink) != null;

	public static void Configure(Action<string, object>? sink)
	{
		Buckets.Clear();
		Volatile.Write(ref _sink, sink);
	}

	public static void Publish(string stage, object data)
	{
		try
		{
			Volatile.Read(ref _sink)?.Invoke(stage, data);
		}
		catch (Exception)
		{
		}
	}

	public static bool NeedsSample(int pid, string stage, string reason)
	{
		if (Enabled)
		{
			if (Buckets.TryGetValue((pid, stage, reason), out Bucket value))
			{
				return Volatile.Read(ref value.Sample) == null;
			}
			return true;
		}
		return false;
	}

	public static void Count(int pid, string stage, string reason, object? sample = null)
	{
		if (!Enabled)
		{
			return;
		}
		(int, string, string) key = (pid, stage, reason);
		if (Buckets.Count < 128 || Buckets.ContainsKey(key))
		{
			Bucket orAdd = Buckets.GetOrAdd(key, ((int Pid, string Stage, string Reason) _) => new Bucket());
			Interlocked.Increment(ref orAdd.Count);
			if (sample != null)
			{
				Interlocked.CompareExchange(ref orAdd.Sample, sample, null);
			}
		}
	}

	public static void Flush(int pid)
	{
		if (!Enabled)
		{
			return;
		}
		List<object> list = new List<object>();
		foreach (var (tuple2, bucket2) in Buckets)
		{
			if (tuple2.Item1 == pid)
			{
				long num = Interlocked.Exchange(ref bucket2.Count, 0L);
				object example = Interlocked.Exchange(ref bucket2.Sample, null);
				if (num > 0)
				{
					list.Add(new
					{
						stage = tuple2.Item2,
						reason = tuple2.Item3,
						count = num,
						example = example
					});
				}
			}
		}
		if (list.Count > 0)
		{
			Publish("game.counters", new
			{
				pid = pid,
				interval = "since_previous_flush",
				counters = list
			});
		}
	}
}
