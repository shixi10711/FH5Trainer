using System;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class RemoteCallPreparation
{
	public static nint Start(nuint address, byte[] code, Func<nuint, byte[], bool> write, Func<nuint, int, byte[]> read, Func<nuint, nint> start)
	{
		if (address == 0 || code.Length == 0 || !write(address, code))
		{
			return 0;
		}
		if (!read(address, code.Length).AsSpan().SequenceEqual(code))
		{
			return 0;
		}
		nint num = start(address);
		if (num != -1)
		{
			return num;
		}
		return 0;
	}
}
