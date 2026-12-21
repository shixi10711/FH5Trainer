using System;
using System.Globalization;
using System.Windows.Data;

namespace MA_FH5Trainer.Converters;

public class IntParamConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)values[0];
		checked
		{
			if (num + 1 > values.Length - 1)
			{
				return new object();
			}
			return values[num + 1];
		}
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
