using System;

namespace MA_FH5Trainer.CarPack;

internal sealed class PickupSearchPolicy
{
	private readonly object _gate = new object();

	private readonly double _startedAt;

	private int _expected;

	private int _directed;

	private int _healthyProbes;

	private bool _probeComplete;

	private double _probeAt = double.NegativeInfinity;

	private double _lastFull;

	public int ExpectedCount
	{
		get
		{
			lock (_gate)
			{
				return _expected;
			}
		}
	}

	public PickupSearchPolicy(int expectedCount, double now)
	{
		_expected = Math.Clamp(expectedCount, 0, 1024);
		_startedAt = (_lastFull = now);
	}

	public void ObserveDirected(int count, bool complete, double now)
	{
		lock (_gate)
		{
			_directed = Math.Clamp(count, 0, 1024);
			_probeComplete = complete;
			_healthyProbes = ((complete && _expected > 0 && count >= _expected) ? ((!(now - _probeAt <= 2.0)) ? 1 : checked(_healthyProbes + 1)) : 0);
			_probeAt = now;
		}
	}

	public PickupSearchDecision Decide(double now, bool force = false)
	{
		lock (_gate)
		{
			if (force)
			{
				return D(full: true, "manual_rescan");
			}
			if (double.IsNegativeInfinity(_probeAt))
			{
				return D(now - _startedAt >= 0.5, "waiting_for_directed_probe");
			}
			if (now - _probeAt > 2.0 || !_probeComplete)
			{
				return D(full: true, "directed_stale_or_partial");
			}
			if (_expected == 0)
			{
				return D(full: true, "cold_no_coverage");
			}
			if (_directed == 0)
			{
				return D(full: true, "directed_miss");
			}
			if (_directed < _expected)
			{
				return D(full: true, "directed_incomplete");
			}
			if (_healthyProbes < 2)
			{
				return D(full: false, "warming_cache");
			}
			if (now - _lastFull >= 30.0)
			{
				return D(full: true, "periodic_refresh");
			}
			return D(full: false, "cached_healthy");
		}
		PickupSearchDecision D(bool full, string reason)
		{
			return new PickupSearchDecision(full, reason, _expected, _directed);
		}
	}

	public bool CanStopFallback(double now, string reason)
	{
		lock (_gate)
		{
			bool flag = ((reason == "periodic_refresh" || reason == "manual_rescan") ? true : false);
			return !flag && _expected > 0 && _probeComplete && now - _probeAt <= 2.0 && _healthyProbes >= 2 && _directed >= _expected;
		}
	}

	public void CompleteGlobal(int validCrates, double now)
	{
		lock (_gate)
		{
			if (validCrates > 0)
			{
				_expected = Math.Clamp(validCrates, 1, 1024);
			}
			_lastFull = now;
			_healthyProbes = 0;
		}
	}
}
