using System;
using System.Collections.Generic;

internal sealed class Class533
{
	private object object_0 = new object();

	private Dictionary<Class361, Class261> dictionary_0;

	internal Class261 method_0(Class361 class361_0)
	{
		if (class361_0 == null)
		{
			throw new ArgumentNullException();
		}
		lock (object_0)
		{
			if (dictionary_0 == null)
			{
				dictionary_0 = new Dictionary<Class361, Class261>();
			}
			if (!dictionary_0.TryGetValue(class361_0, out var value))
			{
				value = new Class261(class361_0);
				dictionary_0[class361_0] = value;
			}
			return value;
		}
	}
}
