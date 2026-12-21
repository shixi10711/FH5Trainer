using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.ViewModels.Windows;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class TimerFreezes : Page, IComponentConnector
{
	private static readonly GlobalHotkey _raceTimerHotkey = new GlobalHotkey("比赛计时器冻结", ModifierKeys.None, Key.F1, RaceTimerCallback, 300);

	private static readonly GlobalHotkey _trailblazerTimerHotkey = new GlobalHotkey("开拓者计时器冻结", ModifierKeys.None, Key.F2, TrailblazerTimerCallback, 300);

	private static readonly GlobalHotkey _missionTimerHotkey = new GlobalHotkey("任务计时器冻结", ModifierKeys.None, Key.F3, MissionTimerCallback, 300);

	private static MiscCheats MiscCheatsStatic = MA_FH5Trainer.Resources.Cheats.GetClass<MiscCheats>();

	public MiscCheats MiscCheats = MA_FH5Trainer.Resources.Cheats.GetClass<MiscCheats>();

	private bool _contentLoaded;

	private static void RaceTimerCallback()
	{
		nuint raceTimeScaleDetourAddress = MiscCheatsStatic.RaceTimeScaleDetourAddress;
		checked
		{
			if (raceTimeScaleDetourAddress != 0)
			{
				if (MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<byte>(raceTimeScaleDetourAddress + 52) == 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(raceTimeScaleDetourAddress + 52, (byte)1, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(raceTimeScaleDetourAddress + 53, 0f);
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(raceTimeScaleDetourAddress + 52, (byte)0, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(raceTimeScaleDetourAddress + 53, 1f);
				}
				_raceTimerHotkey.CanExecute = true;
			}
		}
	}

	private static void TrailblazerTimerCallback()
	{
		nuint trailblazerTimeScaleDetourAddress = MiscCheatsStatic.TrailblazerTimeScaleDetourAddress;
		checked
		{
			if (trailblazerTimeScaleDetourAddress != 0)
			{
				if (MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<byte>(trailblazerTimeScaleDetourAddress + 34) == 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(trailblazerTimeScaleDetourAddress + 34, (byte)1, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(trailblazerTimeScaleDetourAddress + 35, 0f);
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(trailblazerTimeScaleDetourAddress + 34, (byte)0, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(trailblazerTimeScaleDetourAddress + 35, 1f);
				}
				_trailblazerTimerHotkey.CanExecute = true;
			}
		}
	}

	private static void MissionTimerCallback()
	{
		nuint missionTimeScaleDetourAddress = MiscCheatsStatic.MissionTimeScaleDetourAddress;
		checked
		{
			if (missionTimeScaleDetourAddress != 0)
			{
				if (MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<byte>(missionTimeScaleDetourAddress + 34) == 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(missionTimeScaleDetourAddress + 34, (byte)1, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(missionTimeScaleDetourAddress + 35, 0f);
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(missionTimeScaleDetourAddress + 34, (byte)0, removeWriteProtection: true);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(missionTimeScaleDetourAddress + 35, 1f);
				}
				_missionTimerHotkey.CanExecute = true;
			}
		}
	}

	public TimerFreezes()
	{
		InitializeComponent();
		HotkeysManager.Register(_raceTimerHotkey);
		HotkeysManager.Register(_trailblazerTimerHotkey);
		HotkeysManager.Register(_missionTimerHotkey);
		if (MainWindow.Instance != null)
		{
			MainWindowViewModel viewModel = MainWindow.Instance.ViewModel;
			viewModel.Hotkeys.Add(_raceTimerHotkey);
			viewModel.Hotkeys.Add(_trailblazerTimerHotkey);
			viewModel.Hotkeys.Add(_missionTimerHotkey);
		}
	}

	private async void ToggleSwitch_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.RaceTimeScaleDetourAddress == 0)
				{
					await MiscCheats.CheatRaceTimeScale();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.RaceTimeScaleDetourAddress == 0)
				{
					toggleSwitch.Toggled -= ToggleSwitch_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += ToggleSwitch_Toggled;
				}
				else
				{
					bool isOn = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.RaceTimeScaleDetourAddress + 52, isOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.RaceTimeScaleDetourAddress + 53, isOn ? 0f : 1f);
					_raceTimerHotkey.CanExecute = true;
				}
			}
		}
	}

	private async void ToggleSwitch_Toggled_1(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.TrailblazerTimeScaleDetourAddress == 0)
				{
					await MiscCheats.CheatTrailblazerTimeScale();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.TrailblazerTimeScaleDetourAddress == 0)
				{
					toggleSwitch.Toggled -= ToggleSwitch_Toggled_1;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += ToggleSwitch_Toggled_1;
				}
				else
				{
					bool isOn = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.TrailblazerTimeScaleDetourAddress + 34, isOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.TrailblazerTimeScaleDetourAddress + 35, isOn ? 0f : 1f);
					_trailblazerTimerHotkey.CanExecute = true;
				}
			}
		}
	}

	private async void ToggleSwitch_Toggled_2(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.MissionTimeScaleDetourAddress == 0)
				{
					await MiscCheats.CheatMissionTimeScale();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.MissionTimeScaleDetourAddress == 0)
				{
					toggleSwitch.Toggled -= ToggleSwitch_Toggled_2;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += ToggleSwitch_Toggled_2;
				}
				else
				{
					bool isOn = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.MissionTimeScaleDetourAddress + 34, isOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.MissionTimeScaleDetourAddress + 35, isOn ? 0f : 1f);
					_missionTimerHotkey.CanExecute = true;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.0.0;component/views/subpages/selfvehicle/timerfreezes.xaml", UriKind.Relative);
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
			((ToggleSwitch)target).Toggled += ToggleSwitch_Toggled;
			break;
		case 2:
			((ToggleSwitch)target).Toggled += ToggleSwitch_Toggled_1;
			break;
		case 3:
			((ToggleSwitch)target).Toggled += ToggleSwitch_Toggled_2;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
