using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.CarPack;

internal sealed class MapProjectionReader
{
	private readonly Dictionary<ulong, ulong> _preferred = new Dictionary<ulong, ulong>();

	private readonly Dictionary<ulong, double> _sampleAt = new Dictionary<ulong, double>();

	private double _nextSampleAt = double.NegativeInfinity;

	public MapFrame? Read(Func<ulong, int, byte[]> read, ulong address, double now, Action<string, object?>? note = null)
	{
		Action<string, object?> note2 = note;
		bool sample;
		byte[] sampleBytes;
		MapCamera sampleCamera;
		ulong sampleStart;
		int sampleRequested;
		int attempts;
		checked
		{
			ulong num = Math.Max(65536uL, (address & 0xFFFFFFFFFFFFF000uL) - 4096);
			int num2 = (int)(address - num + 4096);
			ulong value2;
			bool flag = _preferred.TryGetValue(address, out value2) && Math.Abs((double)value2 - (double)address) <= 8192.0;
			ulong num3 = (flag ? Math.Min(address, value2) : num);
			int num4 = (flag ? ((int)(Math.Max(address + 96, value2 + 64) - num3)) : num2);
			string text = null;
			string text2 = "read.unstable";
			sample = note2 != null && now >= _nextSampleAt && (!_sampleAt.TryGetValue(address, out var value3) || now - value3 >= 5.0);
			sampleBytes = null;
			sampleCamera = null;
			sampleStart = 0uL;
			sampleRequested = 0;
			attempts = 0;
			for (int i = 0; i < 3; i++)
			{
				attempts = i + 1;
				byte[] array = read(num3, num4);
				if (array.Length == 0 && num3 < (address & 0xFFFFFFFFFFFFF000uL))
				{
					num3 = address & 0xFFFFFFFFFFFFF000uL;
					num4 = (int)(address - num3 + 4096);
					array = read(num3, num4);
				}
				if (array.Length == 0)
				{
					text2 = "read.unavailable";
					continue;
				}
				if (array.Length < num4)
				{
					Note("read.partial", new
					{
						address = $"0x{address:X}",
						requested = num4,
						returned = array.Length
					});
				}
				int num5 = (int)(address - num3);
				byte[] packet = ((num5 >= 0 && num5 + 96 <= array.Length) ? array.AsSpan(num5, 96).ToArray() : Array.Empty<byte>());
				string text3 = Geometry.CameraRejection(packet);
				if (text3 != null)
				{
					text2 = text3;
					num3 = num;
					num4 = num2;
					flag = false;
					text = null;
					continue;
				}
				MapCamera camera = Geometry.Camera(packet, address);
				List<(ulong Address, float[] Matrix)> list = new List<(ulong Address, float[] Matrix)>();
				if (sample)
				{
					sampleBytes = array;
					sampleCamera = camera;
					sampleStart = num3;
					sampleRequested = num4;
				}
				if (_preferred.TryGetValue(address, out value2) && value2 >= num3 && value2 + 64 <= num3 + (ulong)array.Length)
				{
					float[] array2 = Floats(array, (int)(value2 - num3));
					if (Geometry.ValidMatrix(array2, camera))
					{
						list.Add((value2, array2));
					}
				}
				if (list.Count == 0)
				{
					if (flag)
					{
						num3 = num;
						num4 = num2;
						flag = false;
						text = null;
						continue;
					}
					for (int j = (int)unchecked(checked(4 - unchecked(num3 % 4)) % 4); j <= array.Length - 64; j += 4)
					{
						float num6 = BitConverter.ToSingle(array, j);
						float num7 = BitConverter.ToSingle(array, j + 36);
						if (!(num6 <= 0f) && !(num7 <= 0f) && float.IsFinite(num6) && float.IsFinite(num7))
						{
							float[] array3 = Floats(array, j);
							if (Geometry.ValidMatrix(array3, camera))
							{
								list.Add((num3 + (ulong)j, array3));
							}
							if (list.Count >= 64)
							{
								break;
							}
						}
					}
				}
				IGrouping<string, MapFrame>[] array4 = (from c in list
					orderby Math.Abs((double)c.Address - (double)address)
					select new MapFrame(camera, c.Address, c.Matrix, now) into f
					group f by f.Signature()).ToArray();
				if (array4.Length != 1)
				{
					text2 = ((array4.Length == 0) ? "matrix.none" : "matrix.multiple");
					text = null;
					continue;
				}
				MapFrame mapFrame = array4[0].First();
				string text4 = $"{camera.X:R},{camera.Y:R},{camera.Z:R},{camera.Width:R},{camera.Height:R},{camera.EffectiveAspect:R}:{mapFrame.Signature()}";
				if (text4 == text)
				{
					_preferred[address] = mapFrame.MatrixAddress;
					Note("projection.accepted", new
					{
						address = $"0x{address:X}",
						Width = camera.Width,
						Height = camera.Height,
						ProjectionAspect = camera.ProjectionAspect,
						EffectiveAspect = camera.EffectiveAspect,
						matrixAddress = $"0x{mapFrame.MatrixAddress:X}"
					});
					Emit("projection.accepted");
					return mapFrame;
				}
				text = text4;
				text2 = "read.unstable";
			}
			_preferred.Remove(address);
			Note(text2, new
			{
				address = $"0x{address:X}",
				attempts = 3
			});
			Emit(text2);
			return null;
		}
		void Emit(string outcome)
		{
			if (!sample || sampleBytes == null || sampleCamera == null)
			{
				return;
			}
			try
			{
				if (_sampleAt.Count >= 256 && !_sampleAt.ContainsKey(address))
				{
					_sampleAt.Remove(_sampleAt.MinBy((KeyValuePair<ulong, double> x) => x.Value).Key);
				}
				_sampleAt[address] = now;
				_nextSampleAt = now + 0.25;
				Note("matrix.candidates", MapMatrixDiagnostics.Capture(sampleBytes, sampleStart, sampleRequested, sampleCamera, outcome, attempts, now));
			}
			catch
			{
			}
		}
		void Note(string reason, object? value)
		{
			try
			{
				note2?.Invoke(reason, value);
			}
			catch
			{
			}
		}
	}

	private static float[] Floats(byte[] b, int at)
	{
		byte[] b2 = b;
		return (from i in Enumerable.Range(0, 16)
			select BitConverter.ToSingle(b2, checked(at + i * 4))).ToArray();
	}
}
