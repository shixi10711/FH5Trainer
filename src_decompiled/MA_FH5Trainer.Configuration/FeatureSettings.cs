using System.Collections.Generic;

namespace MA_FH5Trainer.Configuration;

public sealed class FeatureSettings
{
	public bool Enabled { get; set; }

	public List<InputSetting> Values { get; set; } = new List<InputSetting>();

}
