using System.Collections.Generic;

namespace MA_FH5Trainer.Configuration;

public sealed class SavedSettings
{
	public int SchemaVersion { get; set; } = 1;


	public bool LightTheme { get; set; }

	public Dictionary<string, FeatureSettings> Features { get; set; } = new Dictionary<string, FeatureSettings>();


	public Dictionary<string, ShortcutSettings> Hotkeys { get; set; } = new Dictionary<string, ShortcutSettings>();


	public RadarSettings Radar { get; set; } = new RadarSettings();

}
