using System;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal sealed record HudDiscoveryReport
{
	public string reason { get; init; } = "not_completed";


	public string profile { get; init; } = "legacy";


	public string searchScope { get; init; } = "legacy_entry";


	public string? functionRva { get; init; }

	public int functionSize { get; init; }

	public string? entryPrefix { get; init; }

	public string[] contextRejections { get; init; } = Array.Empty<string>();


	public HudAccessorCheck[] accessorChecks { get; init; } = Array.Empty<HudAccessorCheck>();


	public string platform { get; init; } = "unknown";


	public string selectedAddress { get; init; } = "0x0";


	public uint? peTimestamp { get; init; }

	public uint? peImageSize { get; init; }

	public int executableSections { get; init; }

	public long sectionBytesVisited { get; init; }

	public long bytesExamined { get; init; }

	public int candidateCount { get; init; }

	public string[] candidateRvas { get; init; } = Array.Empty<string>();


	public int contextVerifiedCount { get; init; }

	public int contextRejectedCount { get; init; }

	public int contextReadFailureCount { get; init; }

	public string[] contextVerifiedRvas { get; init; } = Array.Empty<string>();


	public bool searchComplete { get; init; }

	public bool stoppedAfterAmbiguity { get; init; }

	public int readCalls { get; init; }

	public long requestedBytes { get; init; }

	public int readFailureCount { get; init; }

	public int headerReadFailures { get; init; }

	public int fallbackChunks { get; init; }

	public int unrecoveredPageReads { get; init; }

	public HudReadFailure[] readFailures { get; init; } = Array.Empty<HudReadFailure>();


	public string? exceptionType { get; init; }

	public double elapsedMs { get; init; }
}
