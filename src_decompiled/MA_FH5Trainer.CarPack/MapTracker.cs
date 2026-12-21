using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.CarPack;

public sealed class MapTracker
{
	private MapFrame? _frame;

	private double _seenAt = double.NegativeInfinity;

	private double _motionAt = double.NegativeInfinity;

	private readonly Dictionary<ulong, string> _previous = new Dictionary<ulong, string>();

	private Pose? _pose;

	private bool _baselineSeen;

	private bool _mapMotion;

	private double _windowAspect;

	public string LastReason { get; private set; } = "frames.none";


	public (MapFrame? Frame, bool MapActive) Update(IReadOnlyList<MapFrame> frames, Pose? pose, double now, double viewportAspect = 0.0)
	{
		if (viewportAspect > 0.0 && _windowAspect > 0.0 && Math.Abs(viewportAspect - _windowAspect) > 0.001)
		{
			_frame = null;
			_previous.Clear();
			_baselineSeen = false;
			_mapMotion = false;
		}
		_windowAspect = viewportAspect;
		int count = frames.Count;
		frames = frames.Where(delegate(MapFrame f)
		{
			double num4 = now - f.SampledAt;
			return num4 >= 0.0 && num4 <= 0.2;
		}).ToArray();
		LastReason = ((frames.Count != 0) ? "selection.ambiguous" : ((count > 0) ? "frames.stale" : "frames.none"));
		_baselineSeen |= frames.Any((MapFrame f) => Math.Abs(f.Camera.X) + Math.Abs(f.Camera.Z) < 0.001);
		List<MapFrame> list = new List<MapFrame>();
		using (IEnumerator<MapFrame> enumerator = frames.GetEnumerator())
		{
			ulong address;
			string text;
			for (; enumerator.MoveNext(); _previous[address] = text)
			{
				MapFrame current = enumerator.Current;
				address = current.Camera.Address;
				text = current.Signature();
				bool flag = Math.Abs(current.Camera.X) + Math.Abs(current.Camera.Z) < 0.001;
				bool num;
				if (!_previous.TryGetValue(address, out string value))
				{
					if (!_baselineSeen)
					{
						continue;
					}
					num = !flag;
				}
				else
				{
					num = value != text;
				}
				if (num)
				{
					list.Add(current);
				}
			}
		}
		int count2 = frames.Count;
		frames = frames.Where((MapFrame f) => Math.Abs(f.Camera.X) + Math.Abs(f.Camera.Z) >= 0.001 || _frame?.Camera.Address == f.Camera.Address).ToArray();
		if (count2 > 0 && frames.Count == 0)
		{
			LastReason = "camera.origin_only";
		}
		if (list.Count > 0)
		{
			_motionAt = now;
		}
		MapFrame mapFrame = list.FirstOrDefault((MapFrame f) => _frame?.Camera.Address == f.Camera.Address);
		if (mapFrame == null && list.Count == 1)
		{
			mapFrame = list[0];
		}
		if ((object)mapFrame == null)
		{
			mapFrame = frames.FirstOrDefault((MapFrame f) => _frame?.Camera.Address == f.Camera.Address);
		}
		if (mapFrame == null && frames.Count > 0 && frames.Select((MapFrame f) => f.Signature()).Distinct().Count() == 1)
		{
			mapFrame = frames[0];
		}
		if (mapFrame == null && frames.Count > 1 && viewportAspect > 0.0)
		{
			MapFrame[] array = frames.OrderBy((MapFrame f) => Math.Abs(f.Camera.EffectiveAspect - viewportAspect)).ToArray();
			double num2 = Math.Abs(array[0].Camera.EffectiveAspect - viewportAspect);
			double num3 = Math.Abs(array[1].Camera.EffectiveAspect - viewportAspect);
			if (num2 <= 0.03 && num3 - num2 > 0.03)
			{
				mapFrame = array[0];
			}
		}
		if (mapFrame != null)
		{
			if (_frame == null)
			{
				_mapMotion = true;
				_motionAt = now;
			}
			_frame = mapFrame;
			_seenAt = now;
		}
		else if (now - _seenAt > 0.15)
		{
			_frame = null;
		}
		bool flag2 = pose != null && _pose != null && (Math.Sqrt(Math.Pow(pose.X - _pose.X, 2.0) + Math.Pow(pose.Z - _pose.Z, 2.0)) > 0.1 || Math.Abs(pose.Yaw - _pose.Yaw) > 0.02);
		if (list.Count > 0)
		{
			_mapMotion = true;
		}
		else if (flag2 && now - _motionAt > 0.3)
		{
			_mapMotion = false;
		}
		_pose = pose;
		if (_frame != null)
		{
			LastReason = ((pose == null || _mapMotion) ? "projection.selected" : "map.inactive");
		}
		return (Frame: _frame, MapActive: pose == null || _mapMotion);
	}
}
