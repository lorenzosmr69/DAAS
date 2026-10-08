using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

// OneLeg strategy window additions: toolbar over the instruments grid (Clear Max diff for all /
// selected instruments, set a value on several rows), multi-row editing, Auto-map check box.
public sealed partial class GForm19
{
	private GridMultiEdit instrumentsMultiEdit;

	private CheckBox autoMapCheck;

	private void Extras_Init()
	{
		instrumentsMultiEdit = GridMultiEdit.Attach(dataGridView_2, InstrumentColumnEditable, delegate(int row, int col)
		{
			if (dataGridView_2.Columns[col] is DataGridViewCheckBoxColumn)
			{
				dataGridView_2_CellContentClick(dataGridView_2, new DataGridViewCellEventArgs(col, row));
			}
		});
		ToolStripMenuItem clearAll = new ToolStripMenuItem("Clear Max diff (all instruments)");
		clearAll.Click += delegate
		{
			ClearMaxDiffAll();
		};
		int at = contextMenuStrip_0.Items.IndexOf(toolStripMenuItem_1);
		contextMenuStrip_0.Items.Insert(at + 1, clearAll);
		toolStripMenuItem_1.Text = toolStripMenuItem_1.Text + " (selected)";

		ToolStrip bar = new ToolStrip
		{
			GripStyle = ToolStripGripStyle.Hidden,
			Dock = DockStyle.Top,
			RenderMode = ToolStripRenderMode.System
		};
		ToolStripButton allButton = new ToolStripButton("Clear Max diff: all instruments")
		{
			ToolTipText = "Reset Max Buy Diff / Max Sell Diff of every instrument"
		};
		allButton.Click += delegate
		{
			ClearMaxDiffAll();
		};
		ToolStripButton selButton = new ToolStripButton("Clear Max diff: selected")
		{
			ToolTipText = "Reset Max diff of the selected rows only"
		};
		selButton.Click += delegate
		{
			ClearMaxDiffSelected();
		};
		ToolStripButton setButton = new ToolStripButton("Set value on selected rows...")
		{
			ToolTipText = "Change the column of the current cell on every selected row"
		};
		setButton.Click += delegate
		{
			instrumentsMultiEdit.EditSelected(dataGridView_2.CurrentCell?.ColumnIndex ?? -1);
		};
		ToolStripLabel tip = new ToolStripLabel("Ctrl/Shift+click to select several rows, then type a value (applies to all) or right-click > Set")
		{
			ForeColor = SystemColors.GrayText
		};
		bar.Items.AddRange(new ToolStripItem[6]
		{
			allButton,
			selButton,
			new ToolStripSeparator(),
			setButton,
			new ToolStripSeparator(),
			tip
		});
		panel_2.Controls.Add(bar);
		// Docking runs from the back of the z-order: at the back the bar sits above the grid.
		bar.SendToBack();

		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_2.Right + 8, textBox_2.Top + 2),
			Checked = oneLegStrategy_0 == null || oneLegStrategy_0.AutoMapping
		};
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to both feeds automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping box below always win.");
		textBox_2.Parent.Controls.Add(autoMapCheck);
	}

	private bool InstrumentColumnEditable(int col)
	{
		// Not the symbol (each row is its own instrument) or the order comment (must stay unique).
		return col <= dataGridViewTextBoxColumn_42.DisplayIndex && col != dataGridViewComboBoxColumn_0.DisplayIndex && col != dataGridViewTextBoxColumn_41.DisplayIndex;
	}

	private void ClearMaxDiffAll()
	{
		oneLegStrategy_0?.ClearMaxDiff();
	}

	private void ClearMaxDiffSelected()
	{
		oneLegStrategy_0?.ClearMaxDiff(instrumentsMultiEdit.SelectedRows());
	}

	// From the settings apply (next to suffix / mapping).
	private void Extras_Apply()
	{
		if (oneLegStrategy_0 != null && autoMapCheck != null)
		{
			oneLegStrategy_0.AutoMapping = autoMapCheck.Checked;
		}
	}
}
