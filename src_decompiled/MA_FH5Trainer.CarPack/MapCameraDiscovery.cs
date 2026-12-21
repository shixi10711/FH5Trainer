using System;
using System.Collections.Generic;
using System.Threading;
using MA_FH5Trainer.Diagnostics;

namespace MA_FH5Trainer.CarPack;

internal static class MapCameraDiscovery
{
	public static bool Scan(ReadOnlyGameMemory memory, IEnumerable<(ulong Address, int Size)> regions, double aspect, Action<ulong> publish, CancellationToken token, Func<bool>? continueScan = null)
	{
		ReadOnlyGameMemory memory2 = memory;
		checked
		{
			foreach (var region in regions)
			{
				token.ThrowIfCancellationRequested();
				ulong num = region.Address + (ulong)region.Size;
				var (num2, _) = region;
				int num5;
				for (; num2 < num; num2 += (ulong)num5)
				{
					if (continueScan != null && !continueScan())
					{
						return false;
					}
					token.ThrowIfCancellationRequested();
					int num3 = (int)Math.Min(2097152uL, num - num2);
					byte[] array = memory2.Read(num2, num3 + 96);
					if (array.Length == 0)
					{
						array = memory2.Read(num2, num3);
					}
					if (array.Length == 0 && num3 > 4096)
					{
						int num4 = Math.Min(num3, 4096);
						array = memory2.Read(num2, num4 + 96);
						if (array.Length == 0)
						{
							array = memory2.Read(num2, num4);
						}
					}
					num5 = ((array.Length >= num3) ? num3 : Math.Max(4096, array.Length & -4096));
					GameDiagnostics.Count(memory2.Pid, "map.scan", (array.Length == 0) ? "read.unavailable" : ((array.Length < num3) ? "read.partial" : "read.complete"));
					foreach (ulong item in CarPackReader.CameraCandidates(array, num2, aspect, GameDiagnostics.Enabled ? ((Action<string, object>)delegate(string reason, object? example)
					{
						GameDiagnostics.Count(memory2.Pid, "map.camera", reason, GameDiagnostics.NeedsSample(memory2.Pid, "map.camera", reason) ? example : null);
					}) : null))
					{
						if (item >= num2 + (ulong)num5)
						{
							break;
						}
						token.ThrowIfCancellationRequested();
						publish(item);
						if (token.IsCancellationRequested)
						{
							return false;
						}
					}
				}
			}
			return true;
		}
	}
}
