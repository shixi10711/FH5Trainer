namespace MA_FH5Trainer.CarPack;

internal sealed record PickupSearchRunResult(PickupSearchDecision Decision, PickupScanResult Directed, PickupScanResult? Global);
