using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace MA_FH5Trainer.Configuration;

public sealed class SettingsStore
{
	[CompilerGenerated]
	private string _003Cpath_003EP;

	public string? Error { get; private set; }

	public SettingsStore(string path)
	{
		_003Cpath_003EP = path;
	}

	public SavedSettings? Load()
	{
		Error = null;
		if (!File.Exists(_003Cpath_003EP))
		{
			return null;
		}
		try
		{
			if (new FileInfo(_003Cpath_003EP).Length > 2097152)
			{
				throw new InvalidDataException("配置文件过大");
			}
			SavedSettings savedSettings = JsonSerializer.Deserialize<SavedSettings>(File.ReadAllText(_003Cpath_003EP)) ?? throw new InvalidDataException("配置为空");
			if (savedSettings.SchemaVersion != 1 || savedSettings.Features == null || savedSettings.Hotkeys == null || savedSettings.Radar == null)
			{
				throw new InvalidDataException("不支持的配置格式");
			}
			if (savedSettings.Features.TryGetValue("weather", out FeatureSettings value) && value?.Values?.FirstOrDefault()?.Kind != "choice")
			{
				savedSettings.Features.Remove("weather");
			}
			return savedSettings;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
		{
			Error = ex.Message;
			return null;
		}
	}

	public void Save(SavedSettings settings)
	{
		string fullPath = Path.GetFullPath(_003Cpath_003EP);
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		string text = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllText(text, JsonSerializer.Serialize(settings, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
			File.Move(text, fullPath, overwrite: true);
			Error = null;
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}
}
