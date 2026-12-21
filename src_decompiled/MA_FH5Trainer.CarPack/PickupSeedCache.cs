using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MA_FH5Trainer.CarPack;

internal sealed class PickupSeedCache
{
	private sealed record Entry(int Schema, int Pid, long StartedTicks, int ExpectedCount, ulong[] Seeds);

	private readonly string _path;

	public PickupSeedCache(string path)
	{
		_path = path;
	}

	public PickupSeedSnapshot Load(int pid, long startedTicks)
	{
		try
		{
			if (pid <= 0 || startedTicks <= 0)
			{
				return Empty("identity_unavailable");
			}
			if (!File.Exists(_path))
			{
				return Empty("no_file");
			}
			using FileStream fileStream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			if (fileStream.Length > 32768)
			{
				return Empty("oversized");
			}
			Entry entry = JsonSerializer.Deserialize<Entry>(fileStream);
			bool flag = entry == null || entry.Schema != 1 || entry.Seeds == null || entry.Seeds.Length > 64;
			if (!flag)
			{
				int expectedCount = entry.ExpectedCount;
				bool flag2 = ((expectedCount < 0 || expectedCount > 1024) ? true : false);
				flag = flag2;
			}
			if (flag || entry.Seeds.Any((ulong a) => !Valid(a) || (a & 0xFFFF) != 0))
			{
				return Empty("invalid");
			}
			if (entry.Pid != pid || entry.StartedTicks != startedTicks)
			{
				return Empty("process_changed");
			}
			return new PickupSeedSnapshot(entry.Seeds.Distinct().Order().ToArray(), entry.ExpectedCount, "hit");
		}
		catch
		{
			return Empty("unavailable_or_corrupt");
		}
		static PickupSeedSnapshot Empty(string why)
		{
			return new PickupSeedSnapshot(Array.Empty<ulong>(), 0, why);
		}
	}

	public bool Save(int pid, long startedTicks, IEnumerable<ulong> seeds, int expectedCount)
	{
		string text = null;
		try
		{
			if (pid <= 0 || startedTicks <= 0)
			{
				return false;
			}
			ulong[] array = (from a in seeds.Where(Valid)
				select a & 0xFFFFFFFFFFFF0000uL).Distinct().Order().Take(64)
				.ToArray();
			if (array.Length == 0)
			{
				return false;
			}
			string directoryName = Path.GetDirectoryName(_path);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			text = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
			File.WriteAllText(text, JsonSerializer.Serialize(new Entry(1, pid, startedTicks, Math.Clamp(expectedCount, 0, 1024), array)));
			File.Move(text, _path, overwrite: true);
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (text != null)
			{
				try
				{
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
				catch
				{
				}
			}
		}
	}

	private static bool Valid(ulong a)
	{
		if (a >= 65536)
		{
			return a < 140737488355327L;
		}
		return false;
	}
}
