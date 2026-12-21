using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.CarPack;

public static class Geometry
{
	public static MapViewportArea? MapViewport(double width, double height, double cameraWidth, double cameraHeight)
	{
		if (!new double[4] { width, height, cameraWidth, cameraHeight }.All((double v) => double.IsFinite(v) && v > 0.0))
		{
			return null;
		}
		double num = Math.Min(width / cameraWidth, height / cameraHeight);
		double num2 = cameraWidth * num;
		double num3 = cameraHeight * num;
		return new MapViewportArea((width - num2) / 2.0, (height - num3) / 2.0, num2, num3);
	}

	public static MapViewportArea? MapViewport(double width, double height, MapCamera camera)
	{
		return MapViewport(width, height, camera.EffectiveAspect, 1.0);
	}

	public static OverlayMetrics OverlayLayout(double width, double height)
	{
		if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0.0 || height <= 0.0)
		{
			throw new ArgumentOutOfRangeException("width");
		}
		double scale = Math.Min(width / 1920.0, height / 1080.0);
		return new OverlayMetrics(scale, Pixels(320.0), Pixels(24.0), Pixels(46.0));
		int Pixels(double value)
		{
			return Math.Max(1, checked((int)Math.Round(value * scale, MidpointRounding.AwayFromZero)));
		}
	}

	public static IReadOnlyList<CrateGuide> HighestCrateGuides(IEnumerable<Crate> crates, MapFrame? frame, Pose? pose, double width, double height)
	{
		if (frame == null || pose == null || !FinitePosition(pose.X, pose.Y, pose.Z) || !double.IsFinite(width) || !double.IsFinite(height) || width <= 0.0 || height <= 0.0)
		{
			return Array.Empty<CrateGuide>();
		}
		(double, double)? tuple = frame.Project(pose.X, pose.Z, width, height);
		if (tuple.HasValue)
		{
			(double, double) valueOrDefault = tuple.GetValueOrDefault();
			MapViewportArea mapViewportArea = MapViewport(width, height, frame.Camera);
			if (mapViewportArea == null)
			{
				return Array.Empty<CrateGuide>();
			}
			Crate[] array = crates.Where(delegate(Crate c)
			{
				int level = c.Level;
				return level >= 1 && level <= 10 && FinitePosition(c.X, c.Y, c.Z);
			}).DistinctBy((Crate c) => c.Address).ToArray();
			if (array.Length == 0)
			{
				return Array.Empty<CrateGuide>();
			}
			int highest = array.Max((Crate c) => c.Level);
			List<CrateGuide> list = new List<CrateGuide>();
			{
				foreach (Crate item in array.Where((Crate c) => c.Level == highest))
				{
					(double, double)? tuple2 = frame.Project(item.X, item.Z, width, height);
					double enter;
					double exit;
					if (tuple2.HasValue)
					{
						(double, double) valueOrDefault2 = tuple2.GetValueOrDefault();
						double num = valueOrDefault2.Item1 - valueOrDefault.Item1;
						double num2 = valueOrDefault2.Item2 - valueOrDefault.Item2;
						enter = 0.0;
						exit = 1.0;
						if (Clip(0.0 - num, valueOrDefault.Item1 - mapViewportArea.X) && Clip(num, mapViewportArea.X + mapViewportArea.Width - valueOrDefault.Item1) && Clip(0.0 - num2, valueOrDefault.Item2 - mapViewportArea.Y) && Clip(num2, mapViewportArea.Y + mapViewportArea.Height - valueOrDefault.Item2))
						{
							list.Add(new CrateGuide(item, valueOrDefault.Item1 + num * enter, valueOrDefault.Item2 + num2 * enter, valueOrDefault.Item1 + num * exit, valueOrDefault.Item2 + num2 * exit));
						}
					}
					bool Clip(double p, double q)
					{
						if (p == 0.0)
						{
							return q >= 0.0;
						}
						double val = q / p;
						if (p < 0.0)
						{
							enter = Math.Max(enter, val);
						}
						else
						{
							exit = Math.Min(exit, val);
						}
						return enter <= exit;
					}
				}
				return list;
			}
		}
		return Array.Empty<CrateGuide>();
	}

	public static bool FinitePosition(double x, double y, double z, double limit = 20000.0)
	{
		if (double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z) && Math.Abs(x) <= limit && Math.Abs(z) <= limit)
		{
			return Math.Abs(y) < 100000.0;
		}
		return false;
	}

	public static (double X, double Y)? Radar(Crate c, Pose p, double radius, double range, bool heading)
	{
		if (radius <= 0.0 || range <= 0.0)
		{
			throw new ArgumentOutOfRangeException("range");
		}
		double num = c.X - p.X;
		double num2 = c.Z - p.Z;
		if (!double.IsFinite(num) || !double.IsFinite(num2) || Math.Sqrt(num * num + num2 * num2) > range)
		{
			return null;
		}
		if (heading)
		{
			double num3 = Math.Sin(p.Yaw);
			double num4 = Math.Cos(p.Yaw);
			double num5 = num * num4 - num2 * num3;
			num2 = num * num3 + num2 * num4;
			num = num5;
		}
		return (num / range * radius, (0.0 - num2) / range * radius);
	}

	public static Pose? Telemetry(byte[] packet)
	{
		if (packet.Length != 324 || BitConverter.ToInt32(packet, 0) != 1)
		{
			return null;
		}
		float num = BitConverter.ToSingle(packet, 244);
		float num2 = BitConverter.ToSingle(packet, 248);
		float num3 = BitConverter.ToSingle(packet, 252);
		float num4 = BitConverter.ToSingle(packet, 56);
		if (!FinitePosition(num, num2, num3, 2000000.0) || !float.IsFinite(num4) || !(Math.Abs(num4) <= 100f))
		{
			return null;
		}
		return new Pose(num, num2, num3, num4);
	}

	public static MapCamera? Camera(byte[] packet, ulong address)
	{
		if (CameraRejection(packet) != null)
		{
			return null;
		}
		return new MapCamera(address, BitConverter.ToSingle(packet), BitConverter.ToSingle(packet, 4), BitConverter.ToSingle(packet, 8), BitConverter.ToSingle(packet, 32), BitConverter.ToSingle(packet, 36), BitConverter.ToSingle(packet, 40));
	}

	public static string? CameraRejection(byte[] packet)
	{
		byte[] packet2 = packet;
		if (packet2.Length < 96)
		{
			return "header.truncated";
		}
		double[] array = Enumerable.Range(0, 11).Select((Func<int, double>)((int i) => BitConverter.ToSingle(packet2, checked(i * 4)))).ToArray();
		if (!array.All(double.IsFinite))
		{
			return "header.nonfinite";
		}
		if (!FinitePosition(array[0], array[1], array[2]))
		{
			return "header.position";
		}
		if (Math.Abs(array[0] - array[4]) > 0.05 || Math.Abs(array[2] - array[6]) > 0.05 || array[5] >= array[1])
		{
			return "header.target";
		}
		if (Math.Abs(array[3] - 1.0) > 0.01 || Math.Abs(array[7] - 1.0) > 0.01)
		{
			return "header.homogeneous";
		}
		if (array[8] < 640.0 || array[8] > 16384.0 || array[9] < 480.0 || array[9] > 16384.0)
		{
			return "header.viewport_dimensions";
		}
		if (array[10] < 0.25 || array[10] > 8.0)
		{
			return "header.viewport_aspect";
		}
		if (Math.Abs(array[1] - array[0]) < 1.0 && Math.Abs(array[1] - array[2]) < 1.0)
		{
			return "header.not_overhead";
		}
		return null;
	}

	public static bool ValidMatrix(float[] m, MapCamera c)
	{
		if (m.Length != 16 || !m.All(float.IsFinite))
		{
			return false;
		}
		double num = c.X * (double)m[3] + c.Z * (double)m[11] + (double)m[15];
		if (num <= 1E-06)
		{
			return false;
		}
		double value = (c.X * (double)m[0] + c.Z * (double)m[8] + (double)m[12]) / num;
		double value2 = (c.X * (double)m[1] + c.Z * (double)m[9] + (double)m[13]) / num;
		double num2 = (double)m[0] / num;
		double num3 = (double)m[9] / num;
		if (Math.Abs((double)m[7] / num) > 1E-08 && Math.Abs((num + c.Y * (double)m[7]) / num) > 0.05)
		{
			return false;
		}
		if (Math.Abs(value) < 0.008 && Math.Abs(value2) < 0.008 && num2 > 5E-06 && num2 < 0.02 && num3 > 5E-06 && num3 < 0.02 && Math.Abs((double)m[1] / num) < num2 * 0.02 && Math.Abs((double)m[8] / num) < num3 * 0.02 && Math.Abs((double)m[3] / num) < 1E-08 && Math.Abs((double)m[11] / num) < 1E-08)
		{
			return Math.Abs(num2 * c.EffectiveAspect / num3 - 1.0) < 0.03;
		}
		return false;
	}

	public static IReadOnlyList<Crate> Filter(IEnumerable<Crate> crates, int min, int max)
	{
		if (min <= max)
		{
			return crates.Where((Crate c) => c.Level >= min && c.Level <= max).ToArray();
		}
		return Array.Empty<Crate>();
	}
}
