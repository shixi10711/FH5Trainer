using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace MA_FH5Trainer.Converters;

public class BoolParamConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = values.OfType<bool>().Any((bool b) => b);
		List<string> list = values.OfType<string>().ToList();
		if (list.Count != 2)
		{
			return new object();
		}
		if (!flag)
		{
			return list[1];
		}
		return list[0];
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
