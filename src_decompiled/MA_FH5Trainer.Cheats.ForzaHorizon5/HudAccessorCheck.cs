namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal sealed record HudAccessorCheck(string check, string rva, int requested, int returned, string actualPrefix, string expectedPattern, int[] mismatchOffsets, string status);
