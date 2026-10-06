public static class GClass86
{
	public static bool smethod_0(int int_0, int int_1)
	{
		if (int_0 != 0 && int_1 != 0)
		{
			if (int_0 == int_1)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool smethod_1(long long_0, long long_1)
	{
		if (long_0 != 0L && long_1 != 0L)
		{
			if (long_0 == long_1)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool smethod_2(string string_0, string string_1)
	{
		if (!(string_0 == string.Empty) && !(string_1 == string.Empty))
		{
			if (string_0 == string_1)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
