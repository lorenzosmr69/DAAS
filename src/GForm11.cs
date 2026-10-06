using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies.MultiHedge;
using FXCommonObjects;

public sealed class GForm11 : Form
{
	private MultiHedgeStrategy multiHedgeStrategy_0;

	private HedgePair hedgePair_0;

	private GClass57 gclass57_0;

	private string string_0 = string.Empty;

	public FXSymbolList fxsymbolList_0;

	private IContainer icontainer_0;

	private GroupBox groupBox_0;

	private Button button_0;

	private CheckBox checkBox_0;

	private CheckBox checkBox_1;

	private NumericUpDown numericUpDown_0;

	private NumericUpDown numericUpDown_1;

	private Label label_0;

	private CheckBox checkBox_2;

	private NumericUpDown numericUpDown_2;

	private Label label_1;

	private NumericUpDown numericUpDown_3;

	private TextBox textBox_0;

	private Label label_2;

	private NumericUpDown numericUpDown_4;

	private Label label_3;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private Label label_4;

	private NumericUpDown numericUpDown_5;

	private Label label_5;

	private GroupBox groupBox_1;

	private Button button_1;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private NumericUpDown numericUpDown_6;

	private Label label_6;

	private NumericUpDown numericUpDown_7;

	private Label label_7;

	private CheckBox checkBox_8;

	private NumericUpDown numericUpDown_8;

	private Label label_8;

	private NumericUpDown numericUpDown_9;

	private NumericUpDown numericUpDown_10;

	private TextBox textBox_1;

	private Label label_9;

	private NumericUpDown numericUpDown_11;

	private Label label_10;

	private CheckBox checkBox_9;

	private CheckBox checkBox_10;

	private CheckBox checkBox_11;

	private Label label_11;

	private Label label_12;

	private GroupBox groupBox_2;

	private Label label_13;

	private Label label_14;

	private Label label_15;

	private NumericUpDown numericUpDown_12;

	private Label label_16;

	private NumericUpDown numericUpDown_13;

	private NumericUpDown numericUpDown_14;

	private Label label_17;

	private GroupBox groupBox_3;

	private Label label_18;

	private NumericUpDown numericUpDown_15;

	private NumericUpDown numericUpDown_16;

	private Label label_19;

	private NumericUpDown numericUpDown_17;

	private Label label_20;

	private NumericUpDown numericUpDown_18;

	private Label label_21;

	private CheckBox checkBox_12;

	private NumericUpDown numericUpDown_19;

	private Label label_22;

	private NumericUpDown numericUpDown_20;

	private Label label_23;

	private NumericUpDown numericUpDown_21;

	private Label label_24;

	private NumericUpDown numericUpDown_22;

	private Label label_25;

	private NumericUpDown numericUpDown_23;

	private Label label_26;

	private NumericUpDown numericUpDown_24;

	private Label label_27;

	private GroupBox groupBox_4;

	private NumericUpDown numericUpDown_25;

	private Label label_28;

	private NumericUpDown numericUpDown_26;

	private Label label_29;

	private NumericUpDown numericUpDown_27;

	private Label label_30;

	private NumericUpDown numericUpDown_28;

	private Label label_31;

	private CheckBox checkBox_13;

	private GroupBox groupBox_5;

	private TextBox textBox_2;

	private Label label_32;

	private TextBox textBox_3;

	private Label label_33;

	private NumericUpDown numericUpDown_29;

	private Label label_34;

	private CheckBox checkBox_14;

	private GroupBox groupBox_6;

	private Button button_2;

	private Button button_3;

	private Button button_4;

	public ListBox listBox_0;

	private CheckBox checkBox_15;

	private CheckBox checkBox_16;

	private CheckBox checkBox_17;

	private GroupBox groupBox_7;

	private NumericUpDown numericUpDown_30;

	private Label label_35;

	private NumericUpDown numericUpDown_31;

	private Label label_36;

	private GroupBox groupBox_8;

	private Label label_37;

	private TextBox textBox_4;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private GroupBox groupBox_9;

	private RadioButton radioButton_2;

	private RadioButton radioButton_3;

	private RadioButton radioButton_4;

	private CheckBox checkBox_18;

	private CheckBox checkBox_19;

	private CheckBox checkBox_20;

	private ComboBox comboBox_0;

	private Label label_38;

	private ComboBox comboBox_1;

	private Label label_39;

	private Button button_5;

	private Button button_6;

	private Button button_7;

	private Button button_8;

	private ComboBox comboBox_2;

	private Label label_40;

	private TextBox textBox_5;

	private Label label_41;

	private Label label_42;

	private CheckBox checkBox_21;

	private GroupBox groupBox_10;

	private RadioButton radioButton_5;

	private RadioButton radioButton_6;

	private CheckBox checkBox_22;

	private NumericUpDown numericUpDown_32;

	private Label label_43;

	public GForm11(MultiHedgeStrategy multiHedgeStrategy_1, HedgePair hedgePair_1, GClass57 gclass57_1, string string_1, FXSymbolList fxsymbolList_1)
	{
		method_6();
		hedgePair_0 = hedgePair_1;
		gclass57_0 = gclass57_1;
		multiHedgeStrategy_0 = multiHedgeStrategy_1;
		fxsymbolList_0 = fxsymbolList_1;
		method_0();
		method_3();
		string_0 = string_1;
	}

	private void method_0()
	{
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329614));
		label_38.Text = gclass57_0.method_3(Class439.smethod_0(-435368839));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368861));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435329656));
		label_42.Text = gclass57_0.method_3(Class439.smethod_0(-435329658));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329686));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329696));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329666));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435329676));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435329726));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435329704));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435329706));
		button_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329748));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435329734));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368749));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329744));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329778));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329788));
		label_39.Text = gclass57_0.method_3(Class439.smethod_0(-435368839));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435368861));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435329656));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329658));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435329686));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329696));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329666));
		checkBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435329676));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435329726));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435329704));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329706));
		button_7.Text = gclass57_0.method_3(Class439.smethod_0(-435329748));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435329734));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435368749));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329744));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435329778));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435329774));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435368679));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435329813));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435329823));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435329793));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435355373));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435329803));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435329831));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435329833));
		checkBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435329875));
		checkBox_21.Text = gclass57_0.method_3(Class439.smethod_0(-435329861));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435329871));
		checkBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435329905));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435329905));
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435329915));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435329915));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435329901));
		label_36.Text = gclass57_0.method_3(Class439.smethod_0(-435329943));
		label_35.Text = gclass57_0.method_3(Class439.smethod_0(-435329945));
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329923));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329973));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329983));
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435329983));
		groupBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435329953));
		radioButton_4.Text = gclass57_0.method_3(Class439.smethod_0(-435329973));
		radioButton_3.Text = gclass57_0.method_3(Class439.smethod_0(-435329983));
		radioButton_2.Text = gclass57_0.method_3(Class439.smethod_0(-435329963));
		groupBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435330013));
		radioButton_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329973));
		radioButton_5.Text = gclass57_0.method_3(Class439.smethod_0(-435329963));
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329991));
		button_4.Text = gclass57_0.method_3(Class439.smethod_0(-435416458));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435416506));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435390404));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435329993));
		checkBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_34.Text = gclass57_0.method_3(Class439.smethod_0(-435330035));
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435330021));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435330031));
		checkBox_18.Text = gclass57_0.method_3(Class439.smethod_0(-435329041));
		checkBox_16.Text = gclass57_0.method_3(Class439.smethod_0(-435329051));
		checkBox_19.Text = gclass57_0.method_3(Class439.smethod_0(-435329037));
		checkBox_15.Text = gclass57_0.method_3(Class439.smethod_0(-435329079));
		checkBox_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_40.Text = gclass57_0.method_3(Class439.smethod_0(-435329081));
		label_41.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		checkBox_17.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		checkBox_22.Text = gclass57_0.method_3(Class439.smethod_0(-435329059));
		button_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329109));
		button_5.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
	}

	public void method_1(List<OffsetGroup> list_0)
	{
		foreach (OffsetGroup item in list_0)
		{
			comboBox_2.Items.Add(item.Name);
		}
	}

	private void method_2()
	{
		BindingSource bindingSource = new BindingSource();
		bindingSource.DataSource = fxsymbolList_0;
		comboBox_0.DataSource = bindingSource;
		comboBox_0.DisplayMember = Class439.smethod_0(-435359983);
		comboBox_0.ValueMember = Class439.smethod_0(-435359983);
		BindingSource bindingSource2 = new BindingSource();
		bindingSource2.DataSource = fxsymbolList_0;
		comboBox_1.DataSource = bindingSource2;
		comboBox_1.DisplayMember = Class439.smethod_0(-435359983);
		comboBox_1.ValueMember = Class439.smethod_0(-435359983);
	}

	private void method_3()
	{
		method_2();
		method_1(multiHedgeStrategy_0.OffsetGroupList);
		if (hedgePair_0 == null)
		{
			return;
		}
		checkBox_17.Checked = hedgePair_0.Enabled;
		comboBox_0.Text = hedgePair_0.SymbolName1;
		numericUpDown_5.Value = (decimal)hedgePair_0.Lots1;
		checkBox_3.Checked = hedgePair_0.CheckQuantity1;
		checkBox_4.Checked = hedgePair_0.AllowSell1;
		checkBox_5.Checked = hedgePair_0.AllowBuy1;
		numericUpDown_2.Value = hedgePair_0.LeverageOpen1;
		numericUpDown_1.Value = hedgePair_0.LeverageClose1;
		numericUpDown_3.Value = (decimal)hedgePair_0.SlippageOpen1;
		numericUpDown_0.Value = (decimal)hedgePair_0.SlippageClose1;
		checkBox_1.Checked = hedgePair_0.DynamicSlippageOpen1;
		checkBox_0.Checked = hedgePair_0.DynamicSlippageClose1;
		textBox_0.Text = hedgePair_0.Comment1;
		numericUpDown_4.Value = hedgePair_0.MagicNumber1;
		comboBox_1.Text = hedgePair_0.SymbolName2;
		numericUpDown_9.Value = (decimal)hedgePair_0.Lots2;
		checkBox_10.Checked = hedgePair_0.AllowSell2;
		checkBox_11.Checked = hedgePair_0.AllowBuy2;
		numericUpDown_8.Value = hedgePair_0.LeverageOpen2;
		numericUpDown_7.Value = hedgePair_0.LeverageClose2;
		checkBox_9.Checked = hedgePair_0.CheckQuantity2;
		numericUpDown_10.Value = (decimal)hedgePair_0.SlippageOpen2;
		numericUpDown_6.Value = (decimal)hedgePair_0.SlippageClose2;
		checkBox_7.Checked = hedgePair_0.DynamicSlippageOpen2;
		checkBox_6.Checked = hedgePair_0.DynamicSlippageClose2;
		textBox_1.Text = hedgePair_0.Comment2;
		numericUpDown_11.Value = hedgePair_0.MagicNumber2;
		numericUpDown_19.Value = (decimal)hedgePair_0.MaxProfit;
		numericUpDown_20.Value = (decimal)hedgePair_0.MinProfit;
		numericUpDown_21.Value = (decimal)hedgePair_0.MaxDiffToClose;
		numericUpDown_22.Value = (decimal)hedgePair_0.MaxDiffToOpen;
		numericUpDown_23.Value = (decimal)hedgePair_0.DiffToClose;
		numericUpDown_24.Value = (decimal)hedgePair_0.DiffToOpen;
		numericUpDown_32.Value = hedgePair_0.Digits;
		numericUpDown_13.Value = (decimal)hedgePair_0.MaxOffsetDeviationOpen;
		numericUpDown_12.Value = (decimal)hedgePair_0.MaxOffsetDeviationClose;
		checkBox_13.Checked = hedgePair_0.EmulatorMode;
		numericUpDown_28.Value = hedgePair_0.EmulatorSlippageOpenOn1;
		numericUpDown_27.Value = hedgePair_0.EmulatorSlippageOpenOn2;
		numericUpDown_26.Value = hedgePair_0.EmulatorSlippageCloseOn1;
		numericUpDown_25.Value = hedgePair_0.EmulatorSlippageCloseOn2;
		textBox_5.Text = hedgePair_0.PairLabel;
		checkBox_16.Checked = hedgePair_0.CloseIfsymbolDisabled;
		numericUpDown_18.Value = hedgePair_0.MaxDealsAtTheSameTime;
		numericUpDown_14.Value = (decimal)hedgePair_0.MaxLotSizeTotal;
		checkBox_19.Checked = hedgePair_0.CloseMultiplyDeals;
		checkBox_18.Checked = hedgePair_0.TradeOnlyAvailableQuantity;
		checkBox_20.Checked = hedgePair_0.RecalcOffsets;
		if (hedgePair_0.profitCalcMethod == ProfitCalcMethod.pcmPoints)
		{
			radioButton_1.Checked = true;
		}
		if (hedgePair_0.profitCalcMethod == ProfitCalcMethod.pcmCurrency)
		{
			radioButton_0.Checked = true;
		}
		if (hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints)
		{
			radioButton_4.Checked = true;
		}
		if (hedgePair_0.diffInputMethod == DiffInputMethod.dimCurrency)
		{
			radioButton_3.Checked = true;
		}
		if (hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
		{
			radioButton_2.Checked = true;
		}
		if (hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
		{
			radioButton_6.Checked = true;
		}
		if (hedgePair_0.slippInputMethod == SlippageInputMethod.simPercents)
		{
			radioButton_5.Checked = true;
		}
		numericUpDown_31.Value = (decimal)hedgePair_0.TradeComission1;
		numericUpDown_30.Value = (decimal)hedgePair_0.TradeComission2;
		checkBox_14.Checked = hedgePair_0.DynamicClose;
		numericUpDown_29.Value = (decimal)hedgePair_0.Target;
		numericUpDown_17.Value = hedgePair_0.PendingSpread;
		numericUpDown_16.Value = hedgePair_0.PendingStep;
		numericUpDown_15.Value = (decimal)hedgePair_0.MinFillSize;
		checkBox_12.Checked = hedgePair_0.ReverseTrading;
		checkBox_21.Checked = hedgePair_0.ReverseTradingClose;
		foreach (TOpenCloseEntry item in hedgePair_0.lstOpenCloseEntry)
		{
			listBox_0.Items.Add(item.method_4());
		}
		checkBox_15.Checked = hedgePair_0.ShowProfitIndicator;
		comboBox_2.SelectedItem = hedgePair_0.offsetGroup;
		checkBox_2.Checked = hedgePair_0.VirtualMode1;
		checkBox_8.Checked = hedgePair_0.VirtualMode2;
		textBox_4.Text = hedgePair_0.ProfitCurrency;
		checkBox_22.Checked = hedgePair_0.CheckDirection;
	}

	private void method_4()
	{
		if (hedgePair_0 == null)
		{
			hedgePair_0 = new HedgePair();
		}
		hedgePair_0.Enabled = checkBox_17.Checked;
		hedgePair_0.SymbolName1 = (string)comboBox_0.SelectedValue;
		hedgePair_0.Lots1 = (double)numericUpDown_5.Value;
		hedgePair_0.AllowSell1 = checkBox_4.Checked;
		hedgePair_0.AllowBuy1 = checkBox_5.Checked;
		hedgePair_0.CheckQuantity1 = checkBox_3.Checked;
		hedgePair_0.LeverageOpen1 = (int)numericUpDown_2.Value;
		hedgePair_0.LeverageClose1 = (int)numericUpDown_1.Value;
		hedgePair_0.SlippageOpen1 = (double)numericUpDown_3.Value;
		hedgePair_0.SlippageClose1 = (double)numericUpDown_0.Value;
		hedgePair_0.DynamicSlippageOpen1 = checkBox_1.Checked;
		hedgePair_0.DynamicSlippageClose1 = checkBox_0.Checked;
		hedgePair_0.Comment1 = textBox_0.Text;
		hedgePair_0.MagicNumber1 = (int)numericUpDown_4.Value;
		hedgePair_0.SymbolName2 = (string)comboBox_1.SelectedValue;
		hedgePair_0.Lots2 = (double)numericUpDown_9.Value;
		hedgePair_0.AllowSell2 = checkBox_10.Checked;
		hedgePair_0.AllowBuy2 = checkBox_11.Checked;
		hedgePair_0.CheckQuantity2 = checkBox_9.Checked;
		hedgePair_0.LeverageOpen2 = (int)numericUpDown_8.Value;
		hedgePair_0.LeverageClose2 = (int)numericUpDown_7.Value;
		hedgePair_0.SlippageOpen2 = (double)numericUpDown_10.Value;
		hedgePair_0.SlippageClose2 = (double)numericUpDown_6.Value;
		hedgePair_0.DynamicSlippageOpen2 = checkBox_7.Checked;
		hedgePair_0.DynamicSlippageClose2 = checkBox_6.Checked;
		hedgePair_0.Comment2 = textBox_1.Text;
		hedgePair_0.MagicNumber2 = (int)numericUpDown_11.Value;
		hedgePair_0.MaxProfit = (double)numericUpDown_19.Value;
		hedgePair_0.MinProfit = (double)numericUpDown_20.Value;
		hedgePair_0.MaxDiffToClose = (double)numericUpDown_21.Value;
		hedgePair_0.MaxDiffToOpen = (double)numericUpDown_22.Value;
		hedgePair_0.DiffToOpen = (double)numericUpDown_24.Value;
		hedgePair_0.DiffToClose = (double)numericUpDown_23.Value;
		hedgePair_0.Digits = (int)numericUpDown_32.Value;
		hedgePair_0.MaxOffsetDeviationOpen = (double)numericUpDown_13.Value;
		hedgePair_0.MaxOffsetDeviationClose = (double)numericUpDown_12.Value;
		hedgePair_0.EmulatorMode = checkBox_13.Checked;
		hedgePair_0.EmulatorSlippageOpenOn1 = (int)numericUpDown_28.Value;
		hedgePair_0.EmulatorSlippageOpenOn2 = (int)numericUpDown_27.Value;
		hedgePair_0.EmulatorSlippageCloseOn1 = (int)numericUpDown_26.Value;
		hedgePair_0.EmulatorSlippageCloseOn2 = (int)numericUpDown_25.Value;
		hedgePair_0.PairLabel = textBox_5.Text;
		hedgePair_0.CloseIfsymbolDisabled = checkBox_16.Checked;
		hedgePair_0.MaxDealsAtTheSameTime = (int)numericUpDown_18.Value;
		hedgePair_0.MaxLotSizeTotal = (double)numericUpDown_14.Value;
		hedgePair_0.CloseMultiplyDeals = checkBox_19.Checked;
		hedgePair_0.TradeOnlyAvailableQuantity = checkBox_18.Checked;
		if (radioButton_1.Checked)
		{
			hedgePair_0.profitCalcMethod = ProfitCalcMethod.pcmPoints;
		}
		if (radioButton_0.Checked)
		{
			hedgePair_0.profitCalcMethod = ProfitCalcMethod.pcmCurrency;
		}
		if (radioButton_4.Checked)
		{
			hedgePair_0.diffInputMethod = DiffInputMethod.dimPoints;
		}
		if (radioButton_3.Checked)
		{
			hedgePair_0.diffInputMethod = DiffInputMethod.dimCurrency;
		}
		if (radioButton_2.Checked)
		{
			hedgePair_0.diffInputMethod = DiffInputMethod.dimPercents;
		}
		if (radioButton_6.Checked)
		{
			hedgePair_0.slippInputMethod = SlippageInputMethod.simPoints;
		}
		if (radioButton_5.Checked)
		{
			hedgePair_0.slippInputMethod = SlippageInputMethod.simPercents;
		}
		hedgePair_0.TradeComission1 = (double)numericUpDown_31.Value;
		hedgePair_0.TradeComission2 = (double)numericUpDown_30.Value;
		hedgePair_0.RecalcOffsets = checkBox_20.Checked;
		hedgePair_0.DynamicClose = checkBox_14.Checked;
		hedgePair_0.Target = (double)numericUpDown_29.Value;
		hedgePair_0.PendingSpread = (int)numericUpDown_17.Value;
		hedgePair_0.PendingStep = (int)numericUpDown_16.Value;
		hedgePair_0.MinFillSize = (double)numericUpDown_15.Value;
		hedgePair_0.ReverseTrading = checkBox_12.Checked;
		hedgePair_0.ReverseTradingClose = checkBox_21.Checked;
		hedgePair_0.lstOpenCloseEntry.Clear();
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			TOpenCloseEntry tOpenCloseEntry = new TOpenCloseEntry();
			tOpenCloseEntry.method_3(listBox_0.Items[i].ToString());
			hedgePair_0.lstOpenCloseEntry.Add(tOpenCloseEntry);
		}
		hedgePair_0.ShowProfitIndicator = checkBox_15.Checked;
		hedgePair_0.offsetGroup = comboBox_2.Text;
		hedgePair_0.VirtualMode1 = checkBox_2.Checked;
		hedgePair_0.VirtualMode2 = checkBox_8.Checked;
		hedgePair_0.ProfitCurrency = textBox_4.Text;
		hedgePair_0.CheckDirection = checkBox_22.Checked;
	}

	private void GForm11_Load(object sender, EventArgs e)
	{
	}

	private void button_6_Click(object sender, EventArgs e)
	{
		if (textBox_5.Text == string.Empty)
		{
			MessageBox.Show(Class439.smethod_0(-435311486));
			textBox_5.Focus();
		}
		else if (comboBox_0.Text == string.Empty)
		{
			MessageBox.Show(Class439.smethod_0(-435329089));
		}
		else if (comboBox_1.Text == string.Empty)
		{
			MessageBox.Show(Class439.smethod_0(-435329174));
		}
		else if (numericUpDown_5.Value == 0m)
		{
			MessageBox.Show(Class439.smethod_0(-435329232));
		}
		else if (numericUpDown_9.Value == 0m)
		{
			MessageBox.Show(Class439.smethod_0(-435329257));
		}
		else if (checkBox_2.Checked && checkBox_8.Checked)
		{
			MessageBox.Show(Class439.smethod_0(-435329334));
		}
		else if (textBox_5.Text != string.Empty && textBox_5.Text.smethod_7())
		{
			MessageBox.Show(Class439.smethod_0(-435329362));
			textBox_5.Focus();
		}
		else
		{
			method_4();
			base.DialogResult = DialogResult.OK;
		}
	}

	private void button_5_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void button_4_Click(object sender, EventArgs e)
	{
		GForm21 gForm = new GForm21(gclass57_0);
		if (gForm.ShowDialog() == DialogResult.OK)
		{
			listBox_0.Items.Add(gForm.comboBox_0.SelectedItem?.ToString() + Class439.smethod_0(-435388342) + gForm.comboBox_1.SelectedItem?.ToString() + Class439.smethod_0(-435388342) + gForm.numericUpDown_0.Value + Class439.smethod_0(-435388342) + gForm.numericUpDown_1.Value);
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (listBox_0.SelectedIndex >= 0)
		{
			string[] array = listBox_0.SelectedItem.ToString().Split('|');
			GForm21 gForm = new GForm21(gclass57_0);
			gForm.comboBox_0.SelectedItem = array[0];
			gForm.comboBox_1.SelectedItem = array[1];
			gForm.numericUpDown_0.Value = int.Parse(array[2]);
			gForm.numericUpDown_1.Value = int.Parse(array[3]);
			if (gForm.ShowDialog() == DialogResult.OK)
			{
				listBox_0.Items[listBox_0.SelectedIndex] = gForm.comboBox_0.SelectedItem?.ToString() + Class439.smethod_0(-435388342) + gForm.comboBox_1.SelectedItem?.ToString() + Class439.smethod_0(-435388342) + gForm.numericUpDown_0.Value + Class439.smethod_0(-435388342) + gForm.numericUpDown_1.Value;
			}
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (listBox_0.SelectedIndex >= 0)
		{
			listBox_0.Items.RemoveAt(listBox_0.SelectedIndex);
		}
	}

	private void radioButton_1_CheckedChanged(object sender, EventArgs e)
	{
		if (radioButton_1.Checked)
		{
			label_36.Text = Class439.smethod_0(-435329413);
			label_35.Text = Class439.smethod_0(-435329471);
			numericUpDown_31.DecimalPlaces = 1;
			numericUpDown_30.DecimalPlaces = 1;
			numericUpDown_31.Value = 0m;
			numericUpDown_30.Value = 0m;
			numericUpDown_29.DecimalPlaces = 0;
			label_34.Text = Class439.smethod_0(-435329489);
		}
		else
		{
			label_36.Text = Class439.smethod_0(-435329521);
			label_35.Text = Class439.smethod_0(-435329520);
			numericUpDown_31.DecimalPlaces = 3;
			numericUpDown_30.DecimalPlaces = 3;
			numericUpDown_29.DecimalPlaces = 8;
			label_34.Text = Class439.smethod_0(-435328539);
		}
		method_5();
	}

	private void method_5()
	{
		if (comboBox_0.SelectedItem == null || comboBox_1.SelectedItem == null)
		{
			return;
		}
		double num = 0.0;
		if (radioButton_1.Checked && radioButton_4.Checked)
		{
			num = (double)(numericUpDown_29.Value + numericUpDown_31.Value + numericUpDown_30.Value) / 2.0;
		}
		if (radioButton_0.Checked && radioButton_3.Checked)
		{
			num = (double)numericUpDown_29.Value / 2.0;
		}
		if (comboBox_0.SelectedItem != null && comboBox_1.SelectedItem != null)
		{
			GClass47 gClass = comboBox_0.SelectedItem as GClass47;
			GClass47 gClass2 = comboBox_1.SelectedItem as GClass47;
			if (gClass.double_4 > 1E-05 && gClass.double_5 > 1E-05 && gClass2.double_4 > 1E-05 && gClass2.double_5 > 1E-05 && radioButton_0.Checked && radioButton_4.Checked)
			{
				double num2 = (double)(numericUpDown_31.Value * numericUpDown_5.Value) * 0.01 * gClass.double_4;
				double num3 = (double)(numericUpDown_30.Value * numericUpDown_9.Value) * 0.01 * gClass2.double_5;
				num = ((double)numericUpDown_29.Value + 2.0 * num2 + 2.0 * num3) / (2.0 * (double)numericUpDown_5.Value);
				num /= Math.Min(gClass.double_1, gClass2.double_1);
			}
		}
		textBox_3.Text = num.ToString(Class439.smethod_0(-435352279));
		textBox_2.Text = num.ToString(Class439.smethod_0(-435352279));
	}

	private void numericUpDown_29_ValueChanged(object sender, EventArgs e)
	{
		method_5();
	}

	private void radioButton_4_CheckedChanged(object sender, EventArgs e)
	{
		method_5();
		int decimalPlaces = 0;
		if (radioButton_4.Checked)
		{
			decimalPlaces = 0;
		}
		if (radioButton_3.Checked)
		{
			decimalPlaces = 2;
		}
		if (radioButton_2.Checked)
		{
			decimalPlaces = 3;
		}
		numericUpDown_24.DecimalPlaces = decimalPlaces;
		numericUpDown_23.DecimalPlaces = decimalPlaces;
		numericUpDown_22.DecimalPlaces = decimalPlaces;
		numericUpDown_21.DecimalPlaces = decimalPlaces;
		numericUpDown_20.DecimalPlaces = decimalPlaces;
		numericUpDown_19.DecimalPlaces = decimalPlaces;
	}

	private void numericUpDown_9_Validated(object sender, EventArgs e)
	{
		method_5();
	}

	private void comboBox_2_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		comboBox_2.SelectedIndex = -1;
	}

	private void button_8_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			new GForm52(hedgePair_0.orderMngOptSide1, gclass57_0, string_0).ShowDialog();
		}
	}

	private void button_7_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			GForm52 gForm = new GForm52(hedgePair_0.orderMngOptSide2, gclass57_0, string_0);
			if (multiHedgeStrategy_0.OpenedDeals.Exists(method_7))
			{
				gForm.toolStripMenuItem_0.Visible = false;
				gForm.toolStripMenuItem_1.Visible = false;
			}
			gForm.ShowDialog();
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			new GForm7(hedgePair_0.spreadControl1, gclass57_0).ShowDialog();
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			new GForm7(hedgePair_0.spreadControl2, gclass57_0).ShowDialog();
		}
	}

	private void radioButton_6_CheckedChanged(object sender, EventArgs e)
	{
		int decimalPlaces = 0;
		if (radioButton_6.Checked)
		{
			decimalPlaces = 0;
		}
		if (radioButton_5.Checked)
		{
			decimalPlaces = 3;
		}
		numericUpDown_3.DecimalPlaces = decimalPlaces;
		numericUpDown_10.DecimalPlaces = decimalPlaces;
		numericUpDown_0.DecimalPlaces = decimalPlaces;
		numericUpDown_6.DecimalPlaces = decimalPlaces;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_6()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm11));
		groupBox_0 = new GroupBox();
		button_8 = new Button();
		comboBox_0 = new ComboBox();
		label_38 = new Label();
		button_0 = new Button();
		checkBox_0 = new CheckBox();
		checkBox_1 = new CheckBox();
		numericUpDown_0 = new NumericUpDown();
		label_42 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_0 = new Label();
		checkBox_2 = new CheckBox();
		numericUpDown_2 = new NumericUpDown();
		label_1 = new Label();
		numericUpDown_5 = new NumericUpDown();
		numericUpDown_3 = new NumericUpDown();
		textBox_0 = new TextBox();
		label_2 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_3 = new Label();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		label_4 = new Label();
		label_5 = new Label();
		groupBox_1 = new GroupBox();
		button_7 = new Button();
		comboBox_1 = new ComboBox();
		label_39 = new Label();
		button_1 = new Button();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		numericUpDown_6 = new NumericUpDown();
		label_6 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_7 = new Label();
		checkBox_8 = new CheckBox();
		numericUpDown_8 = new NumericUpDown();
		label_8 = new Label();
		numericUpDown_9 = new NumericUpDown();
		numericUpDown_10 = new NumericUpDown();
		textBox_1 = new TextBox();
		label_9 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_10 = new Label();
		checkBox_9 = new CheckBox();
		checkBox_10 = new CheckBox();
		checkBox_11 = new CheckBox();
		label_11 = new Label();
		label_12 = new Label();
		groupBox_2 = new GroupBox();
		numericUpDown_32 = new NumericUpDown();
		label_43 = new Label();
		checkBox_22 = new CheckBox();
		checkBox_21 = new CheckBox();
		label_13 = new Label();
		label_14 = new Label();
		label_15 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_16 = new Label();
		numericUpDown_13 = new NumericUpDown();
		numericUpDown_14 = new NumericUpDown();
		label_17 = new Label();
		numericUpDown_18 = new NumericUpDown();
		label_21 = new Label();
		checkBox_12 = new CheckBox();
		numericUpDown_19 = new NumericUpDown();
		label_22 = new Label();
		numericUpDown_20 = new NumericUpDown();
		label_23 = new Label();
		numericUpDown_21 = new NumericUpDown();
		label_24 = new Label();
		numericUpDown_22 = new NumericUpDown();
		label_25 = new Label();
		numericUpDown_23 = new NumericUpDown();
		label_26 = new Label();
		numericUpDown_24 = new NumericUpDown();
		label_27 = new Label();
		groupBox_3 = new GroupBox();
		label_18 = new Label();
		numericUpDown_15 = new NumericUpDown();
		numericUpDown_16 = new NumericUpDown();
		label_19 = new Label();
		numericUpDown_17 = new NumericUpDown();
		label_20 = new Label();
		groupBox_4 = new GroupBox();
		numericUpDown_25 = new NumericUpDown();
		label_28 = new Label();
		numericUpDown_26 = new NumericUpDown();
		label_29 = new Label();
		numericUpDown_27 = new NumericUpDown();
		label_30 = new Label();
		numericUpDown_28 = new NumericUpDown();
		label_31 = new Label();
		checkBox_13 = new CheckBox();
		groupBox_5 = new GroupBox();
		textBox_2 = new TextBox();
		label_32 = new Label();
		textBox_3 = new TextBox();
		label_33 = new Label();
		numericUpDown_29 = new NumericUpDown();
		label_34 = new Label();
		checkBox_14 = new CheckBox();
		groupBox_6 = new GroupBox();
		button_2 = new Button();
		button_3 = new Button();
		button_4 = new Button();
		listBox_0 = new ListBox();
		checkBox_15 = new CheckBox();
		checkBox_16 = new CheckBox();
		checkBox_17 = new CheckBox();
		groupBox_7 = new GroupBox();
		numericUpDown_30 = new NumericUpDown();
		label_35 = new Label();
		numericUpDown_31 = new NumericUpDown();
		label_36 = new Label();
		groupBox_8 = new GroupBox();
		label_37 = new Label();
		textBox_4 = new TextBox();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		groupBox_9 = new GroupBox();
		radioButton_2 = new RadioButton();
		radioButton_3 = new RadioButton();
		radioButton_4 = new RadioButton();
		checkBox_18 = new CheckBox();
		checkBox_19 = new CheckBox();
		checkBox_20 = new CheckBox();
		button_5 = new Button();
		button_6 = new Button();
		comboBox_2 = new ComboBox();
		label_40 = new Label();
		textBox_5 = new TextBox();
		label_41 = new Label();
		groupBox_10 = new GroupBox();
		radioButton_5 = new RadioButton();
		radioButton_6 = new RadioButton();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		groupBox_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_32).BeginInit();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		((ISupportInitialize)numericUpDown_18).BeginInit();
		((ISupportInitialize)numericUpDown_19).BeginInit();
		((ISupportInitialize)numericUpDown_20).BeginInit();
		((ISupportInitialize)numericUpDown_21).BeginInit();
		((ISupportInitialize)numericUpDown_22).BeginInit();
		((ISupportInitialize)numericUpDown_23).BeginInit();
		((ISupportInitialize)numericUpDown_24).BeginInit();
		groupBox_3.SuspendLayout();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		groupBox_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_25).BeginInit();
		((ISupportInitialize)numericUpDown_26).BeginInit();
		((ISupportInitialize)numericUpDown_27).BeginInit();
		((ISupportInitialize)numericUpDown_28).BeginInit();
		groupBox_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_29).BeginInit();
		groupBox_6.SuspendLayout();
		groupBox_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_30).BeginInit();
		((ISupportInitialize)numericUpDown_31).BeginInit();
		groupBox_8.SuspendLayout();
		groupBox_9.SuspendLayout();
		groupBox_10.SuspendLayout();
		SuspendLayout();
		groupBox_0.Controls.Add(button_8);
		groupBox_0.Controls.Add(comboBox_0);
		groupBox_0.Controls.Add(label_38);
		groupBox_0.Controls.Add(button_0);
		groupBox_0.Controls.Add(checkBox_0);
		groupBox_0.Controls.Add(checkBox_1);
		groupBox_0.Controls.Add(numericUpDown_0);
		groupBox_0.Controls.Add(label_42);
		groupBox_0.Controls.Add(numericUpDown_1);
		groupBox_0.Controls.Add(label_0);
		groupBox_0.Controls.Add(checkBox_2);
		groupBox_0.Controls.Add(numericUpDown_2);
		groupBox_0.Controls.Add(label_1);
		groupBox_0.Controls.Add(numericUpDown_5);
		groupBox_0.Controls.Add(numericUpDown_3);
		groupBox_0.Controls.Add(textBox_0);
		groupBox_0.Controls.Add(label_2);
		groupBox_0.Controls.Add(numericUpDown_4);
		groupBox_0.Controls.Add(label_3);
		groupBox_0.Controls.Add(checkBox_3);
		groupBox_0.Controls.Add(checkBox_4);
		groupBox_0.Controls.Add(checkBox_5);
		groupBox_0.Controls.Add(label_4);
		groupBox_0.Controls.Add(label_5);
		groupBox_0.Location = new Point(12, 12);
		groupBox_0.Name = Class439.smethod_0(-435328549);
		groupBox_0.Size = new Size(377, 205);
		groupBox_0.TabIndex = 7;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435328605);
		button_8.Location = new Point(299, 107);
		button_8.Name = Class439.smethod_0(-435328629);
		button_8.Size = new Size(67, 23);
		button_8.TabIndex = 49;
		button_8.Text = Class439.smethod_0(-435328611);
		button_8.UseVisualStyleBackColor = true;
		button_8.Click += button_8_Click;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(85, 16);
		comboBox_0.Name = Class439.smethod_0(-435328659);
		comboBox_0.Size = new Size(137, 21);
		comboBox_0.TabIndex = 48;
		label_38.AutoSize = true;
		label_38.Location = new Point(28, 20);
		label_38.Name = Class439.smethod_0(-435328643);
		label_38.Size = new Size(41, 13);
		label_38.TabIndex = 47;
		label_38.Text = Class439.smethod_0(-435341934);
		button_0.Location = new Point(274, 75);
		button_0.Name = Class439.smethod_0(-435328702);
		button_0.Size = new Size(93, 23);
		button_0.TabIndex = 46;
		button_0.Text = Class439.smethod_0(-435328726);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(154, 76);
		checkBox_0.Name = Class439.smethod_0(-435328705);
		checkBox_0.Size = new Size(118, 17);
		checkBox_0.TabIndex = 45;
		checkBox_0.Text = Class439.smethod_0(-435328743);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(11, 76);
		checkBox_1.Name = Class439.smethod_0(-435328793);
		checkBox_1.Size = new Size(120, 17);
		checkBox_1.TabIndex = 44;
		checkBox_1.Text = Class439.smethod_0(-435328832);
		checkBox_1.UseVisualStyleBackColor = true;
		numericUpDown_0.Location = new Point(221, 48);
		numericUpDown_0.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_0.Minimum = new decimal(new int[4] { 100000, 0, 0, -2147483648 });
		numericUpDown_0.Name = Class439.smethod_0(-435328850);
		numericUpDown_0.Size = new Size(50, 20);
		numericUpDown_0.TabIndex = 43;
		numericUpDown_0.Value = new decimal(new int[4] { 3, 0, 0, 0 });
		label_42.AutoSize = true;
		label_42.Location = new Point(142, 50);
		label_42.Name = Class439.smethod_0(-435328847);
		label_42.Size = new Size(76, 13);
		label_42.TabIndex = 42;
		label_42.Text = Class439.smethod_0(-435328871);
		numericUpDown_1.Location = new Point(276, 170);
		numericUpDown_1.Name = Class439.smethod_0(-435328926);
		numericUpDown_1.Size = new Size(53, 20);
		numericUpDown_1.TabIndex = 41;
		label_0.AutoSize = true;
		label_0.Location = new Point(193, 172);
		label_0.Name = Class439.smethod_0(-435328907);
		label_0.Size = new Size(77, 13);
		label_0.TabIndex = 40;
		label_0.Text = Class439.smethod_0(-435328931);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(243, 112);
		checkBox_2.Name = Class439.smethod_0(-435328986);
		checkBox_2.Size = new Size(55, 17);
		checkBox_2.TabIndex = 38;
		checkBox_2.Text = Class439.smethod_0(-435329013);
		checkBox_2.UseVisualStyleBackColor = true;
		numericUpDown_2.Location = new Point(276, 144);
		numericUpDown_2.Name = Class439.smethod_0(-435329019);
		numericUpDown_2.Size = new Size(53, 20);
		numericUpDown_2.TabIndex = 34;
		label_1.AutoSize = true;
		label_1.Location = new Point(193, 146);
		label_1.Name = Class439.smethod_0(-435328017);
		label_1.Size = new Size(77, 13);
		label_1.TabIndex = 33;
		label_1.Text = Class439.smethod_0(-435328014);
		numericUpDown_5.DecimalPlaces = 5;
		numericUpDown_5.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		numericUpDown_5.Location = new Point(296, 18);
		numericUpDown_5.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435328058);
		numericUpDown_5.Size = new Size(73, 20);
		numericUpDown_5.TabIndex = 29;
		numericUpDown_5.ValueChanged += numericUpDown_9_Validated;
		numericUpDown_5.Validated += numericUpDown_9_Validated;
		numericUpDown_3.Location = new Point(85, 48);
		numericUpDown_3.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_3.Minimum = new decimal(new int[4] { 100000, 0, 0, -2147483648 });
		numericUpDown_3.Name = Class439.smethod_0(-435328089);
		numericUpDown_3.Size = new Size(50, 20);
		numericUpDown_3.TabIndex = 27;
		numericUpDown_3.Value = new decimal(new int[4] { 3, 0, 0, 0 });
		textBox_0.Location = new Point(66, 170);
		textBox_0.Name = Class439.smethod_0(-435328119);
		textBox_0.Size = new Size(109, 20);
		textBox_0.TabIndex = 26;
		label_2.AutoSize = true;
		label_2.Location = new Point(6, 172);
		label_2.Name = Class439.smethod_0(-435328097);
		label_2.Size = new Size(51, 13);
		label_2.TabIndex = 25;
		label_2.Text = Class439.smethod_0(-435341956);
		numericUpDown_4.Location = new Point(65, 142);
		numericUpDown_4.Maximum = new decimal(new int[4] { -1304428544, 434162106, 542, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435328147);
		numericUpDown_4.Size = new Size(110, 20);
		numericUpDown_4.TabIndex = 24;
		label_3.AutoSize = true;
		label_3.Location = new Point(19, 145);
		label_3.Name = Class439.smethod_0(-435328132);
		label_3.Size = new Size(36, 13);
		label_3.TabIndex = 23;
		label_3.Text = Class439.smethod_0(-435328180);
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(163, 112);
		checkBox_3.Name = Class439.smethod_0(-435328168);
		checkBox_3.Size = new Size(74, 17);
		checkBox_3.TabIndex = 19;
		checkBox_3.Text = Class439.smethod_0(-435328221);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_4.AutoSize = true;
		checkBox_4.Checked = true;
		checkBox_4.CheckState = CheckState.Checked;
		checkBox_4.Location = new Point(88, 112);
		checkBox_4.Name = Class439.smethod_0(-435328205);
		checkBox_4.Size = new Size(69, 17);
		checkBox_4.TabIndex = 17;
		checkBox_4.Text = Class439.smethod_0(-435328250);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_5.AutoSize = true;
		checkBox_5.Checked = true;
		checkBox_5.CheckState = CheckState.Checked;
		checkBox_5.Location = new Point(11, 112);
		checkBox_5.Name = Class439.smethod_0(-435328233);
		checkBox_5.Size = new Size(71, 17);
		checkBox_5.TabIndex = 16;
		checkBox_5.Text = Class439.smethod_0(-435328283);
		checkBox_5.UseVisualStyleBackColor = true;
		label_4.AutoSize = true;
		label_4.Location = new Point(6, 50);
		label_4.Name = Class439.smethod_0(-435328338);
		label_4.Size = new Size(75, 13);
		label_4.TabIndex = 12;
		label_4.Text = Class439.smethod_0(-435328335);
		label_5.AutoSize = true;
		label_5.Location = new Point(255, 21);
		label_5.Name = Class439.smethod_0(-435328379);
		label_5.Size = new Size(27, 13);
		label_5.TabIndex = 10;
		label_5.Text = Class439.smethod_0(-435341900);
		groupBox_1.Controls.Add(button_7);
		groupBox_1.Controls.Add(comboBox_1);
		groupBox_1.Controls.Add(label_39);
		groupBox_1.Controls.Add(button_1);
		groupBox_1.Controls.Add(checkBox_6);
		groupBox_1.Controls.Add(checkBox_7);
		groupBox_1.Controls.Add(numericUpDown_6);
		groupBox_1.Controls.Add(label_6);
		groupBox_1.Controls.Add(numericUpDown_7);
		groupBox_1.Controls.Add(label_7);
		groupBox_1.Controls.Add(checkBox_8);
		groupBox_1.Controls.Add(numericUpDown_8);
		groupBox_1.Controls.Add(label_8);
		groupBox_1.Controls.Add(numericUpDown_9);
		groupBox_1.Controls.Add(numericUpDown_10);
		groupBox_1.Controls.Add(textBox_1);
		groupBox_1.Controls.Add(label_9);
		groupBox_1.Controls.Add(numericUpDown_11);
		groupBox_1.Controls.Add(label_10);
		groupBox_1.Controls.Add(checkBox_9);
		groupBox_1.Controls.Add(checkBox_10);
		groupBox_1.Controls.Add(checkBox_11);
		groupBox_1.Controls.Add(label_11);
		groupBox_1.Controls.Add(label_12);
		groupBox_1.Location = new Point(404, 12);
		groupBox_1.Name = Class439.smethod_0(-435328364);
		groupBox_1.Size = new Size(383, 205);
		groupBox_1.TabIndex = 8;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435328388);
		button_7.Location = new Point(287, 106);
		button_7.Name = Class439.smethod_0(-435328444);
		button_7.Size = new Size(67, 23);
		button_7.TabIndex = 160;
		button_7.Text = Class439.smethod_0(-435328611);
		button_7.UseVisualStyleBackColor = true;
		button_7.Click += button_7_Click;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(85, 16);
		comboBox_1.Name = Class439.smethod_0(-435328466);
		comboBox_1.Size = new Size(137, 21);
		comboBox_1.TabIndex = 52;
		label_39.AutoSize = true;
		label_39.Location = new Point(28, 21);
		label_39.Name = Class439.smethod_0(-435328450);
		label_39.Size = new Size(41, 13);
		label_39.TabIndex = 51;
		label_39.Text = Class439.smethod_0(-435341934);
		button_1.Location = new Point(256, 76);
		button_1.Name = Class439.smethod_0(-435328497);
		button_1.Size = new Size(93, 23);
		button_1.TabIndex = 50;
		button_1.Text = Class439.smethod_0(-435328726);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(138, 79);
		checkBox_6.Name = Class439.smethod_0(-435328489);
		checkBox_6.Size = new Size(118, 17);
		checkBox_6.TabIndex = 49;
		checkBox_6.Text = Class439.smethod_0(-435328743);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(12, 79);
		checkBox_7.Name = Class439.smethod_0(-435327503);
		checkBox_7.Size = new Size(120, 17);
		checkBox_7.TabIndex = 48;
		checkBox_7.Text = Class439.smethod_0(-435328832);
		checkBox_7.UseVisualStyleBackColor = true;
		numericUpDown_6.Location = new Point(223, 49);
		numericUpDown_6.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_6.Minimum = new decimal(new int[4] { 100000, 0, 0, -2147483648 });
		numericUpDown_6.Name = Class439.smethod_0(-435327534);
		numericUpDown_6.Size = new Size(50, 20);
		numericUpDown_6.TabIndex = 46;
		numericUpDown_6.Value = new decimal(new int[4] { 3, 0, 0, 0 });
		label_6.AutoSize = true;
		label_6.Location = new Point(142, 52);
		label_6.Name = Class439.smethod_0(-435327579);
		label_6.Size = new Size(76, 13);
		label_6.TabIndex = 45;
		label_6.Text = Class439.smethod_0(-435328871);
		numericUpDown_7.Location = new Point(271, 174);
		numericUpDown_7.Name = Class439.smethod_0(-435327603);
		numericUpDown_7.Size = new Size(53, 20);
		numericUpDown_7.TabIndex = 44;
		label_7.AutoSize = true;
		label_7.Location = new Point(188, 176);
		label_7.Name = Class439.smethod_0(-435327596);
		label_7.Size = new Size(77, 13);
		label_7.TabIndex = 43;
		label_7.Text = Class439.smethod_0(-435328931);
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(231, 112);
		checkBox_8.Name = Class439.smethod_0(-435327620);
		checkBox_8.Size = new Size(55, 17);
		checkBox_8.TabIndex = 41;
		checkBox_8.Text = Class439.smethod_0(-435329013);
		checkBox_8.UseVisualStyleBackColor = true;
		numericUpDown_8.Location = new Point(271, 149);
		numericUpDown_8.Name = Class439.smethod_0(-435327679);
		numericUpDown_8.Size = new Size(53, 20);
		numericUpDown_8.TabIndex = 36;
		label_8.AutoSize = true;
		label_8.Location = new Point(188, 151);
		label_8.Name = Class439.smethod_0(-435327701);
		label_8.Size = new Size(77, 13);
		label_8.TabIndex = 35;
		label_8.Text = Class439.smethod_0(-435328014);
		numericUpDown_9.DecimalPlaces = 5;
		numericUpDown_9.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		numericUpDown_9.Location = new Point(271, 17);
		numericUpDown_9.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435327682);
		numericUpDown_9.Size = new Size(73, 20);
		numericUpDown_9.TabIndex = 30;
		numericUpDown_9.ValueChanged += numericUpDown_9_Validated;
		numericUpDown_9.Validated += numericUpDown_9_Validated;
		numericUpDown_10.Location = new Point(85, 49);
		numericUpDown_10.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_10.Minimum = new decimal(new int[4] { 100000, 0, 0, -2147483648 });
		numericUpDown_10.Name = Class439.smethod_0(-435327713);
		numericUpDown_10.Size = new Size(50, 20);
		numericUpDown_10.TabIndex = 28;
		numericUpDown_10.Value = new decimal(new int[4] { 3, 0, 0, 0 });
		textBox_1.Location = new Point(66, 174);
		textBox_1.Name = Class439.smethod_0(-435327775);
		textBox_1.Size = new Size(109, 20);
		textBox_1.TabIndex = 26;
		label_9.AutoSize = true;
		label_9.Location = new Point(6, 176);
		label_9.Name = Class439.smethod_0(-435327753);
		label_9.Size = new Size(51, 13);
		label_9.TabIndex = 25;
		label_9.Text = Class439.smethod_0(-435341956);
		numericUpDown_11.Location = new Point(65, 146);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435327803);
		numericUpDown_11.Size = new Size(110, 20);
		numericUpDown_11.TabIndex = 24;
		label_10.AutoSize = true;
		label_10.Location = new Point(19, 149);
		label_10.Name = Class439.smethod_0(-435327788);
		label_10.Size = new Size(36, 13);
		label_10.TabIndex = 23;
		label_10.Text = Class439.smethod_0(-435328180);
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(156, 112);
		checkBox_9.Name = Class439.smethod_0(-435327836);
		checkBox_9.Size = new Size(74, 17);
		checkBox_9.TabIndex = 19;
		checkBox_9.Text = Class439.smethod_0(-435328221);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_10.AutoSize = true;
		checkBox_10.Checked = true;
		checkBox_10.CheckState = CheckState.Checked;
		checkBox_10.Location = new Point(85, 112);
		checkBox_10.Name = Class439.smethod_0(-435327857);
		checkBox_10.Size = new Size(69, 17);
		checkBox_10.TabIndex = 17;
		checkBox_10.Text = Class439.smethod_0(-435328250);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_11.AutoSize = true;
		checkBox_11.Checked = true;
		checkBox_11.CheckState = CheckState.Checked;
		checkBox_11.Location = new Point(12, 112);
		checkBox_11.Name = Class439.smethod_0(-435327854);
		checkBox_11.Size = new Size(71, 17);
		checkBox_11.TabIndex = 16;
		checkBox_11.Text = Class439.smethod_0(-435328283);
		checkBox_11.UseVisualStyleBackColor = true;
		label_11.AutoSize = true;
		label_11.Location = new Point(7, 51);
		label_11.Name = Class439.smethod_0(-435327884);
		label_11.Size = new Size(75, 13);
		label_11.TabIndex = 12;
		label_11.Text = Class439.smethod_0(-435328335);
		label_12.AutoSize = true;
		label_12.Location = new Point(238, 20);
		label_12.Name = Class439.smethod_0(-435327905);
		label_12.Size = new Size(27, 13);
		label_12.TabIndex = 10;
		label_12.Text = Class439.smethod_0(-435341900);
		groupBox_2.Controls.Add(numericUpDown_32);
		groupBox_2.Controls.Add(label_43);
		groupBox_2.Controls.Add(checkBox_22);
		groupBox_2.Controls.Add(checkBox_21);
		groupBox_2.Controls.Add(label_13);
		groupBox_2.Controls.Add(label_14);
		groupBox_2.Controls.Add(label_15);
		groupBox_2.Controls.Add(numericUpDown_12);
		groupBox_2.Controls.Add(label_16);
		groupBox_2.Controls.Add(numericUpDown_13);
		groupBox_2.Controls.Add(numericUpDown_14);
		groupBox_2.Controls.Add(label_17);
		groupBox_2.Controls.Add(numericUpDown_18);
		groupBox_2.Controls.Add(label_21);
		groupBox_2.Controls.Add(checkBox_12);
		groupBox_2.Controls.Add(numericUpDown_19);
		groupBox_2.Controls.Add(label_22);
		groupBox_2.Controls.Add(numericUpDown_20);
		groupBox_2.Controls.Add(label_23);
		groupBox_2.Controls.Add(numericUpDown_21);
		groupBox_2.Controls.Add(label_24);
		groupBox_2.Controls.Add(numericUpDown_22);
		groupBox_2.Controls.Add(label_25);
		groupBox_2.Controls.Add(numericUpDown_23);
		groupBox_2.Controls.Add(label_26);
		groupBox_2.Controls.Add(numericUpDown_24);
		groupBox_2.Controls.Add(label_27);
		groupBox_2.Location = new Point(12, 223);
		groupBox_2.Name = Class439.smethod_0(-435327954);
		groupBox_2.Size = new Size(316, 201);
		groupBox_2.TabIndex = 9;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435327945);
		numericUpDown_32.Location = new Point(96, 15);
		numericUpDown_32.Maximum = new decimal(new int[4] { 8, 0, 0, 0 });
		numericUpDown_32.Name = Class439.smethod_0(-435311493);
		numericUpDown_32.Size = new Size(39, 20);
		numericUpDown_32.TabIndex = 68;
		label_43.AutoSize = true;
		label_43.Location = new Point(52, 18);
		label_43.Name = Class439.smethod_0(-435411506);
		label_43.Size = new Size(33, 13);
		label_43.TabIndex = 67;
		label_43.Text = Class439.smethod_0(-435340000);
		checkBox_22.AutoSize = true;
		checkBox_22.Location = new Point(8, 176);
		checkBox_22.Name = Class439.smethod_0(-435327969);
		checkBox_22.Size = new Size(100, 17);
		checkBox_22.TabIndex = 66;
		checkBox_22.Text = Class439.smethod_0(-435327002);
		checkBox_22.UseVisualStyleBackColor = true;
		checkBox_21.AutoSize = true;
		checkBox_21.Location = new Point(6, 155);
		checkBox_21.Name = Class439.smethod_0(-435327032);
		checkBox_21.Size = new Size(94, 17);
		checkBox_21.TabIndex = 65;
		checkBox_21.Text = Class439.smethod_0(-435327011);
		checkBox_21.UseVisualStyleBackColor = true;
		label_13.AutoSize = true;
		label_13.Location = new Point(284, 103);
		label_13.Name = Class439.smethod_0(-435327071);
		label_13.Size = new Size(15, 13);
		label_13.TabIndex = 64;
		label_13.Text = Class439.smethod_0(-435369017);
		label_14.AutoSize = true;
		label_14.Location = new Point(284, 78);
		label_14.Name = Class439.smethod_0(-435327053);
		label_14.Size = new Size(15, 13);
		label_14.TabIndex = 63;
		label_14.Text = Class439.smethod_0(-435369017);
		label_15.AutoSize = true;
		label_15.Location = new Point(179, 101);
		label_15.Name = Class439.smethod_0(-435327091);
		label_15.Size = new Size(57, 13);
		label_15.TabIndex = 62;
		label_15.Text = Class439.smethod_0(-435327073);
		numericUpDown_12.Location = new Point(237, 99);
		numericUpDown_12.Maximum = new decimal(new int[4] { 900, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435327121);
		numericUpDown_12.Size = new Size(41, 20);
		numericUpDown_12.TabIndex = 61;
		label_16.AutoSize = true;
		label_16.Location = new Point(179, 75);
		label_16.Name = Class439.smethod_0(-435327153);
		label_16.Size = new Size(57, 13);
		label_16.TabIndex = 60;
		label_16.Text = Class439.smethod_0(-435327143);
		numericUpDown_13.Location = new Point(237, 73);
		numericUpDown_13.Maximum = new decimal(new int[4] { 900, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435327191);
		numericUpDown_13.Size = new Size(42, 20);
		numericUpDown_13.TabIndex = 58;
		numericUpDown_14.DecimalPlaces = 4;
		numericUpDown_14.Location = new Point(246, 147);
		numericUpDown_14.Maximum = new decimal(new int[4] { 1000000000, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435327224);
		numericUpDown_14.Size = new Size(52, 20);
		numericUpDown_14.TabIndex = 56;
		label_17.AutoSize = true;
		label_17.Location = new Point(108, 149);
		label_17.Name = Class439.smethod_0(-435327216);
		label_17.Size = new Size(134, 13);
		label_17.TabIndex = 55;
		label_17.Text = Class439.smethod_0(-435327246);
		numericUpDown_18.Location = new Point(253, 172);
		numericUpDown_18.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_18.Name = Class439.smethod_0(-435327278);
		numericUpDown_18.Size = new Size(45, 20);
		numericUpDown_18.TabIndex = 51;
		numericUpDown_18.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label_21.AutoSize = true;
		label_21.Location = new Point(121, 175);
		label_21.Name = Class439.smethod_0(-435327300);
		label_21.Size = new Size(131, 13);
		label_21.TabIndex = 50;
		label_21.Text = Class439.smethod_0(-435327336);
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(6, 135);
		checkBox_12.Name = Class439.smethod_0(-435327365);
		checkBox_12.Size = new Size(93, 17);
		checkBox_12.TabIndex = 48;
		checkBox_12.Text = Class439.smethod_0(-435327413);
		checkBox_12.UseVisualStyleBackColor = true;
		numericUpDown_19.Location = new Point(237, 46);
		numericUpDown_19.Maximum = new decimal(new int[4] { 1410065408, 2, 0, 0 });
		numericUpDown_19.Name = Class439.smethod_0(-435327431);
		numericUpDown_19.Size = new Size(61, 20);
		numericUpDown_19.TabIndex = 33;
		label_22.AutoSize = true;
		label_22.Location = new Point(180, 47);
		label_22.Name = Class439.smethod_0(-435327473);
		label_22.Size = new Size(53, 13);
		label_22.TabIndex = 32;
		label_22.Text = Class439.smethod_0(-435327470);
		numericUpDown_20.Location = new Point(237, 19);
		numericUpDown_20.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_20.Name = Class439.smethod_0(-435334685);
		numericUpDown_20.Size = new Size(61, 20);
		numericUpDown_20.TabIndex = 31;
		label_23.AutoSize = true;
		label_23.Location = new Point(181, 22);
		label_23.Name = Class439.smethod_0(-435349836);
		label_23.Size = new Size(50, 13);
		label_23.TabIndex = 30;
		label_23.Text = Class439.smethod_0(-435349861);
		numericUpDown_21.Location = new Point(96, 118);
		numericUpDown_21.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		numericUpDown_21.Minimum = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		numericUpDown_21.Name = Class439.smethod_0(-435334671);
		numericUpDown_21.Size = new Size(79, 20);
		numericUpDown_21.TabIndex = 29;
		label_24.AutoSize = true;
		label_24.Location = new Point(7, 118);
		label_24.Name = Class439.smethod_0(-435334696);
		label_24.Size = new Size(84, 13);
		label_24.TabIndex = 28;
		label_24.Text = Class439.smethod_0(-435334752);
		numericUpDown_22.Location = new Point(96, 92);
		numericUpDown_22.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_22.Minimum = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		numericUpDown_22.Name = Class439.smethod_0(-435334776);
		numericUpDown_22.Size = new Size(79, 20);
		numericUpDown_22.TabIndex = 27;
		label_25.AutoSize = true;
		label_25.Location = new Point(8, 94);
		label_25.Name = Class439.smethod_0(-435334766);
		label_25.Size = new Size(83, 13);
		label_25.TabIndex = 26;
		label_25.Text = Class439.smethod_0(-435334811);
		numericUpDown_23.Location = new Point(97, 65);
		numericUpDown_23.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_23.Minimum = new decimal(new int[4] { -727379968, 232, 0, -2147483648 });
		numericUpDown_23.Name = Class439.smethod_0(-435334836);
		numericUpDown_23.Size = new Size(78, 20);
		numericUpDown_23.TabIndex = 25;
		label_26.AutoSize = true;
		label_26.Location = new Point(27, 67);
		label_26.Name = Class439.smethod_0(-435334832);
		label_26.Size = new Size(63, 13);
		label_26.TabIndex = 24;
		label_26.Text = Class439.smethod_0(-435334875);
		numericUpDown_24.Location = new Point(96, 39);
		numericUpDown_24.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_24.Minimum = new decimal(new int[4] { -727379968, 232, 0, -2147483648 });
		numericUpDown_24.Name = Class439.smethod_0(-435334903);
		numericUpDown_24.Size = new Size(79, 20);
		numericUpDown_24.TabIndex = 23;
		label_27.AutoSize = true;
		label_27.Location = new Point(28, 42);
		label_27.Name = Class439.smethod_0(-435334884);
		label_27.Size = new Size(62, 13);
		label_27.TabIndex = 22;
		label_27.Text = Class439.smethod_0(-435339375);
		groupBox_3.Controls.Add(label_18);
		groupBox_3.Controls.Add(numericUpDown_15);
		groupBox_3.Controls.Add(numericUpDown_16);
		groupBox_3.Controls.Add(label_19);
		groupBox_3.Controls.Add(numericUpDown_17);
		groupBox_3.Controls.Add(label_20);
		groupBox_3.Location = new Point(345, 383);
		groupBox_3.Name = Class439.smethod_0(-435334944);
		groupBox_3.Size = new Size(327, 42);
		groupBox_3.TabIndex = 54;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435334966);
		groupBox_3.Visible = false;
		label_18.AutoSize = true;
		label_18.Location = new Point(209, 19);
		label_18.Name = Class439.smethod_0(-435349327);
		label_18.Size = new Size(45, 13);
		label_18.TabIndex = 38;
		label_18.Text = Class439.smethod_0(-435334994);
		numericUpDown_15.DecimalPlaces = 3;
		numericUpDown_15.Location = new Point(260, 16);
		numericUpDown_15.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_15.Name = Class439.smethod_0(-435334983);
		numericUpDown_15.Size = new Size(61, 20);
		numericUpDown_15.TabIndex = 37;
		numericUpDown_16.Location = new Point(147, 16);
		numericUpDown_16.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_16.Minimum = new decimal(new int[4] { 10000, 0, 0, -2147483648 });
		numericUpDown_16.Name = Class439.smethod_0(-435335027);
		numericUpDown_16.Size = new Size(52, 20);
		numericUpDown_16.TabIndex = 35;
		label_19.AutoSize = true;
		label_19.Location = new Point(112, 18);
		label_19.Name = Class439.smethod_0(-435349231);
		label_19.Size = new Size(29, 13);
		label_19.TabIndex = 34;
		label_19.Text = Class439.smethod_0(-435335023);
		numericUpDown_17.Location = new Point(49, 16);
		numericUpDown_17.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_17.Name = Class439.smethod_0(-435335060);
		numericUpDown_17.Size = new Size(56, 20);
		numericUpDown_17.TabIndex = 33;
		label_20.AutoSize = true;
		label_20.Location = new Point(6, 18);
		label_20.Name = Class439.smethod_0(-435349193);
		label_20.Size = new Size(41, 13);
		label_20.TabIndex = 0;
		label_20.Text = Class439.smethod_0(-435335050);
		groupBox_4.Controls.Add(numericUpDown_25);
		groupBox_4.Controls.Add(label_28);
		groupBox_4.Controls.Add(numericUpDown_26);
		groupBox_4.Controls.Add(label_29);
		groupBox_4.Controls.Add(numericUpDown_27);
		groupBox_4.Controls.Add(label_30);
		groupBox_4.Controls.Add(numericUpDown_28);
		groupBox_4.Controls.Add(label_31);
		groupBox_4.Controls.Add(checkBox_13);
		groupBox_4.Location = new Point(345, 223);
		groupBox_4.Name = Class439.smethod_0(-435335101);
		groupBox_4.Size = new Size(134, 152);
		groupBox_4.TabIndex = 65;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435335088);
		numericUpDown_25.Location = new Point(72, 114);
		numericUpDown_25.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_25.Name = Class439.smethod_0(-435335132);
		numericUpDown_25.Size = new Size(53, 20);
		numericUpDown_25.TabIndex = 36;
		label_28.AutoSize = true;
		label_28.Location = new Point(4, 117);
		label_28.Name = Class439.smethod_0(-435335163);
		label_28.Size = new Size(64, 13);
		label_28.TabIndex = 35;
		label_28.Text = Class439.smethod_0(-435334174);
		numericUpDown_26.Location = new Point(72, 90);
		numericUpDown_26.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_26.Name = Class439.smethod_0(-435334154);
		numericUpDown_26.Size = new Size(53, 20);
		numericUpDown_26.TabIndex = 34;
		label_29.AutoSize = true;
		label_29.Location = new Point(3, 93);
		label_29.Name = Class439.smethod_0(-435334185);
		label_29.Size = new Size(64, 13);
		label_29.TabIndex = 33;
		label_29.Text = Class439.smethod_0(-435334212);
		numericUpDown_27.Location = new Point(72, 66);
		numericUpDown_27.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_27.Name = Class439.smethod_0(-435334272);
		numericUpDown_27.Size = new Size(53, 20);
		numericUpDown_27.TabIndex = 32;
		label_30.AutoSize = true;
		label_30.Location = new Point(4, 69);
		label_30.Name = Class439.smethod_0(-435334304);
		label_30.Size = new Size(63, 13);
		label_30.TabIndex = 31;
		label_30.Text = Class439.smethod_0(-435334328);
		numericUpDown_28.Location = new Point(72, 42);
		numericUpDown_28.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_28.Name = Class439.smethod_0(-435334305);
		numericUpDown_28.Size = new Size(53, 20);
		numericUpDown_28.TabIndex = 30;
		label_31.AutoSize = true;
		label_31.Location = new Point(3, 45);
		label_31.Name = Class439.smethod_0(-435334337);
		label_31.Size = new Size(63, 13);
		label_31.TabIndex = 29;
		label_31.Text = Class439.smethod_0(-435334393);
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(16, 18);
		checkBox_13.Name = Class439.smethod_0(-435334422);
		checkBox_13.Size = new Size(65, 17);
		checkBox_13.TabIndex = 10;
		checkBox_13.Text = Class439.smethod_0(-435340321);
		checkBox_13.UseVisualStyleBackColor = true;
		groupBox_5.Controls.Add(textBox_2);
		groupBox_5.Controls.Add(label_32);
		groupBox_5.Controls.Add(textBox_3);
		groupBox_5.Controls.Add(label_33);
		groupBox_5.Controls.Add(numericUpDown_29);
		groupBox_5.Controls.Add(label_34);
		groupBox_5.Controls.Add(checkBox_14);
		groupBox_5.Location = new Point(183, 435);
		groupBox_5.Name = Class439.smethod_0(-435334401);
		groupBox_5.Size = new Size(127, 184);
		groupBox_5.TabIndex = 66;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435334464);
		textBox_2.Location = new Point(9, 158);
		textBox_2.Name = Class439.smethod_0(-435334525);
		textBox_2.Size = new Size(90, 20);
		textBox_2.TabIndex = 38;
		label_32.AutoSize = true;
		label_32.Location = new Point(6, 139);
		label_32.Name = Class439.smethod_0(-435334506);
		label_32.Size = new Size(94, 13);
		label_32.TabIndex = 37;
		label_32.Text = Class439.smethod_0(-435334555);
		textBox_3.Location = new Point(9, 112);
		textBox_3.Name = Class439.smethod_0(-435334592);
		textBox_3.Size = new Size(90, 20);
		textBox_3.TabIndex = 36;
		label_33.AutoSize = true;
		label_33.Location = new Point(6, 93);
		label_33.Name = Class439.smethod_0(-435334570);
		label_33.Size = new Size(94, 13);
		label_33.TabIndex = 35;
		label_33.Text = Class439.smethod_0(-435334620);
		numericUpDown_29.DecimalPlaces = 2;
		numericUpDown_29.Location = new Point(9, 62);
		numericUpDown_29.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_29.Name = Class439.smethod_0(-435334654);
		numericUpDown_29.Size = new Size(90, 20);
		numericUpDown_29.TabIndex = 34;
		numericUpDown_29.ValueChanged += numericUpDown_29_ValueChanged;
		label_34.AutoSize = true;
		label_34.Location = new Point(6, 41);
		label_34.Name = Class439.smethod_0(-435334627);
		label_34.Size = new Size(106, 13);
		label_34.TabIndex = 33;
		label_34.Text = Class439.smethod_0(-435333657);
		checkBox_14.AutoSize = true;
		checkBox_14.Location = new Point(13, 18);
		checkBox_14.Name = Class439.smethod_0(-435333690);
		checkBox_14.Size = new Size(65, 17);
		checkBox_14.TabIndex = 10;
		checkBox_14.Text = Class439.smethod_0(-435340321);
		checkBox_14.UseVisualStyleBackColor = true;
		groupBox_6.Controls.Add(button_2);
		groupBox_6.Controls.Add(button_3);
		groupBox_6.Controls.Add(button_4);
		groupBox_6.Controls.Add(listBox_0);
		groupBox_6.Location = new Point(12, 431);
		groupBox_6.Name = Class439.smethod_0(-435333717);
		groupBox_6.Size = new Size(162, 198);
		groupBox_6.TabIndex = 67;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435333706);
		button_2.Location = new Point(55, 163);
		button_2.Name = Class439.smethod_0(-435333742);
		button_2.Size = new Size(39, 25);
		button_2.TabIndex = 13;
		button_2.Text = Class439.smethod_0(-435333780);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(101, 162);
		button_3.Name = Class439.smethod_0(-435333765);
		button_3.Size = new Size(56, 25);
		button_3.TabIndex = 12;
		button_3.Text = Class439.smethod_0(-435342236);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		button_4.Location = new Point(10, 162);
		button_4.Name = Class439.smethod_0(-435333813);
		button_4.Size = new Size(39, 25);
		button_4.TabIndex = 11;
		button_4.Text = Class439.smethod_0(-435407359);
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_4_Click;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(10, 23);
		listBox_0.Name = Class439.smethod_0(-435333820);
		listBox_0.Size = new Size(147, 134);
		listBox_0.TabIndex = 0;
		checkBox_15.AutoSize = true;
		checkBox_15.Location = new Point(336, 501);
		checkBox_15.Name = Class439.smethod_0(-435333842);
		checkBox_15.Size = new Size(122, 17);
		checkBox_15.TabIndex = 68;
		checkBox_15.Text = Class439.smethod_0(-435333878);
		checkBox_15.UseVisualStyleBackColor = true;
		checkBox_16.AutoSize = true;
		checkBox_16.Checked = true;
		checkBox_16.CheckState = CheckState.Checked;
		checkBox_16.Location = new Point(336, 458);
		checkBox_16.Name = Class439.smethod_0(-435333866);
		checkBox_16.Size = new Size(129, 17);
		checkBox_16.TabIndex = 69;
		checkBox_16.Text = Class439.smethod_0(-435333904);
		checkBox_16.UseVisualStyleBackColor = true;
		checkBox_17.AutoSize = true;
		checkBox_17.Checked = true;
		checkBox_17.CheckState = CheckState.Checked;
		checkBox_17.Location = new Point(336, 599);
		checkBox_17.Name = Class439.smethod_0(-435333934);
		checkBox_17.Size = new Size(65, 17);
		checkBox_17.TabIndex = 70;
		checkBox_17.Text = Class439.smethod_0(-435340321);
		checkBox_17.UseVisualStyleBackColor = true;
		groupBox_7.Controls.Add(numericUpDown_30);
		groupBox_7.Controls.Add(label_35);
		groupBox_7.Controls.Add(numericUpDown_31);
		groupBox_7.Controls.Add(label_36);
		groupBox_7.Location = new Point(495, 223);
		groupBox_7.Name = Class439.smethod_0(-435333982);
		groupBox_7.Size = new Size(209, 66);
		groupBox_7.TabIndex = 152;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435333967);
		numericUpDown_30.DecimalPlaces = 1;
		numericUpDown_30.Location = new Point(109, 42);
		numericUpDown_30.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_30.Name = Class439.smethod_0(-435334038);
		numericUpDown_30.Size = new Size(56, 20);
		numericUpDown_30.TabIndex = 34;
		numericUpDown_30.Value = new decimal(new int[4] { 3, 0, 0, 65536 });
		label_35.AutoSize = true;
		label_35.Location = new Point(4, 44);
		label_35.Name = Class439.smethod_0(-435334030);
		label_35.Size = new Size(97, 13);
		label_35.TabIndex = 33;
		label_35.Text = Class439.smethod_0(-435329471);
		numericUpDown_31.DecimalPlaces = 1;
		numericUpDown_31.Location = new Point(109, 18);
		numericUpDown_31.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_31.Name = Class439.smethod_0(-435334074);
		numericUpDown_31.Size = new Size(56, 20);
		numericUpDown_31.TabIndex = 32;
		numericUpDown_31.Value = new decimal(new int[4] { 3, 0, 0, 65536 });
		label_36.AutoSize = true;
		label_36.Location = new Point(4, 20);
		label_36.Name = Class439.smethod_0(-435334098);
		label_36.Size = new Size(97, 13);
		label_36.TabIndex = 31;
		label_36.Text = Class439.smethod_0(-435329413);
		groupBox_8.Controls.Add(label_37);
		groupBox_8.Controls.Add(textBox_4);
		groupBox_8.Controls.Add(radioButton_0);
		groupBox_8.Controls.Add(radioButton_1);
		groupBox_8.Location = new Point(495, 295);
		groupBox_8.Name = Class439.smethod_0(-435334094);
		groupBox_8.Size = new Size(124, 85);
		groupBox_8.TabIndex = 153;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435334143);
		label_37.AutoSize = true;
		label_37.Location = new Point(8, 57);
		label_37.Name = Class439.smethod_0(-435334121);
		label_37.Size = new Size(49, 13);
		label_37.TabIndex = 54;
		label_37.Text = Class439.smethod_0(-435417848);
		textBox_4.Location = new Point(59, 54);
		textBox_4.Name = Class439.smethod_0(-435333147);
		textBox_4.Size = new Size(54, 20);
		textBox_4.TabIndex = 53;
		radioButton_0.AutoSize = true;
		radioButton_0.Location = new Point(12, 33);
		radioButton_0.Name = Class439.smethod_0(-435333172);
		radioButton_0.Size = new Size(67, 17);
		radioButton_0.TabIndex = 52;
		radioButton_0.Text = Class439.smethod_0(-435417848);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += radioButton_1_CheckedChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Checked = true;
		radioButton_1.Location = new Point(13, 14);
		radioButton_1.Name = Class439.smethod_0(-435333161);
		radioButton_1.Size = new Size(54, 17);
		radioButton_1.TabIndex = 51;
		radioButton_1.TabStop = true;
		radioButton_1.Text = Class439.smethod_0(-435348897);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += radioButton_1_CheckedChanged;
		groupBox_9.Controls.Add(radioButton_2);
		groupBox_9.Controls.Add(radioButton_3);
		groupBox_9.Controls.Add(radioButton_4);
		groupBox_9.Location = new Point(625, 296);
		groupBox_9.Name = Class439.smethod_0(-435333192);
		groupBox_9.Size = new Size(78, 85);
		groupBox_9.TabIndex = 154;
		groupBox_9.TabStop = false;
		groupBox_9.Text = Class439.smethod_0(-435333234);
		radioButton_2.AutoSize = true;
		radioButton_2.Location = new Point(12, 59);
		radioButton_2.Name = Class439.smethod_0(-435333217);
		radioButton_2.Size = new Size(67, 17);
		radioButton_2.TabIndex = 53;
		radioButton_2.Text = Class439.smethod_0(-435333279);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_2.CheckedChanged += radioButton_4_CheckedChanged;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(12, 37);
		radioButton_3.Name = Class439.smethod_0(-435333264);
		radioButton_3.Size = new Size(67, 17);
		radioButton_3.TabIndex = 52;
		radioButton_3.Text = Class439.smethod_0(-435417848);
		radioButton_3.UseVisualStyleBackColor = true;
		radioButton_3.CheckedChanged += radioButton_4_CheckedChanged;
		radioButton_4.AutoSize = true;
		radioButton_4.Checked = true;
		radioButton_4.Location = new Point(13, 14);
		radioButton_4.Name = Class439.smethod_0(-435333286);
		radioButton_4.Size = new Size(54, 17);
		radioButton_4.TabIndex = 51;
		radioButton_4.TabStop = true;
		radioButton_4.Text = Class439.smethod_0(-435348897);
		radioButton_4.UseVisualStyleBackColor = true;
		radioButton_4.CheckedChanged += radioButton_4_CheckedChanged;
		checkBox_18.AutoSize = true;
		checkBox_18.Location = new Point(336, 435);
		checkBox_18.Name = Class439.smethod_0(-435333330);
		checkBox_18.Size = new Size(143, 17);
		checkBox_18.TabIndex = 155;
		checkBox_18.Text = Class439.smethod_0(-435333363);
		checkBox_18.UseVisualStyleBackColor = true;
		checkBox_19.AutoSize = true;
		checkBox_19.Location = new Point(336, 481);
		checkBox_19.Name = Class439.smethod_0(-435333396);
		checkBox_19.Size = new Size(120, 17);
		checkBox_19.TabIndex = 156;
		checkBox_19.Text = Class439.smethod_0(-435333429);
		checkBox_19.UseVisualStyleBackColor = true;
		checkBox_20.AutoSize = true;
		checkBox_20.Location = new Point(336, 524);
		checkBox_20.Name = Class439.smethod_0(-435333417);
		checkBox_20.Size = new Size(117, 17);
		checkBox_20.TabIndex = 157;
		checkBox_20.Text = Class439.smethod_0(-435333447);
		checkBox_20.UseVisualStyleBackColor = true;
		button_5.Location = new Point(691, 588);
		button_5.Name = Class439.smethod_0(-435388174);
		button_5.Size = new Size(73, 25);
		button_5.TabIndex = 159;
		button_5.Text = Class439.smethod_0(-435380492);
		button_5.UseVisualStyleBackColor = true;
		button_5.Click += button_5_Click;
		button_6.Location = new Point(612, 588);
		button_6.Name = Class439.smethod_0(-435388222);
		button_6.Size = new Size(73, 25);
		button_6.TabIndex = 158;
		button_6.Text = Class439.smethod_0(-435391000);
		button_6.UseVisualStyleBackColor = true;
		button_6.Click += button_6_Click;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(531, 522);
		comboBox_2.Name = Class439.smethod_0(-435333497);
		comboBox_2.Size = new Size(65, 21);
		comboBox_2.TabIndex = 161;
		comboBox_2.MouseDoubleClick += comboBox_2_MouseDoubleClick;
		label_40.AutoSize = true;
		label_40.Location = new Point(460, 525);
		label_40.Name = Class439.smethod_0(-435333525);
		label_40.Size = new Size(65, 13);
		label_40.TabIndex = 160;
		label_40.Text = Class439.smethod_0(-435333508);
		textBox_5.Location = new Point(376, 549);
		textBox_5.Name = Class439.smethod_0(-435333565);
		textBox_5.Size = new Size(223, 20);
		textBox_5.TabIndex = 163;
		label_41.AutoSize = true;
		label_41.Location = new Point(336, 551);
		label_41.Name = Class439.smethod_0(-435333550);
		label_41.Size = new Size(33, 13);
		label_41.TabIndex = 162;
		label_41.Text = Class439.smethod_0(-435361930);
		groupBox_10.Controls.Add(radioButton_5);
		groupBox_10.Controls.Add(radioButton_6);
		groupBox_10.Location = new Point(709, 296);
		groupBox_10.Name = Class439.smethod_0(-435333599);
		groupBox_10.Size = new Size(78, 59);
		groupBox_10.TabIndex = 164;
		groupBox_10.TabStop = false;
		groupBox_10.Text = Class439.smethod_0(-435333580);
		radioButton_5.AutoSize = true;
		radioButton_5.Location = new Point(11, 33);
		radioButton_5.Name = Class439.smethod_0(-435333605);
		radioButton_5.Size = new Size(67, 17);
		radioButton_5.TabIndex = 53;
		radioButton_5.Text = Class439.smethod_0(-435333279);
		radioButton_5.UseVisualStyleBackColor = true;
		radioButton_6.AutoSize = true;
		radioButton_6.Checked = true;
		radioButton_6.Location = new Point(13, 14);
		radioButton_6.Name = Class439.smethod_0(-435332627);
		radioButton_6.Size = new Size(54, 17);
		radioButton_6.TabIndex = 51;
		radioButton_6.TabStop = true;
		radioButton_6.Text = Class439.smethod_0(-435348897);
		radioButton_6.UseVisualStyleBackColor = true;
		radioButton_6.CheckedChanged += radioButton_6_CheckedChanged;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(796, 625);
		base.Controls.Add(groupBox_10);
		base.Controls.Add(textBox_5);
		base.Controls.Add(label_41);
		base.Controls.Add(comboBox_2);
		base.Controls.Add(label_40);
		base.Controls.Add(button_5);
		base.Controls.Add(button_6);
		base.Controls.Add(checkBox_20);
		base.Controls.Add(checkBox_19);
		base.Controls.Add(checkBox_18);
		base.Controls.Add(groupBox_9);
		base.Controls.Add(groupBox_8);
		base.Controls.Add(groupBox_7);
		base.Controls.Add(checkBox_17);
		base.Controls.Add(checkBox_16);
		base.Controls.Add(checkBox_15);
		base.Controls.Add(groupBox_6);
		base.Controls.Add(groupBox_5);
		base.Controls.Add(groupBox_3);
		base.Controls.Add(groupBox_4);
		base.Controls.Add(groupBox_2);
		base.Controls.Add(groupBox_1);
		base.Controls.Add(groupBox_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435332882);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435307589);
		base.Load += GForm11_Load;
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_32).EndInit();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		((ISupportInitialize)numericUpDown_18).EndInit();
		((ISupportInitialize)numericUpDown_19).EndInit();
		((ISupportInitialize)numericUpDown_20).EndInit();
		((ISupportInitialize)numericUpDown_21).EndInit();
		((ISupportInitialize)numericUpDown_22).EndInit();
		((ISupportInitialize)numericUpDown_23).EndInit();
		((ISupportInitialize)numericUpDown_24).EndInit();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		((ISupportInitialize)numericUpDown_15).EndInit();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_17).EndInit();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		((ISupportInitialize)numericUpDown_25).EndInit();
		((ISupportInitialize)numericUpDown_26).EndInit();
		((ISupportInitialize)numericUpDown_27).EndInit();
		((ISupportInitialize)numericUpDown_28).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		((ISupportInitialize)numericUpDown_29).EndInit();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		((ISupportInitialize)numericUpDown_30).EndInit();
		((ISupportInitialize)numericUpDown_31).EndInit();
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		groupBox_9.ResumeLayout(performLayout: false);
		groupBox_9.PerformLayout();
		groupBox_10.ResumeLayout(performLayout: false);
		groupBox_10.PerformLayout();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	private bool method_7(GClass3 gclass3_0)
	{
		return gclass3_0.hedgePair_0 == hedgePair_0;
	}
}
