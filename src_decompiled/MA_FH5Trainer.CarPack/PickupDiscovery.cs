using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using MA_FH5Trainer.Diagnostics;

namespace MA_FH5Trainer.CarPack;

internal static class PickupDiscovery
{
	public static PickupScanResult Scan(ReadOnlyGameMemory memory, IEnumerable<(ulong Address, int Size)> regions, Action<ulong> publish, CancellationToken token, Func<bool>? continueScan = null)
	{
		ReadOnlyGameMemory memory2 = memory;
		CarPackReader reader = new CarPackReader(memory2);
		return ScanCore(memory2.Read, reader.NamedPickup, (ulong a) => reader.ReadCrate(a) != null, regions, publish, token, continueScan, delegate(string reason, int requested, int returned)
		{
			GameDiagnostics.Count(memory2.Pid, "scan", reason, (reason != "candidate_header" && GameDiagnostics.NeedsSample(memory2.Pid, "scan", reason)) ? new { requested, returned } : null);
		}, 0uL);
	}

	public static PickupScanResult ScanRegions(Func<ulong, int, byte[]> read, Func<ulong, bool> named, Func<ulong, bool> valid, IEnumerable<(ulong Address, int Size)> regions, Action<ulong> publish, CancellationToken token, Func<bool>? continueScan = null)
	{
		return ScanCore(read, named, valid, regions, publish, token, continueScan, null, 0uL);
	}

	public static PickupScanResult ScanWindow(Func<ulong, int, byte[]> read, Func<ulong, bool> named, Func<ulong, bool> valid, IEnumerable<(ulong Address, int Size)> regions, Action<ulong> publish, CancellationToken token, Func<bool>? continueScan, ulong resumeAddress, long byteBudget)
	{
		return ScanCore(read, named, valid, regions, publish, token, continueScan, null, resumeAddress, byteBudget);
	}

	public static PickupScanResult ScanReadableWindow(ReadOnlyGameMemory memory, Action<ulong> publish, CancellationToken token, Func<bool> continueScan, ulong resumeAddress, long byteBudget)
	{
		ReadOnlyGameMemory memory2 = memory;
		CarPackReader reader = new CarPackReader(memory2);
		return ScanCore(memory2.Read, reader.NamedPickup, (ulong a) => reader.ReadCrate(a) != null, memory2.ReadablePrivateSpans(token), publish, token, continueScan, delegate(string reason, int requested, int returned)
		{
			GameDiagnostics.Count(memory2.Pid, "scan.readable", reason, (reason != "candidate_header" && GameDiagnostics.NeedsSample(memory2.Pid, "scan.readable", reason)) ? new { requested, returned } : null);
		}, resumeAddress, byteBudget);
	}

	private static PickupScanResult ScanCore(Func<ulong, int, byte[]> read, Func<ulong, bool> named, Func<ulong, bool> valid, IEnumerable<(ulong Address, int Size)> regions, Action<ulong> publish, CancellationToken token, Func<bool>? continueScan, Action<string, int, int>? diagnose, ulong resumeAddress = 0uL, long byteBudget = long.MaxValue)
	{
		Func<ulong, int, byte[]> read2 = read;
		Func<ulong, bool> valid2 = valid;
		HashSet<ulong> found = new HashSet<ulong>();
		HashSet<ulong> decoded = new HashSet<ulong>();
		int reads = 0;
		int failures = 0;
		int partial = 0;
		int headers = 0;
		long returned = 0L;
		long requested = 0L;
		long num = 0L;
		ulong next = resumeAddress;
		checked
		{
			foreach (var region in regions)
			{
				token.ThrowIfCancellationRequested();
				ulong num2 = region.Address + (ulong)region.Size;
				ulong num3 = 0uL;
				ulong num4 = Math.Max(region.Address, resumeAddress);
				while (num4 < num2)
				{
					next = num4;
					if (num >= byteBudget)
					{
						return Finish(complete: false);
					}
					if (continueScan != null && !continueScan())
					{
						return Finish(complete: false);
					}
					token.ThrowIfCancellationRequested();
					int num5 = (int)Math.Min((ulong)Math.Min(2097152L, byteBudget - num), num2 - num4);
					if (num4 < num3)
					{
						num5 = Math.Min(num5, 4096);
					}
					byte[] array = Read(num4, num5 + 512);
					if (array.Length == 0)
					{
						array = Read(num4, num5);
					}
					if (array.Length < num5 && num5 > 4096)
					{
						num3 = num4 + (ulong)num5;
						if (array.Length == 0)
						{
							int num6 = Math.Min(num5, 4096);
							array = Read(num4, num6 + 512);
							if (array.Length == 0)
							{
								array = Read(num4, num6);
							}
						}
					}
					diagnose?.Invoke((array.Length == 0) ? "span.unreadable" : "span.read", num5, array.Length);
					foreach (ulong item in CarPackReader.PickupCandidates(array, num4))
					{
						if (item >= num4 + (ulong)num5)
						{
							break;
						}
						token.ThrowIfCancellationRequested();
						headers++;
						diagnose?.Invoke("candidate_header", 0, 0);
						if (named(item))
						{
							found.Add(item);
							publish(item);
							if (token.IsCancellationRequested)
							{
								return Finish(complete: false);
							}
							if (valid2(item))
							{
								decoded.Add(item);
							}
						}
						else
						{
							diagnose?.Invoke("candidate_name_mismatch", 0, 0);
						}
					}
					int num7 = Math.Min(num5, (array.Length >= num5) ? num5 : Math.Max(4096, array.Length & -4096));
					num4 += (ulong)num7;
					num += num7;
					next = num4;
				}
			}
			return Finish(complete: true);
		}
		PickupScanResult Finish(bool complete)
		{
			return new PickupScanResult(complete, found.Count, complete ? decoded.Count(valid2) : decoded.Count)
			{
				ResumeAddress = next,
				BytesRead = returned,
				BytesRequested = requested,
				ReadCalls = reads,
				ReadFailures = failures,
				PartialReads = partial,
				CandidateHeaders = headers
			};
		}
		byte[] Read(ulong at, int size)
		{
			checked
			{
				reads++;
				requested += size;
				byte[] array2 = read2(at, size);
				returned += array2.Length;
				if (array2.Length == 0)
				{
					failures++;
				}
				else if (array2.Length < size)
				{
					partial++;
				}
				return array2;
			}
		}
	}

	public static IEnumerable<(ulong Address, int Size)> Nearby(IEnumerable<ulong> seeds)
	{
		HashSet<ulong> visited = new HashSet<ulong>();
		checked
		{
			foreach (ulong start in (from a in seeds
				where a >= 65536 && a < 140737488355327L
				select Math.Max(65536uL, (a & 0xFFFFFFFFFFFF0000uL) - 65536)).Distinct())
			{
				for (ulong page = start; page < start + 196608 && page < 140737488351232L; page += 4096)
				{
					if (visited.Add(page))
					{
						yield return (Address: page, Size: 4608);
					}
				}
			}
		}
	}
}
