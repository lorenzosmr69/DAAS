using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

internal sealed class Class99 : IDisposable, Interface6
{
	private sealed class Class100
	{
		public bool bool_0;

		public Interface6 interface6_0;
	}

	private readonly Class399 class399_0;

	private readonly bool bool_0;

	private readonly bool bool_1;

	private readonly int int_0;

	private readonly int int_1;

	private Class100 class100_0;

	private bool bool_2;

	private readonly object object_0 = new object();

	public Class99(bool bool_3, Class399 class399_1, bool bool_4 = false)
	{
		bool_0 = bool_3;
		class399_0 = class399_1;
		bool_1 = bool_4;
		bool_1 = true;
		int int_ = class399_1.method_1().method_1();
		int_0 = smethod_0(int_, bool_3);
		int_1 = smethod_1(int_, bool_3);
	}

	public bool method_0()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_1()
	{
		return int_1;
	}

	private static int smethod_0(int int_2, bool bool_3)
	{
		if (!bool_3)
		{
			return (int_2 + 7) / 8;
		}
		return (int_2 - 1) / 8;
	}

	private static int smethod_1(int int_2, bool bool_3)
	{
		if (!bool_3)
		{
			return (int_2 - 1) / 8;
		}
		return (int_2 + 7) / 8;
	}

	public int imethod_2(byte[] byte_0, int int_2, int int_3, byte[] byte_1, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		method_2();
		Class100 @class = class100_0;
		try
		{
			return @class.interface6_0.imethod_2(byte_0, int_2, int_3, byte_1, int_4, randomNumberGenerator_0);
		}
		catch when (@class.bool_0)
		{
			method_1();
			@class = class100_0;
			return @class.interface6_0.imethod_2(byte_0, int_2, int_3, byte_1, int_4, randomNumberGenerator_0);
		}
	}

	private void method_1()
	{
		lock (object_0)
		{
			Class100 @class = class100_0;
			if (!@class.bool_0)
			{
				return;
			}
			try
			{
				if (@class.interface6_0 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			catch
			{
			}
			Interface6 @interface = vmethod_0(bool_0, class399_0);
			if (@interface == null)
			{
				throw new InvalidOperationException();
			}
			class100_0 = new Class100
			{
				bool_0 = false,
				interface6_0 = @interface
			};
		}
	}

	private void method_2()
	{
		if (bool_2)
		{
			return;
		}
		lock (object_0)
		{
			if (bool_2)
			{
				return;
			}
			Interface6 interface6_;
			if (!bool_1 && (interface6_ = vmethod_1(bool_0, class399_0)) != null)
			{
				class100_0 = new Class100
				{
					bool_0 = true,
					interface6_0 = interface6_
				};
			}
			else
			{
				interface6_ = vmethod_0(bool_0, class399_0);
				if (interface6_ == null)
				{
					throw new InvalidOperationException();
				}
				class100_0 = new Class100
				{
					bool_0 = false,
					interface6_0 = interface6_
				};
			}
			bool_2 = true;
		}
	}

	protected Interface6 vmethod_0(bool bool_3, Class399 class399_1)
	{
		return new Class238(bool_3, class399_1);
	}

	protected Interface6 vmethod_1(bool bool_3, Class399 class399_1)
	{
		return Class372.smethod_0(bool_3, class399_1);
	}

	public void Dispose()
	{
		if (class100_0?.interface6_0 is IDisposable disposable)
		{
			disposable.Dispose();
			class100_0 = null;
		}
	}
}
