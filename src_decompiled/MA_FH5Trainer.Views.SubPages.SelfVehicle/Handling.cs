using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;
using MA_FH5Trainer.ViewModels.Windows;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;
using Memory;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Handling : Page, IComponentConnector
{
	private readonly GlobalHotkey _jumpHackHotkey = new GlobalHotkey("跳跃", ModifierKeys.None, Key.None, JumpHackCallback, 50);

	private const float JumpGroundedSlack = 0.3f;

	private static bool _jumpHoldActive;

	private static bool _jumpWasFalling;

	private static long _jumpLastKickAt;

	private readonly GlobalHotkey _brakeHackHotkey = new GlobalHotkey("超级刹车", ModifierKeys.None, Key.None, BrakeHackCallback, 1);

	private readonly GlobalHotkey _velocityHotkey = new GlobalHotkey("速度", ModifierKeys.None, Key.Q, VelocityCallback, 1);

	internal NumericUpDown VelocityStrength;

	internal NumericUpDown VelocityLimit;

	internal ToggleSwitch VelSwitch;

	internal Slider AccelSlider;

	internal ToggleSwitch ModifierToggleSwitch;

	internal Slider GravValueBox;

	internal ToggleSwitch GravToggleSwitch;

	internal NumericUpDown JmpBx;

	internal Slider JumpSlider;

	internal ToggleSwitch JumpHackToggle;

	internal NumericUpDown StopBox;

	internal Slider StopSlider;

	internal ToggleSwitch StopToggle;

	private bool _contentLoaded;

	private static CarCheats CarCheatsFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<CarCheats>();

	public HandlingViewModel ViewModel { get; }

	private static void JumpHackCallback()
	{
		nuint localPlayerHookDetourAddress = CarCheatsFh5.LocalPlayerHookDetourAddress;
		if (!(localPlayerHookDetourAddress > UIntPtr.Zero))
		{
			return;
		}
		if (!_jumpHoldActive)
		{
			// 首次按下：保持原来的即时起跳（空中按下也给一次上抛）
			_jumpHoldActive = true;
			_jumpWasFalling = false;
			KickJump(localPlayerHookDetourAddress);
			return;
		}
		// 长按重复（约每 50 ms 一次）：只有「先下落、再回到接近落地速度」才补一次起跳，空中不叠加
		if (!TryReadVerticalVelocity(localPlayerHookDetourAddress, out float vy))
		{
			// 读不到本车对象时退回定时补跳（与原 1 s 节拍一致）
			if (System.Environment.TickCount64 - _jumpLastKickAt >= 1000)
			{
				KickJump(localPlayerHookDetourAddress);
			}
			return;
		}
		float slack = MathF.Max(JumpGroundedSlack, MathF.Abs(ReadBoost(localPlayerHookDetourAddress)) * 0.3f);
		if (vy < 0f - slack)
		{
			_jumpWasFalling = true;
			return;
		}
		if (_jumpWasFalling && MathF.Abs(vy) <= slack)
		{
			_jumpWasFalling = false;
			KickJump(localPlayerHookDetourAddress);
		}
	}

	private static void KickJump(nuint detour)
	{
		MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(detour + 506), (byte)1, removeWriteProtection: true);
		_jumpLastKickAt = System.Environment.TickCount64;
	}

	private static float ReadBoost(nuint detour)
	{
		try
		{
			float value = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(checked(detour + 507));
			return float.IsFinite(value) ? value : 0f;
		}
		catch
		{
			return 0f;
		}
	}

	private static bool TryReadVerticalVelocity(nuint detour, out float vy)
	{
		vy = 0f;
		try
		{
			ulong player = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<ulong>(checked(detour + 521));
			if (player < 65536uL || player >= 140737488351232L)
			{
				return false;
			}
			float value = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<float>(unchecked((nuint)(player + 0x24uL)));
			if (!float.IsFinite(value))
			{
				return false;
			}
			vy = value;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void BrakeHackCallback()
	{
		nuint localPlayerHookDetourAddress = CarCheatsFh5.LocalPlayerHookDetourAddress;
		if (localPlayerHookDetourAddress > UIntPtr.Zero)
		{
			WriteTimedPulse("brake", localPlayerHookDetourAddress, 500);
		}
	}

	private static void VelocityCallback()
	{
		nuint localPlayerHookDetourAddress = CarCheatsFh5.LocalPlayerHookDetourAddress;
		if (localPlayerHookDetourAddress > UIntPtr.Zero)
		{
			WriteTimedPulse("speed", localPlayerHookDetourAddress, 491);
		}
	}

	private static void WriteTimedPulse(string name, nuint address, int offset)
	{
		bool enabled = GameDiagnostics.Enabled;
		double num = (enabled ? GameDiagnosticPulseMetrics.NowMs : 0.0);
		bool flag = false;
		try
		{
			flag = MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(address + (nuint)offset), (byte)16, removeWriteProtection: true);
			PulseEvidence(name, address, flag);
		}
		finally
		{
			if (enabled)
			{
				double nowMs = GameDiagnosticPulseMetrics.NowMs;
				GameDiagnosticPulseTracker.Record(name, nowMs, nowMs - num, flag);
			}
		}
	}

	private static void PulseEvidence(string name, nuint address, bool success)
	{
		int processId = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId;
		string reason = name + (success ? ".write_ok" : ".write_failed");
		GameDiagnostics.Count(processId, "control.pulse", reason, GameDiagnostics.NeedsSample(processId, "control.pulse", reason) ? new
		{
			hook = $"0x{address:X}",
			success = success,
			physicsBudget = (byte)16
		} : null);
	}

	public Handling()
	{
		ViewModel = new HandlingViewModel();
		base.DataContext = this;
		InitializeComponent();
		JumpSlider.Maximum = 50.0;
		JmpBx.Maximum = 50.0;
		_velocityHotkey.ReleaseCallback = delegate
		{
			ClearHeldControl(491);
		};
		_brakeHackHotkey.ReleaseCallback = delegate
		{
			ClearHeldControl(500);
		};
		_jumpHackHotkey.ReleaseCallback = delegate
		{
			_jumpHoldActive = false;
			_jumpWasFalling = false;
		};
		HotkeysManager.Register(_jumpHackHotkey);
		HotkeysManager.Register(_brakeHackHotkey);
		HotkeysManager.Register(_velocityHotkey);
		if (MainWindow.Instance != null)
		{
			MainWindowViewModel viewModel = MainWindow.Instance.ViewModel;
			viewModel.Hotkeys.Add(_velocityHotkey);
			viewModel.Hotkeys.Add(_jumpHackHotkey);
			viewModel.Hotkeys.Add(_brakeHackHotkey);
		}
	}

	private static void ClearHeldControl(int offset)
	{
		nuint localPlayerHookDetourAddress = CarCheatsFh5.LocalPlayerHookDetourAddress;
		if (localPlayerHookDetourAddress != 0)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(localPlayerHookDetourAddress + (nuint)offset), (byte)0, removeWriteProtection: true);
		}
	}

	private async void ModifierToggleSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				ViewModel.AreUiElementsEnabled = false;
				if (CarCheatsFh5.AccelDetourAddress == 0)
				{
					await CarCheatsFh5.CheatAccel();
				}
				ViewModel.AreUiElementsEnabled = true;
				if (CarCheatsFh5.AccelDetourAddress == 0)
				{
					toggleSwitch.Toggled -= ModifierToggleSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled -= ModifierToggleSwitch_OnToggled;
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.AccelDetourAddress + 88, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.AccelDetourAddress + 89, Convert.ToSingle(AccelSlider.Value) / 100f);
					ViewModel.IsAccelEnabled = toggleSwitch.IsOn;
				}
			}
		}
	}

	private void ModifierValueBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		ViewModel.AccelValue = Convert.ToDouble(e.NewValue);
		if (CarCheatsFh5.AccelDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.AccelDetourAddress + 89), Convert.ToSingle(e.NewValue) / 100f);
		}
	}

	private async void VelocitySwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				ViewModel.AreUiElementsEnabled = false;
				if (CarCheatsFh5.LocalPlayerHookDetourAddress == 0)
				{
					await CarCheatsFh5.CheatLocalPlayer();
				}
				ViewModel.AreUiElementsEnabled = true;
				if (CarCheatsFh5.LocalPlayerHookDetourAddress <= UIntPtr.Zero)
				{
					toggleSwitch.Toggled -= VelocitySwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled -= VelocitySwitch_OnToggled;
				}
				else
				{
					bool gainWritten = MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.LocalPlayerHookDetourAddress + 492, 1f + Convert.ToSingle(VelocityStrength.Value / 1000.0));
					bool limitWritten = MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.LocalPlayerHookDetourAddress + 496, Convert.ToSingle(VelocityLimit.Value));
					_velocityHotkey.CanExecute = toggleSwitch.IsOn;
					GameDiagnostics.Publish("control.speed.configuration", new
					{
						pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId,
						enabled = toggleSwitch.IsOn,
						key = _velocityHotkey.Key.ToString(),
						modifier = _velocityHotkey.Modifier.ToString(),
						strength = VelocityStrength.Value,
						limit = VelocityLimit.Value,
						gainWritten = gainWritten,
						limitWritten = limitWritten
					});
				}
			}
		}
	}

	private void VelocityStrength_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (CarCheatsFh5.LocalPlayerHookDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 492), 1f + Convert.ToSingle(VelocityStrength.Value / 1000.0));
		}
	}

	private void VelocityLimit_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
	{
		if (CarCheatsFh5.LocalPlayerHookDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 496), Convert.ToSingle(VelocityLimit.Value));
		}
	}

	private void JumpSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (sender is Slider slider)
		{
			slider.Value = Math.Round(e.NewValue, 2);
		}
		if (CarCheatsFh5.LocalPlayerHookDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 507), Convert.ToSingle(e.NewValue));
		}
	}

	private async void JumpSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			ViewModel.AreUiElementsEnabled = false;
			if (CarCheatsFh5.LocalPlayerHookDetourAddress == 0)
			{
				await CarCheatsFh5.CheatLocalPlayer();
			}
			ViewModel.AreUiElementsEnabled = true;
			if (CarCheatsFh5.LocalPlayerHookDetourAddress <= UIntPtr.Zero)
			{
				toggleSwitch.Toggled -= JumpSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled -= JumpSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 507), Convert.ToSingle(JumpSlider.Value));
				_jumpHackHotkey.CanExecute = toggleSwitch.IsOn;
			}
		}
	}

	private void StopSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (CarCheatsFh5.LocalPlayerHookDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 501), 1f - Convert.ToSingle(e.NewValue) / 100f);
		}
	}

	private async void StopSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			ViewModel.AreUiElementsEnabled = false;
			if (CarCheatsFh5.LocalPlayerHookDetourAddress == 0)
			{
				await CarCheatsFh5.CheatLocalPlayer();
			}
			ViewModel.AreUiElementsEnabled = true;
			if (CarCheatsFh5.LocalPlayerHookDetourAddress <= UIntPtr.Zero)
			{
				toggleSwitch.Toggled -= StopSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += StopSwitch_OnToggled;
			}
			else
			{
				bool gainWritten = MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.LocalPlayerHookDetourAddress + 501), 1f - Convert.ToSingle(StopSlider.Value) / 100f);
				_brakeHackHotkey.CanExecute = toggleSwitch.IsOn;
				GameDiagnostics.Publish("control.brake.configuration", new
				{
					pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId,
					enabled = toggleSwitch.IsOn,
					key = _brakeHackHotkey.Key.ToString(),
					modifier = _brakeHackHotkey.Modifier.ToString(),
					strength = StopSlider.Value,
					gainWritten = gainWritten
				});
			}
		}
	}

	private async void NoWaterDragSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			toggleSwitch.IsEnabled = false;
			if (CarCheatsFh5.NoWaterDragDetourAddress == 0)
			{
				await CarCheatsFh5.CheatNoWaterDrag();
			}
			toggleSwitch.IsEnabled = true;
			if (CarCheatsFh5.NoWaterDragDetourAddress == 0)
			{
				toggleSwitch.Toggled -= NoWaterDragSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += NoWaterDragSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.NoWaterDragDetourAddress + 23), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void NoClipSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch)
		{
			ViewModel.AreUiElementsEnabled = false;
			if (CarCheatsFh5.NoClipDetourAddress == 0)
			{
				await CarCheatsFh5.CheatNoClip();
			}
			ViewModel.AreUiElementsEnabled = true;
			if (CarCheatsFh5.NoClipDetourAddress == 0)
			{
				toggleSwitch.Toggled -= NoClipSwitch_OnToggled;
				toggleSwitch.IsOn = false;
				toggleSwitch.Toggled += NoClipSwitch_OnToggled;
			}
			else
			{
				MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.NoClipDetourAddress + 1024), toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
			}
		}
	}

	private async void GravToggleSwitch_OnToggled(object sender, RoutedEventArgs e)
	{
		checked
		{
			if (sender is ToggleSwitch toggleSwitch)
			{
				ViewModel.AreUiElementsEnabled = false;
				if (CarCheatsFh5.GravityDetourAddress == 0)
				{
					await CarCheatsFh5.CheatGravity();
				}
				ViewModel.AreUiElementsEnabled = true;
				if (CarCheatsFh5.GravityDetourAddress == 0)
				{
					toggleSwitch.Toggled -= GravToggleSwitch_OnToggled;
					toggleSwitch.IsOn = false;
					toggleSwitch.Toggled -= GravToggleSwitch_OnToggled;
				}
				else
				{
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.GravityDetourAddress + 89, toggleSwitch.IsOn ? ((byte)1) : ((byte)0));
					MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(CarCheatsFh5.GravityDetourAddress + 90, Convert.ToSingle(GravValueBox.Value) / 100f);
					ViewModel.IsGravityEnabled = toggleSwitch.IsOn;
				}
			}
		}
	}

	private void GravValueBox_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		ViewModel.GravityValue = Convert.ToDouble(e.NewValue);
		if (CarCheatsFh5.GravityDetourAddress > UIntPtr.Zero)
		{
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteMemory(checked(CarCheatsFh5.GravityDetourAddress + 90), Convert.ToSingle(e.NewValue) / 100f);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.1.0;component/views/subpages/selfvehicle/handling.xaml", UriKind.Relative);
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
			VelocityStrength = (NumericUpDown)target;
			VelocityStrength.ValueChanged += VelocityStrength_OnValueChanged;
			break;
		case 2:
			VelocityLimit = (NumericUpDown)target;
			VelocityLimit.ValueChanged += VelocityLimit_OnValueChanged;
			break;
		case 3:
			VelSwitch = (ToggleSwitch)target;
			VelSwitch.Toggled += VelocitySwitch_OnToggled;
			break;
		case 4:
			AccelSlider = (Slider)target;
			AccelSlider.ValueChanged += ModifierValueBox_OnValueChanged;
			break;
		case 5:
			ModifierToggleSwitch = (ToggleSwitch)target;
			ModifierToggleSwitch.Toggled += ModifierToggleSwitch_OnToggled;
			break;
		case 6:
			GravValueBox = (Slider)target;
			GravValueBox.ValueChanged += GravValueBox_OnValueChanged;
			break;
		case 7:
			GravToggleSwitch = (ToggleSwitch)target;
			GravToggleSwitch.Toggled += GravToggleSwitch_OnToggled;
			break;
		case 8:
			JmpBx = (NumericUpDown)target;
			break;
		case 9:
			JumpSlider = (Slider)target;
			JumpSlider.ValueChanged += JumpSlider_OnValueChanged;
			break;
		case 10:
			JumpHackToggle = (ToggleSwitch)target;
			JumpHackToggle.Toggled += JumpSwitch_OnToggled;
			break;
		case 11:
			StopBox = (NumericUpDown)target;
			break;
		case 12:
			StopSlider = (Slider)target;
			StopSlider.ValueChanged += StopSlider_OnValueChanged;
			break;
		case 13:
			StopToggle = (ToggleSwitch)target;
			StopToggle.Toggled += StopSwitch_OnToggled;
			break;
		case 14:
			((ToggleSwitch)target).Toggled += NoWaterDragSwitch_OnToggled;
			break;
		case 15:
			((ToggleSwitch)target).Toggled += NoClipSwitch_OnToggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
