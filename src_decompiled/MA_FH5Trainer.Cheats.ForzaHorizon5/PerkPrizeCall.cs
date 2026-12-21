using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class PerkPrizeCall
{
	public static byte[] Build(nuint account, nuint perk, float amount, byte type)
	{
		bool flag = account == 0 || perk == 0 || !float.IsFinite(amount) || amount < 1f || amount > 1E+09f;
		if (!flag)
		{
			bool flag2 = (uint)(type - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			throw new ArgumentException("Invalid native perk call");
		}
		List<byte> code = new List<byte>();
		Emit(new byte[4] { 72, 131, 236, 40 });
		Emit(new byte[2] { 72, 184 });
		code.AddRange(BitConverter.GetBytes(account));
		Emit(new byte[6] { 255, 208, 72, 133, 192, 116 });
		int count = code.Count;
		Emit(new byte[1]);
		Emit(new byte[3] { 72, 139, 208 });
		Emit(new byte[3] { 72, 141, 13 });
		int count2 = code.Count;
		Emit(new byte[4]);
		Emit(new byte[3] { 72, 141, 5 });
		int count3 = code.Count;
		Emit(new byte[4]);
		Emit(new byte[7] { 72, 137, 65, 24, 199, 64, 64 });
		code.AddRange(BitConverter.GetBytes(amount));
		Emit(new byte[3] { 199, 64, 80 });
		code.AddRange(BitConverter.GetBytes((uint)type));
		Emit(new byte[2] { 72, 184 });
		code.AddRange(BitConverter.GetBytes(perk));
		Emit(new byte[2] { 255, 208 });
		Emit(new byte[3] { 49, 192, 235 });
		int count4 = code.Count;
		Emit(new byte[1]);
		int count5 = code.Count;
		Emit(new byte[5] { 184, 1, 0, 0, 0 });
		int count6 = code.Count;
		Emit(new byte[5] { 72, 131, 196, 40, 195 });
		checked
		{
			code[count] = (byte)(count5 - count - 1);
			code[count4] = (byte)(count6 - count4 - 1);
			byte[] array = new byte[512];
			code.CopyTo(array);
			BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(count2), 256 - count2 - 4);
			BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(count3), 384 - count3 - 4);
			return array;
		}
		void Emit(byte[] bytes)
		{
			code.AddRange(bytes);
		}
	}
}
