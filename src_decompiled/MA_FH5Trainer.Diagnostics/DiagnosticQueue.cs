using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace MA_FH5Trainer.Diagnostics;

public sealed class DiagnosticQueue
{
	private readonly Channel<(string Stage, object Detail)> _channel;

	private readonly Action<string, object> _sink;

	private readonly Task _worker;

	private long _dropped;

	public DiagnosticQueue(Action<string, object> sink, int capacity = 256)
	{
		_sink = sink;
		_channel = Channel.CreateBounded<(string, object)>(new BoundedChannelOptions(Math.Clamp(capacity, 1, 4096))
		{
			SingleReader = true,
			FullMode = BoundedChannelFullMode.Wait
		});
		_worker = Task.Run(async delegate
		{
			await foreach ((string, object) item in _channel.Reader.ReadAllAsync())
			{
				long num = Interlocked.Exchange(ref _dropped, 0L);
				if (num > 0)
				{
					Write("diagnostics.dropped", new
					{
						count = num,
						reason = "bounded_queue_full"
					});
				}
				Write(item.Item1, item.Item2);
			}
			long num2 = Interlocked.Exchange(ref _dropped, 0L);
			if (num2 > 0)
			{
				Write("diagnostics.dropped", new
				{
					count = num2,
					reason = "bounded_queue_full"
				});
			}
		});
	}

	public void Record(string stage, object detail)
	{
		if (!_channel.Writer.TryWrite((stage, detail)))
		{
			Interlocked.Increment(ref _dropped);
		}
	}

	private void Write(string stage, object detail)
	{
		try
		{
			_sink(stage, detail);
		}
		catch (Exception)
		{
		}
	}

	public bool Complete(int milliseconds = 1000)
	{
		_channel.Writer.TryComplete();
		try
		{
			return _worker.Wait(Math.Clamp(milliseconds, 0, 5000));
		}
		catch (Exception)
		{
			return false;
		}
	}
}
