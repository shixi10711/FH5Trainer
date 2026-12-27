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

/// <summary>
/// 手柄快捷键（XInput）：把 Xbox 手柄单个按键绑定到 GlobalHotkey（与键盘快捷键并存）。
/// 精英手柄背键（P1-P4）不可直接经 XInput 读取，需先在 Xbox 配件 App 里映射成普通按键（如 LB、LS 等），
/// 本模块识别的是映射后的标准 XInput 按键。
/// 仅支持单键，不支持组合键；按下即触发；RepeatWhileHeld 的热键按住期间按 Interval 重复；松开调用 ReleaseCallback。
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

		public GlobalHotkey? Hotkey;

		public bool Down;

		public GlobalHotkey? Active;

		public long NextRepeatMs;
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	private static extern uint XInputGetState(uint dwUserIndex, out XINPUT_STATE pState);

	private const byte TriggerThreshold = 100;

	private const double CaptureQuietMs = 260.0;

	private const double CaptureTimeoutMs = 9000.0;

	private const double CaptureAbsentTimeoutMs = 1500.0;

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

	// 显示与解析都用这一张表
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

	private static uint s_capturePrevMask;

	private static double s_captureStartedMs;

	private static double s_captureLastDownMs;

	private static bool s_captureSawDown;

	public static bool IsCapturing => s_capturing;

	/// <summary>规范化单键字符串（如 " a " → "A"）；空串/组合键/非法返回 ""。</summary>
	public static string Normalize(string? combo)
	{
		if (!TryParseBinding(combo, out uint mask))
		{
			return "";
		}
		return FormatMask(mask);
	}

	public static string Display(string? combo)
	{
		if (!TryParseBinding(combo, out uint mask))
		{
			return "未设置";
		}
		return FormatMask(mask);
	}

	private static bool TryParseBinding(string? combo, out uint mask)
	{
		mask = 0u;
		if (string.IsNullOrWhiteSpace(combo) || combo.Contains('+'))
		{
			return false;
		}
		if (!NameToBit.TryGetValue(combo.Trim(), out uint value))
		{
			return false;
		}
		mask = value;
		return true;
	}

	private static string FormatMask(uint mask)
	{
		for (int i = 0; i < Names.Length; i++)
		{
			if (mask == Names[i].Bit)
			{
				return Names[i].Name;
			}
		}
		return "";
	}

	public static bool IsButtonInUse(string combo, GlobalHotkey except)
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
		s_capturePrevMask = 0u;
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
				if (s_captureAccum == 0u)
				{
					// 只取第一个按下的单键，忽略后续同时按下的其他按键
					uint fresh = mask & ~s_capturePrevMask;
					uint source = fresh != 0u ? fresh : mask;
					s_captureAccum = source & (~source + 1u);
				}
				s_captureSawDown = true;
				s_captureLastDownMs = now;
				s_capturePrevMask = mask;
				if (now - s_captureStartedMs > CaptureTimeoutMs)
				{
					FinishCapture(s_captureAccum);
				}
				return;
			}
			s_capturePrevMask = 0u;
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
		s_capturePrevMask = 0u;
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
			value.Hotkey = null;
		}
		HashSet<uint> hashSet = null;
		for (int i = 0; i < registered.Count; i++)
		{
			GlobalHotkey hotkey = registered[i];
			string gamepadCombo = hotkey.GamepadCombo;
			if (string.IsNullOrEmpty(gamepadCombo) || !TryParseBinding(gamepadCombo, out uint mask2))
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
			value2.Hotkey = hotkey;
			(hashSet ?? (hashSet = new HashSet<uint>())).Add(mask2);
		}
		if (Combos.Count != 0)
		{
			foreach (var item in Combos.ToArray())
			{
				ComboState value3 = item.Value;
				bool flag = hashSet == null || !hashSet.Contains(item.Key);
				GlobalHotkey active = value3.Active;
				bool flag2 = active != null && active != value3.Hotkey;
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
		bool flag = foreground && (currentMask & st.Mask) == st.Mask;
		if (flag)
		{
			if (!st.Down)
			{
				st.Down = true;
				if (st.Hotkey != null)
				{
					Fire(st, st.Hotkey, now);
				}
			}
			else if (st.Active != null && st.Active.RepeatWhileHeld && st.Active.CanExecute && (long)now >= st.NextRepeatMs)
			{
				st.Active.InvokeForPress(repeated: true);
				st.NextRepeatMs = (long)now + Math.Max(1, st.Active.Interval);
			}
		}
		else if (st.Down)
		{
			st.Down = false;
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
