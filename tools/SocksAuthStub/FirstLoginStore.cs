using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SocksAuth;

/// <summary>记录"某张卡密在本机的首次成功登录时间"。</summary>
public sealed class FirstLoginStore
{
	private readonly string _directory;

	public FirstLoginStore(string directory)
	{
		_directory = directory;
	}

	public DateTimeOffset RecordSuccessfulLogin(string card, DateTimeOffset now)
	{
		DateTimeOffset? existing = LoadFirstUse(card);
		if (existing.HasValue)
		{
			return existing.Value;
		}
		Directory.CreateDirectory(_directory);
		string file = Path.Combine(_directory, Hash(card) + ".dat");
		string tmp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
		File.WriteAllText(tmp, now.ToString("O", CultureInfo.InvariantCulture), new UTF8Encoding(false));
		File.Move(tmp, file, true);
		return now;
	}

	public DateTimeOffset? LoadFirstUse(string card)
	{
		try
		{
			string file = Path.Combine(_directory, Hash(card) + ".dat");
			if (!File.Exists(file))
			{
				return null;
			}
			if (new FileInfo(file).Length > 128)
			{
				return null;
			}
			string text = File.ReadAllText(file);
			if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset value))
			{
				return value;
			}
			return null;
		}
		catch (IOException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
	}

	/// <summary>读取本机最近一次成功登录的时间（供授权信息展示）。</summary>
	public static DateTimeOffset? LoadFirstUse()
	{
		string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "first-logins");
		try
		{
			if (!Directory.Exists(dir))
			{
				return null;
			}
			string[] files = Directory.GetFiles(dir, "*.dat");
			if (files.Length == 0)
			{
				return null;
			}
			DateTimeOffset? best = null;
			foreach (string file in files)
			{
				try
				{
					string text = File.ReadAllText(file);
					if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset value))
					{
						if (!best.HasValue || value < best.Value)
						{
							best = value;
						}
					}
				}
				catch (IOException)
				{
				}
			}
			return best;
		}
		catch (IOException)
		{
			return null;
		}
	}

	private static string Hash(string card)
	{
		using SHA256 sha = SHA256.Create();
		return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(card ?? ""))).ToLowerInvariant();
	}
}
