using System;
using System.Collections.Generic;
using System.Collections.Specialized;

public static class GClass27
{
	public static NameValueCollection smethod_0<TKey, TValue>(this IDictionary<TKey, TValue> idictionary_0)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		foreach (KeyValuePair<TKey, TValue> item in idictionary_0)
		{
			string value = string.Empty;
			if (item.Value != null)
			{
				value = item.Value.ToString();
			}
			nameValueCollection.Add(item.Key.ToString(), value);
		}
		return nameValueCollection;
	}

	public static long smethod_1()
	{
		return (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
	}
}
