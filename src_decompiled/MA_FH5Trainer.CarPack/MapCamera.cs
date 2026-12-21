namespace MA_FH5Trainer.CarPack;

public sealed record MapCamera(ulong Address, double X, double Y, double Z, double Width, double Height, double ProjectionAspect = 0.0)
{
	public double EffectiveAspect => Width / Height;
}
