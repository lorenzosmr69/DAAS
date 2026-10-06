using System;
using System.Diagnostics;
using System.Threading;

internal static class Class468
{
	internal sealed class Class469 : Interface3<int>, Interface2<int>, Interface1, Interface5, Interface7
	{
		private int int_0;

		private int int_1;

		private int int_2;

		private int int_3;

		[DebuggerHidden]
		public Class469(int int_4)
		{
			int_0 = int_4;
			int_2 = Thread.CurrentThread.ManagedThreadId;
		}

		[DebuggerHidden]
		void Interface7.imethod_0()
		{
		}

		private bool imethod_0()
		{
			switch (int_0)
			{
			default:
				return false;
			case 1:
				int_0 = -1;
				int_3 += int_3;
				if (int_3 == 64)
				{
					int_3 = 5;
				}
				break;
			case 0:
				int_0 = -1;
				int_3 = 1;
				break;
			}
			int_1 = int_3;
			int_0 = 1;
			return true;
		}

		bool Interface1.imethod_0()
		{
			//ILSpy generated this explicit interface implementation from .override directive in imethod_0
			return this.imethod_0();
		}

		[DebuggerHidden]
		int Interface2<int>.imethod_3()
		{
			return int_1;
		}

		[DebuggerHidden]
		void Interface1.imethod_2()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		object Interface1.imethod_1()
		{
			return int_1;
		}

		[DebuggerHidden]
		Interface2<int> Interface3<int>.GetEnumerator()
		{
			if (int_0 == -2 && int_2 == Thread.CurrentThread.ManagedThreadId)
			{
				int_0 = 0;
				return this;
			}
			return new Class469(0);
		}

		[DebuggerHidden]
		Interface1 Interface5.imethod_0()
		{
			return ((Interface3<int>)this).GetEnumerator();
		}
	}

	internal sealed class Class470 : Interface3<int>, Interface2<int>, Interface1, Interface5, Interface7
	{
		private int int_0;

		private int int_1;

		private int int_2;

		private int int_3;

		public int int_4;

		private int int_5;

		private int int_6;

		private Interface2<int> interface2_0;

		private int int_7;

		[DebuggerHidden]
		public Class470(int int_8)
		{
			int_0 = int_8;
			int_2 = Thread.CurrentThread.ManagedThreadId;
		}

		[DebuggerHidden]
		void Interface7.imethod_0()
		{
			int num = int_0;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					method_0();
				}
			}
		}

		private bool imethod_0()
		{
			bool result;
			try
			{
				switch (int_0)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 1:
					int_0 = -3;
					int_3--;
					if (int_3 != 0)
					{
						int num = int_6;
						int_6 = (num + int_5 + int_3) ^ (-1358275320 + int_7);
						int_5 = num;
						break;
					}
					result = false;
					method_0();
					goto end_IL_0000;
				case 0:
					int_0 = -1;
					int_5 = 0;
					int_6 = 1;
					interface2_0 = ((Interface3<int>)new Class469(-2)).GetEnumerator();
					int_0 = -3;
					break;
				}
				if (!((Interface1)interface2_0).imethod_0())
				{
					method_0();
					interface2_0 = null;
					result = false;
				}
				else
				{
					int_7 = interface2_0.imethod_3();
					int_1 = int_6;
					int_0 = 1;
					result = true;
				}
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((Interface7)this).imethod_0();
				throw;
			}
			return result;
		}

		bool Interface1.imethod_0()
		{
			//ILSpy generated this explicit interface implementation from .override directive in imethod_0
			return this.imethod_0();
		}

		private void method_0()
		{
			int_0 = -1;
			if (interface2_0 != null)
			{
				((Interface7)interface2_0).imethod_0();
			}
		}

		[DebuggerHidden]
		int Interface2<int>.imethod_3()
		{
			return int_1;
		}

		[DebuggerHidden]
		void Interface1.imethod_2()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		object Interface1.imethod_1()
		{
			return int_1;
		}

		[DebuggerHidden]
		Interface2<int> Interface3<int>.GetEnumerator()
		{
			Class470 @class;
			if (int_0 == -2 && int_2 == Thread.CurrentThread.ManagedThreadId)
			{
				int_0 = 0;
				@class = this;
			}
			else
			{
				@class = new Class470(0);
			}
			@class.int_3 = int_4;
			return @class;
		}

		[DebuggerHidden]
		Interface1 Interface5.imethod_0()
		{
			return ((Interface3<int>)this).GetEnumerator();
		}
	}

	internal sealed class Class471 : Interface3<int>, Interface2<int>, Interface1, Interface5, Interface7
	{
		private int int_0;

		private int int_1;

		private int int_2;

		private int int_3;

		public int int_4;

		private int int_5;

		private Interface2<int> interface2_0;

		[DebuggerHidden]
		public Class471(int int_6)
		{
			int_0 = int_6;
			int_2 = Thread.CurrentThread.ManagedThreadId;
		}

		[DebuggerHidden]
		void Interface7.imethod_0()
		{
			int num = int_0;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					method_0();
				}
			}
		}

		private bool imethod_0()
		{
			bool result;
			try
			{
				switch (int_0)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 1:
					int_0 = -3;
					if (int_5 != 0)
					{
						break;
					}
					result = false;
					method_0();
					goto end_IL_0000;
				case 0:
				{
					int_0 = -1;
					int_5 = 7;
					int num = int_3;
					interface2_0 = ((Interface3<int>)new Class470(-2)
					{
						int_4 = num
					}).GetEnumerator();
					int_0 = -3;
					break;
				}
				}
				if (!((Interface1)interface2_0).imethod_0())
				{
					method_0();
					interface2_0 = null;
					result = false;
				}
				else
				{
					int num2 = interface2_0.imethod_3() ^ int_3;
					if ((num2 & 3) == 0)
					{
						num2 ^= 0x778BF18C;
					}
					int num3 = int_5 - 1;
					int_5 = num3;
					if ((num2 & 0xF) == 0)
					{
						num2 ^= -1189707964;
					}
					int_1 = num2;
					int_0 = 1;
					result = true;
				}
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((Interface7)this).imethod_0();
				throw;
			}
			return result;
		}

		bool Interface1.imethod_0()
		{
			//ILSpy generated this explicit interface implementation from .override directive in imethod_0
			return this.imethod_0();
		}

		private void method_0()
		{
			int_0 = -1;
			if (interface2_0 != null)
			{
				((Interface7)interface2_0).imethod_0();
			}
		}

		[DebuggerHidden]
		int Interface2<int>.imethod_3()
		{
			return int_1;
		}

		[DebuggerHidden]
		void Interface1.imethod_2()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		object Interface1.imethod_1()
		{
			return int_1;
		}

		[DebuggerHidden]
		Interface2<int> Interface3<int>.GetEnumerator()
		{
			Class471 @class;
			if (int_0 == -2 && int_2 == Thread.CurrentThread.ManagedThreadId)
			{
				int_0 = 0;
				@class = this;
			}
			else
			{
				@class = new Class471(0);
			}
			@class.int_3 = int_4;
			return @class;
		}

		[DebuggerHidden]
		Interface1 Interface5.imethod_0()
		{
			return ((Interface3<int>)this).GetEnumerator();
		}
	}
}
