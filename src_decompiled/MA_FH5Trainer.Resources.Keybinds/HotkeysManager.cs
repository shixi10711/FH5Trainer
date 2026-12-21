using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Views.Windows;

namespace MA_FH5Trainer.Resources.Keybinds;

public static class HotkeysManager
{
	private delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

	private static readonly List<GlobalHotkey> s_hotkeys = new List<GlobalHotkey>();

	private static readonly LowLevelKeyboardProc s_lowLevelProc = HookCallback;

	private static nint s_hookId = IntPtr.Zero;

	private static readonly object s_hookLock = new object();

	private static bool s_isCheckingHotkeys = false;

	private static int s_hookRetryCount = 0;

	private const int MAX_HOOK_RETRIES = 3;

	private static readonly object s_checkLock = new object();

	public static void SaveAll()
	{
		foreach (GlobalHotkey s_hotkey in s_hotkeys)
		{
			s_hotkey.Save();
		}
	}

	public static bool SetupSystemHook()
	{
		lock (s_hookLock)
		{
			if (s_hookId != IntPtr.Zero)
			{
				return true;
			}
			s_hookRetryCount = 0;
			return AttemptHookSetup();
		}
	}

	private static bool AttemptHookSetup()
	{
		checked
		{
			s_hookRetryCount++;
			if (s_hookRetryCount >= 3)
			{
				MessageBox.Show($"Failed to setup hotkeys after {3} attempts. Hotkeys will not work!\n\nLast error: {GetLastWin32ErrorMessage()}", "MA_FH5Trainer - Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			try
			{
				if (s_hookId != IntPtr.Zero)
				{
					UnhookWindowsHookEx(s_hookId);
					s_hookId = IntPtr.Zero;
				}
				s_hookId = SetHook(s_lowLevelProc);
				if (s_hookId != IntPtr.Zero)
				{
					return true;
				}
				if (s_hookRetryCount >= 3)
				{
					return false;
				}
				bool result2 = false;
				Task.Delay(500).ContinueWith(delegate
				{
					result2 = AttemptHookSetup();
				});
				return result2;
			}
			catch (Exception ex)
			{
				if (s_hookRetryCount < 3)
				{
					bool result = false;
					Task.Delay(500).ContinueWith(delegate
					{
						result = AttemptHookSetup();
					});
					return result;
				}
				MessageBox.Show("Exception setting up hotkeys: " + ex.Message, "MA_FH5Trainer - Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
		}
	}

	private static string GetLastWin32ErrorMessage()
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (lastWin32Error == 0)
		{
			return "No error";
		}
		return new Win32Exception(lastWin32Error).Message;
	}

	public static bool ShutdownSystemHook()
	{
		lock (s_hookLock)
		{
			if (s_hookId == IntPtr.Zero)
			{
				return true;
			}
			try
			{
				bool num = UnhookWindowsHookEx(s_hookId);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (!num && lastWin32Error != 0)
				{
					return false;
				}
				s_hookId = IntPtr.Zero;
				return true;
			}
			catch (Exception)
			{
				s_hookId = IntPtr.Zero;
				return false;
			}
		}
	}

	public static void Register(GlobalHotkey hotkey)
	{
		ArgumentNullException.ThrowIfNull(hotkey, "hotkey");
		s_hotkeys.Add(hotkey);
		hotkey.Load();
	}

	public static bool CheckExists(Key key, ModifierKeys modifierKeys)
	{
		return s_hotkeys.Any((GlobalHotkey globalHotkey) => globalHotkey.Key == key && globalHotkey.Modifier == modifierKeys);
	}

	public static bool CheckExists(Key key, ModifierKeys modifiers, GlobalHotkey except)
	{
		GlobalHotkey except2 = except;
		if (key != 0)
		{
			return s_hotkeys.Any((GlobalHotkey h) => h != except2 && h.Key == key && h.Modifier == modifiers);
		}
		return false;
	}

	public static void ClearRegistered()
	{
		foreach (GlobalHotkey s_hotkey in s_hotkeys)
		{
			s_hotkey.CanExecute = false;
		}
		s_hotkeys.Clear();
	}

	public static IReadOnlyList<GlobalHotkey> Registered => s_hotkeys.ToArray();

	public static object DiagnosticHeldState(int pid)
	{
		try
		{
			GameWindow.Rect rect;
			return new
			{
				available = true,
				foreground = GameWindow.Foreground(pid, out rect),
				keys = (from h in s_hotkeys.ToArray().Where(delegate(GlobalHotkey h)
					{
						string name = h.Name;
						return (name == "速度" || name == "超级刹车") ? true : false;
					})
					select new
					{
						name = h.Name,
						key = h.Key.ToString(),
						virtualKey = KeyInterop.VirtualKeyFromKey(h.Key),
						rawDown = (h.Key != 0 && GameWindow.Down(KeyInterop.VirtualKeyFromKey(h.Key))),
						CanExecute = h.CanExecute,
						IsPressed = h.IsPressed,
						Interval = h.Interval
					}).ToArray(),
				shift = GameWindow.Down(16),
				control = GameWindow.Down(17),
				alt = GameWindow.Down(18),
				sampling = "background read-only, one second; short key presses can be missed"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				available = false,
				type = ex.GetType().Name
			};
		}
	}

	private static async void CheckHotkeys()
	{
		if (!GameWindow.Foreground(MainWindow.Instance?.ViewModel.TargetPid ?? 0, out var _))
		{
			return;
		}
		lock (s_checkLock)
		{
			if (s_isCheckingHotkeys)
			{
				return;
			}
			s_isCheckingHotkeys = true;
		}
		try
		{
			await Application.Current.Dispatcher.InvokeAsync((Func<Task>)async delegate
			{
				GlobalHotkey[] array = s_hotkeys.ToArray();
				foreach (GlobalHotkey hotkey in array)
				{
					if (hotkey.RepeatWhileHeld)
					{
						bool flag = GameDiagnostics.Enabled;
						if (flag)
						{
							string name = hotkey.Name;
							bool flag2 = ((name == "速度" || name == "超级刹车") ? true : false);
							flag = flag2;
						}
						if (flag && hotkey.Key != 0 && GameWindow.Down(KeyInterop.VirtualKeyFromKey(hotkey.Key)))
						{
							int pid = MainWindow.Instance?.ViewModel.TargetPid ?? 0;
							string reason = ((hotkey.Name == "速度") ? "speed" : "brake");
							GameDiagnostics.Count(pid, "hotkey.poll", reason, GameDiagnostics.NeedsSample(pid, "hotkey.poll", reason) ? new
							{
								key = hotkey.Key.ToString(),
								actualModifiers = Keyboard.Modifiers.ToString(),
								expectedModifiers = hotkey.Modifier.ToString(),
								CanExecute = hotkey.CanExecute,
								IsPressed = hotkey.IsPressed
							} : null);
						}
						if (Keyboard.Modifiers == hotkey.Modifier && hotkey.Key != 0 && hotkey.CanExecute && GameWindow.Down(KeyInterop.VirtualKeyFromKey(hotkey.Key)) && !hotkey.IsPressed)
						{
							hotkey.IsPressed = true;
							bool repeated = false;
							try
							{
								GameWindow.Rect rect2;
								while (GameWindow.Down(KeyInterop.VirtualKeyFromKey(hotkey.Key)) && hotkey.CanExecute && GameWindow.Foreground(MainWindow.Instance?.ViewModel.TargetPid ?? 0, out rect2))
								{
									hotkey.InvokeForPress(repeated);
									repeated = true;
									await Task.Delay(hotkey.Interval);
								}
							}
							finally
							{
								hotkey.IsPressed = false;
								hotkey.ReleaseCallback?.Invoke();
							}
						}
					}
				}
			});
		}
		catch (TaskCanceledException)
		{
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("hotkeys.poll.failed", error);
		}
		finally
		{
			s_isCheckingHotkeys = false;
		}
	}

	private static nint SetHook(LowLevelKeyboardProc proc)
	{
		using Process process = Process.GetCurrentProcess();
		using ProcessModule processModule = process.MainModule;
		if (processModule == null)
		{
			return IntPtr.Zero;
		}
		nint moduleHandle = GetModuleHandle(processModule.ModuleName);
		if (moduleHandle == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		return SetWindowsHookEx(13, proc, moduleHandle, 0u);
	}

	private static nint HookCallback(int nCode, nint wParam, nint lParam)
	{
		if (nCode < 0)
		{
			return CallNextHookEx(s_hookId, nCode, wParam, lParam);
		}
		int num = ((IntPtr)wParam).ToInt32();
		bool down = num == 256 || num == 260;
		if (!down && num != 257 && num != 261)
		{
			return CallNextHookEx(s_hookId, nCode, wParam, lParam);
		}
		try
		{
			GameWindow.Rect rect;
			bool flag = GameWindow.Foreground(MainWindow.Instance?.ViewModel.TargetPid ?? 0, out rect);
			if (down && GameDiagnostics.Enabled)
			{
				Key observedKey = KeyInterop.KeyFromVirtualKey(Marshal.ReadInt32(lParam));
				int pid = MainWindow.Instance?.ViewModel.TargetPid ?? 0;
				foreach (GlobalHotkey item in s_hotkeys.ToArray().Where(delegate(GlobalHotkey h)
				{
					string name = h.Name;
					return ((name == "速度" || name == "超级刹车") ? true : false) && h.Key == observedKey;
				}))
				{
					string reason = ((item.Name == "速度") ? "speed" : "brake");
					GameDiagnostics.Count(pid, "hotkey.keydown", reason, GameDiagnostics.NeedsSample(pid, "hotkey.keydown", reason) ? new
					{
						key = observedKey.ToString(),
						foreground = flag,
						CanExecute = item.CanExecute,
						expectedModifiers = item.Modifier.ToString()
					} : null);
				}
			}
			if (!down || flag)
			{
				Key key = KeyInterop.KeyFromVirtualKey(Marshal.ReadInt32(lParam));
				ModifierKeys modifiers = ModifierKeys.None;
				if (GameWindow.Down(16))
				{
					modifiers |= ModifierKeys.Shift;
				}
				if (GameWindow.Down(17))
				{
					modifiers |= ModifierKeys.Control;
				}
				if (GameWindow.Down(18))
				{
					modifiers |= ModifierKeys.Alt;
				}
				if (GameWindow.Down(91) || GameWindow.Down(92))
				{
					modifiers |= ModifierKeys.Windows;
				}
				Application.Current?.Dispatcher.BeginInvoke((Action)delegate
				{
					DispatchKeyEdge(key, modifiers, down);
				});
			}
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("hotkeys.edge.failed", error);
		}
		if (down && !s_isCheckingHotkeys)
		{
			Task.Run((Action)CheckHotkeys);
		}
		return CallNextHookEx(s_hookId, nCode, wParam, lParam);
	}

	private static void DispatchKeyEdge(Key key, ModifierKeys modifiers, bool down)
	{
		GlobalHotkey[] array = s_hotkeys.ToArray();
		foreach (GlobalHotkey globalHotkey in array)
		{
			if (!globalHotkey.RepeatWhileHeld && globalHotkey.Key == key)
			{
				if (!down)
				{
					globalHotkey.IsPressed = false;
				}
				else if (globalHotkey.CanExecute && globalHotkey.Modifier == modifiers && !globalHotkey.IsPressed)
				{
					globalHotkey.IsPressed = true;
					StartupDiagnostics.Stage("hotkeys.edge.accepted", $"name={globalHotkey.Name}; key={key}; modifiers={modifiers}");
					globalHotkey.InvokeForPress(repeated: false);
				}
			}
		}
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	private static nint SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, nint hMod, uint dwThreadId)
	{
		nint _lpfn_native = ((lpfn != null) ? Marshal.GetFunctionPointerForDelegate(lpfn) : 0);
		Marshal.SetLastSystemError(0);
		nint result = __PInvoke(idHook, _lpfn_native, hMod, dwThreadId);
		int lastSystemError = Marshal.GetLastSystemError();
		GC.KeepAlive(lpfn);
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", ExactSpelling = true)]
		static extern nint __PInvoke(int __idHook_native, nint __lpfn_native, nint __hMod_native, uint __dwThreadId_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static bool UnhookWindowsHookEx(nint hhk)
	{
		Marshal.SetLastSystemError(0);
		int num = __PInvoke(hhk);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx", ExactSpelling = true)]
		static extern int __PInvoke(nint __hhk_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	private static nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam)
	{
		Marshal.SetLastSystemError(0);
		nint result = __PInvoke(hhk, nCode, wParam, lParam);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
		[DllImport("user32.dll", EntryPoint = "CallNextHookEx", ExactSpelling = true)]
		static extern nint __PInvoke(nint __hhk_native, int __nCode_native, nint __wParam_native, nint __lParam_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	private unsafe static nint GetModuleHandle(string lpModuleName)
	{
		nint result;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpModuleName))
		{
			void* _lpModuleName_native = ptr;
			Marshal.SetLastSystemError(0);
			result = __PInvoke((ushort*)_lpModuleName_native);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", ExactSpelling = true)]
		static extern unsafe nint __PInvoke(ushort* __lpModuleName_native);
	}
}
