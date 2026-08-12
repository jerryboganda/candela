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
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptCustomerLedger : Form, IGeneral, IReportsInterface
{
	public enum EnumGrid
	{
		VDate,
		VType,
		StoreCode,
		PayMode,
		RefNo,
		Description,
		Purchasing,
		Payment,
		Balance,
		Opening,
		MemNo,
		MemName,
		ShopID,
		MemID,
		Type,
		Customer_Code
	}

	public enum EnumGridDetail
	{
		RefNo,
		SaleDate,
		ShopID,
		MemberID,
		Code,
		Name,
		SizeName,
		ColorName,
		Price,
		Qty,
		GrossTotal,
		Discount,
		Tax,
		NetTotal,
		Type
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpLedger")]
	private GroupBox _grpLedger;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("btnPrintA4")]
	private Button _btnPrintA4;

	[AccessedThroughProperty("tabpgResult")]
	private TabPage _tabpgResult;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("chkItemDetail")]
	private CheckBox _chkItemDetail;

	[AccessedThroughProperty("chkDescription")]
	private CheckBox _chkDescription;

	[AccessedThroughProperty("btnPrint3inch")]
	private Button _btnPrint3inch;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private ToolTip tooltip;

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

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

	internal virtual GroupBox grpLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLedger = value;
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

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual GroupBox grpDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateRange = value;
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

	internal virtual Button btnPrintA4
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintA4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnPrintA4 != null)
			{
				_btnPrintA4.Click -= value2;
			}
			_btnPrintA4 = value;
			if (_btnPrintA4 != null)
			{
				_btnPrintA4.Click += value2;
			}
		}
	}

	internal virtual TabPage tabpgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgResult = value;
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
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged -= value2;
			}
			_chkProductDetail = value;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged += value2;
			}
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual CheckBox chkItemDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkItemDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkItemDetail = value;
		}
	}

	internal virtual CheckBox chkDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDescription = value;
		}
	}

	internal virtual Button btnPrint3inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint3inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnPrint3inch != null)
			{
				_btnPrint3inch.Click -= value2;
			}
			_btnPrint3inch = value;
			if (_btnPrint3inch != null)
			{
				_btnPrint3inch.Click += value2;
			}
		}
	}

	public rptCustomerLedger()
	{
		base.FormClosing += rptCustomerLedger_FormClosing;
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
		base.Resize += rptShopSalePosition_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		tooltip = new ToolTip();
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.chkDescription = new System.Windows.Forms.CheckBox();
		this.btnPrint3inch = new System.Windows.Forms.Button();
		this.chkItemDetail = new System.Windows.Forms.CheckBox();
		this.btnPrintA4 = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpLedger = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblName = new System.Windows.Forms.Label();
		this.tabpgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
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
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.grpLedger.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.tabpgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(565, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "A-03 Customer Ledger Report";
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabDayWiseSalesReport.Controls.Add(this.tabpgResult);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(2, 27);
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
		size = new System.Drawing.Size(1024, 525);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 1;
		this.TabPgCriteria.Controls.Add(this.Panel3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpLedger);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.chkDescription);
		this.Panel3.Controls.Add(this.btnPrint3inch);
		this.Panel3.Controls.Add(this.chkItemDetail);
		this.Panel3.Controls.Add(this.btnPrintA4);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(462, 444);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(399, 51);
		panel2.Size = size;
		this.Panel3.TabIndex = 19;
		this.chkDescription.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDescription;
		location = new System.Drawing.Point(35, 15);
		checkBox.Location = location;
		this.chkDescription.Name = "chkDescription";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDescription;
		size = new System.Drawing.Size(109, 17);
		checkBox2.Size = size;
		this.chkDescription.TabIndex = 21;
		this.chkDescription.Text = "Show Description";
		this.chkDescription.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnPrint3inch;
		location = new System.Drawing.Point(147, 1);
		button.Location = location;
		this.btnPrint3inch.Name = "btnPrint3inch";
		System.Windows.Forms.Button button2 = this.btnPrint3inch;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnPrint3inch.TabIndex = 20;
		this.btnPrint3inch.Tag = "HideText";
		this.btnPrint3inch.UseVisualStyleBackColor = true;
		this.chkItemDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkItemDetail;
		location = new System.Drawing.Point(235, 15);
		checkBox3.Location = location;
		this.chkItemDetail.Name = "chkItemDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkItemDetail;
		size = new System.Drawing.Size(106, 17);
		checkBox4.Size = size;
		this.chkItemDetail.TabIndex = 19;
		this.chkItemDetail.Text = "Show Item Detail";
		this.chkItemDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrintA4;
		location = new System.Drawing.Point(343, 1);
		button3.Location = location;
		this.btnPrintA4.Name = "btnPrintA4";
		System.Windows.Forms.Button button4 = this.btnPrintA4;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrintA4.TabIndex = 18;
		this.btnPrintA4.Tag = "HideText";
		this.btnPrintA4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnGenerateReport;
		location = new System.Drawing.Point(864, 448);
		button5.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button6 = this.btnGenerateReport;
		size = new System.Drawing.Size(147, 48);
		button6.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpLedger.BackColor = System.Drawing.SystemColors.Control;
		this.grpLedger.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBox = this.grpLedger;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.grpLedger.Name = "grpLedger";
		System.Windows.Forms.GroupBox groupBox2 = this.grpLedger;
		size = new System.Drawing.Size(1008, 439);
		groupBox2.Size = size;
		this.grpLedger.TabIndex = 0;
		this.grpLedger.TabStop = false;
		this.grpLedger.Text = "Ledger";
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox1.Controls.Add(this.grpDateRange);
		this.GroupBox1.Controls.Add(this.lblName);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 19);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(354, 106);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.Label1);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(6, 41);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(335, 43);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 3;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(186, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(162, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(12, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.Label label5 = this.lblName;
		location = new System.Drawing.Point(12, 10);
		label5.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label6 = this.lblName;
		size = new System.Drawing.Size(58, 15);
		label6.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Customer";
		this.tabpgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.tabpgResult;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgResult.Name = "tabpgResult";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgResult;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgResult;
		size = new System.Drawing.Size(1016, 499);
		tabPage3.Size = size;
		this.tabpgResult.TabIndex = 1;
		this.tabpgResult.Text = "Results";
		this.tabpgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(6, 7);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 482);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(987, 426);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.chkProductDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductDetail;
		location = new System.Drawing.Point(902, 27);
		checkBox5.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox6.Size = size;
		this.chkProductDetail.TabIndex = 4;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(-1, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1026, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 17;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 16;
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
		this.btnFirst.TabIndex = 7;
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
		this.btnCancel.TabIndex = 15;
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
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 14;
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
		this.btnNext.TabIndex = 9;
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
		this.btnUpdate.TabIndex = 13;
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
		this.btnLast.TabIndex = 10;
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
		this.btnSave.TabIndex = 12;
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
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel6 = this.Panel2;
		location = new System.Drawing.Point(3, 2);
		panel6.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel7 = this.Panel2;
		size = new System.Drawing.Size(1017, 25);
		panel7.Size = size;
		this.Panel2.TabIndex = 18;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(752, 28);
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
		size = new System.Drawing.Size(268, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj2.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(76, 10);
		obj3.Location = location;
		this.UiCtrlCustomerCode.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.Mobile_Network = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		this.UiCtrlCustomerCode.NICNO = null;
		this.UiCtrlCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(175, 20);
		obj4.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 2;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(888, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.KeyPreview = true;
		this.Name = "rptCustomerLedger";
		this.Text = "A-03 Customer Ledger Report";
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.grpLedger.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.tabpgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.AllowEdit = InheritableBoolean.False;
			grdAllRecords.AllowDelete = InheritableBoolean.False;
			grdAllRecords.FilterMode = FilterMode.Automatic;
			grdAllRecords.FilterRowInfoText = "Search here....";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[14].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].TableHeader = InheritableBoolean.True;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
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
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()]).Copy();
			DataRow dataRow = dataTable.NewRow();
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			object value = 1;
			dataRow["Customer Name"] = "-Select-";
			dataRow["Customer No"] = "-Select-";
			dataRow["Allow Credit"] = "True";
			dataRow["Shop ID"] = shopID;
			dataTable.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Interaction.IIf(shopID > 0, Operators.ConcatenateObject("[Shop ID] =" + Conversions.ToString(shopID), Interaction.IIf(Conversions.ToBoolean(value), " AND [Allow Credit]= 1", "")), RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(value), " [Allow Credit]= True", "")))));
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
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectValidCustomer"));
				UiCtrlCustomerCode.txtCustomerCode.Focus();
				return false;
			}
			if (!Information.IsDate(dtpFromDate.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFromDateValidation"));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
				}
				dtpFromDate.Focus();
				return false;
			}
			if (!Information.IsDate(dtpToDate.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateValidation"));
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
				dtpToDate.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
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
		try
		{
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
		try
		{
			btnPrintA4.Text = string.Empty;
			btnPrintA4.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
			btnPrintA4.ImageKey = "Print";
			btnPrint3inch.Text = string.Empty;
			btnPrint3inch.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
			btnPrint3inch.ImageKey = "Print";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Account Reports\\RptCustomerReport.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("strDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
			hashtable.Add("EndDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("CustomerCode", UiCtrlCustomerCode.txtCustomerCode.Text);
			hashtable.Add("SFrom", Strings.Format(dtpFromDate.Value, "yyyy-MM-dd 00:00:00"));
			hashtable.Add("STo", Strings.Format(dtpToDate.Value, "yyyy-MM-dd 23:59:59"));
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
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
			hashtable.Add("ShowItemDetail", chkItemDetail.Checked);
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

	public void FunAddReportPramaters3inch()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Company_Address");
			object systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name");
			if (string.IsNullOrEmpty(Conversions.ToString(systemConfigurationValue)))
			{
				hashtable.Add("StrCompanyAddress", " ");
			}
			else
			{
				hashtable.Add("StrCompanyAddress", RuntimeHelpers.GetObjectValue(systemConfigurationValue));
			}
			if (string.IsNullOrEmpty(Conversions.ToString(systemConfigurationValue2)))
			{
				hashtable.Add("StrCompanyName", " ");
			}
			else
			{
				hashtable.Add("StrCompanyName", RuntimeHelpers.GetObjectValue(systemConfigurationValue2));
			}
			hashtable.Add("strDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
			hashtable.Add("EndDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("CustomerCode", UiCtrlCustomerCode.txtCustomerCode.Text);
			hashtable.Add("SFrom", Strings.Format(dtpFromDate.Value, "yyyy-MM-dd 00:00:00"));
			hashtable.Add("STo", Strings.Format(dtpToDate.Value, "yyyy-MM-dd 23:59:59"));
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ShowInvoiceHeader").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			hashtable.Add("ShowDescription", chkDescription.Checked);
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "CustomerLedger3inch";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Button button = (Button)sender;
			proLedgerReport();
			bool flag = GoForSelectionCriteria();
			if (Operators.CompareString(button.Name, btnPrintA4.Name, TextCompare: false) == 0)
			{
				if (flag)
				{
					FunAddReportPramaters();
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
			}
			else if (Operators.CompareString(button.Name, btnPrint3inch.Name, TextCompare: false) == 0)
			{
				if (flag)
				{
					FunAddReportPramaters3inch();
				}
			}
			else
			{
				if (Operators.CompareString(button.Name, btnGenerateReport.Name, TextCompare: false) != 0 || !flag)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT     convert(datetime,Convert(varchar, left(vwCustomerAccountLedger.voucher_date,11),102),102) [V Date], vwCustomerAccountLedger.voucher_type [V Type], vwCustomerAccountLedger.Store , vwCustomerAccountLedger.Payment_mode [Pay Mode], ");
				stringBuilder.AppendLine(" vwCustomerAccountLedger.Reference [Ref. No],  vwCustomerAccountLedger.description [Decription], vwCustomerAccountLedger.debit_amount [Purchaing], vwCustomerAccountLedger.credit_amount [Payment],  ");
				stringBuilder.AppendLine(" isnull(vwCustomerAccountLedger.Balance,0) + isnull(vwCustomerOpeningBalance.Opening,0) as Balance, vwCustomerOpeningBalance.Opening, tblMemberInfo.member_no, tblMemberInfo.member_name,  ");
				stringBuilder.AppendLine(" tblMemberInfo.shop_id, tblMemberInfo.member_id ,");
				stringBuilder.AppendLine(" case when(vwCustomerAccountLedger.voucher_type = 'Purchase') then 1 else case when( vwCustomerAccountLedger.voucher_type = 'Receipt') then 2 else 3 end end as Type");
				stringBuilder.AppendLine(" ,vwCustomerAccountLedger.Customer_code ");
				stringBuilder.AppendLine(" FROM         vwCustomerAccountLedger AS vwCustomerAccountLedger RIGHT OUTER JOIN ");
				stringBuilder.AppendLine("   vwCustomerOpeningBalance AS vwCustomerOpeningBalance ON  ");
				stringBuilder.AppendLine(" vwCustomerAccountLedger.member_id = vwCustomerOpeningBalance.member_id AND  ");
				stringBuilder.AppendLine(" vwCustomerAccountLedger.shop_id = vwCustomerOpeningBalance.shop_id INNER JOIN ");
				stringBuilder.AppendLine(" tblMemberInfo AS tblMemberInfo ON vwCustomerOpeningBalance.member_id = tblMemberInfo.member_id AND  ");
				stringBuilder.AppendLine(" vwCustomerOpeningBalance.shop_id = tblMemberInfo.shop_id ");
				stringBuilder.AppendLine(" order by  vwCustomerAccountLedger.voucher_date asc, vwCustomerAccountLedger.Reference asc ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable.TableName = "Customer Ledger";
				if (dataTable.Rows.Count != 0)
				{
					double result = 0.0;
					double.TryParse(dataTable.Rows[0]["Opening"].ToString(), out result);
					DataRow dataRow = dataTable.NewRow();
					dataRow[5] = Operators.ConcatenateObject("Opening Balance >> ", NewLateBinding.LateGet(result, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
					dataRow[8] = result;
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT    convert(nvarchar(50), tblSales.sale_id) as invoice_no, tblSales.membershopid as shop_id, tblSales.member_id, CONVERT(datetime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) as SaleDate ,  ");
				stringBuilder.AppendLine(" case when(tblDefLineItems.IsAssortmentEnabled = 0) then  tblDefProducts.Product_code else tblDefProducts.Product_code + '-'+ tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end as [Product Code], ");
				stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name],  tblDefSizes.field_name [Size Name],  ");
				stringBuilder.AppendLine(" tblDefCombinitions.field_name AS [Color Name], tblSalesLineItems.Unit_price Price, tblSalesLineItems.qty Qty,  ");
				stringBuilder.AppendLine(" qty * Unit_Price  as [Gross Total], ((tblSalesLineItems.product_discount_amount * tblsaleslineitems.qty)+  (tblSalesLineItems.mem_discount_amount* tblsaleslineitems.qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) - tblSalesLineItems.product_adj_Discount + tblSalesLineItems.product_mkt_Discount) as Discount, (vatchargedPerunit * qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) as Tax , (qty * Unit_Price) - ((tblSalesLineItems.product_discount_amount * qty) +  (tblSalesLineItems.mem_discount_amount* qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) - tblSalesLineItems.product_adj_Discount + tblSalesLineItems.product_mkt_Discount) + (vatchargedPerunit * qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) as [Net Total] , 1 as Type ");
				stringBuilder.AppendLine(" FROM         tblSales INNER JOIN ");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ");
				stringBuilder.AppendLine(" WHERE     tblSales.sale_date BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59'   ");
				stringBuilder.AppendLine(" and tblSales.member_id is not null  ");
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable2.TableName = "Purchase Detail";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] parentColumns = new DataColumn[5]
				{
					dataTable.Columns["shop_id"],
					dataTable.Columns["Member_iD"],
					dataTable.Columns["V Date"],
					dataTable.Columns["Type"],
					dataTable.Columns["Ref. No"]
				};
				DataColumn[] childColumns = new DataColumn[5]
				{
					dataTable2.Columns["shop_id"],
					dataTable2.Columns["Member_iD"],
					dataTable2.Columns["SaleDate"],
					dataTable2.Columns["Type"],
					dataTable2.Columns["invoice_no"]
				};
				dataSet.Relations.Add("Purchase Detail", parentColumns, childColumns, createConstraints: false);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				ApplyGridSettings();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				if (dataTable.Rows.Count > 1)
				{
					TextBox txtGridTitle = UiCtrlGridBar1.txtGridTitle;
					string left = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Customer Ledger: " + dataTable.Rows[1][11].ToString(), "  ( "), dataTable.Rows[1][10].ToString()), " ) "), "\r\n"), "  From ");
					object instance = dtpFromDate.Value.Date;
					object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
					bool[] array2 = new bool[1] { true };
					object right = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
					if (array2[0])
					{
						global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
					}
					object left2 = Operators.ConcatenateObject(Operators.ConcatenateObject(left, right), " to ");
					object instance2 = dtpToDate.Value.Date;
					object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
					bool[] array4 = new bool[1] { true };
					object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array3, null, null, array4);
					if (array4[0])
					{
						global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(left2, right2));
				}
				TabDayWiseSalesReport.SelectedTab = tabpgResult;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void proLedgerReport()
	{
		try
		{
			string text = UiCtrlCustomerCode.txtCustomerCode.Text;
			DALReports dALReports = new DALReports();
			string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tblCustomerAccountLedger]') and OBJECTPROPERTY(id, N'IsUserTable') = 1 ";
			DataTable dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				strSql = "";
				strSql = " drop table  tblCustomerAccountLedger ";
				dALReports.ExecuteQuery(strSql);
			}
			CustomerAccountClosingDAL customerAccountClosingDAL = new CustomerAccountClosingDAL();
			DateTime firstOpeningDate = CustomerAccountClosingDAL.GetFirstOpeningDate(UiCtrlCustomerCode.CustomerID, UiCtrlCustomerCode.SelectedCustomerShopID);
			if (DateTime.Compare(Conversions.ToDate(Strings.Format(firstOpeningDate, "dd/MMM/yyyy")), Conversions.ToDate(Strings.Format(dtpFromDate.Value, "dd/MMM/yyyy"))) >= 0)
			{
				dtpFromDate.Value = firstOpeningDate.AddDays(1.0);
			}
			strSql = "";
			strSql = strSql + "  select Derived.* INTO tblCustomerAccountLedger  from   (SELECT   tblMemberClosing.member_id, tblMemberInfo.Shop_id,tblMemberInfo.member_no, tblMemberInfo.member_name, closing_date AS voucher_date, 'Opening' AS voucher_type, null AS reference, '' AS payment_mode, '' AS description,  case when (isnull(closing_balance,0) > 0) then isnull(closing_balance,0) else 0 end as Debit_amount, Case when (isnull(closing_balance,0) < 0) then ABS(isnull(closing_balance,0)) else 0 End as Credit_amount,convert(numeric(19,4),0.0000) as Balance,'" + text + "' as [Customer_Code], 0 as TransactionStoreID    FROM        tblMemberClosing, tblMemberInfo  WHERE     (tblMemberInfo.member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "' ) and (tblMemberInfo.shop_id = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "' ) AND (member_closing_id =  (SELECT     MAX(member_closing_id) AS last_closing_id  FROM          tblMemberClosing  WHERE      (member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "') and  (Shop_id = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "'))) and 1=0  UNION  SELECT tblSales.member_id,  tblMemberInfo.Shop_id,tblMemberInfo.member_no, tblMemberInfo.member_name, tblSales.sale_date AS voucher_date,  'Purchase' AS voucher_type,  CONVERT(varchar,tblSales.sale_id) AS reference, 'Credit' AS payment_mode,  tblSales.adjustment_comments AS description, tblSales.nt_amount AS debit_amount,  (tblSales.nt_amount-tblSales.CreditAmount) AS credit_amount,0 as Balance,'" + text + "' as [Customer_Code], tblsales.shop_Id as  TransactionStoreID   FROM  tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  AND  tblSales.MemberShopid = tblMemberInfo.shop_id  WHERE  (tblSales.member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "' ) and (tblSales.MemberShopid = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "') AND (tblSales.isCreditSale = '1')   and tblSales.sale_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dtpToDate.Value, "dd-MMM-yyyy") + " 23:59:59'  UNION  SELECT     tblSales.member_id,  tblMemberInfo.Shop_id,tblMemberInfo.member_no, tblMemberInfo.member_name, tblSales.sale_date AS  voucher_date, 'Receipt' AS voucher_type,  convert(varchar, tblSales.sale_id) AS Referance, 'Cash' AS payment_mode,  tblSales.adjustment_comments AS description, 0 AS debit_amount,  tblSales.NT_amount AS credit_amount,0 as Balance,'" + text + "' as [Customer_Code], tblsales.shop_Id as  TransactionStoreID  FROM tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND  tblSales.MemberShopid = tblMemberInfo.shop_id   WHERE     (tblSales.member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "') and  (tblSales.MemberShopid = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "')  AND (tblSales.isCreditSale   IS NULL or tblSales.isCreditSale = '0')  and  tblSales.sale_date  between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'  UNION  SELECT tblSales.member_id, tblMemberInfo.Shop_id, tblMemberInfo.member_no  , tblMemberInfo.member_name, tblSales.sale_date AS voucher_date, 'Purchase' AS voucher_type,  convert(varchar, tblSales.sale_id) AS Referance, 'Cash' AS payment_mode, tblSales.adjustment_comments  AS description, tblSales.NT_amount AS debit_amount,   0 AS credit_amount ,0 as Balance,'" + text + "' as [Customer_code], tblsales.shop_Id as  TransactionStoreID  FROM   tblSales INNER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND  tblSales.MemberShopid = tblMemberInfo.shop_id  WHERE     (tblSales.member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "' ) and  (tblSales.MemberShopid = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "')  AND (tblSales.isCreditSale  IS NULL or tblSales.isCreditSale = '0') and  tblSales.sale_date  between '" + Strings.Format(dtpFromDate.Value, "dd-MMM-yyyy") + " 00:00:00' and '" + Strings.Format(dtpToDate.Value, "dd-MMM-yyyy") + " 23:59:59'  UNION  SELECT     tblMemberInfo.member_id,  tblMemberInfo.Shop_id,tblMemberInfo.member_no, tblMemberInfo.member_name,  tblMemberReceipts.transaction_date AS voucher_date,   Case tblMemberReceipts.transaction_type   when 'CustReceipt' then 'Receipt'   when 'CustPayment' then 'Payment' end AS voucher_type,    Convert( varchar,tblMemberReceipts.receipt_no) AS Referance, tblPaymentType.payment_type AS payment_mode,   tblMemberReceipts.comments AS description,   Case tblMemberReceipts.transaction_type   when 'CustPayment'  then tblMemberReceipts.amount   when 'CustReceipt' then 0  end  as  debit_amount,    Case tblMemberReceipts.transaction_type   when 'CustReceipt' then tblMemberReceipts.amount    when 'CustPayment' then 0 end as  credit_amount   ,0 as Balance,'" + text + "' as [Customer_Code] , tblMemberReceipts.Shop_ID  as TransactionStoreID   FROM  tblPaymentType INNER JOIN  tblMemberReceipts ON tblPaymentType.payment_type_id = tblMemberReceipts.payment_type_id INNER JOIN  tblMemberInfo ON tblMemberReceipts.member_id = tblMemberInfo.member_id    AND dbo.tblMemberReceipts.MemberShop_id = dbo.tblMemberInfo.shop_id WHERE      (dbo.tblMemberInfo.member_id = '" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "'  )  and (dbo.tblMemberInfo.Shop_id = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "'  )    and  tblMemberReceipts.transaction_date  between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' )   Derived ORDER BY voucher_date, reference asc  ";
			dALReports.ExecuteQuery(strSql);
			strSql = "";
			strSql = " update tblCustomerAccountLedger set Balance = 0 ";
			dALReports.ExecuteQuery(strSql);
			strSql = "";
			strSql = " Declare @mybalance FLOAT  ";
			strSql += " set @mybalance = 0 ";
			strSql += " update tblCustomerAccountLedger set @mybalance = (@mybalance + debit_amount - credit_amount),Balance = @mybalance ";
			dALReports.ExecuteQuery(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool GoForSelectionCriteria()
	{
		bool result = default(bool);
		try
		{
			DALReports dALReports = new DALReports();
			DataTable dataTable = new DataTable();
			string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[vwCustomerAccountLedger]') and OBJECTPROPERTY(id, N'IsView') = 1 ";
			dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = "CREATE VIEW dbo.vwCustomerAccountLedger as ";
				strSql += "  SELECT     TOP 100 PERCENT   member_id,tblCustomerAccountLedger.shop_id, member_no, member_name, voucher_date, voucher_type, isnull(tbldefshops.Shop_code, '') as [Store], Reference, Payment_mode, description, debit_amount, credit_amount,";
				strSql += "  Balance,(SELECT    config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'Invoice_Company_Name')) As COMPANYNAME,";
				strSql += " (SELECT     config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'company_address')) AS ADDRESS";
				strSql += " ,Customer_code ";
				strSql += "  From dbo.tblCustomerAccountLedger left outer join tbldefShops on tbldefShops.Shop_Id = tblCustomerAccountLedger.TransactionStoreID ";
				strSql = strSql + " where  voucher_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
				strSql += " ORDER BY voucher_date";
				strSql += " , Reference";
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = "Alter view vwCustomerAccountLedger as ";
				strSql += "   SELECT     TOP 100 PERCENT   member_id, tblCustomerAccountLedger.shop_id,member_no, member_name, voucher_date, voucher_type, isnull(tbldefshops.Shop_code, '') as [Store], Reference, Payment_mode, description, debit_amount, credit_amount,";
				strSql += "                    Balance,(SELECT    config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'Invoice_Company_Name')) As COMPANYNAME,";
				strSql += " (SELECT     config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'company_address')) AS ADDRESS";
				strSql += " ,Customer_code ";
				strSql += "  From dbo.tblCustomerAccountLedger left outer join tbldefShops on tbldefShops.Shop_Id = tblCustomerAccountLedger.TransactionStoreID ";
				strSql = strSql + " where  voucher_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
				strSql += " ORDER BY voucher_date";
				strSql += " , Reference";
				dALReports.ExecuteQuery(strSql);
			}
			strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[vwCustomerOpeningBalance]') and OBJECTPROPERTY(id, N'IsView') = 1 ";
			dataTable = new DataTable();
			dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = "CREATE VIEW vwCustomerOpeningBalance as ";
				strSql = strSql + " select " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " as member_no," + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " as member_id," + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " as shop_id, sum(closing_balance) as Opening from (  ";
				strSql = strSql + " Select closing_balance from tblMemberClosing where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and shop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "  and  member_closing_id =(SELECT MAX(member_closing_id) AS last_closing_id  FROM tblMemberClosing   WHERE  (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")  and closing_date<'" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "') ";
				strSql += " UNION ";
				strSql = strSql + "Select Sum(tblSales.CreditAmount) AS Balance  FROM tblSales where (tblSales.member_id =  " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (tblSales.membershopid=  " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") and (tblSales.isCreditSale=1) and  tblSales.sale_date > (SELECT     closing_date AS last_closing_date  FROM  tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS  last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (Shop_ID = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (Shop_ID = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") ) And tblSales.sale_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "'";
				strSql += " UNION ";
				strSql = strSql + " Select (Select ISNULL(sum(amount),0) as Debit from tblMemberReceipts where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and MemberShop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " and Transaction_date>(SELECT     closing_date AS last_closing_date   FROM         tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS  last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "))  And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And Transaction_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and Transaction_type='CustPayment')-(Select ISNULL(sum(amount),0) as Credit from tblMemberReceipts where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and MemberShop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " and Transaction_date>(SELECT     closing_date AS last_closing_date   FROM         tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS   last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") ) And Transaction_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and Transaction_type='CustReceipt') as [Receipt Balance] ";
				strSql += ") Balance";
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = "Alter view vwCustomerOpeningBalance as  ";
				strSql = strSql + " select " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " as member_no," + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " as member_id," + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " as shop_id, sum(closing_balance) as Opening from (  ";
				strSql = strSql + " Select closing_balance from tblMemberClosing where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and shop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "  and  member_closing_id =(SELECT MAX(member_closing_id) AS last_closing_id  FROM tblMemberClosing   WHERE  (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")  and closing_date<'" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "') ";
				strSql += " UNION ";
				strSql = strSql + "Select Sum(tblSales.CreditAmount) AS Balance  FROM tblSales where (tblSales.member_id =  " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (tblSales.membershopid=  " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") and (tblSales.isCreditSale=1) and  tblSales.sale_date > (SELECT     closing_date AS last_closing_date  FROM  tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS  last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (Shop_ID = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (Shop_ID = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") ) And tblSales.sale_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "'";
				strSql += " UNION ";
				strSql = strSql + " Select (Select ISNULL(sum(amount),0) as Debit from tblMemberReceipts where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and MemberShop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " and Transaction_date>(SELECT     closing_date AS last_closing_date   FROM         tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS  last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "))  And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And Transaction_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and Transaction_type='CustPayment')-(Select ISNULL(sum(amount),0) as Credit from tblMemberReceipts where Member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " and MemberShop_id=" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " and Transaction_date>(SELECT     closing_date AS last_closing_date   FROM         tblMemberClosing  WHERE     member_closing_id =   (SELECT     MAX(member_closing_id) AS   last_closing_id    FROM          tblMemberClosing    WHERE      (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ")) And (member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") and (Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + ") ) And Transaction_date < '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and Transaction_type='CustReceipt') as [Receipt Balance] ";
				strSql += ") Balance";
				dALReports.ExecuteQuery(strSql);
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void rptCustomerLedger_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				if (btnPrintA4.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnGenerateReport_Click(btnPrintA4, e2);
				}
			}
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "A-03 Customer Ledger Report");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ReSetControls();
			UiCtrlReportTemplate1.ConfigureControl();
			tooltip.SetToolTip(btnPrint3inch, "3-inch Report");
			tooltip.SetToolTip(btnPrintA4, "A4 Report");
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
	{
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex != 0)
			{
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.ChildTables[0].Columns[7].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[7].Visible = false;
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

	private void ddlCustomer_LostFocus(object sender, EventArgs e)
	{
		try
		{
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
