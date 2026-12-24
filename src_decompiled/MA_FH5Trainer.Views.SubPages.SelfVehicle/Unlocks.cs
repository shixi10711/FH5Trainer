using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Unlocks : Page, IComponentConnector
{
	internal ComboBox InstantAddBox;

	internal NumericUpDown InstantAddValue;

	internal ComboBox UnlockBox;

	internal NumericUpDown ValueBox;

	internal ToggleSwitch UnlockSwitch;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public UnlocksViewModel ViewModel { get; }

	private static UnlocksCheats UnlocksCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<UnlocksCheats>();

	public Unlocks()
	{
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new UnlocksViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private async void ToggleSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch && MainWindow != null && MainWindow.ViewModel.Attached)
		{
			ViewModel.AreUiElementsEnabled = false;
			int num = UnlockBox.SelectedIndex switch
			{
				0 => (await SkillPoints(toggleSwitch.IsOn)) ? 1 : 0, 
				1 => (await Accolades(toggleSwitch.IsOn)) ? 1 : 0, 
				2 => (await Kudos(toggleSwitch.IsOn)) ? 1 : 0, 
				3 => (await Series(toggleSwitch.IsOn)) ? 1 : 0, 
				4 => (await Seasonal(toggleSwitch.IsOn)) ? 1 : 0, 
				_ => 0, 
			};
			ViewModel.AreUiElementsEnabled = true;
			if (num == 0)
			{
				toggleSwitch.Toggled -= ToggleSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += ToggleSwitch_OnToggled;
			}
		}
	}

	private async Task<bool> SkillPoints(bool toggled)
	{
		if (UnlocksCheatsFh5.SkillPointsDetourAddress == 0)
		{
			await UnlocksCheatsFh5.CheatSkillPoints();
		}
		if (UnlocksCheatsFh5.SkillPointsDetourAddress == 0)
		{
			return false;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SkillPointsDetourAddress + 25, toggled ? ((byte)1) : ((byte)0));
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SkillPointsDetourAddress + 26, Convert.ToInt32(ValueBox.Value));
			ViewModel.IsSkillPointsEnabled = toggled;
			return true;
		}
	}

	private async Task<bool> Kudos(bool toggled)
	{
		if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress == 0)
		{
			await UnlocksCheatsFh5.CheatBxmlEncryption();
		}
		if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress == 0)
		{
			return false;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 84, toggled ? ((byte)1) : ((byte)0));
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 85, Convert.ToInt32(ValueBox.Value));
			ViewModel.IsKudosEnabled = toggled;
			return true;
		}
	}

	private async Task<bool> Accolades(bool toggled)
	{
		if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress == 0)
		{
			await UnlocksCheatsFh5.CheatBxmlEncryption();
		}
		if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress == 0)
		{
			return false;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 89, toggled ? ((byte)1) : ((byte)0));
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 90, Convert.ToInt32(ValueBox.Value));
			ViewModel.IsAccoladesEnabled = toggled;
			return true;
		}
	}

	private async Task<bool> Seasonal(bool toggled)
	{
		if (UnlocksCheatsFh5.SeasonalDetourAddress == 0)
		{
			await UnlocksCheatsFh5.CheatSeasonal();
		}
		if (UnlocksCheatsFh5.SeasonalDetourAddress == 0)
		{
			return false;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeasonalDetourAddress + 35, toggled ? ((byte)1) : ((byte)0));
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeasonalDetourAddress + 36, Convert.ToInt32(ValueBox.Value));
			ViewModel.IsSeasonalEnabled = toggled;
			return true;
		}
	}

	private async Task<bool> Series(bool toggled)
	{
		if (UnlocksCheatsFh5.SeriesDetourAddress == 0)
		{
			await UnlocksCheatsFh5.CheatSeries();
		}
		if (UnlocksCheatsFh5.SeriesDetourAddress == 0)
		{
			return false;
		}
		checked
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeriesDetourAddress + 27, toggled ? ((byte)1) : ((byte)0));
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeriesDetourAddress + 28, Convert.ToInt32(ValueBox.Value));
			ViewModel.IsSeriesEnabled = toggled;
			return true;
		}
	}

	private void UnlockBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		checked
		{
			if (UnlockSwitch != null && sender is ComboBox comboBox)
			{
				while (((ComboBoxItem)comboBox.Items[comboBox.SelectedIndex]).Visibility == Visibility.Collapsed)
				{
					comboBox.SelectedIndex--;
				}
				UnlockSwitch.Toggled -= ToggleSwitch_OnToggled;
				switch (UnlockBox.SelectedIndex)
				{
				case 0:
					ValueBox.Value = ViewModel.SkillPointsValue;
					UnlockSwitch.IsOn = ViewModel.IsSkillPointsEnabled;
					break;
				case 1:
					ValueBox.Value = ViewModel.AccoladesValue;
					UnlockSwitch.IsOn = ViewModel.IsAccoladesEnabled;
					break;
				case 2:
					ValueBox.Value = ViewModel.KudosValue;
					UnlockSwitch.IsOn = ViewModel.IsKudosEnabled;
					break;
				case 3:
					ValueBox.Value = ViewModel.SeriesValue;
					UnlockSwitch.IsOn = ViewModel.IsSeriesEnabled;
					break;
				case 4:
					ValueBox.Value = ViewModel.SeasonalValue;
					UnlockSwitch.IsOn = ViewModel.IsSeasonalEnabled;
					break;
				}
				UnlockSwitch.Toggled += ToggleSwitch_OnToggled;
			}
		}
	}

	private void ValueBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			switch (UnlockBox.SelectedIndex)
			{
			case 0:
				ViewModel.SkillPointsValue = Convert.ToInt32(ValueBox.Value);
				if (UnlocksCheatsFh5.SkillPointsDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SkillPointsDetourAddress + 26, ViewModel.SkillPointsValue);
				}
				break;
			case 1:
				ViewModel.AccoladesValue = Convert.ToInt32(ValueBox.Value);
				if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 90, Convert.ToInt32(ValueBox.Value));
				}
				break;
			case 2:
				ViewModel.KudosValue = Convert.ToInt32(ValueBox.Value);
				if (UnlocksCheatsFh5.BxmlEncryptionDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.BxmlEncryptionDetourAddress + 85, Convert.ToInt32(ValueBox.Value));
				}
				break;
			case 3:
				ViewModel.SeriesValue = Convert.ToInt32(ValueBox.Value);
				if (UnlocksCheatsFh5.SeriesDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeriesDetourAddress + 28, Convert.ToInt32(ValueBox.Value));
				}
				break;
			case 4:
				ViewModel.SeasonalValue = Convert.ToInt32(ValueBox.Value);
				if (UnlocksCheatsFh5.SeasonalDetourAddress != 0)
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.SeasonalDetourAddress + 36, Convert.ToInt32(ValueBox.Value));
				}
				break;
			}
		}
	}

	private async void FreeClothingSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch && MainWindow != null && MainWindow.ViewModel.Attached)
			{
				toggleSwitch.IsEnabled = false;
				if (UnlocksCheatsFh5.Clothing1DetourAddress == 0 || UnlocksCheatsFh5.Clothing2DetourAddress == 0)
				{
					await UnlocksCheatsFh5.CheatClothing();
				}
				toggleSwitch.IsEnabled = true;
				if (UnlocksCheatsFh5.Clothing1DetourAddress == 0 || UnlocksCheatsFh5.Clothing2DetourAddress == 0)
				{
					toggleSwitch.Toggled -= FreeClothingSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += FreeClothingSwitch_OnToggled;
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.Clothing1DetourAddress + 25, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(UnlocksCheatsFh5.Clothing2DetourAddress + 25, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.4.0;component/views/subpages/selfvehicle/unlocks.xaml", UriKind.Relative);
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
			InstantAddBox = (ComboBox)target;
			break;
		case 2:
			InstantAddValue = (NumericUpDown)target;
			break;
		case 3:
			UnlockBox = (ComboBox)target;
			UnlockBox.SelectionChanged += UnlockBox_OnSelectionChanged;
			break;
		case 4:
			ValueBox = (NumericUpDown)target;
			ValueBox.ValueChanged += ValueBox_OnValueChanged;
			break;
		case 5:
			UnlockSwitch = (ToggleSwitch)target;
			UnlockSwitch.Toggled += ToggleSwitch_OnToggled;
			break;
		case 6:
			((ToggleSwitch)target).Toggled += FreeClothingSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
