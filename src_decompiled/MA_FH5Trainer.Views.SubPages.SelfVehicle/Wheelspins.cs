using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Wheelspins : Page, IComponentConnector
{
	public MiscCheats MiscCheats = MA_FH5Trainer.Resources.Cheats.GetClass<MiscCheats>();

	internal NumericUpDown WSBox;

	internal NumericUpDown SWSBox;

	internal NumericUpDown SellBox;

	internal ToggleSwitch SellHackToggle;

	internal NumericUpDown PrizeBox;

	internal ToggleSwitch PrizeHackToggle;

	internal NumericUpDown emoteIdBox;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public WheelspinsViewModel ViewModel { get; }

	public UnlocksCheats UnlocksCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<UnlocksCheats>();

	public Wheelspins()
	{
		base.DataContext = this;
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new WheelspinsViewModel();
		InitializeComponent();
	}

	private async void EmoteSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch && emoteIdBox.Value.HasValue && MainWindow != null && MainWindow.ViewModel.Attached)
			{
				toggleSwitch.IsEnabled = false;
				if (UnlocksCheatsFh5.EmoteDetourAddress == 0)
				{
					await UnlocksCheatsFh5.CheatEmote();
				}
				toggleSwitch.IsEnabled = true;
				if (UnlocksCheatsFh5.EmoteDetourAddress == 0)
				{
					toggleSwitch.Toggled -= EmoteSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += EmoteSwitch_OnToggled;
				}
				else
				{
					int write = (int)emoteIdBox.Value.Value;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.EmoteDetourAddress + 32, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.EmoteDetourAddress + 31, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void EmoteIdBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (UnlocksCheatsFh5.EmoteDetourAddress != 0 && e.NewValue.HasValue)
			{
				int write = (int)e.NewValue.Value;
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.EmoteDetourAddress + 32, write);
			}
		}
	}

	private async void SellHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.SellFactorDetourAddress == 0)
				{
					await MiscCheats.CheatSellFactor();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.SellFactorDetourAddress == 0)
				{
					toggleSwitch.Toggled -= SellHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += SellHackToggle_Toggled;
				}
				else
				{
					int write = (int)SellBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SellFactorDetourAddress + 29, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SellFactorDetourAddress + 28, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void SellBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (MiscCheats.SellFactorDetourAddress != 0)
			{
				int write = (int)SellBox.Value.GetValueOrDefault();
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.SellFactorDetourAddress + 29, write);
			}
		}
	}

	private async void PrizeHackToggle_Toggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (MiscCheats.PrizeScaleDetourAddress == 0)
				{
					await MiscCheats.CheatPrizeScale();
				}
				toggleSwitch.IsEnabled = true;
				if (MiscCheats.PrizeScaleDetourAddress == 0)
				{
					toggleSwitch.Toggled -= PrizeHackToggle_Toggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += PrizeHackToggle_Toggled;
				}
				else
				{
					float write = (float)PrizeBox.Value.GetValueOrDefault();
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.PrizeScaleDetourAddress + 28, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(MiscCheats.PrizeScaleDetourAddress + 27, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
				}
			}
		}
	}

	private void PrizeBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (MiscCheats.PrizeScaleDetourAddress != 0)
		{
			float write = (float)PrizeBox.Value.GetValueOrDefault();
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(MiscCheats.PrizeScaleDetourAddress + 28), write);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.1.0;component/views/subpages/selfvehicle/wheelspins.xaml", UriKind.Relative);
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
			WSBox = (NumericUpDown)target;
			break;
		case 2:
			SWSBox = (NumericUpDown)target;
			break;
		case 3:
			SellBox = (NumericUpDown)target;
			SellBox.ValueChanged += SellBox_ValueChanged;
			break;
		case 4:
			SellHackToggle = (ToggleSwitch)target;
			SellHackToggle.Toggled += SellHackToggle_Toggled;
			break;
		case 5:
			PrizeBox = (NumericUpDown)target;
			PrizeBox.ValueChanged += PrizeBox_ValueChanged;
			break;
		case 6:
			PrizeHackToggle = (ToggleSwitch)target;
			PrizeHackToggle.Toggled += PrizeHackToggle_Toggled;
			break;
		case 7:
			emoteIdBox = (NumericUpDown)target;
			emoteIdBox.ValueChanged += EmoteIdBox_OnValueChanged;
			break;
		case 8:
			((ToggleSwitch)target).Toggled += EmoteSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
