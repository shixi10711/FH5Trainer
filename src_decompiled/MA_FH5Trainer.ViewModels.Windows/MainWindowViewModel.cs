using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MA_FH5Trainer.Cheats;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Models;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using Memory;
using SocksAuth;
using MA_FH5Trainer.Views.Windows;
using MA_FH5Trainer.Configuration;

namespace MA_FH5Trainer.ViewModels.Windows;

public class MainWindowViewModel : ObservableObject
{
	[ObservableProperty]
	private string _applicationTitle = "地平线5修改器";

	[ObservableProperty]
	private string _attachedText = "等待游戏启动";

	[ObservableProperty]
	private string _platformText = "—";

	[ObservableProperty]
	private string _versionText = "—";

	[ObservableProperty]
	private bool _attached;

	[ObservableProperty]
	private bool _hotkeysEnabled;

	[ObservableProperty]
	private Brush _attachedBrush = Brushes.Gray;

	private readonly DispatcherTimer _timer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(1.0)
	};

	private bool _attaching;

	private bool _closed;

	private bool _elevationHintShown;

	public ObservableCollection<GlobalHotkey> Hotkeys { get; } = new ObservableCollection<GlobalHotkey>();


	public int TargetPid { get; private set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ApplicationTitle
	{
		get
		{
			return _applicationTitle;
		}
		[MemberNotNull("_applicationTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_applicationTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ApplicationTitle);
				_applicationTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ApplicationTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string AttachedText
	{
		get
		{
			return _attachedText;
		}
		[MemberNotNull("_attachedText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_attachedText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AttachedText);
				_attachedText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AttachedText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string PlatformText
	{
		get
		{
			return _platformText;
		}
		[MemberNotNull("_platformText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_platformText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PlatformText);
				_platformText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PlatformText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string VersionText
	{
		get
		{
			return _versionText;
		}
		[MemberNotNull("_versionText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_versionText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VersionText);
				_versionText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VersionText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Attached
	{
		get
		{
			return _attached;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_attached, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Attached);
				_attached = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Attached);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HotkeysEnabled
	{
		get
		{
			return _hotkeysEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hotkeysEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HotkeysEnabled);
				_hotkeysEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HotkeysEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Brush AttachedBrush
	{
		get
		{
			return _attachedBrush;
		}
		[MemberNotNull("_attachedBrush")]
		set
		{
			if (!EqualityComparer<Brush>.Default.Equals(_attachedBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AttachedBrush);
				_attachedBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AttachedBrush);
			}
		}
	}

	public MainWindowViewModel()
	{
		_timer.Tick += async delegate
		{
			await Attach();
		};
	}

	public async Task StartAsync()
	{
		_timer.Start();
		await Attach();
	}

	public void Close()
	{
		_closed = true;
		_timer.Stop();
	}

	private async Task Attach()
	{
		if (_closed || _attaching)
		{
			return;
		}
		_attaching = true;
		try
		{
			using Process process = Process.GetProcessesByName("ForzaHorizon5").FirstOrDefault();
			if (process == null)
			{
				if (Attached)
				{
					GameDiagnostics.Publish("game.connection.lost", new
					{
						pid = TargetPid,
						reason = "process_absent"
					});
					ICheatsBase[] array = MA_FH5Trainer.Resources.Cheats.g_CachedInstances.Values.OfType<ICheatsBase>().ToArray();
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Reset();
					}
					Attached = false;
					TargetPid = 0;
					PlatformText = "—";
					VersionText = "—";
				}
				AttachedText = "等待游戏启动";
				AttachedBrush = Brushes.Gray;
				return;
			}
			if (Attached && TargetPid == process.Id)
			{
				return;
			}
			if (TargetPid != process.Id)
			{
				ICheatsBase[] array = MA_FH5Trainer.Resources.Cheats.g_CachedInstances.Values.OfType<ICheatsBase>().ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Reset();
				}
			}
			if (_closed)
			{
				return;
			}
			Mem.OpenProcessResults openProcessResults = MA_FH5Trainer.Resources.Memory.GetInstance().OpenProcess(process.Id);
			if (openProcessResults != Mem.OpenProcessResults.Success)
			{
				GameDiagnostics.Publish("game.connection.denied", new
				{
					pid = process.Id,
					result = openProcessResults.ToString()
				});
				if (openProcessResults == Mem.OpenProcessResults.FailedToOpenHandle
					&& !Elevation.IsElevated()
					&& Elevation.IsProcessElevated(process.Id))
				{
					AttachedText = "游戏以管理员权限运行，请以管理员身份重启本工具";
					GameDiagnostics.Publish("game.connection.elevation_mismatch", new
					{
						pid = process.Id
					});
					if (!_elevationHintShown)
					{
						_elevationHintShown = true;
						System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
							"检测到《地平线5》正在以管理员权限运行，而本工具是普通权限，无法读写它的内存。\r\n\r\n点击\"是\"以管理员身份重新启动本工具，或用普通权限重新启动游戏。",
							"权限不一致", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Information);
						if (result == System.Windows.MessageBoxResult.Yes && Elevation.RelaunchElevated())
						{
							Close();
						}
					}
					return;
				}
				AttachedText = "无法连接游戏：" + openProcessResults;
				return;
			}
			string text = process.MainModule?.FileName ?? "";
			string text2 = (text.Contains("Microsoft.624F8B84B80", StringComparison.OrdinalIgnoreCase) ? "Microsoft / UWP" : (File.Exists(Path.Combine(Path.GetDirectoryName(text) ?? "", "OnlineFix64.dll")) ? "OnlineFix" : "Steam"));
			string text3 = (string.IsNullOrEmpty(text) ? "未知" : (FileVersionInfo.GetVersionInfo(text).FileVersion ?? "未知"));
			GameVerPlat instance = GameVerPlat.GetInstance();
			instance.Name = "Forza Horizon 5";
			instance.Type = GameVerPlat.GameType.Fh5;
			instance.Platform = text2;
			instance.Update = text3;
			TargetPid = process.Id;
			PlatformText = text2;
			VersionText = text3;
			AttachedText = "已连接地平线5";
			AttachedBrush = Brushes.MediumSeaGreen;
			Attached = true;
			StartupDiagnostics.Stage("game.attached", $"pid={TargetPid}; version={text3}; platform={text2}");
			await MainWindow.Instance?.InitializeFeaturesAfterAttachAsync();
			XboxDiagnosticRuntime.Start(TargetPid, text2, MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>());
		}
		catch (Exception ex)
		{
			StartupDiagnostics.Failure("game.attach.failed", ex);
			if (!_closed)
			{
				AttachedText = "等待可访问的游戏进程：" + ex.Message;
			}
		}
		finally
		{
			_attaching = false;
		}
	}
}
