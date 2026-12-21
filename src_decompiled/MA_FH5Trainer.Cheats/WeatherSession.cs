using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Resources;
using Memory;
using SocksAuth;
using MA_FH5Trainer.Configuration;

namespace MA_FH5Trainer.Cheats;

internal sealed class WeatherSession : IDisposable
{
	private readonly ReadOnlyGameMemory _memory;

	private readonly NativeWeatherProtocol _protocol;

	private readonly int _pid;

	private readonly ulong _image;

	private WeatherUpdateHook? _hook;

	private byte[]? _original;

	private bool _snapshotRegistered;

	private WeatherSession(int pid, ulong image)
	{
		WeatherSession weatherSession = this;
		_pid = pid;
		_image = image;
		_memory = new ReadOnlyGameMemory(pid);
		_protocol = new NativeWeatherProtocol(_memory.Read, delegate(ulong address, byte[] bytes)
		{
			Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
			return weatherSession._memory.Alive && instance.MProc.ProcessId == pid && instance.WriteArrayMemory(checked((nuint)address), bytes, removeWriteProtection: false);
		}, image);
	}

	public static WeatherSession Find(int pid, CancellationToken token)
	{
		using Process process = Process.GetProcessById(pid);
		ulong image = checked((ulong)(process.MainModule?.BaseAddress ?? 0));
		WeatherSession weatherSession = new WeatherSession(pid, image);
		try
		{
			if (!weatherSession._protocol.Supported)
			{
				throw new InvalidDataException("当前游戏版本的天气布局尚未适配");
			}
			token.ThrowIfCancellationRequested();
			if (weatherSession._protocol.Read() == null)
			{
				throw new InvalidDataException("未找到有效的天气管理器，请进入游戏世界后重试");
			}
			return weatherSession;
		}
		catch
		{
			weatherSession.Dispose();
			throw;
		}
	}

	public WeatherReading? Read()
	{
		if (!_memory.Alive)
		{
			return null;
		}
		return _protocol.Read();
	}

	public async Task<bool> PrepareAsync()
	{
		if (Read() == null)
		{
			return false;
		}
		_hook = MA_FH5Trainer.Resources.Cheats.GetClass<WeatherUpdateHook>();
		return await _hook.PrepareAsync(_pid, _image);
	}

	public bool ApplyPreset(int kind, float strength)
	{
		if (!_memory.Alive)
		{
			return false;
		}
		if (_original == null)
		{
			_original = _protocol.Capture();
		}
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_original != null && !_snapshotRegistered)
		{
			if (!checked(NativeAuthority.Snapshot(instance.MProc.Handle, (nuint)(_protocol.Address + 236), 100u, (nuint)_protocol.Address, (nuint)_memory.U64(_protocol.Address))))
			{
				return false;
			}
			_snapshotRegistered = true;
		}
		if (_original != null && _hook != null && _protocol.ApplyPreset(kind, strength))
		{
			return _hook.Enable(_protocol.Address);
		}
		return false;
	}

	public bool Restore()
	{
		bool flag = _hook?.Disable() ?? true;
		if (_original == null)
		{
			return flag;
		}
		bool num = _memory.Alive && _protocol.Restore(_original);
		_original = null;
		return num && flag;
	}

	public void Dispose()
	{
		Restore();
		_memory.Dispose();
	}
}
