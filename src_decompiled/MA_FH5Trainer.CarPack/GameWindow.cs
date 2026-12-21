using System.Runtime.InteropServices;

namespace MA_FH5Trainer.CarPack;

internal static class GameWindow
{
	internal struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct PointI
	{
		public int X;

		public int Y;
	}

	public static bool Foreground(int pid, out Rect rect)
	{
		rect = default(Rect);
		nint foregroundWindow = GetForegroundWindow();
		GetWindowThreadProcessId(foregroundWindow, out var pid2);
		if (pid == 0 || pid2 != pid || !GetClientRect(foregroundWindow, out var rect2))
		{
			return false;
		}
		PointI point = default(PointI);
		if (!ClientToScreen(foregroundWindow, ref point))
		{
			return false;
		}
		rect = checked(new Rect
		{
			Left = point.X,
			Top = point.Y,
			Right = point.X + rect2.Right,
			Bottom = point.Y + rect2.Bottom
		});
		if (rect2.Right > 0)
		{
			return rect2.Bottom > 0;
		}
		return false;
	}

	public static bool Down(int virtualKey)
	{
		return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out int pid);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(nint hwnd, ref PointI point);

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int key);
}
