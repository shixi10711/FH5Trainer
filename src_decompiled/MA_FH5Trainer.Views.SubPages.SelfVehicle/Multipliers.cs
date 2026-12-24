using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Multipliers : Page, IComponentConnector
{
	public MiscCheats MiscCheats = MA_FH5Trainer.Resources.Cheats.GetClass<MiscCheats>();

	internal NumericUpDown DriftBox;

	internal ToggleSwitch DriftHackToggle;

	internal NumericUpDown SpeedBox;

	internal ToggleSwitch SpeedHackToggle;

	internal NumericUpDown SignBox;

	internal ToggleSwitch SignHackToggle;

	internal NumericUpDown TrapBox;

	internal ToggleSwitch TrapHackToggle;

	internal NumericUpDown SkillBox;

	internal ToggleSwitch SkillHackToggle;

	private bool _contentLoaded;

	public MultipliersViewModel ViewModel { get; }

	public Multipliers()
	{
		base.DataContext = this;
		ViewModel = new MultipliersViewModel();
		InitializeComponent();
	}

	private async void DriftHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.DriftScoreMultiplierDetourAddress == 0)
				{
					await MiscCheats.CheatDriftScoreMultiplier();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.DriftScoreMultiplierDetourAddress == 0)
				{
					toggleSwitch.Toggled -= DriftHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += DriftHackToggle_Toggled;
				}
				else
				{
					float write = (float)DriftBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DriftScoreMultiplierDetourAddress + 32, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DriftScoreMultiplierDetourAddress + 31, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void DriftBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (MiscCheats.DriftScoreMultiplierDetourAddress != 0)
		{
			float write = (float)DriftBox.Value.GetValueOrDefault();
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheats.DriftScoreMultiplierDetourAddress + 32), write);
		}
	}

	private void SpeedBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (MiscCheats.SpeedZoneMultiplierDetourAddress != 0)
		{
			float write = (float)SpeedBox.Value.GetValueOrDefault();
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheats.SpeedZoneMultiplierDetourAddress + 32), write);
		}
	}

	private async void SpeedHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.SpeedZoneMultiplierDetourAddress == 0)
				{
					await MiscCheats.CheatSpeedZoneMultiplier();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.SpeedZoneMultiplierDetourAddress == 0)
				{
					toggleSwitch.Toggled -= SpeedHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += SpeedHackToggle_Toggled;
				}
				else
				{
					float write = (float)SpeedBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SpeedZoneMultiplierDetourAddress + 32, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SpeedZoneMultiplierDetourAddress + 31, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void SignBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (MiscCheats.DangerSign1DetourAddress != 0 && MiscCheats.DangerSign2DetourAddress != 0 && MiscCheats.DangerSign3DetourAddress != 0)
			{
				float write = (float)SignBox.Value.GetValueOrDefault();
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign1DetourAddress + 56, write);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign2DetourAddress + 53, write);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign3DetourAddress + 53, write);
			}
		}
	}

	private async void SignHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.DangerSign1DetourAddress == 0 || MiscCheats.DangerSign2DetourAddress == 0 || MiscCheats.DangerSign3DetourAddress == 0)
				{
					await MiscCheats.CheatDangerSignMultiplier();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.DangerSign1DetourAddress == 0 || MiscCheats.DangerSign2DetourAddress == 0 || MiscCheats.DangerSign3DetourAddress == 0)
				{
					toggleSwitch.Toggled -= SignHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += SignHackToggle_Toggled;
					return;
				}
				float write = (float)SignBox.Value.GetValueOrDefault();
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign1DetourAddress + 56, write);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign2DetourAddress + 53, write);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign3DetourAddress + 53, write);
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign1DetourAddress + 55, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign2DetourAddress + 52, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.DangerSign3DetourAddress + 52, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void TrapHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.SpeedTrapMultiplierDetourAddress == 0)
				{
					await MiscCheats.CheatSpeedTrapMultiplier();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.SpeedTrapMultiplierDetourAddress == 0)
				{
					toggleSwitch.Toggled -= TrapHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += TrapHackToggle_Toggled;
				}
				else
				{
					float write = (float)TrapBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SpeedTrapMultiplierDetourAddress + 53, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SpeedTrapMultiplierDetourAddress + 52, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void TrapBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (MiscCheats.SpeedTrapMultiplierDetourAddress != 0)
		{
			float write = (float)TrapBox.Value.GetValueOrDefault();
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheats.SpeedTrapMultiplierDetourAddress + 53), write);
		}
	}

	private async void SkillHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.SkillScoreMultiplierDetourAddress == 0)
				{
					await MiscCheats.CheatSkillScoreMultiplier();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.SkillScoreMultiplierDetourAddress == 0)
				{
					toggleSwitch.Toggled -= SkillHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += SkillHackToggle_Toggled;
				}
				else
				{
					int write = (int)SkillBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SkillScoreMultiplierDetourAddress + 29, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SkillScoreMultiplierDetourAddress + 28, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void SkillBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (MiscCheats.SkillScoreMultiplierDetourAddress != 0)
			{
				int write = (int)SkillBox.Value.GetValueOrDefault();
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SkillScoreMultiplierDetourAddress + 29, write);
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.2.0;component/views/subpages/selfvehicle/multipliers.xaml", UriKind.Relative);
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
			DriftBox = (NumericUpDown)target;
			DriftBox.ValueChanged += DriftBox_ValueChanged;
			break;
		case 2:
			DriftHackToggle = (ToggleSwitch)target;
			DriftHackToggle.Toggled += DriftHackToggle_Toggled;
			break;
		case 3:
			SpeedBox = (NumericUpDown)target;
			SpeedBox.ValueChanged += SpeedBox_ValueChanged;
			break;
		case 4:
			SpeedHackToggle = (ToggleSwitch)target;
			SpeedHackToggle.Toggled += SpeedHackToggle_Toggled;
			break;
		case 5:
			SignBox = (NumericUpDown)target;
			SignBox.ValueChanged += SignBox_ValueChanged;
			break;
		case 6:
			SignHackToggle = (ToggleSwitch)target;
			SignHackToggle.Toggled += SignHackToggle_Toggled;
			break;
		case 7:
			TrapBox = (NumericUpDown)target;
			TrapBox.ValueChanged += TrapBox_ValueChanged;
			break;
		case 8:
			TrapHackToggle = (ToggleSwitch)target;
			TrapHackToggle.Toggled += TrapHackToggle_Toggled;
			break;
		case 9:
			SkillBox = (NumericUpDown)target;
			SkillBox.ValueChanged += SkillBox_ValueChanged;
			break;
		case 10:
			SkillHackToggle = (ToggleSwitch)target;
			SkillHackToggle.Toggled += SkillHackToggle_Toggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
