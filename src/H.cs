using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using DAAS.Strategies;
using DAAS.Strategies.BrightDuo;
using DAAS.Strategies.BrightTrio;
using DAAS.Strategies.Hedge;
using DAAS.Strategies.HybridHedge;
using DAAS.Strategies.HybridHedgeCL;
using DAAS.Strategies.LPooling;
using DAAS.Strategies.Lock;
using DAAS.Strategies.MultiHedge;
using DAAS.Strategies.OneLeg;
using DAAS.Strategies.OneLegMartingale;
using DAAS.Strategies.Statistical;
using DAAS.Strategies.Triangular;
using FIX_API_Library;
using FXCommonObjects;
using Lec787cf62814252c91aa0f65LaLa895;
using MT4ConnectorClass;
using MT5ConnectorClass;
using Microsoft.Win32;
using TradingAPI.MT4Server;
using mtapi.mt5;
using ns0;

public sealed partial class MainForm : Form
{
	private sealed class Class702
	{
		public string string_0;

		internal bool method_0(object object_0)
		{
			return GClass10.smethod_0(object_0).label == string_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct139 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

		public global::MainForm h_0;

		private void MoveNext()
		{
			global::MainForm h = h_0;
			try
			{
				if (MessageBox.Show(Class439.smethod_0(-435385874), h.gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					h.gclass48_0.method_0(Class439.smethod_0(-435385976), Class439.smethod_0(-435385960));
					Task.Run((Func<Task>)h.method_68);
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncVoidMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncVoidMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class Class703
	{
		public global::MainForm h_0;

		public int int_0;

		public Predicate<SessionCombination> predicate_0;

		public Predicate<SessionCombination> predicate_1;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.rightSessionName == h_0.list_0[int_0].SessionName;
		}

		internal bool method_1(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.leftSessionName == h_0.list_0[int_0].SessionName;
		}
	}

	private sealed class Class704
	{
		public string string_0;

		internal bool method_0(string string_1)
		{
			return Path.GetFileName(string_1).Contains(string_0);
		}
	}

	private sealed class Class705
	{
		public FXSession fxsession_0;

		internal void method_0()
		{
			(fxsession_0.QuotesSession as GInterface0).Disconnect();
			if (fxsession_0.QuotesSession != fxsession_0.TradeSession)
			{
				(fxsession_0.TradeSession as GInterface0).Disconnect();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct140 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder_0;

		public FXSession fxsession_0;

		public global::MainForm h_0;

		private void MoveNext()
		{
			global::MainForm h = h_0;
			bool result;
			try
			{
				GClass28 gClass;
				TradingAPI.MT4Server.Order[] array;
				if ((fxsession_0.QuotesSession as GInterface0).Status != 0)
				{
					result = true;
				}
				else
				{
					if (fxsession_0.quoteConnectionType != SessionType.MT4)
					{
						goto IL_0242;
					}
					gClass = fxsession_0.QuotesSession as GClass28;
					array = null;
					if (gClass.mt4ConnectionType_0 != 0)
					{
						goto IL_0078;
					}
					QuoteClient quoteClient_ = gClass.quoteClient_0;
					if (quoteClient_ != null && quoteClient_.Connected)
					{
						array = quoteClient_.GetOpenedOrders();
						goto IL_0078;
					}
					result = false;
				}
				goto end_IL_0008;
				IL_0242:
				if (fxsession_0.quoteConnectionType != SessionType.MT5)
				{
					goto IL_045a;
				}
				GClass31 gClass2 = fxsession_0.QuotesSession as GClass31;
				if (gClass2.mt5ConnectionType_0 != MT5ConnectionType.Direct)
				{
					result = false;
				}
				else if (gClass2.mt5API_0 == null)
				{
					result = false;
				}
				else if (!gClass2.mt5API_0.Connected)
				{
					result = false;
				}
				else
				{
					mtapi.mt5.Order[] openedOrders = gClass2.mt5API_0.GetOpenedOrders();
					if (openedOrders == null)
					{
						result = false;
					}
					else
					{
						int tickCount = Environment.TickCount;
						if (openedOrders.Length != 0)
						{
							gClass2.WriteToLog(Class439.smethod_0(-435386666));
							while ((openedOrders = gClass2.mt5API_0.GetOpenedOrders()).Length != 0)
							{
								long ticket = openedOrders[0].Ticket;
								try
								{
									double price = ((openedOrders[0].OrderType == OrderType.Buy) ? gClass2.mt5API_0.GetQuote(openedOrders[0].Symbol).Ask : gClass2.mt5API_0.GetQuote(openedOrders[0].Symbol).Bid);
									mtapi.mt5.Order order = gClass2.mt5API_0.OrderClose(openedOrders[0].Ticket, openedOrders[0].Symbol, price, openedOrders[0].Lots, openedOrders[0].OrderType, 100uL);
									if (order != null)
									{
										gClass2.WriteToLog(Class439.smethod_0(-435386702) + order.Ticket + Class439.smethod_0(-435386737));
									}
								}
								catch (Exception ex)
								{
									gClass2.WriteToLog(Class439.smethod_0(-435386723) + ticket + Class439.smethod_0(-435386754) + ex.Message);
								}
								if (Environment.TickCount - tickCount <= 60000)
								{
									Thread.Sleep(1000);
									continue;
								}
								h.gclass48_0.method_0(fxsession_0.SessionName, string.Format(Class439.smethod_0(-435386802), openedOrders.Length));
								break;
							}
							h.gclass48_0.method_0(fxsession_0.SessionName, Class439.smethod_0(-435386867));
							goto IL_045a;
						}
						result = true;
					}
				}
				goto end_IL_0008;
				IL_0078:
				if (gClass.mt4ConnectionType_0 != MT4ConnectionType.Terminal)
				{
					goto IL_00c9;
				}
				if (gClass.gclass50_0 == null)
				{
					result = false;
				}
				else
				{
					if (gClass.gclass50_0.gclass39_0 != null && gClass.gclass50_0.gclass39_0.bool_0)
					{
						array = gClass.gclass50_0.gclass39_0.method_0();
						goto IL_00c9;
					}
					result = false;
				}
				goto end_IL_0008;
				IL_00c9:
				if (array.Length != 0)
				{
					gClass.WriteToLog(Class439.smethod_0(-435386666));
					int tickCount2 = Environment.TickCount;
					while ((array = gClass.quoteClient_0.GetOpenedOrders()).Length != 0)
					{
						int ticket2 = array[0].Ticket;
						try
						{
							double price2 = ((array[0].Type == Op.Buy) ? gClass.quoteClient_0.GetQuote(array[0].Symbol).Ask : gClass.quoteClient_0.GetQuote(array[0].Symbol).Bid);
							TradingAPI.MT4Server.Order order2 = gClass.orderClient_0.OrderClose(array[0].Symbol, array[0].Ticket, array[0].Lots, price2, 100);
							if (order2 != null)
							{
								gClass.WriteToLog(Class439.smethod_0(-435386702) + order2.Ticket + Class439.smethod_0(-435386737));
							}
						}
						catch (Exception ex2)
						{
							gClass.WriteToLog(Class439.smethod_0(-435386723) + ticket2 + Class439.smethod_0(-435386754) + ex2.Message);
						}
						if (Environment.TickCount - tickCount2 <= 60000)
						{
							Thread.Sleep(1000);
							continue;
						}
						h.gclass48_0.method_0(fxsession_0.SessionName, string.Format(Class439.smethod_0(-435386802), array.Length));
						break;
					}
					h.gclass48_0.method_0(fxsession_0.SessionName, Class439.smethod_0(-435386867));
					goto IL_0242;
				}
				result = true;
				goto end_IL_0008;
				IL_045a:
				result = true;
				end_IL_0008:;
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Serializable]
	private sealed class Class706
	{
		public static readonly Class706 class706_0 = new Class706();

		public static Func<string, bool> func_0;

		public static EventHandler eventHandler_0;

		public static Func<FXSession, bool> func_1;

		public static Func<FXSession, bool> func_2;

		public static Action<GClass47> action_0;

		public static Action<GClass47> action_1;

		internal bool method_0(string string_0)
		{
			if (!string_0.Contains(Class439.smethod_0(-435386554)))
			{
				return string_0.Contains(Class439.smethod_0(-435386538));
			}
			return true;
		}

		internal void method_1(object sender, EventArgs e)
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = Class439.smethod_0(-435386592),
				UseShellExecute = true
			});
		}

		internal bool method_2(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == Class439.smethod_0(-435386622);
		}

		internal bool method_3(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == Class439.smethod_0(-435386602);
		}

		internal void method_4(GClass47 gclass47_0)
		{
			gclass47_0.Enabled = true;
		}

		internal void method_5(GClass47 gclass47_0)
		{
			gclass47_0.Enabled = true;
		}
	}

	private sealed class Class707
	{
		public string string_0;

		internal void method_0()
		{
			try
			{
				MessageBox.Show(string_0);
			}
			catch
			{
			}
		}
	}

	private sealed class Class708
	{
		public FXSession fxsession_0;

		public global::MainForm h_0;

		internal void method_0()
		{
			(fxsession_0.QuotesSession as GInterface0).Connect();
			if (fxsession_0.QuotesSession != fxsession_0.TradeSession)
			{
				(fxsession_0.TradeSession as GInterface0).Connect();
			}
			fxsession_0.ping = GClass30.smethod_15((h_0.fxsession_0.QuotesSession as GInterface0).Host);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct141 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public global::MainForm h_0;

		private List<FXSession>.Enumerator enumerator_0;

		private TaskAwaiter<bool> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			global::MainForm h = h_0;
			try
			{
				if (num != 0)
				{
					enumerator_0 = h.list_0.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0044;
					}
					TaskAwaiter<bool> awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<bool>);
					num = -1;
					int_0 = -1;
					goto IL_0073;
					IL_0044:
					if (enumerator_0.MoveNext())
					{
						FXSession current = enumerator_0.Current;
						awaiter = h.method_61(current).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 0;
							int_0 = 0;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0073;
					}
					goto end_IL_0023;
					IL_0073:
					awaiter.GetResult();
					goto IL_0044;
					end_IL_0023:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator_0).Dispose();
					}
				}
				enumerator_0 = default(List<FXSession>.Enumerator);
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class Class709
	{
		public FXSession fxsession_0;

		internal void method_0()
		{
			Thread.Sleep(1000);
			(fxsession_0.QuotesSession as GInterface0).Connect();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct142 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public global::MainForm h_0;

		public string string_0;

		public string string_1;

		private void MoveNext()
		{
			global::MainForm h = h_0;
			try
			{
				h.Telegram_SendAlert(string_1);
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class Class710
	{
		public List<object> list_0;

		internal bool method_0(object object_0)
		{
			return list_0.Contains(object_0);
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	public delegate void GDelegate12(string string_0, string string_1, string string_2, string string_3, StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2);

	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	public delegate void otpRef(string u, string s, string h, StringBuilder r);

	public string string_0 = Class439.smethod_0(-435385995);

	private string string_1 = string.Empty;

	private string string_2 = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20296".Replace("\u2029", "")), bool_0: true);

	private bool bool_0;

	public static string string_3 = Class439.smethod_0(-435385579);

	public string string_4 = string.Empty;

	private List<FXSession> list_0;

	private FXSession fxsession_0;

	private string string_5 = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20297".Replace("\u2029", "")), bool_0: true);

	private string string_6 = Class439.smethod_0(-435386056);

	private string string_7 = Class439.smethod_0(-435386084);

	private GForm27 gform27_0;

	private GClass48 gclass48_0 = new GClass48();

	private GForm16 gform16_0;

	private List<object> list_1 = new List<object>();

	private string string_8 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + Class439.smethod_0(-435386117);

	private GClass88 gclass88_0 = new GClass88();

	private List<GClass16> list_2 = new List<GClass16>();

	public GClass81 gclass81_0;

	public GClass32 gclass32_0;

	public List<PendingAlert> list_3 = new List<PendingAlert>();

	public GClass57 gclass57_0 = new GClass57();

	private GClass90 gclass90_0 = new GClass90();

	private InterfaceLanguage interfaceLanguage_0;

	public string string_9 = string.Empty;

	public string string_10 = string.Empty;

	public string string_11 = Class439.smethod_0(-435386124);

	private Rectangle rectangle_0;

	private int int_0 = -1;

	private int int_1 = -1;

	private int int_2 = 5;

	private DateTime dateTime_0 = DateTime.Now;

	private List<GClass91> list_4 = new List<GClass91>();

	private int int_3 = 60;

	private DateTime dateTime_1 = DateTime.Now;

	private DateTime dateTime_2 = DateTime.Now;

	private DateTime dateTime_3 = DateTime.Now;

	public string string_12 = string.Empty;

	private string string_13 = string.Empty;

	private string string_14 = string.Empty;

	private int int_4 = 100000;

	private TcpClient tcpClient_0;

	private static readonly Encoding encoding_0 = Encoding.UTF8;

	private static string string_15 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + Class439.smethod_0(-435385607);

	private IContainer icontainer_0;

	private MenuStrip menuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private Panel panel_0;

	public DataGridView dataGridView_0;

	private Panel panel_1;

	private Panel panel_2;

	private Button button_0;

	private Button button_1;

	private System.Windows.Forms.Timer timer_0;

	private Splitter splitter_0;

	private Panel panel_3;

	private Splitter splitter_1;

	private Panel panel_4;

	private Panel panel_5;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private ToolStripMenuItem toolStripMenuItem_12;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private ToolStripMenuItem toolStripMenuItem_15;

	private ToolStripMenuItem toolStripMenuItem_16;

	private ToolStripMenuItem toolStripMenuItem_17;

	private ToolStripMenuItem toolStripMenuItem_18;

	private ToolStripMenuItem toolStripMenuItem_19;

	private ToolStripMenuItem toolStripMenuItem_20;

	private ToolStripMenuItem toolStripMenuItem_21;

	private ToolStripMenuItem toolStripMenuItem_22;

	private ToolStripMenuItem toolStripMenuItem_23;

	private ToolStripMenuItem toolStripMenuItem_24;

	private ToolStripMenuItem toolStripMenuItem_25;

	private ToolStripMenuItem toolStripMenuItem_26;

	private ToolStripMenuItem toolStripMenuItem_27;

	private ToolStripMenuItem toolStripMenuItem_28;

	private ToolStripMenuItem toolStripMenuItem_29;

	private ToolStripMenuItem toolStripMenuItem_30;

	private ToolStripMenuItem toolStripMenuItem_31;

	private ToolStripMenuItem toolStripMenuItem_32;

	private ToolStripMenuItem toolStripMenuItem_33;

	private ToolStripMenuItem toolStripMenuItem_34;

	private ToolStripMenuItem toolStripMenuItem_35;

	private ToolStripMenuItem toolStripMenuItem_36;

	private Button button_2;

	private Button button_3;

	private ToolStripMenuItem toolStripMenuItem_37;

	private ToolStripMenuItem toolStripMenuItem_38;

	private ToolStripMenuItem toolStripMenuItem_39;

	private ToolStripMenuItem toolStripMenuItem_40;

	private ToolStripMenuItem toolStripMenuItem_41;

	private ToolStripMenuItem toolStripMenuItem_42;

	private ToolStripMenuItem toolStripMenuItem_43;

	private ToolStripMenuItem toolStripMenuItem_44;

	private ToolStripMenuItem toolStripMenuItem_45;

	private ToolStripMenuItem toolStripMenuItem_46;

	private ToolStripMenuItem toolStripMenuItem_47;

	private ToolStripMenuItem toolStripMenuItem_48;

	private ToolStripMenuItem toolStripMenuItem_49;

	private ToolStripMenuItem toolStripMenuItem_50;

	private ToolStripMenuItem toolStripMenuItem_51;

	private ToolStripMenuItem toolStripMenuItem_52;

	private ToolStripMenuItem toolStripMenuItem_53;

	private ToolStripMenuItem toolStripMenuItem_54;

	private ToolStripMenuItem toolStripMenuItem_55;

	private ToolStripMenuItem toolStripMenuItem_56;

	private ToolStripMenuItem toolStripMenuItem_57;

	private ToolStripMenuItem toolStripMenuItem_58;

	private ToolStripMenuItem toolStripMenuItem_59;

	private ToolStripMenuItem toolStripMenuItem_60;

	private ToolStripMenuItem toolStripMenuItem_61;

	public DataGridView dataGridView_1;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private DataGridViewButtonColumn dataGridViewButtonColumn_0;

	private ToolStripMenuItem toolStripMenuItem_62;

	private ToolStripMenuItem toolStripMenuItem_63;

	private ToolStripMenuItem toolStripMenuItem_64;

	private ToolStripMenuItem toolStripMenuItem_65;

	private ToolStripMenuItem toolStripMenuItem_66;

	private ToolStripMenuItem toolStripMenuItem_67;

	private OpenFileDialog openFileDialog_0;

	private ToolStripMenuItem toolStripMenuItem_68;

	private ToolStripMenuItem toolStripMenuItem_69;

	private ToolStripMenuItem toolStripMenuItem_70;

	private ToolStripMenuItem toolStripMenuItem_71;

	private ToolStripMenuItem toolStripMenuItem_72;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_10;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_11;

	public MainForm(string string_16, string string_17)
	{
		uint num = 1u;
		try
		{
			num = GClass4.timeBeginPeriod(1u);
		}
		catch
		{
			num = 1u;
		}
		if (num != 0)
		{
			MessageBox.Show(Class439.smethod_0(-435386160));
		}
		Cursor.Current = Cursors.WaitCursor;
		string_3 = string_3 + Class439.smethod_0(-435413699) + string_16;
		gclass90_0.method_2(string_3 + Class439.smethod_0(-435386235));
		if (gclass90_0.CurrentLanguage == string.Empty)
		{
			gclass90_0.CurrentLanguage = Class439.smethod_0(-435386260);
		}
		gclass57_0.bool_0 = false;
		Enum.TryParse<InterfaceLanguage>(gclass90_0.CurrentLanguage, out interfaceLanguage_0);
		gclass57_0.method_2(interfaceLanguage_0);
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class439.smethod_0(-435386267) + gclass90_0.CurrentLanguage + Class439.smethod_0(-435380404);
		using (Stream stream = executingAssembly.GetManifestResourceStream(name))
		{
			StreamReader streamReader = new StreamReader(stream);
			try
			{
				string text = streamReader.ReadToEnd();
				gclass57_0.method_1(text);
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		string_0 = Application.ProductVersion;
		GForm26 gForm = new GForm26(string_0);
		gForm.Show();
		if (string_16.ToLower().Contains(Class439.smethod_0(-435386280)))
		{
			gForm.label_1.Text = Class439.smethod_0(-435386326);
			gForm.label_1.Left = (gForm.Width - gForm.label_1.Width) / 2;
			gForm.label_2.Left = (gForm.Width - gForm.label_2.Width) / 2;
			gForm.label_3.Text = Class439.smethod_0(-435386592);
			gForm.label_3.Left = (gForm.Width - gForm.label_3.Width) / 2;
		}
		if (string_16.ToLower().Contains(Class439.smethod_0(-435386312)))
		{
			gForm.label_1.Text = Class439.smethod_0(-435386353);
			gForm.label_1.Left = (gForm.Width - gForm.label_1.Width) / 2;
			gForm.label_2.Left = (gForm.Width - gForm.label_2.Width) / 2;
			gForm.label_3.Visible = false;
		}
		gForm.method_1(gclass57_0.method_3(Class439.smethod_0(-435385361)));
		Application.DoEvents();
		string_9 = string_16;
		string_10 = string_17;
		string_4 = string_16;
		gForm.method_1(gclass57_0.method_3(Class439.smethod_0(-435385372)));
		method_62();
		method_27();
		Application.ThreadException += smethod_19;
		AppDomain.CurrentDomain.UnhandledException += smethod_18;
		if (string_2[15] == '1')
		{
			toolStripMenuItem_50.Visible = false;
			toolStripMenuItem_46.Visible = false;
			Text = Class439.smethod_0(-435385347);
			base.Icon = Class492.smethod_3();
		}
		if (string_2[21] == '1')
		{
			toolStripMenuItem_50.Click -= toolStripMenuItem_50_Click;
			toolStripMenuItem_50.Click += Class706.class706_0.method_1;
			toolStripMenuItem_46.Visible = false;
			Text = Class439.smethod_0(-435385470) + string_0 + Class439.smethod_0(-435385452) + string_16;
			base.Icon = Class492.smethod_12();
		}
		if (string_2[24] == '1')
		{
			toolStripMenuItem_50.Visible = false;
			toolStripMenuItem_46.Visible = false;
			Text = Class439.smethod_0(-435386353);
			base.Icon = Class492.smethod_10();
		}
		if (bool_0)
		{
		}
		// Rebranded title (owner/licensee shown as MelodyTrady). Displayed version is v1.0;
		// the real assembly version stays 1.71.0.0 for state compatibility. string_16 (the
		// decrypted licence name) is intentionally NOT shown — it is also the registry path key.
		Text = "DAAS by @MelodyTrady v1.0";
		gclass32_0 = new GClass32();
		gclass32_0.method_1(string_3 + Class439.smethod_0(-435385484));
		if (gclass32_0.string_0 != string.Empty)
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			try
			{
				gclass81_0 = new GClass81(gclass32_0.string_0);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		foreach (DataGridViewColumn column in dataGridView_0.Columns)
		{
			column.SortMode = DataGridViewColumnSortMode.NotSortable;
		}
		list_0 = new List<FXSession>();
		method_38();
		if (!smethod_17(string_16).ToUpper().Contains(Class439.smethod_0(-435385530)) && !smethod_17(string_16).ToUpper().Contains(Class439.smethod_0(-435385517)) && !smethod_17(string_16).ToUpper().Contains(Class439.smethod_0(-435385556)) && !smethod_17(string_16).ToUpper().Contains(Class439.smethod_0(-435385544)))
		{
			method_35();
			method_34();
			method_37();
			if (list_0.Count > 0)
			{
				dataGridView_0.CurrentCell = dataGridView_0.Rows[0].Cells[0];
				dataGridView_0.Rows[0].Selected = true;
				fxsession_0 = list_0[0];
			}
			GClass30.smethod_10(dataGridView_0);
			GClass30.smethod_10(dataGridView_1);
			GClass30.smethod_10(dataGridView_1);
			method_41();
			foreach (object item in list_1)
			{
				method_42(item);
			}
			method_57();
			gForm.method_1(gclass57_0.method_3(Class439.smethod_0(-435385586)));
			gclass48_0.method_0(gclass57_0.method_3(Class439.smethod_0(-435385593)), gclass57_0.method_3(Class439.smethod_0(-435385572)));
			Task.Run((Action)method_63);
			timer_0.Enabled = true;
			TelegramControlStart();
			gForm.Close();
			if (!bool_0)
			{
				return;
			}
			for (int i = 0; i < list_1.Count; i++)
			{
				if (GClass10.smethod_0(list_1[i]).autorun)
				{
					GClass10.smethod_0(list_1[i]).start();
				}
			}
		}
		else
		{
			Process.GetCurrentProcess().Kill();
			Environment.Exit(0);
		}
	}

	public async Task method_0(string string_16, string string_17)
	{
		Telegram_SendAlert(string_17);
	}

	private void method_1()
	{
		GClass30.smethod_2(string_3, dataGridView_0);
		GClass30.smethod_2(string_3, dataGridView_1);
	}

	private void method_2()
	{
		GClass30.smethod_4(string_3, dataGridView_0);
		GClass30.smethod_4(string_3, dataGridView_1);
		int num = 0;
		for (int i = 0; i < dataGridView_1.Columns.Count; i++)
		{
			num += dataGridView_1.Columns[i].Width;
		}
		base.Width = dataGridView_0.Width + num + 50;
	}

	public static string smethod_0()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20298".Replace("\u2029", "")), bool_0: true), null);
	}

	public static string smethod_1()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20299".Replace("\u2029", "")), bool_0: true), null);
	}

	public static string smethod_2()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20290".Replace("\u2029", "")), bool_0: true), null);
	}

	public static List<string> smethod_3()
	{
		List<string> list = new List<string>();
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(iPAddress.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private void method_3()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20291".Replace("\u2029", "")), bool_0: true), object_);
	}

	public static void smethod_4(TcpClient tcpClient_1)
	{
		try
		{
			tcpClient_1.Close();
		}
		catch
		{
		}
	}

	public static void smethod_5(string string_16)
	{
		Class707 @class = new Class707();
		@class.string_0 = string_16;
		new Thread(@class.method_0).Start();
	}

	private bool method_4(string string_16)
	{
		object[] object_ = new object[2] { this, string_16 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20292".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_5()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20293".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_6()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20294".Replace("\u2029", "")), bool_0: true), object_);
	}

	private bool method_7()
	{
		object[] object_ = new object[1] { this };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20295".Replace("\u2029", "")), bool_0: true), object_);
	}

	private string method_8()
	{
		object[] object_ = new object[1] { this };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20296".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static string smethod_6()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20297".Replace("\u2029", "")), bool_0: true), null);
	}

	private static string smethod_7()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20298".Replace("\u2029", "")), bool_0: true), null);
	}

	private static string smethod_8(string string_16, string string_17)
	{
		object[] object_ = new object[2] { string_16, string_17 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20295\u20299".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static string smethod_9(string string_16, string string_17)
	{
		object[] object_ = new object[2] { string_16, string_17 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20290".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static byte[] smethod_10(string string_16, string string_17)
	{
		object[] object_ = new object[2] { string_16, string_17 };
		return (byte[])Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20291".Replace("\u2029", "")), bool_0: true), object_);
	}

	public static string smethod_11(string string_16)
	{
		object[] object_ = new object[1] { string_16 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20292".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static string smethod_12()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20293".Replace("\u2029", "")), bool_0: true), null);
	}

	public static string smethod_13()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20294".Replace("\u2029", "")), bool_0: true), null);
	}

	private static string smethod_14(string string_16, string string_17, string string_18, string string_19)
	{
		object[] object_ = new object[4] { string_16, string_17, string_18, string_19 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20295".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_9()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20296".Replace("\u2029", "")), bool_0: true), object_);
	}

	public void method_10()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20297".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_11()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20298".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_12()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20296\u20299".Replace("\u2029", "")), bool_0: true), object_);
	}

	public static bool smethod_15(object object_0, X509Certificate x509Certificate_0, X509Chain x509Chain_0, SslPolicyErrors sslPolicyErrors_0)
	{
		if (((X509Certificate2)x509Certificate_0).Thumbprint == Class439.smethod_0(-435359258))
		{
			return true;
		}
		return false;
	}

	protected void method_13()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20290".Replace("\u2029", "")), bool_0: true), object_);
	}

	internal bool method_14()
	{
		string text = string_9;
		_ = gclass90_0.CurrentLanguage;
		try
		{
			string text2 = smethod_0();
			if (text2 == string.Empty)
			{
				smethod_5(Class439.smethod_0(-435384581));
				return false;
			}
			Class129.smethod_0(text + text2, ref string_12);
		}
		catch
		{
			smethod_5(Class439.smethod_0(-435359279));
			return false;
		}
		return true;
	}

	protected bool method_15(RegistryKey registryKey_0)
	{
		if (registryKey_0 != null)
		{
			string[] valueNames = registryKey_0.GetValueNames();
			if (valueNames.Any(Class706.class706_0.method_0))
			{
				return true;
			}
			for (int i = 0; i < valueNames.Length; i++)
			{
				if (registryKey_0.GetValue(valueNames[i]).ToString().Contains(Class439.smethod_0(-435386554)))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected bool method_16()
	{
		RegistryKey localMachine = Registry.LocalMachine;
		string[] array = new string[3]
		{
			Class439.smethod_0(-435359302),
			Class439.smethod_0(-435359329),
			Class439.smethod_0(-435359413)
		};
		string[] array2 = new string[6]
		{
			Class439.smethod_0(-435359452),
			Class439.smethod_0(-435359476),
			Class439.smethod_0(-435359472),
			Class439.smethod_0(-435359516),
			Class439.smethod_0(-435359544),
			Class439.smethod_0(-435359524)
		};
		string[] array3 = array;
		foreach (string text in array3)
		{
			string[] array4 = array2;
			foreach (string text2 in array4)
			{
				string text3 = Class439.smethod_0(-435359584) + text2 + text;
				try
				{
					RegistryKey registryKey = localMachine.OpenSubKey(text3, writable: false);
					if (registryKey == null)
					{
						continue;
					}
					if (method_15(registryKey))
					{
						return true;
					}
					string[] subKeyNames = registryKey.GetSubKeyNames();
					for (int k = 0; k < subKeyNames.Length; k++)
					{
						registryKey = localMachine.OpenSubKey(text3 + Class439.smethod_0(-435380371) + subKeyNames[k], writable: false);
						if (method_15(registryKey))
						{
							return true;
						}
					}
				}
				catch (Exception)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void method_17(string string_16)
	{
	}

	private void method_18()
	{
		List<string> list = new List<string>();
		EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(Class439.smethod_0(-435359566), PathType.LogName, Class439.smethod_0(-435359665)));
		int num = 0;
		List<string> list2 = smethod_3();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(string.Format(Class439.smethod_0(-435359704), i) + list2[i]);
		}
		EventRecord eventRecord = eventLogReader.ReadEvent();
		while (eventRecord != null && num <= 20)
		{
			try
			{
				num++;
				string text = eventRecord.ToXml();
				XDocument xDocument = null;
				XNamespace xNamespace = Class439.smethod_0(-435359687);
				try
				{
					xDocument = XDocument.Parse(text, LoadOptions.None);
				}
				catch (Exception)
				{
					goto end_IL_0083;
				}
				foreach (XElement item in xDocument.Descendants(xNamespace + Class439.smethod_0(-435358747)))
				{
					if (!list.Contains(item.Value))
					{
						list.Add(Class439.smethod_0(-435358732) + item.Value);
					}
				}
				end_IL_0083:;
			}
			catch
			{
			}
			eventRecord = eventLogReader.ReadEvent();
		}
		string string_ = string.Join(Environment.NewLine, list.ToArray());
		method_19(Class439.smethod_0(-435358779), string_, Class439.smethod_0(-435412042));
	}

	public void method_19(string string_16, string string_17, string string_18)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_16);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_18;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
		}
		catch (Exception)
		{
			return;
		}
		StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
		try
		{
			streamWriter.Write(string_17);
		}
		finally
		{
			((IDisposable)streamWriter).Dispose();
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			new StreamReader(responseStream).ReadToEnd();
			responseStream.Close();
			obj.Close();
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				_ = ((HttpWebResponse)ex2.Response).StatusCode;
			}
			else
			{
				_ = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			_ = ex3.Message;
		}
	}

	private void method_20()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20291".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_21(string string_16)
	{
		object[] object_ = new object[2] { this, string_16 };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20292".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_22()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20293".Replace("\u2029", "")), bool_0: true), object_);
	}

	private bool method_23(string string_16, string string_17)
	{
		object[] object_ = new object[3] { this, string_16, string_17 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20294".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_24()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20295".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static bool smethod_16(string string_16, string string_17)
	{
		object[] object_ = new object[2] { string_16, string_17 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20296".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_25()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20297".Replace("\u2029", "")), bool_0: true), object_);
	}

	public static string smethod_17(string string_16)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_16)
		{
			if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private void method_26()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20298".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_27()
	{
		Process process = new Process();
		process.StartInfo.FileName = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20297\u20299".Replace("\u2029", "")), bool_0: true);
		process.StartInfo.Arguments = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20290".Replace("\u2029", "")), bool_0: true);
		process.StartInfo.UseShellExecute = false;
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.CreateNoWindow = true;
		process.Start();
		// ILSpy mis-typed ReadToEnd() (a string) as object[]; the original reads the process
		// output as a string and checks Contains on it.
		string array = process.StandardOutput.ReadToEnd();
		if (array.Contains(L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20291".Replace("\u2029", "")), bool_0: true)) && !array.Contains(L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20292".Replace("\u2029", "")), bool_0: true)) && !(array == string.Empty))
		{
			return;
		}
		throw new Exception(string.Empty);
	}

	private void method_28()
	{
	}

	private static void smethod_18(object sender, UnhandledExceptionEventArgs e)
	{
		smethod_20((Exception)e.ExceptionObject);
	}

	private static void smethod_19(object sender, ThreadExceptionEventArgs e)
	{
		smethod_20(e.Exception);
	}

	private static void smethod_20(Exception exception_0)
	{
		string contents = DateTime.Now.ToString(Class439.smethod_0(-435358548)) + Class439.smethod_0(-435358578) + exception_0.Message + Class439.smethod_0(-435358563) + exception_0.Data?.ToString() + Class439.smethod_0(-435358609) + exception_0.StackTrace + Class439.smethod_0(-435358608) + exception_0.Source;
		if (!Directory.Exists(string_15))
		{
			try
			{
				Directory.CreateDirectory(string_15);
			}
			catch (Exception)
			{
			}
		}
		string path = string_15 + Class439.smethod_0(-435358656) + DateTime.Now.ToString(Class439.smethod_0(-435358637)) + Class439.smethod_0(-435380404);
		try
		{
			File.WriteAllText(path, contents);
		}
		catch (Exception)
		{
		}
		GForm28 gForm = new GForm28();
		gForm.richTextBox_0.Text = contents;
		gForm.ShowDialog();
	}

	private void method_29()
	{
		object[] object_ = new object[1] { this };
		Class557.smethod_3().method_86(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20293".Replace("\u2029", "")), bool_0: true), object_);
	}

	private void method_30()
	{
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435416498));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435416458));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435416506));
		toolStripMenuItem_3.Text = gclass57_0.method_3(Class439.smethod_0(-435390404));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435416490));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435416482));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435358703));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435417647));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435357719));
		// The Alerts menu is now the Telegram menu (remote control + alerts).
		toolStripMenuItem_7.Text = "Telegram";
		toolStripMenuItem_8.Text = "Telegram settings…";
		toolStripMenuItem_24.Text = gclass57_0.method_3(Class439.smethod_0(-435357727));
		toolStripMenuItem_25.Text = gclass57_0.method_3(Class439.smethod_0(-435357698));
		toolStripMenuItem_21.Text = gclass57_0.method_3(Class439.smethod_0(-435357705));
		toolStripMenuItem_22.Text = gclass57_0.method_3(Class439.smethod_0(-435357748));
		toolStripMenuItem_23.Text = gclass57_0.method_3(Class439.smethod_0(-435357755));
		toolStripMenuItem_28.Text = gclass57_0.method_3(Class439.smethod_0(-435357742));
		toolStripMenuItem_26.Text = gclass57_0.method_3(Class439.smethod_0(-435357781));
		toolStripMenuItem_27.Text = gclass57_0.method_3(Class439.smethod_0(-435357792));
		toolStripMenuItem_36.Text = gclass57_0.method_3(Class439.smethod_0(-435357767));
		toolStripMenuItem_46.Text = gclass57_0.method_3(Class439.smethod_0(-435357769));
		toolStripMenuItem_47.Text = gclass57_0.method_3(Class439.smethod_0(-435357811));
		toolStripMenuItem_48.Text = gclass57_0.method_3(Class439.smethod_0(-435357797));
		toolStripMenuItem_49.Text = gclass57_0.method_3(Class439.smethod_0(-435357807));
		toolStripMenuItem_53.Text = gclass57_0.method_3(Class439.smethod_0(-435357841));
		toolStripMenuItem_54.Text = gclass57_0.method_3(Class439.smethod_0(-435357851));
		toolStripMenuItem_56.Text = gclass57_0.method_3(Class439.smethod_0(-435357837));
		toolStripMenuItem_28.Text = gclass57_0.method_3(Class439.smethod_0(-435357742));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435357879));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435357882));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435357857));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435357867));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435357917));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435357896));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435357903));
		toolStripMenuItem_12.Text = gclass57_0.method_3(Class439.smethod_0(-435357938));
		toolStripMenuItem_13.Text = gclass57_0.method_3(Class439.smethod_0(-435357945));
		toolStripMenuItem_34.Text = gclass57_0.method_3(Class439.smethod_0(-435357924));
		toolStripMenuItem_35.Text = gclass57_0.method_3(Class439.smethod_0(-435357767));
		toolStripMenuItem_37.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_38.Text = gclass57_0.method_3(Class439.smethod_0(-435357984));
		toolStripMenuItem_39.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_40.Text = gclass57_0.method_3(Class439.smethod_0(-435357984));
		toolStripMenuItem_41.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_42.Text = gclass57_0.method_3(Class439.smethod_0(-435357984));
		toolStripMenuItem_58.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_59.Text = gclass57_0.method_3(Class439.smethod_0(-435357984));
		toolStripMenuItem_43.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_44.Text = gclass57_0.method_3(Class439.smethod_0(-435357954));
		toolStripMenuItem_51.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		toolStripMenuItem_52.Text = gclass57_0.method_3(Class439.smethod_0(-435357954));
		toolStripMenuItem_15.Text = gclass57_0.method_3(Class439.smethod_0(-435357964));
		toolStripMenuItem_16.Text = gclass57_0.method_3(Class439.smethod_0(-435358014));
		toolStripMenuItem_17.Text = gclass57_0.method_3(Class439.smethod_0(-435357992));
		toolStripMenuItem_18.Text = gclass57_0.method_3(Class439.smethod_0(-435357994));
		toolStripMenuItem_57.Text = gclass57_0.method_3(Class439.smethod_0(-435358036));
		toolStripMenuItem_19.Text = gclass57_0.method_3(Class439.smethod_0(-435358022));
		toolStripMenuItem_45.Text = gclass57_0.method_3(Class439.smethod_0(-435358032));
		toolStripMenuItem_20.Text = gclass57_0.method_3(Class439.smethod_0(-435358066));
		toolStripMenuItem_61.Text = gclass57_0.method_3(Class439.smethod_0(-435358076));
		toolStripMenuItem_62.Text = gclass57_0.method_3(Class439.smethod_0(-435358062));
		toolStripMenuItem_55.Text = gclass57_0.method_3(Class439.smethod_0(-435358104));
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358106));
		dataGridViewTextBoxColumn_7.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358081));
		dataGridViewTextBoxColumn_8.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358092));
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358131));
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358118));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358125));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358168));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358153));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358196));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358203));
		dataGridViewButtonColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358190));
		button_0.Visible = true;
		button_1.Visible = true;
	}

	private void method_31()
	{
		if (!File.Exists(Class439.smethod_0(-435357205)))
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435357205));
		for (int i = 0; i < array.Length; i++)
		{
			GClass16 gClass = new GClass16();
			if (gClass.method_2(array[i]))
			{
				list_2.Add(gClass);
			}
		}
	}

	public bool method_32(string string_16)
	{
		for (int i = 0; i < list_2.Count; i++)
		{
			try
			{
				GClass16 gClass = list_2[i];
				if (gClass.bool_0)
				{
					double num = (gClass.dateTime_0 - DateTime.Now).TotalSeconds;
					double num2 = (DateTime.Now - gClass.dateTime_0).TotalSeconds;
					if (gclass88_0.UnitsPrior == 1)
					{
						num = (gClass.dateTime_0 - DateTime.Now).TotalMilliseconds;
					}
					if (gclass88_0.UnitsAfter == 1)
					{
						num2 = (DateTime.Now - gClass.dateTime_0).TotalMilliseconds;
					}
					if (((DateTime.Now < gClass.dateTime_0 && num < (double)gclass88_0.SecondsPrior) || (DateTime.Now > gClass.dateTime_0 && num2 < (double)gclass88_0.SecondsAfter)) && (string_16.ToUpper().Contains(gClass.string_1.ToUpper()) || gClass.string_1.ToUpper() == Class439.smethod_0(-435357187)))
					{
						return true;
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private void H_Load(object sender, EventArgs e)
	{
	}

	private void method_33()
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_3 + Class439.smethod_0(-435357237), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		foreach (FXSession item in list_0)
		{
			try
			{
				item.SaveToRegistry(string_3 + Class439.smethod_0(-435357221) + item.SessionName);
				RegistryKey registryKey = currentUser.CreateSubKey(string_3 + Class439.smethod_0(-435357221) + item.SessionName + Class439.smethod_0(-435357272));
				registryKey.SetValue(Class439.smethod_0(-435357254), item.ConnectOnStartup);
				registryKey.SetValue(Class439.smethod_0(-435357299), item.quoteConnectionType.ToString());
				(item.QuotesSession as GInterface0).SaveToRegistry(string_3 + Class439.smethod_0(-435357221) + item.SessionName + Class439.smethod_0(-435357272));
				currentUser.CreateSubKey(string_3 + Class439.smethod_0(-435357221) + item.SessionName + Class439.smethod_0(-435357293)).SetValue(Class439.smethod_0(-435357299), item.tradeConnectionType.ToString());
				(item.TradeSession as GInterface0).SaveToRegistry(string_3 + Class439.smethod_0(-435357221) + item.SessionName + Class439.smethod_0(-435357293));
			}
			catch (Exception ex2)
			{
				MessageBox.Show(Class439.smethod_0(-435357331) + item.SessionName + Class439.smethod_0(-435357361) + ex2.Message);
			}
		}
	}

	private void method_34()
	{
		FXSession fXSession = list_0.FirstOrDefault(Class706.class706_0.method_2);
		if (fXSession != null)
		{
			list_0.Remove(fXSession);
			list_0.Insert(0, fXSession);
		}
		FXSession fXSession2 = list_0.FirstOrDefault(Class706.class706_0.method_3);
		if (fXSession2 != null)
		{
			list_0.Remove(fXSession2);
			list_0.Insert(0, fXSession2);
		}
	}

	private void method_35()
	{
		if (list_0.Count <= 0)
		{
			string text = smethod_2();
			FXSession fXSession = new FXSession();
			fXSession.SessionName = Class439.smethod_0(-435386602);
			fXSession.QuotesSession = new GClass87();
			fXSession.quoteConnectionType = SessionType.BJF_FEED;
			fXSession.tradeConnectionType = SessionType.BJF_FEED;
			fXSession.TradeSession = fXSession.QuotesSession;
			(fXSession.QuotesSession as GClass87).string_1 = Class439.smethod_0(-435404980);
			(fXSession.QuotesSession as GClass87).int_0 = 10036;
			(fXSession.QuotesSession as GClass87).string_2 = string_4;
			if (text.StartsWith(Class439.smethod_0(-435357357)) || text.StartsWith(Class439.smethod_0(-435357405)) || text.StartsWith(Class439.smethod_0(-435357389)) || text.StartsWith(Class439.smethod_0(-435357437)) || text.StartsWith(Class439.smethod_0(-435357421)) || text.StartsWith(Class439.smethod_0(-435357470)) || text.StartsWith(Class439.smethod_0(-435357453)))
			{
				(fXSession.QuotesSession as GClass87).bool_4 = true;
			}
			(fXSession.QuotesSession as GInterface0).SymbolsList.SortAsc();
			(fXSession.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromFile(Class439.smethod_0(-435357504));
			(fXSession.QuotesSession as GInterface0).SymbolsFilePath = Class439.smethod_0(-435357504);
			list_0.Add(fXSession);
			method_39(fXSession);
			FXSession fXSession2 = new FXSession();
			fXSession2.SessionName = Class439.smethod_0(-435386622);
			fXSession2.QuotesSession = new GClass87();
			fXSession2.quoteConnectionType = SessionType.BJF_FEED;
			fXSession2.tradeConnectionType = SessionType.BJF_FEED;
			fXSession2.TradeSession = fXSession2.QuotesSession;
			(fXSession2.QuotesSession as GClass87).string_1 = Class439.smethod_0(-435357536);
			(fXSession2.QuotesSession as GClass87).int_0 = 9136;
			(fXSession2.QuotesSession as GClass87).string_2 = string_4;
			if (text.StartsWith(Class439.smethod_0(-435357513)) || text.StartsWith(Class439.smethod_0(-435357561)))
			{
				(fXSession2.QuotesSession as GClass87).bool_4 = true;
			}
			(fXSession2.QuotesSession as GInterface0).SymbolsList.SortAsc();
			(fXSession2.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromFile(Class439.smethod_0(-435357545));
			(fXSession2.QuotesSession as GInterface0).SymbolsFilePath = Class439.smethod_0(-435357545);
			list_0.Add(fXSession2);
			method_39(fXSession2);
		}
	}

	private void method_36(FXSession fxsession_1)
	{
		DataGridViewRowCollection rows = dataGridView_0.Rows;
		object[] values = new string[4]
		{
			fxsession_1.SessionName,
			ConnectionStatus.DISCONNECTED.ToString(),
			ConnectionStatus.DISCONNECTED.ToString(),
			Class439.smethod_0(-435380482)
		};
		rows.Add(values);
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Style.BackColor = Color.Red;
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Style.BackColor = Color.Red;
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[0].Style.SelectionBackColor = Color.Gray;
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Style.SelectionBackColor = Color.Red;
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Style.SelectionBackColor = Color.Red;
		dataGridView_0.Rows[dataGridView_0.RowCount - 1].Selected = true;
		dataGridView_0.CurrentCell = dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[0];
	}

	private void method_37()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			FXSession fxsession_ = list_0[i];
			method_36(fxsession_);
		}
	}

	private void method_38()
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_3 + Class439.smethod_0(-435357237));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Length; i++)
		{
			FXSession fXSession = new FXSession();
			fXSession.SessionName = subKeyNames[i];
			fXSession.LoadFromRegistry(string_3 + Class439.smethod_0(-435357221) + fXSession.SessionName);
			RegistryKey registryKey2 = currentUser.CreateSubKey(string_3 + Class439.smethod_0(-435357221) + fXSession.SessionName + Class439.smethod_0(-435357272));
			fXSession.ConnectOnStartup = bool.Parse(registryKey2.GetValue(Class439.smethod_0(-435357254), Class439.smethod_0(-435404847)).ToString());
			fXSession.quoteConnectionType = (SessionType)Enum.Parse(typeof(SessionType), registryKey2.GetValue(Class439.smethod_0(-435357299), Class439.smethod_0(-435357577)).ToString());
			if (fXSession.quoteConnectionType == SessionType.FIX)
			{
				fXSession.QuotesSession = new FIXConnect();
				(fXSession.QuotesSession as FIXConnect)._sessionType = SessionQualifier.QUOTE;
			}
			if (fXSession.quoteConnectionType == SessionType.MT4)
			{
				fXSession.QuotesSession = new GClass28();
				fXSession.tradeConnectionType = SessionType.MT4;
				fXSession.TradeSession = fXSession.QuotesSession;
			}
			if (fXSession.quoteConnectionType == SessionType.MT5)
			{
				fXSession.QuotesSession = new GClass31();
				fXSession.tradeConnectionType = SessionType.MT5;
				fXSession.TradeSession = fXSession.QuotesSession;
			}
			if (fXSession.quoteConnectionType == SessionType.CRYPTO_REST)
			{
				fXSession.QuotesSession = new Class485();
				(fXSession.QuotesSession as Class485).method_18(SessionQualifier.QUOTE);
				(fXSession.QuotesSession as Class485).method_11(1);
			}
			if (fXSession.quoteConnectionType == SessionType.CRYPTO_WS)
			{
				fXSession.QuotesSession = new Class363();
				(fXSession.QuotesSession as Class363).method_11(1);
				(fXSession.QuotesSession as Class363).double_0 = 0.5;
				(fXSession.QuotesSession as Class363).sessionQualifier_0 = SessionQualifier.QUOTE;
			}
			if (fXSession.quoteConnectionType == SessionType.IBAPI)
			{
				fXSession.QuotesSession = new Class510();
			}
			if (fXSession.quoteConnectionType == SessionType.BJF_FEED)
			{
				fXSession.QuotesSession = new GClass87();
				fXSession.tradeConnectionType = SessionType.BJF_FEED;
				fXSession.TradeSession = fXSession.QuotesSession;
			}
			if (fXSession.quoteConnectionType == SessionType.RITHMIC)
			{
				fXSession.QuotesSession = new GClass67();
				fXSession.tradeConnectionType = SessionType.RITHMIC;
				fXSession.TradeSession = fXSession.QuotesSession;
			}
			(fXSession.QuotesSession as GInterface0).LoadFromRegistry(string_3 + Class439.smethod_0(-435357221) + fXSession.SessionName + Class439.smethod_0(-435357272));
			if (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5 && fXSession.quoteConnectionType != SessionType.BJF_FEED && fXSession.quoteConnectionType != SessionType.RITHMIC)
			{
				RegistryKey registryKey3 = currentUser.CreateSubKey(string_3 + Class439.smethod_0(-435357221) + fXSession.SessionName + Class439.smethod_0(-435357293));
				fXSession.tradeConnectionType = (SessionType)Enum.Parse(typeof(SessionType), registryKey3.GetValue(Class439.smethod_0(-435357299), Class439.smethod_0(-435357577)).ToString());
				if (fXSession.tradeConnectionType == SessionType.FIX)
				{
					fXSession.TradeSession = new FIXConnect();
					(fXSession.TradeSession as FIXConnect)._sessionType = SessionQualifier.TRADE;
				}
				if (fXSession.tradeConnectionType == SessionType.CRYPTO_REST)
				{
					fXSession.TradeSession = new Class485();
					(fXSession.TradeSession as Class485).method_18(SessionQualifier.TRADE);
				}
				(fXSession.TradeSession as GInterface0).LoadFromRegistry(string_3 + Class439.smethod_0(-435357221) + fXSession.SessionName + Class439.smethod_0(-435357293));
			}
			list_0.Add(fXSession);
			(fXSession.QuotesSession as GInterface0).SymbolsList.SortAsc();
			(fXSession.TradeSession as GInterface0).SymbolsList.SortAsc();
			method_39(fXSession);
		}
	}

	private void method_39(FXSession fxsession_1)
	{
		(fxsession_1.QuotesSession as GInterface0).OnConnectionStatusChanged += method_45;
		if (fxsession_1.TradeSession != fxsession_1.QuotesSession)
		{
			(fxsession_1.TradeSession as GInterface0).OnConnectionStatusChanged += method_45;
		}
		(fxsession_1.QuotesSession as GInterface0).OnNewQuote += method_46;
		(fxsession_1.TradeSession as GInterface0).OnOrderUpdate += method_47;
	}

	private void method_40(string string_16)
	{
		string text = Class439.smethod_0(-435357619);
		foreach (FXSession item in list_0)
		{
			try
			{
				GClass30.smethod_12(text + Class439.smethod_0(-435380371) + item.SessionName + Class439.smethod_0(-435357604), (item.TradeSession as GInterface0).ConnectionLog, string_16, bool_0: false);
				if (item.QuotesSession != item.TradeSession)
				{
					GClass30.smethod_12(text + Class439.smethod_0(-435380371) + item.SessionName + Class439.smethod_0(-435357655), (item.QuotesSession as GInterface0).ConnectionLog, string_16, bool_0: false);
				}
			}
			catch
			{
			}
		}
	}

	private void method_41()
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_3 + Class439.smethod_0(-435357638));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Length; i++)
		{
			// A strategy that fails to load must not abort loading the others, and must block
			// method_44 from rewriting (and thereby erasing) the saved strategies on exit.
			try
			{
			registryKey = currentUser.OpenSubKey(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
			StrategyType strategyType = (StrategyType)Enum.Parse(typeof(StrategyType), registryKey.GetValue(Class439.smethod_0(-435405616), Class439.smethod_0(-435357665)).ToString());
			if (strategyType == StrategyType.OneLeg)
			{
				OneLegStrategy oneLegStrategy = new OneLegStrategy(list_3);
				oneLegStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				oneLegStrategy.AssignSessions(list_0);
				oneLegStrategy.arbStrategies = list_1;
				list_1.Add(oneLegStrategy);
			}
			if (strategyType == StrategyType.OneLegRC)
			{
				OneLegRCStrategy oneLegRCStrategy = new OneLegRCStrategy(list_3);
				oneLegRCStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				oneLegRCStrategy.AssignSessions(list_0);
				oneLegRCStrategy.arbStrategies = list_1;
				list_1.Add(oneLegRCStrategy);
			}
			if (strategyType == StrategyType.Lock || strategyType == StrategyType.LockCL || strategyType == StrategyType.LockCL2 || strategyType == StrategyType.LockCL3)
			{
				LockStrategy lockStrategy = new LockStrategy(list_3);
				lockStrategy.type = strategyType;
				lockStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				lockStrategy.AssignSessions(list_0);
				list_1.Add(lockStrategy);
			}
			if (strategyType == StrategyType.CryptoLock)
			{
				CryptoLockStrategy cryptoLockStrategy = new CryptoLockStrategy(list_3);
				cryptoLockStrategy.type = strategyType;
				cryptoLockStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				cryptoLockStrategy.AssignSessions(list_0);
				list_1.Add(cryptoLockStrategy);
			}
			if (strategyType == StrategyType.Hedge)
			{
				HedgeStrategy hedgeStrategy = new HedgeStrategy(list_3);
				hedgeStrategy.type = strategyType;
				hedgeStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				hedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hedgeStrategy);
			}
			if (strategyType == StrategyType.Triangular)
			{
				TriangularStrategy triangularStrategy = new TriangularStrategy(list_3);
				triangularStrategy.type = strategyType;
				triangularStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				triangularStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(triangularStrategy);
			}
			if (strategyType == StrategyType.Statistical)
			{
				StatisticalStrategy statisticalStrategy = new StatisticalStrategy(list_3);
				statisticalStrategy.type = strategyType;
				statisticalStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				statisticalStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(statisticalStrategy);
			}
			if (strategyType == StrategyType.LPooling)
			{
				LPoolingStrategy lPoolingStrategy = new LPoolingStrategy(list_3);
				lPoolingStrategy.type = strategyType;
				lPoolingStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				lPoolingStrategy.AssignSessions(list_0);
				list_1.Add(lPoolingStrategy);
			}
			if (strategyType == StrategyType.BrightTrio)
			{
				BrightTrioStrategy brightTrioStrategy = new BrightTrioStrategy(list_3);
				brightTrioStrategy.type = strategyType;
				brightTrioStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				brightTrioStrategy.AssignSessions(list_0);
				list_1.Add(brightTrioStrategy);
			}
			if (strategyType == StrategyType.BrightDuo)
			{
				BrightDuoStrategy brightDuoStrategy = new BrightDuoStrategy(list_3);
				brightDuoStrategy.type = strategyType;
				brightDuoStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				brightDuoStrategy.AssignSessions(list_0);
				list_1.Add(brightDuoStrategy);
			}
			if (strategyType == StrategyType.HybridHedge)
			{
				HybridHedgeStrategy hybridHedgeStrategy = new HybridHedgeStrategy(list_3);
				hybridHedgeStrategy.type = strategyType;
				hybridHedgeStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				hybridHedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hybridHedgeStrategy);
			}
			if (strategyType == StrategyType.MultiHedge)
			{
				MultiHedgeStrategy multiHedgeStrategy = new MultiHedgeStrategy(list_3);
				multiHedgeStrategy.type = strategyType;
				multiHedgeStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				multiHedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(multiHedgeStrategy);
			}
			if (strategyType == StrategyType.HybridHedgeCL)
			{
				HybridHedgeCLStrategy hybridHedgeCLStrategy = new HybridHedgeCLStrategy(list_3);
				hybridHedgeCLStrategy.type = strategyType;
				hybridHedgeCLStrategy.loadFromRegistry(string_3 + Class439.smethod_0(-435357688) + subKeyNames[i]);
				hybridHedgeCLStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hybridHedgeCLStrategy);
			}
			}
			catch (Exception ex)
			{
				bool_strategyLoadFailed = true;
				MessageBox.Show("Strategy '" + subKeyNames[i] + "' could not be loaded: " + ex.Message + "\n\nIts saved settings are kept in the registry and will NOT be overwritten on exit.", "DAAS by @MelodyTrady", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		GClass0 comparer = new GClass0();
		list_1.Sort(comparer);
	}

	private void method_42(object object_0)
	{
		DataGridViewRowCollection rows = dataGridView_1.Rows;
		object[] values = new string[8]
		{
			GClass10.smethod_0(object_0).enabled.ToString(),
			GClass10.smethod_0(object_0).label,
			GClass10.smethod_0(object_0).connectionsInfo(),
			GClass10.smethod_0(object_0).type.ToString(),
			GClass10.smethod_0(object_0).status.ToString(),
			GClass10.smethod_0(object_0).errorCounter.ToString(),
			GClass10.smethod_0(object_0).ordersCount().ToString(),
			gclass57_0.method_3(Class439.smethod_0(-435416506))
		};
		rows.Add(values);
	}

	private void method_43(int int_5)
	{
		if (int_5 < list_1.Count && int_5 >= 0)
		{
			if (GClass10.smethod_0(list_1[int_5]).enabled != Convert.ToBoolean(dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value))
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).enabled;
			}
			if (GClass10.smethod_0(list_1[int_5]).label != dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value.ToString())
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).label;
			}
			if (GClass10.smethod_0(list_1[int_5]).connectionsInfo() != dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_1.DisplayIndex].Value.ToString())
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_1.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).connectionsInfo();
			}
			if (GClass10.smethod_0(list_1[int_5]).type.ToString() != dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_2.DisplayIndex].Value.ToString())
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_2.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).type.ToString();
			}
			if (GClass10.smethod_0(list_1[int_5]).errorCounter != Convert.ToInt32(dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Value))
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).errorCounter;
			}
			if (GClass10.smethod_0(list_1[int_5]).ordersCount() != Convert.ToInt32(dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value))
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).ordersCount();
			}
			if (GClass10.smethod_0(list_1[int_5]).status.ToString() != dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Value.ToString())
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Value = GClass10.smethod_0(list_1[int_5]).status.ToString();
			}
			if (GClass10.smethod_0(list_1[int_5]).status == StrategyStatus.Running && dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Style.BackColor != Color.Green)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Style.BackColor = Color.Green;
			}
			if (GClass10.smethod_0(list_1[int_5]).status == StrategyStatus.Stopped && dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Style.BackColor != Color.Red)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Style.BackColor = Color.Red;
			}
			if (GClass10.smethod_0(list_1[int_5]).errorCounter != 0 && dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Style.BackColor != Color.Red)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Style.BackColor = Color.Red;
			}
			if (GClass10.smethod_0(list_1[int_5]).errorCounter == 0 && dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Style.BackColor != Color.White)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Style.BackColor = Color.White;
			}
			if (GClass10.smethod_0(list_1[int_5]).enabled && dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor != Color.White)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor = Color.White;
			}
			if (!GClass10.smethod_0(list_1[int_5]).enabled && dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor != Color.IndianRed)
			{
				dataGridView_1.Rows[int_5].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor = Color.IndianRed;
			}
		}
	}

	// Set when any saved strategy failed to load; method_44 then refuses to rewrite the
	// Strategies key so the unloaded strategies are not erased.
	private bool bool_strategyLoadFailed;

	// Exports the whole DAAS registry key to Backups\autobackup_<timestamp>.reg (keeps the last 30).
	private void AutoBackupStrategies()
	{
		try
		{
			RegistryKey key = Registry.CurrentUser.OpenSubKey(string_3 + Class439.smethod_0(-435357638));
			if (key == null || key.SubKeyCount == 0)
			{
				return;
			}
			key.Close();
			method_55("autobackup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".reg", bool_1: false);
			string dir = Path.Combine(Application.StartupPath, "Backups");
			string[] files = Directory.GetFiles(dir, "autobackup_*.reg");
			Array.Sort(files, StringComparer.Ordinal);
			for (int i = 0; i < files.Length - 30; i++)
			{
				File.Delete(files[i]);
			}
		}
		catch
		{
		}
	}

	private void method_44()
	{
		if (bool_strategyLoadFailed)
		{
			return;
		}
		AutoBackupStrategies();
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_3 + Class439.smethod_0(-435357638), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			try
			{
				GClass10.smethod_0(list_1[i]).saveToRegistry(string_3 + Class439.smethod_0(-435356696) + i);
			}
			catch (Exception ex2)
			{
				MessageBox.Show(Class439.smethod_0(-435356681) + GClass10.smethod_0(list_1[i]).label + Class439.smethod_0(-435356713) + ex2.Message);
			}
		}
	}

	public void method_45(object object_0, ConnectionStatus connectionStatus_0)
	{
		try
		{
			foreach (FXSession item in list_0)
			{
				if (object_0 != item.QuotesSession)
				{
					if (object_0 == item.TradeSession && item.TradeSession != item.QuotesSession && item.TradeSession != item.QuotesSession)
					{
						gclass48_0.method_0(item.SessionName, Class439.smethod_0(-435356804) + connectionStatus_0.ToString().ToLower());
						if (((gclass32_0.bool_3 && connectionStatus_0 == ConnectionStatus.CONNECTED) || (gclass32_0.bool_4 && (connectionStatus_0 == ConnectionStatus.DISCONNECTED || connectionStatus_0 == ConnectionStatus.BROKEN))) && Telegram_SessionAlertAllowed(item.SessionName, trade: true, connectionStatus_0))
						{
							list_3.Add(new PendingAlert(Class439.smethod_0(-435356792), item.SessionName + Class439.smethod_0(-435356858) + connectionStatus_0.ToString().ToLower()));
						}
						break;
					}
					continue;
				}
				gclass48_0.method_0(item.SessionName, Class439.smethod_0(-435356762) + connectionStatus_0.ToString().ToLower());
				if (((gclass32_0.bool_3 && connectionStatus_0 == ConnectionStatus.CONNECTED) || (gclass32_0.bool_4 && (connectionStatus_0 == ConnectionStatus.DISCONNECTED || connectionStatus_0 == ConnectionStatus.BROKEN))) && Telegram_SessionAlertAllowed(item.SessionName, trade: false, connectionStatus_0))
				{
					list_3.Add(new PendingAlert(Class439.smethod_0(-435356792), item.SessionName + Class439.smethod_0(-435356771) + connectionStatus_0.ToString().ToLower()));
				}
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	public void method_46(object object_0, GClass47 gclass47_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			FXSession fXSession = list_0[i];
			if (fXSession.QuotesSession != object_0)
			{
				continue;
			}
			fXSession.LastTickTime = DateTime.Now;
			for (int j = 0; j < list_1.Count; j++)
			{
				if (GClass10.smethod_0(list_1[j]).status == StrategyStatus.Running)
				{
					try
					{
						GClass10.smethod_0(list_1[j]).ProcessTick(fXSession, gclass47_0);
					}
					catch
					{
					}
				}
			}
		}
	}

	public void method_47(object object_0, FXOrder fxorder_0)
	{
		string empty = string.Empty;
		for (int i = 0; i < list_0.Count; i++)
		{
			FXSession fXSession = list_0[i];
			if (fXSession.TradeSession != object_0)
			{
				continue;
			}
			for (int j = 0; j < list_1.Count; j++)
			{
				if (GClass10.smethod_0(list_1[j]).status != 0)
				{
					continue;
				}
				try
				{
					if (GClass10.smethod_0(list_1[j]).ProcessOrder(fXSession, fxorder_0))
					{
						empty = Class439.smethod_0(-435356883) + GClass10.smethod_0(list_1[j]).label + Class439.smethod_0(-435356876) + GClass10.smethod_0(list_1[j]).type.ToString() + Class439.smethod_0(-435406992);
						break;
					}
				}
				catch
				{
				}
			}
			empty = fXSession.SessionName + Class439.smethod_0(-435406247) + fxorder_0.ToString() + Class439.smethod_0(-435356927) + fxorder_0.Status.ToString().ToLower();
			if (gclass32_0.bool_1 && (fxorder_0.Status == ordStatus.CANCELED || fxorder_0.Status == ordStatus.REJECTED))
			{
				list_3.Add(new PendingAlert(gclass57_0.method_3(Class439.smethod_0(-435356899)), empty));
			}
			if (gclass32_0.bool_0 && fxorder_0.Status == ordStatus.FILLED)
			{
				list_3.Add(new PendingAlert(gclass57_0.method_3(Class439.smethod_0(-435356950)), empty));
			}
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
		{
			method_52();
		}
		else if ((Control.ModifierKeys & Keys.Alt) == Keys.Alt)
		{
			method_53();
		}
		else if (fxsession_0 != null)
		{
			new Thread(method_64).Start();
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		FXSession fXSession = new FXSession();
		GForm43 gForm = new GForm43(list_0, fXSession, string_2, string_4, gclass57_0);
		if (gForm.ShowDialog() == DialogResult.OK)
		{
			gForm.method_2();
			list_0.Add(fXSession);
			method_33();
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = new string[4]
			{
				fXSession.SessionName,
				ConnectionStatus.DISCONNECTED.ToString(),
				ConnectionStatus.DISCONNECTED.ToString(),
				Class439.smethod_0(-435380482)
			};
			rows.Add(values);
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[1].Style.BackColor = Color.Red;
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[2].Style.BackColor = Color.Red;
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[0].Style.SelectionBackColor = Color.Gray;
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[1].Style.SelectionBackColor = Color.Red;
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[2].Style.SelectionBackColor = Color.Red;
			dataGridView_0.CurrentCell = dataGridView_0.Rows[dataGridView_0.RowCount - 1].Cells[0];
			dataGridView_0.Rows[dataGridView_0.RowCount - 1].Selected = true;
			fxsession_0 = fXSession;
			method_39(fXSession);
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		if (fxsession_0 == null)
		{
			return;
		}
		if ((fxsession_0.QuotesSession as GInterface0).Status != 0 && (fxsession_0.TradeSession as GInterface0).Status != 0)
		{
			if (dataGridView_0.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_0.SelectedRows[0].Index;
			if (index >= 0 && (fxsession_0 == null || fxsession_0 != list_0[index]))
			{
				fxsession_0 = list_0[index];
			}
			GForm43 gForm = new GForm43(list_0, fxsession_0, string_2, string_4, gclass57_0);
			gForm.method_3();
			if (gForm.ShowDialog() == DialogResult.OK)
			{
				gForm.method_2();
				method_33();
				if (index >= 0)
				{
					dataGridView_0.Rows[index].Cells[0].Value = fxsession_0.SessionName;
				}
			}
		}
		else
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356957)), gclass57_0.method_3(Class439.smethod_0(-435356936)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		if (fxsession_0 == null || dataGridView_0.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dataGridView_0.SelectedRows[0].Index;
		if (method_48(index) && MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356943)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			fxsession_0 = null;
			list_0.RemoveAt(index);
			dataGridView_0.Rows.RemoveAt(index);
			method_33();
			if (list_0.Count > 0)
			{
				dataGridView_0.CurrentCell = dataGridView_0.Rows[0].Cells[0];
				dataGridView_0.Rows[0].Selected = true;
				fxsession_0 = list_0[0];
			}
		}
	}

	private bool method_48(int int_5)
	{
		Class703 @class = new Class703();
		@class.h_0 = this;
		@class.int_0 = int_5;
		try
		{
			for (int i = 0; i < list_1.Count; i++)
			{
				OneLegStrategy oneLegStrategy = list_1[i] as OneLegStrategy;
				OneLegRCStrategy oneLegRCStrategy = list_1[i] as OneLegRCStrategy;
				LockStrategy lockStrategy = list_1[i] as LockStrategy;
				CryptoLockStrategy cryptoLockStrategy = list_1[i] as CryptoLockStrategy;
				HedgeStrategy hedgeStrategy = list_1[i] as HedgeStrategy;
				TriangularStrategy triangularStrategy = list_1[i] as TriangularStrategy;
				StatisticalStrategy statisticalStrategy = list_1[i] as StatisticalStrategy;
				LPoolingStrategy lPoolingStrategy = list_1[i] as LPoolingStrategy;
				BrightTrioStrategy brightTrioStrategy = list_1[i] as BrightTrioStrategy;
				BrightDuoStrategy brightDuoStrategy = list_1[i] as BrightDuoStrategy;
				HybridHedgeStrategy hybridHedgeStrategy = list_1[i] as HybridHedgeStrategy;
				MultiHedgeStrategy multiHedgeStrategy = list_1[i] as MultiHedgeStrategy;
				string text = Class439.smethod_0(-435387785);
				string text2 = Class439.smethod_0(-435387811);
				if (oneLegStrategy == null || !(oneLegStrategy.SlowSessionName == list_0[@class.int_0].SessionName))
				{
					if (oneLegRCStrategy == null || !(oneLegRCStrategy.SlowSessionName == list_0[@class.int_0].SessionName))
					{
						if (lockStrategy == null || (!(lockStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(lockStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName)))
						{
							if (cryptoLockStrategy == null || (!(cryptoLockStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(cryptoLockStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName)))
							{
								if (hedgeStrategy == null || (!(hedgeStrategy.FXSession1Name == list_0[@class.int_0].SessionName) && !(hedgeStrategy.FXSession2Name == list_0[@class.int_0].SessionName)))
								{
									if (hybridHedgeStrategy == null || (!(hybridHedgeStrategy.FXSession1Name == list_0[@class.int_0].SessionName) && !(hybridHedgeStrategy.FXSession2Name == list_0[@class.int_0].SessionName)))
									{
										if (triangularStrategy == null || (!(triangularStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(triangularStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName) && !(triangularStrategy.SlowSessionName3 == list_0[@class.int_0].SessionName)))
										{
											if (statisticalStrategy == null || (!(statisticalStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(statisticalStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName)))
											{
												if (lPoolingStrategy == null || (!(lPoolingStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(lPoolingStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName)))
												{
													if (brightTrioStrategy == null || (!(brightTrioStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(brightTrioStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName) && !(brightTrioStrategy.SlowSessionName3 == list_0[@class.int_0].SessionName)))
													{
														if (brightDuoStrategy == null || (!(brightDuoStrategy.SlowSessionName1 == list_0[@class.int_0].SessionName) && !(brightDuoStrategy.SlowSessionName2 == list_0[@class.int_0].SessionName)))
														{
															if (multiHedgeStrategy != null)
															{
																if (multiHedgeStrategy.lstSessionCombination.Exists(@class.method_0))
																{
																	MessageBox.Show(text + multiHedgeStrategy.type.ToString() + Class439.smethod_0(-435387875) + multiHedgeStrategy.label + text2);
																	return false;
																}
																if (multiHedgeStrategy.lstSessionCombination.Exists(@class.method_1))
																{
																	MessageBox.Show(text + multiHedgeStrategy.type.ToString() + Class439.smethod_0(-435387875) + multiHedgeStrategy.label + text2);
																	return false;
																}
															}
															continue;
														}
														MessageBox.Show(text + brightDuoStrategy.type.ToString() + Class439.smethod_0(-435387875) + brightDuoStrategy.label + text2);
														return false;
													}
													MessageBox.Show(text + brightTrioStrategy.type.ToString() + Class439.smethod_0(-435387875) + brightTrioStrategy.label + text2);
													return false;
												}
												MessageBox.Show(text + lPoolingStrategy.type.ToString() + Class439.smethod_0(-435387875) + lPoolingStrategy.label + text2);
												return false;
											}
											MessageBox.Show(text + statisticalStrategy.type.ToString() + Class439.smethod_0(-435387875) + statisticalStrategy.label + text2);
											return false;
										}
										MessageBox.Show(text + triangularStrategy.type.ToString() + Class439.smethod_0(-435387875) + triangularStrategy.label + text2);
										return false;
									}
									MessageBox.Show(text + hybridHedgeStrategy.type.ToString() + Class439.smethod_0(-435387875) + hybridHedgeStrategy.label + text2);
									return false;
								}
								MessageBox.Show(text + hedgeStrategy.type.ToString() + Class439.smethod_0(-435387875) + hedgeStrategy.label + text2);
								return false;
							}
							MessageBox.Show(text + cryptoLockStrategy.type.ToString() + Class439.smethod_0(-435387875) + cryptoLockStrategy.label + text2);
							return false;
						}
						MessageBox.Show(text + lockStrategy.type.ToString() + Class439.smethod_0(-435387875) + lockStrategy.label + text2);
						return false;
					}
					MessageBox.Show(text + oneLegRCStrategy.type.ToString() + Class439.smethod_0(-435387875) + oneLegRCStrategy.label + text2);
					return false;
				}
				MessageBox.Show(text + oneLegStrategy.type.ToString() + Class439.smethod_0(-435387875) + oneLegStrategy.label + text2);
				return false;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435386910) + ex.Message);
			return false;
		}
		return true;
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		if (fxsession_0 == null)
		{
			return;
		}
		GForm10 gForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.Text == gclass57_0.method_3(Class439.smethod_0(-435356985)) + Class439.smethod_0(-435356964) + fxsession_0.SessionName)
			{
				gForm = openForm as GForm10;
			}
		}
		if (gForm == null)
		{
			gForm = new GForm10((fxsession_0.QuotesSession as GInterface0).ConnectionLog);
			gForm.Text = gclass57_0.method_3(Class439.smethod_0(-435356985)) + Class439.smethod_0(-435356964) + fxsession_0.SessionName;
			gForm.Show(this);
		}
		else
		{
			gForm.method_0();
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		if (fxsession_0 == null)
		{
			return;
		}
		GForm10 gForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.Text == gclass57_0.method_3(Class439.smethod_0(-435356972)) + Class439.smethod_0(-435356964) + fxsession_0.SessionName)
			{
				gForm = openForm as GForm10;
			}
		}
		if (gForm == null)
		{
			gForm = new GForm10((fxsession_0.TradeSession as GInterface0).ConnectionLog);
			gForm.Text = gclass57_0.method_3(Class439.smethod_0(-435356972)) + Class439.smethod_0(-435356964) + fxsession_0.SessionName;
			gForm.Show(this);
		}
		else
		{
			gForm.method_0();
		}
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		if (fxsession_0 != null)
		{
			new GForm5(fxsession_0, gclass57_0).Show();
		}
	}

	private bool method_49(object object_0, string string_16, out Color color_0, out string string_17)
	{
		GInterface0 gInterface = object_0 as GInterface0;
		string_17 = string.Empty;
		color_0 = Color.Red;
		if (gInterface.Status.ToString() != string_16)
		{
			string_17 = gInterface.Status.ToString();
			if (gInterface.Status == ConnectionStatus.DISCONNECTED || gInterface.Status == ConnectionStatus.BROKEN)
			{
				color_0 = Color.Red;
			}
			if (gInterface.Status == ConnectionStatus.CONNECTED)
			{
				color_0 = Color.Green;
			}
			if (gInterface.Status == ConnectionStatus.CONNECTING)
			{
				color_0 = Color.Yellow;
			}
			return true;
		}
		return false;
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		lock (list_3)
		{
			for (int i = 0; i < list_3.Count; i++)
			{
				try
				{
					if (list_3[i] != null)
					{
						method_0(list_3[i].type, list_3[i].text);
					}
				}
				catch
				{
				}
			}
			try
			{
				list_3.Clear();
			}
			catch
			{
			}
		}
		if (string_2 == string.Empty)
		{
			method_26();
		}
		if ((DateTime.Now - dateTime_1).TotalMinutes > (double)int_3)
		{
			dateTime_1 = DateTime.Now;
		}
		if ((DateTime.Now - dateTime_0).TotalMinutes >= (double)int_2)
		{
			method_13();
			Task.Run((Action)method_65);
			dateTime_0 = DateTime.Now;
			try
			{
				long totalMemory = GC.GetTotalMemory(forceFullCollection: true);
				if (totalMemory > 60000000L)
				{
					GC.Collect();
					long totalMemory2 = GC.GetTotalMemory(forceFullCollection: true);
					gclass48_0.method_0(Class439.smethod_0(-435357011), string.Format(Class439.smethod_0(-435357002), totalMemory - totalMemory2));
				}
			}
			catch
			{
			}
		}
		if (DateTime.Now > dateTime_3)
		{
			dateTime_3 = DateTime.Now;
		}
		try
		{
			for (int j = 0; j < list_0.Count; j++)
			{
				if (method_49(list_0[j].QuotesSession, dataGridView_0.Rows[j].Cells[1].Value.ToString(), out var color_, out var string_))
				{
					dataGridView_0.Rows[j].Cells[1].Style.SelectionBackColor = color_;
					dataGridView_0.Rows[j].Cells[1].Style.BackColor = color_;
					dataGridView_0.Rows[j].Cells[1].Value = string_;
				}
				if (method_49(list_0[j].TradeSession, dataGridView_0.Rows[j].Cells[2].Value.ToString(), out color_, out string_))
				{
					dataGridView_0.Rows[j].Cells[2].Style.SelectionBackColor = color_;
					dataGridView_0.Rows[j].Cells[2].Style.BackColor = color_;
					dataGridView_0.Rows[j].Cells[2].Value = string_;
				}
				if (dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value != null || dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value.ToString() != list_0[j].ping)
				{
					dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value = list_0[j].ping;
				}
				string text = Class439.smethod_0(-435408758);
				string text2 = Class439.smethod_0(-435408758);
				try
				{
					if ((list_0[j].TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
					{
						if ((list_0[j].quoteConnectionType == SessionType.MT5 && (DateTime.Now - (list_0[j].QuotesSession as GClass31).method_1()).TotalSeconds < 5.0) || (list_0[j].quoteConnectionType == SessionType.MT4 && (DateTime.Now - (list_0[j].QuotesSession as GClass28).method_1()).TotalSeconds < 5.0))
						{
							return;
						}
						text = (list_0[j].QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
						text2 = (list_0[j].QuotesSession as GInterface0).GetBalance().ToString(Class439.smethod_0(-435391441));
					}
				}
				catch
				{
				}
				if (dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value == null || dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value.ToString() != text)
				{
					dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = text;
				}
				if (dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value == null || dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value.ToString() != text2)
				{
					dataGridView_0.Rows[j].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value = text2;
				}
				if (list_0[j].ReconnectAfterFreeze && (list_0[j].QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && list_0[j].MaxFreezeInterval > 0 && (DateTime.Now - list_0[j].LastTickTime).TotalSeconds > (double)list_0[j].MaxFreezeInterval)
				{
					Class709 @class = new Class709();
					gclass48_0.method_0(gclass57_0.method_3(Class439.smethod_0(-435357058)), Class439.smethod_0(-435357065) + list_0[j].MaxFreezeInterval + Class439.smethod_0(-435357151));
					(list_0[j].QuotesSession as GInterface0).Disconnect();
					@class.fxsession_0 = list_0[j];
					new Thread(@class.method_0).Start();
					if (gclass32_0.bool_5)
					{
						list_3.Add(new PendingAlert(Class439.smethod_0(-435357136), list_0[j].SessionName + Class439.smethod_0(-435357177)));
					}
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			for (int k = 0; k < list_1.Count; k++)
			{
				method_43(k);
			}
		}
		catch (Exception)
		{
		}
		string text3 = Class439.smethod_0(-435357619);
		for (int l = 0; l < list_0.Count; l++)
		{
			try
			{
				if ((list_0[l].TradeSession as GInterface0).ConnectionLog.Count > 1000)
				{
					GClass30.smethod_12(text3 + Class439.smethod_0(-435380371) + list_0[l].SessionName + Class439.smethod_0(-435357604), (list_0[l].TradeSession as GInterface0).ConnectionLog, string.Empty, bool_0: false);
					(list_0[l].TradeSession as GInterface0).ConnectionLog.Clear();
				}
				if ((list_0[l].QuotesSession as GInterface0).ConnectionLog.Count > 1000 && list_0[l].QuotesSession != list_0[l].TradeSession)
				{
					GClass30.smethod_12(text3 + Class439.smethod_0(-435380371) + list_0[l].SessionName + Class439.smethod_0(-435357655), (list_0[l].QuotesSession as GInterface0).ConnectionLog, string.Empty, bool_0: false);
					(list_0[l].QuotesSession as GInterface0).ConnectionLog.Clear();
				}
			}
			catch
			{
			}
		}
	}

	private void method_50(object sender, EventArgs e)
	{
		if (gform27_0 == null)
		{
			gform27_0 = new GForm27(gclass48_0);
		}
		gform27_0.FormClosed += gform27_0_FormClosed;
		gform27_0.Show();
		gform27_0.BringToFront();
	}

	private void gform27_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform27_0 = null;
	}

	private void method_51(object sender, PaintEventArgs e)
	{
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
		{
			method_54();
		}
		else if (fxsession_0 != null)
		{
			Task.Run((Action)method_66);
		}
	}

	private void contextMenuStrip_0_Opening(object sender, CancelEventArgs e)
	{
	}

	private void method_52()
	{
		using List<FXSession>.Enumerator enumerator = list_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class708 @class = new Class708();
			@class.h_0 = this;
			@class.fxsession_0 = enumerator.Current;
			new Thread(@class.method_0).Start();
		}
	}

	private void method_53()
	{
		new Thread(method_67).Start();
	}

	private void method_54()
	{
		using List<FXSession>.Enumerator enumerator = list_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class705 obj = new Class705
			{
				fxsession_0 = enumerator.Current
			};
			(obj.fxsession_0.QuotesSession as GInterface0).OnConnectionStatusChanged -= method_45;
			(obj.fxsession_0.TradeSession as GInterface0).OnConnectionStatusChanged -= method_45;
			(obj.fxsession_0.QuotesSession as GInterface0).OnNewQuote -= method_46;
			(obj.fxsession_0.TradeSession as GInterface0).OnOrderUpdate -= method_47;
			new Task(obj.method_0).Start();
		}
	}

	private void H_FormClosed(object sender, FormClosedEventArgs e)
	{
		method_44();
		method_56();
		method_1();
		gclass90_0.method_0(string_3 + Class439.smethod_0(-435386235));
		for (int i = 0; i < list_1.Count; i++)
		{
			GClass10.smethod_0(list_1[i]).stop();
			if (GClass10.smethod_0(list_1[i]).type == StrategyType.OneLeg)
			{
				(list_1[i] as OneLegStrategy).SaveClosedOrders();
			}
		}
		Thread.Sleep(100);
		method_40(string.Empty);
		method_54();
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356187)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_1.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_1.SelectedRows[0].Index;
			GClass10.smethod_0(list_1[index]).stop();
			dataGridView_1.Rows.RemoveAt(index);
			list_1.RemoveAt(index);
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356174)) + Class439.smethod_0(-435356213) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		method_44();
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		OneLegStrategy oneLegStrategy = new OneLegStrategy(list_3);
		oneLegStrategy.arbStrategies = list_1;
		list_1.Add(oneLegStrategy);
		method_42(oneLegStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			oneLegStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void dataGridView_1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (bool_0)
		{
		}
		int rowIndex = e.RowIndex;
		_ = e.ColumnIndex;
		int num = rowIndex;
		if (num < list_1.Count && num >= 0)
		{
			if (e.ColumnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				GClass10.smethod_0(list_1[num]).enabled = Convert.ToBoolean(dataGridView_1.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex)
			{
				GClass10.smethod_0(list_1[num]).editParameters(list_1, list_0, string_2, gclass57_0);
				dataGridView_1.Rows[rowIndex].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value = GClass10.smethod_0(list_1[num]).label;
				dataGridView_1.Rows[rowIndex].Cells[dataGridViewTextBoxColumn_1.DisplayIndex].Value = GClass10.smethod_0(list_1[num]).connectionsInfo();
			}
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		try
		{
			if (dataGridView_1.SelectedRows.Count != 0)
			{
				int index = dataGridView_1.SelectedRows[0].Index;
				GClass10.smethod_0(list_1[index]).start();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356194)) + Class439.smethod_0(-435356213) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
	{
		try
		{
			if (dataGridView_1.SelectedRows.Count != 0)
			{
				int index = dataGridView_1.SelectedRows[0].Index;
				GClass10.smethod_0(list_1[index]).stop();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356201)) + Class439.smethod_0(-435356213) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_22_Click(object sender, EventArgs e)
	{
		Cursor.Current = Cursors.WaitCursor;
		method_33();
		method_44();
		method_40(string.Empty);
		method_1();
		gclass90_0.method_0(string_3 + Class439.smethod_0(-435386235));
		Cursor.Current = Cursors.Default;
	}

	private void method_55(string string_16, bool bool_1)
	{
		if (string_16 == string.Empty)
		{
			string_16 = Class439.smethod_0(-435356244) + DateTime.Now.ToString(Class439.smethod_0(-435356226)) + Class439.smethod_0(-435356279);
		}
		try
		{
			Directory.CreateDirectory(Class439.smethod_0(-435356284));
		}
		catch (Exception ex)
		{
			if (bool_1)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356266)) + Class439.smethod_0(-435356213) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		GClass30.smethod_14(Class439.smethod_0(-435356305) + string_3, Application.StartupPath + Class439.smethod_0(-435356300) + string_16);
		if (bool_1)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356348)) + Class439.smethod_0(-435406247) + string_16);
		}
	}

	private void toolStripMenuItem_23_Click(object sender, EventArgs e)
	{
		string string_ = Class439.smethod_0(-435356244) + DateTime.Now.ToString(Class439.smethod_0(-435356323)) + Class439.smethod_0(-435356279);
		method_55(string_, bool_1: true);
	}

	private void dataGridView_0_SelectionChanged(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			if (index >= 0 && (fxsession_0 == null || fxsession_0 != list_0[index]))
			{
				fxsession_0 = list_0[index];
			}
		}
	}

	private void toolStripMenuItem_25_Click(object sender, EventArgs e)
	{
		new GForm35(gclass88_0, list_2, string_3, gclass57_0).ShowDialog();
	}

	private void toolStripMenuItem_8_Click(object sender, EventArgs e)
	{
		// Telegram settings (bot token, user IDs, remote control, alerts) replace the old GForm47.
		using (TelegramSettingsForm form = new TelegramSettingsForm(this, gclass32_0))
		{
			if (form.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
		}
		gclass32_0.method_0(string_3 + Class439.smethod_0(-435385484));
		Telegram_Reload();
	}

	private void toolStripMenuItem_27_Click(object sender, EventArgs e)
	{
		if (gform27_0 == null)
		{
			gform27_0 = new GForm27(gclass48_0);
		}
		gform27_0.FormClosed += gform27_0_FormClosed;
		gform27_0.Show();
		gform27_0.BringToFront();
	}

	private void toolStripMenuItem_59_Click(object sender, EventArgs e)
	{
		LockStrategy lockStrategy = new LockStrategy(list_3);
		if (sender == toolStripMenuItem_37)
		{
			lockStrategy.type = StrategyType.Lock;
			lockStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_38)
		{
			lockStrategy.type = StrategyType.Lock;
			lockStrategy.singleSession = false;
		}
		if (sender == toolStripMenuItem_39)
		{
			lockStrategy.type = StrategyType.LockCL;
			lockStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_40)
		{
			lockStrategy.type = StrategyType.LockCL;
			lockStrategy.singleSession = false;
		}
		if (sender == toolStripMenuItem_41)
		{
			lockStrategy.type = StrategyType.LockCL2;
			lockStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_42)
		{
			lockStrategy.type = StrategyType.LockCL2;
			lockStrategy.singleSession = false;
		}
		if (sender == toolStripMenuItem_58)
		{
			lockStrategy.type = StrategyType.LockCL3;
			lockStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_59)
		{
			lockStrategy.type = StrategyType.LockCL3;
			lockStrategy.singleSession = false;
		}
		list_1.Add(lockStrategy);
		method_42(lockStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			lockStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_19_Click(object sender, EventArgs e)
	{
		HedgeStrategy hedgeStrategy = new HedgeStrategy(list_3);
		list_1.Add(hedgeStrategy);
		method_42(hedgeStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_35_Click(object sender, EventArgs e)
	{
		if (dataGridView_1.SelectedRows.Count != 0)
		{
			int index = dataGridView_1.SelectedRows[0].Index;
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.OneLeg)
			{
				OneLegStrategy oneLegStrategy = new OneLegStrategy(list_1[index] as OneLegStrategy);
				oneLegStrategy.arbStrategies = list_1;
				oneLegStrategy.AssignSessions(list_0);
				oneLegStrategy.CreateMappingList();
				list_1.Add(oneLegStrategy);
				method_42(oneLegStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.OneLegRC)
			{
				OneLegRCStrategy oneLegRCStrategy = new OneLegRCStrategy(list_1[index] as OneLegRCStrategy);
				oneLegRCStrategy.arbStrategies = list_1;
				oneLegRCStrategy.AssignSessions(list_0);
				oneLegRCStrategy.CreateMappingList();
				list_1.Add(oneLegRCStrategy);
				method_42(oneLegRCStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.Lock || GClass10.smethod_0(list_1[index]).type == StrategyType.LockCL || GClass10.smethod_0(list_1[index]).type == StrategyType.LockCL2 || GClass10.smethod_0(list_1[index]).type == StrategyType.LockCL3)
			{
				LockStrategy lockStrategy = new LockStrategy(list_1[index] as LockStrategy);
				lockStrategy.AssignSessions(list_0);
				list_1.Add(lockStrategy);
				method_42(lockStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.CryptoLock)
			{
				CryptoLockStrategy cryptoLockStrategy = new CryptoLockStrategy(list_1[index] as CryptoLockStrategy);
				cryptoLockStrategy.AssignSessions(list_0);
				list_1.Add(cryptoLockStrategy);
				method_42(cryptoLockStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.Hedge)
			{
				HedgeStrategy hedgeStrategy = new HedgeStrategy(list_1[index] as HedgeStrategy);
				hedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hedgeStrategy);
				method_42(hedgeStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.HybridHedge)
			{
				HybridHedgeStrategy hybridHedgeStrategy = new HybridHedgeStrategy(list_1[index] as HybridHedgeStrategy);
				hybridHedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hybridHedgeStrategy);
				method_42(hybridHedgeStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.HybridHedgeCL)
			{
				HybridHedgeCLStrategy hybridHedgeCLStrategy = new HybridHedgeCLStrategy(list_1[index] as HybridHedgeCLStrategy);
				hybridHedgeCLStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(hybridHedgeCLStrategy);
				method_42(hybridHedgeCLStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.MultiHedge)
			{
				MultiHedgeStrategy multiHedgeStrategy = new MultiHedgeStrategy(list_1[index] as MultiHedgeStrategy);
				multiHedgeStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(multiHedgeStrategy);
				method_42(multiHedgeStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.Triangular)
			{
				TriangularStrategy triangularStrategy = new TriangularStrategy(list_1[index] as TriangularStrategy);
				triangularStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(triangularStrategy);
				method_42(triangularStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.Statistical)
			{
				StatisticalStrategy statisticalStrategy = new StatisticalStrategy(list_1[index] as StatisticalStrategy);
				statisticalStrategy.AssignSessionsAndSymbols(list_0);
				list_1.Add(statisticalStrategy);
				method_42(statisticalStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.LPooling)
			{
				LPoolingStrategy lPoolingStrategy = new LPoolingStrategy(list_1[index] as LPoolingStrategy);
				lPoolingStrategy.AssignSessions(list_0);
				list_1.Add(lPoolingStrategy);
				method_42(lPoolingStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.BrightTrio)
			{
				BrightTrioStrategy brightTrioStrategy = new BrightTrioStrategy(list_1[index] as BrightTrioStrategy);
				brightTrioStrategy.AssignSessions(list_0);
				list_1.Add(brightTrioStrategy);
				method_42(brightTrioStrategy);
			}
			if (GClass10.smethod_0(list_1[index]).type == StrategyType.BrightDuo)
			{
				BrightDuoStrategy brightDuoStrategy = new BrightDuoStrategy(list_1[index] as BrightDuoStrategy);
				brightDuoStrategy.AssignSessions(list_0);
				list_1.Add(brightDuoStrategy);
				method_42(brightDuoStrategy);
			}
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_36_Click(object sender, EventArgs e)
	{
		if (fxsession_0 != null && dataGridView_0.SelectedRows.Count != 0)
		{
			_ = dataGridView_0.SelectedRows[0].Index;
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			if (GClass10.smethod_0(list_1[i]).status == StrategyStatus.Stopped)
			{
				GClass10.smethod_0(list_1[i]).start();
			}
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			if (GClass10.smethod_0(list_1[i]).status == StrategyStatus.Running)
			{
				GClass10.smethod_0(list_1[i]).stop();
			}
		}
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
	}

	private void dataGridView_1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
	{
	}

	private void dataGridView_1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
	}

	private void dataGridView_1_DragDrop(object sender, DragEventArgs e)
	{
	}

	private void dataGridView_1_DragOver(object sender, DragEventArgs e)
	{
	}

	private void toolStripMenuItem_44_Click(object sender, EventArgs e)
	{
		TriangularStrategy triangularStrategy = new TriangularStrategy(list_3);
		if (sender == toolStripMenuItem_43)
		{
			triangularStrategy.type = StrategyType.Triangular;
			triangularStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_44)
		{
			triangularStrategy.type = StrategyType.Triangular;
			triangularStrategy.singleSession = false;
		}
		list_1.Add(triangularStrategy);
		method_42(triangularStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_34_Click(object sender, EventArgs e)
	{
		try
		{
			if (dataGridView_1.SelectedRows.Count != 0)
			{
				int index = dataGridView_1.SelectedRows[0].Index;
				GClass10.smethod_0(list_1[index]).errorCounter = 0;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_48_Click(object sender, EventArgs e)
	{
		new GForm49().ShowDialog();
	}

	private void toolStripMenuItem_47_Click(object sender, EventArgs e)
	{
		if (bool_0)
		{
		}
		new GForm18(string_0, string_1).ShowDialog();
	}

	private void toolStripMenuItem_49_Click(object sender, EventArgs e)
	{
		Process.Start(Class439.smethod_0(-435356379));
	}

	private void toolStripMenuItem_50_Click(object sender, EventArgs e)
	{
		new GForm37().ShowDialog();
	}

	private void toolStripMenuItem_52_Click(object sender, EventArgs e)
	{
		StatisticalStrategy statisticalStrategy = new StatisticalStrategy(list_3);
		if (sender == toolStripMenuItem_51)
		{
			statisticalStrategy.type = StrategyType.Statistical;
			statisticalStrategy.singleSession = true;
		}
		if (sender == toolStripMenuItem_52)
		{
			statisticalStrategy.type = StrategyType.Statistical;
			statisticalStrategy.singleSession = false;
		}
		list_1.Add(statisticalStrategy);
		method_42(statisticalStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			statisticalStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_54_Click(object sender, EventArgs e)
	{
		if (gform16_0 == null)
		{
			gform16_0 = new GForm16(list_1, list_0, list_4, gclass57_0);
			gform16_0.FormClosed += gform16_0_FormClosed;
		}
		if (gform16_0.WindowState == FormWindowState.Minimized)
		{
			gform16_0.WindowState = FormWindowState.Normal;
		}
		gform16_0.Show();
		gform16_0.BringToFront();
	}

	private void gform16_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform16_0 = null;
	}

	private void toolStripMenuItem_55_Click(object sender, EventArgs e)
	{
		if (gform16_0 == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356433)));
			return;
		}
		try
		{
			if (dataGridView_1.SelectedRows.Count != 0)
			{
				int index = dataGridView_1.SelectedRows[0].Index;
				gform16_0.method_4(list_1[index]);
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_56()
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_3 + Class439.smethod_0(-435356443), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < list_4.Count; i++)
		{
			try
			{
				list_4[i].method_0(string_3 + Class439.smethod_0(-435356468) + i);
			}
			catch (Exception ex2)
			{
				MessageBox.Show(Class439.smethod_0(-435356497) + list_4[i].method_5() + Class439.smethod_0(-435356713) + ex2.Message);
			}
		}
	}

	private void method_57()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_3 + Class439.smethod_0(-435356443));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				GClass91 gClass = new GClass91();
				gClass.method_2(string_3 + Class439.smethod_0(-435356543) + subKeyNames[i]);
				list_4.Add(gClass);
			}
		}
	}

	private void toolStripMenuItem_56_Click(object sender, EventArgs e)
	{
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			long totalMemory = GC.GetTotalMemory(forceFullCollection: true);
			GC.Collect();
			long totalMemory2 = GC.GetTotalMemory(forceFullCollection: true);
			gclass48_0.method_0(Class439.smethod_0(-435357011), string.Format(Class439.smethod_0(-435356567), totalMemory - totalMemory2));
		}
		catch
		{
		}
		Cursor.Current = Cursors.Default;
	}

	private void toolStripMenuItem_61_Click(object sender, EventArgs e)
	{
		LPoolingStrategy lPoolingStrategy = new LPoolingStrategy(list_3);
		list_1.Add(lPoolingStrategy);
		method_42(lPoolingStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			lPoolingStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void H_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356590)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.No)
		{
			e.Cancel = true;
		}
	}

	private void toolStripMenuItem_62_Click(object sender, EventArgs e)
	{
		BrightTrioStrategy brightTrioStrategy = new BrightTrioStrategy(list_3);
		list_1.Add(brightTrioStrategy);
		method_42(brightTrioStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			brightTrioStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_63_Click(object sender, EventArgs e)
	{
		BrightDuoStrategy brightDuoStrategy = new BrightDuoStrategy(list_3);
		list_1.Add(brightDuoStrategy);
		method_42(brightDuoStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			brightDuoStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_64_Click(object sender, EventArgs e)
	{
		HybridHedgeStrategy hybridHedgeStrategy = new HybridHedgeStrategy(list_3);
		list_1.Add(hybridHedgeStrategy);
		method_42(hybridHedgeStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_65_Click(object sender, EventArgs e)
	{
		MultiHedgeStrategy multiHedgeStrategy = new MultiHedgeStrategy(list_3);
		list_1.Add(multiHedgeStrategy);
		method_42(multiHedgeStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_33_Click(object sender, EventArgs e)
	{
		if (sender == toolStripMenuItem_29)
		{
			interfaceLanguage_0 = InterfaceLanguage.EN;
		}
		if (sender == toolStripMenuItem_30)
		{
			interfaceLanguage_0 = InterfaceLanguage.RU;
		}
		if (sender == toolStripMenuItem_31)
		{
			interfaceLanguage_0 = InterfaceLanguage.ZH;
		}
		if (sender == toolStripMenuItem_60)
		{
			interfaceLanguage_0 = InterfaceLanguage.ZHX;
		}
		if (sender == toolStripMenuItem_32)
		{
			interfaceLanguage_0 = InterfaceLanguage.ES;
		}
		if (sender == toolStripMenuItem_33)
		{
			interfaceLanguage_0 = InterfaceLanguage.JA;
		}
		gclass90_0.CurrentLanguage = interfaceLanguage_0.ToString();
		string text = string_3 + Class439.smethod_0(-435386235);
		gclass90_0.method_0(text);
		MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356632)));
	}

	private async void toolStripMenuItem_66_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Class439.smethod_0(-435385874), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			gclass48_0.method_0(Class439.smethod_0(-435385976), Class439.smethod_0(-435385960));
			Task.Run((Func<Task>)method_68);
		}
	}

	private async Task method_58()
	{
		foreach (FXSession item in list_0)
		{
			await method_61(item);
		}
	}

	private void method_59(object sender, EventArgs e)
	{
	}

	private object method_60(object object_0, FXSession fxsession_1)
	{
		if (GClass10.smethod_0(object_0).type == StrategyType.OneLeg)
		{
			OneLegStrategy oneLegStrategy = new OneLegStrategy(object_0 as OneLegStrategy);
			oneLegStrategy.arbStrategies = list_1;
			oneLegStrategy.SlowSession = fxsession_1;
			oneLegStrategy.SlowSessionName = fxsession_1.SessionName;
			oneLegStrategy.CreateMappingList();
			list_1.Add(oneLegStrategy);
			method_42(oneLegStrategy);
			return oneLegStrategy;
		}
		if (GClass10.smethod_0(object_0).type == StrategyType.OneLegRC)
		{
			OneLegRCStrategy oneLegRCStrategy = new OneLegRCStrategy(object_0 as OneLegRCStrategy);
			oneLegRCStrategy.arbStrategies = list_1;
			oneLegRCStrategy.SlowSession = fxsession_1;
			oneLegRCStrategy.SlowSessionName = fxsession_1.SessionName;
			oneLegRCStrategy.CreateMappingList();
			list_1.Add(oneLegRCStrategy);
			method_42(oneLegRCStrategy);
			return oneLegRCStrategy;
		}
		if (GClass10.smethod_0(object_0).type != StrategyType.Lock && GClass10.smethod_0(object_0).type != StrategyType.LockCL && GClass10.smethod_0(object_0).type != StrategyType.LockCL2 && GClass10.smethod_0(object_0).type != StrategyType.LockCL3)
		{
			if (GClass10.smethod_0(GClass10.smethod_0(object_0)).type == StrategyType.CryptoLock)
			{
				CryptoLockStrategy cryptoLockStrategy = new CryptoLockStrategy(object_0 as CryptoLockStrategy);
				cryptoLockStrategy.SlowSession1 = fxsession_1;
				cryptoLockStrategy.SlowSession2 = fxsession_1;
				cryptoLockStrategy.SlowSessionName1 = fxsession_1.SessionName;
				cryptoLockStrategy.SlowSessionName2 = fxsession_1.SessionName;
				list_1.Add(cryptoLockStrategy);
				method_42(cryptoLockStrategy);
				return cryptoLockStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.Hedge)
			{
				HedgeStrategy hedgeStrategy = new HedgeStrategy(object_0 as HedgeStrategy);
				hedgeStrategy.FXSession1 = fxsession_1;
				hedgeStrategy.FXSession2 = fxsession_1;
				hedgeStrategy.FXSession1Name = fxsession_1.SessionName;
				hedgeStrategy.FXSession2Name = fxsession_1.SessionName;
				list_1.Add(hedgeStrategy);
				method_42(hedgeStrategy);
				return hedgeStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.Triangular)
			{
				TriangularStrategy triangularStrategy = new TriangularStrategy(object_0 as TriangularStrategy);
				triangularStrategy.SlowSession1 = fxsession_1;
				triangularStrategy.SlowSession2 = fxsession_1;
				triangularStrategy.SlowSession3 = fxsession_1;
				triangularStrategy.SlowSessionName1 = fxsession_1.SessionName;
				triangularStrategy.SlowSessionName2 = fxsession_1.SessionName;
				triangularStrategy.SlowSessionName3 = fxsession_1.SessionName;
				list_1.Add(triangularStrategy);
				method_42(triangularStrategy);
				return triangularStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.Statistical)
			{
				StatisticalStrategy statisticalStrategy = new StatisticalStrategy(object_0 as StatisticalStrategy);
				statisticalStrategy.SlowSession1 = fxsession_1;
				statisticalStrategy.SlowSession2 = fxsession_1;
				statisticalStrategy.SlowSessionName1 = fxsession_1.SessionName;
				statisticalStrategy.SlowSessionName2 = fxsession_1.SessionName;
				list_1.Add(statisticalStrategy);
				method_42(statisticalStrategy);
				return statisticalStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.LPooling)
			{
				LPoolingStrategy lPoolingStrategy = new LPoolingStrategy(object_0 as LPoolingStrategy);
				lPoolingStrategy.SlowSession1 = fxsession_1;
				lPoolingStrategy.SlowSession2 = fxsession_1;
				lPoolingStrategy.SlowSessionName1 = fxsession_1.SessionName;
				lPoolingStrategy.SlowSessionName2 = fxsession_1.SessionName;
				list_1.Add(lPoolingStrategy);
				method_42(lPoolingStrategy);
				return lPoolingStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.BrightTrio)
			{
				BrightTrioStrategy brightTrioStrategy = new BrightTrioStrategy(object_0 as BrightTrioStrategy);
				brightTrioStrategy.SlowSession1 = fxsession_1;
				brightTrioStrategy.SlowSession2 = fxsession_1;
				brightTrioStrategy.SlowSession3 = fxsession_1;
				brightTrioStrategy.SlowSessionName1 = fxsession_1.SessionName;
				brightTrioStrategy.SlowSessionName2 = fxsession_1.SessionName;
				brightTrioStrategy.SlowSessionName3 = fxsession_1.SessionName;
				brightTrioStrategy.AssignSessions(list_0);
				list_1.Add(brightTrioStrategy);
				method_42(brightTrioStrategy);
				return brightTrioStrategy;
			}
			if (GClass10.smethod_0(object_0).type == StrategyType.BrightDuo)
			{
				BrightDuoStrategy brightDuoStrategy = new BrightDuoStrategy(object_0 as BrightDuoStrategy);
				brightDuoStrategy.SlowSession1 = fxsession_1;
				brightDuoStrategy.SlowSession2 = fxsession_1;
				brightDuoStrategy.SlowSessionName1 = fxsession_1.SessionName;
				brightDuoStrategy.SlowSessionName2 = fxsession_1.SessionName;
				list_1.Add(brightDuoStrategy);
				method_42(brightDuoStrategy);
				return brightDuoStrategy;
			}
			return null;
		}
		LockStrategy lockStrategy = new LockStrategy(object_0 as LockStrategy);
		lockStrategy.SlowSession1 = fxsession_1;
		lockStrategy.SlowSession2 = fxsession_1;
		lockStrategy.SlowSessionName1 = fxsession_1.SessionName;
		lockStrategy.SlowSessionName2 = fxsession_1.SessionName;
		list_1.Add(lockStrategy);
		method_42(lockStrategy);
		return lockStrategy;
	}

	private void toolStripMenuItem_67_Click(object sender, EventArgs e)
	{
		if (openFileDialog_0.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(openFileDialog_0.FileName);
		int num = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Trim().Length == 0 || !text.Contains(Class439.smethod_0(-435414108)) || text.Replace(Class439.smethod_0(-435414108), string.Empty).Trim() == string.Empty)
			{
				continue;
			}
			string[] array3 = text.Split(',');
			if (array3.Length == 0 || array3.Length < 6)
			{
				continue;
			}
			try
			{
				FXSession fXSession = new FXSession();
				fXSession.SessionName = array3[0];
				fXSession.ConnectOnStartup = true;
				if (array3.Length < 7)
				{
					fXSession.quoteConnectionType = SessionType.MT4;
				}
				else
				{
					fXSession.quoteConnectionType = (SessionType)Enum.Parse(typeof(SessionType), array3[6]);
				}
				if (fXSession.quoteConnectionType == SessionType.MT4)
				{
					fXSession.QuotesSession = new GClass28();
					fXSession.tradeConnectionType = SessionType.MT4;
					fXSession.TradeSession = fXSession.QuotesSession;
					(fXSession.QuotesSession as GClass28).method_0(array3[1]);
					(fXSession.QuotesSession as GClass28).int_1 = int.Parse(array3[2]);
					(fXSession.QuotesSession as GClass28).uint_0 = uint.Parse(array3[3]);
					(fXSession.QuotesSession as GClass28).string_6 = array3[4];
					(fXSession.QuotesSession as GClass28).SymbolsFilePath = array3[5];
					(fXSession.QuotesSession as GClass28).SymbolsList.LoadSymbolsListFromFile(array3[5]);
					(fXSession.QuotesSession as GClass28).SymbolsList.ForEach(Class706.class706_0.method_4);
				}
				if (fXSession.quoteConnectionType == SessionType.MT5)
				{
					fXSession.QuotesSession = new GClass31();
					fXSession.tradeConnectionType = SessionType.MT5;
					fXSession.TradeSession = fXSession.QuotesSession;
					(fXSession.QuotesSession as GClass31).mt5ConnectionType_0 = MT5ConnectionType.Direct;
					(fXSession.QuotesSession as GClass31).method_0(array3[1]);
					(fXSession.QuotesSession as GClass31).int_1 = int.Parse(array3[2]);
					(fXSession.QuotesSession as GClass31).ulong_0 = uint.Parse(array3[3]);
					(fXSession.QuotesSession as GClass31).string_2 = array3[4];
					(fXSession.QuotesSession as GClass31).SymbolsFilePath = array3[5];
					(fXSession.QuotesSession as GClass31).SymbolsList.LoadSymbolsListFromFile(array3[5]);
					(fXSession.QuotesSession as GClass31).SymbolsList.ForEach(Class706.class706_0.method_5);
				}
				list_0.Add(fXSession);
				(fXSession.QuotesSession as GInterface0).SymbolsList.SortAsc();
				(fXSession.TradeSession as GInterface0).SymbolsList.SortAsc();
				method_39(fXSession);
				method_36(fXSession);
				if (array3.Length > 7 && array3[7] != string.Empty)
				{
					string[] array4 = array3[7].Split(';');
					for (int j = 0; j < array4.Length; j++)
					{
						Class702 @class = new Class702();
						@class.string_0 = array4[j];
						object obj = list_1.FirstOrDefault(@class.method_0);
						if (obj != null)
						{
							GClass10.smethod_0(method_60(obj, fXSession)).label = array3[0];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(Class439.smethod_0(-435356634) + text + Class439.smethod_0(-435356661) + ex.Message);
				continue;
			}
			num++;
		}
		MessageBox.Show(string.Format(Class439.smethod_0(-435356643), num));
	}

	private void toolStripMenuItem_68_Click(object sender, EventArgs e)
	{
		Class710 @class = new Class710();
		if (MessageBox.Show(Class439.smethod_0(-435355661), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		@class.list_0 = new List<object>();
		for (int i = 0; i < list_1.Count; i++)
		{
			GClass10.smethod_0(list_1[i]).stop();
			if (GClass10.smethod_0(list_1[i]).enabled)
			{
				@class.list_0.Add(list_1[i]);
			}
		}
		list_1.RemoveAll(@class.method_0);
		method_44();
		dataGridView_1.Rows.Clear();
		foreach (object item in list_1)
		{
			method_42(item);
		}
	}

	private void dataGridView_1_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		bool enabled;
		if (e.ColumnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex && MessageBox.Show((enabled = (Control.ModifierKeys & Keys.Control) == Keys.Control) ? Class439.smethod_0(-435355792) : Class439.smethod_0(-435355715), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			for (int i = 0; i < list_1.Count; i++)
			{
				GClass10.smethod_0(list_1[i]).enabled = enabled;
			}
		}
	}

	private void toolStripMenuItem_69_Click(object sender, EventArgs e)
	{
		if (new GForm4(list_0, list_1).ShowDialog() == DialogResult.OK)
		{
			method_33();
			dataGridView_0.Rows.Clear();
			method_37();
		}
	}

	private void menuStrip_0_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void toolStripMenuItem_70_Click(object sender, EventArgs e)
	{
		HybridHedgeCLStrategy hybridHedgeCLStrategy = new HybridHedgeCLStrategy(list_3);
		list_1.Add(hybridHedgeCLStrategy);
		method_42(hybridHedgeCLStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_71_Click(object sender, EventArgs e)
	{
		CryptoLockStrategy cryptoLockStrategy = new CryptoLockStrategy(list_3);
		list_1.Add(cryptoLockStrategy);
		method_42(cryptoLockStrategy);
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	private void toolStripMenuItem_72_Click(object sender, EventArgs e)
	{
		OneLegRCStrategy oneLegRCStrategy = new OneLegRCStrategy(list_3);
		oneLegRCStrategy.arbStrategies = list_1;
		list_1.Add(oneLegRCStrategy);
		method_42(oneLegRCStrategy);
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356224)), gclass57_0.method_3(Class439.smethod_0(-435385934)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			oneLegRCStrategy.ApplySymbolTemplate();
		}
		GClass10.smethod_0(list_1[list_1.Count - 1]).editParameters(list_1, list_0, string_2, gclass57_0);
	}

	public async Task<bool> method_61(FXSession fxsession_1)
	{
		if ((fxsession_1.QuotesSession as GInterface0).Status != 0)
		{
			return true;
		}
		if (fxsession_1.quoteConnectionType == SessionType.MT4)
		{
			GClass28 gClass = fxsession_1.QuotesSession as GClass28;
			TradingAPI.MT4Server.Order[] array = null;
			if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				QuoteClient quoteClient_ = gClass.quoteClient_0;
				if (quoteClient_ == null || !quoteClient_.Connected)
				{
					return false;
				}
				array = quoteClient_.GetOpenedOrders();
			}
			if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Terminal)
			{
				if (gClass.gclass50_0 == null)
				{
					return false;
				}
				if (gClass.gclass50_0.gclass39_0 == null || !gClass.gclass50_0.gclass39_0.bool_0)
				{
					return false;
				}
				array = gClass.gclass50_0.gclass39_0.method_0();
			}
			if (array.Length == 0)
			{
				return true;
			}
			gClass.WriteToLog(Class439.smethod_0(-435386666));
			int tickCount = Environment.TickCount;
			while ((array = gClass.quoteClient_0.GetOpenedOrders()).Length != 0)
			{
				int ticket = array[0].Ticket;
				try
				{
					double price = ((array[0].Type == Op.Buy) ? gClass.quoteClient_0.GetQuote(array[0].Symbol).Ask : gClass.quoteClient_0.GetQuote(array[0].Symbol).Bid);
					TradingAPI.MT4Server.Order order = gClass.orderClient_0.OrderClose(array[0].Symbol, array[0].Ticket, array[0].Lots, price, 100);
					if (order != null)
					{
						gClass.WriteToLog(Class439.smethod_0(-435386702) + order.Ticket + Class439.smethod_0(-435386737));
					}
				}
				catch (Exception ex)
				{
					gClass.WriteToLog(Class439.smethod_0(-435386723) + ticket + Class439.smethod_0(-435386754) + ex.Message);
				}
				if (Environment.TickCount - tickCount <= 60000)
				{
					Thread.Sleep(1000);
					continue;
				}
				gclass48_0.method_0(fxsession_1.SessionName, string.Format(Class439.smethod_0(-435386802), array.Length));
				break;
			}
			gclass48_0.method_0(fxsession_1.SessionName, Class439.smethod_0(-435386867));
		}
		if (fxsession_1.quoteConnectionType == SessionType.MT5)
		{
			GClass31 gClass2 = fxsession_1.QuotesSession as GClass31;
			if (gClass2.mt5ConnectionType_0 != MT5ConnectionType.Direct)
			{
				return false;
			}
			if (gClass2.mt5API_0 == null)
			{
				return false;
			}
			if (!gClass2.mt5API_0.Connected)
			{
				return false;
			}
			mtapi.mt5.Order[] openedOrders = gClass2.mt5API_0.GetOpenedOrders();
			if (openedOrders == null)
			{
				return false;
			}
			int tickCount2 = Environment.TickCount;
			if (openedOrders.Length == 0)
			{
				return true;
			}
			gClass2.WriteToLog(Class439.smethod_0(-435386666));
			while ((openedOrders = gClass2.mt5API_0.GetOpenedOrders()).Length != 0)
			{
				long ticket2 = openedOrders[0].Ticket;
				try
				{
					double price2 = ((openedOrders[0].OrderType == OrderType.Buy) ? gClass2.mt5API_0.GetQuote(openedOrders[0].Symbol).Ask : gClass2.mt5API_0.GetQuote(openedOrders[0].Symbol).Bid);
					mtapi.mt5.Order order2 = gClass2.mt5API_0.OrderClose(openedOrders[0].Ticket, openedOrders[0].Symbol, price2, openedOrders[0].Lots, openedOrders[0].OrderType, 100uL);
					if (order2 != null)
					{
						gClass2.WriteToLog(Class439.smethod_0(-435386702) + order2.Ticket + Class439.smethod_0(-435386737));
					}
				}
				catch (Exception ex2)
				{
					gClass2.WriteToLog(Class439.smethod_0(-435386723) + ticket2 + Class439.smethod_0(-435386754) + ex2.Message);
				}
				if (Environment.TickCount - tickCount2 <= 60000)
				{
					Thread.Sleep(1000);
					continue;
				}
				gclass48_0.method_0(fxsession_1.SessionName, string.Format(Class439.smethod_0(-435386802), openedOrders.Length));
				break;
			}
			gclass48_0.method_0(fxsession_1.SessionName, Class439.smethod_0(-435386867));
		}
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_62()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
		menuStrip_0 = new MenuStrip();
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_36 = new ToolStripMenuItem();
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		toolStripMenuItem_69 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_24 = new ToolStripMenuItem();
		toolStripMenuItem_25 = new ToolStripMenuItem();
		toolStripMenuItem_21 = new ToolStripMenuItem();
		toolStripMenuItem_22 = new ToolStripMenuItem();
		toolStripMenuItem_23 = new ToolStripMenuItem();
		toolStripMenuItem_28 = new ToolStripMenuItem();
		toolStripMenuItem_29 = new ToolStripMenuItem();
		toolStripMenuItem_30 = new ToolStripMenuItem();
		toolStripMenuItem_31 = new ToolStripMenuItem();
		toolStripMenuItem_60 = new ToolStripMenuItem();
		toolStripMenuItem_32 = new ToolStripMenuItem();
		toolStripMenuItem_33 = new ToolStripMenuItem();
		toolStripMenuItem_56 = new ToolStripMenuItem();
		toolStripMenuItem_53 = new ToolStripMenuItem();
		toolStripMenuItem_54 = new ToolStripMenuItem();
		toolStripMenuItem_66 = new ToolStripMenuItem();
		toolStripMenuItem_67 = new ToolStripMenuItem();
		toolStripMenuItem_26 = new ToolStripMenuItem();
		toolStripMenuItem_27 = new ToolStripMenuItem();
		toolStripMenuItem_46 = new ToolStripMenuItem();
		toolStripMenuItem_47 = new ToolStripMenuItem();
		toolStripMenuItem_48 = new ToolStripMenuItem();
		toolStripMenuItem_49 = new ToolStripMenuItem();
		toolStripMenuItem_50 = new ToolStripMenuItem();
		panel_0 = new Panel();
		dataGridView_0 = new DataGridView();
		panel_1 = new Panel();
		panel_2 = new Panel();
		button_0 = new Button();
		button_1 = new Button();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		splitter_0 = new Splitter();
		panel_3 = new Panel();
		panel_5 = new Panel();
		dataGridView_1 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn_0 = new DataGridViewButtonColumn();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_9 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		toolStripMenuItem_16 = new ToolStripMenuItem();
		toolStripMenuItem_37 = new ToolStripMenuItem();
		toolStripMenuItem_38 = new ToolStripMenuItem();
		toolStripMenuItem_17 = new ToolStripMenuItem();
		toolStripMenuItem_39 = new ToolStripMenuItem();
		toolStripMenuItem_40 = new ToolStripMenuItem();
		toolStripMenuItem_18 = new ToolStripMenuItem();
		toolStripMenuItem_41 = new ToolStripMenuItem();
		toolStripMenuItem_42 = new ToolStripMenuItem();
		toolStripMenuItem_57 = new ToolStripMenuItem();
		toolStripMenuItem_58 = new ToolStripMenuItem();
		toolStripMenuItem_59 = new ToolStripMenuItem();
		toolStripMenuItem_19 = new ToolStripMenuItem();
		toolStripMenuItem_45 = new ToolStripMenuItem();
		toolStripMenuItem_43 = new ToolStripMenuItem();
		toolStripMenuItem_44 = new ToolStripMenuItem();
		toolStripMenuItem_20 = new ToolStripMenuItem();
		toolStripMenuItem_51 = new ToolStripMenuItem();
		toolStripMenuItem_52 = new ToolStripMenuItem();
		toolStripMenuItem_61 = new ToolStripMenuItem();
		toolStripMenuItem_62 = new ToolStripMenuItem();
		toolStripMenuItem_63 = new ToolStripMenuItem();
		toolStripMenuItem_64 = new ToolStripMenuItem();
		toolStripMenuItem_65 = new ToolStripMenuItem();
		toolStripMenuItem_70 = new ToolStripMenuItem();
		toolStripMenuItem_71 = new ToolStripMenuItem();
		toolStripMenuItem_72 = new ToolStripMenuItem();
		toolStripMenuItem_10 = new ToolStripMenuItem();
		toolStripMenuItem_11 = new ToolStripMenuItem();
		toolStripMenuItem_12 = new ToolStripMenuItem();
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		toolStripMenuItem_34 = new ToolStripMenuItem();
		toolStripMenuItem_35 = new ToolStripMenuItem();
		toolStripMenuItem_55 = new ToolStripMenuItem();
		toolStripMenuItem_68 = new ToolStripMenuItem();
		splitter_1 = new Splitter();
		panel_4 = new Panel();
		button_2 = new Button();
		button_3 = new Button();
		openFileDialog_0 = new OpenFileDialog();
		dataGridViewTextBoxColumn_6 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_7 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_8 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_9 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_10 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_11 = new DataGridViewTextBoxColumn();
		menuStrip_0.SuspendLayout();
		panel_0.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		panel_1.SuspendLayout();
		panel_2.SuspendLayout();
		panel_3.SuspendLayout();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		panel_4.SuspendLayout();
		SuspendLayout();
		menuStrip_0.ImageScalingSize = new Size(20, 20);
		menuStrip_0.Items.AddRange(new ToolStripItem[8] { toolStripMenuItem_0, toolStripMenuItem_7, toolStripMenuItem_24, toolStripMenuItem_21, toolStripMenuItem_53, toolStripMenuItem_26, toolStripMenuItem_46, toolStripMenuItem_50 });
		menuStrip_0.Location = new Point(0, 0);
		menuStrip_0.Name = Class439.smethod_0(-435355850);
		menuStrip_0.Padding = new Padding(4, 2, 0, 2);
		menuStrip_0.Size = new Size(1301, 24);
		menuStrip_0.TabIndex = 6;
		menuStrip_0.Text = Class439.smethod_0(-435355850);
		menuStrip_0.ItemClicked += menuStrip_0_ItemClicked;
		toolStripMenuItem_0.DropDownItems.AddRange(new ToolStripItem[8] { toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_36, toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6, toolStripMenuItem_69 });
		toolStripMenuItem_0.Name = Class439.smethod_0(-435355897);
		toolStripMenuItem_0.Size = new Size(63, 20);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435355929);
		toolStripMenuItem_1.Name = Class439.smethod_0(-435355914);
		toolStripMenuItem_1.Size = new Size(140, 22);
		toolStripMenuItem_1.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20294".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435355992);
		toolStripMenuItem_2.Size = new Size(140, 22);
		toolStripMenuItem_2.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20295".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_3.Size = new Size(140, 22);
		toolStripMenuItem_3.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20296".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_36.Name = Class439.smethod_0(-435356010);
		toolStripMenuItem_36.Size = new Size(140, 22);
		toolStripMenuItem_36.Text = Class439.smethod_0(-435355939);
		toolStripMenuItem_36.Visible = false;
		toolStripMenuItem_36.Click += toolStripMenuItem_36_Click;
		toolStripMenuItem_4.Name = Class439.smethod_0(-435356086);
		toolStripMenuItem_4.Size = new Size(140, 22);
		toolStripMenuItem_4.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20297".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		toolStripMenuItem_5.Name = Class439.smethod_0(-435356105);
		toolStripMenuItem_5.Size = new Size(140, 22);
		toolStripMenuItem_5.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20298".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435363353);
		toolStripMenuItem_6.Size = new Size(140, 22);
		toolStripMenuItem_6.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20298\u20299".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		toolStripMenuItem_69.Name = Class439.smethod_0(-435363414);
		toolStripMenuItem_69.Size = new Size(140, 22);
		toolStripMenuItem_69.Text = Class439.smethod_0(-435363452);
		toolStripMenuItem_69.Click += toolStripMenuItem_69_Click;
		toolStripMenuItem_7.DropDownItems.AddRange(new ToolStripItem[1] { toolStripMenuItem_8 });
		toolStripMenuItem_7.Name = Class439.smethod_0(-435363478);
		toolStripMenuItem_7.Size = new Size(49, 20);
		toolStripMenuItem_7.Text = "Telegram";
		toolStripMenuItem_8.Name = Class439.smethod_0(-435363519);
		toolStripMenuItem_8.Size = new Size(210, 22);
		toolStripMenuItem_8.Text = "Telegram settings…";
		toolStripMenuItem_8.Click += toolStripMenuItem_8_Click;
		toolStripMenuItem_24.DropDownItems.AddRange(new ToolStripItem[1] { toolStripMenuItem_25 });
		toolStripMenuItem_24.Name = Class439.smethod_0(-435363568);
		toolStripMenuItem_24.Size = new Size(48, 20);
		toolStripMenuItem_24.Text = Class439.smethod_0(-435363588);
		toolStripMenuItem_25.Name = Class439.smethod_0(-435363637);
		toolStripMenuItem_25.Size = new Size(184, 22);
		toolStripMenuItem_25.Text = Class439.smethod_0(-435363674);
		toolStripMenuItem_25.Click += toolStripMenuItem_25_Click;
		toolStripMenuItem_21.DropDownItems.AddRange(new ToolStripItem[4] { toolStripMenuItem_22, toolStripMenuItem_23, toolStripMenuItem_28, toolStripMenuItem_56 });
		toolStripMenuItem_21.Name = Class439.smethod_0(-435363710);
		toolStripMenuItem_21.Size = new Size(61, 20);
		toolStripMenuItem_21.Text = Class439.smethod_0(-435363742);
		toolStripMenuItem_22.Name = Class439.smethod_0(-435363715);
		toolStripMenuItem_22.Size = new Size(194, 22);
		toolStripMenuItem_22.Text = Class439.smethod_0(-435363751);
		toolStripMenuItem_22.Click += toolStripMenuItem_22_Click;
		toolStripMenuItem_23.Name = Class439.smethod_0(-435363756);
		toolStripMenuItem_23.Size = new Size(194, 22);
		toolStripMenuItem_23.Text = Class439.smethod_0(-435363786);
		toolStripMenuItem_23.Click += toolStripMenuItem_23_Click;
		toolStripMenuItem_28.DropDownItems.AddRange(new ToolStripItem[6] { toolStripMenuItem_29, toolStripMenuItem_30, toolStripMenuItem_31, toolStripMenuItem_60, toolStripMenuItem_32, toolStripMenuItem_33 });
		toolStripMenuItem_28.Name = Class439.smethod_0(-435363837);
		toolStripMenuItem_28.Size = new Size(194, 22);
		toolStripMenuItem_28.Text = Class439.smethod_0(-435362848);
		toolStripMenuItem_29.Name = Class439.smethod_0(-435362829);
		toolStripMenuItem_29.Size = new Size(123, 22);
		toolStripMenuItem_29.Text = Class439.smethod_0(-435362862);
		toolStripMenuItem_29.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_30.Name = Class439.smethod_0(-435362900);
		toolStripMenuItem_30.Size = new Size(123, 22);
		toolStripMenuItem_30.Text = Class439.smethod_0(-435362929);
		toolStripMenuItem_30.Visible = false;
		toolStripMenuItem_30.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_31.Name = Class439.smethod_0(-435362928);
		toolStripMenuItem_31.Size = new Size(123, 22);
		toolStripMenuItem_31.Text = Class439.smethod_0(-435362994);
		toolStripMenuItem_31.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_60.Name = Class439.smethod_0(-435362983);
		toolStripMenuItem_60.Size = new Size(123, 22);
		toolStripMenuItem_60.Text = Class439.smethod_0(-435363018);
		toolStripMenuItem_60.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_32.Name = Class439.smethod_0(-435363071);
		toolStripMenuItem_32.Size = new Size(123, 22);
		toolStripMenuItem_32.Text = Class439.smethod_0(-435363104);
		toolStripMenuItem_32.Visible = false;
		toolStripMenuItem_32.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_33.Name = Class439.smethod_0(-435363086);
		toolStripMenuItem_33.Size = new Size(123, 22);
		toolStripMenuItem_33.Text = Class439.smethod_0(-435363118);
		toolStripMenuItem_33.Visible = false;
		toolStripMenuItem_33.Click += toolStripMenuItem_33_Click;
		toolStripMenuItem_56.Name = Class439.smethod_0(-435363153);
		toolStripMenuItem_56.Size = new Size(194, 22);
		toolStripMenuItem_56.Text = Class439.smethod_0(-435363196);
		toolStripMenuItem_56.Click += toolStripMenuItem_56_Click;
		toolStripMenuItem_53.DropDownItems.AddRange(new ToolStripItem[3] { toolStripMenuItem_54, toolStripMenuItem_66, toolStripMenuItem_67 });
		toolStripMenuItem_53.Name = Class439.smethod_0(-435363230);
		toolStripMenuItem_53.Size = new Size(47, 20);
		toolStripMenuItem_53.Text = Class439.smethod_0(-435363249);
		toolStripMenuItem_54.Name = Class439.smethod_0(-435363237);
		toolStripMenuItem_54.Size = new Size(210, 22);
		toolStripMenuItem_54.Text = Class439.smethod_0(-435363268);
		toolStripMenuItem_54.Click += toolStripMenuItem_54_Click;
		toolStripMenuItem_66.Name = Class439.smethod_0(-435363327);
		toolStripMenuItem_66.Size = new Size(210, 22);
		toolStripMenuItem_66.Text = Class439.smethod_0(-435362315);
		toolStripMenuItem_66.Click += toolStripMenuItem_66_Click;
		toolStripMenuItem_67.Name = Class439.smethod_0(-435362348);
		toolStripMenuItem_67.Size = new Size(210, 22);
		toolStripMenuItem_67.Text = Class439.smethod_0(-435362418);
		toolStripMenuItem_67.Click += toolStripMenuItem_67_Click;
		toolStripMenuItem_26.DropDownItems.AddRange(new ToolStripItem[1] { toolStripMenuItem_27 });
		toolStripMenuItem_26.Name = Class439.smethod_0(-435362416);
		toolStripMenuItem_26.Size = new Size(57, 20);
		toolStripMenuItem_26.Text = Class439.smethod_0(-435386508);
		toolStripMenuItem_27.Name = Class439.smethod_0(-435362445);
		toolStripMenuItem_27.Size = new Size(139, 22);
		toolStripMenuItem_27.Text = Class439.smethod_0(-435362474);
		toolStripMenuItem_27.Click += toolStripMenuItem_27_Click;
		toolStripMenuItem_46.DropDownItems.AddRange(new ToolStripItem[3] { toolStripMenuItem_47, toolStripMenuItem_48, toolStripMenuItem_49 });
		toolStripMenuItem_46.Name = Class439.smethod_0(-435362523);
		toolStripMenuItem_46.Size = new Size(44, 20);
		toolStripMenuItem_46.Text = Class439.smethod_0(-435362559);
		toolStripMenuItem_47.Name = Class439.smethod_0(-435362532);
		toolStripMenuItem_47.Size = new Size(157, 22);
		toolStripMenuItem_47.Text = Class439.smethod_0(-435362567);
		toolStripMenuItem_47.Click += toolStripMenuItem_47_Click;
		toolStripMenuItem_48.Name = Class439.smethod_0(-435362571);
		toolStripMenuItem_48.Size = new Size(157, 22);
		toolStripMenuItem_48.Text = Class439.smethod_0(-435362644);
		toolStripMenuItem_48.Click += toolStripMenuItem_48_Click;
		toolStripMenuItem_49.Name = Class439.smethod_0(-435362633);
		toolStripMenuItem_49.Size = new Size(157, 22);
		toolStripMenuItem_49.Text = Class439.smethod_0(-435362710);
		toolStripMenuItem_49.Click += toolStripMenuItem_49_Click;
		toolStripMenuItem_50.Name = Class439.smethod_0(-435362719);
		toolStripMenuItem_50.Size = new Size(69, 20);
		toolStripMenuItem_50.Text = Class439.smethod_0(-435362751);
		toolStripMenuItem_50.Click += toolStripMenuItem_50_Click;
		panel_0.BorderStyle = BorderStyle.FixedSingle;
		panel_0.Controls.Add(dataGridView_0);
		panel_0.Controls.Add(panel_1);
		panel_0.Dock = DockStyle.Left;
		panel_0.Location = new Point(0, 24);
		panel_0.Name = Class439.smethod_0(-435362735);
		panel_0.Size = new Size(543, 634);
		panel_0.TabIndex = 7;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = SystemColors.Control;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
		dataGridView_0.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.ColumnHeadersHeight = 29;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11);
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = SystemColors.Window;
		dataGridViewCellStyle2.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.EditMode = DataGridViewEditMode.EditProgrammatically;
		dataGridView_0.Location = new Point(0, 0);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435362780);
		dataGridView_0.ReadOnly = true;
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.RowTemplate.ReadOnly = true;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.ShowEditingIcon = false;
		dataGridView_0.Size = new Size(541, 588);
		dataGridView_0.TabIndex = 7;
		dataGridView_0.TabStop = false;
		dataGridView_0.SelectionChanged += dataGridView_0_SelectionChanged;
		panel_1.BorderStyle = BorderStyle.FixedSingle;
		panel_1.Controls.Add(panel_2);
		panel_1.Dock = DockStyle.Bottom;
		panel_1.Location = new Point(0, 588);
		panel_1.Name = Class439.smethod_0(-435362801);
		panel_1.Size = new Size(541, 44);
		panel_1.TabIndex = 6;
		panel_2.BorderStyle = BorderStyle.Fixed3D;
		panel_2.Controls.Add(button_0);
		panel_2.Controls.Add(button_1);
		panel_2.Dock = DockStyle.Top;
		panel_2.Location = new Point(0, 0);
		panel_2.Name = Class439.smethod_0(-435362792);
		panel_2.Size = new Size(539, 35);
		panel_2.TabIndex = 3;
		button_0.Location = new Point(229, 5);
		button_0.Name = Class439.smethod_0(-435362795);
		button_0.Size = new Size(75, 23);
		button_0.TabIndex = 4;
		button_0.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20290".Replace("\u2029", "")), bool_0: true);
		button_1.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20291".Replace("\u2029", "")), bool_0: true);
		button_0.UseVisualStyleBackColor = true;
		button_0.Visible = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(145, 5);
		button_1.Name = Class439.smethod_0(-435361799);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 3;
		button_1.UseVisualStyleBackColor = true;
		button_1.Visible = true;
		button_1.Click += button_1_Click;
		timer_0.Interval = 1000;
		timer_0.Tick += timer_0_Tick;
		splitter_0.Location = new Point(543, 24);
		splitter_0.Name = Class439.smethod_0(-435361842);
		splitter_0.Size = new Size(3, 634);
		splitter_0.TabIndex = 8;
		splitter_0.TabStop = false;
		panel_3.Controls.Add(panel_5);
		panel_3.Controls.Add(splitter_1);
		panel_3.Controls.Add(panel_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(546, 24);
		panel_3.Name = Class439.smethod_0(-435361826);
		panel_3.Size = new Size(755, 634);
		panel_3.TabIndex = 9;
		panel_5.Controls.Add(dataGridView_1);
		panel_5.Dock = DockStyle.Fill;
		panel_5.Location = new Point(0, 0);
		panel_5.Name = Class439.smethod_0(-435361883);
		panel_5.Size = new Size(755, 586);
		panel_5.TabIndex = 2;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = SystemColors.Control;
		dataGridViewCellStyle3.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
		dataGridView_1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		dataGridView_1.ColumnHeadersHeight = 34;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		dataGridView_1.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewButtonColumn_0);
		dataGridView_1.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.BackColor = SystemColors.Window;
		dataGridViewCellStyle4.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
		dataGridView_1.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridView_1.Dock = DockStyle.Fill;
		dataGridView_1.GridColor = SystemColors.ButtonHighlight;
		dataGridView_1.Location = new Point(0, 0);
		dataGridView_1.MultiSelect = false;
		dataGridView_1.Name = Class439.smethod_0(-435361905);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.ShowCellToolTips = false;
		dataGridView_1.Size = new Size(755, 586);
		dataGridView_1.TabIndex = 23;
		dataGridView_1.CellContentClick += dataGridView_1_CellContentClick;
		dataGridView_1.CellMouseDown += dataGridView_1_CellMouseDown;
		dataGridView_1.CellMouseMove += dataGridView_1_CellMouseMove;
		dataGridView_1.ColumnHeaderMouseDoubleClick += dataGridView_1_ColumnHeaderMouseDoubleClick;
		dataGridView_1.DragDrop += dataGridView_1_DragDrop;
		dataGridView_1.DragOver += dataGridView_1_DragOver;
		dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCheckBoxColumn_0.Frozen = true;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435361900);
		dataGridViewCheckBoxColumn_0.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 60;
		dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewTextBoxColumn_0.DefaultCellStyle = dataGridViewCellStyle5;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435361930);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435361982);
		dataGridViewTextBoxColumn_0.ReadOnly = true;
		dataGridViewTextBoxColumn_0.Width = 150;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435361956);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435362016);
		dataGridViewTextBoxColumn_1.ReadOnly = true;
		dataGridViewTextBoxColumn_1.Width = 125;
		dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
		dataGridViewTextBoxColumn_2.DefaultCellStyle = dataGridViewCellStyle6;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435361996);
		dataGridViewTextBoxColumn_2.ReadOnly = true;
		dataGridViewTextBoxColumn_2.Width = 150;
		dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
		dataGridViewTextBoxColumn_3.DefaultCellStyle = dataGridViewCellStyle7;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435398239);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435362047);
		dataGridViewTextBoxColumn_3.ReadOnly = true;
		dataGridViewTextBoxColumn_3.Width = 125;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435362032);
		dataGridViewTextBoxColumn_4.MinimumWidth = 6;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435362067);
		dataGridViewTextBoxColumn_4.ReadOnly = true;
		dataGridViewTextBoxColumn_4.Width = 40;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435362052);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435362103);
		dataGridViewTextBoxColumn_5.Width = 50;
		dataGridViewButtonColumn_0.HeaderText = Class439.smethod_0(-435362088);
		dataGridViewButtonColumn_0.MinimumWidth = 6;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435362134);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Width = 70;
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[10] { toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_11, toolStripMenuItem_12, toolStripMenuItem_13, toolStripMenuItem_14, toolStripMenuItem_34, toolStripMenuItem_35, toolStripMenuItem_55, toolStripMenuItem_68 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435362118);
		contextMenuStrip_0.Size = new Size(184, 224);
		contextMenuStrip_0.Opening += contextMenuStrip_0_Opening;
		toolStripMenuItem_9.DropDownItems.AddRange(new ToolStripItem[16]
		{
			toolStripMenuItem_15, toolStripMenuItem_16, toolStripMenuItem_17, toolStripMenuItem_18, toolStripMenuItem_57, toolStripMenuItem_19, toolStripMenuItem_45, toolStripMenuItem_20, toolStripMenuItem_61, toolStripMenuItem_62,
			toolStripMenuItem_63, toolStripMenuItem_64, toolStripMenuItem_65, toolStripMenuItem_70, toolStripMenuItem_71, toolStripMenuItem_72
		});
		toolStripMenuItem_9.Name = Class439.smethod_0(-435362149);
		toolStripMenuItem_9.Size = new Size(183, 22);
		toolStripMenuItem_9.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20292".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_9.Click += toolStripMenuItem_9_Click;
		toolStripMenuItem_15.Enabled = true;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435362188);
		toolStripMenuItem_15.Size = new Size(180, 22);
		toolStripMenuItem_15.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20293".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_16.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_37, toolStripMenuItem_38 });
		toolStripMenuItem_16.Enabled = true;
		toolStripMenuItem_16.Name = Class439.smethod_0(-435362272);
		toolStripMenuItem_16.Size = new Size(180, 22);
		toolStripMenuItem_16.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20294".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_37.Name = Class439.smethod_0(-435362292);
		toolStripMenuItem_37.Size = new Size(101, 22);
		toolStripMenuItem_37.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20295".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_37.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_38.Name = Class439.smethod_0(-435361295);
		toolStripMenuItem_38.Size = new Size(101, 22);
		toolStripMenuItem_38.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20296".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_38.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_17.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_39, toolStripMenuItem_40 });
		toolStripMenuItem_17.Enabled = true;
		toolStripMenuItem_17.Name = Class439.smethod_0(-435361372);
		toolStripMenuItem_17.Size = new Size(180, 22);
		toolStripMenuItem_17.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20297".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_39.Name = Class439.smethod_0(-435361402);
		toolStripMenuItem_39.Size = new Size(143, 22);
		toolStripMenuItem_39.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20298".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_39.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_40.Name = Class439.smethod_0(-435361411);
		toolStripMenuItem_40.Size = new Size(143, 22);
		toolStripMenuItem_40.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20299\u20299".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_40.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_18.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_41, toolStripMenuItem_42 });
		toolStripMenuItem_18.Enabled = true;
		toolStripMenuItem_18.Name = Class439.smethod_0(-435361479);
		toolStripMenuItem_18.Size = new Size(180, 22);
		toolStripMenuItem_18.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20290".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_41.Name = Class439.smethod_0(-435361512);
		toolStripMenuItem_41.Size = new Size(101, 22);
		toolStripMenuItem_41.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20291".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_41.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_42.Name = Class439.smethod_0(-435361548);
		toolStripMenuItem_42.Size = new Size(101, 22);
		toolStripMenuItem_42.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20292".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_42.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_57.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_58, toolStripMenuItem_59 });
		toolStripMenuItem_57.Enabled = true;
		toolStripMenuItem_57.Name = Class439.smethod_0(-435361630);
		toolStripMenuItem_57.Size = new Size(180, 22);
		toolStripMenuItem_57.Text = Class439.smethod_0(-435361651);
		toolStripMenuItem_58.Name = Class439.smethod_0(-435361633);
		toolStripMenuItem_58.Size = new Size(105, 22);
		toolStripMenuItem_58.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20293".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_58.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_59.Name = Class439.smethod_0(-435361724);
		toolStripMenuItem_59.Size = new Size(105, 22);
		toolStripMenuItem_59.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20294".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_59.Click += toolStripMenuItem_59_Click;
		toolStripMenuItem_19.Enabled = true;
		toolStripMenuItem_19.Name = Class439.smethod_0(-435361784);
		toolStripMenuItem_19.Size = new Size(180, 22);
		toolStripMenuItem_19.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20295".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_19.Click += toolStripMenuItem_19_Click;
		toolStripMenuItem_45.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_43, toolStripMenuItem_44 });
		toolStripMenuItem_45.Enabled = true;
		toolStripMenuItem_45.Name = Class439.smethod_0(-435361771);
		toolStripMenuItem_45.Size = new Size(180, 22);
		toolStripMenuItem_45.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20296".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_43.Name = Class439.smethod_0(-435360821);
		toolStripMenuItem_43.Size = new Size(114, 22);
		toolStripMenuItem_43.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20297".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_43.Click += toolStripMenuItem_44_Click;
		toolStripMenuItem_44.Name = Class439.smethod_0(-435360843);
		toolStripMenuItem_44.Size = new Size(114, 22);
		toolStripMenuItem_44.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20298".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_44.Click += toolStripMenuItem_44_Click;
		toolStripMenuItem_20.DropDownItems.AddRange(new ToolStripItem[2] { toolStripMenuItem_51, toolStripMenuItem_52 });
		toolStripMenuItem_20.Enabled = true;
		toolStripMenuItem_20.Name = Class439.smethod_0(-435360912);
		toolStripMenuItem_20.Size = new Size(180, 22);
		toolStripMenuItem_20.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20290\u20299".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_51.Name = Class439.smethod_0(-435360937);
		toolStripMenuItem_51.Size = new Size(92, 22);
		toolStripMenuItem_51.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20290".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_51.Click += toolStripMenuItem_52_Click;
		toolStripMenuItem_52.Name = Class439.smethod_0(-435360993);
		toolStripMenuItem_52.Size = new Size(92, 22);
		toolStripMenuItem_52.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20291".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_52.Click += toolStripMenuItem_52_Click;
		toolStripMenuItem_61.Enabled = true;
		toolStripMenuItem_61.Name = Class439.smethod_0(-435361062);
		toolStripMenuItem_61.Size = new Size(180, 22);
		toolStripMenuItem_61.Text = Class439.smethod_0(-435361094);
		toolStripMenuItem_61.Click += toolStripMenuItem_61_Click;
		toolStripMenuItem_62.Enabled = true;
		toolStripMenuItem_62.Name = Class439.smethod_0(-435361142);
		toolStripMenuItem_62.Size = new Size(180, 22);
		toolStripMenuItem_62.Text = Class439.smethod_0(-435361176);
		toolStripMenuItem_62.Click += toolStripMenuItem_62_Click;
		toolStripMenuItem_63.Enabled = true;
		toolStripMenuItem_63.Name = Class439.smethod_0(-435361159);
		toolStripMenuItem_63.Size = new Size(180, 22);
		toolStripMenuItem_63.Text = Class439.smethod_0(-435361186);
		toolStripMenuItem_63.Click += toolStripMenuItem_63_Click;
		toolStripMenuItem_64.Name = Class439.smethod_0(-435361234);
		toolStripMenuItem_64.Size = new Size(180, 22);
		toolStripMenuItem_64.Text = Class439.smethod_0(-435361267);
		toolStripMenuItem_64.Click += toolStripMenuItem_64_Click;
		toolStripMenuItem_65.Name = Class439.smethod_0(-435361261);
		toolStripMenuItem_65.Size = new Size(180, 22);
		toolStripMenuItem_65.Text = Class439.smethod_0(-435360271);
		toolStripMenuItem_65.Click += toolStripMenuItem_65_Click;
		toolStripMenuItem_70.Name = Class439.smethod_0(-435360314);
		toolStripMenuItem_70.Size = new Size(180, 22);
		toolStripMenuItem_70.Text = Class439.smethod_0(-435360325);
		toolStripMenuItem_70.Visible = true;
		toolStripMenuItem_70.Click += toolStripMenuItem_70_Click;
		toolStripMenuItem_71.Name = Class439.smethod_0(-435360369);
		toolStripMenuItem_71.Size = new Size(180, 22);
		toolStripMenuItem_71.Text = Class439.smethod_0(-435360403);
		toolStripMenuItem_71.Click += toolStripMenuItem_71_Click;
		toolStripMenuItem_72.Name = Class439.smethod_0(-435360398);
		toolStripMenuItem_72.Size = new Size(180, 22);
		toolStripMenuItem_72.Text = Class439.smethod_0(-435360470);
		toolStripMenuItem_72.Click += toolStripMenuItem_72_Click;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435360461);
		toolStripMenuItem_10.Size = new Size(183, 22);
		toolStripMenuItem_10.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20292".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435360544);
		toolStripMenuItem_11.Size = new Size(183, 22);
		toolStripMenuItem_11.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20293".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_11.Visible = false;
		toolStripMenuItem_11.Click += toolStripMenuItem_11_Click;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435360572);
		toolStripMenuItem_12.Size = new Size(183, 22);
		toolStripMenuItem_12.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20294".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		toolStripMenuItem_13.Name = Class439.smethod_0(-435360581);
		toolStripMenuItem_13.Size = new Size(183, 22);
		toolStripMenuItem_13.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20295".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435360609);
		toolStripMenuItem_14.Size = new Size(183, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435360651);
		toolStripMenuItem_14.Visible = false;
		toolStripMenuItem_34.Name = Class439.smethod_0(-435360685);
		toolStripMenuItem_34.Size = new Size(183, 22);
		toolStripMenuItem_34.Text = Class439.smethod_0(-435360760);
		toolStripMenuItem_34.Click += toolStripMenuItem_34_Click;
		toolStripMenuItem_35.Name = Class439.smethod_0(-435360746);
		toolStripMenuItem_35.Size = new Size(183, 22);
		toolStripMenuItem_35.Text = Class439.smethod_0(-435359797);
		toolStripMenuItem_35.Click += toolStripMenuItem_35_Click;
		toolStripMenuItem_55.Name = Class439.smethod_0(-435359780);
		toolStripMenuItem_55.Size = new Size(183, 22);
		toolStripMenuItem_55.Text = L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20293\u20291\u20296".Replace("\u2029", "")), bool_0: true);
		toolStripMenuItem_55.Click += toolStripMenuItem_55_Click;
		toolStripMenuItem_68.Name = Class439.smethod_0(-435359820);
		toolStripMenuItem_68.Size = new Size(183, 22);
		toolStripMenuItem_68.Text = Class439.smethod_0(-435363452);
		toolStripMenuItem_68.Click += toolStripMenuItem_68_Click;
		splitter_1.Dock = DockStyle.Bottom;
		splitter_1.Location = new Point(0, 586);
		splitter_1.Name = Class439.smethod_0(-435359892);
		splitter_1.Size = new Size(755, 3);
		splitter_1.TabIndex = 1;
		splitter_1.TabStop = false;
		panel_4.Controls.Add(button_2);
		panel_4.Controls.Add(button_3);
		panel_4.Dock = DockStyle.Bottom;
		panel_4.Location = new Point(0, 589);
		panel_4.Name = Class439.smethod_0(-435359876);
		panel_4.Size = new Size(755, 45);
		panel_4.TabIndex = 0;
		button_2.Location = new Point(367, 10);
		button_2.Name = Class439.smethod_0(-435359929);
		button_2.Size = new Size(75, 23);
		button_2.TabIndex = 1;
		button_2.Text = Class439.smethod_0(-435359919);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(275, 10);
		button_3.Name = Class439.smethod_0(-435359968);
		button_3.Size = new Size(75, 23);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435359939);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		openFileDialog_0.Filter = Class439.smethod_0(-435359985);
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435359983);
		dataGridViewTextBoxColumn_6.MinimumWidth = 6;
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435360020);
		dataGridViewTextBoxColumn_6.ReadOnly = true;
		dataGridViewTextBoxColumn_6.Width = 125;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435360016);
		dataGridViewTextBoxColumn_7.MinimumWidth = 6;
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435360063);
		dataGridViewTextBoxColumn_7.ReadOnly = true;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435360086);
		dataGridViewTextBoxColumn_8.MinimumWidth = 6;
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435360069);
		dataGridViewTextBoxColumn_8.ReadOnly = true;
		dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = SystemColors.Window;
		dataGridViewCellStyle8.SelectionForeColor = SystemColors.ControlText;
		dataGridViewTextBoxColumn_9.DefaultCellStyle = dataGridViewCellStyle8;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435360115);
		dataGridViewTextBoxColumn_9.MinimumWidth = 6;
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435360104);
		dataGridViewTextBoxColumn_9.ReadOnly = true;
		dataGridViewTextBoxColumn_9.Width = 50;
		dataGridViewCellStyle9.SelectionBackColor = SystemColors.Window;
		dataGridViewCellStyle9.SelectionForeColor = SystemColors.WindowText;
		dataGridViewTextBoxColumn_10.DefaultCellStyle = dataGridViewCellStyle9;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435393424);
		dataGridViewTextBoxColumn_10.MinimumWidth = 6;
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435360107);
		dataGridViewTextBoxColumn_10.ReadOnly = true;
		dataGridViewTextBoxColumn_10.Width = 70;
		dataGridViewCellStyle10.SelectionBackColor = SystemColors.Window;
		dataGridViewCellStyle10.SelectionForeColor = SystemColors.WindowText;
		dataGridViewTextBoxColumn_11.DefaultCellStyle = dataGridViewCellStyle10;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435413882);
		dataGridViewTextBoxColumn_11.MinimumWidth = 6;
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435360155);
		dataGridViewTextBoxColumn_11.ReadOnly = true;
		dataGridViewTextBoxColumn_11.Width = 70;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1301, 658);
		base.Controls.Add(panel_3);
		base.Controls.Add(splitter_0);
		base.Controls.Add(panel_0);
		base.Controls.Add(menuStrip_0);
		base.Icon = Class492.smethod_8();
		base.Name = Class439.smethod_0(-435360140);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435360187);
		base.FormClosing += H_FormClosing;
		base.FormClosed += H_FormClosed;
		base.Load += H_Load;
		menuStrip_0.ResumeLayout(performLayout: false);
		menuStrip_0.PerformLayout();
		panel_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		panel_1.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		panel_5.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		panel_4.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	private void method_63()
	{
		foreach (FXSession item in list_0)
		{
			if (item.ConnectOnStartup)
			{
				item.Connect();
				Thread.Sleep(10);
				item.ping = GClass30.smethod_15((item.QuotesSession as GInterface0).Host);
			}
		}
	}

	private void method_64()
	{
		fxsession_0.Connect();
		fxsession_0.ping = GClass30.smethod_15((fxsession_0.QuotesSession as GInterface0).Host);
	}

	private void method_65()
	{
		method_44();
		method_56();
		method_40(Class439.smethod_0(-435360175));
	}

	private void method_66()
	{
		(fxsession_0.QuotesSession as GInterface0).Disconnect();
		if (fxsession_0.QuotesSession != fxsession_0.TradeSession)
		{
			(fxsession_0.TradeSession as GInterface0).Disconnect();
		}
	}

	private void method_67()
	{
		foreach (FXSession item in list_0)
		{
			(item.QuotesSession as GInterface0).Connect();
			if (item.QuotesSession != item.TradeSession)
			{
				(item.TradeSession as GInterface0).Connect();
			}
			item.ping = GClass30.smethod_15((fxsession_0.QuotesSession as GInterface0).Host);
			Thread.Sleep(2000);
		}
	}

	private Task method_68()
	{
		return method_58();
	}
}
