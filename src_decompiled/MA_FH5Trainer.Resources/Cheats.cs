using System;
using System.Collections.Generic;

namespace MA_FH5Trainer.Resources;

public static class Cheats
{
	public static readonly Dictionary<Type, object> g_CachedInstances = new Dictionary<Type, object>();

	public static T GetClass<T>() where T : class
	{
		Type typeFromHandle = typeof(T);
		if (g_CachedInstances.TryGetValue(typeFromHandle, out object value))
		{
			return (T)value;
		}
		T val = Activator.CreateInstance(typeFromHandle) as T;
		g_CachedInstances[typeFromHandle] = val;
		return val;
	}
}
