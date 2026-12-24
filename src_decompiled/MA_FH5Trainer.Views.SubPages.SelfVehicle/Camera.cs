using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Camera : Page, IComponentConnector
{
	internal Slider FovLockSlider;

	internal ToggleSwitch FovSwitch;

	internal NumericUpDown XValueBox;

	internal NumericUpDown YValueBox;

	internal ToggleSwitch OffsetSwitch;

	internal ComboBox LimiterComboBox;

	internal NumericUpDown LimiterMinBox;

	internal NumericUpDown LimiterMaxBox;

	private bool _contentLoaded;

	public MainWindow? MainWindow { get; }

	public CameraViewModel ViewModel { get; }

	private static CameraCheats CameraCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<CameraCheats>();

	public Camera()
	{
		MainWindow = MA_FH5Trainer.Views.Windows.MainWindow.Instance;
		ViewModel = new CameraViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	private async void LimitersScanButton_OnClick(object sender, RoutedEventArgs e)
	{
		ViewModel.AreScanPromptLimiterUiElementsVisible = false;
		ViewModel.AreScanningLimiterUiElementsVisible = true;
		if (!CameraCheatsFh5.WereLimitersScanned)
		{
			await CameraCheatsFh5.CheatLimiters();
		}
		if (!CameraCheatsFh5.WereLimitersScanned)
		{
			ViewModel.AreScanPromptLimiterUiElementsVisible = true;
			ViewModel.AreScanningLimiterUiElementsVisible = false;
			return;
		}
		LimiterMinBox.Value = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.ChaseAddress);
		LimiterMaxBox.Value = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(checked(CameraCheatsFh5.ChaseAddress + 4));
		ViewModel.AreScanningLimiterUiElementsVisible = false;
		ViewModel.AreLimiterUiElementsVisible = true;
	}

	private void LimiterComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		bool wereLimitersScanned = CameraCheatsFh5.WereLimitersScanned;
		if (sender is ComboBox comboBox && wereLimitersScanned)
		{
			NumericUpDown limiterMinBox = LimiterMinBox;
			limiterMinBox.Value = comboBox.SelectedIndex switch
			{
				0 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.ChaseAddress), 
				1 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.ChaseFarAddress), 
				2 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.DriverAddress), 
				3 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.HoodAddress), 
				4 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.BumperAddress), 
				_ => 0f, 
			};
			limiterMinBox = LimiterMaxBox;
			limiterMinBox.Value = checked(comboBox.SelectedIndex switch
			{
				0 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.ChaseAddress + 4), 
				1 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.ChaseFarAddress + 4), 
				2 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.DriverAddress + 4), 
				3 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.HoodAddress + 4), 
				4 => MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(CameraCheatsFh5.BumperAddress + 4), 
				_ => 0f, 
			});
		}
	}

	private void LimiterMinBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (sender is NumericUpDown numericUpDown && CameraCheatsFh5.WereLimitersScanned)
		{
			float write = Convert.ToSingle(numericUpDown.Value);
			switch (LimiterComboBox.SelectedIndex)
			{
			case 0:
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.ChaseAddress, write);
				break;
			case 1:
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.ChaseFarAddress, write);
				break;
			case 2:
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.DriverAddress, write);
				break;
			case 3:
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.HoodAddress, write);
				break;
			case 4:
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.BumperAddress, write);
				break;
			}
		}
	}

	private void LimiterMaxBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		checked
		{
			if (sender is NumericUpDown numericUpDown && CameraCheatsFh5.WereLimitersScanned)
			{
				float write = Convert.ToSingle(numericUpDown.Value);
				switch (LimiterComboBox.SelectedIndex)
				{
				case 0:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.ChaseAddress + 4, write);
					break;
				case 1:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.ChaseFarAddress + 4, write);
					break;
				case 2:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.DriverAddress + 4, write);
					break;
				case 3:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.HoodAddress + 4, write);
					break;
				case 4:
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.BumperAddress + 4, write);
					break;
				}
			}
		}
	}

	private async void FovLockSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				OffsetSwitch.IsEnabled = false;
				toggleSwitch.IsEnabled = false;
				if (CameraCheatsFh5.CameraDetourAddress == 0)
				{
					await CameraCheatsFh5.CheatCamera();
				}
				toggleSwitch.IsEnabled = true;
				OffsetSwitch.IsEnabled = true;
				if (CameraCheatsFh5.CameraDetourAddress == 0)
				{
					toggleSwitch.Toggled -= FovLockSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += FovLockSwitch_OnToggled;
				}
				else
				{
					ViewModel.AreCameraHookUiElementsEnabled = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.CameraDetourAddress + 89, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.CameraDetourAddress + 90, Convert.ToSingle(FovLockSlider.Value) / 10f);
				}
			}
		}
	}

	private void FovLockSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (sender is Slider slider)
		{
			slider.Value = Math.Round(e.NewValue, 2);
			if (CameraCheatsFh5.CameraDetourAddress != 0)
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CameraCheatsFh5.CameraDetourAddress + 90), Convert.ToSingle(slider.Value) / 10f);
			}
		}
	}

	private async void OffsetSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				FovSwitch.IsEnabled = false;
				toggleSwitch.IsEnabled = false;
				if (CameraCheatsFh5.CameraDetourAddress == 0)
				{
					await CameraCheatsFh5.CheatCamera();
				}
				toggleSwitch.IsEnabled = true;
				FovSwitch.IsEnabled = true;
				if (CameraCheatsFh5.CameraDetourAddress == 0)
				{
					toggleSwitch.Toggled -= OffsetSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled += OffsetSwitch_OnToggled;
				}
				else
				{
					ViewModel.AreCameraOffsetUiElementsEnabled = toggleSwitch.IsOn;
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.CameraDetourAddress + 94, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					Vector3 write = new Vector3(Convert.ToSingle(XValueBox.Value), Convert.ToSingle(YValueBox.Value), 0f);
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CameraCheatsFh5.CameraDetourAddress + 95, write);
				}
			}
		}
	}

	private void OffsetBoxes_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (CameraCheatsFh5.CameraDetourAddress != 0)
		{
			Vector3 write = new Vector3(Convert.ToSingle(XValueBox.Value), Convert.ToSingle(YValueBox.Value), 0f);
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CameraCheatsFh5.CameraDetourAddress + 95), write);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.2.0;component/views/subpages/selfvehicle/camera.xaml", UriKind.Relative);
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
			FovLockSlider = (Slider)target;
			FovLockSlider.ValueChanged += FovLockSlider_OnValueChanged;
			break;
		case 2:
			FovSwitch = (ToggleSwitch)target;
			FovSwitch.Toggled += FovLockSwitch_OnToggled;
			break;
		case 3:
			XValueBox = (NumericUpDown)target;
			XValueBox.ValueChanged += OffsetBoxes_OnValueChanged;
			break;
		case 4:
			YValueBox = (NumericUpDown)target;
			YValueBox.ValueChanged += OffsetBoxes_OnValueChanged;
			break;
		case 5:
			OffsetSwitch = (ToggleSwitch)target;
			OffsetSwitch.Toggled += OffsetSwitch_OnToggled;
			break;
		case 6:
			((Button)target).Click += LimitersScanButton_OnClick;
			break;
		case 7:
			LimiterComboBox = (ComboBox)target;
			LimiterComboBox.SelectionChanged += LimiterComboBox_OnSelectionChanged;
			break;
		case 8:
			LimiterMinBox = (NumericUpDown)target;
			LimiterMinBox.ValueChanged += LimiterMinBox_OnValueChanged;
			break;
		case 9:
			LimiterMaxBox = (NumericUpDown)target;
			LimiterMaxBox.ValueChanged += LimiterMaxBox_OnValueChanged;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
