using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace MA_FH5Trainer.Diagnostics;

internal static class StartupDiagnostics
{
	private static DiagnosticLog? _log;

	private static DiagnosticQueue? _gameQueue;

	public static bool Enabled => true;

	public static string? FilePath => _log?.FilePath;

	public static void Start()
	{
		if (!Enabled)
		{
			return;
		}
		string path = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss") + "_" + Environment.ProcessId;
		string environmentVariable = Environment.GetEnvironmentVariable("SOCKS_DIAGNOSTIC_DIR");
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			list.Add(environmentVariable);
		}
		list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "Logs", path));
		list.Add(Path.Combine(Path.GetTempPath(), "FH5Socks", "Logs", path));
		_log = DiagnosticLog.Open(list.ToArray());
		string text = _log?.FilePath;
		if (text != null)
		{
			Environment.SetEnvironmentVariable("SOCKS_DIAGNOSTIC_DIR", Path.GetDirectoryName(text));
		}
		_gameQueue = new DiagnosticQueue(DiagnosticLog.OpenNamed(list.ToArray(), "xbox-diagnostics.log").Record);
		GameDiagnostics.Configure(_gameQueue.Record);
		GameDiagnostics.Publish("diagnostics.ready", new
		{
			version = typeof(App).Assembly.GetName().Version.ToString(3),
			scope = "build; pickup rejection; held-key pulse; native speed/brake consumption",
			observerUsesReadOnlyHandle = true,
			executionCountersLiveInTrainerCave = true,
			rawMemoryDumps = false
		});
		Stage("managed.entry", "application " + typeof(App).Assembly.GetName().Version.ToString(3));
		Record("run.environment", new
		{
			version = typeof(App).Assembly.GetName().Version.ToString(3),
			moduleId = typeof(App).Module.ModuleVersionId,
			os = RuntimeInformation.OSDescription,
			osArchitecture = RuntimeInformation.OSArchitecture.ToString(),
			processArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
			runtime = RuntimeInformation.FrameworkDescription,
			processors = Environment.ProcessorCount,
			is64Bit = Environment.Is64BitProcess,
			culture = CultureInfo.CurrentCulture.Name,
			timeZone = TimeZoneInfo.Local.Id,
			utcOffsetMinutes = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
			stopwatchFrequency = Stopwatch.Frequency,
			gameplayJournal = "xbox-diagnostics.log",
			schema = 2,
			queueCapacity = 256,
			maximumFileBytes = 4194304,
			archivesPerFile = 3,
			credentialsLogged = false,
			rawMemoryDumps = false
		});
		Stage("process.environment", $"pid={Environment.ProcessId}; os={RuntimeInformation.OSDescription}; osArch={RuntimeInformation.OSArchitecture}; processArch={RuntimeInformation.ProcessArchitecture}; runtime={RuntimeInformation.FrameworkDescription}; base={AppContext.BaseDirectory}; temp={Path.GetTempPath()}");
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			Stage("process.elevation", new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator) ? "elevated" : "not elevated");
		}
		catch (Exception error)
		{
			Failure("process.elevation.failed", error);
		}
		AppDomain.CurrentDomain.UnhandledException += delegate(object _, UnhandledExceptionEventArgs e)
		{
			if (e.ExceptionObject is Exception error2)
			{
				Failure("unhandled.early", error2);
			}
		};
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			Stage("managed.processExit", "code=" + Environment.ExitCode);
			bool? completed = _gameQueue?.Complete(1500);
			Record("diagnostics.drain", new { completed });
		};
	}

	public static void Stage(string stage, string? detail = null)
	{
		if (Enabled)
		{
			_log?.Stage(stage, detail);
		}
	}

	public static void Record(string stage, object detail)
	{
		if (Enabled)
		{
			_log?.Record(stage, detail);
		}
	}

	public static void Failure(string stage, Exception error)
	{
		if (Enabled)
		{
			_log?.Failure(stage, error);
		}
	}
}
