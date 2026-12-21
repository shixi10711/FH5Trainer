using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class VehicleContactFilterCode
{
	public const int EnabledOffset = 1024;

	public const int ExaminedOffset = 1040;

	public const int SkippedOffset = 1048;

	public static readonly (int Source, int Skip, int Kind)[] Points = new(int, int, int)[3]
	{
		(208, 1003, 0),
		(1072, 1628, 1),
		(2032, 2599, 2)
	};

	public static byte[] Original(int kind)
	{
		return kind switch
		{
			0 => new byte[5] { 65, 15, 16, 105, 224 }, 
			1 => new byte[5] { 65, 15, 16, 89, 240 }, 
			2 => new byte[5] { 69, 15, 16, 73, 224 }, 
			_ => throw new ArgumentOutOfRangeException("kind"), 
		};
	}

	public static bool ValidateSolver(byte[] bytes)
	{
		byte[] bytes2 = bytes;
		if (Match(0, "488BC44C89482056415541574881EC00010000") && Points.All(((int Source, int Skip, int Kind) p) => bytes2.Length >= checked(p.Source + 5) && bytes2.AsSpan(p.Source, 5).SequenceEqual(Original(p.Kind))) && Match(284, "4C8B14C28BC148C1E810410F594A30410F105220488B0CC2") && Match(1085, "488B060F28E3410FB7501C0F28D6F3410F1068180FC6E3FF488B080FC6ED000F59EC488B04D1") && Match(2046, "488B060F28E3410FB7501CF3410F1068180FC6ED00488B080FC6E3FF0F59EC488B04D1") && Match(1003, "4983EB010F85DBFCFFFF") && Match(1610, "4983C0704983C130440F584830440F1148304983EA010F85CAFDFFFF"))
		{
			return Match(2599, "4983C0704983C1304983EA010F85B7FDFFFF");
		}
		return false;
		bool Match(int offset, string hex)
		{
			byte[] array = Convert.FromHexString(hex);
			if (bytes2.Length >= checked(offset + array.Length))
			{
				return bytes2.AsSpan(offset, array.Length).SequenceEqual(array);
			}
			return false;
		}
	}

	public static byte[] ControlBlock()
	{
		byte[] array = new byte[72];
		BitConverter.GetBytes(0.9f).CopyTo(array, 64);
		BitConverter.GetBytes(1.1f).CopyTo(array, 68);
		return array;
	}

	public static byte[] Build(ulong playerSlot, ulong skipDestination, int kind, ulong toggleAddress = 0uL)
	{
		if (playerSlot < 65536 || playerSlot >= 140737488351232L || skipDestination < 65536 || skipDestination >= 140737488351232L)
		{
			throw new ArgumentOutOfRangeException("playerSlot");
		}
		byte[] v2 = Original(kind);
		List<byte> b = new List<byte>();
		List<int> exits = new List<int>();
		E(new byte[18]
		{
			156, 80, 82, 65, 83, 72, 131, 236, 32, 15,
			17, 4, 36, 15, 17, 76, 36, 16
		});
		checked
		{
			if (toggleAddress == 0L)
			{
				E(new byte[2] { 128, 61 });
				I(1024 - b.Count - 5);
				E(new byte[1] { 1 });
			}
			else
			{
				E(new byte[2] { 72, 184 });
				Q(toggleAddress);
				E(new byte[3] { 128, 56, 1 });
			}
			OriginalIf(133);
			E(new byte[2] { 73, 187 });
			Q(playerSlot);
			E(new byte[6] { 77, 139, 27, 77, 133, 219 });
			OriginalIf(132);
			E(new byte[6] { 72, 139, 6, 72, 133, 192 });
			OriginalIf(132);
			E(new byte[6] { 72, 139, 0, 72, 133, 192 });
			OriginalIf(132);
			if (kind == 0)
			{
				E(new byte[11]
				{
					65, 15, 183, 81, 12, 76, 57, 28, 208, 15,
					132
				});
				int count = b.Count;
				I(0);
				E(new byte[9] { 65, 15, 183, 81, 14, 76, 57, 28, 208 });
				OriginalIf(133);
				Patch(count, b.Count);
			}
			else
			{
				E(new byte[9] { 65, 15, 183, 80, 28, 76, 57, 28, 208 });
				OriginalIf(133);
			}
			Rip(1040, new byte[4] { 240, 72, 255, 5 });
			E(new byte[5] { 65, 15, 16, 65, 224 });
			Rip(1104, new byte[3] { 15, 17, 5 });
			E(new byte[25]
			{
				15, 89, 192, 15, 40, 200, 15, 198, 201, 85,
				243, 15, 88, 193, 15, 40, 200, 15, 198, 201,
				170, 243, 15, 88, 193
			});
			Rip(1088, new byte[3] { 15, 46, 5 });
			OriginalIf(138);
			OriginalIf(130);
			Rip(1092, new byte[3] { 15, 46, 5 });
			OriginalIf(135);
			E(new byte[6] { 65, 139, 81, 228, 129, 226 });
			I(int.MaxValue);
			E(new byte[2] { 129, 250 });
			I(1056964608);
			OriginalIf(135);
			Rip(1048, new byte[4] { 240, 72, 255, 5 });
			if (kind == 0)
			{
				E(new byte[4] { 65, 199, 65, 236 });
				I(0);
				E(new byte[4] { 65, 199, 64, 172 });
				I(0);
				E(new byte[4] { 65, 199, 64, 12 });
				I(0);
			}
			else
			{
				E(new byte[4] { 65, 199, 65, 252 });
				I(0);
				E(new byte[4] { 65, 199, 64, 204 });
				I(0);
				E(new byte[4] { 65, 199, 64, 252 });
				I(0);
			}
			Restore();
			switch (kind)
			{
			case 0:
				E(new byte[11]
				{
					73, 131, 193, 112, 73, 129, 192, 192, 0, 0,
					0
				});
				break;
			case 1:
				E(new byte[8] { 73, 131, 192, 112, 73, 131, 193, 48 });
				break;
			}
			E(new byte[6] { 255, 37, 0, 0, 0, 0 });
			Q(skipDestination);
			foreach (int item in exits)
			{
				Patch(item, b.Count);
			}
			Restore();
			E(v2);
			if (b.Count + 5 > 1024)
			{
				throw new InvalidOperationException("Contact hook overlaps its control block");
			}
			return b.ToArray();
		}
		void E(byte[] v)
		{
			b.AddRange(v);
		}
		void I(int v)
		{
			b.AddRange(BitConverter.GetBytes(v));
		}
		void OriginalIf(byte condition)
		{
			E(new byte[2] { 15, condition });
			exits.Add(b.Count);
			I(0);
		}
		void Patch(int at, int to)
		{
			checked
			{
				byte[] bytes = BitConverter.GetBytes(to - at - 4);
				for (int i = 0; i < 4; i++)
				{
					b[at + i] = bytes[i];
				}
			}
		}
		void Q(ulong v)
		{
			b.AddRange(BitConverter.GetBytes(v));
		}
		void Restore()
		{
			E(new byte[18]
			{
				15, 16, 4, 36, 15, 16, 76, 36, 16, 72,
				131, 196, 32, 65, 91, 90, 88, 157
			});
		}
		void Rip(int offset, byte[] op)
		{
			E(op);
			I(checked(offset - b.Count - 4));
		}
	}
}
