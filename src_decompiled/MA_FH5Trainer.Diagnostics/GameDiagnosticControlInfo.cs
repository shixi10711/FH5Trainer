using System;

namespace MA_FH5Trainer.Diagnostics;

internal sealed record GameDiagnosticControlInfo(bool Readable, byte SpeedEnabled, byte BrakeEnabled, float? SpeedFactor, float? SpeedCeiling, float? BrakeFactor, uint SpeedConsumed, uint BrakeConsumed, string LocalPlayer, string SpeedConsumer, string BrakeConsumer)
{
	public static GameDiagnosticControlInfo Parse(byte[] bytes)
	{
		byte[] bytes2 = bytes;
		if (bytes2.Length < 632)
		{
			return new GameDiagnosticControlInfo(Readable: false, 0, 0, null, null, null, 0u, 0u, "unreadable", "unreadable", "unreadable");
		}
		return new GameDiagnosticControlInfo(Readable: true, bytes2[491], bytes2[500], F(492), F(496), F(501), BitConverter.ToUInt32(bytes2, 592), BitConverter.ToUInt32(bytes2, 596), P(521), P(608), P(616));
		float? F(int at)
		{
			float num = BitConverter.ToSingle(bytes2, at);
			if (!float.IsFinite(num))
			{
				return null;
			}
			return num;
		}
		string P(int at)
		{
			return $"0x{BitConverter.ToUInt64(bytes2, at):X}";
		}
	}
}
