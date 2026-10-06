using System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
[Attribute6]
internal sealed class Attribute1 : Attribute
{
	public readonly byte byte_0;

	public Attribute1(byte byte_1)
	{
		byte_0 = byte_1;
	}
}
