using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptPurchaseAndReturn : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkAllDate")]
	private CheckBox _chkAllDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkCredit")]
	private CheckBox _chkCredit;

	[AccessedThroughProperty("chkCash")]
	private CheckBox _chkCash;

	[AccessedThroughProperty("rdoReturn")]
	private RadioButton _rdoReturn;

	[AccessedThroughProperty("rdoPurchase")]
	private RadioButton _rdoPurchase;

	[AccessedThroughProperty("TableLayoutPanel3")]
	private TableLayoutPanel _TableLayoutPanel3;

	[AccessedThroughProperty("lblCount")]
	private Label _lblCount;

	[AccessedThroughProperty("uichkNot")]
	private CheckBox _uichkNot;

	[AccessedThroughProperty("lstVendor")]
	private uiListControl _lstVendor;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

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

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("chkAllBatch")]
	private CheckBox _chkAllBatch;

	[AccessedThroughProperty("txtToBatch")]
	private TextBox _txtToBatch;

	[AccessedThroughProperty("txtFromBatch")]
	private TextBox _txtFromBatch;

	[AccessedThroughProperty("btnReportLanscape")]
	private Button _btnReportLanscape;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("cmbTaxCodes")]
	private ComboBox _cmbTaxCodes;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strVendorID;

	internal virtual TabControl TabDayWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDayWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDayWiseSalesReport = value;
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
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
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

	internal virtual CheckBox chkAllDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllDate_CheckedChanged;
			if (_chkAllDate != null)
			{
				_chkAllDate.CheckedChanged -= value2;
			}
			_chkAllDate = value;
			if (_chkAllDate != null)
			{
				_chkAllDate.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chkCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCredit = value;
		}
	}

	internal virtual CheckBox chkCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCash = value;
		}
	}

	internal virtual RadioButton rdoReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoReturn_CheckedChanged;
			if (_rdoReturn != null)
			{
				_rdoReturn.CheckedChanged -= value2;
			}
			_rdoReturn = value;
			if (_rdoReturn != null)
			{
				_rdoReturn.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoPurchase_CheckedChanged;
			if (_rdoPurchase != null)
			{
				_rdoPurchase.CheckedChanged -= value2;
			}
			_rdoPurchase = value;
			if (_rdoPurchase != null)
			{
				_rdoPurchase.CheckedChanged += value2;
			}
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel3 = value;
		}
	}

	internal virtual Label lblCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCount = value;
		}
	}

	internal virtual CheckBox uichkNot
	{
		[DebuggerNonUserCode]
		get
		{
			return _uichkNot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uichkNot = value;
		}
	}

	internal virtual uiListControl lstVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstVendor != null)
			{
				_lstVendor.SelectedIndexChaned -= obj;
			}
			_lstVendor = value;
			if (_lstVendor != null)
			{
				_lstVendor.SelectedIndexChaned += obj;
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
			EventHandler value2 = btnSave_Click;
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
			_btnFirst = value;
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
			EventHandler value2 = btnSave_Click;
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
			_btnPrevious = value;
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
			_btnNext = value;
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
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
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
			_btnLast = value;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual CheckBox chkAllBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllBatch_CheckedChanged;
			if (_chkAllBatch != null)
			{
				_chkAllBatch.CheckedChanged -= value2;
			}
			_chkAllBatch = value;
			if (_chkAllBatch != null)
			{
				_chkAllBatch.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtToBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtToBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtToBatch_KeyPress;
			if (_txtToBatch != null)
			{
				_txtToBatch.KeyPress -= value2;
			}
			_txtToBatch = value;
			if (_txtToBatch != null)
			{
				_txtToBatch.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtFromBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtToBatch_KeyPress;
			if (_txtFromBatch != null)
			{
				_txtFromBatch.KeyPress -= value2;
			}
			_txtFromBatch = value;
			if (_txtFromBatch != null)
			{
				_txtFromBatch.KeyPress += value2;
			}
		}
	}

	internal virtual Button btnReportLanscape
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReportLanscape;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnReportLanscape != null)
			{
				_btnReportLanscape.Click -= value2;
			}
			_btnReportLanscape = value;
			if (_btnReportLanscape != null)
			{
				_btnReportLanscape.Click += value2;
			}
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

	internal virtual ComboBox cmbTaxCodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTaxCodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTaxCodes = value;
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

	public rptPurchaseAndReturn()
	{
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
		base.Resize += rptShopSalePosition_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strVendorID = string.Empty;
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
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnReportLanscape = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.cmbTaxCodes = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtToBatch = new System.Windows.Forms.TextBox();
		this.txtFromBatch = new System.Windows.Forms.TextBox();
		this.chkAllBatch = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.lstVendor = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkCredit = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rdoReturn = new System.Windows.Forms.RadioButton();
		this.rdoPurchase = new System.Windows.Forms.RadioButton();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.chkAllDate = new System.Windows.Forms.CheckBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.TableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.lblCount = new System.Windows.Forms.Label();
		this.uichkNot = new System.Windows.Forms.CheckBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TableLayoutPanel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 33);
		tabDayWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabDayWiseSalesReport2 = this.TabDayWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDayWiseSalesReport2.Margin = margin;
		this.TabDayWiseSalesReport.Name = "TabDayWiseSalesReport";
		System.Windows.Forms.TabControl tabDayWiseSalesReport3 = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabDayWiseSalesReport3.Padding = location;
		this.TabDayWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDayWiseSalesReport4 = this.TabDayWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 525);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 16;
		this.TabPgCriteria.Controls.Add(this.btnReportLanscape);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnReportLanscape;
		location = new System.Drawing.Point(798, 457);
		button.Location = location;
		this.btnReportLanscape.Name = "btnReportLanscape";
		System.Windows.Forms.Button button2 = this.btnReportLanscape;
		size = new System.Drawing.Size(101, 39);
		button2.Size = size;
		this.btnReportLanscape.TabIndex = 7;
		this.btnReportLanscape.Text = "Generate Report Landscape";
		this.btnReportLanscape.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(913, 457);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(98, 39);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.lstShopInfo);
		this.GroupBox3.Controls.Add(this.lstVendor);
		this.GroupBox3.Controls.Add(this.GroupBox2);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 443);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.cmbTaxCodes);
		this.GroupBox6.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(5, 345);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(303, 68);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 6;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Purchase Tax";
		this.cmbTaxCodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbTaxCodes;
		location = new System.Drawing.Point(122, 30);
		comboBox.Location = location;
		this.cmbTaxCodes.Name = "cmbTaxCodes";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbTaxCodes;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbTaxCodes.TabIndex = 8;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(20, 30);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "Tax Code";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.txtToBatch);
		this.GroupBox4.Controls.Add(this.txtFromBatch);
		this.GroupBox4.Controls.Add(this.chkAllBatch);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(5, 109);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(303, 79);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 5;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Batch Range";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(147, 38);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "To";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(9, 37);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label4.TabIndex = 7;
		this.Label4.Text = "From";
		System.Windows.Forms.TextBox textBox = this.txtToBatch;
		location = new System.Drawing.Point(179, 34);
		textBox.Location = location;
		this.txtToBatch.Name = "txtToBatch";
		System.Windows.Forms.TextBox textBox2 = this.txtToBatch;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtToBatch.TabIndex = 6;
		this.txtToBatch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtFromBatch;
		location = new System.Drawing.Point(45, 34);
		textBox3.Location = location;
		this.txtFromBatch.Name = "txtFromBatch";
		System.Windows.Forms.TextBox textBox4 = this.txtFromBatch;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtFromBatch.TabIndex = 5;
		this.txtFromBatch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkAllBatch.AutoSize = true;
		this.chkAllBatch.Checked = true;
		this.chkAllBatch.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkAllBatch;
		location = new System.Drawing.Point(142, 0);
		checkBox.Location = location;
		this.chkAllBatch.Name = "chkAllBatch";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllBatch;
		size = new System.Drawing.Size(93, 17);
		checkBox2.Size = size;
		this.chkAllBatch.TabIndex = 4;
		this.chkAllBatch.Text = "All Batch Nos.";
		this.chkAllBatch.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(601, 19);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(252, 269);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 4;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstVendor.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstVendor.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstVendor.BackColor = System.Drawing.Color.Transparent;
		this.lstVendor.disableWhenChecked = false;
		this.lstVendor.HeadingLabelName = null;
		this.lstVendor.HeadingText = "Vendors";
		Candela.uiListControl obj3 = this.lstVendor;
		location = new System.Drawing.Point(343, 19);
		obj3.Location = location;
		this.lstVendor.Name = "lstVendor";
		this.lstVendor.ShopOwnerID = null;
		this.lstVendor.ShowAddNewButton = false;
		this.lstVendor.ShowFilterButton = true;
		this.lstVendor.ShowInverse = true;
		this.lstVendor.ShowMagnifierButton = false;
		this.lstVendor.ShowNoCheck = false;
		this.lstVendor.ShowResetAllButton = false;
		this.lstVendor.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstVendor;
		size = new System.Drawing.Size(252, 269);
		obj4.Size = size;
		this.lstVendor.TabIndex = 3;
		this.lstVendor.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.chkCredit);
		this.GroupBox2.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(6, 268);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(303, 68);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Mode of Payment";
		this.chkCredit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCredit;
		location = new System.Drawing.Point(185, 30);
		checkBox3.Location = location;
		this.chkCredit.Name = "chkCredit";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCredit;
		size = new System.Drawing.Size(53, 17);
		checkBox4.Size = size;
		this.chkCredit.TabIndex = 1;
		this.chkCredit.Text = "Credit";
		this.chkCredit.UseVisualStyleBackColor = true;
		this.chkCash.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCash;
		location = new System.Drawing.Point(73, 30);
		checkBox5.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCash;
		size = new System.Drawing.Size(50, 17);
		checkBox6.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.rdoReturn);
		this.GroupBox1.Controls.Add(this.rdoPurchase);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(6, 194);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(303, 68);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Transaction";
		this.rdoReturn.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoReturn;
		location = new System.Drawing.Point(185, 30);
		radioButton.Location = location;
		this.rdoReturn.Name = "rdoReturn";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoReturn;
		size = new System.Drawing.Size(57, 17);
		radioButton2.Size = size;
		this.rdoReturn.TabIndex = 1;
		this.rdoReturn.TabStop = true;
		this.rdoReturn.Text = "Return";
		this.rdoReturn.UseVisualStyleBackColor = true;
		this.rdoPurchase.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoPurchase;
		location = new System.Drawing.Point(73, 30);
		radioButton3.Location = location;
		this.rdoPurchase.Name = "rdoPurchase";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoPurchase;
		size = new System.Drawing.Size(70, 17);
		radioButton4.Size = size;
		this.rdoPurchase.TabIndex = 0;
		this.rdoPurchase.TabStop = true;
		this.rdoPurchase.Text = "Purchase";
		this.rdoPurchase.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.Label3);
		this.GroupBox5.Controls.Add(this.Label1);
		this.GroupBox5.Controls.Add(this.chkAllDate);
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		this.GroupBox5.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(6, 19);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(303, 79);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(142, 36);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(20, 13);
		label8.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "To";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(7, 35);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label10.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "From";
		this.chkAllDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkAllDate;
		location = new System.Drawing.Point(142, 0);
		checkBox7.Location = location;
		this.chkAllDate.Name = "chkAllDate";
		System.Windows.Forms.CheckBox checkBox8 = this.chkAllDate;
		size = new System.Drawing.Size(68, 17);
		checkBox8.Size = size;
		this.chkAllDate.TabIndex = 3;
		this.chkAllDate.Text = "All Dates";
		this.chkAllDate.UseVisualStyleBackColor = true;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(42, 32);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(174, 32);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(5, 3);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(469, 24);
		label12.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "F-02 GRN Invoice Wise Report";
		this.TableLayoutPanel3.ColumnCount = 2;
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.TableLayoutPanel3.Controls.Add(this.lblCount, 0, 1);
		this.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel3;
		location = new System.Drawing.Point(0, 0);
		tableLayoutPanel.Location = location;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel3;
		margin = new System.Windows.Forms.Padding(0);
		tableLayoutPanel2.Margin = margin;
		this.TableLayoutPanel3.Name = "TableLayoutPanel3";
		this.TableLayoutPanel3.RowCount = 2;
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel3 = this.TableLayoutPanel3;
		size = new System.Drawing.Size(200, 100);
		tableLayoutPanel3.Size = size;
		this.TableLayoutPanel3.TabIndex = 0;
		this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblCount.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblCount;
		location = new System.Drawing.Point(3, 20);
		label13.Location = location;
		this.lblCount.Name = "lblCount";
		System.Windows.Forms.Label label14 = this.lblCount;
		size = new System.Drawing.Size(194, 80);
		label14.Size = size;
		this.lblCount.TabIndex = 72;
		this.lblCount.Text = "Lable Text";
		this.lblCount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.uichkNot.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.uichkNot.AutoSize = true;
		this.uichkNot.Checked = true;
		this.uichkNot.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.uichkNot;
		location = new System.Drawing.Point(264, 0);
		checkBox9.Location = location;
		System.Windows.Forms.CheckBox checkBox10 = this.uichkNot;
		margin = new System.Windows.Forms.Padding(0);
		checkBox10.Margin = margin;
		this.uichkNot.Name = "uichkNot";
		System.Windows.Forms.CheckBox checkBox11 = this.uichkNot;
		size = new System.Drawing.Size(43, 17);
		checkBox11.Size = size;
		this.uichkNot.TabIndex = 71;
		this.uichkNot.Text = "Not";
		this.uichkNot.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 18;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1023, 32);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(777, 34);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(244, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 16;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.Name = "rptPurchaseAndReturn";
		this.Text = "F-02 GRN Invoice Wise Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TableLayoutPanel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			lstVendor.ListItem.DataSource = null;
			lstVendor.ListItem.DisplayMember = "Supplier Name";
			lstVendor.ListItem.ValueMember = "Supplier ID";
			lstVendor.ListItem.DataSource = new SupplierDAL().GetAll();
			DataTable all = new TaxCodesDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Tax ID"] = 0;
			dataRow["Tax Code"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbTaxCodes.DataSource = all;
			cmbTaxCodes.DisplayMember = "Tax Code";
			cmbTaxCodes.ValueMember = "Tax ID";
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (lstVendor.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstVendor.ListItem.Focus();
				return false;
			}
			if (!chkAllDate.Checked && DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (!chkAllBatch.Checked)
			{
				if ((Operators.CompareString(txtToBatch.Text, "", TextCompare: false) == 0) | (Operators.CompareString(txtFromBatch.Text, "", TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmBtchAndToBtchCanNotBeNull"));
					txtFromBatch.Focus();
					return false;
				}
				if (Conversions.ToInteger(txtToBatch.Text) < Conversions.ToInteger(txtFromBatch.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmBtchMustLesThnToBtch"));
					chkAllBatch.Focus();
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		string text = ((chkCash.Checked & !chkCredit.Checked) ? "Cash" : ((!(!chkCash.Checked & chkCredit.Checked)) ? "Both" : "Credit"));
		string commandText;
		if (Operators.CompareString(Condition, "btnGenerateReport", TextCompare: false) != 0)
		{
			commandText = "exec spDiscountedPricesWithoutShop '" + Conversions.ToString(DateTime.Now.Date) + "'";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		}
		commandText = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0) ? " SELECT      invoice_date as [transaction_date] , tblProductionInventory.Batch_No, tblProductionInventory.shop_id, tblDefShops.shop_name AS shop, tblProductionInventory.Product_Item_ID, case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code + ' [ ' + tblDefProducts.item_name + ' ] ' else tblDefProducts.Product_number + ' [ ' + tblDefProducts.item_name + ' ] '   end AS BarCode, Product_Unit_Price,Gross_Unit_Price, isnull(Product_Discount_amount,0) as Product_Discount_amount, isnull(Sale_Tax_Amount,0)As Sale_Tax_Amount," : " SELECT     invoice_date as [transaction_date], tblProductionInventory.Batch_No, tblProductionInventory.shop_id, tblDefShops.shop_name AS shop, tblProductionInventory.Product_Item_ID, tblDefProducts.Product_number + ' [ ' + tblDefProducts.item_name + ' ] '   AS BarCode,Product_Unit_Price,Gross_Unit_Price, Product_Discount_amount, Sale_Tax_Amount,");
		if (rdoPurchase.Checked)
		{
			commandText += "   tblDefProducts.item_name AS productname, tblDefSizes.field_name AS sizename, tblDefCombinitions.field_name AS combname,                tblProductionInventory.transfer_quantity, tblProductionInventory.Purchase_qty,tblProductionInventory.Product_Sampling +tblProductionInventory.Product_Scheme as FOC,tblProductionInventory.Purchase_Factor, tblProductionInventory.comments,               tblProductionInventory.product_batch_no, tblProductionInventory.expiry_date, tblProductionInventory.product_ref_no, tblSupplierInvoice.invoice_no,                tblDefSuppliers.field_name AS vendor_name, tblSupplierInvoice.payment_mode, tblProductionInventory.price  AS SaleRate, tblSupplierInvoice.adjustment_amount As AdjustmentAmount,tblSupplierInvoice.sales_tax as SaleTax,tblSupplierInvoice.LoadingExp,tblSupplierInvoice.FreightExp,tblSupplierInvoice.OtherExp ,tblproductioninventory.price  - tblDiscountedPriceWithoutShop.DiscountedPrice AS [Retail_Discount]    FROM         tblProductItem INNER JOIN               tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN               tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN            tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN               tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN               tblDefShops ON tblProductionInventory.shop_id = tblDefShops.shop_id INNER JOIN               tblSupplierInvoice ON tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no             AND tblProductionInventory.shop_id = tblSupplierInvoice.shop_id LEFT OUTER JOIN              tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id left outer join tblDiscountedPriceWithoutShop on tblDiscountedPriceWithoutShop.ProductItemID = tblproductitem.product_item_id   WHERE (tblProductionInventory.batch_type = 'Purchase') And(invoice_no <> 'ClosingInv' ) ";
			if (lstShopInfo.SelectedIDs.Length > 0)
			{
				commandText = commandText + " AND tblDefShops.shop_id in ( " + lstShopInfo.SelectedIDs + ")";
			}
			if (Strings.Len(strVendorID) != 0)
			{
				commandText = commandText + " AND (tblDefSuppliers.supplier_id IN (" + strVendorID + "))";
			}
			if (Operators.CompareString(text, "Both", TextCompare: false) != 0)
			{
				commandText = commandText + " AND ( tblSupplierInvoice.payment_mode = '" + text + "')";
			}
			if (!chkAllDate.Checked)
			{
				commandText = commandText + " And invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Operators.ConditionalCompareObjectGreater(cmbTaxCodes.SelectedValue, 0, TextCompare: false))
			{
				commandText = Conversions.ToString(Operators.ConcatenateObject(commandText + " AND tblProductionInventory.TaxCodeID= ", cmbTaxCodes.SelectedValue));
			}
		}
		else if (rdoReturn.Checked)
		{
			commandText = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0) ? " SELECT    Return_date as [transaction_date], tblProductionInventory.Batch_No, tblProductionInventory.shop_id, tblDefShops.shop_name AS shop,tblProductionInventory.Product_Item_ID, case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code + ' [ ' + tblDefProducts.item_name + ' ] ' else tblDefProducts.Product_number + ' [ ' + tblDefProducts.item_name + ' ] '  end  AS BarCode, tblProductionInventory.Product_Unit_Price, tblProductionInventory.Gross_Unit_Price, " : " SELECT     Return_date  as [transaction_date] , tblProductionInventory.Batch_No, tblProductionInventory.shop_id, tblDefShops.shop_name AS shop,tblProductionInventory.Product_Item_ID,  tblDefProducts.Product_number + ' [ ' + tblDefProducts.item_name + ' ] '  AS BarCode, tblProductionInventory.Product_Unit_Price, tblProductionInventory.Gross_Unit_Price, ");
			commandText += " isnull(tblProductionInventory.Product_Discount_amount,0) as Product_Discount_amount, Isnull(tblProductionInventory.Sale_Tax_Amount,0) as Sale_Tax_Amount, tblDefProducts.item_name AS productname,                    tblDefSizes.field_name AS sizename, tblDefCombinitions.field_name AS combname, Abs(isnull(tblProductionInventory.transfer_quantity,0)) as transfer_quantity, isnull(tblProductionInventory.Product_Sampling,0) + isnull(tblProductionInventory.Product_Scheme,0) as FOC,tblProductionInventory.Purchase_Factor,                    tblProductionInventory.comments, tblProductionInventory.product_batch_no, tblProductionInventory.expiry_date,                     tblProductionInventory.product_ref_no, tblSuppPurchaseReturn.return_no AS invoice_no ,tblDefSuppliers.field_name AS vendor_name , 'Credit' As payment_mode,                      tblProductionInventory.price  AS SaleRate ,Abs(tblProductionInventory.transfer_quantity)/Purchase_factor As Purchase_qty,0 As AdjustmentAmount,0 as SaleTax, 0 as LoadingExp, 0 as FreightExp,0 as OtherExp FROM                              tblProductItem INNER JOIN                     tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                     tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                    tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN                     tblDefShops ON tblProductionInventory.shop_id = tblDefShops.shop_id INNER JOIN tblSuppPurchaseReturn on                 tblSuppPurchaseReturn.return_batchno = tblProductionInventory.Batch_No                   AND tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id LEFT OUTER JOIN                   tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE  (tblProductionInventory.batch_type = 'Return') ";
			if (lstShopInfo.SelectedIDs.Length > 0)
			{
				commandText = commandText + " AND tblDefShops.shop_id in ( " + lstShopInfo.SelectedIDs + ")";
			}
			if (Strings.Len(strVendorID) != 0)
			{
				commandText = commandText + " AND (tblDefSuppliers.supplier_id IN (" + strVendorID + "))";
			}
			if (!chkAllDate.Checked)
			{
				commandText = commandText + " And (Return_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd 23:59:59") + "') ";
			}
			if (Operators.ConditionalCompareObjectGreater(cmbTaxCodes.SelectedValue, 0, TextCompare: false))
			{
				commandText = Conversions.ToString(Operators.ConcatenateObject(commandText + " AND tblProductionInventory.TaxCodeID= ", cmbTaxCodes.SelectedValue));
			}
		}
		if (!chkAllBatch.Checked & (Operators.CompareString(txtToBatch.Text, "", TextCompare: false) != 0) & (Operators.CompareString(txtFromBatch.Text, "", TextCompare: false) != 0))
		{
			commandText = commandText + " And tblProductionInventory.Batch_No between  " + Conversions.ToString(Conversions.ToInteger(txtFromBatch.Text)) + "  and  " + Conversions.ToString(Conversions.ToInteger(txtToBatch.Text)) + "";
		}
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		dataTable = dALReports.GetDataTable(commandText);
		commandText = "CREATE VIEW vwPurchaseInvoice As \r\n" + commandText;
		if (dALReports.ExecuteQuery(commandText))
		{
			if (dataTable.Rows.Count > 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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
		DataTable dataTable = new DataTable();
		dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()];
		if (dataTable.Rows.Count == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDefNewLineItems"));
			Close();
		}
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

	public string FunAddReportCriteria()
	{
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ReportParameter(string ReportName)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		hashtable.Add("ReportPath", "\\Purchase\\" + ReportName);
		hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		if (chkAllDate.Checked)
		{
			hashtable.Add("StrDate", "");
			hashtable.Add("EndDate", "");
		}
		else
		{
			object instance = dtpFromDate.Value;
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object obj = NewLateBinding.LateGet(instance, null, "ToString", arguments, null, null, array2);
			if (array2[0])
			{
				global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
			}
			hashtable.Add("StrDate", RuntimeHelpers.GetObjectValue(obj));
			object instance2 = dtpToDate.Value;
			object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
			object[] arguments2 = array3;
			array2 = new bool[1] { true };
			object obj2 = NewLateBinding.LateGet(instance2, null, "ToString", arguments2, null, null, array2);
			if (array2[0])
			{
				global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
			}
			hashtable.Add("EndDate", RuntimeHelpers.GetObjectValue(obj2));
		}
		if (rdoPurchase.Checked)
		{
			hashtable.Add("Strret", "Purchase");
		}
		else
		{
			hashtable.Add("Strret", "Return");
		}
		hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
		hashtable.Add("AmountRound", Conversion.Val(global::Utility.Utility.gintAmountRound));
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
		hashtable.Add("IsCostUser", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.IsCostUser, true, false)));
		string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
		hashtable.Add("ShowHeader", Conversions.ToString(Interaction.IIf(Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0, true, systemConfigurationValue)));
		hashtable.Add("BypassFOCTax", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)));
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		if (!IsValidate())
		{
			return;
		}
		string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwPurchaseInvoice]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwPurchaseInvoice]";
		DALReports dALReports = new DALReports();
		if (!dALReports.ExecuteQuery(strSql))
		{
			return;
		}
		if (Save(button.Name))
		{
			if (Operators.CompareString(button.Name, "btnGenerateReport", TextCompare: false) == 0)
			{
				ReportParameter("rptPurchaseInvoice.rpt");
			}
			else
			{
				ReportParameter("rptPurchaseInvoiceLandScape.rpt");
			}
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Label2.Text;
			rptViewer2.Show();
		}
		else
		{
			Interaction.MsgBox("Record Does Not Exist For Selected Criteria");
		}
	}

	private void rptShopSalePosition_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void rptShopSalePosition_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			FillCombos();
			lstShopInfo.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			rdoPurchase.Checked = true;
			UiCtrlReportTemplate1.ConfigureControl();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
			if (lstVendor.ListItem.Items.Count > 0)
			{
				lstVendor.ListItem.SelectedIndex = 0;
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

	private void rptShopSalePosition_Resize(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstVendor.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count < uiListControl2.ListItem.Items.Count)
				{
					strVendorID = e.IDs;
				}
				else
				{
					strVendorID = string.Empty;
				}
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
		Close();
	}

	private void chkAllDate_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAllDate.Checked)
		{
			dtpFromDate.Enabled = false;
			dtpToDate.Enabled = false;
		}
		else
		{
			dtpFromDate.Enabled = true;
			dtpToDate.Enabled = true;
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				rdoPurchase.Checked = true;
				chkAllDate.Checked = false;
				chkCash.Checked = false;
				chkCredit.Checked = false;
				lstVendor.DeSelect();
			}
			else
			{
				chkAllDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkAllDate.Name)["Key_Values"]);
				rdoPurchase.Checked = Conversions.ToBoolean(tbl.Rows.Find(rdoPurchase.Name)["Key_Values"]);
				rdoReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(rdoReturn.Name)["Key_Values"]);
				chkCash.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCash.Name)["Key_Values"]);
				chkCredit.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCredit.Name)["Key_Values"]);
				lstVendor.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstVendor.Name)["Key_Values"]));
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

	private void rdoReturn_CheckedChanged(object sender, EventArgs e)
	{
		chkCash.Checked = false;
		chkCredit.Checked = false;
		chkCash.Enabled = !rdoReturn.Checked;
		chkCredit.Enabled = !rdoReturn.Checked;
	}

	private void rdoPurchase_CheckedChanged(object sender, EventArgs e)
	{
		chkCash.Checked = false;
		chkCredit.Checked = false;
		chkCash.Enabled = !rdoReturn.Checked;
		chkCredit.Enabled = !rdoReturn.Checked;
	}

	private void chkAllBatch_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAllBatch.Checked)
		{
			txtToBatch.Enabled = false;
			txtFromBatch.Enabled = false;
		}
		else
		{
			txtToBatch.Enabled = true;
			txtFromBatch.Enabled = true;
		}
	}

	private void txtToBatch_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}
}
