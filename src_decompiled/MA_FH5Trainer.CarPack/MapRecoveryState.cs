using System.Linq;

namespace MA_FH5Trainer.CarPack;

internal sealed class MapRecoveryState
{
	private readonly object _gate = new object();

	private int _width;

	private int _height;

	private int _generation;

	private int _revision;

	private int _scanEpoch;

	private double _fastUntil;

	private string _frames = "";

	public int Generation
	{
		get
		{
			lock (_gate)
			{
				return _generation;
			}
		}
	}

	public int Revision
	{
		get
		{
			lock (_gate)
			{
				return _revision;
			}
		}
	}

	public int ScanEpoch
	{
		get
		{
			lock (_gate)
			{
				return _scanEpoch;
			}
		}
	}

	public double Aspect
	{
		get
		{
			lock (_gate)
			{
				return (_height > 0) ? ((double)_width / (double)_height) : 0.0;
			}
		}
	}

	public bool UpdateWindow(int width, int height, double now)
	{
		checked
		{
			lock (_gate)
			{
				if (width <= 0 || height <= 0 || (width == _width && height == _height))
				{
					return false;
				}
				_width = width;
				_height = height;
				_generation++;
				_revision++;
				_scanEpoch++;
				_fastUntil = now + 8.0;
				_frames = "";
				return true;
			}
		}
	}

	public void Request(double now)
	{
		checked
		{
			lock (_gate)
			{
				_revision++;
				_scanEpoch++;
				_fastUntil = now + 8.0;
			}
		}
	}

	public bool ObserveFrames(ulong[] addresses, double now)
	{
		string text = string.Join(",", addresses.Distinct().Order());
		checked
		{
			lock (_gate)
			{
				if (text == _frames)
				{
					return false;
				}
				_frames = text;
				_revision++;
				_fastUntil = now + 8.0;
				return true;
			}
		}
	}

	public double DelaySeconds(double now)
	{
		lock (_gate)
		{
			return (now < _fastUntil) ? 0.08 : 0.25;
		}
	}
}
