using System;
using System.Diagnostics;

namespace MA_FH5Trainer.Diagnostics;

internal sealed class GameDiagnosticPulseMetrics
{
	internal sealed record Sample(long Attempts, long Failures, double TotalWriteMs, double MaxWriteMs, double MaxEndGapMs, double? LastEndAtMs, double? AgeMs, bool GapMayIncludeReleasedKeyTime);

	private readonly object gate = new object();

	private long attempts;

	private long failures;

	private double total;

	private double max;

	private double gap;

	private double? last;

	public static double NowMs => (double)Stopwatch.GetTimestamp() * 1000.0 / (double)Stopwatch.Frequency;

	public void Record(double endedAtMs, double durationMs, bool success)
	{
		if (!double.IsFinite(endedAtMs) || !double.IsFinite(durationMs) || durationMs < 0.0)
		{
			return;
		}
		checked
		{
			lock (gate)
			{
				attempts++;
				if (!success)
				{
					failures++;
				}
				total += durationMs;
				max = Math.Max(max, durationMs);
				double? num = last;
				if (num.HasValue)
				{
					double valueOrDefault = num.GetValueOrDefault();
					gap = Math.Max(gap, endedAtMs - valueOrDefault);
				}
				last = Math.Max(last.GetValueOrDefault(endedAtMs), endedAtMs);
			}
		}
	}

	public Sample Drain(double nowMs)
	{
		lock (gate)
		{
			long num = attempts;
			long num2 = failures;
			double totalWriteMs = total;
			double maxWriteMs = max;
			double maxEndGapMs = gap;
			double? lastEndAtMs = last;
			double? num3 = last;
			double? ageMs;
			if (num3.HasValue)
			{
				double valueOrDefault = num3.GetValueOrDefault();
				ageMs = Math.Max(0.0, nowMs - valueOrDefault);
			}
			else
			{
				ageMs = null;
			}
			Sample result = new Sample(num, num2, totalWriteMs, maxWriteMs, maxEndGapMs, lastEndAtMs, ageMs, GapMayIncludeReleasedKeyTime: true);
			attempts = (failures = 0L);
			total = (max = (gap = 0.0));
			return result;
		}
	}
}
