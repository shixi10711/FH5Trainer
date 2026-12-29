using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Cheats;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Configuration;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.Resources.Theme;
using MA_FH5Trainer.ViewModels.Windows;
using MA_FH5Trainer.Views.SubPages.SelfVehicle;
using MahApps.Metro.Controls;
using SocksAuth;

namespace MA_FH5Trainer.Views.Windows;

public class MainWindow : MetroWindow, IComponentConnector
{
	private readonly FeatureLibrary _library;

	private CarPackPage? _carpack;

	private bool _carpackAttached;

	private RadarSettings? _pendingRadar;

	private CarPackPage Carpack => _carpack ??= new CarPackPage();

	private readonly SettingsStore _settingsStore;

	private SavedSettings? _savedSettings;

	private int _configurationGeneration;

	private bool _closed;

	private int _group = -1;

	private int _section = -1;

	private bool _navigating;

	private readonly DispatcherTimer _gameNoticeTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(3.0)
	};

	private readonly DispatcherTimer _diagnosticTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(1.0)
	};

	private long _lastDiagnosticTick = Stopwatch.GetTimestamp();

	private int _diagnosticTicks;

	internal Button ThemeButton;

	internal Button SaveAllButton;

	internal TextBlock TrainerVersionLabel;

	internal StackPanel NavigationPanel;

	internal TextBlock EnglishHeading;

	internal TextBlock PageHeading;

	internal TextBlock PageDescription;

	internal WrapPanel SectionPanel;

	internal ScrollViewer PageScroll;

	internal StackPanel ContentPanel;

	internal Grid FeatureGrid;

	internal TextBlock FooterMessage;

	internal Border GameRequiredNotice;

	private bool _contentLoaded;

	public static MainWindow? Instance { get; private set; }

	public MainWindowViewModel ViewModel { get; }

	public Theming Theming => MA_FH5Trainer.Resources.Theme.Theming.GetInstance();

	internal Pose? PlayerPose => Carpack.PlayerPose(ViewModel.TargetPid);

	private static void VerifyMatrixDiagnosticSmoke()
	{
		byte[] bytes = new byte[20480];
		(int, float)[] array = new(int, float)[11]
		{
			(0, 100f),
			(4, 500f),
			(8, 200f),
			(12, 1f),
			(16, 100f),
			(20, 0f),
			(24, 200f),
			(28, 1f),
			(32, 2560f),
			(36, 1600f),
			(40, 1.7777778f)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, value2) = array[i];
			Put(checked(8192 + num), value2);
		}
		float[] array2 = new float[16]
		{
			0.001f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.0016f,
			0f, 0f, -0.1f, -0.32f, 0f, 1f
		};
		array2.SelectMany(BitConverter.GetBytes).ToArray().CopyTo(bytes, 7936);
		nint num2 = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, num2, bytes.Length);
			using ReadOnlyGameMemory readOnlyGameMemory = new ReadOnlyGameMemory(System.Environment.ProcessId);
			CarPackReader carPackReader = new CarPackReader(readOnlyGameMemory);
			ulong num3 = checked((ulong)num2 + 8192);
			if (carPackReader.ReadMap(num3, 0.0) == null || carPackReader.ReadMap(num3, 1.0) == null)
			{
				throw new InvalidOperationException("真实目标比例未通过修复后的矩阵校验。");
			}
			array2[9] = 0.0017777778f;
			array2[13] = -16f / 45f;
			array2.SelectMany(BitConverter.GetBytes).ToArray().CopyTo(bytes, 7936);
			Marshal.Copy(bytes, 0, num2, bytes.Length);
			if (carPackReader.ReadMap(num3, 6.0) != null)
			{
				throw new InvalidOperationException("只匹配旧声明、不匹配目标尺寸的矩阵未被拒绝。");
			}
			File.WriteAllText(Path.Combine(App.SmokeDirectory, "matrix-diagnostic-smoke.json"), JsonSerializer.Serialize(new
			{
				ProcessId = readOnlyGameMemory.Pid,
				CameraAddress = $"0x{num3:X}",
				ExpectedOffsetFromCamera = -256,
				ExpectedAcceptedAspect = 1.6,
				ExpectedRejectedAspect = 1.7777778,
				ExpectedRejection = "projection.aspect",
				ExpectedSampleGroups = 2,
				MaximumCandidatesPerGroup = 12,
				GameMemoryWrites = 0
			}));
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
		}
		void Put(int at, float value)
		{
			BitConverter.GetBytes(value).CopyTo(bytes, at);
		}
	}

	private void VerifyMapViewportSmoke()
	{
		VerifyMatrixDiagnosticSmoke();
		float[] array = new float[16]
		{
			0.001f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.0016f,
			0f, 0f, -0.1f, -0.32f, 0f, 1f
		};
		MapFrame mapFrame = new MapFrame(new MapCamera(10uL, 100.0, 500.0, 200.0, 2560.0, 1600.0, 1.7777778), 20uL, array, 0.0);
		if (!MA_FH5Trainer.CarPack.Geometry.ValidMatrix(array, mapFrame.Camera))
		{
			throw new InvalidOperationException("有效的 16:10 目标比例相机被拒绝。");
		}
		MarkerSurface markerSurface = new MarkerSurface();
		markerSurface.Width = 1280.0;
		markerSurface.Height = 800.0;
		markerSurface.RenderScale = 2.0 / 3.0;
		markerSurface.Radar = false;
		markerSurface.ShowHighestGuides = true;
		markerSurface.Frame = mapFrame;
		markerSurface.Pose = new Pose(100.0, 0.0, 200.0, 0.0);
		markerSurface.Crates = new _003C_003Ez__ReadOnlyArray<Crate>(new Crate[2]
		{
			new Crate(1uL, 100.0, 0.0, 200.0, 10, "测试车辆"),
			new Crate(2uL, 600.0, 0.0, 400.0, 9, "地图车包")
		});
		markerSurface.GuideCrates = new _003C_003Ez__ReadOnlySingleElementList<Crate>(new Crate(3uL, 100.0, 0.0, 2000.0, 10, "边界连线"));
		MarkerSurface markerSurface2 = markerSurface;
		markerSurface2.Measure(new Size(1280.0, 800.0));
		markerSurface2.Arrange(new Rect(0.0, 0.0, 1280.0, 800.0));
		markerSurface2.UpdateLayout();
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(1280, 800, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(markerSurface2);
		byte[] array2 = new byte[4096000];
		renderTargetBitmap.CopyPixels(array2, 5120, 0);
		int num = 0;
		bool flag = false;
		checked
		{
			for (int i = 0; i < 800; i++)
			{
				for (int j = 0; j < 1280; j++)
				{
					if (array2[(i * 1280 + j) * 4 + 3] != 0)
					{
						if (i == 0)
						{
							flag = true;
						}
						num++;
					}
				}
			}
			if (num < 100)
			{
				throw new InvalidOperationException("16:10 画布未绘制测试车包。");
			}
			if (!flag)
			{
				throw new InvalidOperationException("16:10 地图仍被错误裁剪为 16:9 黑边。");
			}
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
			using FileStream stream = File.Create(Path.Combine(App.SmokeDirectory, "地图16比10居中视口.png"));
			pngBitmapEncoder.Save(stream);
		}
	}

	internal bool IsCarpackShortcut(HotKey key)
	{
		return Carpack.UsesShortcut(key);
	}

	internal void NotifyGameRequired()
	{
		FooterMessage.Text = "请先打开游戏";
		GameRequiredNotice.Visibility = Visibility.Visible;
		_gameNoticeTimer.Stop();
		_gameNoticeTimer.Start();
	}

	internal void ReportOperationStatus(string text, string stage = "teleport.status")
	{
		FooterMessage.Text = text;
		StartupDiagnostics.Stage(stage, text);
	}

	public MainWindow()
	{
		Instance = this;
		ViewModel = new MainWindowViewModel();
		base.DataContext = this;
		InitializeComponent();
		ApplyBranding();
		TrainerVersionLabel.Text = "修改器版本 " + typeof(MainWindow).Assembly.GetName().Version.ToString(3);
		if (App.IsUiSmoke)
		{
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.Left = -10000.0;
			base.Top = -10000.0;
			base.ShowActivated = false;
		}
		_library = new FeatureLibrary(ViewModel);
		_library.PrepareHotkeys();
		_settingsStore = new SettingsStore(App.IsUiSmoke ? Path.Combine(App.SmokeDirectory, "settings.json") : Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "settings.json"));
		if (!App.IsUiSmoke)
		{
			_savedSettings = _settingsStore.Load();
			RestoreSavedParameters(radar: true);
			if (_settingsStore.Error != null)
			{
				FooterMessage.Text = "配置读取失败：" + _settingsStore.Error;
			}
		}
		AddNavigation("车包与雷达", "\uE7C5", -1, selected: true);
		base.Loaded += delegate
		{
			ApplyBrandingVisual(this);
			base.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (!_closed)
				{
					CarPackPage carpack = Carpack;
					if (_pendingRadar != null)
					{
						carpack.RestoreConfiguration(_pendingRadar, activate: true);
						_pendingRadar = null;
					}
					_carpackAttached = true;
					if (_group == -1 && !ContentPanel.Children.Contains(carpack))
					{
						ContentPanel.Children.Add(carpack);
					}
				}
				_ = InitializeViewModel();
			}), System.Windows.Threading.DispatcherPriority.Background);
		};
		checked
		{
			string[] array = new string[6] { "\uE804", "\uE90F", "\uE8C7", "\uE7C1", "\uE714", "\uE774" };
			for (int i = 0; i < _library.Groups.Count; i++)
			{
				AddNavigation(_library.Groups[i].Name, array[Math.Min(i, array.Length - 1)], i, selected: false);
			}
			Navigate(-1, -1);
			ViewModel.PropertyChanged += async delegate(object? _, PropertyChangedEventArgs e)
			{
				if (e.PropertyName == "Attached")
				{
					await ConnectionChanged();
				}
			};
			base.Loaded += async delegate
			{
				GamepadHotkeys.Start();
				if (App.IsUiSmoke)
				{
					await Smoke();
				}
				else
				{
					ViewModel.HotkeysEnabled = HotkeysManager.SetupSystemHook();
				}
			};
		}
		if (GameDiagnostics.Enabled)
		{
			_diagnosticTimer.Tick += delegate
			{
				long timestamp = Stopwatch.GetTimestamp();
				double totalMilliseconds = Stopwatch.GetElapsedTime(_lastDiagnosticTick, timestamp).TotalMilliseconds;
				_lastDiagnosticTick = timestamp;
				if (checked(++_diagnosticTicks) % 10 == 0 || totalMilliseconds > 1500.0)
				{
					RecordRuntimeSnapshot(totalMilliseconds);
				}
			};
			base.Loaded += delegate
			{
				_lastDiagnosticTick = Stopwatch.GetTimestamp();
				_diagnosticTimer.Start();
				base.Dispatcher.BeginInvoke(new Action(delegate
				{
					RecordRuntimeSnapshot(0.0);
				}), System.Windows.Threading.DispatcherPriority.Background);
			};
			base.Closed += delegate
			{
				_diagnosticTimer.Stop();
			};
		}
		_gameNoticeTimer.Tick += delegate
		{
			_gameNoticeTimer.Stop();
			GameRequiredNotice.Visibility = Visibility.Collapsed;
		};
		base.Closed += checked(delegate
		{
			_gameNoticeTimer.Stop();
			_closed = true;
			_configurationGeneration++;
			_library.Dispose();
			ViewModel.Close();
			_carpack?.Dispose();
			GamepadHotkeys.Stop();
			HotkeysManager.ShutdownSystemHook();
			Instance = null;
		});
	}

	private async Task InitializeViewModel()
	{
		try
		{
			await ViewModel.StartAsync();
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("game.attach.initial.failed", error);
		}
	}

	internal async Task InitializeFeaturesAfterAttachAsync()
	{
		try
		{
			await _library.PrepareAfterAttachAsync();
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("features.initial.attach.failed", error);
		}
	}

	private void RecordRuntimeSnapshot(double uiTickGapMs)
	{
		try
		{
			var ui = new
			{
				sampledAtUtc = DateTimeOffset.UtcNow,
				pid = ViewModel.TargetPid,
				attached = ViewModel.Attached,
				platform = ViewModel.PlatformText,
				gameVersion = ViewModel.VersionText,
				page = _group,
				section = _section,
				windowWidth = base.ActualWidth,
				windowHeight = base.ActualHeight,
				windowState = base.WindowState.ToString(),
				isActive = base.IsActive,
				lightTheme = Theming.IsLight,
				dpi = VisualTreeHelper.GetDpi(this).PixelsPerInchX,
				uiTickGapMs = uiTickGapMs,
				configurationGeneration = _configurationGeneration,
				features = _library.DiagnosticSummary(),
				radar = Carpack.CaptureConfiguration()
			};
			Task.Run(delegate
			{
				try
				{
					using Process process = Process.GetCurrentProcess();
					GameDiagnostics.Publish("runtime.snapshot", new
					{
						ui = ui,
						trainer = new
						{
							workingSetBytes = process.WorkingSet64,
							privateBytes = process.PrivateMemorySize64,
							cpuTimeMs = process.TotalProcessorTime.TotalMilliseconds,
							handles = process.HandleCount,
							threads = process.Threads.Count,
							managedBytes = GC.GetTotalMemory(forceFullCollection: false),
							gc0 = GC.CollectionCount(0),
							gc1 = GC.CollectionCount(1),
							gc2 = GC.CollectionCount(2),
							pendingWorkItems = ThreadPool.PendingWorkItemCount
						}
					});
				}
				catch (Exception error2)
				{
					StartupDiagnostics.Failure("runtime.snapshot.failed", error2);
				}
			});
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("runtime.snapshot.failed", error);
		}
	}

	private void RestoreSavedParameters(bool radar = false)
	{
		if (_savedSettings == null)
		{
			return;
		}
		_library.RestoreParameters(_savedSettings.Features);
		foreach (GlobalHotkey hotkey in ViewModel.Hotkeys)
		{
			if (_savedSettings.Hotkeys.TryGetValue(hotkey.Name, out ShortcutSettings value) && !(value == null) && Enum.TryParse<Key>(value.Key, out var result) && Enum.IsDefined(result) && Enum.TryParse<ModifierKeys>(value.Modifiers, out var result2) && (result2 & ~(ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Shift | ModifierKeys.Windows)) == 0)
			{
				hotkey.Key = result;
				hotkey.Modifier = result2;
				hotkey.Hotkey = new HotKey(result, result2);
				hotkey.GamepadCombo = GamepadHotkeys.Normalize(value.Gamepad);
			}
		}
		if (Theming.IsLight != _savedSettings.LightTheme)
		{
			Theming.Apply(_savedSettings.LightTheme);
		}
		ThemeButton.Content = (Theming.IsLight ? "深色主题" : "浅色主题");
		if (radar)
		{
			_pendingRadar = _savedSettings.Radar;
		}
		FooterMessage.Text = "已加载保存的配置，等待进入游戏后启用";
	}

	private async Task ConnectionChanged()
	{
		if (ViewModel.Attached)
		{
			_gameNoticeTimer.Stop();
			GameRequiredNotice.Visibility = Visibility.Collapsed;
			FooterMessage.Text = "已连接地平线5";
		}
		int generation;
		int pid;
		checked
		{
			generation = ++_configurationGeneration;
			_library.Reset();
			_library.CaptureConfiguration();
			RestoreSavedParameters();
			Navigate(_group, _section);
			if (App.IsUiSmoke || !ViewModel.Attached || _savedSettings == null || !_savedSettings.Features.Values.Any((FeatureSettings f) => f?.Enabled ?? false))
			{
				return;
			}
			pid = ViewModel.TargetPid;
			while (Current())
			{
				nuint localPlayerHookDetourAddress = MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>().LocalPlayerHookDetourAddress;
				if (localPlayerHookDetourAddress != 0 && MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<ulong>(localPlayerHookDetourAddress + 521) != 0L)
				{
					break;
				}
				await Task.Delay(300);
			}
			if (!Current())
			{
				return;
			}
			SaveAllButton.IsEnabled = false;
			FooterMessage.Text = "正在启用保存的功能配置…";
			try
			{
				(int, int) tuple = await _library.RestoreEnabled(_savedSettings.Features, Current);
				if (Current())
				{
					FooterMessage.Text = ((tuple.Item2 == 0) ? $"已恢复配置，启用 {tuple.Item1} 项功能" : $"已启用 {tuple.Item1} 项，{tuple.Item2} 项未能启用，请查看功能状态");
				}
			}
			finally
			{
				if (!_closed)
				{
					SaveAllButton.IsEnabled = true;
				}
			}
		}
		bool Current()
		{
			if (!_closed && generation == _configurationGeneration && ViewModel.Attached)
			{
				return ViewModel.TargetPid == pid;
			}
			return false;
		}
	}

	private void SaveAllButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			SavedSettings savedSettings = new SavedSettings
			{
				LightTheme = Theming.IsLight,
				Features = _library.CaptureConfiguration(),
				Hotkeys = ViewModel.Hotkeys.ToDictionary((GlobalHotkey k) => k.Name, (GlobalHotkey k) => new ShortcutSettings(k.Key.ToString(), k.Modifier.ToString(), string.IsNullOrEmpty(k.GamepadCombo) ? null : k.GamepadCombo)),
				Radar = Carpack.CaptureConfiguration()
			};
			_settingsStore.Save(savedSettings);
			_savedSettings = savedSettings;
			FooterMessage.Text = "全部配置已保存，下次启动自动复用并启用";
			GameDiagnostics.Publish("configuration.saved", new
			{
				features = savedSettings.Features.Count,
				enabled = (from f in savedSettings.Features
					where f.Value.Enabled
					select f.Key).ToArray(),
				hotkeys = savedSettings.Hotkeys.Count,
				radar = savedSettings.Radar
			});
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			FooterMessage.Text = "保存配置失败：" + ex.Message;
		}
	}

	internal void Navigate(int group, int section)
	{
		if (_navigating)
		{
			return;
		}
		_navigating = true;
		try
		{
			_group = group;
			_section = section;
			foreach (RadioButton item in NavigationPanel.Children.OfType<RadioButton>())
			{
				item.IsChecked = (int)item.Tag == group;
			}
			SectionPanel.Children.Clear();
			SectionPanel.Visibility = ((group < 0) ? Visibility.Collapsed : Visibility.Visible);
			FeatureGrid.Children.Clear();
			FeatureGrid.RowDefinitions.Clear();
			FeatureGrid.ColumnDefinitions.Clear();
			while (ContentPanel.Children.Count > 1)
			{
				ContentPanel.Children.RemoveAt(1);
			}
			FeatureGrid.Visibility = ((group < 0) ? Visibility.Collapsed : Visibility.Visible);
			if (group < 0)
			{
				EnglishHeading.Text = "CAR PACK & RADAR";
				PageHeading.Text = "车包与雷达";
				PageDescription.Text = "车包地图标记、雷达与等级筛选。";
				if (_carpack?.Parent is Panel panel)
				{
					panel.Children.Remove(_carpack);
				}
				if (_carpackAttached && _carpack != null)
				{
					ContentPanel.Children.Add(_carpack);
				}
				PageScroll.ScrollToTop();
				return;
			}
			FeatureGroup featureGroup = _library.Groups[group];
			EnglishHeading.Text = featureGroup.English;
			PageHeading.Text = featureGroup.Name;
			PageDescription.Text = featureGroup.Description;
			AddTab("全部功能", -1, section == -1);
			for (int i = 0; i < featureGroup.Sections.Count; i = checked(i + 1))
			{
				AddTab(featureGroup.Sections[i].Name, i, section == i);
			}
			FeatureGrid.ColumnDefinitions.Add(new ColumnDefinition());
			FeatureGrid.ColumnDefinitions.Add(new ColumnDefinition());
			FeatureSpec[] array = ((section < 0) ? featureGroup.Sections.SelectMany((FeatureSection s) => s.Items).ToArray() : featureGroup.Sections[section].Items.ToArray());
			for (int j = 0; j < array.Length; j = checked(j + 1))
			{
				if (j % 2 == 0)
				{
					FeatureGrid.RowDefinitions.Add(new RowDefinition
					{
						Height = GridLength.Auto
					});
				}
				Border element = _library.Card(array[j]);
				Grid.SetRow(element, j / 2);
				Grid.SetColumn(element, j % 2);
				FeatureGrid.Children.Add(element);
			}
			PageScroll.ScrollToTop();
		}
		finally
		{
			_navigating = false;
		}
	}

	private const string BrandTitle = "地平线5修改器";

	private void AddNavigation(string label, string glyph, int group, bool selected)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = glyph,
			FontFamily = new FontFamily("Segoe MDL2 Assets"),
			FontSize = 15.0,
			Width = 22.0,
			VerticalAlignment = VerticalAlignment.Center,
			TextAlignment = TextAlignment.Center
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = label,
			VerticalAlignment = VerticalAlignment.Center
		});
		RadioButton radioButton = new RadioButton
		{
			Content = stackPanel,
			Tag = group,
			GroupName = "MainNav",
			Style = (Style)FindResource("SocksNav"),
			IsChecked = selected,
			ToolTip = label
		};
		radioButton.Checked += delegate
		{
			Navigate(group, -1);
		};
		NavigationPanel.Children.Add(radioButton);
	}

	private void ApplyBranding()
	{
		base.Title = BrandTitle;
		if (FindName("LicenseDurationButton") is FrameworkElement licenseButton)
		{
			if (licenseButton.Parent is Panel panel)
			{
				panel.Children.Remove(licenseButton);
			}
			else
			{
				licenseButton.Visibility = Visibility.Collapsed;
			}
		}
		ApplyBrandingLogical(this);
	}

	private static void ApplyBrandingLogical(DependencyObject root)
	{
		List<DependencyObject> children = LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>().ToList();
		foreach (DependencyObject child in children)
		{
			ApplyBrandingImage(child);
			if (child is TextBlock textBlock && !ApplyBrandingText(textBlock))
			{
				continue;
			}
			ApplyBrandingLogical(child);
		}
	}

	private static void ApplyBrandingVisual(DependencyObject root)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(root, i);
			ApplyBrandingImage(child);
			if (child is TextBlock textBlock && !ApplyBrandingText(textBlock))
			{
				continue;
			}
			ApplyBrandingVisual(child);
		}
	}

	private static void ApplyBrandingImage(DependencyObject child)
	{
		if (child is not Image image || image.Source == null)
		{
			return;
		}
		string source = image.Source is BitmapImage bitmapImage && bitmapImage.UriSource != null
			? bitmapImage.UriSource.ToString()
			: image.Source.ToString();
		if (source.IndexOf("icon256.png", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return;
		}
		// 隐藏侧栏整个头部行（39x45 图标 + "FH5" 字样），保留标题栏的 24x28 程序图标
		if (image.Width != 39.0 || image.Height != 45.0)
		{
			return;
		}
		if (image.Parent is FrameworkElement header)
		{
			header.Visibility = Visibility.Collapsed;
		}
	}

	private static bool ApplyBrandingText(TextBlock textBlock)
	{
		string text = textBlock.Text;
		if (text == "地平线5 袜子修改器" || (text.StartsWith("地平线5 ", StringComparison.Ordinal) && text.EndsWith("修改器", StringComparison.Ordinal)))
		{
			textBlock.Text = BrandTitle;
			return true;
		}
		if (text.StartsWith("作者：", StringComparison.Ordinal))
		{
			textBlock.Text = "";
			textBlock.Visibility = Visibility.Collapsed;
			return false;
		}
		return true;
	}

	private void AddTab(string label, int section, bool selected)
	{
		RadioButton radioButton = new RadioButton
		{
			Content = label,
			GroupName = "Section",
			IsChecked = selected,
			Style = (Style)FindResource("SocksTab")
		};
		radioButton.Checked += delegate
		{
			Navigate(_group, section);
		};
		SectionPanel.Children.Add(radioButton);
	}

	private void ThemeButton_OnClick(object sender, RoutedEventArgs e)
	{
		Theming.Apply(!Theming.IsLight);
		ThemeButton.Content = (Theming.IsLight ? "深色主题" : "浅色主题");
	}

	private void WindowAction_OnClick(object sender, RoutedEventArgs e)
	{
		switch (((Button)sender).Tag as string)
		{
		case "1":
			SystemCommands.MinimizeWindow(this);
			break;
		case "2":
			base.WindowState = ((base.WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
			break;
		case "3":
			Close();
			break;
		}
	}

	private void TopBar_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!(e.OriginalSource is Button))
		{
			if (e.ClickCount == 2)
			{
				base.WindowState = ((base.WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
			}
			else if (e.LeftButton == MouseButtonState.Pressed)
			{
				DragMove();
			}
		}
	}

	private async Task Smoke()
	{
		_ = 11;
		checked
		{
			try
			{
				Directory.CreateDirectory(App.SmokeDirectory);
				await Task.Delay(250);
				if (TrainerVersionLabel.Text != "修改器版本 " + typeof(MainWindow).Assembly.GetName().Version.ToString(3))
				{
					throw new InvalidOperationException("界面修改器版本与本次发布版本不一致。");
				}
				UpdateLayout();
				if (PageVisuals(Carpack).OfType<Button>().Any((Button b) => object.Equals(b.Content, "启动读取")))
				{
					throw new InvalidOperationException("车包页仍需手动启动读取。");
				}
				DataGrid dataGrid = PageVisuals(Carpack).OfType<DataGrid>().Single();
				if (!dataGrid.Columns.Select((DataGridColumn c) => c.Header.ToString()).SequenceEqual<string>(new string[6] { "等级", "车型", "瞬移", "距离 / 米", "X", "Z" }))
				{
					throw new InvalidOperationException("车包表格缺少车型后的瞬移按钮列。");
				}
				if (PageVisuals(Carpack).OfType<TextBlock>().Any((TextBlock t) => t.Text.Contains("点击启动读取") || t.Text.Contains("叠加显示适用于窗口化") || t.Text == "车包坐标分布"))
				{
					throw new InvalidOperationException("车包页仍有已删除的说明或坐标分布图。");
				}
				MethodInfo methodInfo = typeof(CarPackPage).GetMethod("UpdateRows", BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new InvalidOperationException("车包表格刷新入口缺失。");
				Crate crate = new Crate(305418240uL, 120.0, 30.0, -540.0, 7, "测试车型");
				methodInfo.Invoke(Carpack, new object[2]
				{
					new CarPackSnapshot(1234, new _003C_003Ez__ReadOnlySingleElementList<Crate>(crate), Array.Empty<MapFrame>(), new Pose(0.0, 0.0, 0.0, 0.0), "", "", Scanning: false),
					new Crate[1] { crate }
				});
				UpdateLayout();
				object obj = dataGrid.Items[0];
				Button button = PageVisuals(dataGrid).OfType<Button>().Single((Button b) => object.Equals(b.Content, "瞬移到车辆位置"));
				if (button.DataContext != obj || button.IsEnabled)
				{
					throw new InvalidOperationException("行按钮未绑定车包或未连接游戏时仍可瞬移。");
				}
				Crate crate2 = crate with
				{
					X = 321.0
				};
				methodInfo.Invoke(Carpack, new object[2]
				{
					new CarPackSnapshot(1234, new _003C_003Ez__ReadOnlySingleElementList<Crate>(crate2), Array.Empty<MapFrame>(), null, "", "", Scanning: false),
					new Crate[1] { crate2 }
				});
				UpdateLayout();
				if (dataGrid.Items[0] != obj || (Crate)obj.GetType().GetProperty("Crate").GetValue(obj) != crate2)
				{
					throw new InvalidOperationException("车包刷新重建了操作按钮或沿用了旧坐标。");
				}
				Carpack.RestoreConfiguration(new RadarSettings
				{
					Running = false
				}, activate: true);
				if (!Carpack.CaptureConfiguration().Running)
				{
					throw new InvalidOperationException("旧配置仍可阻止车包自动读取。");
				}
				for (int i = 1; i <= 10; i++)
				{
					BitmapFrame bitmapFrame = BitmapFrame.Create(new Uri($"pack://application:,,,/CarPack/Assets/Levels/Level_{i}.png"), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
					if (bitmapFrame.PixelWidth != 175 || bitmapFrame.PixelHeight != 175)
					{
						throw new InvalidOperationException("车包图标资源尺寸不正确。");
					}
				}
				MarkerSurface markerSurface = new MarkerSurface
				{
					Radar = false,
					Width = 1000.0,
					Height = 360.0
				};
				markerSurface.Frame = new MapFrame(Matrix: new float[16]
				{
					0.002f,
					0f,
					0f,
					0f,
					0f,
					0f,
					0f,
					0f,
					0f,
					1f / 180f,
					0f,
					0f,
					0f,
					0f,
					0f,
					1f
				}, Camera: new MapCamera(1uL, 0.0, 500.0, 0.0, 1000.0, 360.0), MatrixAddress: 2uL, SampledAt: 0.0);
				markerSurface.Crates = (from level in Enumerable.Range(1, 10)
					select new Crate((ulong)level, unchecked(checked(level - 1) % 5) * 200 - 400, 0.0, (level <= 5) ? 80 : (-80), level, $"等级 {level}")).ToArray();
				Border border = new Border
				{
					Width = 1000.0,
					Height = 360.0,
					Background = new SolidColorBrush(Color.FromRgb(18, 23, 29)),
					Child = markerSurface
				};
				border.Measure(new Size(1000.0, 360.0));
				border.Arrange(new Rect(0.0, 0.0, 1000.0, 360.0));
				border.UpdateLayout();
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(1000, 360, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(border);
				PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
				pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
				using (FileStream stream = File.Create(Path.Combine(App.SmokeDirectory, "地图车包图标渲染.png")))
				{
					pngBitmapEncoder.Save(stream);
				}
				float[] guideMatrix = new float[16];
				guideMatrix[0] = 0.001f;
				guideMatrix[9] = 0.002f;
				guideMatrix[15] = 1f;
				Crate[] guideCrates = new Crate[3]
				{
					new Crate(1uL, -300.0, 0.0, 100.0, 10, "最高级别 A"),
					new Crate(2uL, 300.0, 0.0, 100.0, 10, "最高级别 B"),
					new Crate(3uL, 0.0, 0.0, -300.0, 9, "较低等级")
				};
				RenderTargetBitmap renderTargetBitmap2 = GuidePreview(enabled: true);
				RenderTargetBitmap bitmap2 = GuidePreview(enabled: false);
				if (!GoldAt(renderTargetBitmap2, 425, 275) || !GoldAt(renderTargetBitmap2, 575, 275) || GoldAt(renderTargetBitmap2, 500, 375) || GoldAt(bitmap2, 425, 275) || GoldAt(bitmap2, 575, 275))
				{
					throw new InvalidOperationException("最高等级并列车包的双连线未正确绘制，或错误连接了较低等级车包。");
				}
				PngBitmapEncoder pngBitmapEncoder2 = new PngBitmapEncoder();
				pngBitmapEncoder2.Frames.Add(BitmapFrame.Create(renderTargetBitmap2));
				using (FileStream stream2 = File.Create(Path.Combine(App.SmokeDirectory, "最高级别车包双连线.png")))
				{
					pngBitmapEncoder2.Save(stream2);
				}
				RenderTargetBitmap renderTargetBitmap3 = ScaledOverlay(radar: false, 0.5);
				RenderTargetBitmap renderTargetBitmap4 = ScaledOverlay(radar: false, 1.0);
				RenderTargetBitmap renderTargetBitmap5 = ScaledOverlay(radar: true, 0.5);
				RenderTargetBitmap renderTargetBitmap6 = ScaledOverlay(radar: true, 1.0);
				int num = LeftExtent(renderTargetBitmap3, 480, 270);
				int num2 = LeftExtent(renderTargetBitmap4, 960, 540);
				if (num < 5 || Math.Abs(num2 - 2 * num) > 2)
				{
					throw new InvalidOperationException("地图图标没有跟随游戏窗口同比缩放。");
				}
				int num3 = LeftExtent(renderTargetBitmap5, 80, 80);
				int num4 = LeftExtent(renderTargetBitmap6, 160, 160);
				if (num3 < 70 || Math.Abs(num4 - 2 * num3) > 2)
				{
					throw new InvalidOperationException("雷达绘制没有随窗口尺寸缩放。");
				}
				DrawingVisual drawingVisual = new DrawingVisual();
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					drawingContext.DrawRectangle(new SolidColorBrush(Color.FromRgb(18, 23, 29)), null, new Rect(0.0, 0.0, 700.0, 350.0));
					drawingContext.DrawImage(renderTargetBitmap5, new Rect(10.0, 10.0, 160.0, 160.0));
					drawingContext.DrawImage(renderTargetBitmap6, new Rect(190.0, 10.0, 320.0, 320.0));
					drawingContext.DrawImage(new CroppedBitmap(renderTargetBitmap3, new Int32Rect(450, 240, 60, 60)), new Rect(540.0, 20.0, 60.0, 60.0));
					drawingContext.DrawImage(new CroppedBitmap(renderTargetBitmap4, new Int32Rect(900, 480, 120, 120)), new Rect(540.0, 120.0, 120.0, 120.0));
				}
				RenderTargetBitmap renderTargetBitmap7 = new RenderTargetBitmap(700, 350, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap7.Render(drawingVisual);
				PngBitmapEncoder pngBitmapEncoder3 = new PngBitmapEncoder();
				pngBitmapEncoder3.Frames.Add(BitmapFrame.Create(renderTargetBitmap7));
				using (FileStream stream3 = File.Create(Path.Combine(App.SmokeDirectory, "雷达与图标随窗口缩放.png")))
				{
					pngBitmapEncoder3.Save(stream3);
				}
				string startupPage = PageHeading.Text;
				RadioButton[] sidebar = NavigationPanel.Children.OfType<RadioButton>().ToArray();
				if (_group != -1 || startupPage != "车包与雷达" || sidebar.Length != 7 || !sidebar[0].IsChecked.GetValueOrDefault() || Theming.IsLight)
				{
					throw new InvalidOperationException("启动页、导航顺序或默认主题不符合要求。");
				}
				ClickDisconnected(button);
				ClickDisconnected(PageVisuals(Carpack).OfType<Button>().Single((Button b) => object.Equals(b.Content, "重新扫描")));
				int num5 = Array.FindIndex(_library.Groups.ToArray(), (FeatureGroup g) => g.Sections.SelectMany((FeatureSection s) => s.Items).Any((FeatureSpec f) => f.Id == "weather"));
				int num6 = Array.FindIndex(_library.Groups[num5].Sections.ToArray(), (FeatureSection s) => s.Items.Any((FeatureSpec f) => f.Id == "weather"));
				Navigate(num5, num6);
				UpdateLayout();
				FeatureSpec feature = _library.Groups[num5].Sections[num6].Items.Single((FeatureSpec f) => f.Id == "weather");
				Page page = (Page)_library.Card(feature).DataContext;
				ToggleSwitch toggleSwitch = (ToggleSwitch)page.FindName("HoldWeather");
				ClickDisconnected(toggleSwitch);
				ClickDisconnected((Button)page.FindName("ApplyWeather"));
				if (toggleSwitch.IsOn || !ThemeButton.IsEnabled || !SaveAllButton.IsEnabled)
				{
					throw new InvalidOperationException("离线拦截开启了天气功能或禁用了软件设置。");
				}
				Capture(Path.Combine(App.SmokeDirectory, "未启动游戏_禁止开启提示.png"));
				Navigate(-1, -1);
				GlobalHotkey globalHotkey = ViewModel.Hotkeys.SingleOrDefault((GlobalHotkey k) => k.Name == "瞬移");
				if (globalHotkey == null || globalHotkey.Key != Key.F10 || globalHotkey.Modifier != 0)
				{
					throw new InvalidOperationException("瞬移缺少默认 F10 快捷键。");
				}
				int calls = 0;
				GlobalHotkey globalHotkey2 = new GlobalHotkey("按键行为检查", ModifierKeys.None, Key.F10, delegate
				{
					calls++;
				}, 250, canExecute: true);
				(typeof(GlobalHotkey).GetProperty("RepeatWhileHeld") ?? throw new InvalidOperationException("缺少单次按键模式。")).SetValue(globalHotkey2, false);
				MethodInfo methodInfo2 = typeof(GlobalHotkey).GetMethod("InvokeForPress") ?? throw new InvalidOperationException("缺少按键触发入口。");
				methodInfo2.Invoke(globalHotkey2, new object[1] { false });
				methodInfo2.Invoke(globalHotkey2, new object[1] { true });
				methodInfo2.Invoke(globalHotkey2, new object[1] { true });
				if (calls != 1)
				{
					throw new InvalidOperationException("长按 F10 会重复切换功能。");
				}
				globalHotkey2.CanExecute = false;
				methodInfo2.Invoke(globalHotkey2, new object[1] { false });
				if (calls != 1)
				{
					throw new InvalidOperationException("禁用快捷键仍执行了回调。");
				}
				ViewModel.Attached = true;
				FeatureSpec featureSpec = _library.Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items).Single((FeatureSpec f) => f.Id == "waypoint");
				Border border2 = _library.Card(featureSpec);
				Misc misc = (Misc)border2.DataContext;
				Button button2 = (Button)misc.FindName("TeleportButton");
				if (featureSpec.Name != "瞬移" || ((DockPanel)((StackPanel)border2.Child).Children[0]).Children.OfType<Border>().Any())
				{
					throw new InvalidOperationException("瞬移仍显示为开关功能。");
				}
				RoutedEventHandler value = (RoutedEventHandler)Delegate.CreateDelegate(typeof(RoutedEventHandler), misc, typeof(Misc).GetMethod("TeleportButton_OnClick", BindingFlags.Instance | BindingFlags.NonPublic));
				button2.Click -= value;
				int actions = 0;
				RoutedEventHandler value2 = delegate
				{
					actions++;
				};
				button2.Click += value2;
				MethodInfo keyEdge = typeof(HotkeysManager).GetMethod("DispatchKeyEdge", BindingFlags.Static | BindingFlags.NonPublic) ?? throw new InvalidOperationException("F10 仍依赖轮询按键，缺少按下/松开事件分发。");
				Edge(down: true, ModifierKeys.Shift);
				Edge(down: false);
				Edge(down: true);
				Edge(down: true);
				Edge(down: false);
				Edge(down: true);
				Edge(down: false);
				if (actions != 2)
				{
					throw new InvalidOperationException("F10 快速按下松开被漏掉、长按重复执行或修饰键筛选失效。");
				}
				actions = 0;
				try
				{
					GlobalHotkey globalHotkey3 = ViewModel.Hotkeys.Single((GlobalHotkey k) => k.Name == "瞬移");
					if (globalHotkey3.RepeatWhileHeld)
					{
						throw new InvalidOperationException("F10 未使用单次触发模式。");
					}
					globalHotkey3.InvokeForPress(repeated: false);
					globalHotkey3.InvokeForPress(repeated: true);
					globalHotkey3.InvokeForPress(repeated: false);
					if (actions != 2)
					{
						throw new InvalidOperationException("F10 没有每次按下执行一次瞬移。");
					}
					button2.IsEnabled = false;
					globalHotkey3.InvokeForPress(repeated: false);
					if (actions != 2)
					{
						throw new InvalidOperationException("忙碌时仍重复执行瞬移。");
					}
					button2.IsEnabled = true;
					FeatureSpec feature2 = _library.Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items).Single((FeatureSpec f) => f.Id == "time");
					MA_FH5Trainer.Views.SubPages.SelfVehicle.Environment obj2 = (MA_FH5Trainer.Views.SubPages.SelfVehicle.Environment)_library.Card(feature2).DataContext;
					NumericUpDown numericUpDown = (NumericUpDown)obj2.FindName("TimeBox");
					NumericUpDown numericUpDown2 = (NumericUpDown)obj2.FindName("MinuteBox");
					if (numericUpDown.Maximum != 23.0 || numericUpDown2.Maximum != 59.0 || numericUpDown.Minimum != 0.0 || numericUpDown2.Minimum != 0.0)
					{
						throw new InvalidOperationException("手动时间输入范围不符合 24 小时制。");
					}
					numericUpDown.Value = 23.0;
					numericUpDown2.Value = 59.0;
				}
				finally
				{
					button2.Click -= value2;
					button2.Click += value;
					ViewModel.Attached = false;
				}
				await VerifyConfiguration();
				GameOverlay gameOverlay = new GameOverlay(radar: true);
				gameOverlay.VerifyClickThrough();
				gameOverlay.Close();
				GameOverlay gameOverlay2 = new GameOverlay(radar: false);
				gameOverlay2.VerifyClickThrough();
				gameOverlay2.Close();
				for (int j = 0; j < _library.Groups.Count; j++)
				{
					sidebar[j + 1].IsChecked = true;
					UpdateLayout();
					if (_group != j || PageHeading.Text != _library.Groups[j].Name)
					{
						throw new InvalidOperationException("导航切换失败。");
					}
				}
				string folder = App.SmokeDirectory;
				Directory.CreateDirectory(folder);
				Navigate(5, -1);
				UpdateLayout();
				Capture(Path.Combine(folder, "世界探索_瞬移与24小时时间.png"));
				Navigate(1, -1);
				UpdateLayout();
				_library.VerifyRehostedBinding();
				Capture(Path.Combine(folder, "驾驶物理界面.png"));
				sidebar[0].IsChecked = true;
				UpdateLayout();
				if (_group != -1 || !ContentPanel.Children.Contains(Carpack))
				{
					throw new InvalidOperationException("车包页面切换失败。");
				}
				Capture(Path.Combine(folder, "车包雷达地图.png"));
				Capture(Path.Combine(folder, "深色界面.png"));
				Theming.Apply(light: true);
				ThemeButton.Content = "深色主题";
				UpdateLayout();
				Capture(Path.Combine(folder, "浅色界面.png"));
				Theming.Apply(light: false);
				VerifyMapViewportSmoke();
				var value3 = new
				{
					Title = base.Title,
					TrainerVersion = TrainerVersionLabel.Text,
					OriginalLevelIconsVerified = 10,
					StartupPage = startupPage,
					SidebarEntries = sidebar.Select((RadioButton b) => b.ToolTip?.ToString()),
					Categories = new string[1] { "车包与雷达" }.Concat(_library.Groups.Select((FeatureGroup g) => g.Name)),
					MappedFeatureCards = _library.CardCount,
					InlineHotkeys = ViewModel.Hotkeys.Select((GlobalHotkey k) => k.Name),
					WaypointShortcut = "F10",
					WaypointOneShotActionVerified = true,
					Time24HourVerified = true,
					OneActivationPerPressVerified = true,
					ConfigurationRoundTripVerified = true,
					SavedContinuousToggleActivationVerified = true,
					OneShotActionsNotReplayed = true,
					WeatherCardVerified = true,
					CarPackPage = true,
					Themes = new string[2] { "dark", "light" },
					ClickThroughOverlayWindowsVerified = 2,
					ViewportOverlayScalingVerified = true,
					Map16By10ViewportPixelsVerified = true,
					GameOperationsExecuted = 0
				};
				File.WriteAllText(Path.Combine(folder, "ui-smoke.json"), JsonSerializer.Serialize(value3, new JsonSerializerOptions
				{
					WriteIndented = true
				}));
				Application.Current.Shutdown(0);
				void Edge(bool down, ModifierKeys modifiers = ModifierKeys.None)
				{
					keyEdge.Invoke(null, new object[3]
					{
						Key.F10,
						modifiers,
						down
					});
				}
				RenderTargetBitmap GuidePreview(bool enabled)
				{
					MarkerSurface child = new MarkerSurface
					{
						Radar = false,
						Width = 1000.0,
						Height = 500.0,
						Pose = new Pose(0.0, 0.0, -200.0, 0.0),
						ShowHighestGuides = enabled,
						GuideCrates = guideCrates,
						Crates = new _003C_003Ez__ReadOnlySingleElementList<Crate>(guideCrates[2]),
						Frame = new MapFrame(new MapCamera(1uL, 0.0, 500.0, 0.0, 1000.0, 500.0), 2uL, guideMatrix, 0.0)
					};
					Border border4 = new Border
					{
						Width = 1000.0,
						Height = 500.0,
						Background = new SolidColorBrush(Color.FromRgb(18, 23, 29)),
						Child = child
					};
					border4.Measure(new Size(1000.0, 500.0));
					border4.Arrange(new Rect(0.0, 0.0, 1000.0, 500.0));
					border4.UpdateLayout();
					RenderTargetBitmap renderTargetBitmap11 = new RenderTargetBitmap(1000, 500, 96.0, 96.0, PixelFormats.Pbgra32);
					renderTargetBitmap11.Render(border4);
					return renderTargetBitmap11;
				}
			}
			catch (Exception ex)
			{
				File.WriteAllText(Path.Combine(App.SmokeDirectory, "ui-smoke-error.txt"), ex.ToString());
				Application.Current.Shutdown(1);
			}
		}
		void ClickDisconnected(FrameworkElement control)
		{
			if (control.IsEnabled)
			{
				throw new InvalidOperationException("未连接游戏时功能控件仍可操作。");
			}
			UpdateLayout();
			Point point = control.TranslatePoint(new Point(control.ActualWidth / 2.0, control.ActualHeight / 2.0), this);
			UIElement obj4 = (InputHitTest(point) as UIElement) ?? throw new InvalidOperationException("未命中功能控件的点击区域。");
			MouseButtonEventArgs mouseButtonEventArgs = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
			{
				RoutedEvent = Mouse.PreviewMouseDownEvent
			};
			obj4.RaiseEvent(mouseButtonEventArgs);
			if (!mouseButtonEventArgs.Handled || !(FindName("GameRequiredNotice") is Border { Visibility: Visibility.Visible }) || FooterMessage.Text != "请先打开游戏")
			{
				throw new InvalidOperationException("点击未连接游戏的功能时，没有拦截并提示请先打开游戏。");
			}
		}
		static bool GoldAt(RenderTargetBitmap bitmap, int x, int y)
		{
			byte[] array2 = new byte[4];
			bitmap.CopyPixels(new Int32Rect(x, y, 1, 1), array2, 4, 0);
			if (array2[2] > 140 && array2[1] > 110)
			{
				return array2[0] < 120;
			}
			return false;
		}
		static int LeftExtent(RenderTargetBitmap bitmap, int cx, int cy)
		{
			checked
			{
				byte[] array = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
				bitmap.CopyPixels(array, bitmap.PixelWidth * 4, 0);
				for (int l = Math.Max(0, cx - 250); l <= cx; l++)
				{
					for (int m = Math.Max(0, cy - 250); m < Math.Min(bitmap.PixelHeight, cy + 250); m++)
					{
						if (array[(m * bitmap.PixelWidth + l) * 4 + 3] > 20)
						{
							return cx - l;
						}
					}
				}
				return 0;
			}
		}
		static IEnumerable<DependencyObject> PageVisuals(DependencyObject node)
		{
			yield return node;
			for (int n = 0; n < VisualTreeHelper.GetChildrenCount(node); n = checked(n + 1))
			{
				foreach (DependencyObject item in PageVisuals(VisualTreeHelper.GetChild(node, n)))
				{
					yield return item;
				}
			}
		}
		static RenderTargetBitmap ScaledOverlay(bool radar, double scale)
		{
			MarkerSurface markerSurface2 = new MarkerSurface
			{
				Radar = radar,
				RenderScale = scale,
				Width = (double)(radar ? 320 : 1920) * scale,
				Height = (double)(radar ? 320 : 1080) * scale,
				Pose = new Pose(0.0, 0.0, 0.0, 0.0),
				Crates = new _003C_003Ez__ReadOnlySingleElementList<Crate>(new Crate(1uL, 0.0, 0.0, 0.0, 10, ""))
			};
			markerSurface2.Frame = new MapFrame(Matrix: new float[16]
			{
				0.001f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.0017777778f,
				0f, 0f, 0f, 0f, 0f, 1f
			}, Camera: new MapCamera(1uL, 0.0, 500.0, 0.0, 1920.0, 1080.0), MatrixAddress: 2uL, SampledAt: 0.0);
			markerSurface2.Measure(new Size(markerSurface2.Width, markerSurface2.Height));
			markerSurface2.Arrange(new Rect(0.0, 0.0, markerSurface2.Width, markerSurface2.Height));
			markerSurface2.UpdateLayout();
			RenderTargetBitmap renderTargetBitmap10 = checked(new RenderTargetBitmap((int)markerSurface2.Width, (int)markerSurface2.Height, 96.0, 96.0, PixelFormats.Pbgra32));
			renderTargetBitmap10.Render(markerSurface2);
			return renderTargetBitmap10;
		}
	}

	private async Task VerifyConfiguration()
	{
		ViewModel.Attached = true;
		FeatureSpec[] source3 = _library.Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items).ToArray();
		FeatureSpec weather = source3.Single((FeatureSpec f) => f.Id == "weather");
		Border border = _library.Card(weather);
		Page source = (Page)border.DataContext;
		ComboBox comboBox = (ComboBox)source.FindName("WeatherType");
		Slider slider = (Slider)source.FindName("WeatherStrength");
		if (comboBox.Items.Count != 6 || slider.Minimum != 0.0 || slider.Maximum != 100.0)
		{
			throw new InvalidOperationException("天气类型或统一强度范围不正确。");
		}
		int[] array = new int[3] { 1, 3, 4 };
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = (comboBox.SelectedIndex = array[i]);
			if (!object.Equals(comboBox.SelectedItem, WeatherPresets.Names[num2]))
			{
				throw new InvalidOperationException("天气选择不互斥。");
			}
		}
		comboBox.SelectedIndex = 3;
		slider.Value = 60.0;
		ToggleSwitch toggle2 = (ToggleSwitch)source.FindName("HoldWeather");
		toggle2.IsOn = true;
		Page obj = (Page)_library.Card(source3.Single((FeatureSpec f) => f.Id == "time")).DataContext;
		((NumericUpDown)obj.FindName("TimeBox")).Value = 23.0;
		((NumericUpDown)obj.FindName("MinuteBox")).Value = 59.0;
		((Slider)((Page)_library.Card(source3.Single((FeatureSpec f) => f.Id == "gravity")).DataContext).FindName("GravValueBox")).Value = 0.7;
		GlobalHotkey globalHotkey = ViewModel.Hotkeys.Single((GlobalHotkey k) => k.Name == "瞬移");
		globalHotkey.Key = Key.F11;
		globalHotkey.Modifier = ModifierKeys.Control;
		globalHotkey.Hotkey = new HotKey(Key.F11, ModifierKeys.Control);
		Carpack.RestoreConfiguration(new RadarSettings
		{
			Port = 9000,
			Range = 2000,
			Minimum = 3,
			Maximum = 9,
			Heading = false,
			MapKey = new ShortcutSettings("F6", "None")
		}, activate: false);
		Theming.Apply(light: true);
		SaveAllButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
		SavedSettings savedSettings = _settingsStore.Load() ?? throw new InvalidOperationException("左侧保存按钮未生成配置文件。");
		if (savedSettings.Features.Count != 62 || !savedSettings.Features["weather"].Enabled || !savedSettings.LightTheme || savedSettings.Radar.Port != 9000 || savedSettings.Hotkeys["瞬移"].Key != "F11")
		{
			throw new InvalidOperationException("保存的配置不完整。");
		}
		_library.Reset();
		_savedSettings = savedSettings;
		RestoreSavedParameters(radar: true);
		source = (Page)_library.Card(weather).DataContext;
		toggle2 = (ToggleSwitch)source.FindName("HoldWeather");
		if (toggle2.IsOn)
		{
			throw new InvalidOperationException("参数加载时提前启用了功能。");
		}
		int actions = 0;
		string[] array2 = new string[3] { "weather", "instant-add", "waypoint" };
		checked
		{
			foreach (string id in array2)
			{
				foreach (Button item in Descendants(_library.Card(source3.Single((FeatureSpec f) => f.Id == id))).OfType<Button>())
				{
					item.Click += delegate
					{
						actions++;
					};
				}
			}
			savedSettings.Features["instant-add"].Enabled = true;
			savedSettings.Features["waypoint"].Enabled = true;
			int activations = 0;
			toggle2.Toggled += delegate
			{
				activations++;
			};
			(int, int) tuple = await _library.RestoreEnabled(savedSettings.Features, () => true);
			(int, int) tuple2 = tuple;
			if (tuple2.Item1 != 1 || tuple2.Item2 != 0 || activations != 1 || !toggle2.IsOn || actions != 0)
			{
				throw new InvalidOperationException($"持续开关或单次操作恢复行为不正确：{tuple}, {activations}, {toggle2.IsOn}, {actions}");
			}
			Dictionary<string, FeatureSettings> dictionary = _library.CaptureConfiguration();
			if (dictionary["weather"].Values[0] != new InputSetting("choice", "3") || dictionary["weather"].Values[1] != new InputSetting("slider", "60") || dictionary["time"].Values[0].Value != "23" || dictionary["time"].Values[1].Value != "59" || Carpack.CaptureConfiguration().Port != 9000 || ViewModel.Hotkeys.Single((GlobalHotkey k) => k.Name == "瞬移").Modifier != ModifierKeys.Control)
			{
				throw new InvalidOperationException("恢复天气类型、强度、雷达或快捷键失败。");
			}
			Border root2 = _library.Card(weather);
			Slider slider2 = (Slider)source.FindName("WeatherStrength");
			Descendants(root2).OfType<NumericUpDown>().Single().Value = 45.0;
			if (slider2.Value != 45.0)
			{
				throw new InvalidOperationException("统一强度输入与滑块没有双向同步。");
			}
			toggle2.IsOn = false;
			_savedSettings = null;
			ViewModel.Attached = false;
			Carpack.RestoreConfiguration(new RadarSettings(), activate: false);
			Theming.Apply(light: false);
			ThemeButton.Content = "浅色主题";
		}
		static IEnumerable<DependencyObject> Descendants(DependencyObject root)
		{
			foreach (DependencyObject child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
			{
				yield return child;
				foreach (DependencyObject item2 in Descendants(child))
				{
					yield return item2;
				}
			}
		}
	}

	private void Capture(string file)
	{
		RenderTargetBitmap renderTargetBitmap = checked(new RenderTargetBitmap((int)base.ActualWidth, (int)base.ActualHeight, 96.0, 96.0, PixelFormats.Pbgra32));
		renderTargetBitmap.Render(this);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using FileStream stream = File.Create(file);
		pngBitmapEncoder.Save(stream);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.8.0;component/views/windows/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			((Border)target).MouseLeftButtonDown += TopBar_OnMouseLeftButtonDown;
			break;
		case 2:
			ThemeButton = (Button)target;
			ThemeButton.Click += ThemeButton_OnClick;
			break;
		case 4:
			((Button)target).Click += WindowAction_OnClick;
			break;
		case 5:
			((Button)target).Click += WindowAction_OnClick;
			break;
		case 6:
			((Button)target).Click += WindowAction_OnClick;
			break;
		case 7:
			SaveAllButton = (Button)target;
			SaveAllButton.Click += SaveAllButton_OnClick;
			break;
		case 8:
			TrainerVersionLabel = (TextBlock)target;
			break;
		case 9:
			NavigationPanel = (StackPanel)target;
			break;
		case 10:
			EnglishHeading = (TextBlock)target;
			break;
		case 11:
			PageHeading = (TextBlock)target;
			break;
		case 12:
			PageDescription = (TextBlock)target;
			break;
		case 13:
			SectionPanel = (WrapPanel)target;
			break;
		case 14:
			PageScroll = (ScrollViewer)target;
			break;
		case 15:
			ContentPanel = (StackPanel)target;
			break;
		case 16:
			FeatureGrid = (Grid)target;
			break;
		case 17:
			FooterMessage = (TextBlock)target;
			break;
		case 18:
			GameRequiredNotice = (Border)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
