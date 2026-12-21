using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MA_FH5Trainer.CarPack;

internal sealed class MarkerSurface : FrameworkElement
{
	private double _renderScale = 1.0;

	private ScaleTransform _renderTransform = new ScaleTransform(1.0, 1.0);

	private readonly Dictionary<string, FormattedText> _labels = new Dictionary<string, FormattedText>();

	private static readonly BitmapSource[] Badges = Enumerable.Range(1, 10).Select((Func<int, BitmapSource>)delegate(int level)
	{
		BitmapFrame bitmapFrame = BitmapFrame.Create(new Uri($"pack://application:,,,/CarPack/Assets/Levels/Level_{level}.png"), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
		bitmapFrame.Freeze();
		return bitmapFrame;
	}).ToArray();

	private static readonly Brush[] Levels = new Brush[11]
	{
		Brushes.Transparent,
		Brushes.LightGray,
		Brushes.LightGreen,
		Brushes.SeaGreen,
		Brushes.SkyBlue,
		Brushes.DeepSkyBlue,
		Brushes.Plum,
		Brushes.Violet,
		Brushes.Orange,
		Brushes.Gold,
		Brushes.Coral
	};

	private static readonly Pen GuideOutline = FrozenPen(Color.FromArgb(180, 0, 0, 0), 4.0);

	private static readonly Pen GuideStroke = FrozenPen(Color.FromArgb(230, byte.MaxValue, 210, 72), 1.8);

	public IReadOnlyList<Crate> Crates { get; set; } = Array.Empty<Crate>();


	public IReadOnlyList<Crate> GuideCrates { get; set; } = Array.Empty<Crate>();


	public bool ShowHighestGuides { get; set; }

	public Pose? Pose { get; set; }

	public MapFrame? Frame { get; set; }

	public bool Radar { get; set; } = true;


	public bool CoordinatePreview { get; set; }

	public bool HeadingUp { get; set; } = true;


	public double Range { get; set; } = 1500.0;


	public double RenderScale
	{
		get
		{
			return _renderScale;
		}
		set
		{
			if (!double.IsFinite(value) || value <= 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!(Math.Abs(value - _renderScale) < 1E-09))
			{
				_renderScale = value;
				_renderTransform = new ScaleTransform(value, value);
				_renderTransform.Freeze();
				InvalidateVisual();
			}
		}
	}

	private static Pen FrozenPen(Color color, double width)
	{
		Pen pen = new Pen(new SolidColorBrush(color), width);
		pen.Freeze();
		return pen;
	}

	private FormattedText Text(string value, Brush brush, int size = 12)
	{
		string key = value + brush?.ToString() + size;
		if (_labels.TryGetValue(key, out FormattedText value2))
		{
			return value2;
		}
		value2 = new FormattedText(value, CultureInfo.GetCultureInfo("zh-CN"), FlowDirection.LeftToRight, new Typeface("Microsoft YaHei UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
		if (_labels.Count < 400)
		{
			_labels[key] = value2;
		}
		return value2;
	}

	protected override void OnRender(DrawingContext dc)
	{
		base.OnRender(dc);
		dc.PushTransform(_renderTransform);
		try
		{
			DrawContents(dc, base.ActualWidth / _renderScale, base.ActualHeight / _renderScale);
		}
		finally
		{
			dc.Pop();
		}
	}

	private void DrawContents(DrawingContext dc, double w, double h)
	{
		if (w <= 0.0 || h <= 0.0)
		{
			return;
		}
		if (Radar)
		{
			double num = Math.Min(w, h) / 2.0 - 24.0;
			Point point = new Point(w / 2.0, h / 2.0);
			dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(210, 18, 23, 29)), new Pen(new SolidColorBrush(Color.FromRgb(76, 87, 100)), 1.0), point, num + 14.0, num + 14.0);
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(100, 144, 158, 176)), 1.0);
			dc.DrawEllipse(null, pen, point, num, num);
			dc.DrawEllipse(null, pen, point, num / 2.0, num / 2.0);
			dc.DrawLine(pen, new Point(point.X - num, point.Y), new Point(point.X + num, point.Y));
			dc.DrawLine(pen, new Point(point.X, point.Y - num), new Point(point.X, point.Y + num));
			dc.DrawText(Text($"{Range:0} m", Brushes.LightGray, 11), new Point(point.X - 25.0, point.Y + num + 3.0));
			dc.DrawText(Text(HeadingUp ? "车头朝上" : "北向朝上", Brushes.LightGray, 11), new Point(10.0, 4.0));
			if (!(Pose == null))
			{
				dc.DrawEllipse(Brushes.White, null, point, 4.0, 4.0);
				dc.DrawLine(new Pen(Brushes.White, 2.0), point, new Point(point.X, point.Y - 13.0));
				{
					foreach (Crate crate in Crates)
					{
						(double, double)? tuple = Geometry.Radar(crate, Pose, num, Range, HeadingUp);
						if (tuple.HasValue)
						{
							Point center = new Point(point.X + tuple.Value.Item1, point.Y + tuple.Value.Item2);
							dc.DrawEllipse(Levels[Math.Clamp(crate.Level, 1, 10)], null, center, 6.0, 6.0);
							dc.DrawText(Text(crate.Level.ToString(), Brushes.White, 11), new Point(center.X + 7.0, center.Y - 9.0));
						}
					}
					return;
				}
			}
			dc.DrawText(Text("等待 Data Out", Brushes.LightGray), new Point(point.X - 50.0, point.Y - 8.0));
		}
		else if (CoordinatePreview)
		{
			dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(18, 23, 29)), null, new Rect(0.0, 0.0, w, h));
			List<(double, double)> list = Crates.Select((Crate c) => (X: c.X, Z: c.Z)).ToList();
			if (Pose != null)
			{
				list.Add((Pose.X, Pose.Z));
			}
			if (list.Count == 0)
			{
				dc.DrawText(Text("进入淘汰之王后显示车包分布", Brushes.LightGray), new Point(18.0, h / 2.0));
				return;
			}
			double num2 = list.Min<(double, double)>(((double X, double Z) p) => p.X) - 200.0;
			double num3 = list.Max<(double, double)>(((double X, double Z) p) => p.X) + 200.0;
			double num4 = list.Min<(double, double)>(((double X, double Z) p) => p.Z) - 200.0;
			double num5 = list.Max<(double, double)>(((double X, double Z) p) => p.Z) + 200.0;
			foreach (Crate crate2 in Crates)
			{
				double x = 20.0 + (crate2.X - num2) / (num3 - num2) * (w - 40.0);
				double y = 20.0 + (num5 - crate2.Z) / (num5 - num4) * (h - 40.0);
				Badge(dc, crate2, new Point(x, y), name: false);
			}
			if (Pose != null)
			{
				dc.DrawEllipse(Brushes.White, null, new Point(20.0 + (Pose.X - num2) / (num3 - num2) * (w - 40.0), 20.0 + (num5 - Pose.Z) / (num5 - num4) * (h - 40.0)), 4.0, 4.0);
			}
		}
		else
		{
			if (!(Frame != null))
			{
				return;
			}
			IReadOnlyList<CrateGuide> readOnlyList2;
			if (!ShowHighestGuides)
			{
				IReadOnlyList<CrateGuide> readOnlyList = Array.Empty<CrateGuide>();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = Geometry.HighestCrateGuides(GuideCrates, Frame, Pose, w, h);
			}
			IReadOnlyList<CrateGuide> readOnlyList3 = readOnlyList2;
			MapViewportArea mapViewportArea = Geometry.MapViewport(w, h, Frame.Camera);
			if (mapViewportArea == null)
			{
				return;
			}
			dc.PushClip(new RectangleGeometry(new Rect(mapViewportArea.X, mapViewportArea.Y, mapViewportArea.Width, mapViewportArea.Height)));
			foreach (CrateGuide item in readOnlyList3)
			{
				Point point2 = new Point(item.FromX, item.FromY);
				Point point3 = new Point(item.ToX, item.ToY);
				dc.DrawLine(GuideOutline, point2, point3);
				dc.DrawLine(GuideStroke, point2, point3);
			}
			if (readOnlyList3.Count > 0 && Pose != null)
			{
				(double, double)? tuple2 = Frame.Project(Pose.X, Pose.Z, w, h);
				if (tuple2.HasValue)
				{
					(double, double) valueOrDefault = tuple2.GetValueOrDefault();
					if (valueOrDefault.Item1 >= 0.0 && valueOrDefault.Item1 <= w && valueOrDefault.Item2 >= 0.0 && valueOrDefault.Item2 <= h)
					{
						dc.DrawEllipse(GuideStroke.Brush, GuideOutline, new Point(valueOrDefault.Item1, valueOrDefault.Item2), 3.0, 3.0);
					}
				}
			}
			foreach (Crate item2 in Crates.Concat(readOnlyList3.Select((CrateGuide g) => g.Crate)).DistinctBy((Crate c) => c.Address))
			{
				(double, double)? tuple3 = Frame.Project(item2.X, item2.Z, w, h);
				if (tuple3.HasValue)
				{
					(double, double) valueOrDefault2 = tuple3.GetValueOrDefault();
					if (valueOrDefault2.Item1 >= 0.0 && valueOrDefault2.Item1 <= w && valueOrDefault2.Item2 >= 0.0 && valueOrDefault2.Item2 <= h)
					{
						Badge(dc, item2, new Point(valueOrDefault2.Item1, valueOrDefault2.Item2), name: true);
					}
				}
			}
			dc.Pop();
		}
	}

	private void Badge(DrawingContext dc, Crate c, Point p, bool name)
	{
		dc.DrawImage(Badges[checked(Math.Clamp(c.Level, 1, 10) - 1)], new Rect(p.X - 22.0, p.Y - 22.0, 44.0, 44.0));
		if (name)
		{
			FormattedText formattedText = Text(c.Car, Brushes.White, 11);
			Rect rectangle = new Rect(p.X + 23.0, p.Y - 10.0, formattedText.Width + 10.0, formattedText.Height + 4.0);
			dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(210, 18, 23, 29)), null, rectangle, 3.0, 3.0);
			dc.DrawText(formattedText, new Point(rectangle.X + 5.0, rectangle.Y + 2.0));
		}
	}
}
