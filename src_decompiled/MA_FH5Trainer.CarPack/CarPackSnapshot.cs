using System.Collections.Generic;

namespace MA_FH5Trainer.CarPack;

internal sealed record CarPackSnapshot(int Pid, IReadOnlyList<Crate> Crates, IReadOnlyList<MapFrame> Frames, Pose? Pose, string Message, string Telemetry, bool Scanning, int ViewportGeneration = 0);
