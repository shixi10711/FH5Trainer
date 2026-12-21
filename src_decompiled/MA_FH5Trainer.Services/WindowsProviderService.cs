using System;
using System.Windows;

namespace MA_FH5Trainer.Services;

public static class WindowsProviderService
{
	public static void Show<T>() where T : class
	{
		if (!typeof(Window).IsAssignableFrom(typeof(T)))
		{
			throw new InvalidOperationException($"The window class should be derived from {typeof(Window)}.");
		}
		Window obj = (App.GetRequiredService<T>() as Window) ?? throw new InvalidOperationException("Window is not registered as service.");
		obj.Owner = Application.Current.MainWindow;
		obj.Show();
	}
}
