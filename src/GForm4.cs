using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DAAS.Strategies.BrightDuo;
using DAAS.Strategies.BrightTrio;
using DAAS.Strategies.Hedge;
using DAAS.Strategies.HybridHedge;
using DAAS.Strategies.LPooling;
using DAAS.Strategies.Lock;
using DAAS.Strategies.MultiHedge;
using DAAS.Strategies.OneLeg;
using DAAS.Strategies.OneLegMartingale;
using DAAS.Strategies.Statistical;
using DAAS.Strategies.Triangular;
using FXCommonObjects;
using ns0;

public sealed class GForm4 : Form
{
	private sealed class Class134
	{
		public GForm4 gform4_0;

		public int int_0;

		public Predicate<SessionCombination> predicate_0;

		public Predicate<SessionCombination> predicate_1;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.rightSessionName == gform4_0.list_0[int_0].SessionName;
		}

		internal bool method_1(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.leftSessionName == gform4_0.list_0[int_0].SessionName;
		}
	}

	private sealed class Class135
	{
		public List<string> list_0;

		internal bool method_0(FXSession fxsession_0)
		{
			return list_0.Contains(fxsession_0.SessionName);
		}
	}

	private List<FXSession> list_0;

	private List<object> list_1;

	private IContainer icontainer_0;

	private Panel panel_0;

	private Button button_0;

	private Button button_1;

	private CheckedListBox checkedListBox_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	public GForm4(List<FXSession> list_2, List<object> list_3)
	{
		method_1();
		list_0 = list_2;
		list_1 = list_3;
		for (int i = 0; i < list_0.Count; i++)
		{
			FXSession fXSession = list_0[i];
			checkedListBox_0.Items.Add(fXSession.SessionName);
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		Class135 @class = new Class135();
		int num = 0;
		while (true)
		{
			if (num < checkedListBox_0.Items.Count)
			{
				if (!checkedListBox_0.GetItemChecked(num) || method_0(num))
				{
					num++;
					continue;
				}
				break;
			}
			@class.list_0 = checkedListBox_0.CheckedItems.OfType<string>().ToList();
			list_0.RemoveAll(@class.method_0);
			base.DialogResult = DialogResult.OK;
			break;
		}
	}

	private bool method_0(int int_0)
	{
		Class134 @class = new Class134();
		@class.gform4_0 = this;
		@class.int_0 = int_0;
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

	private void contextMenuStrip_0_Opening(object sender, CancelEventArgs e)
	{
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		bool value = sender == toolStripMenuItem_0;
		for (int i = 0; i < checkedListBox_0.Items.Count; i++)
		{
			checkedListBox_0.SetItemChecked(i, value);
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
		panel_0 = new Panel();
		button_0 = new Button();
		button_1 = new Button();
		checkedListBox_0 = new CheckedListBox();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		panel_0.SuspendLayout();
		contextMenuStrip_0.SuspendLayout();
		SuspendLayout();
		panel_0.Controls.Add(button_0);
		panel_0.Controls.Add(button_1);
		panel_0.Dock = DockStyle.Bottom;
		panel_0.Location = new Point(0, 535);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(461, 47);
		panel_0.TabIndex = 0;
		button_0.Location = new Point(225, 12);
		button_0.Name = Class439.smethod_0(-435388174);
		button_0.Size = new Size(75, 23);
		button_0.TabIndex = 1;
		button_0.Text = Class439.smethod_0(-435380492);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(127, 12);
		button_1.Name = Class439.smethod_0(-435386927);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 0;
		button_1.Text = Class439.smethod_0(-435386972);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		checkedListBox_0.ContextMenuStrip = contextMenuStrip_0;
		checkedListBox_0.Dock = DockStyle.Fill;
		checkedListBox_0.FormattingEnabled = true;
		checkedListBox_0.Location = new Point(0, 0);
		checkedListBox_0.Name = Class439.smethod_0(-435386955);
		checkedListBox_0.Size = new Size(461, 535);
		checkedListBox_0.TabIndex = 1;
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[2] { toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(129, 48);
		contextMenuStrip_0.Opening += contextMenuStrip_0_Opening;
		toolStripMenuItem_0.Name = Class439.smethod_0(-435387038);
		toolStripMenuItem_0.Size = new Size(180, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435387069);
		toolStripMenuItem_0.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435387056);
		toolStripMenuItem_1.Size = new Size(180, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435387082);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(461, 582);
		base.Controls.Add(checkedListBox_0);
		base.Controls.Add(panel_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435387132);
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435387160);
		base.TopMost = true;
		panel_0.ResumeLayout(performLayout: false);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}
}
