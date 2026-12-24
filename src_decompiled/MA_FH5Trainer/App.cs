using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using MA_FH5Trainer.Concurrency;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Models;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Services;
using MA_FH5Trainer.Views.Windows;
using MahApps.Metro.Controls;
using Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocksAuth;
using MA_FH5Trainer.Configuration;

namespace MA_FH5Trainer;

public class App : Application
{
	private const string MutexName = "{(4A771E61-6684-449F-8952-B31582A8877E)}";

	private Mutex _mutex;

	private static readonly Lazy<IHost> HostState = new Lazy<IHost>(CreateHost);

	private bool _contentLoaded;

	public static bool IsUiSmoke => Environment.GetCommandLineArgs().Contains("--ui-smoke");

	public static string SmokeDirectory
	{
		get
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			int num = Array.IndexOf(commandLineArgs, "--ui-smoke");
			checked
			{
				if (num < 0 || num + 1 >= commandLineArgs.Length)
				{
					return Path.Combine(AppContext.BaseDirectory, "ui-smoke");
				}
				return Path.GetFullPath(commandLineArgs[num + 1]);
			}
		}
	}

	private static IHost Host => HostState.Value;

	private static IHost CreateHost()
	{
		StartupDiagnostics.Stage("host.build.begin");
		IHost result = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder().ConfigureAppConfiguration(delegate(IConfigurationBuilder c)
		{
			c.SetBasePath(AppContext.BaseDirectory);
		}).ConfigureServices(delegate(HostBuilderContext _, IServiceCollection services)
		{
			services.AddHostedService<ApplicationHostService>();
			services.AddSingleton<MetroWindow, MainWindow>();
		})
			.Build();
		StartupDiagnostics.Stage("host.build.ok");
		return result;
	}

	public static T GetRequiredService<T>() where T : class
	{
		return Host.Services.GetRequiredService<T>();
	}

	private async void App_OnStartup(object sender, StartupEventArgs e)
	{
		try
		{
			StartupDiagnostics.Stage("host.start.begin");
			await Host.StartAsync();
			StartupDiagnostics.Stage("host.start.ok");
		}
		catch (Exception exception)
		{
			ReportException(exception, "host.start.failed");
		}
	}

	private async void App_OnExit(object sender, ExitEventArgs e)
	{
		StartupDiagnostics.Stage("application.exit.begin", "code=" + e.ApplicationExitCode);
		try
		{
			if (!IsUiSmoke)
			{
				DisconnectFromGame();
			}
			if (HostState.IsValueCreated)
			{
				await Host.StopAsync();
				Host.Dispose();
			}
			StartupDiagnostics.Stage("application.exit.ok");
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("application.exit.failed", error);
		}
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		SetupExceptionHandling();
		StartupDiagnostics.Stage("singleInstance.begin");
		_mutex = new Mutex(initiallyOwned: true, IsUiSmoke ? "{(4A771E61-6684-449F-8952-B31582A8877E)}-ui-smoke" : "{(4A771E61-6684-449F-8952-B31582A8877E)}", out var createdNew);
		StartupDiagnostics.Stage("singleInstance.result", createdNew ? "acquired" : "already running");
		if (createdNew)
		{
			base.OnStartup(e);
			return;
		}
		MessageBox.Show("Another instance of the tool is already running.", "Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		Application.Current.Shutdown();
	}

	private void SetupExceptionHandling()
	{
		AppDomain.CurrentDomain.UnhandledException += delegate(object _, UnhandledExceptionEventArgs e)
		{
			ReportException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");
		};
		base.DispatcherUnhandledException += delegate(object _, DispatcherUnhandledExceptionEventArgs e)
		{
			ReportException(e.Exception, "Application.Current.DispatcherUnhandledException");
			e.Handled = true;
		};
		TaskScheduler.UnobservedTaskException += delegate(object? _, UnobservedTaskExceptionEventArgs e)
		{
			ReportException(e.Exception, "TaskScheduler.UnobservedTaskException");
			e.SetObserved();
		};
	}

	private static void ReportException(Exception exception, string source)
	{
		StartupDiagnostics.Failure(source, exception);
		if (IsUiSmoke)
		{
			Directory.CreateDirectory(SmokeDirectory);
			File.WriteAllText(Path.Combine(SmokeDirectory, "ui-smoke-error.txt"), source + "\n" + exception);
			Application.Current.Shutdown(1);
			return;
		}
		MessageBox.Show($"An unexpected error happened.\nThe application will terminate after you press \"OK\".\n\n诊断日志：{StartupDiagnostics.FilePath ?? "当前版本未启用"}\n\nSource:{source}\nException:{exception.Message}\nException Callstack:{exception.StackTrace}\n\nTool Version: {Assembly.GetExecutingAssembly().GetName().Version}\nGame: {GameVerPlat.GetInstance().Name}\nGame Version: {GameVerPlat.GetInstance().Update}\nPlatform: {GameVerPlat.GetInstance().Platform}", "MA_FH5Trainer - Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		Environment.Exit(1);
	}

	protected override void OnExit(ExitEventArgs e)
	{
		try
		{
			_mutex?.ReleaseMutex();
		}
		catch (ApplicationException)
		{
		}
		finally
		{
			_mutex?.Dispose();
		}
		base.OnExit(e);
	}

	private static void DisconnectFromGame()
	{
		Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
		StartupDiagnostics.Stage("game.detach.begin", $"pid={mem.MProc.ProcessId}; mode=recorded-restore; caves=retained");
		bool value = GameDetach.Run(NativeAuthority.Restore, NativeAuthority.Revoke, delegate
		{
			nint handle = mem.MProc.Handle;
			mem.MProc.Handle = 0;
			long num = handle;
			if ((ulong)(num - -1) > 1uL || 1 == 0)
			{
				Imports.CloseHandle(handle);
			}
		});
		StartupDiagnostics.Stage("game.detach.complete", $"restored={value}; gameTermination=False");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			base.Startup += App_OnStartup;
			base.Exit += App_OnExit;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.2.0;component/app.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
