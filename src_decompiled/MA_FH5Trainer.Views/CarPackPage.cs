using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Configuration;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views;

internal sealed class CarPackPage : UserControl, IDisposable
{
	private CarPackService? _service;

	private readonly CheckBox _map = new CheckBox
	{
		Content = "游戏地图标记",
		IsChecked = true
	};

	private readonly CheckBox _radar = new CheckBox
	{
		Content = "游戏内雷达",
		IsChecked = true
	};

	private readonly CheckBox _heading = new CheckBox
	{
		Content = "雷达跟随车头",
		IsChecked = true
	};

	private readonly NumericUpDown _minimum = new NumericUpDown
	{
		Minimum = 1.0,
		Maximum = 10.0,
		Value = 1.0
	};

	private readonly NumericUpDown _maximum = new NumericUpDown
	{
		Minimum = 1.0,
		Maximum = 10.0,
		Value = 10.0
	};

	private readonly NumericUpDown _range = new NumericUpDown
	{
		Minimum = 100.0,
		Maximum = 20000.0,
		Value = 1500.0
	};

	private readonly NumericUpDown _port = new NumericUpDown
	{
		Minimum = 1024.0,
		Maximum = 65535.0,
		Value = 8000.0
	};

	private readonly HotKeyBox _mapKey = new HotKeyBox
	{
		HotKey = new HotKey(Key.F8)
	};

	private readonly HotKeyBox _radarKey = new HotKeyBox
	{
		HotKey = new HotKey(Key.F9)
	};

	private HotKey _appliedMapKey = new HotKey(Key.F8);

	private HotKey _appliedRadarKey = new HotKey(Key.F9);

	private readonly TextBlock _message = FeatureLibrary.Label("正在自动读取车包…");

	private readonly TextBlock _telemetry = FeatureLibrary.Label("Data Out：127.0.0.1:8000", 11.0, muted: true);

	private readonly TextBlock _count = FeatureLibrary.Label("车包 0 / 0", 12.0, muted: true);

	private readonly TextBlock _mapStatus = FeatureLibrary.Label("地图：等待游戏窗口和地图投影", 11.0, muted: true);

	private DateTime _lastMapLog = DateTime.MinValue;

	private string _lastMapState = "";

	private readonly MarkerSurface _preview = new MarkerSurface
	{
		Height = 280.0,
		Width = 260.0,
		Radar = true
	};

	private readonly DataGrid _table = new DataGrid
	{
		AutoGenerateColumns = false,
		IsReadOnly = true,
		CanUserAddRows = false,
		CanUserDeleteRows = false,
		HeadersVisibility = DataGridHeadersVisibility.Column,
		Height = 280.0,
		MinHeight = 180.0,
		EnableRowVirtualization = true,
		EnableColumnVirtualization = true,
		FrozenColumnCount = 3
	};

	private readonly ObservableCollection<CarPackRow> _rows = new ObservableCollection<CarPackRow>();

	private readonly DispatcherTimer _timer = new DispatcherTimer(DispatcherPriority.Background)
	{
		Interval = TimeSpan.FromMilliseconds(33.0)
	};

	private readonly DispatcherTimer _portRestart = new DispatcherTimer(DispatcherPriority.Background)
	{
		Interval = TimeSpan.FromMilliseconds(500.0)
	};

	private GameOverlay? _mapOverlay;

	private GameOverlay? _radarOverlay;

	private MapTracker _tracker = new MapTracker();

	private bool _mapDown;

	private bool _radarDown;

	private int _lastPid;

	private DateTime _lastPanel = DateTime.MinValue;

	private bool _disposed;

	private bool _teleporting;

	private bool _restoring;

	private int _activePort;

	private DateTime _statusUntil = DateTime.MinValue;

	private readonly Dictionary<HotKeyBox, Expander> _keyExpanders = new Dictionary<HotKeyBox, Expander>();

	private static string KeyFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "CarPackKeys.json");

	public CarPackPage()
	{
		LoadKeys();
		StackPanel stackPanel2 = (StackPanel)(base.Content = new StackPanel());
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		Button button = Button("重新扫描", delegate
		{
			StartReader();
			_service?.Rescan();
		});
		MainWindow instance = MainWindow.Instance;
		if (instance != null)
		{
			wrapPanel.Children.Add(new GameConnectionGuard(button, instance.ViewModel));
		}
		else
		{
			button.IsEnabled = false;
			wrapPanel.Children.Add(button);
		}
		wrapPanel.Children.Add(_count);
		stackPanel2.Children.Add(wrapPanel);
		WrapPanel wrapPanel2 = new WrapPanel();
		CheckBox[] array = new CheckBox[3] { _map, _radar, _heading };
		foreach (CheckBox checkBox in array)
		{
			checkBox.Margin = new Thickness(0.0, 0.0, 20.0, 10.0);
			checkBox.SetResourceReference(Control.ForegroundProperty, "TextBrush");
			wrapPanel2.Children.Add(checkBox);
		}
		stackPanel2.Children.Add(wrapPanel2);
		WrapPanel wrapPanel3 = new WrapPanel();
		Field(wrapPanel3, "最低等级", _minimum);
		Field(wrapPanel3, "最高等级", _maximum);
		Field(wrapPanel3, "雷达半径 / 米", _range);
		Field(wrapPanel3, "Data Out 端口", _port);
		stackPanel2.Children.Add(wrapPanel3);
		WrapPanel wrapPanel4 = new WrapPanel();
		KeySetting(wrapPanel4, "地图标记快捷键", _mapKey);
		KeySetting(wrapPanel4, "雷达快捷键", _radarKey);
		stackPanel2.Children.Add(wrapPanel4);
		stackPanel2.Children.Add(_message);
		_message.Margin = new Thickness(0.0, 8.0, 0.0, 6.0);
		stackPanel2.Children.Add(_telemetry);
		stackPanel2.Children.Add(_mapStatus);
		TextBlock textBlock = FeatureLibrary.Label("注意：雷达显示需要在游戏设置 → 抬头辅助与显示 → 拉到最底部 → 开启 Data Out，IP 为 127.0.0.1，端口与上方一致。地图标记会在游戏前台、检测到有效地图投影时显示；首次打开地图可拖动一下。", 11.0, muted: true);
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 14.0);
		textBlock.LineHeight = 19.0;
		stackPanel2.Children.Add(textBlock);
		_table.Columns.Add(new DataGridTextColumn
		{
			Header = "等级",
			Binding = new Binding("Level"),
			Width = 44.0
		});
		_table.Columns.Add(new DataGridTextColumn
		{
			Header = "车型",
			Binding = new Binding("Car"),
			Width = new DataGridLength(1.0, DataGridLengthUnitType.Star),
			MinWidth = 120.0
		});
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Button));
		frameworkElementFactory.SetValue(ContentControl.ContentProperty, "瞬移到车辆位置");
		frameworkElementFactory.SetValue(FrameworkElement.StyleProperty, Application.Current.FindResource("SocksButton"));
		frameworkElementFactory.SetValue(Control.PaddingProperty, new Thickness(6.0, 4.0, 6.0, 4.0));
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(2.0));
		frameworkElementFactory.SetValue(Control.FontSizeProperty, 11.0);
		frameworkElementFactory.AddHandler(ButtonBase.ClickEvent, (RoutedEventHandler)async delegate(object sender, RoutedEventArgs _)
		{
			if (sender is Button { DataContext: CarPackRow dataContext })
			{
				await TeleportRow(dataContext);
			}
		});
		_table.Columns.Add(new DataGridTemplateColumn
		{
			Header = "瞬移",
			Width = 138.0,
			CellTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			}
		});
		(string, string, double)[] array2 = new(string, string, double)[3]
		{
			("距离 / 米", "Distance", 78.0),
			("X", "X", 78.0),
			("Z", "Z", 78.0)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			var (header, path, pixels) = array2[i];
			_table.Columns.Add(new DataGridTextColumn
			{
				Header = header,
				Binding = new Binding(path),
				Width = new DataGridLength(pixels)
			});
		}
		_table.ItemsSource = _rows;
		_table.SetResourceReference(Control.ForegroundProperty, "TextBrush");
		_table.SetResourceReference(Control.BackgroundProperty, "PanelBg");
		_table.SetResourceReference(DataGrid.RowBackgroundProperty, "PanelBg");
		_table.SetResourceReference(DataGrid.AlternatingRowBackgroundProperty, "FieldBg");
		Grid grid = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition(),
				new ColumnDefinition
				{
					Width = new GridLength(280.0)
				}
			}
		};
		StackPanel stackPanel3 = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		stackPanel3.Children.Add(FeatureLibrary.Label("车包列表", 12.0, muted: true));
		MainWindow instance2 = MainWindow.Instance;
		Border border = ((instance2 == null) ? new Border
		{
			Child = _table,
			IsEnabled = false
		} : new GameConnectionGuard(_table, instance2.ViewModel));
		border.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		stackPanel3.Children.Add(border);
		grid.Children.Add(stackPanel3);
		StackPanel element = new StackPanel
		{
			Children = 
			{
				(UIElement)FeatureLibrary.Label("雷达预览", 12.0, muted: true),
				(UIElement)_preview
			}
		};
		Grid.SetColumn(element, 1);
		grid.Children.Add(element);
		stackPanel2.Children.Add(grid);
		base.Loaded += delegate
		{
			StartReader();
		};
		_port.ValueChanged += delegate
		{
			if (!_restoring && _service != null)
			{
				_portRestart.Stop();
				_portRestart.Start();
			}
		};
		_portRestart.Tick += delegate
		{
			_portRestart.Stop();
			StartReader();
		};
		_timer.Tick += delegate
		{
			Tick();
		};
		_timer.Start();
	}

	private static Button Button(string name, Action action)
	{
		Action action2 = action;
		Button button = new Button();
		button.Content = name;
		button.Margin = new Thickness(0.0, 0.0, 10.0, 8.0);
		button.Style = (Style)Application.Current.FindResource("SocksButton");
		button.Click += delegate
		{
			action2();
		};
		return button;
	}

	private void StartReader()
	{
		if (!_disposed && !App.IsUiSmoke)
		{
			int num = checked((int)_port.Value.GetValueOrDefault(8000.0));
			if (_service == null || _activePort != num)
			{
				_service?.Dispose();
				HideOverlays();
				_rows.Clear();
				_tracker = new MapTracker();
				_lastPid = 0;
				_service = new CarPackService();
				_activePort = num;
				_service.Start(num);
			}
		}
	}

	private static void Field(Panel panel, string label, NumericUpDown number)
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 16.0, 12.0)
		};
		stackPanel.Children.Add(FeatureLibrary.Label(label, 11.0, muted: true));
		number.Width = 126.0;
		number.Height = 33.0;
		number.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		number.SetResourceReference(Control.BackgroundProperty, "FieldBg");
		number.SetResourceReference(Control.ForegroundProperty, "TextBrush");
		stackPanel.Children.Add(number);
		panel.Children.Add(stackPanel);
	}

	private void KeySetting(Panel parent, string label, HotKeyBox box)
	{
		HotKeyBox box2 = box;
		string label2 = label;
		Expander expander = new Expander
		{
			Header = label2 + " (" + box2.HotKey?.ToString() + ") · 设置",
			Margin = new Thickness(0.0, 0.0, 18.0, 8.0),
			FontSize = 11.0,
			Style = (Style)Application.Current.FindResource("SocksExpander")
		};
		_keyExpanders[box2] = expander;
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		box2.Width = 130.0;
		box2.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		wrapPanel.Children.Add(box2);
		wrapPanel.Children.Add(Button("保存", delegate
		{
			HotKey hotKey = box2.HotKey ?? new HotKey(Key.None);
			HotKey hotKey2 = ((box2 == _mapKey) ? _appliedRadarKey : _appliedMapKey);
			if (hotKey.Key != 0 && ((hotKey.Key == hotKey2.Key && hotKey.ModifierKeys == hotKey2.ModifierKeys) || HotkeysManager.CheckExists(hotKey.Key, hotKey.ModifierKeys)))
			{
				_message.Text = "这个快捷键已被其他功能使用";
			}
			else
			{
				if (box2 == _mapKey)
				{
					_appliedMapKey = hotKey;
				}
				else
				{
					_appliedRadarKey = hotKey;
				}
				_message.Text = label2 + "：" + hotKey;
				expander.Header = label2 + " (" + hotKey?.ToString() + ") · 设置";
				expander.IsExpanded = false;
				SaveKeys();
			}
		}));
		expander.Content = wrapPanel;
		parent.Children.Add(expander);
	}

	private static bool IsDown(HotKey? hotkey)
	{
		if (hotkey != null && hotkey.Key != 0 && GameWindow.Down(KeyInterop.VirtualKeyFromKey(hotkey.Key)))
		{
			return Keyboard.Modifiers == hotkey.ModifierKeys;
		}
		return false;
	}

	private void LoadKeys()
	{
		if (App.IsUiSmoke || !File.Exists(KeyFile))
		{
			return;
		}
		try
		{
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(KeyFile));
			if (dictionary != null && Enum.TryParse<Key>(dictionary.GetValueOrDefault("map"), out var result) && Enum.IsDefined(result) && Enum.TryParse<ModifierKeys>(dictionary.GetValueOrDefault("mapModifiers"), out var result2) && Enum.TryParse<Key>(dictionary.GetValueOrDefault("radar"), out var result3) && Enum.IsDefined(result3) && Enum.TryParse<ModifierKeys>(dictionary.GetValueOrDefault("radarModifiers"), out var result4))
			{
				_appliedMapKey = new HotKey(result, result2);
				_appliedRadarKey = new HotKey(result3, result4);
				_mapKey.HotKey = _appliedMapKey;
				_radarKey.HotKey = _appliedRadarKey;
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
		{
		}
	}

	private void SaveKeys()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(KeyFile));
			File.WriteAllText(KeyFile, JsonSerializer.Serialize(new Dictionary<string, string>
			{
				{
					"map",
					_appliedMapKey.Key.ToString()
				},
				{
					"mapModifiers",
					_appliedMapKey.ModifierKeys.ToString()
				},
				{
					"radar",
					_appliedRadarKey.Key.ToString()
				},
				{
					"radarModifiers",
					_appliedRadarKey.ModifierKeys.ToString()
				}
			}));
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			_message.Text = "快捷键已应用，但未能保存：" + ex.Message;
		}
	}

	internal bool UsesShortcut(HotKey key)
	{
		HotKey key2 = key;
		if (key2.Key != 0)
		{
			return new HotKey[2] { _appliedMapKey, _appliedRadarKey }.Any((HotKey k) => k.Key == key2.Key && k.ModifierKeys == key2.ModifierKeys);
		}
		return false;
	}

	internal Pose? PlayerPose(int pid)
	{
		CarPackSnapshot carPackSnapshot = _service?.Snapshot;
		if ((object)carPackSnapshot == null || carPackSnapshot.Pid != pid)
		{
			return null;
		}
		return carPackSnapshot.Pose;
	}

	internal RadarSettings CaptureConfiguration()
	{
		return checked(new RadarSettings
		{
			Running = true,
			Map = _map.IsChecked.GetValueOrDefault(),
			Radar = _radar.IsChecked.GetValueOrDefault(),
			Heading = _heading.IsChecked.GetValueOrDefault(),
			Minimum = (int)_minimum.Value.GetValueOrDefault(1.0),
			Maximum = (int)_maximum.Value.GetValueOrDefault(10.0),
			Range = (int)_range.Value.GetValueOrDefault(1500.0),
			Port = (int)_port.Value.GetValueOrDefault(8000.0),
			MapKey = new ShortcutSettings(_appliedMapKey.Key.ToString(), _appliedMapKey.ModifierKeys.ToString()),
			RadarKey = new ShortcutSettings(_appliedRadarKey.Key.ToString(), _appliedRadarKey.ModifierKeys.ToString())
		});
	}

	internal void RestoreConfiguration(RadarSettings settings, bool activate)
	{
		_restoring = true;
		try
		{
			_map.IsChecked = settings.Map;
			_radar.IsChecked = settings.Radar;
			_heading.IsChecked = settings.Heading;
			_minimum.Value = Math.Clamp(settings.Minimum, 1, 10);
			_maximum.Value = Math.Clamp(settings.Maximum, 1, 10);
			_range.Value = Math.Clamp(settings.Range, 100, 20000);
			_port.Value = Math.Clamp(settings.Port, 1024, 65535);
			_appliedMapKey = Decode(settings.MapKey, Key.F8);
			_appliedRadarKey = Decode(settings.RadarKey, Key.F9);
			_mapKey.HotKey = _appliedMapKey;
			_radarKey.HotKey = _appliedRadarKey;
			_keyExpanders[_mapKey].Header = "地图标记快捷键 (" + _appliedMapKey?.ToString() + ") · 设置";
			_keyExpanders[_radarKey].Header = "雷达快捷键 (" + _appliedRadarKey?.ToString() + ") · 设置";
		}
		finally
		{
			_restoring = false;
		}
		if (base.IsLoaded)
		{
			StartReader();
		}
		static HotKey Decode(ShortcutSettings? key, Key fallback)
		{
			if (!(key != null) || !Enum.TryParse<Key>(key.Key, out var result) || !Enum.IsDefined(result) || !Enum.TryParse<ModifierKeys>(key.Modifiers, out var result2))
			{
				return new HotKey(fallback);
			}
			return new HotKey(result, result2);
		}
	}

	private void Tick()
	{
		if (_service == null)
		{
			return;
		}
		CarPackSnapshot snapshot = _service.Snapshot;
		if (_lastPid != snapshot.Pid)
		{
			_lastPid = snapshot.Pid;
			_tracker = new MapTracker();
		}
		IReadOnlyList<Crate> readOnlyList = checked(Geometry.Filter(snapshot.Crates, (int)_minimum.Value.GetValueOrDefault(1.0), (int)_maximum.Value.GetValueOrDefault(10.0)));
		GameWindow.Rect rect;
		bool flag = GameWindow.Foreground(snapshot.Pid, out rect);
		bool flag2 = IsDown(_appliedMapKey);
		bool flag3 = IsDown(_appliedRadarKey);
		if (flag && flag2 && !_mapDown)
		{
			_map.IsChecked = !_map.IsChecked.GetValueOrDefault();
		}
		if (flag && flag3 && !_radarDown)
		{
			_radar.IsChecked = !_radar.IsChecked.GetValueOrDefault();
		}
		_mapDown = flag2;
		_radarDown = flag3;
		checked
		{
			if (flag && _service.SetViewport(rect.Right - rect.Left, rect.Bottom - rect.Top))
			{
				_tracker = new MapTracker();
			}
			IReadOnlyList<MapFrame> readOnlyList3;
			if (snapshot.ViewportGeneration != _service.ViewportGeneration)
			{
				IReadOnlyList<MapFrame> readOnlyList2 = Array.Empty<MapFrame>();
				readOnlyList3 = readOnlyList2;
			}
			else
			{
				readOnlyList3 = snapshot.Frames;
			}
			IReadOnlyList<MapFrame> frames = readOnlyList3;
			(MapFrame, bool) tuple = _tracker.Update(frames, snapshot.Pose, _service.Now, _service.ViewportAspect);
			string text = ((!_map.IsChecked.GetValueOrDefault()) ? "地图：标记已关闭" : ((!flag) ? "地图：等待游戏前台" : ((tuple.Item2 && tuple.Item1 != null) ? "地图：正在显示车包标记" : "地图：等待有效投影，请打开地图并拖动一下")));
			DateTime utcNow = DateTime.UtcNow;
			if ((text != _lastMapState && utcNow - _lastMapLog >= TimeSpan.FromSeconds(1.0)) || utcNow - _lastMapLog >= TimeSpan.FromSeconds(5.0))
			{
				StartupDiagnostics.Stage("carpack.map.state", $"pid={snapshot.Pid}; foreground={flag}; aspect={_service.ViewportAspect:0.000}; crates={snapshot.Crates.Count}; frames={snapshot.Frames.Count}; telemetry={snapshot.Pose != null}; mapEnabled={_map.IsChecked.GetValueOrDefault()}; active={tuple.Item2}; selected={tuple.Item1 != null}; state={text}");
				_lastMapLog = utcNow;
				_lastMapState = text;
				GameDiagnostics.Publish("map.presentation", new
				{
					pid = snapshot.Pid,
					foreground = flag,
					window = new
					{
						left = rect.Left,
						top = rect.Top,
						width = rect.Right - rect.Left,
						height = rect.Bottom - rect.Top
					},
					aspect = _service.ViewportAspect,
					viewportGeneration = _service.ViewportGeneration,
					snapshotGeneration = snapshot.ViewportGeneration,
					selectionReason = ((snapshot.ViewportGeneration == _service.ViewportGeneration) ? _tracker.LastReason : "viewport.generation_pending"),
					renderViewport = ((tuple.Item1 == null) ? null : Geometry.MapViewport(rect.Right - rect.Left, rect.Bottom - rect.Top, tuple.Item1.Camera)),
					totalCrates = snapshot.Crates.Count,
					filteredCrates = readOnlyList.Count,
					minimumLevel = _minimum.Value,
					maximumLevel = _maximum.Value,
					range = _range.Value,
					mapEnabled = _map.IsChecked.GetValueOrDefault(),
					radarEnabled = _radar.IsChecked.GetValueOrDefault(),
					headingUp = _heading.IsChecked.GetValueOrDefault(),
					mapActive = tuple.Item2,
					shouldRenderMap = (flag && _map.IsChecked.GetValueOrDefault() && tuple.Item2 && tuple.Item1 != null),
					shouldRenderRadar = (flag && _radar.IsChecked.GetValueOrDefault() && snapshot.Pose != null),
					pose = snapshot.Pose,
					frames = snapshot.Frames.Count,
					selected = ((tuple.Item1 == null) ? null : new
					{
						camera = tuple.Item1.Camera,
						matrixAddress = $"0x{tuple.Item1.MatrixAddress:X}",
						matrix = tuple.Item1.Matrix,
						ageMs = (_service.Now - tuple.Item1.SampledAt) * 1000.0
					}),
					scanning = snapshot.Scanning
				});
			}
			if (flag)
			{
				int num = rect.Right - rect.Left;
				int num2 = rect.Bottom - rect.Top;
				OverlayMetrics overlayMetrics = Geometry.OverlayLayout(num, num2);
				if (_map.IsChecked.GetValueOrDefault() && tuple.Item2 && tuple.Item1 != null)
				{
					if (_mapOverlay == null)
					{
						_mapOverlay = new GameOverlay(radar: false);
					}
					_mapOverlay.Surface.Crates = readOnlyList;
					_mapOverlay.Surface.GuideCrates = snapshot.Crates;
					_mapOverlay.Surface.Frame = tuple.Item1;
					_mapOverlay.Surface.Pose = snapshot.Pose;
					_mapOverlay.Place(rect.Left, rect.Top, num, num2, overlayMetrics.Scale);
				}
				else
				{
					_mapOverlay?.Hide();
				}
				if (_radar.IsChecked.GetValueOrDefault() && snapshot.Pose != null)
				{
					if (_radarOverlay == null)
					{
						_radarOverlay = new GameOverlay(radar: true);
					}
					SetRadar(_radarOverlay.Surface, readOnlyList, snapshot.Pose);
					_radarOverlay.Place(rect.Left + overlayMetrics.RadarLeft, rect.Top + overlayMetrics.RadarTop, overlayMetrics.RadarSize, overlayMetrics.RadarSize, overlayMetrics.Scale);
				}
				else
				{
					_radarOverlay?.Hide();
				}
			}
			else
			{
				HideOverlays();
			}
			if (!(DateTime.UtcNow - _lastPanel < TimeSpan.FromMilliseconds(200.0)) && base.IsVisible)
			{
				_lastPanel = DateTime.UtcNow;
				if (!_teleporting && DateTime.UtcNow >= _statusUntil)
				{
					_message.Text = snapshot.Message;
				}
				_telemetry.Text = snapshot.Telemetry;
				_count.Text = $"车包 {readOnlyList.Count} / {snapshot.Crates.Count}";
				_mapStatus.Text = text;
				SetRadar(_preview, readOnlyList, snapshot.Pose);
				_preview.InvalidateVisual();
				if (!_teleporting)
				{
					UpdateRows(snapshot, readOnlyList);
				}
			}
		}
	}

	private void UpdateRows(CarPackSnapshot snapshot, IReadOnlyList<Crate> crates)
	{
		CarPackSnapshot snapshot2 = snapshot;
		Crate[] array = (from c in crates
			orderby c.Level descending, c.Car, c.Address
			select c).ToArray();
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				Crate crate = array[i];
				CarPackRow carPackRow = _rows.FirstOrDefault((CarPackRow r) => r.Pid == snapshot2.Pid && r.Crate.Address == crate.Address);
				if (carPackRow == null)
				{
					carPackRow = new CarPackRow(snapshot2.Pid, crate);
					_rows.Insert(i, carPackRow);
				}
				else
				{
					int num = _rows.IndexOf(carPackRow);
					if (num != i)
					{
						_rows.Move(num, i);
					}
				}
				carPackRow.Update(crate, snapshot2.Pose);
			}
			while (_rows.Count > array.Length)
			{
				_rows.RemoveAt(_rows.Count - 1);
			}
		}
	}

	private async Task TeleportRow(CarPackRow row)
	{
		if (_disposed || _teleporting || App.IsUiSmoke)
		{
			return;
		}
		MainWindow main = MainWindow.Instance;
		CarPackSnapshot carPackSnapshot = _service?.Snapshot;
		Crate crate = row.Crate;
		if (main == null || !main.ViewModel.Attached || main.ViewModel.TargetPid != row.Pid || carPackSnapshot?.Pid != row.Pid)
		{
			_message.Text = "请先连接游戏，等待车包读取完成";
			_statusUntil = DateTime.UtcNow.AddSeconds(4.0);
			return;
		}
		if (!carPackSnapshot.Crates.Any((Crate c) => c.Address == crate.Address && c.Level == crate.Level && c.Car == crate.Car))
		{
			_message.Text = "该车包已消失或变化，请重新选择";
			_statusUntil = DateTime.UtcNow.AddSeconds(4.0);
			return;
		}
		_teleporting = true;
		_table.IsEnabled = false;
		_message.Text = "正在瞬移至 " + crate.Car + "，请返回游戏驾驶画面…";
		main.ReportOperationStatus(_message.Text);
		try
		{
			string text = await MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>().TeleportToCrate(row.Pid, carPackSnapshot.Pose, crate);
			main.ReportOperationStatus(text);
			if (!_disposed)
			{
				_message.Text = text;
			}
		}
		catch (Exception ex)
		{
			StartupDiagnostics.Failure("teleport.crate.failed", ex);
			main.ReportOperationStatus("瞬移失败：" + ex.Message);
			if (!_disposed)
			{
				_message.Text = "瞬移失败：" + ex.Message;
			}
		}
		finally
		{
			_teleporting = false;
			_statusUntil = DateTime.UtcNow.AddSeconds(5.0);
			if (!_disposed)
			{
				_table.IsEnabled = true;
			}
		}
	}

	private void SetRadar(MarkerSurface surface, IReadOnlyList<Crate> crates, Pose? pose)
	{
		surface.Crates = crates;
		surface.Pose = pose;
		surface.HeadingUp = _heading.IsChecked.GetValueOrDefault();
		surface.Range = _range.Value.GetValueOrDefault(1500.0);
	}

	private void HideOverlays()
	{
		_mapOverlay?.Hide();
		_radarOverlay?.Hide();
	}

	public void Dispose()
	{
		_disposed = true;
		_timer.Stop();
		_portRestart.Stop();
		_service?.Dispose();
		_mapOverlay?.Close();
		_radarOverlay?.Close();
	}
}
