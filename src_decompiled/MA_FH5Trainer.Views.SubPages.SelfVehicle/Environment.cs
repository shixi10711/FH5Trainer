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

public class Environment : Page, IComponentConnector
{
	private bool _readingTime;

	internal ColorPicker Picker;

	internal NumericUpDown IntensityBox;

	internal NumericUpDown TimeBox;

	internal NumericUpDown MinuteBox;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public EnvironmentViewModel ViewModel { get; }

	private static EnvironmentCheats EnvironmentCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<EnvironmentCheats>();

	private static CarCheats CarCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>();

	private float SelectedTime => (float)checked(TimeOfDay.ToSeconds((int)TimeBox.Value.GetValueOrDefault(12.0), (int)MinuteBox.Value.GetValueOrDefault()));

	public Environment()
	{
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new EnvironmentViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private static Vector4 ConvertUiColorToGameValues(Color uiColor, double intensity)
	{
		float num = Convert.ToSingle(intensity);
		float num2 = (float)(int)uiColor.A / 255f;
		float num3 = (float)(int)uiColor.R / 255f * num2 * num;
		float num4 = (float)(int)uiColor.G / 255f * num2 * num;
		float num5 = (float)(int)uiColor.B / 255f * num2 * num;
		return new Vector4(1f + num3, 1f + num4, 1f + num5, 1f);
	}

	private async void RgbSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				ViewModel.AreSunRgbUiElementsEnabled = false;
				if (EnvironmentCheatsFh5.SunRgbDetourAddress == 0)
				{
					await EnvironmentCheatsFh5.CheatSunRgb();
				}
				ViewModel.AreSunRgbUiElementsEnabled = true;
				if (EnvironmentCheatsFh5.SunRgbDetourAddress == 0)
				{
					toggleSwitch.Toggled -= RgbSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += RgbSwitch_OnToggled;
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(EnvironmentCheatsFh5.SunRgbDetourAddress + 50, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					Color valueOrDefault = Picker.SelectedColor.GetValueOrDefault();
					double valueOrDefault2 = IntensityBox.Value.GetValueOrDefault();
					Vector4 write = ConvertUiColorToGameValues(valueOrDefault, valueOrDefault2);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(EnvironmentCheatsFh5.SunRgbDetourAddress + 51, write);
				}
			}
		}
	}

	private void Picker_OnSelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<Color?> e)
	{
		if (EnvironmentCheatsFh5.SunRgbDetourAddress != 0)
		{
			Color valueOrDefault = Picker.SelectedColor.GetValueOrDefault();
			double valueOrDefault2 = IntensityBox.Value.GetValueOrDefault();
			Vector4 write = ConvertUiColorToGameValues(valueOrDefault, valueOrDefault2);
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(EnvironmentCheatsFh5.SunRgbDetourAddress + 51), write);
		}
	}

	private async void PullButton_OnClick(object sender, RoutedEventArgs e)
	{
		ViewModel.AreManualTimeUiElementsEnabled = false;
		if (EnvironmentCheatsFh5.TimeDetourAddress == 0)
		{
			await EnvironmentCheatsFh5.CheatTime();
		}
		ViewModel.AreManualTimeUiElementsEnabled = true;
		checked
		{
			if (EnvironmentCheatsFh5.TimeDetourAddress != 0)
			{
				(int Hour, int Minute) tuple = TimeOfDay.FromSeconds(MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(EnvironmentCheatsFh5.TimeDetourAddress + 264));
				int item = tuple.Hour;
				int item2 = tuple.Minute;
				_readingTime = true;
				try
				{
					TimeBox.Value = item;
					MinuteBox.Value = item2;
				}
				finally
				{
					_readingTime = false;
				}
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(EnvironmentCheatsFh5.TimeDetourAddress + 260, SelectedTime);
			}
		}
	}

	private void TimeBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (!_readingTime && MinuteBox != null && TimeBox != null && EnvironmentCheatsFh5.TimeDetourAddress != 0)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(EnvironmentCheatsFh5.TimeDetourAddress + 260), SelectedTime);
		}
	}

	private async void TimeSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				ViewModel.AreManualTimeUiElementsEnabled = false;
				if (EnvironmentCheatsFh5.TimeDetourAddress == 0)
				{
					await EnvironmentCheatsFh5.CheatTime();
				}
				ViewModel.AreManualTimeUiElementsEnabled = true;
				if (EnvironmentCheatsFh5.TimeDetourAddress == 0)
				{
					toggleSwitch.Toggled -= TimeSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += TimeSwitch_OnToggled;
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(EnvironmentCheatsFh5.TimeDetourAddress + 256, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(EnvironmentCheatsFh5.TimeDetourAddress + 260, SelectedTime);
				}
			}
		}
	}

	private async void FreezeAiSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (CarCheatsFh5.FreezeAiDetourAddress == 0)
			{
				await CarCheatsFh5.CheatFreezeAi();
			}
			toggleSwitch.IsEnabled = true;
			if (CarCheatsFh5.FreezeAiDetourAddress == 0)
			{
				toggleSwitch.Toggled -= FreezeAiSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += FreezeAiSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.FreezeAiDetourAddress + 79), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private void NumericUpDown_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (EnvironmentCheatsFh5.SunRgbDetourAddress != 0)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(EnvironmentCheatsFh5.SunRgbDetourAddress + 51), ConvertUiColorToGameValues(Picker.SelectedColor.GetValueOrDefault(), IntensityBox.Value.GetValueOrDefault()));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.5.0;component/views/subpages/selfvehicle/environment.xaml", UriKind.Relative);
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
			Picker = (ColorPicker)target;
			Picker.SelectedColorChanged += Picker_OnSelectedColorChanged;
			break;
		case 2:
			IntensityBox = (NumericUpDown)target;
			IntensityBox.ValueChanged += NumericUpDown_OnValueChanged;
			break;
		case 3:
			((ToggleSwitch)target).Toggled += RgbSwitch_OnToggled;
			break;
		case 4:
			TimeBox = (NumericUpDown)target;
			TimeBox.ValueChanged += TimeBox_OnValueChanged;
			break;
		case 5:
			MinuteBox = (NumericUpDown)target;
			MinuteBox.ValueChanged += TimeBox_OnValueChanged;
			break;
		case 6:
			((Button)target).Click += PullButton_OnClick;
			break;
		case 7:
			((ToggleSwitch)target).Toggled += TimeSwitch_OnToggled;
			break;
		case 8:
			((ToggleSwitch)target).Toggled += FreezeAiSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
