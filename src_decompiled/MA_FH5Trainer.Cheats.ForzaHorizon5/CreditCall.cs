using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class CreditCall
{
	public static CreditCallPlan? Resolve(nuint prize, byte[] code, Func<nuint, int, byte[]> read, nuint module, nuint moduleSize)
	{
		byte[] code2 = code;
		int num = Unique(code2, new int[14]
		{
			243, 72, 15, 44, 208, 76, 141, 68, 36, 32,
			72, 139, 207, 232
		});
		int num2 = Unique(code2, new int[19]
		{
			102, 15, 111, 5, -1, -1, -1, -1, 243, 15,
			127, 68, 36, 32, 198, 68, 36, 48, 0
		});
		int num3 = Unique(code2, new int[19]
		{
			176, -1, 72, 141, 21, -1, -1, -1, -1, 73,
			184, 179, 1, 0, 0, 0, 1, 0, 0
		});
		checked
		{
			if (num < 0 || num2 < 0 || num3 < 0 || num + 18 > code2.Length)
			{
				return null;
			}
			nuint num4 = Relative(num + 14, num + 18);
			nuint num5 = Relative(num2 + 4, num2 + 8);
			nuint num6 = Relative(num3 + 5, num3 + 9);
			if (!InModule(num4, 15) || !InModule(num5, 16) || !InModule(num6, 64))
			{
				return null;
			}
			if (!read(num4, 15).AsSpan().SequenceEqual(new byte[15]
			{
				72, 137, 92, 36, 8, 72, 137, 116, 36, 16,
				87, 72, 131, 236, 32
			}))
			{
				return null;
			}
			byte[] array = read(num5, 16);
			byte[] array2 = read(num6, 64);
			int num7 = Array.IndexOf(array2, (byte)0);
			if (array.Length != 16 || num7 <= 0 || array2[0] != code2[num3 + 1])
			{
				return null;
			}
			ulong num8 = 14695981039346656037uL;
			for (int i = 0; i < num7; i++)
			{
				num8 = unchecked((num8 ^ (ulong)(sbyte)array2[i]) * 1099511628211L);
			}
			byte[] array3 = new byte[32];
			array.CopyTo(array3, 0);
			BinaryPrimitives.WriteUInt64LittleEndian(array3.AsSpan(24), num8);
			return new CreditCallPlan(num4, array3);
		}
		bool InModule(nuint address, int length)
		{
			checked
			{
				if (address >= module && address - module < moduleSize)
				{
					return (nuint)length <= moduleSize - (address - module);
				}
				return false;
			}
		}
		nuint Relative(int displacement, int next)
		{
			return (nuint)((long)prize + (long)next + BinaryPrimitives.ReadInt32LittleEndian(code2.AsSpan(displacement, 4)));
		}
	}

	private static int Unique(byte[] bytes, int[] pattern)
	{
		int num = -1;
		checked
		{
			for (int i = 0; i <= bytes.Length - pattern.Length; i++)
			{
				bool flag = true;
				for (int j = 0; j < pattern.Length; j++)
				{
					if (pattern[j] >= 0 && bytes[i + j] != pattern[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					if (num >= 0)
					{
						return -1;
					}
					num = i;
				}
			}
			return num;
		}
	}

	public static byte[] Build(nuint account, nuint credit, long amount, byte[] reason)
	{
		if (account == 0 || credit == 0 || amount < 1 || amount > int.MaxValue || reason.Length != 32)
		{
			throw new ArgumentException("Invalid native CR call");
		}
		List<byte> code = new List<byte>();
		Emit(new byte[4] { 72, 131, 236, 40 });
		Emit(new byte[2] { 72, 184 });
		code.AddRange(BitConverter.GetBytes(account));
		Emit(new byte[6] { 255, 208, 72, 133, 192, 116 });
		int count = code.Count;
		Emit(new byte[1]);
		Emit(new byte[5] { 72, 139, 200, 72, 186 });
		code.AddRange(BitConverter.GetBytes(amount));
		Emit(new byte[3] { 76, 141, 5 });
		int count2 = code.Count;
		Emit(new byte[4]);
		Emit(new byte[2] { 72, 184 });
		code.AddRange(BitConverter.GetBytes(credit));
		Emit(new byte[5] { 255, 208, 49, 192, 235 });
		int count3 = code.Count;
		Emit(new byte[1]);
		int count4 = code.Count;
		Emit(new byte[5] { 184, 1, 0, 0, 0 });
		int count5 = code.Count;
		Emit(new byte[5] { 72, 131, 196, 40, 195 });
		checked
		{
			code[count] = (byte)(count4 - count - 1);
			code[count3] = (byte)(count5 - count3 - 1);
			while (unchecked(code.Count % 16) != 0)
			{
				Emit(new byte[1]);
			}
			int count6 = code.Count;
			code.AddRange(reason);
			byte[] array = code.ToArray();
			BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(count2), count6 - count2 - 4);
			return array;
		}
		void Emit(byte[] bytes)
		{
			code.AddRange(bytes);
		}
	}
}
