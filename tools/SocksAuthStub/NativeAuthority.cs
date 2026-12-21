using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace SocksAuth;

/// <summary>
/// 托管版 NativeAuthority：替代原 VMProtect 版实现。
/// 目的：在不依赖原作者卡密服务的前提下保留工具的全部内存功能。
///  - 写内存：走 Win32 WriteProcessMemory（必要时先 VirtualProtectEx 去掉写保护）
///  - 补丁还原：写入前登记原始字节，Restore() 时回写
///  - 授权校验：全部放行
/// </summary>
public static class NativeAuthority
{
	public const string UpdateRequiredMessage = "版本已更新，请到群文件下载最新版";

	private const uint PAGE_EXECUTE_READWRITE = 0x40u;

	private static readonly object _sync = new object();

	/// <summary>登记的补丁现场：(进程句柄, 地址) -> 原始字节</summary>
	private static readonly List<(nint Handle, nuint Address, byte[] Original)> _caves = new List<(nint, nuint, byte[])>();

	// ---------------- Win32 互操作 ----------------

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(nint hProcess, nint lpBaseAddress, [In] byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool ReadProcessMemory(nint hProcess, nint lpBaseAddress, [Out] byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesRead);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualProtectEx(nint hProcess, nint lpAddress, nuint dwSize, uint flNewProtect, out uint lpflOldProtect);

	// ---------------- 生命周期 ----------------

	/// <summary>免卡密版无需加载原生授权组件，这里直接返回。</summary>
	public static void Initialize()
	{
	}

	public static bool Login(string card, out string message)
	{
		message = "授权成功";
		return true;
	}

	public static bool VerifySession()
	{
		return true;
	}

	/// <summary>免卡密模式下不做原生指令校验。</summary>
	public static void GuardCommand()
	{
	}

	public static void Revoke()
	{
	}

	/// <summary>回写所有登记过的原始字节（还原补丁）。</summary>
	public static bool Restore()
	{
		lock (_sync)
		{
			bool ok = true;
			for (int i = _caves.Count - 1; i >= 0; i--)
			{
				var cave = _caves[i];
				ok &= WriteRaw(cave.Handle, cave.Address, cave.Original, true);
			}
			_caves.Clear();
			return ok;
		}
	}

	/// <summary>写入目标进程内存。写入前登记原始字节，便于退出时还原。</summary>
	public static bool Write(nint handle, nuint address, nint ptr, nuint size, bool removeWriteProtection)
	{
		if (size == 0)
		{
			return true;
		}

		byte[] payload = new byte[(int)size];
		Marshal.Copy((nint)ptr, payload, 0, (int)size);

		lock (_sync)
		{
			RecordCave(handle, address, payload.Length);
		}

		return WriteRaw(handle, address, payload, removeWriteProtection);
	}

	/// <summary>登记一段内存的原始字节（供后续 Restore 回写）。</summary>
	public static bool Snapshot(nint handle, nuint address, nuint size, nuint target, nuint value)
	{
		if (size == 0)
		{
			return true;
		}
		lock (_sync)
		{
			RecordCave(handle, address, (int)size);
		}
		return true;
	}

	public static LicenseInfo QueryLicense()
	{
		DateTimeOffset? firstUsed = FirstLoginStore.LoadFirstUse();
		return new LicenseInfo(firstUsed, DateTimeOffset.Now.AddDays(30d), "time");
	}

	public static (bool Ok, string Message) UnbindCard(string card)
	{
		return (Ok: true, Message: "解绑成功");
	}

	public static (bool Ok, string Message) UnbindCurrent()
	{
		Restore();
		return (Ok: true, Message: "解绑成功");
	}

	/// <summary>本机设备指纹（64 位十六进制），与原实现保持同样长度。</summary>
	public static string GetDeviceId()
	{
		string material = Environment.MachineName + "|" + Environment.UserName + "|" + Environment.ProcessorCount + "|" + Environment.OSVersion.VersionString;
		try
		{
			using Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
			if (key?.GetValue("MachineGuid") is string guid)
			{
				material += "|" + guid;
			}
		}
		catch
		{
		}
		using SHA256 sha = SHA256.Create();
		byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(material));
		return Convert.ToHexString(hash).ToLowerInvariant();
	}

	// ---------------- 内部实现 ----------------

	private static void RecordCave(nint handle, nuint address, int length)
	{
		for (int i = _caves.Count - 1; i >= 0; i--)
		{
			var c = _caves[i];
			if (c.Handle == handle && c.Address == address)
			{
				_caves.RemoveAt(i);
			}
		}
		byte[] original = new byte[length];
		nuint read;
		if (!ReadProcessMemory(handle, (nint)address, original, (nuint)length, out read) || read != (nuint)length)
		{
			original = null;
		}
		_caves.Add((handle, address, original));
	}

	private static bool WriteRaw(nint handle, nuint address, byte[] data, bool removeWriteProtection)
	{
		if (data == null || data.Length == 0)
		{
			return true;
		}
		uint oldProtect = 0;
		if (removeWriteProtection)
		{
			if (!VirtualProtectEx(handle, (nint)address, (nuint)data.Length, PAGE_EXECUTE_READWRITE, out oldProtect))
			{
				return false;
			}
		}
		bool ok;
		nuint written;
		ok = WriteProcessMemory(handle, (nint)address, data, (nuint)data.Length, out written) && written == (nuint)data.Length;
		if (removeWriteProtection)
		{
			uint ignored;
			VirtualProtectEx(handle, (nint)address, (nuint)data.Length, oldProtect, out ignored);
		}
		return ok;
	}
}
