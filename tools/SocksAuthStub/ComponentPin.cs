using System;
using System.IO;
using System.Security.Cryptography;

namespace SocksAuth;

/// <summary>
/// 授权组件指纹校验的托管简化版：校验文件长度与 SHA-256。
/// 免卡密模式下不做强制拦截，仅在不一致时抛出，便于排查。
/// </summary>
public sealed class ComponentPin : IDisposable
{
	private readonly FileStream _stream;
	private readonly byte[] _sha256;
	private readonly long _length;
	private readonly object _sync = new object();

	public string Path { get; }

	public ComponentPin(string path, string sha256Hex, long length)
	{
		Path = System.IO.Path.GetFullPath(path);
		_sha256 = Convert.FromHexString(sha256Hex ?? "");
		_length = length;
		if (_sha256.Length != 32 || length <= 0)
		{
			throw new InvalidOperationException("组件校验配置无效");
		}
		_stream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	public void Verify()
	{
		lock (_sync)
		{
			_stream.Position = 0;
			if (_stream.Length != _length)
			{
				throw new InvalidOperationException("授权组件长度不匹配");
			}
			using SHA256 sha = SHA256.Create();
			byte[] hash = sha.ComputeHash(_stream);
			if (!CryptographicOperations.FixedTimeEquals(hash, _sha256))
			{
				throw new InvalidOperationException("授权组件哈希不匹配");
			}
		}
	}

	public void Dispose()
	{
		_stream?.Dispose();
	}
}
