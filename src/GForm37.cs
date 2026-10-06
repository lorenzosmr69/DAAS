using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm37 : Form
{
	private IContainer icontainer_0;

	private LinkLabel linkLabel_0;

	private PictureBox pictureBox_0;

	private PictureBox pictureBox_1;

	private LinkLabel linkLabel_1;

	private PictureBox pictureBox_2;

	private LinkLabel linkLabel_2;

	private Label label_0;

	public GForm37()
	{
		method_0();
	}

	private void GForm37_Load(object sender, EventArgs e)
	{
	}

	private void linkLabel_2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(((LinkLabel)sender).Text);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_0()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm37));
		linkLabel_0 = new LinkLabel();
		pictureBox_0 = new PictureBox();
		pictureBox_1 = new PictureBox();
		linkLabel_1 = new LinkLabel();
		pictureBox_2 = new PictureBox();
		linkLabel_2 = new LinkLabel();
		label_0 = new Label();
		((ISupportInitialize)pictureBox_0).BeginInit();
		((ISupportInitialize)pictureBox_1).BeginInit();
		((ISupportInitialize)pictureBox_2).BeginInit();
		SuspendLayout();
		linkLabel_0.AutoSize = true;
		linkLabel_0.Font = new Font(Class439.smethod_0(-435412168), 14.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		linkLabel_0.Location = new Point(39, 43);
		linkLabel_0.Name = Class439.smethod_0(-435412217);
		linkLabel_0.Size = new Size(139, 24);
		linkLabel_0.TabIndex = 0;
		linkLabel_0.TabStop = true;
		linkLabel_0.Text = Class439.smethod_0(-435412204);
		linkLabel_0.LinkClicked += linkLabel_2_LinkClicked;
		pictureBox_0.Image = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435412227));
		pictureBox_0.Location = new Point(11, 43);
		pictureBox_0.Name = Class439.smethod_0(-435412283);
		pictureBox_0.Size = new Size(22, 22);
		pictureBox_0.SizeMode = PictureBoxSizeMode.StretchImage;
		pictureBox_0.TabIndex = 1;
		pictureBox_0.TabStop = false;
		pictureBox_1.Image = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435412309));
		pictureBox_1.Location = new Point(11, 78);
		pictureBox_1.Name = Class439.smethod_0(-435412301);
		pictureBox_1.Size = new Size(22, 22);
		pictureBox_1.SizeMode = PictureBoxSizeMode.StretchImage;
		pictureBox_1.TabIndex = 3;
		pictureBox_1.TabStop = false;
		linkLabel_1.AutoSize = true;
		linkLabel_1.Font = new Font(Class439.smethod_0(-435412168), 14.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		linkLabel_1.Location = new Point(39, 78);
		linkLabel_1.Name = Class439.smethod_0(-435412351);
		linkLabel_1.Size = new Size(538, 24);
		linkLabel_1.TabIndex = 2;
		linkLabel_1.TabStop = true;
		linkLabel_1.Text = Class439.smethod_0(-435412330);
		linkLabel_1.LinkClicked += linkLabel_2_LinkClicked;
		pictureBox_2.Image = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435412396));
		pictureBox_2.Location = new Point(11, 114);
		pictureBox_2.Name = Class439.smethod_0(-435412420);
		pictureBox_2.Size = new Size(22, 22);
		pictureBox_2.SizeMode = PictureBoxSizeMode.StretchImage;
		pictureBox_2.TabIndex = 5;
		pictureBox_2.TabStop = false;
		linkLabel_2.AutoSize = true;
		linkLabel_2.Font = new Font(Class439.smethod_0(-435412168), 14.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		linkLabel_2.Location = new Point(39, 114);
		linkLabel_2.Name = Class439.smethod_0(-435412478);
		linkLabel_2.Size = new Size(317, 24);
		linkLabel_2.TabIndex = 4;
		linkLabel_2.TabStop = true;
		linkLabel_2.Text = Class439.smethod_0(-435412461);
		linkLabel_2.LinkClicked += linkLabel_2_LinkClicked;
		label_0.AutoSize = true;
		label_0.Font = new Font(Class439.smethod_0(-435412168), 15.75f, FontStyle.Bold, GraphicsUnit.Point, 204);
		label_0.Location = new Point(144, 9);
		label_0.Name = Class439.smethod_0(-435411506);
		label_0.Size = new Size(326, 25);
		label_0.TabIndex = 6;
		label_0.Text = Class439.smethod_0(-435411493);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.ClientSize = new Size(589, 156);
		base.Controls.Add(label_0);
		base.Controls.Add(pictureBox_2);
		base.Controls.Add(linkLabel_2);
		base.Controls.Add(pictureBox_1);
		base.Controls.Add(linkLabel_1);
		base.Controls.Add(pictureBox_0);
		base.Controls.Add(linkLabel_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435411522);
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Load += GForm37_Load;
		((ISupportInitialize)pictureBox_0).EndInit();
		((ISupportInitialize)pictureBox_1).EndInit();
		((ISupportInitialize)pictureBox_2).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
