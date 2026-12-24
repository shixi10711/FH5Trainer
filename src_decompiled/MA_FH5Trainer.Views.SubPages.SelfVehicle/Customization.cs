using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Customization : Page, IComponentConnector
{
	internal Slider PaintSlider;

	internal NumericUpDown MinBackfire;

	internal NumericUpDown MaxBackfire;

	internal ColorPicker ColorPicker;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public CustomizationViewModel ViewModel { get; }

	private static CustomizationCheats CustomizationCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<CustomizationCheats>();

	public Customization()
	{
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new CustomizationViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private async void HeadlightSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (CustomizationCheatsFh5.HeadlightColourDetourAddress == 0)
				{
					await CustomizationCheatsFh5.CheatHeadlightColour();
				}
				toggleSwitch.IsEnabled = true;
				if (CustomizationCheatsFh5.HeadlightColourDetourAddress == 0)
				{
					toggleSwitch.Toggled -= HeadlightSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += HeadlightSwitch_OnToggled;
				}
				else
				{
					ViewModel.AreHeadlightUiElementsEnabled = toggleSwitch.IsOn;
					byte write = (toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					Vector3 write2 = ConvertUiColorToGameValues(ColorPicker.SelectedColor.Value);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.HeadlightColourDetourAddress + 34, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.HeadlightColourDetourAddress + 35, write2);
				}
			}
		}
	}

	private void ColorPickerBase_OnSelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<Color?> e)
	{
		if (ColorPicker != null && CustomizationCheatsFh5.HeadlightColourDetourAddress != 0)
		{
			Vector3 write = ConvertUiColorToGameValues(e.NewValue.GetValueOrDefault());
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CustomizationCheatsFh5.HeadlightColourDetourAddress + 35), write);
		}
	}

	private static Vector3 ConvertUiColorToGameValues(Color uiColor)
	{
		float num = (float)(int)uiColor.A / 255f;
		float x = (float)(int)uiColor.R / 255f * num;
		float y = (float)(int)uiColor.G / 255f * num;
		float z = (float)(int)uiColor.B / 255f * num;
		return new Vector3(x, y, z);
	}

	private async void BackfireSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (CustomizationCheatsFh5.BackfireTimeDetourAddress == 0)
				{
					await CustomizationCheatsFh5.CheatBackfireTime();
				}
				toggleSwitch.IsEnabled = true;
				if (CustomizationCheatsFh5.BackfireTimeDetourAddress == 0)
				{
					toggleSwitch.Toggled -= BackfireSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += BackfireSwitch_OnToggled;
				}
				else
				{
					ViewModel.AreBackfireUiElementsEnabled = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.BackfireTimeDetourAddress + 38, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.BackfireTimeDetourAddress + 39, Convert.ToSingle(MinBackfire.Value));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.BackfireTimeDetourAddress + 43, Convert.ToSingle(MaxBackfire.Value));
				}
			}
		}
	}

	private void MinBackfire_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (CustomizationCheatsFh5.BackfireTimeDetourAddress != 0)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CustomizationCheatsFh5.BackfireTimeDetourAddress + 39), Convert.ToSingle(e.NewValue));
		}
	}

	private void MaxBackfire_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (CustomizationCheatsFh5.BackfireTimeDetourAddress != 0)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CustomizationCheatsFh5.BackfireTimeDetourAddress + 43), Convert.ToSingle(e.NewValue));
		}
	}

	private void PaintSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (sender is Slider slider)
		{
			slider.Value = Math.Round(e.NewValue, 2);
			ViewModel.GlowingPaintValue = Convert.ToSingle(e.NewValue);
			if (CustomizationCheatsFh5.PaintDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CustomizationCheatsFh5.PaintDetourAddress + 55), ViewModel.GlowingPaintValue);
			}
		}
	}

	private async void PaintSwitchOnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				toggleSwitch.IsEnabled = false;
				if (CustomizationCheatsFh5.PaintDetourAddress == 0)
				{
					await CustomizationCheatsFh5.CheatGlowingPaint();
				}
				toggleSwitch.IsEnabled = true;
				if (CustomizationCheatsFh5.PaintDetourAddress == 0)
				{
					toggleSwitch.Toggled -= PaintSwitchOnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += PaintSwitchOnToggled;
				}
				else
				{
					ViewModel.GlowingPaintEnabled = toggleSwitch.IsOn;
					byte write = (toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.PaintDetourAddress + 54, write);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CustomizationCheatsFh5.PaintDetourAddress + 55, ViewModel.GlowingPaintValue);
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.3.0;component/views/subpages/selfvehicle/customization.xaml", UriKind.Relative);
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
			PaintSlider = (Slider)target;
			PaintSlider.ValueChanged += PaintSlider_OnValueChanged;
			break;
		case 2:
			((ToggleSwitch)target).Toggled += PaintSwitchOnToggled;
			break;
		case 3:
			MinBackfire = (NumericUpDown)target;
			MinBackfire.ValueChanged += MinBackfire_OnValueChanged;
			break;
		case 4:
			MaxBackfire = (NumericUpDown)target;
			MaxBackfire.ValueChanged += MaxBackfire_OnValueChanged;
			break;
		case 5:
			((ToggleSwitch)target).Toggled += BackfireSwitch_OnToggled;
			break;
		case 6:
			ColorPicker = (ColorPicker)target;
			ColorPicker.SelectedColorChanged += ColorPickerBase_OnSelectedColorChanged;
			break;
		case 7:
			((ToggleSwitch)target).Toggled += HeadlightSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
