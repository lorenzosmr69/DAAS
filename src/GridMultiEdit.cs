using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

// Change one column on several rows of a grid at once.
//   - Select rows with Ctrl+click / Shift+click (Ctrl+A = all).
//   - Type into a cell of one of them: when the edit ends the value goes to every selected row.
//   - Or right-click a cell: "Set <column> on N selected rows..." opens a small editor.
// Values are written into the cells, so the grid's own CellValueChanged handler commits them
// exactly as if typed one by one; `afterSet` covers grids that commit elsewhere (check boxes).
public sealed class GridMultiEdit
{
	private readonly DataGridView grid;

	private readonly Func<int, bool> canEdit;

	private readonly Action<int, int> afterSet;

	private readonly ToolStripMenuItem setItem;

	private readonly ToolStripSeparator separator;

	private List<int> editRows;

	private int menuRow = -1;

	private int menuCol = -1;

	private bool applying;

	public static GridMultiEdit Attach(DataGridView grid, Func<int, bool> canEdit, Action<int, int> afterSet = null)
	{
		return new GridMultiEdit(grid, canEdit, afterSet);
	}

	private GridMultiEdit(DataGridView grid, Func<int, bool> canEdit, Action<int, int> afterSet)
	{
		this.grid = grid;
		this.canEdit = canEdit ?? (_ => true);
		this.afterSet = afterSet;
		grid.MultiSelect = true;
		grid.CellBeginEdit += Grid_CellBeginEdit;
		grid.CellEndEdit += Grid_CellEndEdit;
		grid.CellMouseDown += Grid_CellMouseDown;
		if (grid.ContextMenuStrip == null)
		{
			grid.ContextMenuStrip = new ContextMenuStrip();
		}
		setItem = new ToolStripMenuItem("Set on selected rows...");
		setItem.Font = new Font(setItem.Font, FontStyle.Bold);
		setItem.Click += delegate
		{
			EditSelected(menuCol >= 0 ? menuCol : (grid.CurrentCell?.ColumnIndex ?? -1));
		};
		separator = new ToolStripSeparator();
		grid.ContextMenuStrip.Items.Insert(0, separator);
		grid.ContextMenuStrip.Items.Insert(0, setItem);
		grid.ContextMenuStrip.Opening += Menu_Opening;
		grid.ContextMenuStrip.Closed += delegate
		{
			menuCol = -1;
		};
	}

	// Selected rows in display order (whole rows or single cells, whatever the selection mode).
	public List<int> SelectedRows()
	{
		return grid.SelectedCells.Cast<DataGridViewCell>().Select(c => c.RowIndex).Concat(grid.SelectedRows.Cast<DataGridViewRow>().Select(r => r.Index)).Where(r => r >= 0).Distinct().OrderBy(r => r).ToList();
	}

	private string Caption(int col)
	{
		string h = grid.Columns[col].HeaderText;
		return string.IsNullOrWhiteSpace(h) ? grid.Columns[col].Name : h.Replace("\r", " ").Replace("\n", " ");
	}

	private void Menu_Opening(object sender, CancelEventArgs e)
	{
		int col = menuCol >= 0 ? menuCol : (grid.CurrentCell?.ColumnIndex ?? -1);
		int rows = SelectedRows().Count;
		bool ok = col >= 0 && col < grid.Columns.Count && canEdit(col) && !grid.Columns[col].ReadOnly && rows > 0 && !grid.ReadOnly;
		setItem.Visible = ok;
		separator.Visible = ok;
		if (ok)
		{
			setItem.Text = "Set \"" + Caption(col) + "\" on " + rows + " selected row" + (rows == 1 ? "" : "s") + "...";
		}
	}

	// Right-click keeps a multi-selection when it lands inside it, otherwise selects that row.
	private void Grid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0)
		{
			return;
		}
		menuRow = e.RowIndex;
		menuCol = e.ColumnIndex;
		DataGridViewCell cell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
		if (!SelectedRows().Contains(e.RowIndex))
		{
			try
			{
				grid.CurrentCell = cell;
			}
			catch
			{
			}
			grid.ClearSelection();
			if (grid.SelectionMode == DataGridViewSelectionMode.FullRowSelect)
			{
				grid.Rows[e.RowIndex].Selected = true;
			}
			else
			{
				cell.Selected = true;
			}
		}
	}

	private void Grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		editRows = null;
		if (applying || !canEdit(e.ColumnIndex))
		{
			return;
		}
		List<int> rows = SelectedRows();
		if (rows.Count > 1 && rows.Contains(e.RowIndex))
		{
			editRows = rows;
		}
	}

	private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		List<int> rows = editRows;
		editRows = null;
		if (rows == null || applying || e.RowIndex < 0)
		{
			return;
		}
		object value = grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
		grid.BeginInvoke((Action)delegate
		{
			Apply(rows.Where(r => r != e.RowIndex).ToList(), e.ColumnIndex, value);
		});
	}

	private static bool IsNumber(object v)
	{
		string s = Convert.ToString(v, CultureInfo.CurrentCulture);
		return !string.IsNullOrWhiteSpace(s) && (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out double _) || double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double _));
	}

	public void Apply(List<int> rows, int col, object value)
	{
		if (rows.Count == 0)
		{
			return;
		}
		DataGridViewColumn column = grid.Columns[col];
		if (!(column is DataGridViewCheckBoxColumn) && !(column is DataGridViewComboBoxColumn) && !IsNumber(value) && rows.Any(r => IsNumber(grid.Rows[r].Cells[col].Value)))
		{
			MessageBox.Show("\"" + Convert.ToString(value) + "\" is not a number.", Caption(col), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		applying = true;
		try
		{
			if (grid.IsCurrentCellInEditMode)
			{
				grid.EndEdit();
			}
			foreach (int r in rows)
			{
				if (r < 0 || r >= grid.Rows.Count)
				{
					continue;
				}
				DataGridViewCell cell = grid.Rows[r].Cells[col];
				if (cell.ReadOnly)
				{
					continue;
				}
				if (cell is DataGridViewComboBoxCell combo)
				{
					object item = ComboItems(combo).FirstOrDefault(i => string.Equals(Convert.ToString(i), Convert.ToString(value), StringComparison.Ordinal));
					if (item == null)
					{
						continue;
					}
					cell.Value = item;
				}
				else
				{
					cell.Value = value;
				}
				afterSet?.Invoke(r, col);
			}
		}
		finally
		{
			applying = false;
		}
		grid.Invalidate();
	}

	private static List<object> ComboItems(DataGridViewComboBoxCell cell)
	{
		List<object> items = cell.Items.Cast<object>().ToList();
		if (items.Count == 0 && cell.OwningColumn is DataGridViewComboBoxColumn col)
		{
			items = col.Items.Cast<object>().ToList();
		}
		return items;
	}

	// The small "set value" window.
	public void EditSelected(int col)
	{
		List<int> rows = SelectedRows();
		if (col < 0 || col >= grid.Columns.Count || rows.Count == 0 || !canEdit(col))
		{
			return;
		}
		if (grid.IsCurrentCellInEditMode)
		{
			grid.EndEdit();
		}
		DataGridViewCell first = grid.Rows[rows[0]].Cells[col];
		using (Form f = new Form())
		{
			f.Text = Caption(col);
			f.FormBorderStyle = FormBorderStyle.FixedDialog;
			f.StartPosition = FormStartPosition.CenterParent;
			f.MinimizeBox = false;
			f.MaximizeBox = false;
			f.ShowInTaskbar = false;
			f.ClientSize = new Size(300, 104);
			Label label = new Label
			{
				Text = "New value for " + rows.Count + " selected row" + (rows.Count == 1 ? "" : "s") + ":",
				Location = new Point(12, 12),
				AutoSize = true
			};
			Control input;
			Func<object> read;
			if (first is DataGridViewCheckBoxCell)
			{
				CheckBox cb = new CheckBox
				{
					Text = Caption(col),
					Checked = Convert.ToBoolean(first.Value ?? false),
					AutoSize = true
				};
				input = cb;
				read = () => cb.Checked;
			}
			else if (first is DataGridViewComboBoxCell combo)
			{
				ComboBox cb = new ComboBox
				{
					DropDownStyle = ComboBoxStyle.DropDownList,
					Width = 276
				};
				foreach (object i in ComboItems(combo))
				{
					cb.Items.Add(i);
				}
				cb.SelectedItem = cb.Items.Cast<object>().FirstOrDefault(i => Convert.ToString(i) == Convert.ToString(first.Value));
				input = cb;
				read = () => cb.SelectedItem;
			}
			else
			{
				TextBox tb = new TextBox
				{
					Text = Convert.ToString(first.Value),
					Width = 276
				};
				input = tb;
				read = () => tb.Text;
			}
			input.Location = new Point(12, 36);
			Button ok = new Button
			{
				Text = "OK",
				DialogResult = DialogResult.OK,
				Location = new Point(132, 70),
				Size = new Size(75, 24)
			};
			Button cancel = new Button
			{
				Text = "Cancel",
				DialogResult = DialogResult.Cancel,
				Location = new Point(213, 70),
				Size = new Size(75, 24)
			};
			f.Controls.AddRange(new Control[4] { label, input, ok, cancel });
			f.AcceptButton = ok;
			f.CancelButton = cancel;
			if (f.ShowDialog(grid.FindForm()) != DialogResult.OK)
			{
				return;
			}
			object value = read();
			if (value == null)
			{
				return;
			}
			Apply(rows, col, value);
		}
	}
}
