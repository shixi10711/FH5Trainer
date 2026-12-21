using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MA_FH5Trainer.Configuration;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.ViewModels.Windows;
using MA_FH5Trainer.Views.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views;

internal sealed class FeatureLibrary : IDisposable
{
	private sealed record Source(Page Page, IReadOnlyList<FrameworkElement> Elements);

	[CompilerGenerated]
	private MainWindowViewModel _003Cmain_003EP;

	private readonly Dictionary<string, Source> _sources;

	private readonly Dictionary<string, Border> _cards;

	private readonly Dictionary<string, (Source Source, ToggleSwitch? Toggle, List<FrameworkElement> Controls)> _parts;

	private readonly HashSet<string> _diagnosticDirty;

	private readonly DispatcherTimer _diagnosticTimer;

	private bool _diagnosticTimerReady;

	private bool _initialized;

	private Task? _teleportPreparation;

	public IReadOnlyList<FeatureGroup> Groups { get; }

	public int CardCount => _cards.Count;

	public FeatureLibrary(MainWindowViewModel main)
	{
		_003Cmain_003EP = main;
		_sources = new Dictionary<string, Source>();
		_cards = new Dictionary<string, Border>();
		_parts = new Dictionary<string, (Source, ToggleSwitch, List<FrameworkElement>)>();
		_diagnosticDirty = new HashSet<string>();
		_diagnosticTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(300.0)
		};
		Groups = Load();
	}

	public void PrepareHotkeys()
	{
		Get("Handling");
		Get("TimerFreezes");
		Source source = Get("Misc");
		Button button = Named<Button>(source, "TeleportButton");
		if (button == null)
		{
			throw new InvalidOperationException("瞬移快捷键对应的按钮缺失");
		}
		GlobalHotkey globalHotkey = new GlobalHotkey("瞬移", ModifierKeys.None, Key.F10, delegate
		{
			if (_003Cmain_003EP.Attached)
			{
				if (button.IsEnabled)
				{
					button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
				}
				else
				{
					MainWindow.Instance?.ReportOperationStatus("瞬移正在初始化或执行中，请稍候");
				}
			}
		}, 25, canExecute: true, repeatWhileHeld: false);
		HotkeysManager.Register(globalHotkey);
		_003Cmain_003EP.Hotkeys.Add(globalHotkey);
	}

	public async Task PrepareAfterAttachAsync()
	{
		if (_initialized || App.IsUiSmoke || !_003Cmain_003EP.Attached)
		{
			return;
		}
		_initialized = true;
		Source source = Get("Misc");
		Task? previous = _teleportPreparation;
		_teleportPreparation = ((Misc)source.Page).PrepareTeleportAsync();
		if (previous != null)
		{
			await previous;
		}
		await _teleportPreparation;
	}

	public static IReadOnlyList<FeatureGroup> Load()
	{
		using Stream utf8Json = typeof(FeatureLibrary).Assembly.GetManifestResourceStream("MA_FH5Trainer.features.json") ?? throw new InvalidOperationException("功能目录缺失");
		using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json);
		JsonElement value;
		return (from g in jsonDocument.RootElement.EnumerateArray()
			select new FeatureGroup(g.GetProperty("id").GetString(), g.GetProperty("name").GetString(), g.GetProperty("en").GetString(), g.GetProperty("intro").GetString(), (from s in g.GetProperty("sections").EnumerateArray()
				select new FeatureSection(s.GetProperty("name").GetString(), (from f in s.GetProperty("items").EnumerateArray()
					select new FeatureSpec(f[0].GetString(), f[1].GetString(), f[3].GetString(), f[2].GetString(), (f.GetArrayLength() > 5 && f[5].TryGetProperty("hotkey", out value)) ? value.GetString() : null)).ToArray())).ToArray())).ToArray();
	}

	private Source Get(string name, string? instance = null)
	{
		string key = instance ?? name;
		if (_sources.TryGetValue(key, out Source value))
		{
			return value;
		}
		Page obj = (Page)Activator.CreateInstance(typeof(FeatureLibrary).Assembly.GetType("MA_FH5Trainer.Views.SubPages.SelfVehicle." + name) ?? throw new InvalidOperationException(name));
		FrameworkElement[] elements = Walk(obj).OfType<FrameworkElement>().ToArray();
		Source source = new Source(obj, elements);
		_sources[key] = source;
		return source;
	}

	private static IEnumerable<DependencyObject> Walk(DependencyObject root)
	{
		foreach (DependencyObject child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
		{
			yield return child;
			foreach (DependencyObject item in Walk(child))
			{
				yield return item;
			}
		}
	}

	private static T Named<T>(Source source, string name) where T : FrameworkElement
	{
		return (T)(source.Page.FindName(name) ?? throw new InvalidOperationException(source.Page.GetType().Name + "." + name + " not found"));
	}

	private static T At<T>(Source source, int index) where T : FrameworkElement
	{
		return source.Elements.OfType<T>().ElementAt(index);
	}

	private static FrameworkElement Take(FrameworkElement element, Source source)
	{
		DependencyObject parent = element.Parent;
		if (!(parent is Panel panel))
		{
			if (!(parent is Decorator decorator))
			{
				if (parent is ContentControl contentControl)
				{
					contentControl.Content = null;
				}
			}
			else
			{
				decorator.Child = null;
			}
		}
		else
		{
			panel.Children.Remove(element);
		}
		element.DataContext = source.Page;
		element.Margin = new Thickness(0.0, 0.0, 8.0, 8.0);
		element.VerticalAlignment = VerticalAlignment.Center;
		if (element is Control control)
		{
			control.SetResourceReference(Control.ForegroundProperty, "TextBrush");
			if (!(element is ToggleSwitch))
			{
				control.SetResourceReference(Control.BackgroundProperty, "FieldBg");
				control.SetResourceReference(Control.BorderBrushProperty, "LineBrush");
			}
		}
		if (element is NumericUpDown numericUpDown)
		{
			numericUpDown.Width = 94.0;
			numericUpDown.MinWidth = 0.0;
			numericUpDown.Height = 33.0;
		}
		if (element is Slider slider)
		{
			slider.Width = 145.0;
			slider.MinWidth = 75.0;
		}
		if (element is ComboBox comboBox)
		{
			comboBox.MinWidth = 80.0;
			comboBox.Width = 145.0;
			comboBox.Height = 33.0;
		}
		if (element is TextBox textBox)
		{
			textBox.Width = 200.0;
			textBox.MinWidth = 90.0;
		}
		if (element is TextBlock textBlock)
		{
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
		}
		if (element is Button button)
		{
			button.Style = (Style)Application.Current.FindResource("SocksButton");
			button.ClearValue(FrameworkElement.WidthProperty);
			button.MinWidth = 0.0;
		}
		return element;
	}

	private (Source Source, ToggleSwitch? Toggle, List<FrameworkElement> Controls) Parts(FeatureSpec f)
	{
		if (_parts.TryGetValue(f.Id, out (Source, ToggleSwitch, List<FrameworkElement>) value))
		{
			return value;
		}
		Source source = null;
		ToggleSwitch toggle = null;
		List<FrameworkElement> controls = new List<FrameworkElement>();
		switch (f.Id)
		{
		case "all-cars":
		case "rare-cars":
		case "free-cars":
			source = Get("Autoshow");
			T((!(f.Id == "all-cars")) ? ((f.Id == "rare-cars") ? 1 : 2) : 0);
			break;
		case "free-visual":
		case "delete-cars":
		case "clear-tags":
		case "fix-thumbnails":
		case "free-performance":
			source = Get("Garage");
			if (f.Id == "delete-cars")
			{
				N("ClearGarageMode");
				B(2, "清理车辆");
				break;
			}
			B(f.Id switch
			{
				"clear-tags" => 0, 
				"fix-thumbnails" => 1, 
				"free-performance" => 3, 
				_ => 4, 
			}, "应用");
			break;
		case "velocity":
			source = Get("Handling");
			N("VelocityStrength");
			N("VelocityLimit");
			T(0);
			break;
		case "acceleration":
			source = Get("Handling");
			N("AccelSlider");
			T(1);
			break;
		case "gravity":
			source = Get("Handling");
			N("GravValueBox");
			T(2);
			break;
		case "jump":
			source = Get("Handling");
			N("JmpBx");
			N("JumpSlider");
			T(3);
			break;
		case "brake":
			source = Get("Handling");
			N("StopBox");
			N("StopSlider");
			Named<Slider>(source, "StopSlider").Value = 2.0;
			T(4);
			break;
		case "vehicle-noclip":
		case "water":
			source = Get("Handling");
			T((f.Id == "water") ? 5 : 6);
			break;
		case "instant-add":
			source = Get("Unlocks");
			N("InstantAddBox");
			N("InstantAddValue");
			B(0);
			break;
		case "accolades":
		case "skill-points":
		case "kudos":
		case "series":
		case "season":
			source = Get("Unlocks", f.Id);
			Named<ComboBox>(source, "UnlockBox").SelectedIndex = Array.IndexOf(new string[5] { "skill-points", "accolades", "kudos", "series", "season" }, f.Id);
			N("ValueBox");
			toggle = Named<ToggleSwitch>(source, "UnlockSwitch");
			break;
		case "clothing":
			source = Get("Unlocks");
			T(1);
			break;
		case "wheelspin":
			source = Get("Wheelspins");
			N("WSBox");
			B(0, "添加");
			break;
		case "super-wheelspin":
			source = Get("Wheelspins");
			N("SWSBox");
			B(1, "添加");
			break;
		case "spin-sell":
			source = Get("Wheelspins");
			N("SellBox");
			T(0);
			break;
		case "spin-credit":
			source = Get("Wheelspins");
			N("PrizeBox");
			T(1);
			break;
		case "emote":
			source = Get("Wheelspins");
			N("emoteIdBox");
			T(2);
			break;
		case "skill-wide":
		case "skill-cost":
		case "drone":
			source = Get("Misc", f.Id);
			Named<ComboBox>(source, "MainComboBox").SelectedIndex = ((!(f.Id == "skill-wide")) ? ((f.Id == "skill-cost") ? 1 : 2) : 0);
			N("MainValueBox");
			T(1);
			break;
		case "name":
			source = Get("Misc");
			N("NameBox");
			T(0);
			break;
		case "build-cap":
		case "unbreakable":
			source = Get("Misc");
			T((f.Id == "build-cap") ? 2 : 3);
			break;
		case "waypoint":
			source = Get("Misc");
			N("TeleportButton");
			N("TeleportStatus");
			break;
		case "race-freeze":
		case "mission-freeze":
		case "trail-freeze":
			source = Get("TimerFreezes");
			T((!(f.Id == "race-freeze")) ? ((f.Id == "trail-freeze") ? 1 : 2) : 0);
			break;
		case "skill-score":
		case "zone":
		case "trap":
		case "drift":
		case "danger":
		{
			source = Get("Multipliers");
			int num = Array.IndexOf(new string[5] { "drift", "zone", "danger", "trap", "skill-score" }, f.Id);
			N((new string[5] { "DriftBox", "SpeedBox", "SignBox", "TrapBox", "SkillBox" })[num]);
			T(num);
			break;
		}
		case "paint":
			source = Get("Customization");
			N("PaintSlider");
			T(0);
			break;
		case "backfire":
			source = Get("Customization");
			N("MinBackfire");
			N("MaxBackfire");
			T(1);
			break;
		case "headlight":
			source = Get("Customization");
			N("ColorPicker");
			T(2);
			break;
		case "fov":
			source = Get("Camera");
			N("FovLockSlider");
			T(0);
			break;
		case "offset":
			source = Get("Camera");
			N("XValueBox");
			N("YValueBox");
			T(1);
			break;
		case "limiters":
			source = Get("Camera");
			B(0, "扫描视野限制器");
			N("LimiterComboBox");
			N("LimiterMinBox");
			N("LimiterMaxBox");
			break;
		case "photo-zoom":
		case "photo-noclip":
		case "photo-height":
			source = Get("PhotoMode");
			T((!(f.Id == "photo-noclip")) ? ((f.Id == "photo-height") ? 1 : 2) : 0);
			break;
		case "aperture":
		case "time-slice":
		case "move-speed":
		case "turn-speed":
		case "sample-multi":
		case "samples":
		case "focus":
		{
			source = Get("PhotoMode", f.Id);
			Named<ComboBox>(source, "MainComboBox").SelectedIndex = Array.IndexOf(new string[7] { "samples", "aperture", "focus", "time-slice", "sample-multi", "move-speed", "turn-speed" }, f.Id);
			B(0, "扫描拍照参数");
			N("ValueBox");
			List<FrameworkElement> list = controls;
			list[list.Count - 1].SetBinding(UIElement.IsEnabledProperty, new Binding("ViewModel.AreModifierUiElementsVisible")
			{
				Source = source.Page
			});
			break;
		}
		case "sun":
			source = Get("Environment");
			N("Picker");
			N("IntensityBox");
			T(0);
			break;
		case "time":
			source = Get("Environment");
			N("TimeBox");
			N("MinuteBox");
			B(0, "读取时间");
			T(1);
			break;
		case "weather":
			source = Get("Weather");
			N("WeatherType");
			N("WeatherStrength");
			B(0);
			B(1);
			N("WeatherStatus");
			T(0);
			break;
		case "freeze-ai":
			source = Get("Environment");
			T(2);
			break;
		default:
			throw new InvalidOperationException("未映射的功能：" + f.Id);
		}
		(Source, ToggleSwitch, List<FrameworkElement>) tuple = (source, toggle, controls);
		_parts[f.Id] = tuple;
		ObserveFeature(f.Id, toggle, controls);
		return tuple;
		void B(int index, string? text = null)
		{
			Button button = At<Button>(source, index);
			if (text != null)
			{
				button.Content = text;
			}
			controls.Add(button);
		}
		void N(string name)
		{
			controls.Add(Named<FrameworkElement>(source, name));
		}
		void T(int index)
		{
			toggle = At<ToggleSwitch>(source, index);
		}
	}

	private void ObserveFeature(string id, ToggleSwitch? toggle, List<FrameworkElement> controls)
	{
		string id2 = id;
		if (!GameDiagnostics.Enabled)
		{
			return;
		}
		if (!_diagnosticTimerReady)
		{
			_diagnosticTimerReady = true;
			_diagnosticTimer.Tick += delegate
			{
				FlushDiagnostics();
			};
		}
		if (toggle != null)
		{
			toggle.Toggled += delegate
			{
				RecordFeature(id2, "toggle_observed");
				Changed();
			};
		}
		foreach (FrameworkElement control in controls)
		{
			if (!(control is Button button))
			{
				if (!(control is NumericUpDown numericUpDown))
				{
					if (!(control is Slider slider))
					{
						if (!(control is ComboBox comboBox))
						{
							if (!(control is TextBox textBox))
							{
								if (control is ColorPicker colorPicker)
								{
									colorPicker.SelectedColorChanged += delegate
									{
										Changed();
									};
								}
							}
							else
							{
								textBox.TextChanged += delegate
								{
									Changed();
								};
							}
						}
						else
						{
							comboBox.SelectionChanged += delegate
							{
								Changed();
							};
						}
					}
					else
					{
						slider.ValueChanged += delegate
						{
							Changed();
						};
					}
				}
				else
				{
					numericUpDown.ValueChanged += delegate
					{
						Changed();
					};
				}
			}
			else
			{
				button.Click += delegate
				{
					RecordFeature(id2, "button_invoked");
				};
			}
		}
		void Changed()
		{
			_diagnosticDirty.Add(id2);
			_diagnosticTimer.Start();
		}
	}

	private void FlushDiagnostics()
	{
		_diagnosticTimer.Stop();
		string[] array = _diagnosticDirty.ToArray();
		foreach (string id in array)
		{
			RecordFeature(id, "parameters_settled");
		}
		_diagnosticDirty.Clear();
	}

	private void RecordFeature(string id, string trigger)
	{
		try
		{
			if (_parts.TryGetValue(id, out (Source, ToggleSwitch, List<FrameworkElement>) value))
			{
				var parameters = value.Item3.Select(delegate(FrameworkElement control, int index)
				{
					InputSetting inputSetting = ReadInput(control);
					return new
					{
						index = index,
						control = control.Name,
						kind = inputSetting.Kind,
						value = ((inputSetting.Kind == "text") ? "[TEXT_OMITTED]" : inputSetting.Value),
						textLength = ((inputSetting.Kind == "text") ? inputSetting.Value.Length : 0),
						isEnabled = control.IsEnabled
					};
				}).ToArray();
				GameDiagnostics.Publish("feature.state", new
				{
					feature = id,
					trigger = trigger,
					pid = _003Cmain_003EP.TargetPid,
					attached = _003Cmain_003EP.Attached,
					enabled = value.Item2?.IsOn,
					ready = value.Item2?.IsEnabled,
					parameters = parameters,
					observation = "ui_state_not_execution_confirmation"
				});
			}
		}
		catch (Exception ex)
		{
			GameDiagnostics.Publish("feature.diagnostic_failed", new
			{
				feature = id,
				type = ex.GetType().Name,
				hresult = ex.HResult
			});
		}
	}

	internal object DiagnosticSummary()
	{
		return new
		{
			enabled = (from p in _parts
				where p.Value.Toggle?.IsOn ?? false
				select p.Key).ToArray(),
			hotkeys = _003Cmain_003EP.Hotkeys.Select((GlobalHotkey k) => new
			{
				name = k.Name,
				key = k.Key.ToString(),
				modifiers = k.Modifier.ToString(),
				CanExecute = k.CanExecute,
				IsPressed = k.IsPressed
			}).ToArray()
		};
	}

	public Border Card(FeatureSpec feature)
	{
		if (_cards.TryGetValue(feature.Id, out Border value))
		{
			return value;
		}
		(Source, ToggleSwitch, List<FrameworkElement>) tuple = Parts(feature);
		StackPanel stackPanel = new StackPanel();
		Border border = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(16.0),
			Margin = new Thickness(0.0, 0.0, 13.0, 13.0),
			Child = stackPanel,
			DataContext = tuple.Item1.Page,
			Tag = feature.Id
		};
		NameScope.SetNameScope(border, NameScope.GetNameScope(tuple.Item1.Page));
		border.SetResourceReference(Border.BackgroundProperty, "PanelBg");
		border.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
		DockPanel dockPanel = new DockPanel
		{
			LastChildFill = true
		};
		if (tuple.Item2 != null)
		{
			ToggleSwitch obj = (ToggleSwitch)Take(tuple.Item2, tuple.Item1);
			obj.Content = null;
			obj.OnContent = "开启";
			obj.OffContent = "关闭";
			obj.Width = 85.0;
			obj.MinWidth = 0.0;
			obj.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
			GameConnectionGuard element = new GameConnectionGuard(obj, _003Cmain_003EP);
			DockPanel.SetDock(element, Dock.Right);
			dockPanel.Children.Add(element);
		}
		TextBlock textBlock = Label(feature.Name, 14.0);
		textBlock.FontWeight = FontWeights.SemiBold;
		dockPanel.Children.Add(textBlock);
		stackPanel.Children.Add(dockPanel);
		TextBlock textBlock2 = Label(feature.Description, 11.0, muted: true);
		textBlock2.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		textBlock2.LineHeight = 18.0;
		stackPanel.Children.Add(textBlock2);
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 13.0, 0.0, 0.0)
		};
		foreach (FrameworkElement item in tuple.Item3)
		{
			if (feature.Id == "limiters" && !(item is Button))
			{
				item.SetBinding(UIElement.IsEnabledProperty, new Binding("ViewModel.AreLimiterUiElementsVisible")
				{
					Source = tuple.Item1.Page
				});
			}
			int num = tuple.Item3.IndexOf(item);
			if (feature.Id == "weather" && num < 2)
			{
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Horizontal
				};
				stackPanel2.SetBinding(FrameworkElement.WidthProperty, new Binding("ActualWidth")
				{
					Source = wrapPanel
				});
				TextBlock textBlock3 = Label((num == 0) ? "天气类型" : "统一强度", 11.0, muted: true);
				textBlock3.Width = 60.0;
				textBlock3.Margin = new Thickness(0.0, 0.0, 5.0, 8.0);
				stackPanel2.Children.Add(textBlock3);
				if (item is Slider source)
				{
					NumericUpDown numericUpDown = new NumericUpDown
					{
						Minimum = 0.0,
						Maximum = 100.0,
						Interval = 1.0,
						StringFormat = "F0",
						Width = 82.0,
						HideUpDownButtons = true,
						Height = 33.0,
						Margin = new Thickness(0.0, 0.0, 8.0, 8.0)
					};
					numericUpDown.SetBinding(NumericUpDown.ValueProperty, new Binding("Value")
					{
						Source = source,
						Mode = BindingMode.TwoWay
					});
					numericUpDown.SetBinding(UIElement.IsEnabledProperty, new Binding("IsEnabled")
					{
						Source = source
					});
					stackPanel2.Children.Add(numericUpDown);
				}
				stackPanel2.Children.Add(Take(item, tuple.Item1));
				if (item is Slider)
				{
					TextBlock textBlock4 = Label("%", 11.0, muted: true);
					textBlock4.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
					stackPanel2.Children.Add(textBlock4);
				}
				wrapPanel.Children.Add(stackPanel2);
				continue;
			}
			if (feature.Id == "weather" && num == 4)
			{
				item.SetBinding(FrameworkElement.WidthProperty, new Binding("ActualWidth")
				{
					Source = wrapPanel
				});
			}
			string text;
			switch (feature.Id)
			{
			case "time":
				if (num < 2)
				{
					text = ((num == 0) ? "时" : "分");
					break;
				}
				goto default;
			case "velocity":
				text = ((num == 0) ? "强度" : "上限");
				break;
			case "backfire":
				text = ((num == 0) ? "最小" : "最大");
				break;
			case "offset":
				text = ((num == 0) ? "左右" : "上下");
				break;
			case "limiters":
				if (num >= 2)
				{
					text = ((num == 2) ? "最小" : "最大");
					break;
				}
				goto default;
			default:
				text = null;
				break;
			}
			string text2 = text;
			if (text2 != null)
			{
				TextBlock textBlock5 = Label(text2, 11.0, muted: true);
				textBlock5.Margin = new Thickness(0.0, 0.0, 5.0, 8.0);
				wrapPanel.Children.Add(textBlock5);
			}
			if (item is Slider slider && !tuple.Item3.OfType<NumericUpDown>().Any())
			{
				NumericUpDown numericUpDown2 = new NumericUpDown
				{
					Minimum = slider.Minimum,
					Maximum = slider.Maximum,
					Width = 84.0,
					Height = 33.0,
					Margin = new Thickness(0.0, 0.0, 8.0, 8.0)
				};
				numericUpDown2.SetBinding(NumericUpDown.ValueProperty, new Binding("Value")
				{
					Source = slider,
					Mode = BindingMode.TwoWay
				});
				numericUpDown2.SetBinding(UIElement.IsEnabledProperty, new Binding("IsEnabled")
				{
					Source = slider
				});
				wrapPanel.Children.Add(numericUpDown2);
			}
			wrapPanel.Children.Add(Take(item, tuple.Item1));
		}
		stackPanel.Children.Add(new GameConnectionGuard(wrapPanel, _003Cmain_003EP));
		if (feature.Hotkey != null)
		{
			string name = feature.Id switch
			{
				"velocity" => "速度", 
				"jump" => "跳跃", 
				"brake" => "超级刹车", 
				"waypoint" => "瞬移", 
				"race-freeze" => "比赛计时器冻结", 
				"trail-freeze" => "开拓者计时器冻结", 
				_ => "任务计时器冻结", 
			};
			GlobalHotkey key = _003Cmain_003EP.Hotkeys.First((GlobalHotkey k) => k.Name == name);
			stackPanel.Children.Add(HotkeyEditor(key));
		}
		if (feature.Id == "acceleration" || feature.Id == "velocity")
		{
			Source source2 = Get("Handling");
			ToggleSwitch speed = Named<ToggleSwitch>(source2, "VelSwitch");
			ToggleSwitch acceleration = Named<ToggleSwitch>(source2, "ModifierToggleSwitch");
			if (feature.Id == "velocity")
			{
				speed.Toggled += delegate
				{
					if (speed.IsOn && acceleration.IsOn)
					{
						acceleration.IsOn = false;
					}
				};
			}
			else
			{
				acceleration.Toggled += delegate
				{
					if (acceleration.IsOn && speed.IsOn)
					{
						speed.IsOn = false;
					}
				};
			}
		}
		_cards[feature.Id] = border;
		return border;
	}

	private FrameworkElement HotkeyEditor(GlobalHotkey key)
	{
		GlobalHotkey key2 = key;
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Expander expander = new Expander
		{
			Header = "设置快捷键",
			FontSize = 11.0,
			Style = (Style)Application.Current.FindResource("SocksExpander")
		};
		expander.SetResourceReference(Control.ForegroundProperty, "TextBrush");
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		HotKeyBox box = new HotKeyBox
		{
			Width = 140.0,
			HotKey = key2.Hotkey,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		Button button = new Button
		{
			Content = "保存",
			Style = (Style)Application.Current.FindResource("SocksButton")
		};
		TextBlock current = Label("当前：" + ((key2.Key == Key.None) ? "未设置" : key2.Hotkey.ToString()), 11.0, muted: true);
		current.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		button.Click += delegate
		{
			HotKey hotKey = box.HotKey ?? new HotKey(Key.None);
			if (!HotkeysManager.CheckExists(hotKey.Key, hotKey.ModifierKeys, key2))
			{
				MainWindow? instance = MainWindow.Instance;
				if (instance == null || !instance.IsCarpackShortcut(hotKey))
				{
					key2.Key = hotKey.Key;
					key2.Modifier = hotKey.ModifierKeys;
					key2.Hotkey = hotKey;
					key2.Save();
					current.Text = "当前：" + hotKey;
					expander.IsExpanded = false;
					return;
				}
			}
			MessageBox.Show("这个快捷键已被其他功能使用。", "地平线5修改器");
		};
		wrapPanel.Children.Add(box);
		wrapPanel.Children.Add(button);
		expander.Content = wrapPanel;
		obj.Children.Add(expander);
		obj.Children.Add(current);
		WrapPanel wrapPanel2 = new WrapPanel
		{
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
		ComboBox gamepadMode = new ComboBox
		{
			Width = 100.0,
			ItemsSource = new string[3] { "按下触发", "双击触发", "长按触发" },
			SelectedIndex = (int)GamepadHotkeys.ModeOf(key2.GamepadCombo),
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		Button gamepadBind = new Button
		{
			Content = "绑定手柄按键",
			Style = (Style)Application.Current.FindResource("SocksButton")
		};
		Button gamepadClear = new Button
		{
			Content = "清除手柄",
			Style = (Style)Application.Current.FindResource("SocksButton"),
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0)
		};
		TextBlock gamepadState = Label("手柄：" + GamepadHotkeys.Display(key2.GamepadCombo), 11.0, muted: true);
		gamepadState.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		gamepadMode.SelectionChanged += delegate
		{
			if (key2.GamepadCombo.Length != 0)
			{
				GamepadTriggerMode mode = (GamepadTriggerMode)Math.Clamp(gamepadMode.SelectedIndex, 0, 2);
				string combined = GamepadHotkeys.WithMode(key2.GamepadCombo, mode);
				if (combined.Length != 0 && combined != key2.GamepadCombo)
				{
					if (GamepadHotkeys.IsComboInUse(combined, key2))
					{
						gamepadState.Text = "手柄：该组合的同触发方式已被其他功能使用（" + GamepadHotkeys.Display(combined) + "）";
						return;
					}
					key2.GamepadCombo = combined;
					key2.Save();
					gamepadState.Text = "手柄：" + GamepadHotkeys.Display(combined) + "（已保存）";
				}
			}
		};
		gamepadBind.Click += delegate
		{
			if (GamepadHotkeys.IsCapturing)
			{
				GamepadHotkeys.CancelCapture();
				return;
			}
			gamepadBind.Content = "请按手柄按键组合…";
			gamepadState.Text = "手柄：等待输入（按 Esc 取消）";
			GamepadHotkeys.BeginCapture(delegate(string? combo)
			{
				gamepadBind.Content = "绑定手柄按键";
				if (combo == null)
				{
					gamepadState.Text = "手柄：" + GamepadHotkeys.Display(key2.GamepadCombo) + "（未检测到按键或手柄未连接）";
					return;
				}
				GamepadTriggerMode mode = (GamepadTriggerMode)Math.Clamp(gamepadMode.SelectedIndex, 0, 2);
				string combined = GamepadHotkeys.WithMode(combo, mode);
				if (GamepadHotkeys.IsComboInUse(combined, key2))
				{
					gamepadState.Text = "手柄：该组合已被其他功能使用（" + GamepadHotkeys.Display(combined) + "）";
					return;
				}
				key2.GamepadCombo = combined;
				key2.Save();
				gamepadState.Text = "手柄：" + GamepadHotkeys.Display(combined) + "（已保存）";
			});
		};
		gamepadClear.Click += delegate
		{
			key2.GamepadCombo = "";
			key2.Save();
			gamepadState.Text = "手柄：未设置";
		};
		wrapPanel2.Children.Add(gamepadMode);
		wrapPanel2.Children.Add(gamepadBind);
		wrapPanel2.Children.Add(gamepadClear);
		wrapPanel2.Children.Add(gamepadState);
		obj.Children.Add(wrapPanel2);
		return obj;
	}

	internal static TextBlock Label(string text, double size = 12.0, bool muted = false)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.Text = text;
		textBlock.FontSize = size;
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, muted ? "MutedBrush" : "TextBrush");
		return textBlock;
	}

	public void Reset()
	{
		Dispose();
		_cards.Clear();
		_parts.Clear();
		_sources.Clear();
		_003Cmain_003EP.Hotkeys.Clear();
		HotkeysManager.ClearRegistered();
		PrepareHotkeys();
	}

	private async Task DisposeSessionsAsync()
	{
		await Task.Yield();
		foreach (Source value in _sources.Values.ToArray())
		{
			if (value.Page is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public void Dispose()
	{
		FlushDiagnostics();
		_ = DisposeSessionsAsync();
	}

	public Dictionary<string, FeatureSettings> CaptureConfiguration()
	{
		Dictionary<string, FeatureSettings> dictionary = new Dictionary<string, FeatureSettings>();
		foreach (FeatureSpec item in Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items))
		{
			(Source, ToggleSwitch, List<FrameworkElement>) tuple = Parts(item);
			dictionary[item.Id] = new FeatureSettings
			{
				Enabled = (tuple.Item2?.IsOn ?? false),
				Values = tuple.Item3.Select(ReadInput).ToList()
			};
		}
		return dictionary;
	}

	public void RestoreParameters(IReadOnlyDictionary<string, FeatureSettings> settings)
	{
		foreach (FeatureSpec item in Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items))
		{
			if (settings.TryGetValue(item.Id, out FeatureSettings value) && value?.Values != null)
			{
				(Source, ToggleSwitch, List<FrameworkElement>) tuple = Parts(item);
				for (int i = 0; i < Math.Min(value.Values.Count, tuple.Item3.Count); i = checked(i + 1))
				{
					WriteInput(tuple.Item3[i], value.Values[i]);
				}
			}
		}
	}

	public async Task<(int Restored, int Failed)> RestoreEnabled(IReadOnlyDictionary<string, FeatureSettings> settings, Func<bool> current)
	{
		int restored = 0;
		int failed = 0;
		checked
		{
			foreach (FeatureSpec item in Groups.SelectMany((FeatureGroup g) => g.Sections).SelectMany((FeatureSection s) => s.Items))
			{
				if (!current())
				{
					break;
				}
				if (!settings.TryGetValue(item.Id, out FeatureSettings value) || value == null || !value.Enabled)
				{
					continue;
				}
				(Source Source, ToggleSwitch? Toggle, List<FrameworkElement> Controls) parts = Parts(item);
				if (parts.Toggle == null)
				{
					continue;
				}
				try
				{
					parts.Toggle.SetCurrentValue(ToggleSwitch.IsOnProperty, true);
					await Task.Delay(50);
					DateTime until = DateTime.UtcNow.AddSeconds(25.0);
					while (current() && !parts.Toggle.IsEnabled && DateTime.UtcNow < until)
					{
						await Task.Delay(50);
					}
					if (parts.Toggle.IsOn && parts.Toggle.IsEnabled)
					{
						restored++;
					}
					else
					{
						failed++;
					}
				}
				catch (Exception)
				{
					failed++;
				}
			}
			return (Restored: restored, Failed: failed);
		}
	}

	private static InputSetting ReadInput(FrameworkElement element)
	{
		if (!(element is NumericUpDown numericUpDown))
		{
			if (!(element is Slider slider))
			{
				if (!(element is ComboBox comboBox))
				{
					if (!(element is TextBox textBox))
					{
						if (element is ColorPicker colorPicker)
						{
							return new InputSetting("color", colorPicker.SelectedColor?.ToString() ?? "");
						}
						return new InputSetting("none", "");
					}
					return new InputSetting("text", textBox.Text);
				}
				return new InputSetting("choice", comboBox.SelectedIndex.ToString(CultureInfo.InvariantCulture));
			}
			return new InputSetting("slider", slider.Value.ToString("R", CultureInfo.InvariantCulture));
		}
		return new InputSetting("number", numericUpDown.Value?.ToString("R", CultureInfo.InvariantCulture) ?? "");
	}

	private static void WriteInput(FrameworkElement element, InputSetting? setting)
	{
		if (setting == null)
		{
			return;
		}
		double result2;
		int result3;
		if (element is NumericUpDown numericUpDown && setting.Kind == "number" && double.TryParse(setting.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.IsFinite(result))
		{
			numericUpDown.SetCurrentValue(NumericUpDown.ValueProperty, Math.Clamp(result, numericUpDown.Minimum, numericUpDown.Maximum));
		}
		else if (element is Slider slider && setting.Kind == "slider" && double.TryParse(setting.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out result2) && double.IsFinite(result2))
		{
			slider.SetCurrentValue(RangeBase.ValueProperty, Math.Clamp(result2, slider.Minimum, slider.Maximum));
		}
		else if (element is ComboBox comboBox && setting.Kind == "choice" && int.TryParse(setting.Value, out result3) && result3 >= 0 && result3 < comboBox.Items.Count)
		{
			comboBox.SetCurrentValue(Selector.SelectedIndexProperty, result3);
		}
		else if (element is TextBox textBox && setting.Kind == "text")
		{
			textBox.SetCurrentValue(TextBox.TextProperty, setting.Value ?? "");
		}
		else if (element is ColorPicker colorPicker && setting.Kind == "color")
		{
			try
			{
				colorPicker.SetCurrentValue(ColorPickerBase.SelectedColorProperty, (Color?)ColorConverter.ConvertFromString(setting.Value));
			}
			catch (FormatException)
			{
			}
		}
	}

	public void VerifyRehostedBinding()
	{
		Source source = Get("Handling");
		Slider slider = Named<Slider>(source, "JumpSlider");
		NumericUpDown numericUpDown = Named<NumericUpDown>(source, "JmpBx");
		double value = slider.Value;
		slider.Value = 4.0;
		numericUpDown.GetBindingExpression(NumericUpDown.ValueProperty)?.UpdateTarget();
		if (Math.Abs(numericUpDown.Value.GetValueOrDefault() - 4.0) > 0.001)
		{
			throw new InvalidOperationException("重排后跳跃参数的命名控件绑定失效");
		}
		slider.Value = value;
		Source source2 = Get("Unlocks");
		NumericUpDown numericUpDown2 = Named<NumericUpDown>(source2, "InstantAddValue");
		ComboBox comboBox = Named<ComboBox>(source2, "InstantAddBox");
		Button button = At<Button>(source2, 0);
		double? value2 = numericUpDown2.Value;
		int selectedIndex = comboBox.SelectedIndex;
		try
		{
			numericUpDown2.Value = 50000.0;
			comboBox.SelectedIndex = 0;
			BindingOperations.GetMultiBindingExpression(button, ButtonBase.CommandParameterProperty)?.UpdateTarget();
			if (button.CommandParameter is Tuple<object, object> { Item1: var item } tuple && item is double num && num == 50000.0)
			{
				object item2 = tuple.Item2;
				if (item2 is int && (int)item2 == 0)
				{
					return;
				}
			}
			throw new InvalidOperationException("重排后即时添加没有向原命令传递 50000 CR");
		}
		finally
		{
			numericUpDown2.Value = value2;
			comboBox.SelectedIndex = selectedIndex;
		}
	}
}
