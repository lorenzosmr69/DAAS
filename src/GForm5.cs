using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using FXCommonObjects;

public sealed class GForm5 : Form
{
	private FXSession fxsession_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	public DataGridView dataGridView_0;

	private Timer timer_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	public GForm5(FXSession fxsession_1, GClass57 gclass57_1)
	{
		method_1();
		gclass57_0 = gclass57_1;
		method_0();
		fxsession_0 = fxsession_1;
		foreach (GClass47 symbols in (fxsession_0.QuotesSession as GInterface0).SymbolsList)
		{
			double num = (symbols.double_5 - symbols.double_4) / Math.Pow(10.0, -symbols.NumDigits);
			dataGridView_0.Rows.Add(symbols.Name, symbols.double_4.ToString(Class439.smethod_0(-435409133) + symbols.NumDigits), symbols.double_5.ToString(Class439.smethod_0(-435409133) + symbols.NumDigits), num.ToString(Class439.smethod_0(-435409158)));
		}
		timer_0.Enabled = true;
		Text = gclass57_0.method_3(Class439.smethod_0(-435281770)) + Class439.smethod_0(-435356964) + fxsession_0.SessionName;
	}

	private void method_0()
	{
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435281812));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435281798));
	}

	private void GForm5_Load(object sender, EventArgs e)
	{
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			foreach (GClass47 symbols in (fxsession_0.QuotesSession as GInterface0).SymbolsList)
			{
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value.ToString() == symbols.Name)
				{
					if (symbols.double_4.ToString(Class439.smethod_0(-435410750)) != dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_1.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_1.DisplayIndex].Value = symbols.double_4.ToString(Class439.smethod_0(-435409133) + symbols.NumDigits);
					}
					if (symbols.double_5.ToString(Class439.smethod_0(-435410750)) != dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_2.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_2.DisplayIndex].Value = symbols.double_5.ToString(Class439.smethod_0(-435409133) + symbols.NumDigits);
					}
					double num = (symbols.double_5 - symbols.double_4) / Math.Pow(10.0, -symbols.NumDigits);
					if (num.ToString(Class439.smethod_0(-435409158)) != dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Value = num.ToString(Class439.smethod_0(-435409158));
					}
				}
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_1()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		timer_0 = new Timer(icontainer_0);
		((ISupportInitialize)dataGridView_0).BeginInit();
		SuspendLayout();
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3);
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.EditMode = DataGridViewEditMode.EditProgrammatically;
		dataGridView_0.Location = new Point(0, 0);
		dataGridView_0.Margin = new Padding(4);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435281808);
		dataGridView_0.ReadOnly = true;
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.RowTemplate.ReadOnly = true;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.ShowEditingIcon = false;
		dataGridView_0.Size = new Size(270, 394);
		dataGridView_0.TabIndex = 9;
		dataGridView_0.TabStop = false;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435281851);
		dataGridViewTextBoxColumn_0.ReadOnly = true;
		dataGridViewTextBoxColumn_0.Width = 80;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435418425);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435281836);
		dataGridViewTextBoxColumn_1.ReadOnly = true;
		dataGridViewTextBoxColumn_1.Width = 60;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435418403);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435281888);
		dataGridViewTextBoxColumn_2.ReadOnly = true;
		dataGridViewTextBoxColumn_2.Width = 60;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435335050);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435293580);
		dataGridViewTextBoxColumn_3.ReadOnly = true;
		dataGridViewTextBoxColumn_3.Width = 60;
		timer_0.Tick += timer_0_Tick;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ClientSize = new Size(270, 394);
		base.Controls.Add(dataGridView_0);
		base.FormBorderStyle = FormBorderStyle.SizableToolWindow;
		base.Margin = new Padding(4);
		base.Name = Class439.smethod_0(-435281860);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435281908);
		base.Load += GForm5_Load;
		((ISupportInitialize)dataGridView_0).EndInit();
		ResumeLayout(performLayout: false);
	}
}
