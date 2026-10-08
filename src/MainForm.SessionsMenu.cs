using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using FXCommonObjects;

// Right-click menus in the main window:
//   - sessions (feeds) grid: connect / disconnect / edit / symbols / logs / quote window / add / remove,
//     so the Sessions menu is not needed for everyday work;
//   - strategies grid: "Clear Max diff (all instruments)".
public partial class MainForm
{
	private ContextMenuStrip sessionsMenu;

	private ToolStripMenuItem smConnect;

	private ToolStripMenuItem smDisconnect;

	private ToolStripMenuItem smEdit;

	private ToolStripMenuItem smQuotes;

	private ToolStripMenuItem smPriceLog;

	private ToolStripMenuItem smTradeLog;

	private ToolStripMenuItem smRemove;

	private ToolStripMenuItem smTitle;

	private void SessionsMenu_Init()
	{
		sessionsMenu = new ContextMenuStrip();
		smTitle = new ToolStripMenuItem
		{
			Enabled = false
		};
		smConnect = new ToolStripMenuItem("Connect", null, delegate
		{
			SessionsMenu_Connect();
		});
		smDisconnect = new ToolStripMenuItem("Disconnect", null, delegate
		{
			SessionsMenu_Disconnect();
		});
		smEdit = new ToolStripMenuItem("Edit session / symbols...", null, delegate
		{
			SessionsMenu_Edit();
		});
		smQuotes = new ToolStripMenuItem("Quote window", null, delegate
		{
			toolStripMenuItem_6.PerformClick();
		});
		smPriceLog = new ToolStripMenuItem("Pricing connection log", null, delegate
		{
			toolStripMenuItem_4.PerformClick();
		});
		smTradeLog = new ToolStripMenuItem("Trading connection log", null, delegate
		{
			toolStripMenuItem_5.PerformClick();
		});
		ToolStripMenuItem add = new ToolStripMenuItem("Add session...", null, delegate
		{
			toolStripMenuItem_1.PerformClick();
		});
		smRemove = new ToolStripMenuItem("Remove session", null, delegate
		{
			toolStripMenuItem_3.PerformClick();
		});
		ToolStripMenuItem connectAll = new ToolStripMenuItem("Connect all", null, delegate
		{
			method_52();
		});
		ToolStripMenuItem disconnectAll = new ToolStripMenuItem("Disconnect all", null, delegate
		{
			if (MessageBox.Show(this, "Disconnect every session? Running strategies stop getting prices.", "Disconnect all", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				method_54();
			}
		});
		sessionsMenu.Items.AddRange(new ToolStripItem[]
		{
			smTitle,
			new ToolStripSeparator(),
			smConnect,
			smDisconnect,
			smEdit,
			new ToolStripSeparator(),
			smQuotes,
			smPriceLog,
			smTradeLog,
			new ToolStripSeparator(),
			add,
			smRemove,
			new ToolStripSeparator(),
			connectAll,
			disconnectAll
		});
		sessionsMenu.Opening += SessionsMenu_Opening;
		dataGridView_0.ContextMenuStrip = sessionsMenu;
		dataGridView_0.CellMouseDown += delegate(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < dataGridView_0.Rows.Count)
			{
				SessionsMenu_Select(e.RowIndex);
			}
		};
		dataGridView_0.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				SessionsMenu_Select(e.RowIndex);
				SessionsMenu_Edit();
			}
		};

		ToolStripMenuItem clearMax = new ToolStripMenuItem("Clear Max diff (all instruments)", null, delegate
		{
			StrategiesMenu_ClearMaxDiff();
		});
		int at = contextMenuStrip_0.Items.IndexOf(toolStripMenuItem_34);
		contextMenuStrip_0.Items.Insert(at >= 0 ? (at + 1) : contextMenuStrip_0.Items.Count, clearMax);
	}

	private void SessionsMenu_Select(int row)
	{
		try
		{
			dataGridView_0.ClearSelection();
			dataGridView_0.Rows[row].Selected = true;
			dataGridView_0.CurrentCell = dataGridView_0.Rows[row].Cells[0];
		}
		catch
		{
		}
		if (row < list_0.Count)
		{
			fxsession_0 = list_0[row];
		}
	}

	private static ConnectionStatus SessionLegStatus(object leg)
	{
		return (leg as GInterface0)?.Status ?? ConnectionStatus.DISCONNECTED;
	}

	private bool SessionConnectedOrConnecting(FXSession s)
	{
		foreach (object leg in new object[2] { s.QuotesSession, s.TradeSession })
		{
			ConnectionStatus st = SessionLegStatus(leg);
			if (st == ConnectionStatus.CONNECTED || st == ConnectionStatus.CONNECTING)
			{
				return true;
			}
		}
		return false;
	}

	private void SessionsMenu_Opening(object sender, CancelEventArgs e)
	{
		FXSession s = fxsession_0;
		bool has = s != null && list_0.Contains(s);
		smTitle.Text = has ? (s.SessionName + "  -  prices " + SessionLegStatus(s.QuotesSession) + ", trading " + SessionLegStatus(s.TradeSession)) : "No session selected";
		bool connected = has && SessionConnectedOrConnecting(s);
		smConnect.Enabled = has && SessionLegStatus(s.QuotesSession) != ConnectionStatus.CONNECTED;
		smDisconnect.Enabled = connected;
		smEdit.Enabled = has;
		smEdit.Text = connected ? "Disconnect && edit session / symbols..." : "Edit session / symbols...";
		smQuotes.Enabled = has;
		smPriceLog.Enabled = has;
		smTradeLog.Enabled = has;
		smRemove.Enabled = has;
	}

	private void SessionsMenu_Connect()
	{
		if (fxsession_0 != null)
		{
			new Thread(method_64)
			{
				IsBackground = true
			}.Start();
		}
	}

	private List<string> RunningStrategiesOn(FXSession s)
	{
		List<string> names = new List<string>();
		foreach (object o in list_1.ToArray())
		{
			try
			{
				GInterface3 st = GClass10.smethod_0(o);
				if (st == null || st.status != StrategyStatus.Running)
				{
					continue;
				}
				string info = st.connectionsInfo() ?? string.Empty;
				if (info.Split(new string[1] { " vs " }, StringSplitOptions.None).Select(x => x.Trim()).Contains(s.SessionName))
				{
					names.Add(st.label);
				}
			}
			catch
			{
			}
		}
		return names;
	}

	private bool SessionsMenu_ConfirmDisconnect(FXSession s, string action)
	{
		List<string> running = RunningStrategiesOn(s);
		if (running.Count == 0)
		{
			return true;
		}
		return MessageBox.Show(this, action + " " + s.SessionName + "?" + Environment.NewLine + Environment.NewLine + "Running on it: " + string.Join(", ", running) + Environment.NewLine + "They stop getting prices / sending orders until it reconnects.", action, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
	}

	private void SessionsMenu_Disconnect()
	{
		FXSession s = fxsession_0;
		if (s == null || !SessionsMenu_ConfirmDisconnect(s, "Disconnect"))
		{
			return;
		}
		Task.Run((Action)method_66);
	}

	// The session editor only opens on a disconnected session: offer to disconnect first.
	private void SessionsMenu_Edit()
	{
		FXSession s = fxsession_0;
		if (s == null)
		{
			return;
		}
		if (SessionConnectedOrConnecting(s))
		{
			if (!SessionsMenu_ConfirmDisconnect(s, "Disconnect to edit"))
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			try
			{
				Task t = Task.Run((Action)method_66);
				DateTime until = DateTime.Now.AddSeconds(10.0);
				while (DateTime.Now < until && (!t.IsCompleted || SessionConnectedOrConnecting(s)))
				{
					Application.DoEvents();
					Thread.Sleep(50);
				}
			}
			finally
			{
				Cursor = Cursors.Default;
			}
			if (SessionConnectedOrConnecting(s))
			{
				MessageBox.Show(this, s.SessionName + " is still connected; try again in a moment.", "Edit session", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
		}
		toolStripMenuItem_2.PerformClick();
	}

	private void StrategiesMenu_ClearMaxDiff()
	{
		int count = 0;
		foreach (DataGridViewRow row in dataGridView_1.SelectedRows)
		{
			if (row.Index >= 0 && row.Index < list_1.Count)
			{
				count += ClearMaxDiffOf(list_1[row.Index]);
			}
		}
		if (count == 0)
		{
			MessageBox.Show(this, "This strategy type has no Max diff to clear.", "Clear Max diff", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	// Resets every Max...Diff number on the strategy's instruments / pairs. Returns how many.
	internal static int ClearMaxDiffOf(object strategy)
	{
		if (strategy is DAAS.Strategies.OneLeg.OneLegStrategy one)
		{
			one.ClearMaxDiff();
			return Math.Max(1, one.lstInstruments.Count);
		}
		int n = 0;
		foreach (FieldInfo f in strategy.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(f.GetValue(strategy) is IList list) || f.FieldType == typeof(string))
			{
				continue;
			}
			foreach (object item in list)
			{
				if (item == null || item.GetType().IsPrimitive || item is string)
				{
					continue;
				}
				foreach (FieldInfo m in item.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
				{
					if (m.FieldType == typeof(double) && m.Name.StartsWith("Max", StringComparison.Ordinal) && m.Name.IndexOf("Diff", StringComparison.Ordinal) > 0)
					{
						m.SetValue(item, -2147483647.0);
						n++;
					}
				}
			}
		}
		return n;
	}
}
