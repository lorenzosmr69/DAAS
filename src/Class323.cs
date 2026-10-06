using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal static class Class323
{
	private delegate void Delegate25(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0);

	private static readonly Delegate25 delegate25_0 = RuntimeHelpers.InitializeArray;

	public static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		if (Class141.smethod_0())
		{
			_ = FieldInfo.GetFieldFromHandle(runtimeFieldHandle_0).MetadataToken;
		}
		delegate25_0(array_0, runtimeFieldHandle_0);
	}
}
