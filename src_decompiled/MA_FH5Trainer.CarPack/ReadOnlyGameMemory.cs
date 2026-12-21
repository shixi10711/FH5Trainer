using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using MA_FH5Trainer.Diagnostics;
using Microsoft.Win32.SafeHandles;

namespace MA_FH5Trainer.CarPack;

internal sealed class ReadOnlyGameMemory : IDisposable
{
	private struct MemoryInfo
	{
		public nuint BaseAddress;

		public nuint AllocationBase;

		public uint AllocationProtect;

		public ushort PartitionId;

		public nuint RegionSize;

		public uint State;

		public uint Protect;

		public uint Type;
	}

	private readonly SafeProcessHandle _handle;

	private readonly Lazy<ulong> _mainImage;

	public int Pid { get; }

	internal SafeProcessHandle Handle => _handle;

	public bool Alive
	{
		get
		{
			if (!_handle.IsClosed && GetExitCodeProcess(_handle, out var code))
			{
				return code == 259;
			}
			return false;
		}
	}

	public bool IsMainImage(ulong image)
	{
		if (image != 0L && Alive)
		{
			return image == _mainImage.Value;
		}
		return false;
	}

	public ReadOnlyGameMemory(int pid)
	{
		Pid = pid;
		_handle = OpenProcess(1040u, inherit: false, pid);
		if (_handle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		_mainImage = new Lazy<ulong>(delegate
		{
			try
			{
				using Process process = Process.GetProcessById(Pid);
				return checked((ulong)(process.MainModule?.BaseAddress ?? 0));
			}
			catch
			{
				return 0uL;
			}
		});
	}

	public byte[] Read(ulong address, int size)
	{
		if (_handle.IsClosed || address < 65536 || address >= 140737488355327L || size <= 0 || size > 8388608)
		{
			return Array.Empty<byte>();
		}
		byte[] array = new byte[size];
		checked
		{
			nuint read;
			bool num = ReadProcessMemory(_handle, (nuint)address, array, (nuint)size, out read);
			int nativeError = ((!num) ? Marshal.GetLastWin32Error() : 0);
			if (!num || read < (nuint)size)
			{
				string reason = ((read == 0) ? "unavailable" : "partial");
				GameDiagnostics.Count(Pid, "memory.read", reason, GameDiagnostics.NeedsSample(Pid, "memory.read", reason) ? new
				{
					address = $"0x{address:X}",
					requested = size,
					returned = unchecked((ulong)read),
					nativeError = nativeError,
					readOnly = true
				} : null);
			}
			if (read == 0)
			{
				return Array.Empty<byte>();
			}
			if (read < (nuint)size)
			{
				Array.Resize(ref array, (int)read);
			}
			return array;
		}
	}

	public ulong U64(ulong address)
	{
		byte[] array = Read(address, 8);
		if (array.Length != 8)
		{
			return 0uL;
		}
		return BitConverter.ToUInt64(array);
	}

	internal static bool EligiblePrivate(uint state, uint type, uint protect)
	{
		bool flag = state == 4096 && type == 131072 && (protect & 0x100) == 0;
		if (flag)
		{
			bool flag2;
			switch (protect & 0xFF)
			{
			case 2u:
			case 4u:
			case 8u:
			case 32u:
			case 64u:
			case 128u:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	private List<(ulong Start, ulong End)> ReadableRegions(CancellationToken token)
	{
		List<(ulong, ulong)> list = new List<(ulong, ulong)>();
		ulong num = 65536uL;
		checked
		{
			while (num < 140737488355327L && !token.IsCancellationRequested)
			{
				if (VirtualQueryEx(_handle, (nuint)num, out var info, (nuint)Marshal.SizeOf<MemoryInfo>()) == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					GameDiagnostics.Count(Pid, "memory.regions", "query_end", GameDiagnostics.NeedsSample(Pid, "memory.regions", "query_end") ? new
					{
						address = $"0x{num:X}",
						nativeError = lastWin32Error,
						regions = list.Count
					} : null);
					break;
				}
				ulong num2 = info.BaseAddress;
				ulong num3 = info.RegionSize;
				if (num3 == 0L || num2 + num3 <= num)
				{
					break;
				}
				if (EligiblePrivate(info.State, info.Type, info.Protect))
				{
					list.Add((num2, num2 + num3));
				}
				num = num2 + num3;
			}
			token.ThrowIfCancellationRequested();
			return list;
		}
	}

	public IEnumerable<(ulong Address, int Size)> ReadablePrivateSpans(CancellationToken token)
	{
		List<(ulong, ulong)> list = ReadableRegions(token);
		checked
		{
			GameDiagnostics.Publish("pickup.readable_regions", new
			{
				pid = Pid,
				regions = list.Count,
				bytes = list.Sum<(ulong, ulong)>(((ulong Start, ulong End) r) => (long)(r.End - r.Start)),
				residentOnly = false,
				privateCommittedOnly = true,
				guardPagesExcluded = true
			});
			foreach (var r2 in list)
			{
				var (at, _) = r2;
				int size;
				for (; at < r2.Item2; at += (ulong)size)
				{
					token.ThrowIfCancellationRequested();
					size = (int)Math.Min(33554432uL, r2.Item2 - at);
					yield return (Address: at, Size: size);
				}
			}
		}
	}

	public IEnumerable<(ulong Address, int Size)> ResidentSpans(CancellationToken token)
	{
		List<(ulong Start, ulong End)> regions = ReadableRegions(token);
		byte[] array = Array.Empty<byte>();
		int num = 16777216;
		bool flag = false;
		while (num <= 268435456)
		{
			token.ThrowIfCancellationRequested();
			array = new byte[num];
			if (K32QueryWorkingSet(_handle, array, num))
			{
				flag = true;
				break;
			}
			ulong num2 = ((array.Length >= 8) ? BitConverter.ToUInt64(array) : 0);
			if (Marshal.GetLastWin32Error() != 24 || num2 > 16777215)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			num = checked(Math.Max(num + 1048576, (int)(num2 + 1) * 8 + 1048576));
		}
		if (!flag || array.Length < 8)
		{
			yield break;
		}
		ulong num3 = BitConverter.ToUInt64(array);
		if (num3 > (ulong)(array.Length - 8) / 8)
		{
			yield break;
		}
		int count = (int)num3;
		ulong[] pages = new ulong[count];
		for (int i = 0; i < count; i++)
		{
			pages[i] = BitConverter.ToUInt64(array, 8 + i * 8) & 0xFFFFFFFFFFFFF000uL;
		}
		Array.Sort(pages);
		int index = 0;
		foreach (var region in regions)
		{
			ulong start = region.Start;
			ulong end = region.End;
			while (index < count && pages[index] < start)
			{
				index++;
			}
			ulong runStart = 0uL;
			ulong runEnd = 0uL;
			while (index < count && pages[index] < end)
			{
				if (token.IsCancellationRequested)
				{
					yield break;
				}
				ulong page = pages[index];
				index++;
				if (runEnd != 0 && page == runEnd)
				{
					runEnd = page + 4096;
					if (runEnd - runStart >= 33554432)
					{
						yield return (Address: runStart, Size: (int)(runEnd - runStart));
						runStart = 0uL;
						runEnd = 0uL;
					}
				}
				else if (runEnd == 0 || page > runEnd)
				{
					if (runEnd != 0)
					{
						yield return (Address: runStart, Size: (int)(runEnd - runStart));
					}
					runStart = page;
					runEnd = page + 4096;
				}
			}
			if (runEnd != 0)
			{
				yield return (Address: runStart, Size: (int)(runEnd - runStart));
			}
		}
	}

	public void Dispose()
	{
		_handle.Dispose();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern SafeProcessHandle OpenProcess(uint access, bool inherit, int pid);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool ReadProcessMemory(SafeProcessHandle handle, nuint address, byte[] buffer, nuint count, out nuint read);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nuint VirtualQueryEx(SafeProcessHandle handle, nuint address, out MemoryInfo info, nuint size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool K32QueryWorkingSet(SafeProcessHandle handle, byte[] buffer, int size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetExitCodeProcess(SafeProcessHandle handle, out uint code);
}
