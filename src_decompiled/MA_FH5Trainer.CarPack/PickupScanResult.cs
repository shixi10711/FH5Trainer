namespace MA_FH5Trainer.CarPack;

internal sealed record PickupScanResult(bool Complete, int NamedPickups, int ValidCrates)
{
	public ulong ResumeAddress { get; init; }

	public long BytesRead { get; init; }

	public long BytesRequested { get; init; }

	public int ReadCalls { get; init; }

	public int ReadFailures { get; init; }

	public int PartialReads { get; init; }

	public int CandidateHeaders { get; init; }
}
