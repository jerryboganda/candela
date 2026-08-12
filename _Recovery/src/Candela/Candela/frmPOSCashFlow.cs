using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPOSCashFlow : Form, IGeneral, IReportsInterface
{
	private enum GridCol
	{
		colSDRID,
		colPrint,
		colShopID,
		colShop,
		colSDRDate,
		colPC5000,
		colPC1000,
		colPC500,
		colPC100,
		colPC50,
		colPC20,
		colPC10,
		colPCOther,
		colPoMSG,
		colTransactionTime,
		colShiftName,
		colPOSName,
		colSubmittedCash,
		colSystemCash,
		colPhysicalCash,
		colCashDifference,
		colClosingBalance
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("txtCashDifference")]
	private TextBox _txtCashDifference;

	[AccessedThroughProperty("chkSystemCash")]
	private CheckBox _chkSystemCash;

	[AccessedThroughProperty("fraSysCash")]
	private GroupBox _fraSysCash;

	[AccessedThroughProperty("txtCash")]
	private TextBox _txtCash;

	[AccessedThroughProperty("txtSystemCash")]
	private TextBox _txtSystemCash;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtClosingBalance")]
	private TextBox _txtClosingBalance;

	[AccessedThroughProperty("txtCashSubmitted")]
	private TextBox _txtCashSubmitted;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("btnShiftSalesReport")]
	private Button _btnShiftSalesReport;

	[AccessedThroughProperty("btnPOSCashFlow")]
	private Button _btnPOSCashFlow;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("TabPgDaySummaryReport")]
	private TabPage _TabPgDaySummaryReport;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtPhysicalCash1000Amount")]
	private TextBox _txtPhysicalCash1000Amount;

	[AccessedThroughProperty("txtPhysicalCash5000")]
	private TextBox _txtPhysicalCash5000;

	[AccessedThroughProperty("txtPhysicalCash1000")]
	private TextBox _txtPhysicalCash1000;

	[AccessedThroughProperty("txtPhysicalCash5000Amount")]
	private TextBox _txtPhysicalCash5000Amount;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtPhysicalCash500Amount")]
	private TextBox _txtPhysicalCash500Amount;

	[AccessedThroughProperty("txtPhysicalCash500")]
	private TextBox _txtPhysicalCash500;

	[AccessedThroughProperty("txtPhysicalCash100Amount")]
	private TextBox _txtPhysicalCash100Amount;

	[AccessedThroughProperty("txtPhysicalCash50Amount")]
	private TextBox _txtPhysicalCash50Amount;

	[AccessedThroughProperty("txtPhysicalCash10Amount")]
	private TextBox _txtPhysicalCash10Amount;

	[AccessedThroughProperty("txtPhysicalCashOtherAmount")]
	private TextBox _txtPhysicalCashOtherAmount;

	[AccessedThroughProperty("txtPhysicalCash")]
	private TextBox _txtPhysicalCash;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtPhysicalCashOthher")]
	private TextBox _txtPhysicalCashOthher;

	[AccessedThroughProperty("txtPhysicalCash50")]
	private TextBox _txtPhysicalCash50;

	[AccessedThroughProperty("txtPhysicalCash10")]
	private TextBox _txtPhysicalCash10;

	[AccessedThroughProperty("txtPhysicalCash100")]
	private TextBox _txtPhysicalCash100;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtMessage")]
	private TextBox _txtMessage;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtSDRDate")]
	private DateTimePicker _dtSDRDate;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("UilstShop")]
	private uiListControl _UilstShop;

	[AccessedThroughProperty("grpBoxDateRange")]
	private GroupBox _grpBoxDateRange;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("TabDaySummaryReport")]
	private TabControl _TabDaySummaryReport;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("chkALL")]
	private CheckBox _chkALL;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtPhysicalAmmount20")]
	private TextBox _txtPhysicalAmmount20;

	[AccessedThroughProperty("txtPhysicalCash20")]
	private TextBox _txtPhysicalCash20;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("btnPOSCashFlow3inch")]
	private Button _btnPOSCashFlow3inch;

	private double dbSystemCash;

	private ModelDailyCashFlow mobjModel;

	private NameValueCollection mobjControlList;

	private bool blnLoad;

	private DateTime oldDateValue;

	private double dblGlobal_FromHOAccount;

	private double dblGlobal_FromBankAccount;

	private double dblGlobal_FromOtherAccount;

	private double dblGlobal_ToHOAccount;

	private double dblGlobal_ToBankAccount;

	private double dblGlobal_ToOtherAccount;

	private bool reportcheck;

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual TextBox txtCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashDifference = value;
		}
	}

	internal virtual CheckBox chkSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSystemCash_CheckedChanged;
			if (_chkSystemCash != null)
			{
				_chkSystemCash.CheckedChanged -= value2;
			}
			_chkSystemCash = value;
			if (_chkSystemCash != null)
			{
				_chkSystemCash.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox fraSysCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _fraSysCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_fraSysCash = value;
		}
	}

	internal virtual TextBox txtCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCash = value;
		}
	}

	internal virtual TextBox txtSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSystemCash = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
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

	internal virtual TextBox txtClosingBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingBalance = value;
		}
	}

	internal virtual TextBox txtCashSubmitted
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashSubmitted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCashSubmitted_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtCashSubmitted != null)
			{
				_txtCashSubmitted.LostFocus -= value2;
				_txtCashSubmitted.KeyPress -= value3;
			}
			_txtCashSubmitted = value;
			if (_txtCashSubmitted != null)
			{
				_txtCashSubmitted.LostFocus += value2;
				_txtCashSubmitted.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual Button btnShiftSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShiftSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnShiftSalesReport != null)
			{
				_btnShiftSalesReport.Click -= value2;
			}
			_btnShiftSalesReport = value;
			if (_btnShiftSalesReport != null)
			{
				_btnShiftSalesReport.Click += value2;
			}
		}
	}

	internal virtual Button btnPOSCashFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOSCashFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnPOSCashFlow != null)
			{
				_btnPOSCashFlow.Click -= value2;
			}
			_btnPOSCashFlow = value;
			if (_btnPOSCashFlow != null)
			{
				_btnPOSCashFlow.Click += value2;
			}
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
			MouseEventHandler value2 = grdAllRecords_MouseDown;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.MouseDown -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.MouseDown += value2;
				_grdAllRecords.SelectionChanged += value3;
			}
		}
	}

	internal virtual TabPage TabPgDaySummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgDaySummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgDaySummaryReport = value;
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

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox txtPhysicalCash1000Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash1000Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash1000Amount = value;
		}
	}

	internal virtual TextBox txtPhysicalCash5000
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash5000;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash5000 != null)
			{
				_txtPhysicalCash5000.LostFocus -= value2;
				_txtPhysicalCash5000.KeyPress -= value3;
			}
			_txtPhysicalCash5000 = value;
			if (_txtPhysicalCash5000 != null)
			{
				_txtPhysicalCash5000.LostFocus += value2;
				_txtPhysicalCash5000.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash1000
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash1000;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash1000 != null)
			{
				_txtPhysicalCash1000.LostFocus -= value2;
				_txtPhysicalCash1000.KeyPress -= value3;
			}
			_txtPhysicalCash1000 = value;
			if (_txtPhysicalCash1000 != null)
			{
				_txtPhysicalCash1000.LostFocus += value2;
				_txtPhysicalCash1000.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash5000Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash5000Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash5000Amount = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtPhysicalCash500Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash500Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash500Amount = value;
		}
	}

	internal virtual TextBox txtPhysicalCash500
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash500;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash500 != null)
			{
				_txtPhysicalCash500.LostFocus -= value2;
				_txtPhysicalCash500.KeyPress -= value3;
			}
			_txtPhysicalCash500 = value;
			if (_txtPhysicalCash500 != null)
			{
				_txtPhysicalCash500.LostFocus += value2;
				_txtPhysicalCash500.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash100Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash100Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash100Amount = value;
		}
	}

	internal virtual TextBox txtPhysicalCash50Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash50Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash50Amount = value;
		}
	}

	internal virtual TextBox txtPhysicalCash10Amount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash10Amount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash10Amount = value;
		}
	}

	internal virtual TextBox txtPhysicalCashOtherAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCashOtherAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCashOtherAmount = value;
		}
	}

	internal virtual TextBox txtPhysicalCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash_TextChanged;
			if (_txtPhysicalCash != null)
			{
				_txtPhysicalCash.TextChanged -= value2;
			}
			_txtPhysicalCash = value;
			if (_txtPhysicalCash != null)
			{
				_txtPhysicalCash.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtPhysicalCashOthher
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCashOthher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCashOthher != null)
			{
				_txtPhysicalCashOthher.LostFocus -= value2;
				_txtPhysicalCashOthher.KeyPress -= value3;
			}
			_txtPhysicalCashOthher = value;
			if (_txtPhysicalCashOthher != null)
			{
				_txtPhysicalCashOthher.LostFocus += value2;
				_txtPhysicalCashOthher.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash50
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash50 != null)
			{
				_txtPhysicalCash50.LostFocus -= value2;
				_txtPhysicalCash50.KeyPress -= value3;
			}
			_txtPhysicalCash50 = value;
			if (_txtPhysicalCash50 != null)
			{
				_txtPhysicalCash50.LostFocus += value2;
				_txtPhysicalCash50.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash10 != null)
			{
				_txtPhysicalCash10.LostFocus -= value2;
				_txtPhysicalCash10.KeyPress -= value3;
			}
			_txtPhysicalCash10 = value;
			if (_txtPhysicalCash10 != null)
			{
				_txtPhysicalCash10.LostFocus += value2;
				_txtPhysicalCash10.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtPhysicalCash100
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash100;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash100 != null)
			{
				_txtPhysicalCash100.LostFocus -= value2;
				_txtPhysicalCash100.KeyPress -= value3;
			}
			_txtPhysicalCash100 = value;
			if (_txtPhysicalCash100 != null)
			{
				_txtPhysicalCash100.LostFocus += value2;
				_txtPhysicalCash100.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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

	internal virtual TextBox txtMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMessage = value;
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

	internal virtual DateTimePicker dtSDRDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSDRDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtSDRDate_Validated;
			if (_dtSDRDate != null)
			{
				_dtSDRDate.Validated -= value2;
			}
			_dtSDRDate = value;
			if (_dtSDRDate != null)
			{
				_dtSDRDate.Validated += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual uiListControl UilstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _UilstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = UilstShop_Click;
			uiListControl.SelectionChange obj = UilstShop_SelectedIndexChaned;
			if (_UilstShop != null)
			{
				_UilstShop.Click -= value2;
				_UilstShop.SelectedIndexChaned -= obj;
			}
			_UilstShop = value;
			if (_UilstShop != null)
			{
				_UilstShop.Click += value2;
				_UilstShop.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual GroupBox grpBoxDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxDateRange = value;
		}
	}

	internal virtual DateTimePicker dtToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtToDate_LostFocus;
			EventHandler value3 = dtToDate_ValueChanged;
			if (_dtToDate != null)
			{
				_dtToDate.ValueChanged -= value2;
				_dtToDate.ValueChanged -= value3;
			}
			_dtToDate = value;
			if (_dtToDate != null)
			{
				_dtToDate.ValueChanged += value2;
				_dtToDate.ValueChanged += value3;
			}
		}
	}

	internal virtual Label lblSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeparator = value;
		}
	}

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtFromDate_LostFocus;
			if (_dtFromDate != null)
			{
				_dtFromDate.ValueChanged -= value2;
			}
			_dtFromDate = value;
			if (_dtFromDate != null)
			{
				_dtFromDate.ValueChanged += value2;
			}
		}
	}

	internal virtual TabControl TabDaySummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDaySummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDaySummaryReport = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnUpdate = value;
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNew_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkALL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkALL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkALL_CheckedChanged;
			if (_chkALL != null)
			{
				_chkALL.CheckedChanged -= value2;
			}
			_chkALL = value;
			if (_chkALL != null)
			{
				_chkALL.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual TextBox txtPhysicalAmmount20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalAmmount20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalAmmount20 = value;
		}
	}

	internal virtual TextBox txtPhysicalCash20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash5000_LostFocus;
			KeyPressEventHandler value3 = txtPhysicalCash10_KeyPress;
			if (_txtPhysicalCash20 != null)
			{
				_txtPhysicalCash20.LostFocus -= value2;
				_txtPhysicalCash20.KeyPress -= value3;
			}
			_txtPhysicalCash20 = value;
			if (_txtPhysicalCash20 != null)
			{
				_txtPhysicalCash20.LostFocus += value2;
				_txtPhysicalCash20.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Button btnPOSCashFlow3inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOSCashFlow3inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPOSCashFlow3inch_Click;
			if (_btnPOSCashFlow3inch != null)
			{
				_btnPOSCashFlow3inch.Click -= value2;
			}
			_btnPOSCashFlow3inch = value;
			if (_btnPOSCashFlow3inch != null)
			{
				_btnPOSCashFlow3inch.Click += value2;
			}
		}
	}

	public frmPOSCashFlow()
	{
		base.FormClosing += frmPOSCashFlow_FormClosing;
		base.KeyDown += frmPOSCashFlow_KeyDown;
		base.Load += frmDailyCashFlow_Load;
		__ENCAddToList(this);
		blnLoad = false;
		oldDateValue = Conversions.ToDate("01/01/1900");
		reportcheck = false;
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
		this.Label24 = new System.Windows.Forms.Label();
		this.txtCashDifference = new System.Windows.Forms.TextBox();
		this.chkSystemCash = new System.Windows.Forms.CheckBox();
		this.fraSysCash = new System.Windows.Forms.GroupBox();
		this.txtCash = new System.Windows.Forms.TextBox();
		this.txtSystemCash = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtClosingBalance = new System.Windows.Forms.TextBox();
		this.txtCashSubmitted = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.btnShiftSalesReport = new System.Windows.Forms.Button();
		this.btnPOSCashFlow = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPgDaySummaryReport = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnPOSCashFlow3inch = new System.Windows.Forms.Button();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtPhysicalAmmount20 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash20 = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtPhysicalCash1000Amount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash5000 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash1000 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash5000Amount = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtPhysicalCash500Amount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash500 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash100Amount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash50Amount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash10Amount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCashOtherAmount = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtPhysicalCashOthher = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash50 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash10 = new System.Windows.Forms.TextBox();
		this.txtPhysicalCash100 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtMessage = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtSDRDate = new System.Windows.Forms.DateTimePicker();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.UilstShop = new Candela.uiListControl();
		this.grpBoxDateRange = new System.Windows.Forms.GroupBox();
		this.chkALL = new System.Windows.Forms.CheckBox();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabDaySummaryReport = new System.Windows.Forms.TabControl();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.fraSysCash.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgDaySummaryReport.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.grpBoxDateRange.SuspendLayout();
		this.TabDaySummaryReport.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label24;
		System.Drawing.Point location = new System.Drawing.Point(198, 17);
		label.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label2 = this.Label24;
		System.Drawing.Size size = new System.Drawing.Size(60, 13);
		label2.Size = size;
		this.Label24.TabIndex = 59;
		this.Label24.Text = "Cash Diff";
		this.txtCashDifference.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox = this.txtCashDifference;
		location = new System.Drawing.Point(188, 36);
		textBox.Location = location;
		this.txtCashDifference.MaxLength = 50;
		this.txtCashDifference.Name = "txtCashDifference";
		this.txtCashDifference.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtCashDifference;
		size = new System.Drawing.Size(81, 21);
		textBox2.Size = size;
		this.txtCashDifference.TabIndex = 2;
		this.txtCashDifference.Tag = "";
		this.txtCashDifference.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkSystemCash.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSystemCash;
		location = new System.Drawing.Point(287, 104);
		checkBox.Location = location;
		this.chkSystemCash.Name = "chkSystemCash";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSystemCash;
		size = new System.Drawing.Size(137, 17);
		checkBox2.Size = size;
		this.chkSystemCash.TabIndex = 2;
		this.chkSystemCash.Text = "Show System Cash";
		this.chkSystemCash.UseVisualStyleBackColor = true;
		this.fraSysCash.Controls.Add(this.Label24);
		this.fraSysCash.Controls.Add(this.txtCashDifference);
		this.fraSysCash.Controls.Add(this.txtCash);
		this.fraSysCash.Controls.Add(this.txtSystemCash);
		this.fraSysCash.Controls.Add(this.Label22);
		this.fraSysCash.Controls.Add(this.Label23);
		System.Windows.Forms.GroupBox groupBox = this.fraSysCash;
		location = new System.Drawing.Point(279, 190);
		groupBox.Location = location;
		this.fraSysCash.Name = "fraSysCash";
		System.Windows.Forms.GroupBox groupBox2 = this.fraSysCash;
		size = new System.Drawing.Size(275, 69);
		groupBox2.Size = size;
		this.fraSysCash.TabIndex = 4;
		this.fraSysCash.TabStop = false;
		this.txtCash.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox3 = this.txtCash;
		location = new System.Drawing.Point(98, 36);
		textBox3.Location = location;
		this.txtCash.MaxLength = 50;
		this.txtCash.Name = "txtCash";
		this.txtCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCash;
		size = new System.Drawing.Size(81, 21);
		textBox4.Size = size;
		this.txtCash.TabIndex = 1;
		this.txtCash.Tag = "";
		this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtSystemCash.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox5 = this.txtSystemCash;
		location = new System.Drawing.Point(8, 36);
		textBox5.Location = location;
		this.txtSystemCash.MaxLength = 50;
		this.txtSystemCash.Name = "txtSystemCash";
		this.txtSystemCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtSystemCash;
		size = new System.Drawing.Size(81, 21);
		textBox6.Size = size;
		this.txtSystemCash.TabIndex = 0;
		this.txtSystemCash.Tag = "";
		this.txtSystemCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label22;
		location = new System.Drawing.Point(95, 17);
		label3.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label4 = this.Label22;
		size = new System.Drawing.Size(86, 13);
		label4.Size = size;
		this.Label22.TabIndex = 19;
		this.Label22.Text = "Physical Cash";
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label23;
		location = new System.Drawing.Point(7, 17);
		label5.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label6 = this.Label23;
		size = new System.Drawing.Size(83, 13);
		label6.Size = size;
		this.Label23.TabIndex = 18;
		this.Label23.Text = "System Cash";
		this.GroupBox5.Controls.Add(this.txtClosingBalance);
		this.GroupBox5.Controls.Add(this.txtCashSubmitted);
		this.GroupBox5.Controls.Add(this.Label21);
		this.GroupBox5.Controls.Add(this.Label16);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(279, 119);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(275, 65);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.txtClosingBalance.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox7 = this.txtClosingBalance;
		location = new System.Drawing.Point(145, 36);
		textBox7.Location = location;
		this.txtClosingBalance.MaxLength = 50;
		this.txtClosingBalance.Name = "txtClosingBalance";
		this.txtClosingBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtClosingBalance;
		size = new System.Drawing.Size(117, 21);
		textBox8.Size = size;
		this.txtClosingBalance.TabIndex = 1;
		this.txtClosingBalance.Tag = "";
		this.txtClosingBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox9 = this.txtCashSubmitted;
		location = new System.Drawing.Point(11, 36);
		textBox9.Location = location;
		this.txtCashSubmitted.MaxLength = 50;
		this.txtCashSubmitted.Name = "txtCashSubmitted";
		System.Windows.Forms.TextBox textBox10 = this.txtCashSubmitted;
		size = new System.Drawing.Size(117, 21);
		textBox10.Size = size;
		this.txtCashSubmitted.TabIndex = 0;
		this.txtCashSubmitted.Tag = "";
		this.txtCashSubmitted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label21;
		location = new System.Drawing.Point(166, 17);
		label7.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label8 = this.Label21;
		size = new System.Drawing.Size(75, 13);
		label8.Size = size;
		this.Label21.TabIndex = 19;
		this.Label21.Text = "Closing Bal.";
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label16;
		location = new System.Drawing.Point(46, 17);
		label9.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label10 = this.Label16;
		size = new System.Drawing.Size(98, 13);
		label10.Size = size;
		this.Label16.TabIndex = 18;
		this.Label16.Text = "Cash Submitted";
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label20;
		location = new System.Drawing.Point(141, 184);
		label11.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label12 = this.Label20;
		size = new System.Drawing.Size(32, 13);
		label12.Size = size;
		this.Label20.TabIndex = 55;
		this.Label20.Text = "* = ";
		this.btnShiftSalesReport.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnShiftSalesReport;
		location = new System.Drawing.Point(703, 190);
		button.Location = location;
		this.btnShiftSalesReport.Name = "btnShiftSalesReport";
		System.Windows.Forms.Button button2 = this.btnShiftSalesReport;
		size = new System.Drawing.Size(143, 23);
		button2.Size = size;
		this.btnShiftSalesReport.TabIndex = 2;
		this.btnShiftSalesReport.Text = "Shift Sales Report";
		this.btnShiftSalesReport.UseVisualStyleBackColor = true;
		this.btnPOSCashFlow.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnPOSCashFlow;
		location = new System.Drawing.Point(852, 190);
		button3.Location = location;
		this.btnPOSCashFlow.Name = "btnPOSCashFlow";
		System.Windows.Forms.Button button4 = this.btnPOSCashFlow;
		size = new System.Drawing.Size(137, 23);
		button4.Size = size;
		this.btnPOSCashFlow.TabIndex = 3;
		this.btnPOSCashFlow.Text = "POS Cash Flow Report";
		this.btnPOSCashFlow.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 143);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox2);
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDaySummaryReport = this.TabPgDaySummaryReport;
		location = new System.Drawing.Point(4, 22);
		tabPgDaySummaryReport.Location = location;
		System.Windows.Forms.TabPage tabPgDaySummaryReport2 = this.TabPgDaySummaryReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgDaySummaryReport2.Margin = margin;
		this.TabPgDaySummaryReport.Name = "TabPgDaySummaryReport";
		System.Windows.Forms.TabPage tabPgDaySummaryReport3 = this.TabPgDaySummaryReport;
		size = new System.Drawing.Size(1020, 524);
		tabPgDaySummaryReport3.Size = size;
		this.TabPgDaySummaryReport.TabIndex = 0;
		this.TabPgDaySummaryReport.Text = "POS Cash Flow";
		this.TabPgDaySummaryReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnPOSCashFlow3inch);
		this.GroupBox2.Controls.Add(this.btnShiftSalesReport);
		this.GroupBox2.Controls.Add(this.btnPOSCashFlow);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(9, 293);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(996, 223);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.btnPOSCashFlow3inch.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnPOSCashFlow3inch;
		location = new System.Drawing.Point(498, 190);
		button5.Location = location;
		this.btnPOSCashFlow3inch.Name = "btnPOSCashFlow3inch";
		System.Windows.Forms.Button button6 = this.btnPOSCashFlow3inch;
		size = new System.Drawing.Size(199, 23);
		button6.Size = size;
		this.btnPOSCashFlow3inch.TabIndex = 4;
		this.btnPOSCashFlow3inch.Text = "POS Cash Flow Report(3 inch)";
		this.btnPOSCashFlow3inch.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(996, 285);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.chkSystemCash);
		this.GroupBox3.Controls.Add(this.fraSysCash);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.txtMessage);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.dtSDRDate);
		this.GroupBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(421, 12);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(566, 267);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.txtPhysicalAmmount20);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash20);
		this.GroupBox4.Controls.Add(this.Label18);
		this.GroupBox4.Controls.Add(this.Label20);
		this.GroupBox4.Controls.Add(this.Label19);
		this.GroupBox4.Controls.Add(this.Label17);
		this.GroupBox4.Controls.Add(this.Label15);
		this.GroupBox4.Controls.Add(this.Label14);
		this.GroupBox4.Controls.Add(this.Label13);
		this.GroupBox4.Controls.Add(this.Label12);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash1000Amount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash5000);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash1000);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash5000Amount);
		this.GroupBox4.Controls.Add(this.Label11);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash500Amount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash500);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash100Amount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash50Amount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash10Amount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCashOtherAmount);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.txtPhysicalCashOthher);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash50);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash10);
		this.GroupBox4.Controls.Add(this.txtPhysicalCash100);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(6, 20);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(267, 239);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Physical Cash";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(141, 135);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(32, 13);
		label14.Size = size;
		this.Label6.TabIndex = 59;
		this.Label6.Text = "* = ";
		this.txtPhysicalAmmount20.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox11 = this.txtPhysicalAmmount20;
		location = new System.Drawing.Point(178, 135);
		textBox11.Location = location;
		this.txtPhysicalAmmount20.MaxLength = 50;
		this.txtPhysicalAmmount20.Name = "txtPhysicalAmmount20";
		this.txtPhysicalAmmount20.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtPhysicalAmmount20;
		size = new System.Drawing.Size(82, 21);
		textBox12.Size = size;
		this.txtPhysicalAmmount20.TabIndex = 58;
		this.txtPhysicalAmmount20.Tag = "ReadOnly";
		this.txtPhysicalAmmount20.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox13 = this.txtPhysicalCash20;
		location = new System.Drawing.Point(64, 135);
		textBox13.Location = location;
		this.txtPhysicalCash20.MaxLength = 50;
		this.txtPhysicalCash20.Name = "txtPhysicalCash20";
		System.Windows.Forms.TextBox textBox14 = this.txtPhysicalCash20;
		size = new System.Drawing.Size(70, 21);
		textBox14.Size = size;
		this.txtPhysicalCash20.TabIndex = 5;
		this.txtPhysicalCash20.Tag = "";
		this.txtPhysicalCash20.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label18;
		location = new System.Drawing.Point(9, 138);
		label15.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label16 = this.Label18;
		size = new System.Drawing.Size(23, 13);
		label16.Size = size;
		this.Label18.TabIndex = 57;
		this.Label18.Text = "20";
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label19;
		location = new System.Drawing.Point(141, 159);
		label17.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label18 = this.Label19;
		size = new System.Drawing.Size(32, 13);
		label18.Size = size;
		this.Label19.TabIndex = 54;
		this.Label19.Text = "* = ";
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label17;
		location = new System.Drawing.Point(141, 114);
		label19.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label20 = this.Label17;
		size = new System.Drawing.Size(32, 13);
		label20.Size = size;
		this.Label17.TabIndex = 52;
		this.Label17.Text = "* = ";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label15;
		location = new System.Drawing.Point(141, 90);
		label21.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label22 = this.Label15;
		size = new System.Drawing.Size(32, 13);
		label22.Size = size;
		this.Label15.TabIndex = 50;
		this.Label15.Text = "* = ";
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label14;
		location = new System.Drawing.Point(141, 66);
		label23.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label24 = this.Label14;
		size = new System.Drawing.Size(32, 13);
		label24.Size = size;
		this.Label14.TabIndex = 49;
		this.Label14.Text = "* = ";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(141, 42);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(32, 13);
		label26.Size = size;
		this.Label13.TabIndex = 48;
		this.Label13.Text = "* = ";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label12;
		location = new System.Drawing.Point(141, 18);
		label27.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label28 = this.Label12;
		size = new System.Drawing.Size(32, 13);
		label28.Size = size;
		this.Label12.TabIndex = 47;
		this.Label12.Text = "* = ";
		this.txtPhysicalCash1000Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox15 = this.txtPhysicalCash1000Amount;
		location = new System.Drawing.Point(178, 38);
		textBox15.Location = location;
		this.txtPhysicalCash1000Amount.MaxLength = 50;
		this.txtPhysicalCash1000Amount.Name = "txtPhysicalCash1000Amount";
		this.txtPhysicalCash1000Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtPhysicalCash1000Amount;
		size = new System.Drawing.Size(82, 21);
		textBox16.Size = size;
		this.txtPhysicalCash1000Amount.TabIndex = 46;
		this.txtPhysicalCash1000Amount.Tag = "ReadOnly";
		this.txtPhysicalCash1000Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtPhysicalCash5000;
		location = new System.Drawing.Point(64, 14);
		textBox17.Location = location;
		this.txtPhysicalCash5000.MaxLength = 50;
		this.txtPhysicalCash5000.Name = "txtPhysicalCash5000";
		System.Windows.Forms.TextBox textBox18 = this.txtPhysicalCash5000;
		size = new System.Drawing.Size(70, 21);
		textBox18.Size = size;
		this.txtPhysicalCash5000.TabIndex = 0;
		this.txtPhysicalCash5000.Tag = "";
		this.txtPhysicalCash5000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtPhysicalCash1000;
		location = new System.Drawing.Point(64, 38);
		textBox19.Location = location;
		this.txtPhysicalCash1000.MaxLength = 50;
		this.txtPhysicalCash1000.Name = "txtPhysicalCash1000";
		System.Windows.Forms.TextBox textBox20 = this.txtPhysicalCash1000;
		size = new System.Drawing.Size(70, 21);
		textBox20.Size = size;
		this.txtPhysicalCash1000.TabIndex = 1;
		this.txtPhysicalCash1000.Tag = "";
		this.txtPhysicalCash1000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCash5000Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox21 = this.txtPhysicalCash5000Amount;
		location = new System.Drawing.Point(178, 14);
		textBox21.Location = location;
		this.txtPhysicalCash5000Amount.MaxLength = 50;
		this.txtPhysicalCash5000Amount.Name = "txtPhysicalCash5000Amount";
		this.txtPhysicalCash5000Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtPhysicalCash5000Amount;
		size = new System.Drawing.Size(82, 21);
		textBox22.Size = size;
		this.txtPhysicalCash5000Amount.TabIndex = 43;
		this.txtPhysicalCash5000Amount.Tag = "ReadOnly";
		this.txtPhysicalCash5000Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label11;
		location = new System.Drawing.Point(8, 14);
		label29.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label30 = this.Label11;
		size = new System.Drawing.Size(39, 13);
		label30.Size = size;
		this.Label11.TabIndex = 42;
		this.Label11.Text = "5000";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label8;
		location = new System.Drawing.Point(8, 38);
		label31.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label32 = this.Label8;
		size = new System.Drawing.Size(39, 13);
		label32.Size = size;
		this.Label8.TabIndex = 41;
		this.Label8.Text = "1000";
		this.txtPhysicalCash500Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox23 = this.txtPhysicalCash500Amount;
		location = new System.Drawing.Point(178, 62);
		textBox23.Location = location;
		this.txtPhysicalCash500Amount.MaxLength = 50;
		this.txtPhysicalCash500Amount.Name = "txtPhysicalCash500Amount";
		this.txtPhysicalCash500Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtPhysicalCash500Amount;
		size = new System.Drawing.Size(82, 21);
		textBox24.Size = size;
		this.txtPhysicalCash500Amount.TabIndex = 40;
		this.txtPhysicalCash500Amount.Tag = "ReadOnly";
		this.txtPhysicalCash500Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox25 = this.txtPhysicalCash500;
		location = new System.Drawing.Point(64, 62);
		textBox25.Location = location;
		this.txtPhysicalCash500.MaxLength = 50;
		this.txtPhysicalCash500.Name = "txtPhysicalCash500";
		System.Windows.Forms.TextBox textBox26 = this.txtPhysicalCash500;
		size = new System.Drawing.Size(70, 21);
		textBox26.Size = size;
		this.txtPhysicalCash500.TabIndex = 2;
		this.txtPhysicalCash500.Tag = "";
		this.txtPhysicalCash500.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCash100Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox27 = this.txtPhysicalCash100Amount;
		location = new System.Drawing.Point(178, 86);
		textBox27.Location = location;
		this.txtPhysicalCash100Amount.MaxLength = 50;
		this.txtPhysicalCash100Amount.Name = "txtPhysicalCash100Amount";
		this.txtPhysicalCash100Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.txtPhysicalCash100Amount;
		size = new System.Drawing.Size(82, 21);
		textBox28.Size = size;
		this.txtPhysicalCash100Amount.TabIndex = 38;
		this.txtPhysicalCash100Amount.Tag = "ReadOnly";
		this.txtPhysicalCash100Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCash50Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox29 = this.txtPhysicalCash50Amount;
		location = new System.Drawing.Point(178, 110);
		textBox29.Location = location;
		this.txtPhysicalCash50Amount.MaxLength = 50;
		this.txtPhysicalCash50Amount.Name = "txtPhysicalCash50Amount";
		this.txtPhysicalCash50Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.txtPhysicalCash50Amount;
		size = new System.Drawing.Size(82, 21);
		textBox30.Size = size;
		this.txtPhysicalCash50Amount.TabIndex = 37;
		this.txtPhysicalCash50Amount.Tag = "ReadOnly";
		this.txtPhysicalCash50Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCash10Amount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox31 = this.txtPhysicalCash10Amount;
		location = new System.Drawing.Point(178, 159);
		textBox31.Location = location;
		this.txtPhysicalCash10Amount.MaxLength = 50;
		this.txtPhysicalCash10Amount.Name = "txtPhysicalCash10Amount";
		this.txtPhysicalCash10Amount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox32 = this.txtPhysicalCash10Amount;
		size = new System.Drawing.Size(82, 21);
		textBox32.Size = size;
		this.txtPhysicalCash10Amount.TabIndex = 36;
		this.txtPhysicalCash10Amount.Tag = "ReadOnly";
		this.txtPhysicalCash10Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCashOtherAmount.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox33 = this.txtPhysicalCashOtherAmount;
		location = new System.Drawing.Point(178, 184);
		textBox33.Location = location;
		this.txtPhysicalCashOtherAmount.MaxLength = 50;
		this.txtPhysicalCashOtherAmount.Name = "txtPhysicalCashOtherAmount";
		this.txtPhysicalCashOtherAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox34 = this.txtPhysicalCashOtherAmount;
		size = new System.Drawing.Size(82, 21);
		textBox34.Size = size;
		this.txtPhysicalCashOtherAmount.TabIndex = 35;
		this.txtPhysicalCashOtherAmount.Tag = "ReadOnly";
		this.txtPhysicalCashOtherAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPhysicalCash.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox35 = this.txtPhysicalCash;
		location = new System.Drawing.Point(178, 210);
		textBox35.Location = location;
		this.txtPhysicalCash.MaxLength = 50;
		this.txtPhysicalCash.Name = "txtPhysicalCash";
		this.txtPhysicalCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox36 = this.txtPhysicalCash;
		size = new System.Drawing.Size(82, 21);
		textBox36.Size = size;
		this.txtPhysicalCash.TabIndex = 7;
		this.txtPhysicalCash.Tag = "ReadOnly";
		this.txtPhysicalCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label10;
		location = new System.Drawing.Point(8, 210);
		label33.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label34 = this.Label10;
		size = new System.Drawing.Size(96, 13);
		label34.Size = size;
		this.Label10.TabIndex = 33;
		this.Label10.Text = "Physcial Cash";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label9;
		location = new System.Drawing.Point(6, 184);
		label35.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label36 = this.Label9;
		size = new System.Drawing.Size(43, 13);
		label36.Size = size;
		this.Label9.TabIndex = 6;
		this.Label9.Text = "Other";
		System.Windows.Forms.TextBox textBox37 = this.txtPhysicalCashOthher;
		location = new System.Drawing.Point(64, 184);
		textBox37.Location = location;
		this.txtPhysicalCashOthher.MaxLength = 50;
		this.txtPhysicalCashOthher.Name = "txtPhysicalCashOthher";
		System.Windows.Forms.TextBox textBox38 = this.txtPhysicalCashOthher;
		size = new System.Drawing.Size(70, 21);
		textBox38.Size = size;
		this.txtPhysicalCashOthher.TabIndex = 7;
		this.txtPhysicalCashOthher.Tag = "";
		this.txtPhysicalCashOthher.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox39 = this.txtPhysicalCash50;
		location = new System.Drawing.Point(64, 110);
		textBox39.Location = location;
		this.txtPhysicalCash50.MaxLength = 50;
		this.txtPhysicalCash50.Name = "txtPhysicalCash50";
		System.Windows.Forms.TextBox textBox40 = this.txtPhysicalCash50;
		size = new System.Drawing.Size(70, 21);
		textBox40.Size = size;
		this.txtPhysicalCash50.TabIndex = 4;
		this.txtPhysicalCash50.Tag = "";
		this.txtPhysicalCash50.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox41 = this.txtPhysicalCash10;
		location = new System.Drawing.Point(64, 159);
		textBox41.Location = location;
		this.txtPhysicalCash10.MaxLength = 50;
		this.txtPhysicalCash10.Name = "txtPhysicalCash10";
		System.Windows.Forms.TextBox textBox42 = this.txtPhysicalCash10;
		size = new System.Drawing.Size(70, 21);
		textBox42.Size = size;
		this.txtPhysicalCash10.TabIndex = 6;
		this.txtPhysicalCash10.Tag = "";
		this.txtPhysicalCash10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox43 = this.txtPhysicalCash100;
		location = new System.Drawing.Point(64, 86);
		textBox43.Location = location;
		this.txtPhysicalCash100.MaxLength = 50;
		this.txtPhysicalCash100.Name = "txtPhysicalCash100";
		System.Windows.Forms.TextBox textBox44 = this.txtPhysicalCash100;
		size = new System.Drawing.Size(70, 21);
		textBox44.Size = size;
		this.txtPhysicalCash100.TabIndex = 3;
		this.txtPhysicalCash100.Tag = "";
		this.txtPhysicalCash100.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label7;
		location = new System.Drawing.Point(9, 161);
		label37.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label38 = this.Label7;
		size = new System.Drawing.Size(23, 13);
		label38.Size = size;
		this.Label7.TabIndex = 22;
		this.Label7.Text = "10";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label5;
		location = new System.Drawing.Point(8, 110);
		label39.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label40 = this.Label5;
		size = new System.Drawing.Size(23, 13);
		label40.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "50";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label4;
		location = new System.Drawing.Point(8, 62);
		label41.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label42 = this.Label4;
		size = new System.Drawing.Size(31, 13);
		label42.Size = size;
		this.Label4.TabIndex = 19;
		this.Label4.Text = "500";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label3;
		location = new System.Drawing.Point(8, 86);
		label43.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label44 = this.Label3;
		size = new System.Drawing.Size(31, 13);
		label44.Size = size;
		this.Label3.TabIndex = 18;
		this.Label3.Text = "100";
		System.Windows.Forms.TextBox textBox45 = this.txtMessage;
		location = new System.Drawing.Point(342, 47);
		textBox45.Location = location;
		this.txtMessage.MaxLength = 50;
		this.txtMessage.Multiline = true;
		this.txtMessage.Name = "txtMessage";
		System.Windows.Forms.TextBox textBox46 = this.txtMessage;
		size = new System.Drawing.Size(208, 51);
		textBox46.Size = size;
		this.txtMessage.TabIndex = 1;
		this.txtMessage.Tag = "";
		this.txtMessage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label2;
		location = new System.Drawing.Point(279, 47);
		label45.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label46 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label46.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Message";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label1;
		location = new System.Drawing.Point(285, 20);
		label47.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label48 = this.Label1;
		size = new System.Drawing.Size(37, 13);
		label48.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "Date";
		this.dtSDRDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtSDRDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtSDRDate;
		location = new System.Drawing.Point(342, 20);
		dateTimePicker.Location = location;
		this.dtSDRDate.Name = "dtSDRDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtSDRDate;
		size = new System.Drawing.Size(208, 21);
		dateTimePicker2.Size = size;
		this.dtSDRDate.TabIndex = 0;
		this.grpBoxSearchCriteria.Controls.Add(this.UilstShop);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxDateRange);
		this.grpBoxSearchCriteria.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox13 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 12);
		groupBox13.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox14 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(409, 267);
		groupBox14.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 0;
		this.grpBoxSearchCriteria.TabStop = false;
		this.grpBoxSearchCriteria.Text = "Search Criteria";
		this.UilstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UilstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UilstShop.BackColor = System.Drawing.Color.Transparent;
		this.UilstShop.disableWhenChecked = false;
		this.UilstShop.HeadingLabelName = null;
		this.UilstShop.HeadingText = "Shop Info";
		Candela.uiListControl uilstShop = this.UilstShop;
		location = new System.Drawing.Point(12, 20);
		uilstShop.Location = location;
		this.UilstShop.Name = "UilstShop";
		this.UilstShop.ShopOwnerID = null;
		this.UilstShop.ShowAddNewButton = false;
		this.UilstShop.ShowInverse = false;
		this.UilstShop.ShowMagnifierButton = false;
		this.UilstShop.ShowNoCheck = false;
		this.UilstShop.ShowResetAllButton = false;
		this.UilstShop.ShowSelectall = false;
		Candela.uiListControl uilstShop2 = this.UilstShop;
		size = new System.Drawing.Size(367, 160);
		uilstShop2.Size = size;
		this.UilstShop.TabIndex = 0;
		this.UilstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpBoxDateRange.Controls.Add(this.chkALL);
		this.grpBoxDateRange.Controls.Add(this.dtToDate);
		this.grpBoxDateRange.Controls.Add(this.lblSeparator);
		this.grpBoxDateRange.Controls.Add(this.dtFromDate);
		System.Windows.Forms.GroupBox groupBox15 = this.grpBoxDateRange;
		location = new System.Drawing.Point(12, 186);
		groupBox15.Location = location;
		this.grpBoxDateRange.Name = "grpBoxDateRange";
		System.Windows.Forms.GroupBox groupBox16 = this.grpBoxDateRange;
		size = new System.Drawing.Size(391, 53);
		groupBox16.Size = size;
		this.grpBoxDateRange.TabIndex = 1;
		this.grpBoxDateRange.TabStop = false;
		this.grpBoxDateRange.Text = "Date Range";
		this.chkALL.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkALL;
		location = new System.Drawing.Point(279, 24);
		checkBox3.Location = location;
		this.chkALL.Name = "chkALL";
		System.Windows.Forms.CheckBox checkBox4 = this.chkALL;
		size = new System.Drawing.Size(46, 17);
		checkBox4.Size = size;
		this.chkALL.TabIndex = 2;
		this.chkALL.Text = "ALL";
		this.chkALL.UseVisualStyleBackColor = true;
		this.dtToDate.CustomFormat = "dd-MMM-yyyy";
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtToDate;
		location = new System.Drawing.Point(155, 20);
		dateTimePicker3.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtToDate;
		size = new System.Drawing.Size(116, 21);
		dateTimePicker4.Size = size;
		this.dtToDate.TabIndex = 1;
		this.lblSeparator.AutoSize = true;
		System.Windows.Forms.Label label49 = this.lblSeparator;
		location = new System.Drawing.Point(137, 24);
		label49.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label50 = this.lblSeparator;
		size = new System.Drawing.Size(12, 13);
		label50.Size = size;
		this.lblSeparator.TabIndex = 2;
		this.lblSeparator.Text = "-";
		this.dtFromDate.CustomFormat = "dd-MMM-yyyy";
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtFromDate;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker5.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtFromDate;
		size = new System.Drawing.Size(116, 21);
		dateTimePicker6.Size = size;
		this.dtFromDate.TabIndex = 0;
		this.TabDaySummaryReport.Controls.Add(this.TabPgDaySummaryReport);
		System.Windows.Forms.TabControl tabDaySummaryReport = this.TabDaySummaryReport;
		location = new System.Drawing.Point(0, 3);
		tabDaySummaryReport.Location = location;
		System.Windows.Forms.TabControl tabDaySummaryReport2 = this.TabDaySummaryReport;
		margin = new System.Windows.Forms.Padding(0);
		tabDaySummaryReport2.Margin = margin;
		this.TabDaySummaryReport.Name = "TabDaySummaryReport";
		System.Windows.Forms.TabControl tabDaySummaryReport3 = this.TabDaySummaryReport;
		location = new System.Drawing.Point(0, 0);
		tabDaySummaryReport3.Padding = location;
		this.TabDaySummaryReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDaySummaryReport4 = this.TabDaySummaryReport;
		size = new System.Drawing.Size(1028, 550);
		tabDaySummaryReport4.Size = size;
		this.TabDaySummaryReport.TabIndex = 0;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 19;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 734);
		this.ClientSize = size;
		this.Controls.Add(this.TabDaySummaryReport);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmPOSCashFlow";
		this.Text = "POS Cash Flow Management";
		this.fraSysCash.ResumeLayout(false);
		this.fraSysCash.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgDaySummaryReport.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxDateRange.ResumeLayout(false);
		this.grpBoxDateRange.PerformLayout();
		this.TabDaySummaryReport.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[1].Visible = false;
		grdAllRecords.RootTable.Columns[2].Visible = false;
		grdAllRecords.RootTable.Columns[0].Caption = "SDR ID";
		grdAllRecords.RootTable.Columns[1].Caption = "Print";
		grdAllRecords.RootTable.Columns[2].Caption = "Shop ID";
		grdAllRecords.RootTable.Columns[3].Caption = "Shop Code";
		grdAllRecords.RootTable.Columns[4].Caption = "Date";
		grdAllRecords.RootTable.Columns[5].Caption = "PC-5000";
		grdAllRecords.RootTable.Columns[6].Caption = "PC-1000";
		grdAllRecords.RootTable.Columns[7].Caption = "PC-500";
		grdAllRecords.RootTable.Columns[8].Caption = "PC-100";
		grdAllRecords.RootTable.Columns[9].Caption = "PC-50";
		grdAllRecords.RootTable.Columns[11].Caption = "PC-10";
		grdAllRecords.RootTable.Columns[10].Caption = "PC-20";
		grdAllRecords.RootTable.Columns[12].Caption = "PC-Other";
		grdAllRecords.RootTable.Columns[13].Caption = "Message";
		grdAllRecords.RootTable.Columns[14].Caption = "Transaction Time";
		grdAllRecords.RootTable.Columns[15].Caption = "Shift Name";
		grdAllRecords.RootTable.Columns[16].Caption = "POS Name";
		grdAllRecords.RootTable.Columns[17].Caption = "Submitted Cash";
		grdAllRecords.RootTable.Columns[18].Caption = "System Cash";
		grdAllRecords.RootTable.Columns[19].Caption = "Physical Cash";
		grdAllRecords.RootTable.Columns[20].Caption = "Cash Difference";
		grdAllRecords.RootTable.Columns[21].Caption = "Closing Balance";
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[1].FormatString = "";
		grdAllRecords.RootTable.Columns[2].FormatString = "";
		grdAllRecords.RootTable.Columns[3].FormatString = "";
		grdAllRecords.RootTable.Columns[4].FormatString = "";
		grdAllRecords.RootTable.Columns[5].FormatString = "";
		grdAllRecords.RootTable.Columns[6].FormatString = "";
		grdAllRecords.RootTable.Columns[7].FormatString = "";
		grdAllRecords.RootTable.Columns[8].FormatString = "";
		grdAllRecords.RootTable.Columns[9].FormatString = "";
		grdAllRecords.RootTable.Columns[10].FormatString = "";
		grdAllRecords.RootTable.Columns[11].FormatString = "";
		grdAllRecords.RootTable.Columns[10].FormatString = "";
		grdAllRecords.RootTable.Columns[12].FormatString = "";
		grdAllRecords.RootTable.Columns[13].FormatString = "";
		grdAllRecords.RootTable.Columns[14].FormatString = "";
		grdAllRecords.RootTable.Columns[15].FormatString = "";
		grdAllRecords.RootTable.Columns[16].FormatString = "";
		grdAllRecords.RootTable.Columns[17].FormatString = "";
		grdAllRecords.RootTable.Columns[18].FormatString = "";
		grdAllRecords.RootTable.Columns[19].FormatString = "";
		grdAllRecords.RootTable.Columns[20].FormatString = "";
		grdAllRecords.RootTable.Columns[21].FormatString = "";
		grdAllRecords.RootTable.Columns[5].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[6].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[7].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[8].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[9].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[10].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[11].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[10].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[12].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[17].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[18].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[19].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[20].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[21].TotalFormatString = "n";
		grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
		grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					return;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.ShopInfo.shopGroup.ShopGroupID == 1 && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if ((mobjControlList["chkSystemCash"] != null) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				chkSystemCash.Visible = true;
				chkSystemCash.Checked = false;
				fraSysCash.Visible = false;
			}
			else
			{
				chkSystemCash.Visible = false;
				chkSystemCash.Checked = false;
				fraSysCash.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		mobjModel = new ModelDailyCashFlow();
		mobjModel.Shop.ShopID = checked((int)Math.Round(Conversion.Val(grdAllRecords.GetRow().Cells[2].Text.ToString())));
		mobjModel.POSCode = grdAllRecords.GetRow().Cells[16].Text.ToString();
		mobjModel.SDRID = grdAllRecords.GetRow().Cells[0].Text.ToString();
		mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		pOSCashFlowManagementDAL.DeleteData(mobjModel);
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			string text = "";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				UilstShop.ListItem.DataSource = null;
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				UilstShop.ListItem.DataSource = dataTable;
				UilstShop.ListItem.SelectedIndex = 0;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				UilstShop.ListItem.DataSource = dataTable;
				UilstShop.ListItem.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public DateTime GetShopLastClosing(int ShopID)
	{
		DALReports dALReports = new DALReports();
		DateTime result = default(DateTime);
		try
		{
			string strSql = " Select max(Dated) as closing_date from tblDefShopOpenBalance  Where shop_id ='" + Conversions.ToString(ShopID) + "'";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
					return result;
				}
				result = Conversions.ToDate(dataRow[0]);
				return result;
			}
			result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = true;
		if ((!Information.IsDate(dtSDRDate.Value.Date) && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSDRDateValidation"));
			dtSDRDate.Focus();
			result = false;
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UilstShop.SelectedIDs, "", TextCompare: false) == 0 && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
			UilstShop.Focus();
			result = false;
		}
		else if ((funIsAlreadyExists() && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSDRExisitsValidatin"));
			dtSDRDate.Focus();
			result = false;
		}
		else if (Conversion.Val(txtPhysicalCash.Text) < Conversion.Val(txtCashSubmitted.Text))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPhysicalCash"));
			txtCashSubmitted.SelectAll();
			txtCashSubmitted.Focus();
			result = false;
		}
		else if (Mode == global::Utility.Utility.EnumDataMode.Edit)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[16].Text.ToString(), ModUtlVariables.gObjUserInfo.POSCode, TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCantDeleteOtherPOS"));
				result = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss AMPM"), Strings.Format(GetShopLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)), "yyyy-MM-dd hh:mm:ss AMPM"), TextCompare: false) <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUpDelNotAllowed"));
				result = false;
			}
			else
			{
				POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
				string left = Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt");
				int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
				string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
				object TransactionObject = null;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, Strings.Format(Conversions.ToDate(pOSCashFlowManagementDAL.funGetMaxPOSDate(shopID, pOSCode, ref TransactionObject)), "yyyy-MM-dd hh:mm:ss tt"), TextCompare: false) < 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShiftCantDelete"));
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[16].Text.ToString(), ModUtlVariables.gObjUserInfo.POSCode, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCantDeleteOtherPOS"));
					result = false;
				}
			}
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			mobjModel = new ModelDailyCashFlow();
			mobjModel.Shop.ShopID = Conversions.ToInteger(UilstShop.SelectedIDs);
			mobjModel.PosMsg = funFilterReserveText(txtMessage.Text);
			mobjModel.PhysicalCash5000 = Conversion.Val(txtPhysicalCash5000.Text.Trim());
			mobjModel.PhysicalCash1000 = Conversion.Val(txtPhysicalCash1000.Text.Trim());
			mobjModel.PhysicalCash500 = Conversion.Val(txtPhysicalCash500.Text.Trim());
			mobjModel.PhysicalCash100 = Conversion.Val(txtPhysicalCash100.Text.Trim());
			mobjModel.PhysicalCash50 = Conversion.Val(txtPhysicalCash50.Text.Trim());
			mobjModel.PhysicalCash10 = Conversion.Val(txtPhysicalCash10.Text.Trim());
			mobjModel.PhysicalCash20 = Conversion.Val(txtPhysicalCash20.Text.Trim());
			mobjModel.PhysicalCashOther = Conversion.Val(txtPhysicalCashOthher.Text.Trim());
			mobjModel.UpdatedOn = dtSDRDate.Value;
			mobjModel.TransactionDate = dtSDRDate.Value;
			mobjModel.SDRDate = dtSDRDate.Value;
			mobjModel.ShiftName = funGetPOSCode() + "_" + ModUtlVariables.gObjUserInfo.POSCode;
			mobjModel.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			mobjModel.SumbittedCash = Conversion.Val(txtCashSubmitted.Text);
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			mobjModel.UserName = ModUtlVariables.gObjUserInfo.UserName;
			mobjModel.SDRID = funGetPOSCode();
			mobjModel.PhysicalCashTotal = Conversion.Val(txtPhysicalCash5000.Text.Trim()) * 5000.0 + Conversion.Val(txtPhysicalCash1000.Text.Trim()) * 1000.0 + Conversion.Val(txtPhysicalCash500.Text.Trim()) * 500.0 + Conversion.Val(txtPhysicalCash100.Text.Trim()) * 100.0 + Conversion.Val(txtPhysicalCash20.Text.Trim()) * 20.0 + Conversion.Val(txtPhysicalCash50.Text.Trim()) * 50.0 + Conversion.Val(txtPhysicalCash10.Text.Trim()) * 10.0 + Conversion.Val(txtPhysicalCashOthher.Text.Trim());
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				mobjModel.ExchanageRate = ModUtlVariables.ExchangeRate;
			}
			POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
			pOSCashFlowManagementDAL.InsertData(mobjModel);
			string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isShopAutoClosing') AND (shop_id = " + UilstShop.SelectedIDs + ")";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], "True", TextCompare: false))
			{
				ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
				try
				{
					ModelPOSClosing modelPOSClosing = new ModelPOSClosing();
					modelPOSClosing.Shop.ShopID = Conversions.ToInteger(UilstShop.SelectedIDs);
					modelPOSClosing.SDRDate = dtSDRDate.Value;
					modelPOSClosing.Message = funFilterReserveText(txtMessage.Text.Trim());
					modelPOSClosing.UpdatedOn = dtSDRDate.Value;
					modelPOSClosing.TransactionDate = dtSDRDate.Value;
					modelPOSClosing.ShiftName = GetShiftCode();
					modelPOSClosing.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					DALReports dALReports2 = new DALReports();
					POSCashFlowManagementDAL pOSCashFlowManagementDAL2 = pOSCashFlowManagementDAL;
					int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
					string pOSCode = ModUtlVariables.gObjUserInfo.POSCode.ToString();
					object TransactionObject = null;
					strSql = " Select Closing_Balance From tblDefShopOpenBalance Where Dated = '" + pOSCashFlowManagementDAL2.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd") + "'";
					DataRow dataRow2 = dALReports2.ReturnDataRow(strSql);
					if (dataRow2 != null)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Closing_Balance"])))
						{
							modelPOSClosing.PhysicalCash10 = Conversions.ToDouble("0");
						}
						else
						{
							modelPOSClosing.PhysicalCash10 = Conversions.ToDouble(dataRow2["Closing_Balance"]);
						}
					}
					else
					{
						modelPOSClosing.PhysicalCash10 = Conversions.ToDouble("0");
					}
					modelPOSClosing.PhysicalCashOther = Conversion.Val(txtPhysicalCash.Text);
					modelPOSClosing.PhysicalCash100 = Conversion.Val(txtCashSubmitted.Text);
					modelPOSClosing.ClosingBalance = Conversion.Val(txtClosingBalance.Text);
					modelPOSClosing.PhysicalCash1000 = Conversion.Val(txtSystemCash.Text);
					modelPOSClosing.CashDifference = Conversion.Val(txtCashDifference.Text);
					modelPOSClosing.PhysicalCash5 = getCreditCardCurrentClosing();
					modelPOSClosing.PhysicalCash50 = new frmShopDailyPOSClosing().GetFranchiseClosing(dtSDRDate.Value, Conversions.ToInteger(UilstShop.SelectedIDs));
					shopDailyPOSClosing.InsertData(modelPOSClosing);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					pOSCashFlowManagementDAL = null;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public double getCreditCardCurrentClosing()
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		DALReports dALReports = new DALReports();
		string strSql = " Select Physical_Cash_5 From tblShopDailyReport Where SDR_Date = '" + new frmShopDailyPOSClosing().GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)).ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		num2 = ((dataRow == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Physical_Cash_5"]))) ? Conversions.ToDouble(dataRow["Physical_Cash_5"]) : Conversions.ToDouble("0")));
		DateTime lastClosing = new frmShopDailyPOSClosing().GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToString(dtSDRDate.Value));
		DateTime value = dtSDRDate.Value;
		strSql = " Select '' As BeginingDateTime, Dated AS LastShopClosing, Pos_name POSName, PHYSICAL_CASH AS PhysicalCash  From tblPosOpeningBalance Where Pos_open_balance_id In (SELECT Max(Pos_open_balance_id) FROM tblPosOpeningBalance  WHERE (Dated > '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Dated <= '" + value.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + UilstShop.SelectedIDs + " GROUP BY Pos_name )";
		DALReports dALReports2 = new DALReports();
		DataTable dataTable = dALReports2.GetDataTable(strSql);
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		int num9 = 0;
		checked
		{
			int num10 = dataTable.Rows.Count - 1;
			num9 = 0;
			while (true)
			{
				int num11 = num9;
				int num12 = num10;
				if (num11 > num12)
				{
					break;
				}
				dataTable.Rows[num9]["BeginingDateTime"] = lastClosing;
				num4 += new frmShopDailyPOSClosing().gettingCreditCardSales(Conversions.ToString(dataTable.Rows[num9]["POSName"]), UilstShop.SelectedIDs, Conversions.ToDate(dataTable.Rows[num9]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num9]["BeginingDateTime"]));
				num5 += new frmShopDailyPOSClosing().getMemberShipFeeOnCreditCard(Conversions.ToString(dataTable.Rows[num9]["POSName"]), UilstShop.SelectedIDs, Conversions.ToDate(dataTable.Rows[num9]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num9]["BeginingDateTime"]));
				frmShopDailyPOSClosing frmShopDailyPOSClosing2 = new frmShopDailyPOSClosing();
				frmShopDailyPOSClosing2.dblGlobal_POSCreditCardCommission = 0.0;
				frmShopDailyPOSClosing2.dblGlobal_POSCreditCardOpeningBalance = 0.0;
				frmShopDailyPOSClosing2.dblGlobal_POSCurrentCreditCardBalance = 0.0;
				frmShopDailyPOSClosing2.dblGlobal_POSChequeRecivedDeposited = 0.0;
				frmShopDailyPOSClosing2.gettingOpeningCreditCardBalances(Conversions.ToString(dataTable.Rows[num9]["POSName"]), UilstShop.SelectedIDs, value, Conversions.ToDate(dataTable.Rows[num9]["BeginingDateTime"]));
				num6 += frmShopDailyPOSClosing2.dblGlobal_POSCreditCardCommission;
				num8 += frmShopDailyPOSClosing2.dblGlobal_POSChequeRecivedDeposited;
				num9++;
			}
			return num2 + num4 - num8 + num5 - num6;
		}
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void ShowResult()
	{
		try
		{
			string text = "";
			text = " SELECT tblPosCashFlowReport.SDR_ID, '' as iprint, tblPosCashFlowReport.Shop_ID, tblDefShops.shop_code, tblPosCashFlowReport.SDR_Date, tblPosCashFlowReport.Physical_Cash_5000, tblPosCashFlowReport.Physical_Cash_1000, tblPosCashFlowReport.Physical_Cash_500, tblPosCashFlowReport.Physical_Cash_100, tblPosCashFlowReport.Physical_Cash_50,tblPosCashFlowReport.Physical_Cash_20, tblPosCashFlowReport.Physical_Cash_10, tblPosCashFlowReport.Physical_Cash_Other, tblPosCashFlowReport.Pos_Msg, tblPosCashFlowReport.SDR_Date As Transaction_Time, shift_Name,tblPosCashFlowReport.POS_name,Submitted_Cash, tblPosOpeningBalance.System_cash,   tblPosOpeningBalance.Physical_Cash, tblPosOpeningBalance.Cash_Difference, tblPosOpeningBalance.closing_balance  FROM tblDefShops INNER JOIN tblPosCashFlowReport ON tblDefShops.shop_id = tblPosCashFlowReport.Shop_ID  INNER JOIN tblPosOpeningBalance ON tblPosCashFlowReport.SDR_ID = tblPosOpeningBalance.Pos_Ref_no AND  tblPosCashFlowReport.Shop_ID = tblPosOpeningBalance.shop_id And tblPosCashFlowReport.POS_name =tblPosOpeningBalance.Pos_name  WHERE tblPosCashFlowReport.Shop_ID IN (" + UilstShop.SelectedIDs + ")";
			if (!chkALL.Checked)
			{
				text = text + " AND Convert(varchar, tblPosCashFlowReport.SDR_Date,111) BETWEEN '" + Strings.Format(dtFromDate.Value, "yyyy/MM/dd") + "' AND '" + Strings.Format(dtToDate.Value, "yyyy/MM/dd") + "'";
			}
			text += " ORDER BY tblPosCashFlowReport.SDR_ID desc,  tblPosCashFlowReport.POS_name, tblPosCashFlowReport.SDR_Date ,tblDefShops.sort_order, tblDefShops.shop_code DESC ";
			grdAllRecords.DataSource = null;
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable(text);
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UilstShop_Click(object sender, EventArgs e)
	{
	}

	private void dtToDate_LostFocus(object sender, EventArgs e)
	{
	}

	private bool funIsAlreadyExists()
	{
		string strSql = " SELECT Shop_ID, SDR_Date FROM tblPosCashFlowReport  WHERE  (Shop_ID = " + UilstShop.SelectedIDs + ") AND (SDR_Date >= '" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "') AND POS_name = '" + ModUtlVariables.gObjUserInfo.POSCode + "'";
		DALReports dALReports = new DALReports();
		DataTable dataTable = dALReports.GetDataTable(strSql);
		if (dataTable.Rows.Count > 0)
		{
			return true;
		}
		return false;
	}

	public string funGetPOSCode()
	{
		string strSql = " SELECT MAX (SDR_ID) + 1  FROM tblPosCashFlowReport  WHERE  (Shop_id = '" + UilstShop.SelectedIDs + "') AND (Pos_Name = '" + ModUtlVariables.gObjUserInfo.POSCode + "') ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
		{
			return Conversions.ToString(1);
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: false))
		{
			return Conversions.ToString(1);
		}
		return Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[0]), "00000");
	}

	private void txtPhysicalCash10_KeyPress(object sender, KeyPressEventArgs e)
	{
		TextBox txt = (TextBox)sender;
		ModUtlGlobalFunctions.NumericInput(e, txt);
	}

	private void txtPhysicalCash5000_LostFocus(object sender, EventArgs e)
	{
		txtPhysicalCash5000Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash5000.Text) * 5000.0);
		txtPhysicalCash1000Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash1000.Text) * 1000.0);
		txtPhysicalCash500Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash500.Text) * 500.0);
		txtPhysicalCash100Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash100.Text) * 100.0);
		txtPhysicalCash50Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash50.Text) * 50.0);
		txtPhysicalCash10Amount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash10.Text) * 10.0);
		txtPhysicalAmmount20.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash20.Text) * 20.0);
		txtPhysicalCashOtherAmount.Text = Conversions.ToString(Conversion.Val(txtPhysicalCashOthher.Text));
		CalculateTotals();
	}

	public void CalculateTotals()
	{
		txtPhysicalCash.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash5000.Text.Trim()) * 5000.0 + Conversion.Val(txtPhysicalCash1000.Text.Trim()) * 1000.0 + Conversion.Val(txtPhysicalCash500.Text.Trim()) * 500.0 + Conversion.Val(txtPhysicalCash100.Text.Trim()) * 100.0 + Conversion.Val(txtPhysicalCash50.Text.Trim()) * 50.0 + Conversion.Val(txtPhysicalCash20.Text.Trim()) * 20.0 + Conversion.Val(txtPhysicalCash10.Text.Trim()) * 10.0 + Conversion.Val(txtPhysicalCashOthher.Text.Trim()));
	}

	private void frmPOSCashFlow_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmPOSCashFlow_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control && e.KeyCode == Keys.N) ? true : false)
			{
				btnNew_Click(null, null);
				return;
			}
			if ((e.Control && e.KeyCode == Keys.S) ? true : false)
			{
				if (btnSave.Enabled)
				{
					btnSave_Click(btnSave, null);
				}
				return;
			}
			if ((e.Control && e.KeyCode == Keys.D) ? true : false)
			{
				if (btnDelete.Enabled)
				{
					btnSave_Click(btnDelete, null);
				}
				return;
			}
			if ((e.Control && e.KeyCode == Keys.X) ? true : false)
			{
				if (btnExit.Enabled)
				{
					Close();
				}
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "POS Cash Flow");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			if ((e.Control && e.KeyCode == Keys.P) ? true : false)
			{
				FillModel();
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDailyCashFlow_Load(object sender, EventArgs e)
	{
		try
		{
			blnLoad = true;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			dtFromDate.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, CBOCollectionDAL.GetServerDateTime());
			dtToDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
			btnUpdate.Enabled = false;
			UilstShop.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			UilstShop.ListItem.SelectedIndex = 0;
			ShowResult();
			oldDateValue = dtSDRDate.Value;
			blnLoad = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ClearObjects();
			oldDateValue = dtSDRDate.Value;
			chkSystemCash.Checked = false;
			ShowSystemCalculation();
			if ((grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(checked(grdAllRecords.RowCount - 1))) ? true : false)
			{
				fillObjects();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0 && IsValidate(global::Utility.Utility.EnumDataMode.New)) ? true : false)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					Save();
					ShowResult();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					chkSystemCash.Checked = true;
					if (grdAllRecords.RowCount > 0)
					{
						grdAllRecords_SelectionChanged(null, null);
					}
					ClearObjects();
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 || !IsValidate(global::Utility.Utility.EnumDataMode.Edit) || 1 == 0)
				{
					return;
				}
				DialogResult dialogResult2 = DialogResult.Yes;
				dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult2 == DialogResult.Yes)
				{
					Delete();
					ShowResult();
					ClearObjects();
					if (grdAllRecords.RowCount <= 0)
					{
						btnDelete.Enabled = false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "01", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCashInHandUnMappped"));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "02", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSaleAccUnMappped"));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "04", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgShopExpAccUnMapped"));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "05", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCostofGoodsSoldAccUnMapped"));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "06", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgStockValAccUnMapped"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmitted_LostFocus(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCashSubmitted.Text.Trim(), "", TextCompare: false) != 0)
		{
			txtClosingBalance.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash.Text.Trim()) - Conversion.Val(txtCashSubmitted.Text.Trim()));
		}
	}

	private void txtPhysicalCash_TextChanged(object sender, EventArgs e)
	{
		txtCash.Text = txtPhysicalCash.Text;
		txtCashDifference.Text = Conversions.ToString(Conversion.Val(txtCash.Text) - Conversion.Val(txtSystemCash.Text));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCashSubmitted.Text.Trim(), "", TextCompare: false) != 0)
		{
			txtClosingBalance.Text = Conversions.ToString(Conversion.Val(txtCash.Text) - Conversion.Val(txtCashSubmitted.Text));
		}
	}

	private void chkSystemCash_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSystemCash.Checked)
		{
			txtCashSubmitted.Text = "";
			txtClosingBalance.Text = "";
			txtSystemCash.Text = "";
			txtPhysicalCash.Text = "";
			txtCashDifference.Text = "";
			txtPhysicalCash5000.Text = "";
			txtPhysicalCash1000.Text = "";
			txtPhysicalCash500.Text = "";
			txtPhysicalCash100.Text = "";
			txtPhysicalCash50.Text = "";
			txtPhysicalCash10.Text = "";
			txtPhysicalCash20.Text = "";
			txtPhysicalCashOthher.Text = "";
			txtPhysicalCashOthher.Text = "";
			fraSysCash.Visible = true;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0) | chkSystemCash.Visible)
			{
				ShowSystemCalculation();
			}
			else
			{
				fillObjects();
			}
		}
		else
		{
			fraSysCash.Visible = false;
		}
	}

	private void UilstShop_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UilstShop.SelectedIDs, "", TextCompare: false) != 0)
		{
			if (btnSave.Enabled)
			{
				ShowSystemCalculation();
				return;
			}
			ShowResult();
			fillObjects();
		}
	}

	public void ShowSystemCalculation()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		txtSystemCash.Text = "";
		txtClosingBalance.Text = "";
		txtCashDifference.Text = "";
		POSCashFlowManagementDAL pOSCashFlowManagementDAL2 = pOSCashFlowManagementDAL;
		TextBox textBox = txtSystemCash;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL3 = pOSCashFlowManagementDAL2;
		DateTime value = dtSDRDate.Value;
		string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		object TransactionObject = null;
		double num = pOSCashFlowManagementDAL3.GettingPOSOpeningBal(value, pOSCode, shopID, ref TransactionObject);
		POSCashFlowManagementDAL pOSCashFlowManagementDAL4 = pOSCashFlowManagementDAL2;
		int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
		DateTime value2 = dtSDRDate.Value;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL5 = pOSCashFlowManagementDAL2;
		int shopID3 = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode2 = ModUtlVariables.gObjUserInfo.POSCode;
		object TransactionObject2 = null;
		DateTime lastClosingDate = Conversions.ToDate(pOSCashFlowManagementDAL5.funGetMaxPOSDate(shopID3, pOSCode2, ref TransactionObject2));
		string pOSCode3 = ModUtlVariables.gObjUserInfo.POSCode;
		object TransactionObject3 = null;
		textBox.Text = Conversions.ToString(num + pOSCashFlowManagementDAL4.GettingTotalTransactionValueAfterLastClosing(shopID2, value2, lastClosingDate, pOSCode3, ref TransactionObject3));
		txtCashDifference.Text = Conversions.ToString(Conversion.Val(txtPhysicalCash5000.Text.Trim()) * 5000.0 + Conversion.Val(txtPhysicalCash1000.Text.Trim()) * 1000.0 + Conversion.Val(txtPhysicalCash500.Text.Trim()) * 500.0 + Conversion.Val(txtPhysicalCash100.Text.Trim()) * 100.0 + Conversion.Val(txtPhysicalCash50.Text.Trim()) * 50.0 + Conversion.Val(txtPhysicalCash10.Text.Trim()) * 10.0 + Conversion.Val(txtPhysicalCashOthher.Text.Trim()) - Conversion.Val(txtSystemCash.Text));
		pOSCashFlowManagementDAL2 = null;
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if ((grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(grdAllRecords.RowCount - 2)) ? true : false)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = (int)Math.Round(Conversion.Val(grdAllRecords.RowCount - 1));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		ClearObjects();
		chkSystemCash.Checked = true;
		fillObjects();
		if (grdAllRecords.RowCount <= 0)
		{
			btnDelete.Enabled = false;
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		ClearObjects();
		oldDateValue = dtSDRDate.Value;
		chkSystemCash.Checked = false;
		ShowSystemCalculation();
	}

	private void grdAllRecords_MouseDown(object sender, MouseEventArgs e)
	{
	}

	public void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row -= 1;
			}
			else if ((grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(grdAllRecords.RowCount - 1)) ? true : false)
			{
				fillObjects();
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void ClearObjects()
	{
		dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
		txtMessage.Text = "";
		txtCashSubmitted.Text = "";
		txtClosingBalance.Text = "";
		txtSystemCash.Text = "";
		txtPhysicalCash.Text = "";
		txtCashDifference.Text = "";
		txtPhysicalCash5000.Text = "";
		txtPhysicalCash1000.Text = "";
		txtPhysicalCash500.Text = "";
		txtPhysicalCash100.Text = "";
		txtPhysicalCash50.Text = "";
		txtPhysicalCash20.Text = "";
		txtPhysicalCash10.Text = "";
		txtPhysicalCashOthher.Text = "";
		txtPhysicalCash5000Amount.Text = "";
		txtPhysicalCash1000Amount.Text = "";
		txtPhysicalCash500Amount.Text = "";
		txtPhysicalCash100Amount.Text = "";
		txtPhysicalCash50Amount.Text = "";
		txtPhysicalAmmount20.Text = "";
		txtPhysicalCash10Amount.Text = "";
		txtPhysicalCashOtherAmount.Text = "";
		dtSDRDate.Focus();
	}

	public void fillObjects()
	{
		if ((grdAllRecords.RowCount > 0 && grdAllRecords.Enabled) ? true : false)
		{
			dtSDRDate.Value = Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value);
			txtMessage.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[13].Value);
			txtCashSubmitted.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[17].Value);
			txtClosingBalance.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[21].Value);
			txtSystemCash.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[18].Value);
			txtPhysicalCash.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[19].Value);
			txtCashDifference.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[20].Value);
			txtPhysicalCash5000.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[5].Value);
			txtPhysicalCash1000.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[6].Value);
			txtPhysicalCash500.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[7].Value);
			txtPhysicalCash100.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[8].Value);
			txtPhysicalCash50.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[9].Value);
			txtPhysicalCash10.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[11].Value);
			txtPhysicalCash20.Text = grdAllRecords.GetRow().Cells[10].Text;
			txtPhysicalCashOthher.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[12].Value);
			txtPhysicalCash5000_LostFocus(txtPhysicalCash5000, new EventArgs());
		}
		else
		{
			dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
			txtMessage.Text = "";
			txtCashSubmitted.Text = "";
			txtClosingBalance.Text = "";
			txtSystemCash.Text = "";
			txtPhysicalCash.Text = "";
			txtCashDifference.Text = "";
			txtPhysicalCash5000.Text = "";
			txtPhysicalCash1000.Text = "";
			txtPhysicalCash500.Text = "";
			txtPhysicalCash100.Text = "";
			txtPhysicalCash50.Text = "";
			txtPhysicalCash10.Text = "";
			txtPhysicalCash20.Text = "";
			txtPhysicalCashOthher.Text = "";
		}
	}

	public double funGetMiscIncome()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" Select sum(amount) From tblAccountTransactions  Where Shop_ID = ",
			UilstShop.SelectedIDs,
			" AND POS_CODE = '",
			grdAllRecords.GetRow().Cells[16].Text,
			"'  AND account_id = (Select account_id From tbldefAccountHeads Where field_Name like 'Misc Income')  AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[7] = pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
		array[8] = "' ";
		string strSql = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public void CallReport()
	{
		string text = "";
		dblGlobal_FromHOAccount = 0.0;
		dblGlobal_FromBankAccount = 0.0;
		dblGlobal_FromOtherAccount = 0.0;
		dblGlobal_ToBankAccount = 0.0;
		dblGlobal_ToHOAccount = 0.0;
		dblGlobal_ToOtherAccount = 0.0;
		gettingOtherCashFlows();
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("  SELECT tblPosCashFlowReport. Shop_ID AS ShopID, '[ ' + dbo.tblDefShops.shop_code + ' ]  ' + dbo.tblDefShops.shop_name AS Shop, CONVERT(Varchar, dbo.tblPosCashFlowReport.SDR_Date,100) as SDR_Date,    dbo.tblPosCashFlowReport.Pos_Msg, " + Conversions.ToString(dblGlobal_FromHOAccount), " As Physical_Cash_5000, "), Conversions.ToString(dblGlobal_FromBankAccount)), " As Physical_Cash_1000, "), Conversions.ToString(dblGlobal_FromOtherAccount)), " As Physical_Cash_500, "), Interaction.IIf(dblGlobal_ToHOAccount < 0.0, dblGlobal_ToHOAccount * -1.0, dblGlobal_ToHOAccount)), " As Physical_Cash_100, "), Interaction.IIf(dblGlobal_ToBankAccount < 0.0, dblGlobal_ToBankAccount * -1.0, dblGlobal_ToBankAccount)), " As Physical_Cash_50, "), Interaction.IIf(dblGlobal_ToOtherAccount < 0.0, dblGlobal_ToOtherAccount * -1.0, dblGlobal_ToOtherAccount)), " As Physical_Cash_10, "), funGetMiscIncome()), " As Physical_Cash_5, "), gettingOtherCashFlow()), " As Physical_Cash_Other, "), "  dbo.tblPosCashFlowReport.Checked, CONVERT(Varchar, dbo.tblPosCashFlowReport.Checked_Date,100) as Checked_Date, dbo.tblPosCashFlowReport.POS_name,  tblPosCashFlowReport.User_Name, "), "  "), gettingSubmittedCash()), " As Submitted_Cash, dbo.tblPosCashFlowReport.shift_name, dbo.tblPosOpeningBalance.Opening_Balance, "), "  dbo.tblPosOpeningBalance.Physical_Cash, dbo.tblPosOpeningBalance.Cash_Difference, dbo.tblPosOpeningBalance.closing_balance, '"), proSetCashSales()), "' AS CashSales, "), "  '"), proSetCashSalesReturn()), "' AS CashReturn, '"), gettingCashProductDisc() + gettingCashMemberDisc()), "' AS CashProdDist, '"), proSetCashMarketingDisc()), "' AS MarketDist, '"), proSetCreditSales()), "' AS CreditSales, '"), proSetCreditSalesReturn()), "' AS CreditReturn, '"), gettingCreditProductDisc() + gettingCreditMemberDisc()), "' AS CProdDist, '"), proSetCreditMarketingDisc()), "' AS CMarketDist,"), getExpenses()), " as Exp ,"), getVendorPayments()), " As Vendor,"), getCustomerSales() + getCashMemberFee()), " As CustomerCash ,"), getCreditCustomerSales() + getCreditMemberFee()), " As CustomerCredit "), "  FROM dbo.tblPosCashFlowReport INNER JOIN "), "  dbo.tblPosOpeningBalance ON dbo.tblPosCashFlowReport.SDR_ID = dbo.tblPosOpeningBalance.Pos_Ref_no And dbo.tblPosCashFlowReport.Shop_ID = dbo.tblPosOpeningBalance.shop_id AND       dbo.tblPosCashFlowReport.POS_name = dbo.tblPosOpeningBalance.Pos_name INNER JOIN "), "  dbo.tblDefShops ON dbo.tblPosCashFlowReport.Shop_ID = dbo.tblDefShops.shop_id "), "  Where (dbo.tblPosCashFlowReport.SDR_ID = "), grdAllRecords.GetRow().Cells[0].Text.ToString()), ") And (dbo.tblPosCashFlowReport.shop_id = "), UilstShop.SelectedIDs), ") And tblPosCashFlowReport.POS_name = '"), grdAllRecords.GetRow().Cells[16].Text), "' "));
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		pOSCashFlowManagementDAL.SetReport(text, grdAllRecords.GetRow().Cells[16].Text, Conversions.ToInteger(UilstShop.SelectedIDs));
		string[] array = new string[9]
		{
			" SELECT tblDefAccountHeads.field_name, Abs(SUM(tblAccountTransactions.amount)) AS TotAmount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE tblAccountTransactions.transaction_time < '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblAccountTransactions.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims'  AND (tblAccountTransactions.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "') GROUP BY tblDefAccountHeads.field_name";
		text = string.Concat(array);
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		string strCreateView = "Create VIEW vwExpense AS  " + text;
		string strDropView = " Drop VIEW vwExpense ";
		shopDailyPOSClosing.CreateView(strCreateView, strDropView);
		FunAddReportCriteria();
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private double proSetCashSales()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		string[] array = new string[9]
		{
			" SELECT SUM (CASE WHEN tblSalesLineItems.qty > 0 THEN ( tblSalesLineItems.qty * tblSalesLineItems.Unit_price ) + pro_vat END) AS CashSales  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE  tblSales.credit_card_id IS NULL And isCreditSale is NULL  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		string[] array2 = array;
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array2[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "' ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		array = new string[9]
		{
			" SELECT SUM(Cash_amt) AS CashSales FROM tblSales  WHERE  (isMixSale IS NOT NULL)  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"'  and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		string[] array3 = array;
		int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
		TransactionObject = null;
		array3[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		dataRow = dALReports.ReturnDataRow(text);
		num2 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num + num2;
	}

	private double proSetCashSalesReturn()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			" SELECT SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN ( abs(tblSalesLineItems.qty) * tblSalesLineItems.Unit_price) + pro_vat END ) AS CashSales  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE  tblSales.credit_card_id IS NULL And isCreditSale is NULL  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "' ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double proSetCreditSales()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		string[] array = new string[9]
		{
			" SELECT SUM(CASE WHEN tblSalesLineItems.qty > 0 THEN ( tblSalesLineItems.qty * tblSalesLineItems.Unit_price ) + pro_vat END) AS CreditSales  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		string[] array2 = array;
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array2[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		array = new string[9]
		{
			" SELECT SUM(Cash_amt) AS Amount  FROM tblSales  WHERE  tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"'  and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		string[] array3 = array;
		int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
		TransactionObject = null;
		array3[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		dataRow = dALReports.ReturnDataRow(text);
		num2 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num - num2;
	}

	private double proSetCreditSalesReturn()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" SELECT SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN ( Abs(tblSalesLineItems.qty) * tblSalesLineItems.Unit_price ) + pro_vat END) AS CreditSales  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double proSetCreditMarketingDisc()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" SELECT SUM(tblSales.Mark_Discount) AS CreditMarketingDisc FROM tblSales  WHERE tblSales.credit_card_id IS NOT NULL AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingCashProductDisc()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[17]
		{
			" SELECT (SUM(tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty) -  (SELECT sum(tblSales.adjustment_amount) AS adjust  From tblSales  WHERE tblSales.credit_card_id IS NULL  And isCreditSale is NULL  AND (tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' ) and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')) AS CashProductDisc  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE (tblSales.credit_card_id IS NULL) And isCreditSale is NULL AND  (tblSales.sale_date <= '";
		array[9] = Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt");
		array[10] = "' ) and tblSales.sale_date > '";
		int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject2 = null;
		array[11] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject2, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[12] = "' AND (tblSales.shop_id = ";
		array[13] = UilstShop.SelectedIDs;
		array[14] = ")  AND tblSales.pos_code = '";
		array[15] = grdAllRecords.GetRow().Cells[16].Text;
		array[16] = "' ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingCashMemberDisc()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" SELECT sum(tblSalesLineItems.mem_discount_amount * tblSalesLineItems.qty)  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE (tblSales.credit_card_id IS NULL) AND (tblSales.isCreditSale IS NULL) AND  (tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' ) and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND (tblSales.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = ")  AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "'";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingCreditProductDisc()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[17]
		{
			"SELECT (SUM(tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)- (SELECT sum(tblSales.adjustment_amount) AS adjust From tblSales WHERE tblSales.credit_card_id IS NOT NULL AND tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')) AS CashProductDisc FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.credit_card_id IS NOT NULL) AND (tblSales.sale_date <= '";
		array[9] = Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt");
		array[10] = "' ) and tblSales.sale_date > '";
		int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject2 = null;
		array[11] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject2, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[12] = "' AND (tblSales.shop_id = ";
		array[13] = UilstShop.SelectedIDs;
		array[14] = ") AND tblSales.pos_code = '";
		array[15] = grdAllRecords.GetRow().Cells[16].Text;
		array[16] = "'";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingCreditMemberDisc()
	{
		string text = "";
		double num = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" SELECT sum(tblSalesLineItems.mem_discount_amount * tblSalesLineItems.qty)  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE (tblSales.credit_card_id IS NOT NULL) AND  (tblSales.sale_date <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"') and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND (tblSales.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = ")  AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "' ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getVendorPayments()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT SUM(Isnull(amount,0)) AS  Vendor FROM  tblAccountTransactions WHERE account_id = (Select account_id From tblDefAccountHeads Where field_name like 'Vendor Purchase') and transaction_time  <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Customer / Vendor Checks') )  AND (Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = "  )And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	private double getCustomerSales()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			" SELECT SUM(CASE WHEN Sale_ID IS NULL THEN amount END) AS  CustomerSales  FROM  tblAccountTransactions  WHERE credit_for = 'Customer Sales' and transaction_time  <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"'  And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Credit Card','Bank Cheque'))  AND Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCreditMemberFee()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT SUM(tblAccountTransactions.amount) AS CreditMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Credit Card' AND tblAccountTransactions.credit_for = 'Credit Membership' AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' AND tblAccountTransactions.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCashMemberFee()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT SUM(tblAccountTransactions.amount) AS CashMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Membership Cash' AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblAccountTransactions.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCreditCustomerSales()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT SUM(CASE WHEN Sale_ID IS NULL THEN amount END) AS  CustomerSales FROM  tblAccountTransactions WHERE credit_for = 'Customer Sales' and transaction_time  <= '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"'  And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "' and account_id  IN (select account_id from tblDefAccountHeads where field_name in('Credit Card','Customer / Vendor Checks') )  AND Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingOtherCashFlow()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			" SELECT SUM((amount)) AS CashSubmitted FROM tblAccountTransactions INNER JOIN tblDefAccountHeads  ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id  WHERE  (credit_for = '')  AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblAccountTransactions.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "')AND (tblDefAccountHeads.field_name IN('Head Office','Bank Account','Other')) ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingSubmittedCash()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[11]
		{
			" SELECT SUM((tblAccountTransactions.amount)) AS CashSubmitted  FROM tblAccountTransactions  WHERE  (Entity_id = '",
			grdAllRecords.GetRow().Cells[0].Text.ToString(),
			"') AND (credit_for = 'POS CASH')  AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[5] = pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
		array[6] = "'  AND tblAccountTransactions.Shop_ID = ";
		array[7] = UilstShop.SelectedIDs;
		array[8] = " And (tblAccountTransactions.pos_code ='";
		array[9] = grdAllRecords.GetRow().Cells[16].Text;
		array[10] = "') ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	public double getExpenses()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT Abs(SUM(tblAccountTransactions.amount)) AS TotAmount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblAccountTransactions.transaction_time < '",
			Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblAccountTransactions.shop_id = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " And (tblAccountTransactions.pos_code ='";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "') AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims' ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double proSetCashMarketingDisc()
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		string[] array = new string[9]
		{
			"SELECT SUM(tblSales.Mark_Discount) AS CashMarketingDisc FROM tblSales  WHERE tblSales.credit_card_id IS NULL  AND tblSales.sale_date <=  '",
			Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' and tblSales.sale_date > '",
			null,
			null,
			null,
			null,
			null,
			null
		};
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array[3] = Strings.Format(pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")), "yyyy-MM-dd hh:mm:ss tt");
		array[4] = "'  AND tblSales.Shop_ID = ";
		array[5] = UilstShop.SelectedIDs;
		array[6] = " AND tblSales.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "' AND (isCreditSale IS NULL) ";
		text = string.Concat(array);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public string FunAddReportCriteria()
	{
		string text = "{vwPosCashFlowClient.POS_name} = '" + grdAllRecords.GetRow().Cells[16].Text + "'";
		text = text + " and {vwPosCashFlowClient.ShopID} = " + UilstShop.SelectedIDs + "";
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria, text);
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
			if (!reportcheck)
			{
				hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosCashFlowClientReport.rpt");
			}
			else
			{
				hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosCashFlowClientReport3inch.rpt");
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			hashtable.Add("strPosCode", grdAllRecords.GetRow().Cells[16].Text);
			hashtable.Add("strShopId", UilstShop.SelectedIDs);
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if ((grdAllRecords.RowCount > 0) & (grdAllRecords.GetRow() != null))
		{
			reportcheck = false;
			CallReport();
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNothinginReport"));
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		if (!((grdAllRecords.RowCount > 0) & (grdAllRecords.GetRow() != null)))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNothinginReport"));
			return;
		}
		string text = "";
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
		{
			string[] array = new string[15]
			{
				" SELECT TOP (100) PERCENT '",
				grdAllRecords.GetRow().Cells[15].Text,
				"' AS ShiftName, '",
				ModUtlVariables.gObjUserInfo.UserName,
				"' AS ShiftUser, '",
				Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
				"' AS ShiftDate,  tblDefProducts.Product_number AS ProductCode, tblDefProducts.item_name AS ProductName, SUM(ISNULL(tblSalesLineItems.qty, 0)) AS Qty, tblSalesLineItems.Unit_price  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblProductItem ON tblProductItem.Product_Item_ID = tblSalesLineItems.Product_Item_ID INNER JOIN  tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN  tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE  (tblSales.shop_id IN ('",
				grdAllRecords.GetRow().Cells[2].Text,
				"' ) AND (tblSales.pos_code = '",
				grdAllRecords.GetRow().Cells[16].Text,
				"') AND (tblSales.sale_date BETWEEN '",
				Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
				"' AND  '",
				null,
				null
			};
			string[] array2 = array;
			int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
			string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
			object TransactionObject = null;
			array2[13] = pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
			array[14] = "')) GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblSalesLineItems.Unit_price ";
			text = string.Concat(array);
		}
		else
		{
			string[] array = new string[15]
			{
				" SELECT TOP (100) PERCENT '",
				grdAllRecords.GetRow().Cells[15].Text,
				"'  AS ShiftName, '",
				ModUtlVariables.gObjUserInfo.UserName,
				"'  AS ShiftUser, '",
				Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
				"' AS ShiftDate,  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode,  tblDefProducts.item_name AS ProductName, SUM(ISNULL(tblSalesLineItems.qty, 0)) AS Qty, tblSalesLineItems.Unit_price  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblProductItem ON tblProductItem.Product_Item_ID = tblSalesLineItems.Product_Item_ID INNER JOIN  tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN  tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (dbo.tblSales.shop_id IN ('",
				grdAllRecords.GetRow().Cells[2].Text,
				"' )) AND (dbo.tblSales.sale_date <= '",
				Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
				"' ) AND (dbo.tblSales.sale_date > '",
				null,
				null,
				null,
				null
			};
			string[] array3 = array;
			int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
			string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
			object TransactionObject = null;
			array3[11] = pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
			array[12] = "' ) AND tblSales.pos_code = '";
			array[13] = grdAllRecords.GetRow().Cells[16].Text;
			array[14] = "'  GROUP BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.item_name, tblSalesLineItems.Unit_price ";
			text = string.Concat(array);
		}
		pOSCashFlowManagementDAL.ReportShiftInventory(text);
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Shop Activiites\\crptShiftInventoryDetails.rpt");
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
		{
			hashtable.Add("ShowHeader", true);
		}
		else
		{
			hashtable.Add("ShowHeader", false);
		}
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
		{
			hashtable.Add("ShowAddress", true);
		}
		else
		{
			hashtable.Add("ShowAddress", false);
		}
		hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void dtSDRDate_Validated(object sender, EventArgs e)
	{
		if (DateTime.Compare(oldDateValue, dtSDRDate.Value) != 0)
		{
			UilstShop_SelectedIndexChaned(null, null);
			oldDateValue = dtSDRDate.Value;
		}
	}

	private void dtToDate_ValueChanged(object sender, EventArgs e)
	{
		grdAllRecords.DataSource = null;
		if (DateTime.Compare(dtFromDate.Value, dtToDate.Value) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
		}
		else
		{
			ShowResult();
		}
	}

	private void chkALL_CheckedChanged(object sender, EventArgs e)
	{
		if (chkALL.Checked)
		{
			dtFromDate.Enabled = false;
			dtToDate.Enabled = false;
			ShowResult();
		}
		else
		{
			dtFromDate.Enabled = true;
			dtToDate.Enabled = true;
			ShowResult();
		}
	}

	private void dtFromDate_LostFocus(object sender, EventArgs e)
	{
		grdAllRecords.DataSource = null;
		if (DateTime.Compare(dtFromDate.Value, dtToDate.Value) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
		}
		else
		{
			ShowResult();
		}
	}

	public string GetShiftCode()
	{
		string text = "";
		DALReports dALReports = new DALReports();
		string result = default(string);
		try
		{
			text = " SELECT MAX (SDR_ID) + 1  FROM tblShopDailyReport  WHERE  (Shop_id = '" + UilstShop.SelectedIDs + "') ";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				result = Strings.Format(1, "00000");
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: false))
			{
				result = Strings.Format(1, "00000");
				return result;
			}
			result = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[0]), "00000");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			text = null;
			dALReports = null;
		}
		return result;
	}

	private void gettingOtherCashFlows()
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string[] array = new string[9]
		{
			" SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS FromAmount  FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id  WHERE tblAccountTransactions.amount > 0  AND tblAccountTransactions.shop_id = ",
			UilstShop.SelectedIDs,
			" AND tblAccountTransactions.transaction_time <= '",
			Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
			"' And transaction_time > '",
			null,
			null,
			null,
			null
		};
		string[] array2 = array;
		int shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
		string pOSCode = grdAllRecords.GetRow().Cells[16].Text;
		object TransactionObject = null;
		array2[5] = pOSCashFlowManagementDAL.funGetLastClosing(shopID, pOSCode, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
		array[6] = "'  AND (tblAccountTransactions.pos_code = '";
		array[7] = grdAllRecords.GetRow().Cells[16].Text;
		array[8] = "') AND (Credit_for <> 'POS CASH')  GROUP BY tblDefAccountHeads.field_name  HAVING tblDefAccountHeads.field_name = 'Head Office'  OR tblDefAccountHeads.field_name = 'Bank Account'  OR tblDefAccountHeads.field_name = 'Other' ";
		string strSQL = string.Concat(array);
		DataTable all = shopDailyPOSClosing.GetAll(strSQL);
		checked
		{
			int num = all.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Head Office", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromHOAccount = 0.0;
					}
					else
					{
						dblGlobal_FromHOAccount = Conversions.ToDouble(all.Rows[num2]["FromAmount"]);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Bank Account", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromBankAccount = 0.0;
					}
					else
					{
						dblGlobal_FromBankAccount = Conversions.ToDouble(all.Rows[num2]["FromAmount"]);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Other", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromOtherAccount = 0.0;
					}
					else
					{
						dblGlobal_FromOtherAccount = Conversions.ToDouble(all.Rows[num2]["FromAmount"]);
					}
				}
				num2++;
			}
			array = new string[9]
			{
				"SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS ToAmount FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id WHERE tblAccountTransactions.amount < 0 AND tblAccountTransactions.shop_id = ",
				UilstShop.SelectedIDs,
				" AND tblAccountTransactions.transaction_time <= '",
				Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt"),
				"' And transaction_time > '",
				null,
				null,
				null,
				null
			};
			string[] array3 = array;
			int shopID2 = Conversions.ToInteger(UilstShop.SelectedIDs);
			string pOSCode2 = grdAllRecords.GetRow().Cells[16].Text;
			TransactionObject = null;
			array3[5] = pOSCashFlowManagementDAL.funGetLastClosing(shopID2, pOSCode2, ref TransactionObject, Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[14].Value), "yyyy-MM-dd hh:mm:ss tt")).ToString("yyyy-MM-dd hh:mm:ss tt");
			array[6] = "'  AND (tblAccountTransactions.pos_code = '";
			array[7] = grdAllRecords.GetRow().Cells[16].Text;
			array[8] = "') AND (Credit_for <> 'POS CASH')  GROUP BY tblDefAccountHeads.field_name HAVING tblDefAccountHeads.field_name = 'Head Office' OR tblDefAccountHeads.field_name = 'Bank Account' OR tblDefAccountHeads.field_name = 'Other'";
			strSQL = string.Concat(array);
			all = shopDailyPOSClosing.GetAll(strSQL);
			int num5 = all.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Head Office", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToHOAccount = 0.0;
					}
					else
					{
						dblGlobal_ToHOAccount = Conversions.ToDouble(all.Rows[num2]["ToAmount"]);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Bank Account", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToBankAccount = 0.0;
					}
					else
					{
						dblGlobal_ToBankAccount = Conversions.ToDouble(all.Rows[num2]["ToAmount"]);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Other", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToOtherAccount = 0.0;
					}
					else
					{
						dblGlobal_ToOtherAccount = Conversions.ToDouble(all.Rows[num2]["ToAmount"]);
					}
				}
				num2++;
			}
		}
	}

	private void btnPOSCashFlow3inch_Click(object sender, EventArgs e)
	{
		if ((grdAllRecords.RowCount > 0) & (grdAllRecords.GetRow() != null))
		{
			reportcheck = true;
			CallReport();
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNothinginReport"));
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}
}
