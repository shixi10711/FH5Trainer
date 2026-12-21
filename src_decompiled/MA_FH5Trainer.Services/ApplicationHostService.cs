
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources.Theme;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;
using Microsoft.Extensions.Hosting;

namespace MA_FH5Trainer.Services;

public sealed class ApplicationHostService : IHostedService
{
	[CompilerGenerated]
	private IServiceProvider _003Cservices_003EP;

	public ApplicationHostService(IServiceProvider services)
	{
		_003Cservices_003EP = services;
	}

	public Task StartAsync(CancellationToken cancellationToken)
	{
		StartupDiagnostics.Stage("theme.begin");
		Theming.GetInstance().Apply(light: false);
		StartupDiagnostics.Stage("theme.ok");
		if (!Application.Current.Windows.OfType<MainWindow>().Any())
		{
			StartupDiagnostics.Stage("main.construct.begin");
			MetroWindow metroWindow = (MetroWindow)_003Cservices_003EP.GetService(typeof(MetroWindow));
			StartupDiagnostics.Stage("main.construct.ok");
			Application.Current.MainWindow = metroWindow;
			Application.Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
			metroWindow.Show();
			StartupDiagnostics.Stage("main.show.ok");
		}
		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		return Task.CompletedTask;
	}
}
