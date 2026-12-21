using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace SocksAuth;

/// <summary>卡密本地存储：DPAPI（当前 Windows 用户）加密后落盘。</summary>
public sealed class CardVault
{
	[StructLayout(LayoutKind.Sequential)]
	private struct DATA_BLOB
	{
		public int cbData;
		public IntPtr pbData;
	}

	[DllImport("crypt32.dll", EntryPoint = "CryptProtectData", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptProtectData(ref DATA_BLOB pDataIn, string szDataDescr, IntPtr pOptionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DATA_BLOB pDataOut);

	[DllImport("crypt32.dll", EntryPoint = "CryptUnprotectData", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptUnprotectData(ref DATA_BLOB pDataIn, IntPtr ppszDataDescr, IntPtr pOptionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DATA_BLOB pDataOut);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
	private static extern IntPtr LocalFree(IntPtr hMem);

	private const int CRYPTPROTECT_UI_FORBIDDEN = 0x1;

	private readonly string _path;

	public CardVault(string path)
	{
		_path = path;
	}

	public void Save(string card)
	{
		if (string.IsNullOrWhiteSpace(card) || Encoding.UTF8.GetByteCount(card) > 127)
		{
			throw new InvalidOperationException("卡密长度无效");
		}
		byte[] plain = Encoding.UTF8.GetBytes(card);
		byte[] cipher = Protect(plain);
		try
		{
			string dir = Path.GetDirectoryName(_path);
			if (!string.IsNullOrEmpty(dir))
			{
				Directory.CreateDirectory(dir);
			}
			string tmp = _path + ".tmp";
			File.WriteAllBytes(tmp, cipher);
			File.Move(tmp, _path, true);
		}
		finally
		{
			Array.Clear(plain, 0, plain.Length);
		}
	}

	public string Load()
	{
		try
		{
			if (!File.Exists(_path))
			{
				return "";
			}
			var info = new FileInfo(_path);
			if (info.Length <= 0 || info.Length > 16384)
			{
				return "";
			}
			byte[] cipher = File.ReadAllBytes(_path);
			byte[] plain = Unprotect(cipher);
			try
			{
				return Encoding.UTF8.GetString(plain);
			}
			finally
			{
				Array.Clear(plain, 0, plain.Length);
			}
		}
		catch (IOException)
		{
			return "";
		}
		catch (CryptographicException)
		{
			return "";
		}
		catch (UnauthorizedAccessException)
		{
			return "";
		}
	}

	public void Clear()
	{
		try
		{
			if (File.Exists(_path))
			{
				File.Delete(_path);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static byte[] Protect(byte[] data)
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			DATA_BLOB input = new DATA_BLOB { cbData = data.Length, pbData = handle.AddrOfPinnedObject() };
			DATA_BLOB output;
			if (!CryptProtectData(ref input, null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, out output))
			{
				throw new CryptographicException("卡密加密存储不可用");
			}
			byte[] result = new byte[output.cbData];
			Marshal.Copy(output.pbData, result, 0, output.cbData);
			LocalFree(output.pbData);
			return result;
		}
		finally
		{
			handle.Free();
		}
	}

	private static byte[] Unprotect(byte[] data)
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			DATA_BLOB input = new DATA_BLOB { cbData = data.Length, pbData = handle.AddrOfPinnedObject() };
			DATA_BLOB output;
			if (!CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, out output))
			{
				throw new CryptographicException("卡密加密存储不可用");
			}
			byte[] result = new byte[output.cbData];
			Marshal.Copy(output.pbData, result, 0, output.cbData);
			LocalFree(output.pbData);
			return result;
		}
		finally
		{
			handle.Free();
		}
	}
}
