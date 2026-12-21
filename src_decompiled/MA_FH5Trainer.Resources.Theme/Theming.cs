using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using ControlzEx.Theming;

namespace MA_FH5Trainer.Resources.Theme;

public sealed class Theming : INotifyPropertyChanged
{
	private static readonly Theming Instance = new Theming();

	public bool IsLight { get; private set; }

	public Brush LighterColour { get; private set; } = Brushes.Gray;


	public Brush LightColour { get; private set; } = Brushes.Gray;


	public Brush MainColour { get; private set; } = Brushes.Black;


	public Brush DarkishColour { get; private set; } = Brushes.Black;


	public Brush DarkColour { get; private set; } = Brushes.Black;


	public Brush DarkerColour { get; private set; } = Brushes.Black;


	public Brush MainTextColour { get; private set; } = Brushes.White;


	public Brush LabelTextColour => MainTextColour;

	public Brush DimTextColour { get; private set; } = Brushes.Gray;


	public Brush AccentColour { get; private set; } = Brushes.Coral;


	public Brush BorderColour { get; private set; } = Brushes.Gray;


	public Brush NavHoverColour => LightColour;

	public Brush NavActiveColour => AccentColour;

	public Brush StatusOnlineColour => Brushes.MediumSeaGreen;

	public Brush StatusOfflineColour => DimTextColour;

	public event PropertyChangedEventHandler? PropertyChanged;

	public static Theming GetInstance()
	{
		return Instance;
	}

	public void Apply(bool light)
	{
		IsLight = light;
		MainColour = B(light ? "#F4F6F9" : "#12171D");
		DarkerColour = B(light ? "#FFFFFF" : "#1A2028");
		DarkColour = DarkerColour;
		DarkishColour = B(light ? "#EDF1F5" : "#232B35");
		LightColour = DarkishColour;
		LighterColour = DarkishColour;
		MainTextColour = B(light ? "#252F3D" : "#EDF0F5");
		DimTextColour = B(light ? "#657184" : "#A2ADBB");
		AccentColour = B(light ? "#B94C35" : "#FF896F");
		BorderColour = B(light ? "#DCE2E9" : "#303A46");
		ThemeManager.Current.ChangeTheme(Application.Current, light ? "Light.Blue" : "Dark.Blue");
		ResourceDictionary resources = Application.Current.Resources;
		(string, Brush)[] array = new(string, Brush)[8]
		{
			("AppBg", MainColour),
			("PanelBg", DarkerColour),
			("FieldBg", DarkishColour),
			("TextBrush", MainTextColour),
			("MutedBrush", DimTextColour),
			("AccentBrush", AccentColour),
			("LineBrush", BorderColour),
			("AccentText", B(light ? "#FFFFFF" : "#172028"))
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, Brush) tuple = array[i];
			string item = tuple.Item1;
			Brush item2 = tuple.Item2;
			resources[item] = item2;
		}
		resources["MahApps.Brushes.Accent"] = AccentColour;
		resources["MahApps.Brushes.Highlight"] = AccentColour;
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyInfo.Name));
		}
		static Brush B(string hex)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
			solidColorBrush.Freeze();
			return solidColorBrush;
		}
	}
}
