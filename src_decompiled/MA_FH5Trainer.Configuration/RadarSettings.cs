namespace MA_FH5Trainer.Configuration;

public sealed class RadarSettings
{
	public bool Running { get; set; }

	public bool Map { get; set; } = true;


	public bool Radar { get; set; } = true;


	public bool Heading { get; set; } = true;


	public int Minimum { get; set; } = 1;


	public int Maximum { get; set; } = 10;


	public int Range { get; set; } = 1500;


	public int Port { get; set; } = 8000;


	public ShortcutSettings MapKey { get; set; } = new ShortcutSettings("F8", "None");


	public ShortcutSettings RadarKey { get; set; } = new ShortcutSettings("F9", "None");

}
