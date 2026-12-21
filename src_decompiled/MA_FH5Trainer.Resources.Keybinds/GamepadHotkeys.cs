using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Views.Windows;

namespace MA_FH5Trainer.Resources.Keybinds;

/// <summary>手柄组合键的触发方式：同一组合可按三种方式各绑一个功能。</summary>
public enum GamepadTriggerMode
{
	Press = 0,
	Double = 1,
	Hold = 2
}

/// <summary>
/// 手柄快捷键（XInput）：把 Xbox 手柄按键/组合键绑定到 GlobalHotkey（与键盘快捷键并存）。
/// 精英手柄背键（P1-P4）不可直接经 XInput 读取，需先在 Xbox 配件 App 里映射成普通按键（如 LB、LS 等），
/// 本模块识别的是映射后的标准 XInput 按键。
/// 组合键可带触发方式后缀：无后缀=按下触发，@double=双击触发，@hold=长按触发（同一基础组合三种方式可各绑一个功能）。
/// 触发语义与键盘一致：RepeatWhileHeld 的热键按住期间按 Interval 重复；松开调用 ReleaseCallback。
/// 仅当游戏窗口在前台时生效。全部在 UI 线程（DispatcherTimer）上判定与回调。
/// </summary>
public static class GamepadHotkeys
{
	[StructLayout(LayoutKind.Sequential)]
	private struct XINPUT_GAMEPAD
	{
		public ushort wButtons;

		public byte bLeftTrigger;

		public byte bRightTrigger;

		public short sThumbLX;

		public short sThumbLY;

		public short sThumbRX;

		public short sThumbRY;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct XINPUT_STATE
	{
		public uint dwPacketNumber;

		public XINPUT_GAMEPAD Gamepad;
	}

	private sealed class ComboState
	{
		public uint Mask;

		public GlobalHotkey? Tap;

		public GlobalHotkey? Double;

		public GlobalHotkey? Hold;

		public bool Down;

		public bool HoldActive;

		public bool DoubleActive;

		public bool TapImmediate;

		public bool PendingTap;

		public double PendingUntil;

		public double DownAt;

		public GlobalHotkey? Active;

		public long NextRepeatMs;
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	private static extern uint XInputGetState(uint dwUserIndex, out XINPUT_STATE pState);

	private const byte TriggerThreshold = 100;

	private const double CaptureQuietMs = 260.0;

	private const double CaptureTimeoutMs = 9000.0;

	private const double CaptureAbsentTimeoutMs = 1500.0;

	private const double DoubleWindowMs = 420.0;

	private const double HoldMs = 500.0;

	private const int VkEscape = 27;

	private const uint BitLB = 1u;

	private const uint BitRB = 2u;

	private const uint BitLT = 4u;

	private const uint BitRT = 8u;

	private const uint BitLS = 16u;

	private const uint BitRS = 32u;

	private const uint BitView = 64u;

	private const uint BitMenu = 128u;

	private const uint BitDPadUp = 256u;

	private const uint BitDPadDown = 512u;

	private const uint BitDPadLeft = 1024u;

	private const uint BitDPadRight = 2048u;

	private const uint BitA = 4096u;

	private const uint BitB = 8192u;

	private const uint BitX = 16384u;

	private const uint BitY = 32768u;

	// 显示与解析都用这一张表，顺序即组合键显示顺序
	private static readonly (uint Bit, string Name)[] Names = new(uint, string)[16]
	{
		(BitLB, "LB"),
		(BitRB, "RB"),
		(BitLT, "LT"),
		(BitRT, "RT"),
		(BitLS, "LS"),
		(BitRS, "RS"),
		(BitView, "View"),
		(BitMenu, "Menu"),
		(BitDPadUp, "DPadUp"),
		(BitDPadDown, "DPadDown"),
		(BitDPadLeft, "DPadLeft"),
		(BitDPadRight, "DPadRight"),
		(BitA, "A"),
		(BitB, "B"),
		(BitX, "X"),
		(BitY, "Y")
	};

	private static readonly Dictionary<string, uint> NameToBit = Enumerable.Range(0, Names.Length).ToDictionary((int i) => Names[i].Name, (int i) => Names[i].Bit, StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<uint, ComboState> Combos = new Dictionary<uint, ComboState>();

	private static readonly Stopwatch Clock = Stopwatch.StartNew();

	private static DispatcherTimer? s_timer;

	private static bool s_started;

	private static bool s_xinputUnavailable;

	private static bool s_capturing;

	private static Action<string?>? s_captureDone;

	private static uint s_captureAccum;

	private static double s_captureStartedMs;

	private static double s_captureLastDownMs;

	private static bool s_captureSawDown;

	public static bool IsCapturing => s_capturing;

	/// <summary>规范化组合键字符串（如 " a + lb " → "LB+A"，"a+lb@hold" → "LB+A@hold"）；空串/非法返回 ""。</summary>
	public static string Normalize(string? combo)
	{
		if (!TryParseBinding(combo, out uint mask, out GamepadTriggerMode mode))
		{
			return "";
		}
		return FormatBinding(mask, mode);
	}

	public static string Display(string? combo)
	{
		if (!TryParseBinding(combo, out uint mask, out GamepadTriggerMode mode))
		{
			return "未设置";
		}
		string text = FormatMask(mask);
		if (mode == GamepadTriggerMode.Double)
		{
			return text + "·双击";
		}
		if (mode == GamepadTriggerMode.Hold)
		{
			return text + "·长按";
		}
		return text;
	}

	public static GamepadTriggerMode ModeOf(string? combo)
	{
		TryParseBinding(combo, out uint _, out GamepadTriggerMode mode);
		return mode;
	}

	public static string WithMode(string? baseCombo, GamepadTriggerMode mode)
	{
		if (!TryParseBinding(baseCombo, out uint mask, out GamepadTriggerMode _))
		{
			return "";
		}
		return FormatBinding(mask, mode);
	}

	private static bool TryParseBinding(string? combo, out uint mask, out GamepadTriggerMode mode)
	{
		mask = 0u;
		mode = GamepadTriggerMode.Press;
		if (string.IsNullOrWhiteSpace(combo))
		{
			return false;
		}
		string text = combo.Trim();
		int num = text.LastIndexOf('@');
		if (num >= 0)
		{
			string text2 = text.Substring(num + 1).Trim();
			text = text.Substring(0, num);
			if (text2.Equals("double", StringComparison.OrdinalIgnoreCase))
			{
				mode = GamepadTriggerMode.Double;
			}
			else if (text2.Equals("hold", StringComparison.OrdinalIgnoreCase))
			{
				mode = GamepadTriggerMode.Hold;
			}
			else if (!text2.Equals("press", StringComparison.OrdinalIgnoreCase) && !text2.Equals("tap", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		uint num2 = 0u;
		foreach (string part in text.Split('+'))
		{
			string text3 = part.Trim();
			if (text3.Length != 0)
			{
				if (!NameToBit.TryGetValue(text3, out uint value))
				{
					return false;
				}
				num2 |= value;
			}
		}
		if (num2 == 0u)
		{
			return false;
		}
		mask = num2;
		return true;
	}

	private static string FormatBinding(uint mask, GamepadTriggerMode mode)
	{
		string text = FormatMask(mask);
		if (mode == GamepadTriggerMode.Double)
		{
			return text + "@double";
		}
		if (mode == GamepadTriggerMode.Hold)
		{
			return text + "@hold";
		}
		return text;
	}

	private static string FormatMask(uint mask)
	{
		List<string> list = new List<string>(4);
		for (int i = 0; i < Names.Length; i++)
		{
			if ((mask & Names[i].Bit) != 0u)
			{
				list.Add(Names[i].Name);
			}
		}
		return string.Join("+", list);
	}

	public static bool IsComboInUse(string combo, GlobalHotkey except)
	{
		string text = Normalize(combo);
		if (text.Length == 0)
		{
			return false;
		}
		foreach (GlobalHotkey item in HotkeysManager.Registered)
		{
			if (item != except && Normalize(item.GamepadCombo) == text)
			{
				return true;
			}
		}
		return false;
	}

	public static void Start()
	{
		if (s_started)
		{
			return;
		}
		s_started = true;
		s_timer = new DispatcherTimer(DispatcherPriority.Input)
		{
			Interval = TimeSpan.FromMilliseconds(16.0)
		};
		s_timer.Tick += delegate
		{
			Tick();
		};
		s_timer.Start();
	}

	public static void Stop()
	{
		s_started = false;
		s_timer?.Stop();
		s_timer = null;
		if (s_capturing)
		{
			FinishCapture(null);
		}
		foreach (ComboState value in Combos.Values)
		{
			ReleaseState(value);
		}
		Combos.Clear();
	}

	public static void BeginCapture(Action<string?> completed)
	{
		if (s_capturing)
		{
			FinishCapture(null);
		}
		s_capturing = true;
		s_captureDone = completed;
		s_captureAccum = 0u;
		s_captureSawDown = false;
		double totalMilliseconds = Clock.Elapsed.TotalMilliseconds;
		s_captureStartedMs = totalMilliseconds;
		s_captureLastDownMs = totalMilliseconds;
	}

	public static void CancelCapture()
	{
		if (s_capturing)
		{
			FinishCapture(null);
		}
	}

	private static void Tick()
	{
		try
		{
			if (!s_started)
			{
				return;
			}
			double now = Clock.Elapsed.TotalMilliseconds;
			bool present = ReadPad(out uint mask);
			if (s_capturing)
			{
				TickCapture(now, present, mask);
				return;
			}
			int num = MainWindow.Instance?.ViewModel.TargetPid ?? 0;
			bool foreground = present && num != 0 && GameWindow.Foreground(num, out GameWindow.Rect _);
			TickBindings(now, foreground, mask);
		}
		catch (Exception ex)
		{
			GameDiagnostics.Publish("gamepad.poll.failed", new
			{
				type = ex.GetType().Name,
				message = ex.Message
			});
		}
	}

	private static bool ReadPad(out uint mask)
	{
		mask = 0u;
		if (s_xinputUnavailable)
		{
			return false;
		}
		try
		{
			for (uint num = 0u; num < 4u; num++)
			{
				if (XInputGetState(num, out XINPUT_STATE state) == 0u)
				{
					mask = MaskFromState(in state.Gamepad);
					return true;
				}
			}
			return false;
		}
		catch (DllNotFoundException)
		{
			s_xinputUnavailable = true;
			return false;
		}
		catch (EntryPointNotFoundException)
		{
			s_xinputUnavailable = true;
			return false;
		}
	}

	private static uint MaskFromState(in XINPUT_GAMEPAD g)
	{
		uint num = 0u;
		ushort wButtons = g.wButtons;
		if ((wButtons & 0x0100) != 0)
		{
			num |= BitLB;
		}
		if ((wButtons & 0x0200) != 0)
		{
			num |= BitRB;
		}
		if ((wButtons & 0x0040) != 0)
		{
			num |= BitLS;
		}
		if ((wButtons & 0x0080) != 0)
		{
			num |= BitRS;
		}
		if ((wButtons & 0x0020) != 0)
		{
			num |= BitView;
		}
		if ((wButtons & 0x0010) != 0)
		{
			num |= BitMenu;
		}
		if ((wButtons & 0x0001) != 0)
		{
			num |= BitDPadUp;
		}
		if ((wButtons & 0x0002) != 0)
		{
			num |= BitDPadDown;
		}
		if ((wButtons & 0x0004) != 0)
		{
			num |= BitDPadLeft;
		}
		if ((wButtons & 0x0008) != 0)
		{
			num |= BitDPadRight;
		}
		if ((wButtons & 0x1000) != 0)
		{
			num |= BitA;
		}
		if ((wButtons & 0x2000) != 0)
		{
			num |= BitB;
		}
		if ((wButtons & 0x4000) != 0)
		{
			num |= BitX;
		}
		if ((wButtons & 0x8000) != 0)
		{
			num |= BitY;
		}
		if (g.bLeftTrigger >= TriggerThreshold)
		{
			num |= BitLT;
		}
		if (g.bRightTrigger >= TriggerThreshold)
		{
			num |= BitRT;
		}
		return num;
	}

	private static void TickCapture(double now, bool present, uint mask)
	{
		if (GameWindow.Down(VkEscape))
		{
			FinishCapture(null);
			return;
		}
		if (present)
		{
			if (mask != 0u)
			{
				s_captureAccum |= mask;
				s_captureSawDown = true;
				s_captureLastDownMs = now;
				if (now - s_captureStartedMs > CaptureTimeoutMs)
				{
					FinishCapture(s_captureAccum);
				}
				return;
			}
			if (s_captureSawDown && now - s_captureLastDownMs >= CaptureQuietMs)
			{
				FinishCapture(s_captureAccum);
				return;
			}
			if (!s_captureSawDown && now - s_captureStartedMs >= CaptureTimeoutMs)
			{
				FinishCapture(0u);
			}
		}
		else if (now - s_captureStartedMs >= CaptureAbsentTimeoutMs)
		{
			FinishCapture(0u);
		}
	}

	private static void FinishCapture(uint mask)
	{
		FinishCapture((mask == 0u) ? null : FormatMask(mask));
	}

	private static void FinishCapture(string? combo)
	{
		s_capturing = false;
		Action<string?> action = s_captureDone;
		s_captureDone = null;
		s_captureAccum = 0u;
		try
		{
			action?.Invoke(combo);
		}
		catch (Exception ex)
		{
			GameDiagnostics.Publish("gamepad.capture.failed", new
			{
				type = ex.GetType().Name,
				message = ex.Message
			});
		}
	}

	private static void TickBindings(double now, bool foreground, uint mask)
	{
		IReadOnlyList<GlobalHotkey> registered = HotkeysManager.Registered;
		foreach (ComboState value in Combos.Values)
		{
			value.Tap = null;
			value.Double = null;
			value.Hold = null;
		}
		HashSet<uint> hashSet = null;
		for (int i = 0; i < registered.Count; i++)
		{
			GlobalHotkey hotkey = registered[i];
			string gamepadCombo = hotkey.GamepadCombo;
			if (string.IsNullOrEmpty(gamepadCombo) || !TryParseBinding(gamepadCombo, out uint mask2, out GamepadTriggerMode mode))
			{
				continue;
			}
			if (!Combos.TryGetValue(mask2, out ComboState value2))
			{
				value2 = new ComboState
				{
					Mask = mask2
				};
				Combos[mask2] = value2;
			}
			if (mode == GamepadTriggerMode.Double)
			{
				value2.Double = hotkey;
			}
			else if (mode == GamepadTriggerMode.Hold)
			{
				value2.Hold = hotkey;
			}
			else
			{
				value2.Tap = hotkey;
			}
			(hashSet ?? (hashSet = new HashSet<uint>())).Add(mask2);
		}
		if (Combos.Count != 0)
		{
			foreach (var item in Combos.ToArray())
			{
				ComboState value3 = item.Value;
				bool flag = hashSet == null || !hashSet.Contains(item.Key);
				GlobalHotkey active = value3.Active;
				bool flag2 = active != null && active != value3.Tap && active != value3.Double && active != value3.Hold;
				if (flag || flag2)
				{
					ReleaseState(value3);
					if (flag)
					{
						Combos.Remove(item.Key);
					}
				}
			}
		}
		foreach (ComboState value4 in Combos.Values)
		{
			RunCombo(value4, now, foreground, mask);
		}
	}

	private static void RunCombo(ComboState st, double now, bool foreground, uint currentMask)
	{
		if (st.PendingTap && now > st.PendingUntil)
		{
			st.PendingTap = false;
			if (st.Tap != null)
			{
				Fire(st, st.Tap, now);
				ReleaseState(st);
			}
		}
		bool flag = foreground && (currentMask & st.Mask) == st.Mask;
		if (flag)
		{
			if (!st.Down)
			{
				st.Down = true;
				st.DownAt = now;
				st.HoldActive = false;
				st.DoubleActive = false;
				st.TapImmediate = false;
				if (st.PendingTap)
				{
					bool flag2 = st.Double != null && now <= st.PendingUntil;
					if (st.Tap != null && !flag2)
					{
						Fire(st, st.Tap, now);
						ReleaseState(st);
					}
					st.PendingTap = false;
					if (flag2)
					{
						st.DoubleActive = true;
						Fire(st, st.Double, now);
						return;
					}
				}
				if (st.Tap != null && st.Double == null && st.Hold == null)
				{
					st.TapImmediate = true;
					Fire(st, st.Tap, now);
				}
			}
			else
			{
				if (st.Hold != null && !st.HoldActive && !st.DoubleActive && !st.TapImmediate && now - st.DownAt >= HoldMs)
				{
					st.HoldActive = true;
					Fire(st, st.Hold, now);
				}
				if (st.Active != null && st.Active.RepeatWhileHeld && st.Active.CanExecute && (long)now >= st.NextRepeatMs)
				{
					st.Active.InvokeForPress(repeated: true);
					st.NextRepeatMs = (long)now + Math.Max(1, st.Active.Interval);
				}
			}
		}
		else if (st.Down)
		{
			st.Down = false;
			bool flag3 = st.HoldActive || st.DoubleActive;
			if (!flag3 && (st.Double != null || (st.Tap != null && st.Hold != null)))
			{
				st.PendingTap = true;
				st.PendingUntil = now + DoubleWindowMs;
			}
			ReleaseState(st);
		}
	}

	private static void Fire(ComboState st, GlobalHotkey hotkey, double now)
	{
		st.Active = hotkey;
		hotkey.IsPressed = true;
		if (hotkey.CanExecute)
		{
			hotkey.InvokeForPress(repeated: false);
		}
		st.NextRepeatMs = (long)now + Math.Max(1, hotkey.Interval);
	}

	private static void ReleaseState(ComboState st)
	{
		GlobalHotkey active = st.Active;
		if (active == null)
		{
			return;
		}
		st.Active = null;
		active.IsPressed = false;
		try
		{
			active.ReleaseCallback?.Invoke();
		}
		catch (Exception ex)
		{
			GameDiagnostics.Publish("gamepad.release.failed", new
			{
				name = active.Name,
				type = ex.GetType().Name,
				message = ex.Message
			});
		}
	}
}
