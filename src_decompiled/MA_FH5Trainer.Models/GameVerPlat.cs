namespace MA_FH5Trainer.Models;

public class GameVerPlat
{
	public enum GameType : ushort
	{
		None,
		Fh5
	}

	private static GameVerPlat _instance;

	public string Name { get; set; }

	public string Platform { get; set; }

	public string Update { get; set; }

	public GameType Type { get; set; }

	public GameVerPlat(string name, string platform, string update, GameType type)
	{
		Name = name;
		Platform = platform;
		Update = update;
		Type = type;
	}

	public static GameVerPlat GetInstance()
	{
		if (_instance != null)
		{
			return _instance;
		}
		_instance = new GameVerPlat();
		return _instance;
	}

	private GameVerPlat()
		: this(string.Empty, string.Empty, string.Empty, GameType.None)
	{
	}
}
