using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
internal class Form1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lstSalePersonInfo")]
	private uiListControl _lstSalePersonInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optSummaryReport")]
	private RadioButton _optSummaryReport;

	[AccessedThroughProperty("optDetailReport")]
	private RadioButton _optDetailReport;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRountDiscount")]
	private CheckBox _chkRountDiscount;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiListControl1")]
	private uiListControl _UiListControl1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("RadioButton5")]
	private RadioButton _RadioButton5;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("UiListControl2")]
	private uiListControl _UiListControl2;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("UiListControl3")]
	private uiListControl _UiListControl3;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("RadioButton6")]
	private RadioButton _RadioButton6;

	[AccessedThroughProperty("RadioButton7")]
	private RadioButton _RadioButton7;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("RadioButton8")]
	private RadioButton _RadioButton8;

	[AccessedThroughProperty("RadioButton9")]
	private RadioButton _RadioButton9;

	[AccessedThroughProperty("RadioButton10")]
	private RadioButton _RadioButton10;

	[AccessedThroughProperty("GroupBox21")]
	private GroupBox _GroupBox21;

	[AccessedThroughProperty("UiListControl4")]
	private uiListControl _UiListControl4;

	[AccessedThroughProperty("GroupBox22")]
	private GroupBox _GroupBox22;

	[AccessedThroughProperty("GroupBox23")]
	private GroupBox _GroupBox23;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("GroupBox24")]
	private GroupBox _GroupBox24;

	[AccessedThroughProperty("UiCtrlCustomerCode2")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode2;

	[AccessedThroughProperty("GroupBox25")]
	private GroupBox _GroupBox25;

	[AccessedThroughProperty("DateTimePicker3")]
	private DateTimePicker _DateTimePicker3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DateTimePicker4")]
	private DateTimePicker _DateTimePicker4;

	[AccessedThroughProperty("GroupBox26")]
	private GroupBox _GroupBox26;

	[AccessedThroughProperty("UiCtrlReportCriteria2")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria2;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox27")]
	private GroupBox _GroupBox27;

	[AccessedThroughProperty("UiListControl5")]
	private uiListControl _UiListControl5;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("GroupBox28")]
	private GroupBox _GroupBox28;

	[AccessedThroughProperty("RadioButton11")]
	private RadioButton _RadioButton11;

	[AccessedThroughProperty("RadioButton12")]
	private RadioButton _RadioButton12;

	[AccessedThroughProperty("GroupBox29")]
	private GroupBox _GroupBox29;

	[AccessedThroughProperty("RadioButton13")]
	private RadioButton _RadioButton13;

	[AccessedThroughProperty("RadioButton14")]
	private RadioButton _RadioButton14;

	[AccessedThroughProperty("RadioButton15")]
	private RadioButton _RadioButton15;

	[AccessedThroughProperty("GroupBox30")]
	private GroupBox _GroupBox30;

	[AccessedThroughProperty("UiListControl6")]
	private uiListControl _UiListControl6;

	[AccessedThroughProperty("GroupBox31")]
	private GroupBox _GroupBox31;

	[AccessedThroughProperty("GroupBox32")]
	private GroupBox _GroupBox32;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("GroupBox33")]
	private GroupBox _GroupBox33;

	[AccessedThroughProperty("UiCtrlCustomerCode3")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode3;

	[AccessedThroughProperty("GroupBox34")]
	private GroupBox _GroupBox34;

	[AccessedThroughProperty("DateTimePicker5")]
	private DateTimePicker _DateTimePicker5;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("DateTimePicker6")]
	private DateTimePicker _DateTimePicker6;

	[AccessedThroughProperty("GroupBox35")]
	private GroupBox _GroupBox35;

	[AccessedThroughProperty("UiCtrlReportCriteria3")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria3;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox36")]
	private GroupBox _GroupBox36;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox37")]
	private GroupBox _GroupBox37;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual uiListControl lstSalePersonInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSalePersonInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSalePersonInfo = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGenerateReport = value;
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual RadioButton optSummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSummaryReport = value;
		}
	}

	internal virtual RadioButton optDetailReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDetailReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDetailReport = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual RadioButton optSalesReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSalesReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSalesReturn = value;
		}
	}

	internal virtual RadioButton optReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optReturn = value;
		}
	}

	internal virtual RadioButton optSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSales = value;
		}
	}

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual CheckBox chkRountDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRountDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRountDiscount = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual uiCtrlCustomerCode txtCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerCode = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual uiListControl UiListControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl1 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton3 = value;
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
		}
	}

	internal virtual RadioButton RadioButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton5 = value;
		}
	}

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual uiListControl UiListControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl2 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode1 = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
		}
	}

	internal virtual uiListControl UiListControl3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl3 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual RadioButton RadioButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton6 = value;
		}
	}

	internal virtual RadioButton RadioButton7
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton7 = value;
		}
	}

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
		}
	}

	internal virtual RadioButton RadioButton8
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton8 = value;
		}
	}

	internal virtual RadioButton RadioButton9
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton9 = value;
		}
	}

	internal virtual RadioButton RadioButton10
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton10 = value;
		}
	}

	internal virtual GroupBox GroupBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox21 = value;
		}
	}

	internal virtual uiListControl UiListControl4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl4 = value;
		}
	}

	internal virtual GroupBox GroupBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox22 = value;
		}
	}

	internal virtual GroupBox GroupBox23
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox23 = value;
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	internal virtual GroupBox GroupBox24
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox24 = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode2 = value;
		}
	}

	internal virtual GroupBox GroupBox25
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox25 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker3 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker4 = value;
		}
	}

	internal virtual GroupBox GroupBox26
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox26 = value;
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria2 = value;
		}
	}

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCategoryWiseSalesReport = value;
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
		}
	}

	internal virtual GroupBox GroupBox27
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox27 = value;
		}
	}

	internal virtual uiListControl UiListControl5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl5 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual GroupBox GroupBox28
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox28 = value;
		}
	}

	internal virtual RadioButton RadioButton11
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton11 = value;
		}
	}

	internal virtual RadioButton RadioButton12
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton12 = value;
		}
	}

	internal virtual GroupBox GroupBox29
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox29 = value;
		}
	}

	internal virtual RadioButton RadioButton13
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton13 = value;
		}
	}

	internal virtual RadioButton RadioButton14
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton14 = value;
		}
	}

	internal virtual RadioButton RadioButton15
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton15 = value;
		}
	}

	internal virtual GroupBox GroupBox30
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox30 = value;
		}
	}

	internal virtual uiListControl UiListControl6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl6 = value;
		}
	}

	internal virtual GroupBox GroupBox31
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox31 = value;
		}
	}

	internal virtual GroupBox GroupBox32
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox32 = value;
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox3 = value;
		}
	}

	internal virtual GroupBox GroupBox33
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox33 = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode3 = value;
		}
	}

	internal virtual GroupBox GroupBox34
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox34 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker5 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker6 = value;
		}
	}

	internal virtual GroupBox GroupBox35
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox35 = value;
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria3 = value;
		}
	}

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
		}
	}

	internal virtual GroupBox GroupBox36
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox36 = value;
		}
	}

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
		}
	}

	internal virtual GroupBox GroupBox37
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox37 = value;
		}
	}

	internal virtual CheckBox chkCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCustomerDiscount = value;
		}
	}

	internal virtual CheckBox chkDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDiscount = value;
		}
	}

	internal virtual CheckBox chkAdjDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAdjDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAdjDiscount = value;
		}
	}

	internal virtual CheckBox chkMktDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMktDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMktDiscount = value;
		}
	}

	internal virtual CheckBox chkProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductDetail = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	[DebuggerNonUserCode]
	public Form1()
	{
		__ENCAddToList(this);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.Form1));
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lstSalePersonInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkRountDiscount = new System.Windows.Forms.CheckBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiListControl1 = new Candela.uiListControl();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.RadioButton3 = new System.Windows.Forms.RadioButton();
		this.RadioButton4 = new System.Windows.Forms.RadioButton();
		this.RadioButton5 = new System.Windows.Forms.RadioButton();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.UiListControl2 = new Candela.uiListControl();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.UiListControl3 = new Candela.uiListControl();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.RadioButton6 = new System.Windows.Forms.RadioButton();
		this.RadioButton7 = new System.Windows.Forms.RadioButton();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.RadioButton8 = new System.Windows.Forms.RadioButton();
		this.RadioButton9 = new System.Windows.Forms.RadioButton();
		this.RadioButton10 = new System.Windows.Forms.RadioButton();
		this.GroupBox21 = new System.Windows.Forms.GroupBox();
		this.UiListControl4 = new Candela.uiListControl();
		this.GroupBox22 = new System.Windows.Forms.GroupBox();
		this.GroupBox23 = new System.Windows.Forms.GroupBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.GroupBox24 = new System.Windows.Forms.GroupBox();
		this.UiCtrlCustomerCode2 = new Candela.uiCtrlCustomerCode();
		this.GroupBox25 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker3 = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
		this.GroupBox26 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportCriteria2 = new Candela.uiCtrlReportCriteria();
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox27 = new System.Windows.Forms.GroupBox();
		this.UiListControl5 = new Candela.uiListControl();
		this.Button3 = new System.Windows.Forms.Button();
		this.GroupBox28 = new System.Windows.Forms.GroupBox();
		this.RadioButton11 = new System.Windows.Forms.RadioButton();
		this.RadioButton12 = new System.Windows.Forms.RadioButton();
		this.GroupBox29 = new System.Windows.Forms.GroupBox();
		this.RadioButton13 = new System.Windows.Forms.RadioButton();
		this.RadioButton14 = new System.Windows.Forms.RadioButton();
		this.RadioButton15 = new System.Windows.Forms.RadioButton();
		this.GroupBox30 = new System.Windows.Forms.GroupBox();
		this.UiListControl6 = new Candela.uiListControl();
		this.GroupBox31 = new System.Windows.Forms.GroupBox();
		this.GroupBox32 = new System.Windows.Forms.GroupBox();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this.GroupBox33 = new System.Windows.Forms.GroupBox();
		this.UiCtrlCustomerCode3 = new Candela.uiCtrlCustomerCode();
		this.GroupBox34 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker5 = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.DateTimePicker6 = new System.Windows.Forms.DateTimePicker();
		this.GroupBox35 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportCriteria3 = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox36 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox37 = new System.Windows.Forms.GroupBox();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox5.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		this.GroupBox21.SuspendLayout();
		this.GroupBox22.SuspendLayout();
		this.GroupBox23.SuspendLayout();
		this.GroupBox24.SuspendLayout();
		this.GroupBox25.SuspendLayout();
		this.GroupBox26.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox27.SuspendLayout();
		this.GroupBox28.SuspendLayout();
		this.GroupBox29.SuspendLayout();
		this.GroupBox30.SuspendLayout();
		this.GroupBox31.SuspendLayout();
		this.GroupBox32.SuspendLayout();
		this.GroupBox33.SuspendLayout();
		this.GroupBox34.SuspendLayout();
		this.GroupBox35.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox36.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox37.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(276, 24);
		label2.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "C-11 Sales Man Commission";
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.lstSalePersonInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(777, 228);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(237, 227);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.lstSalePersonInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSalePersonInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSalePersonInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstSalePersonInfo.disableWhenChecked = false;
		this.lstSalePersonInfo.HeadingLabelName = null;
		this.lstSalePersonInfo.HeadingText = "Sales Person Info";
		Candela.uiListControl obj = this.lstSalePersonInfo;
		location = new System.Drawing.Point(5, 9);
		obj.Location = location;
		this.lstSalePersonInfo.Name = "lstSalePersonInfo";
		this.lstSalePersonInfo.ShopOwnerID = null;
		this.lstSalePersonInfo.ShowAddNewButton = false;
		this.lstSalePersonInfo.ShowInverse = true;
		this.lstSalePersonInfo.ShowMagnifierButton = false;
		this.lstSalePersonInfo.ShowNoCheck = false;
		this.lstSalePersonInfo.ShowResetAllButton = false;
		this.lstSalePersonInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSalePersonInfo;
		size = new System.Drawing.Size(225, 212);
		obj2.Size = size;
		this.lstSalePersonInfo.TabIndex = 1;
		this.lstSalePersonInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 461);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox13;
		location = new System.Drawing.Point(413, 462);
		groupBox3.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox13;
		size = new System.Drawing.Size(357, 38);
		groupBox4.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.optSummaryReport;
		location = new System.Drawing.Point(205, 11);
		radioButton.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummaryReport;
		size = new System.Drawing.Size(128, 24);
		radioButton2.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDetailReport;
		location = new System.Drawing.Point(26, 15);
		radioButton3.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optDetailReport;
		size = new System.Drawing.Size(136, 18);
		radioButton4.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox12;
		location = new System.Drawing.Point(5, 462);
		groupBox5.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox12;
		size = new System.Drawing.Size(404, 38);
		groupBox6.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton5.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton6 = this.optSalesReturn;
		size = new System.Drawing.Size(118, 24);
		radioButton6.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optReturn;
		location = new System.Drawing.Point(281, 11);
		radioButton7.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton8 = this.optReturn;
		size = new System.Drawing.Size(112, 24);
		radioButton8.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optSales;
		location = new System.Drawing.Point(147, 11);
		radioButton9.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton10 = this.optSales;
		size = new System.Drawing.Size(112, 24);
		radioButton10.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox7.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 216);
		groupBox8.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj3.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 201);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(765, 64);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkRountDiscount);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(528, 13);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(92, 39);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkRountDiscount;
		location = new System.Drawing.Point(5, 16);
		checkBox.Location = location;
		this.chkRountDiscount.Name = "chkRountDiscount";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRountDiscount;
		size = new System.Drawing.Size(81, 17);
		checkBox2.Size = size;
		this.chkRountDiscount.TabIndex = 0;
		this.chkRountDiscount.Text = "Rnd Dis";
		this.chkRountDiscount.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox9;
		location = new System.Drawing.Point(263, 9);
		groupBox13.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox9;
		size = new System.Drawing.Size(259, 43);
		groupBox14.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.txtCustomerCode.CustomerCreditLimit = 0L;
		this.txtCustomerCode.CustomerID = 0;
		this.txtCustomerCode.CustomerName = null;
		this.txtCustomerCode.CustomerTypeID = 0;
		this.txtCustomerCode.DiscountPercentage = 0.0;
		this.txtCustomerCode.EnableSecurity = false;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj5 = this.txtCustomerCode;
		location = new System.Drawing.Point(7, 17);
		obj5.Location = location;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		Candela.uiCtrlCustomerCode obj6 = this.txtCustomerCode;
		size = new System.Drawing.Size(246, 20);
		obj6.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(105, 16);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox1;
		location = new System.Drawing.Point(5, 76);
		groupBox17.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox1;
		size = new System.Drawing.Size(767, 380);
		groupBox18.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		Candela.uiCtrlReportCriteria obj7 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj7.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj8 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 355);
		obj8.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.UiListControl1);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox2;
		location = new System.Drawing.Point(777, 228);
		groupBox19.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox2;
		size = new System.Drawing.Size(237, 227);
		groupBox20.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.UiListControl1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl1.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl1.disableWhenChecked = false;
		this.UiListControl1.HeadingLabelName = null;
		this.UiListControl1.HeadingText = "Sales Person Info";
		Candela.uiListControl uiListControl2 = this.UiListControl1;
		location = new System.Drawing.Point(5, 9);
		uiListControl2.Location = location;
		this.UiListControl1.Name = "UiListControl1";
		this.UiListControl1.ShopOwnerID = null;
		this.UiListControl1.ShowAddNewButton = false;
		this.UiListControl1.ShowInverse = true;
		this.UiListControl1.ShowMagnifierButton = false;
		this.UiListControl1.ShowNoCheck = false;
		this.UiListControl1.ShowResetAllButton = false;
		this.UiListControl1.ShowSelectall = true;
		Candela.uiListControl uiListControl3 = this.UiListControl1;
		size = new System.Drawing.Size(225, 212);
		uiListControl3.Size = size;
		this.UiListControl1.TabIndex = 1;
		this.UiListControl1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(776, 461);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(233, 39);
		button4.Size = size;
		this.Button1.TabIndex = 5;
		this.Button1.Text = "Generate Report >>>>>>";
		this.Button1.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.RadioButton1);
		this.GroupBox6.Controls.Add(this.RadioButton2);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(413, 462);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(357, 38);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton11 = this.RadioButton1;
		location = new System.Drawing.Point(205, 11);
		radioButton11.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton12 = this.RadioButton1;
		size = new System.Drawing.Size(128, 24);
		radioButton12.Size = size;
		this.RadioButton1.TabIndex = 1;
		this.RadioButton1.Text = "Summary Report";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.RadioButton2.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.RadioButton2;
		location = new System.Drawing.Point(26, 15);
		radioButton13.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton14 = this.RadioButton2;
		size = new System.Drawing.Size(136, 18);
		radioButton14.Size = size;
		this.RadioButton2.TabIndex = 0;
		this.RadioButton2.TabStop = true;
		this.RadioButton2.Text = "Detail Report";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.RadioButton3);
		this.GroupBox8.Controls.Add(this.RadioButton4);
		this.GroupBox8.Controls.Add(this.RadioButton5);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		location = new System.Drawing.Point(5, 462);
		groupBox23.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(404, 38);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 3;
		this.GroupBox8.TabStop = false;
		this.RadioButton3.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.RadioButton3;
		location = new System.Drawing.Point(6, 11);
		radioButton15.Location = location;
		this.RadioButton3.Name = "RadioButton3";
		System.Windows.Forms.RadioButton radioButton16 = this.RadioButton3;
		size = new System.Drawing.Size(118, 24);
		radioButton16.Size = size;
		this.RadioButton3.TabIndex = 0;
		this.RadioButton3.TabStop = true;
		this.RadioButton3.Text = "Sales &&  Return";
		this.RadioButton3.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton17 = this.RadioButton4;
		location = new System.Drawing.Point(281, 11);
		radioButton17.Location = location;
		this.RadioButton4.Name = "RadioButton4";
		System.Windows.Forms.RadioButton radioButton18 = this.RadioButton4;
		size = new System.Drawing.Size(112, 24);
		radioButton18.Size = size;
		this.RadioButton4.TabIndex = 2;
		this.RadioButton4.Text = "Returns Only";
		this.RadioButton4.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton19 = this.RadioButton5;
		location = new System.Drawing.Point(147, 11);
		radioButton19.Location = location;
		this.RadioButton5.Name = "RadioButton5";
		System.Windows.Forms.RadioButton radioButton20 = this.RadioButton5;
		size = new System.Drawing.Size(112, 24);
		radioButton20.Size = size;
		this.RadioButton5.TabIndex = 1;
		this.RadioButton5.Text = "Sales Only";
		this.RadioButton5.UseVisualStyleBackColor = true;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.UiListControl2);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox10;
		location = new System.Drawing.Point(776, 6);
		groupBox25.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox10;
		size = new System.Drawing.Size(237, 216);
		groupBox26.Size = size;
		this.GroupBox10.TabIndex = 1;
		this.GroupBox10.TabStop = false;
		this.UiListControl2.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl2.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl2.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl2.disableWhenChecked = false;
		this.UiListControl2.HeadingLabelName = null;
		this.UiListControl2.HeadingText = "Shop Info";
		Candela.uiListControl uiListControl4 = this.UiListControl2;
		location = new System.Drawing.Point(6, 8);
		uiListControl4.Location = location;
		this.UiListControl2.Name = "UiListControl2";
		this.UiListControl2.ShopOwnerID = null;
		this.UiListControl2.ShowAddNewButton = false;
		this.UiListControl2.ShowInverse = true;
		this.UiListControl2.ShowMagnifierButton = true;
		this.UiListControl2.ShowNoCheck = false;
		this.UiListControl2.ShowResetAllButton = true;
		this.UiListControl2.ShowSelectall = true;
		Candela.uiListControl uiListControl5 = this.UiListControl2;
		size = new System.Drawing.Size(225, 201);
		uiListControl5.Size = size;
		this.UiListControl2.TabIndex = 0;
		this.UiListControl2.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox11.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox11.Controls.Add(this.GroupBox14);
		this.GroupBox11.Controls.Add(this.GroupBox15);
		this.GroupBox11.Controls.Add(this.GroupBox16);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox11;
		location = new System.Drawing.Point(5, 6);
		groupBox27.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox11;
		size = new System.Drawing.Size(765, 64);
		groupBox28.Size = size;
		this.GroupBox11.TabIndex = 0;
		this.GroupBox11.TabStop = false;
		this.GroupBox14.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox14.Controls.Add(this.CheckBox1);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox14;
		location = new System.Drawing.Point(528, 13);
		groupBox29.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox14;
		size = new System.Drawing.Size(92, 39);
		groupBox30.Size = size;
		this.GroupBox14.TabIndex = 5;
		this.GroupBox14.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox1;
		location = new System.Drawing.Point(5, 16);
		checkBox3.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox1;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.CheckBox1.TabIndex = 0;
		this.CheckBox1.Text = "Rnd Dis";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.UiCtrlCustomerCode1);
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox15;
		location = new System.Drawing.Point(263, 9);
		groupBox31.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox15;
		size = new System.Drawing.Size(259, 43);
		groupBox32.Size = size;
		this.GroupBox15.TabIndex = 2;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "Customer No";
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(7, 17);
		uiCtrlCustomerCode2.Location = location;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = false;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(246, 20);
		uiCtrlCustomerCode3.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 0;
		this.UiCtrlCustomerCode1.Tag = null;
		this.GroupBox16.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox16.Controls.Add(this.DateTimePicker1);
		this.GroupBox16.Controls.Add(this.Label3);
		this.GroupBox16.Controls.Add(this.DateTimePicker2);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox16;
		location = new System.Drawing.Point(9, 9);
		groupBox33.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox16;
		size = new System.Drawing.Size(248, 43);
		groupBox34.Size = size;
		this.GroupBox16.TabIndex = 0;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "Date Range";
		this.DateTimePicker1.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.DateTimePicker1;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker5.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.DateTimePicker1;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker6.Size = size;
		this.DateTimePicker1.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(105, 16);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.DateTimePicker2.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.DateTimePicker2;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker7.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.DateTimePicker2;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker8.Size = size;
		this.DateTimePicker2.TabIndex = 0;
		this.GroupBox17.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox17;
		location = new System.Drawing.Point(5, 76);
		groupBox35.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox17;
		size = new System.Drawing.Size(767, 380);
		groupBox36.Size = size;
		this.GroupBox17.TabIndex = 2;
		this.GroupBox17.TabStop = false;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(752, 355);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox18.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox18.Controls.Add(this.UiListControl3);
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox18;
		location = new System.Drawing.Point(777, 228);
		groupBox37.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox18;
		size = new System.Drawing.Size(237, 227);
		groupBox38.Size = size;
		this.GroupBox18.TabIndex = 2;
		this.GroupBox18.TabStop = false;
		this.UiListControl3.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl3.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl3.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl3.disableWhenChecked = false;
		this.UiListControl3.HeadingLabelName = null;
		this.UiListControl3.HeadingText = "Sales Person Info";
		Candela.uiListControl uiListControl6 = this.UiListControl3;
		location = new System.Drawing.Point(5, 9);
		uiListControl6.Location = location;
		this.UiListControl3.Name = "UiListControl3";
		this.UiListControl3.ShopOwnerID = null;
		this.UiListControl3.ShowAddNewButton = false;
		this.UiListControl3.ShowInverse = true;
		this.UiListControl3.ShowMagnifierButton = false;
		this.UiListControl3.ShowNoCheck = false;
		this.UiListControl3.ShowResetAllButton = false;
		this.UiListControl3.ShowSelectall = true;
		Candela.uiListControl uiListControl7 = this.UiListControl3;
		size = new System.Drawing.Size(225, 212);
		uiListControl7.Size = size;
		this.UiListControl3.TabIndex = 1;
		this.UiListControl3.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(776, 461);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(233, 39);
		button6.Size = size;
		this.Button2.TabIndex = 5;
		this.Button2.Text = "Generate Report >>>>>>";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox19.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox19.Controls.Add(this.RadioButton6);
		this.GroupBox19.Controls.Add(this.RadioButton7);
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox19;
		location = new System.Drawing.Point(413, 462);
		groupBox39.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox19;
		size = new System.Drawing.Size(357, 38);
		groupBox40.Size = size;
		this.GroupBox19.TabIndex = 4;
		this.GroupBox19.TabStop = false;
		this.GroupBox19.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton21 = this.RadioButton6;
		location = new System.Drawing.Point(205, 11);
		radioButton21.Location = location;
		this.RadioButton6.Name = "RadioButton6";
		System.Windows.Forms.RadioButton radioButton22 = this.RadioButton6;
		size = new System.Drawing.Size(128, 24);
		radioButton22.Size = size;
		this.RadioButton6.TabIndex = 1;
		this.RadioButton6.Text = "Summary Report";
		this.RadioButton6.UseVisualStyleBackColor = true;
		this.RadioButton7.Checked = true;
		System.Windows.Forms.RadioButton radioButton23 = this.RadioButton7;
		location = new System.Drawing.Point(26, 15);
		radioButton23.Location = location;
		this.RadioButton7.Name = "RadioButton7";
		System.Windows.Forms.RadioButton radioButton24 = this.RadioButton7;
		size = new System.Drawing.Size(136, 18);
		radioButton24.Size = size;
		this.RadioButton7.TabIndex = 0;
		this.RadioButton7.TabStop = true;
		this.RadioButton7.Text = "Detail Report";
		this.RadioButton7.UseVisualStyleBackColor = true;
		this.GroupBox20.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox20.Controls.Add(this.RadioButton8);
		this.GroupBox20.Controls.Add(this.RadioButton9);
		this.GroupBox20.Controls.Add(this.RadioButton10);
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox20;
		location = new System.Drawing.Point(5, 462);
		groupBox41.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox20;
		size = new System.Drawing.Size(404, 38);
		groupBox42.Size = size;
		this.GroupBox20.TabIndex = 3;
		this.GroupBox20.TabStop = false;
		this.RadioButton8.Checked = true;
		System.Windows.Forms.RadioButton radioButton25 = this.RadioButton8;
		location = new System.Drawing.Point(6, 11);
		radioButton25.Location = location;
		this.RadioButton8.Name = "RadioButton8";
		System.Windows.Forms.RadioButton radioButton26 = this.RadioButton8;
		size = new System.Drawing.Size(118, 24);
		radioButton26.Size = size;
		this.RadioButton8.TabIndex = 0;
		this.RadioButton8.TabStop = true;
		this.RadioButton8.Text = "Sales &&  Return";
		this.RadioButton8.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton27 = this.RadioButton9;
		location = new System.Drawing.Point(281, 11);
		radioButton27.Location = location;
		this.RadioButton9.Name = "RadioButton9";
		System.Windows.Forms.RadioButton radioButton28 = this.RadioButton9;
		size = new System.Drawing.Size(112, 24);
		radioButton28.Size = size;
		this.RadioButton9.TabIndex = 2;
		this.RadioButton9.Text = "Returns Only";
		this.RadioButton9.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton29 = this.RadioButton10;
		location = new System.Drawing.Point(147, 11);
		radioButton29.Location = location;
		this.RadioButton10.Name = "RadioButton10";
		System.Windows.Forms.RadioButton radioButton30 = this.RadioButton10;
		size = new System.Drawing.Size(112, 24);
		radioButton30.Size = size;
		this.RadioButton10.TabIndex = 1;
		this.RadioButton10.Text = "Sales Only";
		this.RadioButton10.UseVisualStyleBackColor = true;
		this.GroupBox21.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox21.Controls.Add(this.UiListControl4);
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox21;
		location = new System.Drawing.Point(776, 6);
		groupBox43.Location = location;
		this.GroupBox21.Name = "GroupBox21";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox21;
		size = new System.Drawing.Size(237, 216);
		groupBox44.Size = size;
		this.GroupBox21.TabIndex = 1;
		this.GroupBox21.TabStop = false;
		this.UiListControl4.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl4.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl4.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl4.disableWhenChecked = false;
		this.UiListControl4.HeadingLabelName = null;
		this.UiListControl4.HeadingText = "Shop Info";
		Candela.uiListControl uiListControl8 = this.UiListControl4;
		location = new System.Drawing.Point(6, 8);
		uiListControl8.Location = location;
		this.UiListControl4.Name = "UiListControl4";
		this.UiListControl4.ShopOwnerID = null;
		this.UiListControl4.ShowAddNewButton = false;
		this.UiListControl4.ShowInverse = true;
		this.UiListControl4.ShowMagnifierButton = true;
		this.UiListControl4.ShowNoCheck = false;
		this.UiListControl4.ShowResetAllButton = true;
		this.UiListControl4.ShowSelectall = true;
		Candela.uiListControl uiListControl9 = this.UiListControl4;
		size = new System.Drawing.Size(225, 201);
		uiListControl9.Size = size;
		this.UiListControl4.TabIndex = 0;
		this.UiListControl4.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox22.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox22.Controls.Add(this.GroupBox23);
		this.GroupBox22.Controls.Add(this.GroupBox24);
		this.GroupBox22.Controls.Add(this.GroupBox25);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox22;
		location = new System.Drawing.Point(5, 6);
		groupBox45.Location = location;
		this.GroupBox22.Name = "GroupBox22";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox22;
		size = new System.Drawing.Size(765, 64);
		groupBox46.Size = size;
		this.GroupBox22.TabIndex = 0;
		this.GroupBox22.TabStop = false;
		this.GroupBox23.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox23.Controls.Add(this.CheckBox2);
		System.Windows.Forms.GroupBox groupBox47 = this.GroupBox23;
		location = new System.Drawing.Point(528, 13);
		groupBox47.Location = location;
		this.GroupBox23.Name = "GroupBox23";
		System.Windows.Forms.GroupBox groupBox48 = this.GroupBox23;
		size = new System.Drawing.Size(92, 39);
		groupBox48.Size = size;
		this.GroupBox23.TabIndex = 5;
		this.GroupBox23.TabStop = false;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox2;
		location = new System.Drawing.Point(5, 16);
		checkBox5.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox2;
		size = new System.Drawing.Size(81, 17);
		checkBox6.Size = size;
		this.CheckBox2.TabIndex = 0;
		this.CheckBox2.Text = "Rnd Dis";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.GroupBox24.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox24.Controls.Add(this.UiCtrlCustomerCode2);
		System.Windows.Forms.GroupBox groupBox49 = this.GroupBox24;
		location = new System.Drawing.Point(263, 9);
		groupBox49.Location = location;
		this.GroupBox24.Name = "GroupBox24";
		System.Windows.Forms.GroupBox groupBox50 = this.GroupBox24;
		size = new System.Drawing.Size(259, 43);
		groupBox50.Size = size;
		this.GroupBox24.TabIndex = 2;
		this.GroupBox24.TabStop = false;
		this.GroupBox24.Text = "Customer No";
		this.UiCtrlCustomerCode2.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode2.CustomerID = 0;
		this.UiCtrlCustomerCode2.CustomerName = null;
		this.UiCtrlCustomerCode2.CustomerTypeID = 0;
		this.UiCtrlCustomerCode2.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode2.EnableSecurity = false;
		this.UiCtrlCustomerCode2.FilterByShopID = 0;
		this.UiCtrlCustomerCode2.HaveEndDate = false;
		this.UiCtrlCustomerCode2.HelpKeyPressed = false;
		this.UiCtrlCustomerCode2.isCreditAllow = false;
		this.UiCtrlCustomerCode2.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode2;
		location = new System.Drawing.Point(7, 17);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode2.MobilePhone = null;
		this.UiCtrlCustomerCode2.Name = "UiCtrlCustomerCode2";
		this.UiCtrlCustomerCode2.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode2.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode2.ShowAddCustomer = false;
		this.UiCtrlCustomerCode2.ShowOnlyCreditCustomers = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode2;
		size = new System.Drawing.Size(246, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode2.TabIndex = 0;
		this.UiCtrlCustomerCode2.Tag = null;
		this.GroupBox25.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox25.Controls.Add(this.DateTimePicker3);
		this.GroupBox25.Controls.Add(this.Label4);
		this.GroupBox25.Controls.Add(this.DateTimePicker4);
		System.Windows.Forms.GroupBox groupBox51 = this.GroupBox25;
		location = new System.Drawing.Point(9, 9);
		groupBox51.Location = location;
		this.GroupBox25.Name = "GroupBox25";
		System.Windows.Forms.GroupBox groupBox52 = this.GroupBox25;
		size = new System.Drawing.Size(248, 43);
		groupBox52.Size = size;
		this.GroupBox25.TabIndex = 0;
		this.GroupBox25.TabStop = false;
		this.GroupBox25.Text = "Date Range";
		this.DateTimePicker3.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.DateTimePicker3;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker9.Location = location;
		this.DateTimePicker3.Name = "DateTimePicker3";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.DateTimePicker3;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker10.Size = size;
		this.DateTimePicker3.TabIndex = 2;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(105, 16);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "_";
		this.DateTimePicker4.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.DateTimePicker4;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker11.Location = location;
		this.DateTimePicker4.Name = "DateTimePicker4";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.DateTimePicker4;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker12.Size = size;
		this.DateTimePicker4.TabIndex = 0;
		this.GroupBox26.Controls.Add(this.UiCtrlReportCriteria2);
		this.GroupBox26.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox53 = this.GroupBox26;
		location = new System.Drawing.Point(5, 76);
		groupBox53.Location = location;
		this.GroupBox26.Name = "GroupBox26";
		System.Windows.Forms.GroupBox groupBox54 = this.GroupBox26;
		size = new System.Drawing.Size(767, 380);
		groupBox54.Size = size;
		this.GroupBox26.TabIndex = 2;
		this.GroupBox26.TabStop = false;
		this.UiCtrlReportCriteria2.BackColor = System.Drawing.Color.Transparent;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria4 = this.UiCtrlReportCriteria2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlReportCriteria4.Location = location;
		this.UiCtrlReportCriteria2.Name = "UiCtrlReportCriteria2";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria5 = this.UiCtrlReportCriteria2;
		size = new System.Drawing.Size(752, 355);
		uiCtrlReportCriteria5.Size = size;
		this.UiCtrlReportCriteria2.TabIndex = 0;
		this.UiCtrlReportCriteria2.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(4, 24);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 17;
		this.TabPgCriteria.Controls.Add(this.GroupBox27);
		this.TabPgCriteria.Controls.Add(this.Button3);
		this.TabPgCriteria.Controls.Add(this.GroupBox28);
		this.TabPgCriteria.Controls.Add(this.GroupBox29);
		this.TabPgCriteria.Controls.Add(this.GroupBox30);
		this.TabPgCriteria.Controls.Add(this.GroupBox31);
		this.TabPgCriteria.Controls.Add(this.GroupBox35);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox27.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox27.Controls.Add(this.UiListControl5);
		System.Windows.Forms.GroupBox groupBox55 = this.GroupBox27;
		location = new System.Drawing.Point(777, 228);
		groupBox55.Location = location;
		this.GroupBox27.Name = "GroupBox27";
		System.Windows.Forms.GroupBox groupBox56 = this.GroupBox27;
		size = new System.Drawing.Size(237, 227);
		groupBox56.Size = size;
		this.GroupBox27.TabIndex = 2;
		this.GroupBox27.TabStop = false;
		this.UiListControl5.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl5.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl5.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl5.disableWhenChecked = false;
		this.UiListControl5.HeadingLabelName = null;
		this.UiListControl5.HeadingText = "Sales Person Info";
		Candela.uiListControl uiListControl10 = this.UiListControl5;
		location = new System.Drawing.Point(5, 9);
		uiListControl10.Location = location;
		this.UiListControl5.Name = "UiListControl5";
		this.UiListControl5.ShopOwnerID = null;
		this.UiListControl5.ShowAddNewButton = false;
		this.UiListControl5.ShowInverse = true;
		this.UiListControl5.ShowMagnifierButton = false;
		this.UiListControl5.ShowNoCheck = false;
		this.UiListControl5.ShowResetAllButton = false;
		this.UiListControl5.ShowSelectall = true;
		Candela.uiListControl uiListControl11 = this.UiListControl5;
		size = new System.Drawing.Size(225, 212);
		uiListControl11.Size = size;
		this.UiListControl5.TabIndex = 1;
		this.UiListControl5.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button7 = this.Button3;
		location = new System.Drawing.Point(776, 461);
		button7.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button8 = this.Button3;
		size = new System.Drawing.Size(233, 39);
		button8.Size = size;
		this.Button3.TabIndex = 5;
		this.Button3.Text = "Generate Report >>>>>>";
		this.Button3.UseVisualStyleBackColor = true;
		this.GroupBox28.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox28.Controls.Add(this.RadioButton11);
		this.GroupBox28.Controls.Add(this.RadioButton12);
		System.Windows.Forms.GroupBox groupBox57 = this.GroupBox28;
		location = new System.Drawing.Point(413, 462);
		groupBox57.Location = location;
		this.GroupBox28.Name = "GroupBox28";
		System.Windows.Forms.GroupBox groupBox58 = this.GroupBox28;
		size = new System.Drawing.Size(357, 38);
		groupBox58.Size = size;
		this.GroupBox28.TabIndex = 4;
		this.GroupBox28.TabStop = false;
		this.GroupBox28.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton31 = this.RadioButton11;
		location = new System.Drawing.Point(205, 11);
		radioButton31.Location = location;
		this.RadioButton11.Name = "RadioButton11";
		System.Windows.Forms.RadioButton radioButton32 = this.RadioButton11;
		size = new System.Drawing.Size(128, 24);
		radioButton32.Size = size;
		this.RadioButton11.TabIndex = 1;
		this.RadioButton11.Text = "Summary Report";
		this.RadioButton11.UseVisualStyleBackColor = true;
		this.RadioButton12.Checked = true;
		System.Windows.Forms.RadioButton radioButton33 = this.RadioButton12;
		location = new System.Drawing.Point(26, 15);
		radioButton33.Location = location;
		this.RadioButton12.Name = "RadioButton12";
		System.Windows.Forms.RadioButton radioButton34 = this.RadioButton12;
		size = new System.Drawing.Size(136, 18);
		radioButton34.Size = size;
		this.RadioButton12.TabIndex = 0;
		this.RadioButton12.TabStop = true;
		this.RadioButton12.Text = "Detail Report";
		this.RadioButton12.UseVisualStyleBackColor = true;
		this.GroupBox29.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox29.Controls.Add(this.RadioButton13);
		this.GroupBox29.Controls.Add(this.RadioButton14);
		this.GroupBox29.Controls.Add(this.RadioButton15);
		System.Windows.Forms.GroupBox groupBox59 = this.GroupBox29;
		location = new System.Drawing.Point(5, 462);
		groupBox59.Location = location;
		this.GroupBox29.Name = "GroupBox29";
		System.Windows.Forms.GroupBox groupBox60 = this.GroupBox29;
		size = new System.Drawing.Size(404, 38);
		groupBox60.Size = size;
		this.GroupBox29.TabIndex = 3;
		this.GroupBox29.TabStop = false;
		this.RadioButton13.Checked = true;
		System.Windows.Forms.RadioButton radioButton35 = this.RadioButton13;
		location = new System.Drawing.Point(6, 11);
		radioButton35.Location = location;
		this.RadioButton13.Name = "RadioButton13";
		System.Windows.Forms.RadioButton radioButton36 = this.RadioButton13;
		size = new System.Drawing.Size(118, 24);
		radioButton36.Size = size;
		this.RadioButton13.TabIndex = 0;
		this.RadioButton13.TabStop = true;
		this.RadioButton13.Text = "Sales &&  Return";
		this.RadioButton13.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton37 = this.RadioButton14;
		location = new System.Drawing.Point(281, 11);
		radioButton37.Location = location;
		this.RadioButton14.Name = "RadioButton14";
		System.Windows.Forms.RadioButton radioButton38 = this.RadioButton14;
		size = new System.Drawing.Size(112, 24);
		radioButton38.Size = size;
		this.RadioButton14.TabIndex = 2;
		this.RadioButton14.Text = "Returns Only";
		this.RadioButton14.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton39 = this.RadioButton15;
		location = new System.Drawing.Point(147, 11);
		radioButton39.Location = location;
		this.RadioButton15.Name = "RadioButton15";
		System.Windows.Forms.RadioButton radioButton40 = this.RadioButton15;
		size = new System.Drawing.Size(112, 24);
		radioButton40.Size = size;
		this.RadioButton15.TabIndex = 1;
		this.RadioButton15.Text = "Sales Only";
		this.RadioButton15.UseVisualStyleBackColor = true;
		this.GroupBox30.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox30.Controls.Add(this.UiListControl6);
		System.Windows.Forms.GroupBox groupBox61 = this.GroupBox30;
		location = new System.Drawing.Point(776, 6);
		groupBox61.Location = location;
		this.GroupBox30.Name = "GroupBox30";
		System.Windows.Forms.GroupBox groupBox62 = this.GroupBox30;
		size = new System.Drawing.Size(237, 216);
		groupBox62.Size = size;
		this.GroupBox30.TabIndex = 1;
		this.GroupBox30.TabStop = false;
		this.UiListControl6.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl6.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl6.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl6.disableWhenChecked = false;
		this.UiListControl6.HeadingLabelName = null;
		this.UiListControl6.HeadingText = "Shop Info";
		Candela.uiListControl uiListControl12 = this.UiListControl6;
		location = new System.Drawing.Point(6, 8);
		uiListControl12.Location = location;
		this.UiListControl6.Name = "UiListControl6";
		this.UiListControl6.ShopOwnerID = null;
		this.UiListControl6.ShowAddNewButton = false;
		this.UiListControl6.ShowInverse = true;
		this.UiListControl6.ShowMagnifierButton = true;
		this.UiListControl6.ShowNoCheck = false;
		this.UiListControl6.ShowResetAllButton = true;
		this.UiListControl6.ShowSelectall = true;
		Candela.uiListControl uiListControl13 = this.UiListControl6;
		size = new System.Drawing.Size(225, 201);
		uiListControl13.Size = size;
		this.UiListControl6.TabIndex = 0;
		this.UiListControl6.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox31.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox31.Controls.Add(this.GroupBox32);
		this.GroupBox31.Controls.Add(this.GroupBox33);
		this.GroupBox31.Controls.Add(this.GroupBox34);
		System.Windows.Forms.GroupBox groupBox63 = this.GroupBox31;
		location = new System.Drawing.Point(5, 6);
		groupBox63.Location = location;
		this.GroupBox31.Name = "GroupBox31";
		System.Windows.Forms.GroupBox groupBox64 = this.GroupBox31;
		size = new System.Drawing.Size(765, 64);
		groupBox64.Size = size;
		this.GroupBox31.TabIndex = 0;
		this.GroupBox31.TabStop = false;
		this.GroupBox32.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox32.Controls.Add(this.CheckBox3);
		System.Windows.Forms.GroupBox groupBox65 = this.GroupBox32;
		location = new System.Drawing.Point(528, 13);
		groupBox65.Location = location;
		this.GroupBox32.Name = "GroupBox32";
		System.Windows.Forms.GroupBox groupBox66 = this.GroupBox32;
		size = new System.Drawing.Size(92, 39);
		groupBox66.Size = size;
		this.GroupBox32.TabIndex = 5;
		this.GroupBox32.TabStop = false;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox3;
		location = new System.Drawing.Point(5, 16);
		checkBox7.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox3;
		size = new System.Drawing.Size(81, 17);
		checkBox8.Size = size;
		this.CheckBox3.TabIndex = 0;
		this.CheckBox3.Text = "Rnd Dis";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.GroupBox33.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox33.Controls.Add(this.UiCtrlCustomerCode3);
		System.Windows.Forms.GroupBox groupBox67 = this.GroupBox33;
		location = new System.Drawing.Point(263, 9);
		groupBox67.Location = location;
		this.GroupBox33.Name = "GroupBox33";
		System.Windows.Forms.GroupBox groupBox68 = this.GroupBox33;
		size = new System.Drawing.Size(259, 43);
		groupBox68.Size = size;
		this.GroupBox33.TabIndex = 2;
		this.GroupBox33.TabStop = false;
		this.GroupBox33.Text = "Customer No";
		this.UiCtrlCustomerCode3.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode3.CustomerID = 0;
		this.UiCtrlCustomerCode3.CustomerName = null;
		this.UiCtrlCustomerCode3.CustomerTypeID = 0;
		this.UiCtrlCustomerCode3.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode3.EnableSecurity = false;
		this.UiCtrlCustomerCode3.FilterByShopID = 0;
		this.UiCtrlCustomerCode3.HaveEndDate = false;
		this.UiCtrlCustomerCode3.HelpKeyPressed = false;
		this.UiCtrlCustomerCode3.isCreditAllow = false;
		this.UiCtrlCustomerCode3.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode6 = this.UiCtrlCustomerCode3;
		location = new System.Drawing.Point(7, 17);
		uiCtrlCustomerCode6.Location = location;
		this.UiCtrlCustomerCode3.MobilePhone = null;
		this.UiCtrlCustomerCode3.Name = "UiCtrlCustomerCode3";
		this.UiCtrlCustomerCode3.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode3.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode3.ShowAddCustomer = false;
		this.UiCtrlCustomerCode3.ShowOnlyCreditCustomers = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode7 = this.UiCtrlCustomerCode3;
		size = new System.Drawing.Size(246, 20);
		uiCtrlCustomerCode7.Size = size;
		this.UiCtrlCustomerCode3.TabIndex = 0;
		this.UiCtrlCustomerCode3.Tag = null;
		this.GroupBox34.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox34.Controls.Add(this.DateTimePicker5);
		this.GroupBox34.Controls.Add(this.Label5);
		this.GroupBox34.Controls.Add(this.DateTimePicker6);
		System.Windows.Forms.GroupBox groupBox69 = this.GroupBox34;
		location = new System.Drawing.Point(9, 9);
		groupBox69.Location = location;
		this.GroupBox34.Name = "GroupBox34";
		System.Windows.Forms.GroupBox groupBox70 = this.GroupBox34;
		size = new System.Drawing.Size(248, 43);
		groupBox70.Size = size;
		this.GroupBox34.TabIndex = 0;
		this.GroupBox34.TabStop = false;
		this.GroupBox34.Text = "Date Range";
		this.DateTimePicker5.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker5.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.DateTimePicker5;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker13.Location = location;
		this.DateTimePicker5.Name = "DateTimePicker5";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.DateTimePicker5;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker14.Size = size;
		this.DateTimePicker5.TabIndex = 2;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(105, 16);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.Label5.TabIndex = 1;
		this.Label5.Text = "_";
		this.DateTimePicker6.CustomFormat = "dd/MMM/yyyy";
		this.DateTimePicker6.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.DateTimePicker6;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker15.Location = location;
		this.DateTimePicker6.Name = "DateTimePicker6";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.DateTimePicker6;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker16.Size = size;
		this.DateTimePicker6.TabIndex = 0;
		this.GroupBox35.Controls.Add(this.UiCtrlReportCriteria3);
		this.GroupBox35.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox71 = this.GroupBox35;
		location = new System.Drawing.Point(5, 76);
		groupBox71.Location = location;
		this.GroupBox35.Name = "GroupBox35";
		System.Windows.Forms.GroupBox groupBox72 = this.GroupBox35;
		size = new System.Drawing.Size(767, 380);
		groupBox72.Size = size;
		this.GroupBox35.TabIndex = 2;
		this.GroupBox35.TabStop = false;
		this.UiCtrlReportCriteria3.BackColor = System.Drawing.Color.Transparent;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria6 = this.UiCtrlReportCriteria3;
		location = new System.Drawing.Point(6, 19);
		uiCtrlReportCriteria6.Location = location;
		this.UiCtrlReportCriteria3.Name = "UiCtrlReportCriteria3";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria7 = this.UiCtrlReportCriteria3;
		size = new System.Drawing.Size(752, 355);
		uiCtrlReportCriteria7.Size = size;
		this.UiCtrlReportCriteria3.TabIndex = 0;
		this.UiCtrlReportCriteria3.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox36);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 503);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox36.Controls.Add(this.grdAllRecords);
		this.GroupBox36.Controls.Add(this.GroupBox37);
		this.GroupBox36.Controls.Add(this.chkProductDetail);
		this.GroupBox36.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox36.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox73 = this.GroupBox36;
		location = new System.Drawing.Point(3, 3);
		groupBox73.Location = location;
		this.GroupBox36.Name = "GroupBox36";
		System.Windows.Forms.GroupBox groupBox74 = this.GroupBox36;
		size = new System.Drawing.Size(1011, 529);
		groupBox74.Size = size;
		this.GroupBox36.TabIndex = 0;
		this.GroupBox36.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("GridEXLayout1.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 447);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox37.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox37.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox37.Controls.Add(this.chkDiscount);
		this.GroupBox37.Controls.Add(this.chkAdjDiscount);
		this.GroupBox37.Controls.Add(this.chkMktDiscount);
		System.Windows.Forms.GroupBox groupBox75 = this.GroupBox37;
		location = new System.Drawing.Point(6, 13);
		groupBox75.Location = location;
		this.GroupBox37.Name = "GroupBox37";
		System.Windows.Forms.GroupBox groupBox76 = this.GroupBox37;
		size = new System.Drawing.Size(379, 34);
		groupBox76.Size = size;
		this.GroupBox37.TabIndex = 0;
		this.GroupBox37.TabStop = false;
		this.GroupBox37.Text = "Options To View";
		System.Windows.Forms.CheckBox checkBox9 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(286, 15);
		checkBox9.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(87, 18);
		checkBox10.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkDiscount;
		location = new System.Drawing.Point(210, 15);
		checkBox11.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox12 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox12.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkAdjDiscount;
		location = new System.Drawing.Point(114, 15);
		checkBox13.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox14 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox14.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 15);
		checkBox15.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox16 = this.chkMktDiscount;
		size = new System.Drawing.Size(101, 17);
		checkBox16.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkProductDetail;
		location = new System.Drawing.Point(877, 28);
		checkBox17.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox18 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox18.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(391, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(480, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Controls.Add(this.Label1);
		this.Name = "Form1";
		this.Text = "Sales Man Commission";
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox19.ResumeLayout(false);
		this.GroupBox20.ResumeLayout(false);
		this.GroupBox21.ResumeLayout(false);
		this.GroupBox22.ResumeLayout(false);
		this.GroupBox23.ResumeLayout(false);
		this.GroupBox24.ResumeLayout(false);
		this.GroupBox25.ResumeLayout(false);
		this.GroupBox25.PerformLayout();
		this.GroupBox26.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox27.ResumeLayout(false);
		this.GroupBox28.ResumeLayout(false);
		this.GroupBox29.ResumeLayout(false);
		this.GroupBox30.ResumeLayout(false);
		this.GroupBox31.ResumeLayout(false);
		this.GroupBox32.ResumeLayout(false);
		this.GroupBox33.ResumeLayout(false);
		this.GroupBox34.ResumeLayout(false);
		this.GroupBox34.PerformLayout();
		this.GroupBox35.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox36.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox37.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}
}
