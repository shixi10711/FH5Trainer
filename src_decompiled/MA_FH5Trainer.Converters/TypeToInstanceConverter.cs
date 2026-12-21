using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace MA_FH5Trainer.Converters;

public class TypeToInstanceConverter : IValueConverter
{
	private readonly Dictionary<Type, object> CachedInstances = new Dictionary<Type, object>();

	private object GetPage(Type pageType)
	{
		if (CachedInstances.TryGetValue(pageType, out object value))
		{
			return value;
		}
		try
		{
			object obj = Activator.CreateInstance(pageType);
			CachedInstances[pageType] = obj;
			return obj;
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Failed to create instance of type " + pageType.FullName + ": " + ex.Message, ex);
		}
	}

	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		try
		{
			if (!(parameter is Type pageType))
			{
				throw new InvalidOperationException("Parameter must be a Type, but got " + (parameter?.GetType().FullName ?? "null"));
			}
			return GetPage(pageType);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Error in TypeToInstanceConverter.Convert: " + ex.Message, ex);
		}
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
