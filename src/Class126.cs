using System;

internal sealed class Class126
{
	public delegate void Delegate0(byte[] byte_0);

	public byte[] byte_0;

	private int int_0;

	public int int_1;

	private int int_2;

	private int int_3 = -1;

	public Delegate0 delegate0_0;

	private int int_4;

	public Class126()
	{
		byte_0 = new byte[8192];
	}

	public void method_0(int int_5)
	{
		int_1 += int_5;
		while (int_0 < int_1)
		{
			switch (int_4)
			{
			case 0:
				if (byte_0[int_0] == 61)
				{
					int_4 = 1;
				}
				break;
			case 1:
				int_4 = ((byte_0[int_0] == 35) ? 2 : 0);
				break;
			case 2:
				if (byte_0[int_0] == 61)
				{
					int_3 = int_0;
					method_1();
					int_3 = -1;
					int_2 = int_0 + 1;
					if (int_2 == 8192)
					{
						int_2 = 0;
					}
					int_4 = 0;
				}
				else
				{
					int_4 = 0;
				}
				break;
			}
			if (8192 == int_1)
			{
				int_1 = 0;
				int_0 = 0;
			}
			int_0++;
		}
	}

	private void method_1()
	{
		if (int_3 < int_2)
		{
			int num = 8192 - int_2;
			byte[] destinationArray = new byte[num + int_3];
			Array.Copy(byte_0, int_2, destinationArray, 0, num);
			Array.Copy(byte_0, 0, destinationArray, num, int_3);
			delegate0_0(destinationArray);
		}
		else
		{
			int num2 = int_3 - int_2;
			byte[] destinationArray2 = new byte[num2 + 1];
			Array.Copy(byte_0, int_2, destinationArray2, 0, num2 + 1);
			delegate0_0(destinationArray2);
		}
	}
}
