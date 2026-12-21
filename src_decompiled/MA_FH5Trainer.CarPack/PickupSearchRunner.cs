using System;

namespace MA_FH5Trainer.CarPack;

internal sealed class PickupSearchRunner
{
	private readonly PickupSearchPolicy _policy;

	public PickupSearchRunner(PickupSearchPolicy policy)
	{
		_policy = policy;
	}

	public PickupSearchRunResult Run(Func<PickupScanResult> directed, Func<PickupSearchDecision, Func<bool>, PickupScanResult> global, Func<double> now, bool force = false)
	{
		Func<double> now2 = now;
		PickupScanResult pickupScanResult = directed();
		_policy.ObserveDirected(pickupScanResult.ValidCrates, pickupScanResult.Complete, now2());
		PickupSearchDecision decision = _policy.Decide(now2(), force);
		if (!decision.Full)
		{
			return new PickupSearchRunResult(decision, pickupScanResult, null);
		}
		PickupScanResult pickupScanResult2 = global(decision, () => !_policy.CanStopFallback(now2(), decision.Reason));
		if (pickupScanResult2.Complete)
		{
			_policy.CompleteGlobal(pickupScanResult2.ValidCrates, now2());
		}
		return new PickupSearchRunResult(decision, pickupScanResult, pickupScanResult2);
	}
}
