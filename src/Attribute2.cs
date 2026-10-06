using System;

[Attribute6]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
internal sealed class Attribute2 : Attribute
{
	public readonly byte[] byte_0;

	public Attribute2(byte byte_1)
	{
		byte_0 = new byte[1] { byte_1 };
	}

	public Attribute2(byte[] byte_1)
	{
		byte_0 = byte_1;
	}
}
