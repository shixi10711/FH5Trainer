namespace MA_FH5Trainer.Cheats;

public sealed record WeatherReading(ulong Address, int PrecipitationType, float Precipitation, float Atmosphere, float Wetness, float Wind, float Storm)
{
	public int Kind => PrecipitationType switch
	{
		1 => (!(Storm > 0.05f)) ? 1 : 2, 
		2 => 3, 
		3 => 4, 
		_ => (Atmosphere > 0.1f) ? 5 : 0, 
	};
}
