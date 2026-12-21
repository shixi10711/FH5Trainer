using System;
using System.Globalization;
using System.Windows.Data;
using MA_FH5Trainer.Resources;

namespace MA_FH5Trainer.Converters;

public class InstanceEqualsConverter : IValueConverter
{
	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return ((Type)parameter).IsInstanceOfType(value);
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return Binding.DoNothing;
		}
		return Pages.GetPage((Type)parameter);
	}
}
