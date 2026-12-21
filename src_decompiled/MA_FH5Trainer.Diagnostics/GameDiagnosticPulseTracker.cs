namespace MA_FH5Trainer.Diagnostics;

internal static class GameDiagnosticPulseTracker
{
	private static GameDiagnosticPulseMetrics speed = new GameDiagnosticPulseMetrics();

	private static GameDiagnosticPulseMetrics brake = new GameDiagnosticPulseMetrics();

	public static void Reset()
	{
		speed = new GameDiagnosticPulseMetrics();
		brake = new GameDiagnosticPulseMetrics();
	}

	public static void Record(string name, double end, double duration, bool ok)
	{
		((name == "speed") ? speed : brake).Record(end, duration, ok);
	}

	public static object Capture(double now)
	{
		return new
		{
			speed = speed.Drain(now),
			brake = brake.Drain(now),
			clock = "process_monotonic_ms",
			scope = "protected_WriteMemory_call_only; gap includes idle/key-up periods; one-second aggregation"
		};
	}
}
