using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Models;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class PhotoMode : Page, IComponentConnector
{
	private bool _updatingFromGame;

	internal ComboBox MainComboBox;

	internal NumericUpDown ValueBox;

	private bool _contentLoaded;

	public PhotoModeViewModel ViewModel { get; }

	private static PhotomodeCheats PhotomodeCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<PhotomodeCheats>();

	public PhotoMode()
	{
		ViewModel = new PhotoModeViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private async void NoClipSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (PhotomodeCheatsFh5.NoClipDetourAddress == 0)
			{
				await PhotomodeCheatsFh5.CheatNoClip();
			}
			toggleSwitch.IsEnabled = true;
			if (PhotomodeCheatsFh5.NoClipDetourAddress == 0)
			{
				toggleSwitch.Toggled -= NoClipSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += NoClipSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(PhotomodeCheatsFh5.NoClipDetourAddress + 25), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void NoHeightLimitsSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (PhotomodeCheatsFh5.NoHeightLimitDetourAddress == 0)
			{
				await PhotomodeCheatsFh5.CheatNoHeightLimits();
			}
			toggleSwitch.IsEnabled = true;
			if (PhotomodeCheatsFh5.NoHeightLimitDetourAddress == 0)
			{
				toggleSwitch.Toggled -= NoHeightLimitsSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += NoHeightLimitsSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(PhotomodeCheatsFh5.NoHeightLimitDetourAddress + 36), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void IncreasedZoomSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (PhotomodeCheatsFh5.IncreasedZoomDetourAddress == 0)
			{
				await PhotomodeCheatsFh5.CheatIncreasedZoom();
			}
			toggleSwitch.IsEnabled = true;
			if (PhotomodeCheatsFh5.IncreasedZoomDetourAddress == 0)
			{
				toggleSwitch.Toggled -= IncreasedZoomSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += IncreasedZoomSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(PhotomodeCheatsFh5.IncreasedZoomDetourAddress + 33), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void ModifiersScanButton_OnClick(object sender, RoutedEventArgs e)
	{
		ViewModel.AreScanPromptLimiterUiElementsVisible = false;
		ViewModel.AreScanningLimiterUiElementsVisible = true;
		if (!PhotomodeCheatsFh5.WasModifiersScanSuccessful)
		{
			await PhotomodeCheatsFh5.CheatModifiers();
		}
		if (!PhotomodeCheatsFh5.WasModifiersScanSuccessful)
		{
			ViewModel.AreScanPromptLimiterUiElementsVisible = true;
			ViewModel.AreScanningLimiterUiElementsVisible = false;
		}
		else
		{
			RefreshModifierValue();
			ViewModel.AreScanningLimiterUiElementsVisible = false;
			ViewModel.AreModifierUiElementsVisible = true;
		}
	}

	private void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox && PhotomodeCheatsFh5.WasModifiersScanSuccessful)
		{
			RefreshModifierValue();
		}
	}

	private void RefreshModifierValue()
	{
		_updatingFromGame = true;
		try
		{
			NumericUpDown valueBox = ValueBox;
			valueBox.Value = checked(MainComboBox.SelectedIndex switch
			{
				0 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>(PhotomodeCheatsFh5.MainModifiersAddress), 
				1 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.MainModifiersAddress + 32), 
				2 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.MainModifiersAddress + 48), 
				3 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.MainModifiersAddress + 56), 
				4 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.MainModifiersAddress + 12), 
				5 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.SpeedAddress), 
				6 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(PhotomodeCheatsFh5.SpeedAddress + 4), 
				_ => ValueBox.Value, 
			});
		}
		finally
		{
			_updatingFromGame = false;
		}
	}

	private void ValueBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (!_updatingFromGame && PhotomodeCheatsFh5.WasModifiersScanSuccessful && GameVerPlat.GetInstance().Type == GameVerPlat.GameType.Fh5)
			{
				if (GameVerPlat.GetInstance().Type != GameVerPlat.GameType.Fh5)
				{
					throw new IndexOutOfRangeException();
				}
				nuint mainModifiersAddress = PhotomodeCheatsFh5.MainModifiersAddress;
				nuint num = mainModifiersAddress;
				if (GameVerPlat.GetInstance().Type != GameVerPlat.GameType.Fh5)
				{
					throw new IndexOutOfRangeException();
				}
				mainModifiersAddress = PhotomodeCheatsFh5.SpeedAddress;
				nuint num2 = mainModifiersAddress;
				switch (MainComboBox.SelectedIndex)
				{
				case 0:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num, Convert.ToInt32(e.NewValue.GetValueOrDefault()));
					break;
				case 1:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num + 32, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
				case 2:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num + 48, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
				case 3:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num + 56, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
				case 4:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num + 12, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
				case 5:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num2, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
				case 6:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(num2 + 4, Convert.ToSingle(e.NewValue.GetValueOrDefault()));
					break;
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.3.0;component/views/subpages/selfvehicle/photomode.xaml", UriKind.Relative);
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
			((Button)target).Click += ModifiersScanButton_OnClick;
			break;
		case 2:
			MainComboBox = (ComboBox)target;
			MainComboBox.SelectionChanged += Selector_OnSelectionChanged;
			break;
		case 3:
			ValueBox = (NumericUpDown)target;
			ValueBox.ValueChanged += ValueBox_OnValueChanged;
			break;
		case 4:
			((ToggleSwitch)target).Toggled += NoClipSwitch_OnToggled;
			break;
		case 5:
			((ToggleSwitch)target).Toggled += NoHeightLimitsSwitch_OnToggled;
			break;
		case 6:
			((ToggleSwitch)target).Toggled += IncreasedZoomSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
