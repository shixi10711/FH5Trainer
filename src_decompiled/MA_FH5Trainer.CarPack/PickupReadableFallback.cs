using System;

namespace MA_FH5Trainer.CarPack;

internal sealed class PickupReadableFallback
{
	private ulong _resume;

	private double _next;

	public PickupScanResult? Run(PickupScanResult resident, Func<ulong, long, Func<bool>, PickupScanResult> scan, Func<double> now)
	{
		Func<double> now2 = now;
		if (!resident.Complete || resident.ValidCrates > 0 || now2() < _next)
		{
			return null;
		}
		double started = now2();
		PickupScanResult pickupScanResult = scan(_resume, 67108864L, () => now2() - started < 2.0);
		_resume = (pickupScanResult.Complete ? 0 : pickupScanResult.ResumeAddress);
		_next = now2() + (pickupScanResult.Complete ? 15.0 : 0.75);
		return pickupScanResult;
	}
}
