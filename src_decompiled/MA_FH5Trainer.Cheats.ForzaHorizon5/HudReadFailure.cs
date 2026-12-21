namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal sealed record HudReadFailure(string phase, string address, string rva, int requested, int returned, int? nativeError, string? exceptionType);
