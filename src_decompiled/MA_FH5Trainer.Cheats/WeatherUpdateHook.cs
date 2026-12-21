using System;
using System.Linq;
using System.Threading.Tasks;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats;

public sealed class WeatherUpdateHook : ICheatsBase
{
	private nuint _entry;

	private nuint _cave;

	private int _pid;

	private bool Current
	{
		get
		{
			if (_pid > 0)
			{
				return MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId == _pid;
			}
			return false;
		}
	}

	public async Task<bool> PrepareAsync(int pid, ulong image)
	{
		Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (mem.MProc.ProcessId != pid)
		{
			return false;
		}
		if (_cave != 0)
		{
			return Current;
		}
		checked
		{
			nuint entry = (nuint)(image + 32757200);
			if (!mem.ReadArrayMemory<byte>(entry, WeatherUpdateCode.EntryBytes.Length).SequenceEqual(WeatherUpdateCode.EntryBytes))
			{
				return false;
			}
			Bypass bypass = MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>();
			if (bypass.CallAddress <= 3)
			{
				await bypass.DisableCrcChecks();
			}
			if (bypass.CallAddress <= 3 || mem.MProc.ProcessId != pid)
			{
				return false;
			}
			byte[] array = WeatherUpdateCode.Build();
			_cave = mem.CreateDetour(entry, array, 5, new byte[8], 768 - array.Length - 5);
			if (_cave == 0)
			{
				return false;
			}
			_entry = entry;
			_pid = pid;
			return true;
		}
	}

	public bool Enable(ulong manager)
	{
		if (Current && _cave != 0)
		{
			return MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(checked(_cave + 768), BitConverter.GetBytes(manager), removeWriteProtection: false);
		}
		return false;
	}

	public bool Disable()
	{
		if (_cave != 0 && Current)
		{
			return MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(checked(_cave + 768), new byte[8], removeWriteProtection: false);
		}
		return true;
	}

	public void Cleanup()
	{
		Disable();
		if (_entry != 0 && Current)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(_entry, WeatherUpdateCode.EntryBytes.Take(5).ToArray());
		}
		_entry = (_cave = 0u);
		_pid = 0;
	}

	public void Reset()
	{
		_entry = (_cave = 0u);
		_pid = 0;
	}
}
