using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class EnvironmentCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private nuint _sunRgbAddress;

	public nuint SunRgbDetourAddress;

	private nuint _timeAddress;

	public nuint TimeDetourAddress;

	private byte[] _timeOriginal = Array.Empty<byte>();

	private readonly SemaphoreSlim _timeInit = new SemaphoreSlim(1, 1);

	private int _timeEpoch;

	public async Task CheatSunRgb()
	{
		_sunRgbAddress = 0u;
		SunRgbDetourAddress = 0u;
		_sunRgbAddress = await CheatsUtilities.SmartAobScan("41 0F ? ? 48 83 C4 ? 41 ? C3 48 8D");
		if (_sunRgbAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[45]
				{
					128, 61, 43, 0, 0, 0, 1, 117, 28, 72,
					131, 236, 16, 243, 15, 127, 20, 36, 15, 16,
					21, 26, 0, 0, 0, 15, 89, 218, 243, 15,
					111, 20, 36, 72, 131, 196, 16, 65, 15, 17,
					30, 72, 131, 196, 32
				};
				SunRgbDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_sunRgbAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Sun rgb", "41 0F ? ? 48 83 C4 ? 41 ? C3 48 8D");
		}
	}

	public async Task CheatTime()
	{
		await _timeInit.WaitAsync();
		checked
		{
			try
			{
				if (TimeDetourAddress != 0)
				{
					return;
				}
				Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
				int pid = mem.MProc.ProcessId;
				int epoch = Volatile.Read(ref _timeEpoch);
				nuint num = await CheatsUtilities.SmartAobScan("F3 0F 10 5B 44 80 7B 5E 00 0F 85 ? ? ? ? F3 0F 11 5B 40 48 8B 55 C0");
				if (!Current())
				{
					return;
				}
				using (ReadOnlyGameMemory reader = new ReadOnlyGameMemory(pid))
				{
					byte[] bytes = ((num == 0) ? Array.Empty<byte>() : reader.Read(num, 24));
					if (bytes.Length != 24 || !bytes.AsSpan(0, 11).SequenceEqual(Convert.FromHexString("F30F105B44807B5E000F85")) || !bytes.AsSpan(15).SequenceEqual(Convert.FromHexString("F30F115B40488B55C0")))
					{
						CheatsUtilities.ShowError("Manual time join", "F3 0F 10 5B 44 80 7B 5E 00 0F 85 ? ? ? ? F3 0F 11 5B 40 48 8B 55 C0");
						return;
					}
					nuint source = num + 5;
					ulong renderer = (ulong)((long)num + 15 + BitConverter.ToInt32(bytes, 11));
					if (!reader.Read(renderer, 8).SequenceEqual(Convert.FromHexString("0F28C3F30F5C4340")))
					{
						CheatsUtilities.ShowError("Manual time renderer", "F3 0F 10 5B 44 80 7B 5E 00 0F 85 ? ? ? ? F3 0F 11 5B 40 48 8B 55 C0");
						return;
					}
					if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
					{
						await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
					}
					if (!Current() || MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
					{
						return;
					}
					nuint num2 = mem.CreateDetour(source, TimeOfDay.BuildHook(renderer), 10, null, 0, 4096u, makeDetour: true, pid);
					if (!Current() || num2 == 0)
					{
						return;
					}
					_timeAddress = source;
					_timeOriginal = bytes[5..15];
					TimeDetourAddress = num2;
					GameDiagnostics.Publish("control.clock.ready", new
					{
						pid = pid,
						source = $"0x{source:X}",
						cave = $"0x{num2:X}",
						commonUpdateJoin = true
					});
				}
				bool Current()
				{
					if (mem.MProc.ProcessId == pid)
					{
						return Volatile.Read(ref _timeEpoch) == epoch;
					}
					return false;
				}
			}
			finally
			{
				_timeInit.Release();
			}
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_sunRgbAddress != 0)
		{
			instance.WriteArrayMemory(_sunRgbAddress, new byte[8] { 65, 15, 17, 30, 72, 131, 196, 32 });
			CheatsUtilities.Free(SunRgbDetourAddress);
		}
		if (_timeAddress > 6)
		{
			instance.WriteArrayMemory(_timeAddress, _timeOriginal);
			CheatsUtilities.Free(TimeDetourAddress);
		}
	}

	public void Reset()
	{
		Interlocked.Increment(ref _timeEpoch);
		_timeAddress = 0u;
		_timeOriginal = Array.Empty<byte>();
		foreach (FieldInfo item in from f in typeof(EnvironmentCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_sunRgbAddress != 0)
		{
			instance.WriteArrayMemory(_sunRgbAddress, new byte[8] { 65, 15, 17, 30, 72, 131, 196, 32 });
		}
		if (_timeAddress > 6)
		{
			instance.WriteArrayMemory(_timeAddress, _timeOriginal);
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_sunRgbAddress != 0)
		{
			instance.WriteArrayMemory(_sunRgbAddress, CheatsUtilities.CalculateDetour(_sunRgbAddress, SunRgbDetourAddress, 8));
		}
		if (_timeAddress > 6)
		{
			instance.WriteArrayMemory(_timeAddress, CheatsUtilities.CalculateDetour(_timeAddress, TimeDetourAddress, 10));
		}
	}
}
