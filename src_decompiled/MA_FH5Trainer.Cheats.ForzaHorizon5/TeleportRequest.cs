using System;
using System.Collections.Generic;
using System.Linq;
using MA_FH5Trainer.CarPack;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class TeleportRequest
{
	public static bool TryHudFallback(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong control)
	{
		checked
		{
			byte[] array = read(control + 256, 2);
			byte[] array2 = read(control + 328, 1);
			byte[] array3 = read(control + 288, 8);
			byte[] array4 = read(control + 320, 8);
			if (array.Length != 2 || array[0] != 1 || array[1] != 1 || array2.Length != 1 || array2[0] != 1 || array3.Length != 8 || array4.Length != 8 || BitConverter.ToUInt64(array3) == 0L || !array3.SequenceEqual(array4))
			{
				return false;
			}
			if (!write(control + 256, new byte[1]))
			{
				return false;
			}
			byte[] array5 = read(control + 257, 1);
			if (array5.Length != 1 || array5[0] != 1)
			{
				return false;
			}
			if (write(control + 328, new byte[1] { 2 }))
			{
				return write(control + 256, new byte[1] { 1 });
			}
			return false;
		}
	}

	public static bool Queue(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong control, ulong[] candidates, Pose? pose)
	{
		checked
		{
			byte[] array = read(control + 260, 4);
			byte[] array2 = read(control + 258, 32);
			byte[] array3 = read(control + 260, 4);
			if (array.Length != 4 || array3.Length != 4 || array2.Length != 32 || array2[0] != 1 || !array.SequenceEqual(array3) || (BitConverter.ToUInt32(array) & (true ? 1u : 0u)) != 0)
			{
				return false;
			}
			if (!Position(array2.AsSpan(14, 12).ToArray(), out var x, out var y, out var z) || (x == 0f && z == 0f))
			{
				return false;
			}
			return QueuePosition(read, write, control, candidates, pose, x, y, z);
		}
	}

	public static bool QueueCrate(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong control, ulong[] candidates, Pose? pose, Crate expected, Func<ulong, Crate?> refresh)
	{
		Crate crate = refresh(expected.Address);
		if (crate == null || crate.Address != expected.Address || crate.Level != expected.Level || crate.Car != expected.Car)
		{
			return false;
		}
		return QueuePositionCore(read, write, control, candidates, pose, (float)crate.X, (float)crate.Y, (float)crate.Z, navigation: false);
	}

	public static bool QueuePosition(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong control, ulong[] candidates, Pose? pose, float x, float y, float z)
	{
		return QueuePositionCore(read, write, control, candidates, pose, x, y, z, navigation: true);
	}

	private static bool QueuePositionCore(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong control, ulong[] candidates, Pose? pose, float x, float y, float z, bool navigation)
	{
		if (!Geometry.FinitePosition(x, y, z))
		{
			return false;
		}
		checked
		{
			byte[] array = read(control + 256, 2);
			if (array.Length != 2 || (array[0] != 0 && array[1] != 0))
			{
				return false;
			}
			byte[] arg = BitConverter.GetBytes(x).Concat(BitConverter.GetBytes(y)).Concat(BitConverter.GetBytes(z))
				.Concat(BitConverter.GetBytes(1f))
				.ToArray();
			List<(ulong, double)> list = new List<(ulong, double)>();
			foreach (ulong item in candidates.Distinct())
			{
				if (item >= 65536 && item < 140737488351232L && Position(read(item + 80, 12), out var x2, out var y2, out var z2))
				{
					double num = ((pose == null) ? 0.0 : Math.Sqrt(Math.Pow((double)x2 - pose.X, 2.0) + Math.Pow((double)y2 - pose.Y, 2.0) + Math.Pow((double)z2 - pose.Z, 2.0)));
					if (pose == null || num <= 25.0)
					{
						list.Add((item, num));
					}
				}
			}
			if (list.Count != 1)
			{
				if (pose == null || list.Count == 0)
				{
					return false;
				}
				list = list.OrderBy<(ulong, double), double>(((ulong Address, double Distance) v) => v.Distance).ToList();
				if (list[0].Item2 > 2.0 || list[1].Item2 - list[0].Item2 < 3.0)
				{
					return false;
				}
			}
			if (write(control + 256, new byte[1]) && write(control + 329, new byte[1] { 255 }) && write(control + 320, new byte[8]) && write(control + 328, new byte[1] { navigation ? ((byte)1) : ((byte)0) }) && write(control + 288, BitConverter.GetBytes(list[0].Item1)) && write(control + 304, arg) && write(control + 257, new byte[1] { 1 }))
			{
				return write(control + 256, new byte[1] { 1 });
			}
			return false;
		}
	}

	private static bool Position(byte[] bytes, out float x, out float y, out float z)
	{
		x = (y = (z = 0f));
		if (bytes.Length != 12)
		{
			return false;
		}
		x = BitConverter.ToSingle(bytes);
		y = BitConverter.ToSingle(bytes, 4);
		z = BitConverter.ToSingle(bytes, 8);
		return Geometry.FinitePosition(x, y, z);
	}
}
