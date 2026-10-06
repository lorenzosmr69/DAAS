using System;

internal sealed class Class399
{
	private readonly bool bool_0;

	private readonly Class157 class157_0;

	private readonly Class157 class157_1;

	public Class399(bool bool_1, Class157 class157_2, Class157 class157_3)
	{
		if (class157_2 == null)
		{
			throw new ArgumentNullException(Class439.smethod_0(-435406206));
		}
		if (class157_3 == null)
		{
			throw new ArgumentNullException(Class439.smethod_0(-435406180));
		}
		bool_0 = bool_1;
		class157_0 = class157_2;
		class157_1 = class157_3;
	}

	public bool method_0()
	{
		return bool_0;
	}

	public Class157 method_1()
	{
		return class157_0;
	}

	public Class157 method_2()
	{
		return class157_1;
	}
}
