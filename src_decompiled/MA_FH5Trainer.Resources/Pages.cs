using System;
using System.Collections.Generic;

namespace MA_FH5Trainer.Resources;

public abstract class Pages
{
	private static readonly Dictionary<Type, object> CachedInstances = new Dictionary<Type, object>();

	public static void Clear()
	{
		foreach (KeyValuePair<Type, object> cachedInstance in CachedInstances)
		{
			CachedInstances.Remove(cachedInstance.Key);
		}
	}

	public static object GetPage(Type pageType)
	{
		if (CachedInstances.TryGetValue(pageType, out object value))
		{
			return value;
		}
		object obj = Activator.CreateInstance(pageType);
		CachedInstances[pageType] = obj;
		return obj;
	}
}
