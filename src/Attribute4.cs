using System;

[AttributeUsage(AttributeTargets.Module, AllowMultiple = false, Inherited = false)]
[Attribute6]
internal sealed class Attribute4 : Attribute
{
	public readonly int int_0;

	public Attribute4(int int_1)
	{
		int_0 = int_1;
	}
}
