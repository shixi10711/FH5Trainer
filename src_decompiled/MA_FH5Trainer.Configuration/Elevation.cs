using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace MA_FH5Trainer.Configuration;

/// <summary>
/// 权限级别判断与自助提权。
/// 工具现在以普通权限运行即可（写内存走 WriteProcessMemory），
/// 只有当游戏本身是以管理员权限启动时，才需要把工具也提权到同一级别。
/// </summary>
internal static class Elevation
{
	private const int TOKEN_QUERY = 0x0008;
	private const int TOKEN_ELEVATION = 20;
	private const int TOKEN_ELEVATION_TYPE = 18;

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint processHandle, int desiredAccess, out nint tokenHandle);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool GetTokenInformation(nint tokenHandle, int tokenInformationClass, out int tokenInformation, int tokenInformationLength, out int returnLength);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint GetCurrentProcess();

	/// <summary>当前进程是否以管理员（提升）权限运行。</summary>
	public static bool IsElevated()
	{
		try
		{
			using WindowsIdentity identity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>指定进程是否以管理员权限运行。</summary>
	public static bool IsProcessElevated(int processId)
	{
		try
		{
			using Process process = Process.GetProcessById(processId);
			nint handle = process.Handle;   // PROCESS_QUERY_LIMITED_INFORMATION
			if (!OpenProcessToken(handle, TOKEN_QUERY, out nint token))
			{
				return false;
			}
			try
			{
				if (!GetTokenInformation(token, TOKEN_ELEVATION, out int elevation, sizeof(int), out _))
				{
					return false;
				}
				return elevation > 0;
			}
			finally
			{
				CloseHandle(token);
			}
		}
		catch
		{
			return false;
		}
	}

	/// <summary>以管理员身份重新启动当前程序，成功返回 true。</summary>
	public static bool RelaunchElevated()
	{
		try
		{
			string exe = Environment.ProcessPath;
			if (string.IsNullOrEmpty(exe))
			{
				return false;
			}
			ProcessStartInfo info = new ProcessStartInfo
			{
				FileName = exe,
				UseShellExecute = true,
				Verb = "runas",
				WorkingDirectory = Environment.CurrentDirectory
			};
			Process.Start(info);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
