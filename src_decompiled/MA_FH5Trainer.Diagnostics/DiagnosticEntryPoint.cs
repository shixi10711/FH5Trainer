using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;

namespace MA_FH5Trainer.Diagnostics;

internal static class DiagnosticEntryPoint
{
	[STAThread]
	public static int Main()
	{
		StartupDiagnostics.Start();
		try
		{
			return RunApplication();
		}
		catch (Exception error)
		{
			StartupDiagnostics.Failure("entry.fatal", error);
			MessageBox.Show("启动失败。诊断日志目录：\n" + Path.GetDirectoryName(StartupDiagnostics.FilePath ?? ""), "地平线5修改器 · 启动诊断", MessageBoxButton.OK, MessageBoxImage.Hand);
			return 1;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int RunApplication()
	{
		StartupDiagnostics.Stage("wpf.construct.begin");
		App app = new App();
		StartupDiagnostics.Stage("wpf.construct.ok");
		StartupDiagnostics.Stage("wpf.resources.begin");
		app.InitializeComponent();
		StartupDiagnostics.Stage("wpf.resources.ok");
		StartupDiagnostics.Stage("wpf.run.begin");
		int result = app.Run();
		StartupDiagnostics.Stage("wpf.run.end", "code=" + result);
		return result;
	}
}
