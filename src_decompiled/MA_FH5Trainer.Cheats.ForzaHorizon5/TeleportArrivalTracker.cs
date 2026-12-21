using System;
using System.Runtime.CompilerServices;
using MA_FH5Trainer.CarPack;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal sealed class TeleportArrivalTracker
{
	[CompilerGenerated]
	private float _003Cx_003EP;

	[CompilerGenerated]
	private float _003Cy_003EP;

	[CompilerGenerated]
	private float _003Cz_003EP;

	private double? _nearAt;

	public double LastHorizontalError { get; private set; }

	public TeleportArrivalTracker(float x, float y, float z)
	{
		_003Cx_003EP = x;
		_003Cy_003EP = y;
		_003Cz_003EP = z;
		LastHorizontalError = double.PositiveInfinity;
	}

	public bool Observe(byte[] position, double now)
	{
		if (position.Length != 12 || !double.IsFinite(now))
		{
			_nearAt = null;
			LastHorizontalError = double.PositiveInfinity;
			return false;
		}
		float num = BitConverter.ToSingle(position);
		float num2 = BitConverter.ToSingle(position, 4);
		float num3 = BitConverter.ToSingle(position, 8);
		if (!Geometry.FinitePosition(num, num2, num3))
		{
			_nearAt = null;
			LastHorizontalError = double.PositiveInfinity;
			return false;
		}
		LastHorizontalError = Math.Sqrt(Math.Pow(num - _003Cx_003EP, 2.0) + Math.Pow(num3 - _003Cz_003EP, 2.0));
		if (LastHorizontalError > 8.0 || Math.Abs(num2 - _003Cy_003EP) > 25f)
		{
			_nearAt = null;
			return false;
		}
		if (!_nearAt.HasValue || now < _nearAt)
		{
			_nearAt = now;
		}
		return now - _nearAt.Value >= 0.15;
	}
}
