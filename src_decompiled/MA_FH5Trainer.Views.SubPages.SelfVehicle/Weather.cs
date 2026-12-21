using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using MA_FH5Trainer.Cheats;
using MA_FH5Trainer.Concurrency;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public sealed class Weather : Page, IDisposable
{
	private readonly ComboBox _kind;

	private readonly Slider _strength;

	private readonly ToggleSwitch _hold;

	private readonly Button _read;

	private readonly Button _apply;

	private readonly TextBlock _status;

	private readonly DispatcherTimer _timer = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(100.0)
	};

	private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

	private readonly SerializedBackgroundWork _work = new SerializedBackgroundWork();

	private WeatherSession? _session;

	private bool _busy;

	private bool _disposed;

	private bool _changing;

	private bool _applying;

	private int _generation;

	public Weather()
	{
		NameScope.SetNameScope(this, new NameScope());
		StackPanel panel = new StackPanel();
		base.Content = panel;
		_kind = Add<ComboBox>(new ComboBox
		{
			ItemsSource = WeatherPresets.Names,
			SelectedIndex = 1
		}, "WeatherType");
		_strength = Add<Slider>(new Slider
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Value = 100.0,
			TickFrequency = 1.0,
			IsSnapToTickEnabled = true
		}, "WeatherStrength");
		_read = Add<Button>(new Button
		{
			Content = "读取当前天气"
		}, "ReadWeather");
		_apply = Add<Button>(new Button
		{
			Content = "应用天气与强度"
		}, "ApplyWeather");
		_hold = Add<ToggleSwitch>(new ToggleSwitch(), "HoldWeather");
		_status = Add<TextBlock>(new TextBlock
		{
			Text = "选择一种天气，统一强度范围 0–100%",
			TextWrapping = TextWrapping.Wrap
		}, "WeatherStatus");
		_read.Click += async delegate
		{
			await ReadCurrent();
		};
		_apply.Click += async delegate
		{
			if (!_busy && !_disposed && !App.IsUiSmoke)
			{
				if (!_hold.IsOn)
				{
					_hold.IsOn = true;
				}
				else
				{
					await EnableWeather();
				}
			}
		};
		_hold.Toggled += async delegate
		{
			if (!_changing && !App.IsUiSmoke)
			{
				if (!_hold.IsOn)
				{
					StopHolding();
				}
				else
				{
					await EnableWeather();
				}
			}
		};
		_kind.SelectionChanged += async delegate
		{
			if (_hold.IsOn && !_busy)
			{
				await ApplySelection();
			}
		};
		_strength.ValueChanged += async delegate
		{
			if (_hold.IsOn && !_busy)
			{
				await ApplySelection();
			}
		};
		_timer.Tick += async delegate
		{
			if (!_busy)
			{
				await ApplySelection();
			}
		};
		T Add<T>(T control, string name) where T : notnull, FrameworkElement
		{
			control.Name = name;
			RegisterName(name, control);
			panel.Children.Add(control);
			return control;
		}
	}

	private async Task<bool> Ready()
	{
		WeatherSession previous = _session;
		bool flag = previous != null;
		if (flag)
		{
			flag = await _work.Run(() => previous.Read() != null);
		}
		if (flag)
		{
			return true;
		}
		if (previous != null)
		{
			await _work.Run(delegate
			{
				previous.Dispose();
				return true;
			});
		}
		_session = null;
		int pid = MainWindow.Instance?.ViewModel.TargetPid ?? 0;
		if (pid <= 0)
		{
			_status.Text = "请先进入地平线5";
			return false;
		}
		_status.Text = "正在连接天气管理器…";
		try
		{
			WeatherSession session = await Task.Run(() => WeatherSession.Find(pid, _lifetime.Token), _lifetime.Token);
			if (!_disposed)
			{
				MainWindow? instance = MainWindow.Instance;
				if (instance != null && instance.ViewModel.TargetPid == pid)
				{
					_session = session;
					return true;
				}
			}
			await _work.Run(delegate
			{
				session.Dispose();
				return true;
			});
			return false;
		}
		catch (OperationCanceledException)
		{
			if (!_disposed)
			{
				_status.Text = "已取消天气读取";
			}
		}
		catch (Exception ex2)
		{
			if (!_disposed)
			{
				_status.Text = "天气读取失败：" + ex2.Message;
			}
		}
		return false;
	}

	private void Busy(bool busy)
	{
		_busy = busy;
		ComboBox kind = _kind;
		Slider strength = _strength;
		Button read = _read;
		Button apply = _apply;
		bool flag2 = (_hold.IsEnabled = !busy);
		bool flag4 = (apply.IsEnabled = flag2);
		bool flag6 = (read.IsEnabled = flag4);
		bool isEnabled = (strength.IsEnabled = flag6);
		kind.IsEnabled = isEnabled;
	}

	private async Task ReadCurrent()
	{
		if (_busy || _disposed || App.IsUiSmoke)
		{
			return;
		}
		Busy(busy: true);
		try
		{
			if (!(await Ready()) || _disposed)
			{
				return;
			}
			WeatherSession session = _session;
			WeatherReading weatherReading = await _work.Run(session.Read);
			if (!_disposed)
			{
				if (weatherReading == null)
				{
					_status.Text = "未读到有效天气参数";
					return;
				}
				_kind.SelectedIndex = weatherReading.Kind;
				_strength.Value = ((weatherReading.PrecipitationType == 0) ? (weatherReading.Atmosphere * 100f) : (weatherReading.Precipitation * 100f));
				_status.Text = $"已读取：{WeatherPresets.Names[weatherReading.Kind]} · 降水强度 {weatherReading.Precipitation:P0}";
			}
		}
		finally
		{
			if (!_disposed)
			{
				Busy(busy: false);
			}
		}
	}

	private async Task EnableWeather()
	{
		if (_busy || _disposed || App.IsUiSmoke)
		{
			return;
		}
		Busy(busy: true);
		try
		{
			if (!(await Ready()))
			{
				SetHold(value: false);
			}
			else
			{
				if (_disposed)
				{
					return;
				}
				WeatherSession session = _session;
				if (!(await _work.Run(() => session.PrepareAsync().GetAwaiter().GetResult())))
				{
					if (!_disposed)
					{
						SetHold(value: false);
						_status.Text = "当前游戏的天气更新入口无法连接，请重新进入游戏世界后重试";
					}
				}
				else if (!_disposed && await ApplySelection() && !_disposed)
				{
					_timer.Start();
				}
			}
		}
		finally
		{
			if (!_disposed)
			{
				Busy(busy: false);
			}
		}
	}

	private async Task<bool> ApplySelection()
	{
		if (_disposed || App.IsUiSmoke || _applying || !_hold.IsOn || _session == null)
		{
			return false;
		}
		_applying = true;
		WeatherSession session = _session;
		int generation = _generation;
		int kind = _kind.SelectedIndex;
		float strength = (float)(_strength.Value / 100.0);
		try
		{
			(bool, WeatherReading) tuple = await _work.Run(delegate
			{
				if (Volatile.Read(ref _generation) != generation)
				{
					return ((bool Applied, WeatherReading Reading))(Applied: false, Reading: null);
				}
				bool num3 = session.ApplyPreset(kind, strength);
				return (Applied: num3, Reading: num3 ? session.Read() : null);
			});
			if (_disposed || generation != _generation || !_hold.IsOn)
			{
				return false;
			}
			if (!tuple.Item1)
			{
				_timer.Stop();
				SetHold(value: false);
				_session = null;
				await _work.Run(delegate
				{
					session.Dispose();
					return true;
				});
				if (!_disposed)
				{
					_status.Text = "天气写入失败或游戏世界已变化，请重新应用";
				}
				return false;
			}
			WeatherReading item = tuple.Item2;
			int num = kind;
			bool flag = ((num == 0 || num == 5) ? true : false);
			float num2 = (flag ? 0f : strength);
			bool flag2 = item != null && item.PrecipitationType == WeatherPresets.PrecipitationType(kind) && (double)Math.Abs(item.Precipitation - num2) < 0.03;
			_status.Text = $"正在保持：{WeatherPresets.Names[kind]} · 强度 {strength * 100f:0}% · " + (flag2 ? "游戏已接收" : "等待游戏更新");
			return true;
		}
		catch (Exception ex)
		{
			if (!_disposed && generation == _generation)
			{
				_timer.Stop();
				SetHold(value: false);
				StopHolding();
				_status.Text = "天气操作失败：" + ex.Message;
			}
			return false;
		}
		finally
		{
			_applying = false;
		}
	}

	private void SetHold(bool value)
	{
		_changing = true;
		try
		{
			_hold.IsOn = value;
		}
		finally
		{
			_changing = false;
		}
	}

	private async void StopHolding()
	{
		_timer.Stop();
		int generation = Interlocked.Increment(ref _generation);
		WeatherSession session = _session;
		try
		{
			bool flag = session == null;
			if (!flag)
			{
				flag = await _work.Run(session.Restore);
			}
			bool flag2 = flag;
			if (!_disposed && generation == _generation)
			{
				_status.Text = (flag2 ? "已恢复原天气控制，跟随游戏自然变化" : "天气对象已变化，已停止保持");
			}
		}
		catch (Exception ex)
		{
			if (!_disposed && generation == _generation)
			{
				_status.Text = "天气恢复失败：" + ex.Message;
			}
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Interlocked.Increment(ref _generation);
			_timer.Stop();
			_lifetime.Cancel();
			WeatherSession session = _session;
			_session = null;
			if (session != null)
			{
				_ = ReleaseSession(session);
			}
		}
	}

	private async Task ReleaseSession(WeatherSession session)
	{
		WeatherSession session2 = session;
		try
		{
			await _work.Run(delegate
			{
				session2.Dispose();
				return true;
			});
		}
		catch
		{
		}
	}
}
