using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MA_FH5Trainer.CarPack;

internal sealed class GameOverlay : Window
{
	private nint _handle;

	public MarkerSurface Surface { get; } = new MarkerSurface();


	public GameOverlay(bool radar)
	{
		base.Title = "地平线5修改器";
		base.Icon = new BitmapImage(new Uri("pack://application:,,,/Resources/app.ico"));
		base.WindowStyle = WindowStyle.None;
		base.ResizeMode = ResizeMode.NoResize;
		base.AllowsTransparency = true;
		base.Background = Brushes.Transparent;
		base.ShowInTaskbar = false;
		base.ShowActivated = false;
		base.Topmost = true;
		base.Focusable = false;
		base.IsHitTestVisible = false;
		base.Content = Surface;
		Surface.Radar = radar;
		Surface.ShowHighestGuides = !radar;
		base.SourceInitialized += delegate
		{
			_handle = new WindowInteropHelper(this).Handle;
			SetWindowLongPtr(_handle, -20, GetWindowLongPtr(_handle, -20) | 0x20 | 0x80 | 0x8000000);
		};
	}

	public void Place(int x, int y, int width, int height, double visualScale = 1.0)
	{
		if (!base.IsVisible)
		{
			Show();
		}
		SetWindowPos(_handle, new IntPtr(-1), x, y, width, height, 528u);
		Surface.RenderScale = visualScale / VisualTreeHelper.GetDpi(Surface).DpiScaleX;
		Surface.InvalidateVisual();
	}

	public void VerifyClickThrough()
	{
		new WindowInteropHelper(this).EnsureHandle();
		if ((GetWindowLongPtr(_handle, -20) & 0x80000A0) != 134217888)
		{
			throw new InvalidOperationException("叠加窗口的点击穿透或非激活样式设置失败");
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
	private static extern nint GetWindowLongPtr(nint window, int index);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
	private static extern nint SetWindowLongPtr(nint window, int index, nint value);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint window, nint after, int x, int y, int cx, int cy, uint flags);
}
