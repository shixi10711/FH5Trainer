using System;
using System.Globalization;
using System.Linq;

namespace MA_FH5Trainer.CarPack;

public sealed record MapFrame(MapCamera Camera, ulong MatrixAddress, float[] Matrix, double SampledAt)
{
	public (double X, double Y)? Project(double x, double z, double width, double height)
	{
		if (Matrix.Length != 16 || width <= 0.0 || height <= 0.0)
		{
			return null;
		}
		float[] matrix = Matrix;
		double num = x * (double)matrix[3] + z * (double)matrix[11] + (double)matrix[15];
		if (!double.IsFinite(num) || num <= 1E-06)
		{
			return null;
		}
		MapViewportArea mapViewportArea = Geometry.MapViewport(width, height, Camera);
		if (mapViewportArea == null)
		{
			return null;
		}
		double num2 = mapViewportArea.X + ((x * (double)matrix[0] + z * (double)matrix[8] + (double)matrix[12]) / num + 1.0) * mapViewportArea.Width / 2.0;
		double num3 = mapViewportArea.Y + (1.0 - (x * (double)matrix[1] + z * (double)matrix[9] + (double)matrix[13]) / num) * mapViewportArea.Height / 2.0;
		if (!double.IsFinite(num2) || !double.IsFinite(num3))
		{
			return null;
		}
		return (num2, num3);
	}

	public string Signature()
	{
		float denominator = (((double)Math.Abs(Matrix[15]) < 1E-09) ? 1f : Matrix[15]);
		return string.Join(";", new int[8] { 0, 1, 3, 8, 9, 11, 12, 13 }.Select((int i) => Math.Round(Matrix[i] / denominator, 9).ToString("R", CultureInfo.InvariantCulture)));
	}
}
