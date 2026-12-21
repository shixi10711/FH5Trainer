namespace MA_FH5Trainer.CarPack;

internal sealed record PickupSearchDecision(bool Full, string Reason, int ExpectedCount, int DirectedCount);
