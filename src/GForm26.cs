using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm26 : Form
{
	private IContainer icontainer_0;

	private PictureBox pictureBox_0;

	private Label label_0;

	public Label label_1;

	public Label label_2;

	public Label label_3;

	public GForm26(string string_0)
	{
		method_2();
		method_0(label_1);
		method_0(label_2);
		method_0(label_0);
		method_0(label_3);
		label_2.Text = "Version 1.0";
	}

	private void method_0(Label label_4)
	{
		label_4.Parent = pictureBox_0;
		label_4.BackColor = Color.Transparent;
		label_4.ForeColor = Color.White;
		label_4.Left = (base.Width - label_4.Width) / 2;
	}

	public void method_1(string string_0)
	{
		label_0.Text = string_0;
		label_0.Invalidate();
		Invalidate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_2()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm26));
		pictureBox_0 = new PictureBox();
		label_1 = new Label();
		label_2 = new Label();
		label_0 = new Label();
		label_3 = new Label();
		((ISupportInitialize)pictureBox_0).BeginInit();
		SuspendLayout();
		pictureBox_0.BorderStyle = BorderStyle.FixedSingle;
		pictureBox_0.Dock = DockStyle.Fill;
		pictureBox_0.Image = Class492.smethod_11();
		pictureBox_0.Location = new Point(0, 0);
		pictureBox_0.Name = Class439.smethod_0(-435412283);
		pictureBox_0.Size = new Size(676, 400);
		pictureBox_0.TabIndex = 0;
		pictureBox_0.TabStop = false;
		label_1.AutoSize = true;
		label_1.BackColor = Color.Transparent;
		label_1.Font = new Font(Class439.smethod_0(-435299760), 27.75f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
		label_1.Location = new Point(18, 125);
		label_1.Name = Class439.smethod_0(-435388373);
		label_1.Size = new Size(646, 45);
		label_1.TabIndex = 1;
		label_1.Text = "DAAS by @MelodyTrady";
		label_2.AutoSize = true;
		label_2.BackColor = Color.Transparent;
		label_2.Font = new Font(Class439.smethod_0(-435299760), 27.75f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
		label_2.Location = new Point(220, 193);
		label_2.Name = Class439.smethod_0(-435387413);
		label_2.Size = new Size(231, 45);
		label_2.TabIndex = 2;
		label_2.Text = Class439.smethod_0(-435299795);
		label_0.BackColor = Color.Transparent;
		label_0.Font = new Font(Class439.smethod_0(-435299760), 20.25f, FontStyle.Italic, GraphicsUnit.Point, 204);
		label_0.Location = new Point(15, 324);
		label_0.Name = Class439.smethod_0(-435299789);
		label_0.Size = new Size(649, 45);
		label_0.TabIndex = 3;
		label_0.Text = Class439.smethod_0(-435299839);
		label_0.TextAlign = ContentAlignment.MiddleCenter;
		label_3.AutoSize = true;
		label_3.BackColor = Color.Transparent;
		label_3.Font = new Font(Class439.smethod_0(-435299760), 18f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
		label_3.Location = new Point(194, 24);
		label_3.Name = Class439.smethod_0(-435298840);
		label_3.Size = new Size(285, 29);
		label_3.TabIndex = 4;
		label_3.Text = "@MelodyTrady";
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(676, 400);
		base.Controls.Add(label_3);
		base.Controls.Add(label_0);
		base.Controls.Add(label_2);
		base.Controls.Add(label_1);
		base.Controls.Add(pictureBox_0);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435298854);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435298903);
		((ISupportInitialize)pictureBox_0).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
