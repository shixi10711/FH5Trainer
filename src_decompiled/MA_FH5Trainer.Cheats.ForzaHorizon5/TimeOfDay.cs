using System;
using System.Collections.Generic;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class TimeOfDay
{
	public const int EnabledOffset = 256;

	public const int DesiredOffset = 260;

	public const int CapturedOffset = 264;

	public const int ObjectOffset = 272;

	public const string Signature = "F3 0F 10 5B 44 80 7B 5E 00 0F 85 ? ? ? ? F3 0F 11 5B 40 48 8B 55 C0";

	public static byte[] BuildHook(ulong rendererBranch)
	{
		if (rendererBranch < 65536 || rendererBranch >= 140737488351232L)
		{
			throw new ArgumentOutOfRangeException("rendererBranch");
		}
		List<byte> code = new List<byte>();
		Rip(264, new byte[4] { 243, 15, 17, 29 });
		Rip(272, new byte[3] { 72, 137, 29 });
		Emit(new byte[2] { 128, 61 });
		checked
		{
			Int(256 - code.Count - 5);
			Emit(new byte[3] { 1, 117, 18 });
			Rip(260, new byte[4] { 243, 15, 16, 29 });
			Emit(new byte[10] { 243, 15, 17, 91, 68, 243, 15, 17, 91, 64 });
			Emit(new byte[12]
			{
				128, 123, 94, 0, 116, 14, 255, 37, 0, 0,
				0, 0
			});
			code.AddRange(BitConverter.GetBytes(rendererBranch));
			if (code.Count + 5 > 256)
			{
				throw new InvalidOperationException("Clock code overlaps configuration");
			}
			return code.ToArray();
		}
		void Emit(byte[] b)
		{
			code.AddRange(b);
		}
		void Int(int v)
		{
			code.AddRange(BitConverter.GetBytes(v));
		}
		void Rip(int offset, byte[] op)
		{
			Emit(op);
			Int(checked(offset - code.Count - 4));
		}
	}

	public static double ToSeconds(int hour, int minute)
	{
		bool flag = ((hour < 0 || hour > 23) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = ((minute < 0 || minute > 59) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			throw new ArgumentOutOfRangeException("hour");
		}
		return checked(hour * 3600 + minute * 60);
	}

	public static (int Hour, int Minute) FromSeconds(double seconds)
	{
		if (!double.IsFinite(seconds))
		{
			throw new ArgumentOutOfRangeException("seconds");
		}
		int num = checked((int)((seconds % 86400.0 + 86400.0) % 86400.0 / 60.0));
		return (Hour: num / 60, Minute: num % 60);
	}
}
