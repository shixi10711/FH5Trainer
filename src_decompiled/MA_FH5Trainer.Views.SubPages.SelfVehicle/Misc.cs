using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Misc : Page, IComponentConnector
{
	internal TextBox NameBox;

	internal ComboBox MainComboBox;

	internal NumericUpDown MainValueBox;

	internal ToggleSwitch MainToggleSwitch;

	internal Button TeleportButton;

	internal TextBlock TeleportStatus;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public MiscViewModel ViewModel { get; }

	private static MiscCheats MiscCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<MiscCheats>();

	private static CarCheats CarCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>();

	public Misc()
	{
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new MiscViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private async void NameSpooferSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleSwitch toggleSwitch))
		{
			return;
		}
		ViewModel.SpooferUiElementsEnabled = false;
		if (MiscCheatsFh5.NameDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatName();
		}
		ViewModel.SpooferUiElementsEnabled = true;
		if (MiscCheatsFh5.NameDetourAddress == 0)
		{
			toggleSwitch.Toggled -= NameSpooferSwitch_OnToggled;
			toggleSwitch.IsOn = false;
			toggleSwitch.Toggled += NameSpooferSwitch_OnToggled;
			return;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.NameDetourAddress + 85, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			if (!string.IsNullOrEmpty(NameBox.Text))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(NameBox.Text);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(MiscCheatsFh5.NameDetourAddress + 86, bytes);
			}
		}
	}

	private void NameBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		if (MiscCheatsFh5.NameDetourAddress != 0 && !string.IsNullOrEmpty(NameBox.Text))
		{
			byte[] bytes = Encoding.Unicode.GetBytes(NameBox.Text);
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(checked(MiscCheatsFh5.NameDetourAddress + 86), bytes);
		}
	}

	internal async Task PrepareTeleportAsync()
	{
		if (App.IsUiSmoke)
		{
			return;
		}
		TeleportButton.IsEnabled = false;
		SetTeleportStatus("正在初始化瞬移…");
		try
		{
			await CarCheatsFh5.CheatWaypoint();
			SetTeleportStatus((CarCheatsFh5.WaypointDetourAddress == 0) ? "初始化失败，点击瞬移重试" : (CarCheatsFh5.NavigationReady ? "就绪：设置导航点后按 F10 瞬移" : "车包瞬移就绪；导航入口尚未就绪，按 F10 重试"));
		}
		catch (Exception ex)
		{
			StartupDiagnostics.Failure("teleport.prepare.failed", ex);
			SetTeleportStatus("初始化失败：" + ex.Message);
		}
		finally
		{
			TeleportButton.IsEnabled = true;
		}
	}

	private async void TeleportButton_OnClick(object sender, RoutedEventArgs e)
	{
		await TeleportOnceAsync();
	}

	private void SetTeleportStatus(string text)
	{
		TeleportStatus.Text = text;
		MainWindow?.ReportOperationStatus(text);
	}

	internal async Task TeleportOnceAsync()
	{
		if (App.IsUiSmoke)
		{
			return;
		}
		MainWindow? mainWindow = MainWindow;
		if (mainWindow == null || !mainWindow.ViewModel.Attached || !TeleportButton.IsEnabled)
		{
			return;
		}
		TeleportButton.IsEnabled = false;
		SetTeleportStatus("正在瞬移…");
		try
		{
			SetTeleportStatus(await CarCheatsFh5.TeleportOnce(MainWindow.ViewModel.TargetPid, MainWindow.PlayerPose, () => MainWindow.PlayerPose));
		}
		catch (Exception ex)
		{
			StartupDiagnostics.Failure("teleport.execute.failed", ex);
			SetTeleportStatus("瞬移失败：" + ex.Message);
		}
		finally
		{
			TeleportButton.IsEnabled = true;
		}
	}

	private void MainComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && MainToggleSwitch != null && MainValueBox != null)
		{
			MainToggleSwitch.Toggled -= MainToggleSwitch_OnToggled;
			MainValueBox.ValueChanged -= MainValueBox_OnValueChanged;
			switch (comboBox.SelectedIndex)
			{
			case 0:
				MainValueBox.Value = ViewModel.SkillTreeWideEditValue;
				MainToggleSwitch.IsOn = ViewModel.SkillTreeWideEditEnabled;
				break;
			case 1:
				MainValueBox.Value = ViewModel.SkillTreeCostValue;
				MainToggleSwitch.IsOn = ViewModel.SkillTreeCostEnabled;
				break;
			case 2:
				MainValueBox.Value = ViewModel.DroneModeHeightValue;
				MainToggleSwitch.IsOn = ViewModel.DroneModeHeightEnabled;
				break;
			}
			NumericUpDown mainValueBox = MainValueBox;
			int num;
			switch (comboBox.SelectedIndex)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
				num = 0;
				break;
			case 5:
				num = int.MinValue;
				break;
			case 12:
				num = 1;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
			mainValueBox.Minimum = num;
			mainValueBox = MainValueBox;
			int num2;
			switch (comboBox.SelectedIndex)
			{
			case 0:
			case 1:
			case 2:
			case 4:
			case 5:
			case 12:
				num2 = int.MaxValue;
				break;
			case 3:
			case 8:
			case 10:
			case 11:
				num2 = 10;
				break;
			case 6:
			case 7:
			case 9:
				num2 = 1;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
			mainValueBox.Maximum = num2;
			mainValueBox = MainValueBox;
			double interval;
			switch (comboBox.SelectedIndex)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 8:
			case 10:
			case 11:
			case 12:
				interval = 1.0;
				break;
			case 6:
			case 7:
			case 9:
				interval = 0.1;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
			mainValueBox.Interval = interval;
			MainValueBox.ValueChanged += MainValueBox_OnValueChanged;
			MainToggleSwitch.Toggled += MainToggleSwitch_OnToggled;
		}
	}

	private void MainValueBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		WriteValue(e);
	}

	private void WriteValue(RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			switch (MainComboBox.SelectedIndex)
			{
			case 0:
				ViewModel.SkillTreeWideEditValue = Convert.ToSingle(e.NewValue);
				if (MiscCheatsFh5.SkillTreeWideEditDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreeWideEditDetourAddress + 28, ViewModel.SkillTreeWideEditValue);
				}
				break;
			case 1:
				ViewModel.SkillTreeCostValue = Convert.ToInt32(e.NewValue);
				if (MiscCheatsFh5.SkillTreePerksCostDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreePerksCostDetourAddress + 27, ViewModel.SkillTreeCostValue);
				}
				break;
			case 2:
				ViewModel.DroneModeHeightValue = Convert.ToSingle(e.NewValue);
				if (MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress + 30, ViewModel.DroneModeHeightValue);
				}
				break;
			}
		}
	}

	private async void MainToggleSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			ViewModel.MainUiElementsEnabled = false;
			await EnableCheat(toggleSwitch);
			ViewModel.MainUiElementsEnabled = true;
		}
	}

	private async Task EnableCheat(ToggleSwitch toggleSwitch)
	{
		switch (MainComboBox.SelectedIndex)
		{
		case 0:
			await SkillTreeWideEdit(toggleSwitch.IsOn);
			break;
		case 1:
			await SkillTreePerksCost(toggleSwitch.IsOn);
			break;
		case 2:
			await DroneModeHeight(toggleSwitch.IsOn);
			break;
		}
	}

	private async Task PrizeScale(bool toggled)
	{
		if (MiscCheatsFh5.PrizeScaleDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatPrizeScale();
		}
		checked
		{
			if (MiscCheatsFh5.PrizeScaleDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.PrizeScaleDetourAddress + 27, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.PrizeScaleDetourAddress + 28, Convert.ToSingle(MainValueBox.Value));
				ViewModel.SpinPrizeScaleEnabled = toggled;
			}
		}
	}

	private async Task SellFactor(bool toggled)
	{
		if (MiscCheatsFh5.SellFactorDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSellFactor();
		}
		checked
		{
			if (MiscCheatsFh5.SellFactorDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SellFactorDetourAddress + 28, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SellFactorDetourAddress + 29, Convert.ToInt32(MainValueBox.Value));
				ViewModel.SpinSellFactorEnabled = toggled;
			}
		}
	}

	private async Task SkillScoreMultiplier(bool toggled)
	{
		if (MiscCheatsFh5.SkillScoreMultiplierDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSkillScoreMultiplier();
		}
		checked
		{
			if (MiscCheatsFh5.SkillScoreMultiplierDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillScoreMultiplierDetourAddress + 28, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillScoreMultiplierDetourAddress + 29, Convert.ToInt32(MainValueBox.Value));
				ViewModel.SkillScoreMultiplierEnabled = toggled;
			}
		}
	}

	private async Task DriftScoreMultiplier(bool toggled)
	{
		if (MiscCheatsFh5.DriftScoreMultiplierDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatDriftScoreMultiplier();
		}
		checked
		{
			if (MiscCheatsFh5.DriftScoreMultiplierDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DriftScoreMultiplierDetourAddress + 31, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DriftScoreMultiplierDetourAddress + 32, Convert.ToSingle(MainValueBox.Value));
				ViewModel.DriftScoreMultiplierEnabled = toggled;
			}
		}
	}

	private async Task SkillTreeWideEdit(bool toggled)
	{
		if (MiscCheatsFh5.SkillTreeWideEditDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSkillTreeWideEdit();
		}
		checked
		{
			if (MiscCheatsFh5.SkillTreeWideEditDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreeWideEditDetourAddress + 27, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreeWideEditDetourAddress + 28, Convert.ToSingle(MainValueBox.Value));
				ViewModel.SkillTreeWideEditEnabled = toggled;
			}
		}
	}

	private async Task SkillTreePerksCost(bool toggled)
	{
		if (MiscCheatsFh5.SkillTreePerksCostDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSkillTreePerksCost();
		}
		checked
		{
			if (MiscCheatsFh5.SkillTreePerksCostDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreePerksCostDetourAddress + 26, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SkillTreePerksCostDetourAddress + 27, Convert.ToInt32(MainValueBox.Value));
				ViewModel.SkillTreeCostEnabled = toggled;
			}
		}
	}

	private async Task MissionTimeScale(bool toggled)
	{
		if (MiscCheatsFh5.MissionTimeScaleDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatMissionTimeScale();
		}
		checked
		{
			if (MiscCheatsFh5.MissionTimeScaleDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.MissionTimeScaleDetourAddress + 34, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.MissionTimeScaleDetourAddress + 35, Convert.ToSingle(MainValueBox.Value));
				ViewModel.MissionTimeScaleEnabled = toggled;
			}
		}
	}

	private async Task TrailblazerTimeScale(bool toggled)
	{
		if (MiscCheatsFh5.TrailblazerTimeScaleDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatTrailblazerTimeScale();
		}
		checked
		{
			if (MiscCheatsFh5.TrailblazerTimeScaleDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.TrailblazerTimeScaleDetourAddress + 34, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.TrailblazerTimeScaleDetourAddress + 35, Convert.ToSingle(MainValueBox.Value));
				ViewModel.TrailblazerTimeScaleEnabled = toggled;
			}
		}
	}

	private async Task SpeedZoneMultiplier(bool toggled)
	{
		if (MiscCheatsFh5.SpeedZoneMultiplierDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSpeedZoneMultiplier();
		}
		checked
		{
			if (MiscCheatsFh5.SpeedZoneMultiplierDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SpeedZoneMultiplierDetourAddress + 31, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SpeedZoneMultiplierDetourAddress + 32, Convert.ToSingle(MainValueBox.Value));
				ViewModel.SpeedZoneMultiplierEnabled = toggled;
			}
		}
	}

	private async Task RaceTimeScale(bool toggled)
	{
		if (MiscCheatsFh5.RaceTimeScaleDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatRaceTimeScale();
		}
		checked
		{
			if (MiscCheatsFh5.RaceTimeScaleDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.RaceTimeScaleDetourAddress + 52, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.RaceTimeScaleDetourAddress + 53, Convert.ToSingle(MainValueBox.Value));
				ViewModel.RaceTimeScaleEnabled = toggled;
			}
		}
	}

	private async Task DangerSignMultiplier(bool toggled)
	{
		if (MiscCheatsFh5.DangerSign1DetourAddress == 0 || MiscCheatsFh5.DangerSign2DetourAddress == 0 || MiscCheatsFh5.DangerSign3DetourAddress == 0)
		{
			await MiscCheatsFh5.CheatDangerSignMultiplier();
		}
		checked
		{
			if (MiscCheatsFh5.DangerSign1DetourAddress != 0 && MiscCheatsFh5.DangerSign2DetourAddress != 0 && MiscCheatsFh5.DangerSign3DetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign1DetourAddress + 55, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign1DetourAddress + 56, Convert.ToSingle(MainValueBox.Value));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign2DetourAddress + 52, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign2DetourAddress + 53, Convert.ToSingle(MainValueBox.Value));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign3DetourAddress + 52, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DangerSign3DetourAddress + 53, Convert.ToSingle(MainValueBox.Value));
				ViewModel.DangerSignMultiplierEnabled = toggled;
			}
		}
	}

	private async Task SpeedTrapMultiplier(bool toggled)
	{
		if (MiscCheatsFh5.SpeedTrapMultiplierDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatSpeedTrapMultiplier();
		}
		checked
		{
			if (MiscCheatsFh5.SpeedTrapMultiplierDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SpeedTrapMultiplierDetourAddress + 52, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.SpeedTrapMultiplierDetourAddress + 53, Convert.ToSingle(MainValueBox.Value));
				ViewModel.SpeedTrapMultiplierEnabled = toggled;
			}
		}
	}

	private async Task DroneModeHeight(bool toggled)
	{
		if (MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress == 0)
		{
			await MiscCheatsFh5.CheatDroneModeMaxHeightMulti();
		}
		checked
		{
			if (MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress + 29, toggled ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheatsFh5.DroneModeMaxHeightMultiDetourAddress + 30, Convert.ToSingle(MainValueBox.Value));
				ViewModel.DroneModeHeightEnabled = toggled;
			}
		}
	}

	private async void UnbreakableSkillScoreSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (MiscCheatsFh5.UnbreakableSkillScoreDetourAddress == 0)
			{
				await MiscCheatsFh5.CheatUnbreakableSkillScore();
			}
			toggleSwitch.IsEnabled = true;
			if (MiscCheatsFh5.UnbreakableSkillScoreDetourAddress == 0)
			{
				toggleSwitch.Toggled -= UnbreakableSkillScoreSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled -= UnbreakableSkillScoreSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheatsFh5.UnbreakableSkillScoreDetourAddress + 26), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void RemoveBuildCapSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (MiscCheatsFh5.RemoveBuildCapDetourAddress == 0)
			{
				await MiscCheatsFh5.CheatRemoveBuildCap();
			}
			toggleSwitch.IsEnabled = true;
			if (MiscCheatsFh5.RemoveBuildCapDetourAddress == 0)
			{
				toggleSwitch.Toggled -= RemoveBuildCapSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled -= RemoveBuildCapSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheatsFh5.RemoveBuildCapDetourAddress + 22), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.6.0;component/views/subpages/selfvehicle/misc.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			NameBox = (TextBox)target;
			NameBox.TextChanged += NameBox_OnTextChanged;
			break;
		case 2:
			((ToggleSwitch)target).Toggled += NameSpooferSwitch_OnToggled;
			break;
		case 3:
			MainComboBox = (ComboBox)target;
			MainComboBox.SelectionChanged += MainComboBox_OnSelectionChanged;
			break;
		case 4:
			MainValueBox = (NumericUpDown)target;
			MainValueBox.ValueChanged += MainValueBox_OnValueChanged;
			break;
		case 5:
			MainToggleSwitch = (ToggleSwitch)target;
			MainToggleSwitch.Toggled += MainToggleSwitch_OnToggled;
			break;
		case 6:
			((ToggleSwitch)target).Toggled += RemoveBuildCapSwitch_OnToggled;
			break;
		case 7:
			((ToggleSwitch)target).Toggled += UnbreakableSkillScoreSwitch_OnToggled;
			break;
		case 8:
			TeleportButton = (Button)target;
			TeleportButton.Click += TeleportButton_OnClick;
			break;
		case 9:
			TeleportStatus = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
