using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.Cheats;

public static class WeatherUpdateCode
{
	public const ulong EntryRva = 32757200uL;

	public const int TargetOffset = 768;

	public static readonly byte[] EntryBytes = Convert.FromHexString("488BC45355565741564881EC90000000");

	public static byte[] Build()
	{
		List<byte> code = new List<byte>();
		List<int> list = new List<int>();
		Emit(new byte[4] { 156, 80, 65, 82 });
		Emit(new byte[3] { 76, 139, 21 });
		Int(checked(768 - (code.Count + 4)));
		Emit(new byte[5] { 76, 57, 209, 15, 133 });
		list.Add(code.Count);
		Int(0);
		(int, int, int)[] array = new(int, int, int)[9]
		{
			(252, 256, 16),
			(260, 264, 32),
			(270, 272, 44),
			(276, 280, 72),
			(276, 284, 628),
			(292, 296, 204),
			(300, 304, 220),
			(308, 312, 380),
			(308, 312, 384)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (flag2, input2, output2) = array[i];
			Copy(flag2, input2, output2);
		}
		foreach (int item in list)
		{
			Patch(item, code.Count);
		}
		Emit(new byte[4] { 65, 90, 88, 157 });
		code.AddRange(EntryBytes.Take(5));
		return code.ToArray();
		void Copy(int flag, int input, int output)
		{
			Emit(new byte[2] { 128, 185 });
			Int(flag);
			Emit(new byte[3] { 0, 15, 132 });
			int count = code.Count;
			Int(0);
			Emit(new byte[2] { 139, 129 });
			Int(input);
			Emit(new byte[2] { 137, 129 });
			Int(output);
			Patch(count, code.Count);
		}
		void Emit(byte[] bytes)
		{
			code.AddRange(bytes);
		}
		void Int(int value)
		{
			code.AddRange(BitConverter.GetBytes(value));
		}
		void Patch(int at, int destination)
		{
			checked
			{
				byte[] bytes2 = BitConverter.GetBytes(destination - at - 4);
				for (int j = 0; j < 4; j++)
				{
					code[at + j] = bytes2[j];
				}
			}
		}
	}
}
