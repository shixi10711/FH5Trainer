using System;

namespace MA_FH5Trainer.Diagnostics;

internal sealed record GameDiagnosticBuildInfo(bool Valid, ushort Machine, ushort OptionalMagic, uint Timestamp, uint ImageSize)
{
	public static GameDiagnosticBuildInfo Parse(byte[] bytes)
	{
		if (bytes.Length < 256 || bytes[0] != 77 || bytes[1] != 90)
		{
			return new GameDiagnosticBuildInfo(Valid: false, 0, 0, 0u, 0u);
		}
		int num = BitConverter.ToInt32(bytes, 60);
		checked
		{
			if (num < 64 || num > bytes.Length - 84 || BitConverter.ToUInt32(bytes, num) != 17744)
			{
				return new GameDiagnosticBuildInfo(Valid: false, 0, 0, 0u, 0u);
			}
			return new GameDiagnosticBuildInfo(Valid: true, BitConverter.ToUInt16(bytes, num + 4), BitConverter.ToUInt16(bytes, num + 24), BitConverter.ToUInt32(bytes, num + 8), BitConverter.ToUInt32(bytes, num + 80));
		}
	}
}
