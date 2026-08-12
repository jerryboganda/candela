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
public class rptSupplierLedger : Form, IGeneral, IReportsInterface
{
	public enum EnumGrid
	{
		ShopID,
		SupplierID,
		VDate,
		VType,
		PayMode,
		Ref,
		Description,
		Purchasing,
		Payment,
		Balance,
		Opening,
		Code,
		Name,
		Type
	}

	public enum EnumGridDetail
	{
		ShopID,
		SupplierID,
		Date,
		Vtype,
		InvoiceNo,
		Code,
		Name,
		SizeName,
		ColorName,
		Rate,
		Qty,
		GrossTotal,
		Discount,
		NetTotal
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabSupplierLedgerReport")]
	private TabControl _TabSupplierLedgerReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpLedger")]
	private GroupBox _grpLedger;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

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

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("tabpgResults")]
	private TabPage _tabpgResults;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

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

	internal virtual TabControl TabSupplierLedgerReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSupplierLedgerReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSupplierLedgerReport = value;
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

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier = value;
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

	internal virtual TabPage tabpgResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgResults = value;
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	public rptSupplierLedger()
	{
		base.FormClosing += rptSupplierLedger_FormClosing;
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
		base.Resize += rptShopSalePosition_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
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
		this.TabSupplierLedgerReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpLedger = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblName = new System.Windows.Forms.Label();
		this.tabpgResults = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabSupplierLedgerReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpLedger.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.tabpgResults.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(3, -2);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(607, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "A-04 Supplier Ledger Report";
		this.TabSupplierLedgerReport.Controls.Add(this.TabPgCriteria);
		this.TabSupplierLedgerReport.Controls.Add(this.tabpgResults);
		System.Windows.Forms.TabControl tabSupplierLedgerReport = this.TabSupplierLedgerReport;
		location = new System.Drawing.Point(2, 31);
		tabSupplierLedgerReport.Location = location;
		System.Windows.Forms.TabControl tabSupplierLedgerReport2 = this.TabSupplierLedgerReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSupplierLedgerReport2.Margin = margin;
		this.TabSupplierLedgerReport.Name = "TabSupplierLedgerReport";
		System.Windows.Forms.TabControl tabSupplierLedgerReport3 = this.TabSupplierLedgerReport;
		location = new System.Drawing.Point(0, 0);
		tabSupplierLedgerReport3.Padding = location;
		this.TabSupplierLedgerReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSupplierLedgerReport4 = this.TabSupplierLedgerReport;
		size = new System.Drawing.Size(1024, 525);
		tabSupplierLedgerReport4.Size = size;
		this.TabSupplierLedgerReport.TabIndex = 0;
		this.TabPgCriteria.Controls.Add(this.btnPrint);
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
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(802, 448);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnPrint.TabIndex = 19;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(856, 448);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(155, 48);
		button4.Size = size;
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
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.grpDateRange);
		this.GroupBox1.Controls.Add(this.lblName);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 15);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(382, 119);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(83, 13);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(229, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 1;
		this.cboSupplier.Tag = "IsRequired";
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.Label1);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(6, 69);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(335, 43);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 2;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(184, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(161, 17);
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
		location = new System.Drawing.Point(6, 16);
		label5.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label6 = this.lblName;
		size = new System.Drawing.Size(84, 15);
		label6.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Supplier";
		this.tabpgResults.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.tabpgResults;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgResults.Name = "tabpgResults";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgResults;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgResults;
		size = new System.Drawing.Size(1016, 499);
		tabPage3.Size = size;
		this.tabpgResults.TabIndex = 1;
		this.tabpgResults.Text = "Results";
		this.tabpgResults.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(8, 8);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 482);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(987, 426);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(888, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.chkProductDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(902, 27);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox2.Size = size;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(2, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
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
		location = new System.Drawing.Point(765, 32);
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
		size = new System.Drawing.Size(252, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(3, 5);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1023, 23);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSupplierLedgerReport);
		this.KeyPreview = true;
		this.Name = "rptSupplierLedger";
		this.Text = "A-04 Supplier Ledger Report";
		this.TabSupplierLedgerReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpLedger.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.tabpgResults.ResumeLayout(false);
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
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].Width = 130;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].TableHeader = InheritableBoolean.True;
			grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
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
			SupplierDAL supplierDAL = new SupplierDAL();
			DataTable all = supplierDAL.GetAll();
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DisplayMember = "Supplier Name";
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = "---Select---";
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DataSource = all;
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
			if (cboSupplier.SelectedIndex < 1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cboSupplier.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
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
			cboSupplier.SelectedIndex = 0;
			cboSupplier.Focus();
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
			btnPrint.Text = string.Empty;
			btnPrint.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
			btnPrint.ImageKey = "Print";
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
			hashtable.Add("ReportPath", "\\Account Reports\\RptVendorLedger.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("strDate", Strings.Format(dtpFromDate.Value, "dd/MMM/yyyy"));
			hashtable.Add("EndDate", Strings.Format(dtpToDate.Value, "dd/MMM/yyyy"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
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
			if (Operators.CompareString(button.Name, btnPrint.Name, TextCompare: false) == 0)
			{
				if (flag)
				{
					FunAddReportPramaters();
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
			}
			else if (Operators.CompareString(button.Name, btnGenerateReport.Name, TextCompare: false) == 0 && flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT vwvendorLedger.shop_id,   tblDefSuppliers.Supplier_ID,  convert(datetime,Convert(varchar, left(vwvendorLedger.voucher_date,11),102),102) [V Date], vwvendorLedger.voucher_type [V Type], vwvendorLedger.Payment_mode [Pay Mode],  vwvendorLedger.Reference [Ref. No], vwvendorLedger.comment Description,  ");
				stringBuilder.AppendLine(" vwvendorLedger.debit_amount Payment, vwvendorLedger.credit_amount Supplies, ISNULL(vwvendorLedger.balance, 0) + isnull(vwOpeningBalanceVendor.Opening,0) as Balance ,  vwOpeningBalanceVendor.Opening ,");
				stringBuilder.AppendLine(" tblDefSuppliers.field_name, tblDefSuppliers.field_code,  ");
				stringBuilder.AppendLine(" case when(vwvendorLedger.voucher_type = 'Purchase') then 1 else case when( vwvendorLedger.voucher_type = 'Return') then 2 else 3 end end as Type");
				stringBuilder.AppendLine(" FROM       vwvendorLedger  AS vwvendorLedger RIGHT OUTER JOIN ");
				stringBuilder.AppendLine("   vwOpeningBalanceVendor AS vwOpeningBalanceVendor ON vwvendorLedger.Vendor_id = vwOpeningBalanceVendor.Vendor_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSuppliers AS tblDefSuppliers ON vwOpeningBalanceVendor.Vendor_id = tblDefSuppliers.supplier_id ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable.TableName = "Supplier Ledger";
				if (dataTable.Rows.Count != 0)
				{
					double result = 0.0;
					double.TryParse(dataTable.Rows[0]["Opening"].ToString(), out result);
					DataRow dataRow = dataTable.NewRow();
					dataRow[6] = Operators.ConcatenateObject("Opening Balance >> ", NewLateBinding.LateGet(result, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
					dataRow[9] = result;
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT   tblSupplierInvoice.shop_id,  tblSupplierInvoice.supplier_id, CONVERT(datetime, CONVERT(varchar, LEFT(tblSupplierInvoice.invoice_date, 11), 102), 102) AS Date, 1 as VType ,  tblSupplierInvoice.Invoice_no, ");
				stringBuilder.AppendLine(" CASE WHEN (tblDefLineItems.IsAssortmentEnabled = 0)   ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code ELSE tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],  ");
				stringBuilder.AppendLine(" tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,   ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Unit_Price, 0) AS Rate, tblProductionInventory.transfer_quantity AS Qty,   ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Unit_Price, 0) * tblProductionInventory.transfer_quantity AS [Gross Total],   ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Discount_amount, 0) AS Discount, ISNULL(tblProductionInventory.Product_Unit_Price, 0)   ");
				stringBuilder.AppendLine(" * tblProductionInventory.transfer_quantity - ISNULL(tblProductionInventory.Product_Discount_amount, 0) AS [Net Total]  ");
				stringBuilder.AppendLine(" FROM         tblSupplierInvoice INNER JOIN  ");
				stringBuilder.AppendLine("   tblProductionInventory ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id AND   ");
				stringBuilder.AppendLine(" tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  ");
				stringBuilder.AppendLine(" WHERE     (tblProductionInventory.batch_type = N'Purchase') and tblSupplierInvoice.invoice_date between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59'  ");
				stringBuilder.AppendLine(" AND tblSupplierInvoice.invoice_no <> 'ClosingInv' ");
				stringBuilder.AppendLine(" union all ");
				stringBuilder.AppendLine(" SELECT  tblSuppPurchaseReturn.shop_id,   tblSuppPurchaseReturn.supplier_id, CONVERT(datetime, CONVERT(varchar, LEFT(tblSuppPurchaseReturn.return_date, 11), 102), 102) AS Date,  ");
				stringBuilder.AppendLine(" 2 AS VType, tblSuppPurchaseReturn.return_no, CASE WHEN (tblDefLineItems.IsAssortmentEnabled = 0)  ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code ELSE tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code], ");
				stringBuilder.AppendLine(" tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Unit_Price, 0) AS Rate, tblProductionInventory.transfer_quantity * -1 AS Qty,  ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Unit_Price, 0) * tblProductionInventory.transfer_quantity * -1 AS [Gross Total],  ");
				stringBuilder.AppendLine(" ISNULL(tblProductionInventory.Product_Discount_amount, 0) AS Discount, ISNULL(tblProductionInventory.Product_Unit_Price, 0)  ");
				stringBuilder.AppendLine(" * (- tblProductionInventory.transfer_quantity) - ISNULL(tblProductionInventory.Product_Discount_amount, 0)  AS [Net Total] ");
				stringBuilder.AppendLine(" FROM         tblProductionInventory INNER JOIN ");
				stringBuilder.AppendLine("   tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN ");
				stringBuilder.AppendLine(" tblSuppPurchaseReturn ON tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno AND  ");
				stringBuilder.AppendLine(" tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id ");
				stringBuilder.AppendLine(" WHERE     (tblProductionInventory.batch_type = N'Return') AND tblSuppPurchaseReturn.return_date  ");
				stringBuilder.AppendLine("   BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59'  ");
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable2.TableName = "Purchase Detail";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] array = new DataColumn[5];
				array[0] = dataTable.Columns["Supplier_ID"];
				array[1] = dataTable.Columns["V Date"];
				array[3] = dataTable.Columns["Type"];
				array[2] = dataTable.Columns["Ref. No"];
				array[4] = dataTable.Columns["Shop_ID"];
				DataColumn[] array2 = new DataColumn[5];
				array2[0] = dataTable2.Columns["Supplier_ID"];
				array2[1] = dataTable2.Columns["Date"];
				array2[3] = dataTable2.Columns["VType"];
				array2[2] = dataTable2.Columns["Invoice_No"];
				array2[4] = dataTable2.Columns["Shop_ID"];
				dataSet.Relations.Add("Supplies Detail", array, array2, createConstraints: false);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				ApplyGridSettings();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				TextBox txtGridTitle = UiCtrlGridBar1.txtGridTitle;
				string left = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Supplier Ledger: " + dataTable.Rows[1][12].ToString(), "  ( "), dataTable.Rows[1][11].ToString()), " ) "), "\r\n"), "  From ");
				object instance = dtpFromDate.Value.Date;
				object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array4 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance, null, "ToString", array3, null, null, array4);
				if (array4[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				object left2 = Operators.ConcatenateObject(Operators.ConcatenateObject(left, right), " to ");
				object instance2 = dtpToDate.Value.Date;
				object[] array5 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array6 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array5, null, null, array6);
				if (array6[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array5[0]);
				}
				txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(left2, right2));
				TabSupplierLedgerReport.SelectedTab = tabpgResults;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[7].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.ChildTables[0].Columns[8].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[7].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[8].Visible = false;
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

	private void proLedgerReport()
	{
		try
		{
			DALReports dALReports = new DALReports();
			string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tblVendorAccountLedgerwithDebitCredit]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";
			DataTable dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = " CREATE TABLE [dbo].[tblVendorAccountLedgerwithDebitCredit] (";
				strSql += "     [Vendor_id] [int] NULL ,";
				strSql += "     [Vendor_no] [nvarchar] (50) NULL ,";
				strSql += "     [Vendor_name] [nvarchar] (50) NULL ,";
				strSql += "     [voucher_date] [datetime] NULL ,";
				strSql += "     [voucher_type] [nvarchar] (20) NULL ,";
				strSql += "     [Reference] [nvarchar] (50) NULL ,";
				strSql += "     [Payment_mode] [nvarchar] (20) NULL ,";
				strSql += "     [comment] [nvarchar] (250) NULL ,";
				strSql += "     [debit_amount] [float] NULL ,";
				strSql += "     [credit_amount] [float] NULL ,";
				strSql += "     [Balance] [float] NULL,";
				strSql += "     [Shop_ID] numeric(18, 0) NULL, Ledger_ID numeric(18, 0) Not NULL Identity (1,1) ";
				strSql += "      ) ON [PRIMARY] ALTER TABLE dbo.tblVendorAccountLedgerwithDebitCredit ADD CONSTRAINT  PK_tblVendorAccountLedgerwithDebitCredit PRIMARY KEY CLUSTERED   (             Ledger_ID  )  ON [PRIMARY] ";
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = " DELETE FROM tblVendorAccountLedgerwithDebitCredit ";
				dALReports.ExecuteQuery(strSql);
				strSql = "IF Not EXISTS (SELECT * FROM SYS.COLUMNS WHERE name = 'Shop_ID' AND object_id = object_id('tblVendorAccountLedgerwithDebitCredit'))  Begin  ALTER TABLE tblVendorAccountLedgerwithDebitCredit  Add Shop_ID numeric(18, 0) NULL  End\tIF Not EXISTS (SELECT * FROM SYS.COLUMNS WHERE name = 'Ledger_ID' AND object_id = object_id('tblVendorAccountLedgerwithDebitCredit'))  Begin  ALTER TABLE tblVendorAccountLedgerwithDebitCredit  Add Ledger_ID numeric(18, 0) Not NULL Identity (1,1)  End\t if not exists (select * from  sys.indexes where name = 'PK_tblVendorAccountLedgerwithDebitCredit')  begin  ALTER TABLE dbo.tblVendorAccountLedgerwithDebitCredit ADD CONSTRAINT  PK_tblVendorAccountLedgerwithDebitCredit PRIMARY KEY CLUSTERED   (             Ledger_ID  )  ON [PRIMARY]          End ";
				dALReports.ExecuteQuery(strSql);
			}
			SupplierAccountClosingDAL supplierAccountClosingDAL = new SupplierAccountClosingDAL();
			DateTime firstOpeningDate = SupplierAccountClosingDAL.GetFirstOpeningDate(Conversions.ToInteger(cboSupplier.SelectedValue));
			if (DateTime.Compare(Conversions.ToDate(Strings.Format(firstOpeningDate, "dd/MMM/yyyy")), Conversions.ToDate(Strings.Format(dtpFromDate.Value, "dd/MMM/yyyy"))) >= 0)
			{
				dtpFromDate.Value = firstOpeningDate.AddDays(1.0);
			}
			strSql = "";
			strSql = "  INSERT INTO tblVendorAccountLedgerwithDebitCredit";
			strSql += " (Shop_ID, Vendor_id, Vendor_no, Vendor_name, voucher_date, voucher_type, Reference, Payment_mode, comment, debit_amount, credit_amount, Balance)";
			strSql += "select * from ( ";
			strSql += " SELECT   tblSupplierInvoice.shop_id,  tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, tblSupplierInvoice.invoice_date AS trans_date,";
			strSql += "                       'Purchase' AS transaction_type, tblSupplierInvoice.invoice_no, tblSupplierInvoice.payment_mode, tblSupplierInvoice.GRN_Comment AS comments, 0 AS debit_amount,";
			strSql += "                       (isnull(tblSupplierInvoice.invoice_amount,0)+ isnull(tblSupplierInvoice.LoadingExp,0)+ isnull(tblSupplierInvoice.FreightExp,0)+ isnull(tblSupplierInvoice.OtherExp,0) + isnull(adjustment_amount, 0)) + isnull(tblSupplierInvoice.sales_tax, 0)";
			strSql += "                        AS credit_amount, 0 AS balance";
			strSql += "  FROM         tblSupplierInvoice INNER JOIN";
			strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "')"), "\r\n"));
			strSql = strSql + "  AND tblSupplierInvoice.invoice_no<>'ClosingInv' and tblsupplierInvoice.invoice_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'";
			strSql += "  Union All\r\n";
			strSql += "  SELECT  tblSupplierInvoice.shop_id,   tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, tblSupplierInvoice.invoice_date AS trans_date,";
			strSql += "                      'Payment' AS trans_type, tblSupplierInvoice.invoice_no, 'Cash' AS payment_mode, tblSupplierInvoice.GRN_Comment AS comments, (isnull(tblSupplierInvoice.invoice_amount,0)+ isnull(tblSupplierInvoice.LoadingExp,0)+ isnull(tblSupplierInvoice.FreightExp,0)+ isnull(tblSupplierInvoice.OtherExp,0) + isnull(adjustment_amount, 0))";
			strSql += "                     + isnull(tblSupplierInvoice.sales_tax, 0) AS debit_amount, 0 AS credit_amount, 0 AS balance";
			strSql += "  FROM         tblSupplierInvoice INNER JOIN";
			strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierInvoice.payment_mode = 'Cash')  and tblsupplierInvoice.invoice_date between '"), Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), " 00:00:00' AND '"), Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), " 23:59:59'"), "\r\n"));
			strSql += "  Union All\r\n";
			strSql += "  SELECT  tblSupplierPayments.shop_id,   tblSupplierAccounts.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, tblSupplierAccounts.tranaction_date AS trans_date,";
			strSql += "                      'Payment' AS transaction_type, '' AS invoice_no, tblSuppPaymentType.payment_type, tblSupplierPayments.comments,";
			strSql += "                       tblSupplierAccounts.amount AS debit_amount, 0 AS credit_amount, 0 AS balance";
			strSql += "  FROM         tblSupplierPayments INNER JOIN";
			strSql += "                       tblSuppPaymentType ON tblSupplierPayments.payment_type_id = tblSuppPaymentType.payment_type_id INNER JOIN";
			strSql += "                       tblSupplierAccounts ON tblSupplierPayments.supplier_id = tblSupplierAccounts.supplier_id AND";
			strSql += "                      tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id and tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id INNER JOIN";
			strSql += "                      tblDefSuppliers ON tblSupplierAccounts.supplier_id = tblDefSuppliers.supplier_id";
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierAccounts.transaction_type = 'Payment') AND (tblSupplierAccounts.supplier_id = '", cboSupplier.SelectedValue), "') AND tblSupplierAccounts.tranaction_date between '"), Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), " 00:00:00' AND '"), Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), " 23:59:59'"), "\r\n"));
			strSql += "  Union All\r\n";
			strSql += "  SELECT  tblSuppPurchaseReturn.shop_id,   tblSuppPurchaseReturn.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, tblSuppPurchaseReturn.return_date AS trans_date,";
			strSql += "                       tblSupplierAccounts.transaction_type,tblSuppPurchaseReturn.return_no AS invoice_no, 'Credit' as payment_mode, tblSuppPurchaseReturn.comments,";
			strSql += "                       (- tblSupplierAccounts.amount) AS debit_amount, 0 AS credit_amount, 0 AS balance";
			strSql += "  FROM         tblSuppPurchaseReturn INNER JOIN";
			strSql += "                      tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id INNER JOIN";
			strSql += "                      tblSupplierAccounts ON tblSuppPurchaseReturn.supplier_id = tblSupplierAccounts.supplier_id AND";
			strSql += "                      tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id";
			strSql += "                     and tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id";
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSuppPurchaseReturn.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierAccounts.transaction_type = 'return')  AND tblSuppPurchaseReturn.return_date between '"), Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), " 00:00:00' AND '"), Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), " 23:59:59'"));
			strSql += " ) a   ORDER BY trans_date  ,invoice_no,   CASE WHEN transaction_type = 'Purchase' THEN 1 else 2 END ";
			dALReports.ExecuteQuery(strSql);
			strSql = "";
			strSql = "   Declare @mybalance FLOAT ";
			strSql += " set @mybalance = 0";
			strSql += " update tblVendorAccountLedgerwithDebitCredit set @mybalance = (@mybalance +debit_amount - credit_amount),Balance = @mybalance ";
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
			string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[vwvendorLedger]') and OBJECTPROPERTY(id, N'IsView') = 1";
			dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = "CREATE VIEW dbo.vwvendorLedger as ";
				strSql += " SELECT tblVendorAccountLedgerwithDebitCredit.shop_id,   Vendor_id, Vendor_no, Vendor_name, voucher_date, voucher_type, Reference, Payment_mode, comment, debit_amount, credit_amount, ";
				strSql += "                 Balance,(SELECT    config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'Invoice_Company_Name')) As COMPANYNAME,";
				strSql += " (SELECT     config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'company_address')) AS ADDRESS";
				strSql += " From dbo.tblVendorAccountLedgerwithDebitCredit";
				strSql = strSql + " where  voucher_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'";
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = "Alter view vwvendorLedger as ";
				strSql += " SELECT tblVendorAccountLedgerwithDebitCredit.shop_id,   Vendor_id, Vendor_no, Vendor_name, voucher_date, voucher_type, Reference, Payment_mode, comment, debit_amount, credit_amount, ";
				strSql += "                 Balance,(SELECT    config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'Invoice_Company_Name')) As COMPANYNAME,";
				strSql += " (SELECT     config_value";
				strSql += " From tblRCMSConfiguration";
				strSql += " WHERE     (config_name = 'company_address')) AS ADDRESS";
				strSql += " From dbo.tblVendorAccountLedgerwithDebitCredit";
				strSql = strSql + " where  voucher_date between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00 ' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'";
				dALReports.ExecuteQuery(strSql);
			}
			strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[vwOpeningBalanceVendor]') and OBJECTPROPERTY(id, N'IsView') = 1 ";
			dataTable = new DataTable();
			dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = "CREATE VIEW vwOpeningBalanceVendor as ";
				strSql += " SELECT     ISNULL(DERIVEDTBL.Opening, 0) AS Opening, dbo.tblDefSuppliers.supplier_id AS Vendor_id";
				strSql += " FROM         (SELECT     ISNULL(SUM(debit_amount) - SUM(credit_amount), 0) AS Opening, supplier_id";
				strSql += " FROM (";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                       'Purchase' AS transaction_type, tblSupplierInvoice.invoice_no, tblSupplierInvoice.payment_mode, '' AS comments, 0 AS debit_amount,";
				strSql += "                       isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0) + isnull(tblSupplierInvoice.invoice_amount + adjustment_amount , 0) * isnull(tblSupplierInvoice.sales_tax, 0)";
				strSql += "                       / 100 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  and invoice_no='ClosingInv' ";
				strSql += "  Union ";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                       'Purchase' AS transaction_type, tblSupplierInvoice.invoice_no, tblSupplierInvoice.payment_mode, '' AS comments, 0 AS debit_amount,";
				strSql += "                       isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0) + isnull(tblSupplierInvoice.invoice_amount + adjustment_amount , 0) * isnull(tblSupplierInvoice.sales_tax, 0)";
				strSql += "                       / 100 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "')"));
				strSql += "  and tblSupplierInvoice.invoice_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv'  and supplier_id='", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                      'Payment' AS trans_type, tblSupplierInvoice.invoice_no, 'Cash' AS payment_mode, '' AS comments, isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0)";
				strSql += "                      + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0) + ISNULL(tblSupplierInvoice.sales_tax, 0) AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierInvoice.payment_mode = 'Cash')"));
				strSql += "  AND tblSupplierInvoice.invoice_date not in(";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSupplierAccounts.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,convert(varchar(10),tblSupplierAccounts.tranaction_date,103),103) AS trans_date,";
				strSql += "                      'Payment' AS transaction_type, '' AS invoice_no, tblSuppPaymentType.payment_type, tblSupplierPayments.comments,";
				strSql += "                       tblSupplierAccounts.amount AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierPayments INNER JOIN";
				strSql += "                       tblSuppPaymentType ON tblSupplierPayments.payment_type_id = tblSuppPaymentType.payment_type_id INNER JOIN";
				strSql += "                       tblSupplierAccounts ON tblSupplierPayments.supplier_id = tblSupplierAccounts.supplier_id AND";
				strSql += "                      tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id and tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id INNER JOIN";
				strSql += "                      tblDefSuppliers ON tblSupplierAccounts.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierAccounts.transaction_type = 'Payment') AND (tblSupplierAccounts.supplier_id = '", cboSupplier.SelectedValue), "')"));
				strSql += "  AND tblSupplierAccounts.tranaction_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "') "), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSuppPurchaseReturn.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,convert(varchar(10),tblSuppPurchaseReturn.return_date,103),103) AS trans_date,";
				strSql += "                       tblSupplierAccounts.transaction_type,tblSuppPurchaseReturn.return_no AS invoice_no, 'Credit' as payment_mode, tblSuppPurchaseReturn.comments,";
				strSql += "                       (- tblSupplierAccounts.amount) AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSuppPurchaseReturn INNER JOIN";
				strSql += "                      tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id INNER JOIN";
				strSql += "                      tblSupplierAccounts ON tblSuppPurchaseReturn.supplier_id = tblSupplierAccounts.supplier_id AND";
				strSql += "                      tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id";
				strSql += "                    and  tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSuppPurchaseReturn.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierAccounts.transaction_type = 'return')"));
				strSql += "  AND tblSupplierAccounts.tranaction_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "')"));
				strSql = strSql + " ) as tblVendorAccountLedgerwithDebitCredit WHERE     (Trans_date < '" + Strings.Format(dtpFromDate.Value.Date, "dd/MMM/yyyy") + "') GROUP BY supplier_id) DERIVEDTBL RIGHT OUTER JOIN ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  dbo.tblDefSuppliers ON DERIVEDTBL.supplier_id = dbo.tblDefSuppliers.supplier_id where dbo.tblDefSuppliers.supplier_id= ", cboSupplier.SelectedValue), ""));
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = "Alter view vwOpeningBalanceVendor as ";
				strSql += " SELECT     ISNULL(DERIVEDTBL.Opening, 0) AS Opening, dbo.tblDefSuppliers.supplier_id AS Vendor_id";
				strSql += " FROM         (SELECT     ISNULL(SUM(debit_amount) - SUM(credit_amount), 0) AS Opening, supplier_id";
				strSql += " FROM    ( ";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                       'Purchase' AS transaction_type, tblSupplierInvoice.invoice_no, tblSupplierInvoice.payment_mode, '' AS comments, 0 AS debit_amount,";
				strSql += "        ISNULL(tblSupplierInvoice.invoice_amount, 0)";
				strSql += "      + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0) ";
				strSql += "      + ISNULL(tblSupplierInvoice.adjustment_amount, 0) + ISNULL(tblSupplierInvoice.sales_tax, 0) AS credit_amount,";
				strSql += "  0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  and invoice_no='ClosingInv' ";
				strSql += "  Union ";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                       'Purchase' AS transaction_type, tblSupplierInvoice.invoice_no, tblSupplierInvoice.payment_mode, '' AS comments, 0 AS debit_amount,";
				strSql += " ISNULL(tblSupplierInvoice.invoice_amount, 0)";
				strSql += " + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0) ";
				strSql += " + ISNULL(tblSupplierInvoice.adjustment_amount, 0) + ISNULL(tblSupplierInvoice.sales_tax, 0) AS credit_amount,";
				strSql += " 0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "')"));
				strSql += "  and tblSupplierInvoice.invoice_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv'  and supplier_id='", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSupplierInvoice.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,Convert(varchar(10),tblSupplierInvoice.invoice_date,103),103) AS trans_date,";
				strSql += "                      'Payment' AS trans_type, tblSupplierInvoice.invoice_no, 'Cash' AS payment_mode, '' AS comments, isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0)";
				strSql += "                      + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0)+ ISNULL(tblSupplierInvoice.sales_tax, 0) AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierInvoice INNER JOIN";
				strSql += "                       tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierInvoice.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierInvoice.payment_mode = 'Cash')"));
				strSql += "  AND DATEADD(D, 0, DATEDIFF(D, 0, invoice_date)) not in(";
				strSql += "  select distinct DATEADD(D, 0, DATEDIFF(D, 0, invoice_date)) from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "')"), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSupplierAccounts.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,convert(varchar(10),tblSupplierAccounts.tranaction_date,103),103) AS trans_date,";
				strSql += "                      'Payment' AS transaction_type, '' AS invoice_no, tblSuppPaymentType.payment_type, tblSupplierPayments.comments,";
				strSql += "                       tblSupplierAccounts.amount AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSupplierPayments INNER JOIN";
				strSql += "                       tblSuppPaymentType ON tblSupplierPayments.payment_type_id = tblSuppPaymentType.payment_type_id INNER JOIN";
				strSql += "                       tblSupplierAccounts ON tblSupplierPayments.supplier_id = tblSupplierAccounts.supplier_id AND";
				strSql += "                      tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id and tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id INNER JOIN";
				strSql += "                      tblDefSuppliers ON tblSupplierAccounts.supplier_id = tblDefSuppliers.supplier_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSupplierAccounts.transaction_type = 'Payment') AND (tblSupplierAccounts.supplier_id = '", cboSupplier.SelectedValue), "')"));
				strSql += "  AND tblSupplierAccounts.tranaction_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "') "), "\r\n"));
				strSql += "  Union All\r\n";
				strSql += "  SELECT     tblSuppPurchaseReturn.supplier_id, tblDefSuppliers.field_code, tblDefSuppliers.field_name, convert(datetime,convert(varchar(10),tblSuppPurchaseReturn.return_date,103),103) AS trans_date,";
				strSql += "                       tblSupplierAccounts.transaction_type,tblSuppPurchaseReturn.return_no AS invoice_no, 'Credit' as payment_mode, tblSuppPurchaseReturn.comments,";
				strSql += "                       (- tblSupplierAccounts.amount) AS debit_amount, 0 AS credit_amount, 0 AS balance";
				strSql += "  FROM         tblSuppPurchaseReturn INNER JOIN";
				strSql += "                      tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id INNER JOIN";
				strSql += "                      tblSupplierAccounts ON tblSuppPurchaseReturn.supplier_id = tblSupplierAccounts.supplier_id AND";
				strSql += "                      tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id";
				strSql += "                 and     tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  WHERE     (tblSuppPurchaseReturn.supplier_id = '", cboSupplier.SelectedValue), "') AND (tblSupplierAccounts.transaction_type = 'return')"));
				strSql += "  AND tblSupplierAccounts.tranaction_date not in( ";
				strSql += "  select distinct tblSupplierInvoice.invoice_date from tblsupplierinvoice ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  where invoice_no='ClosingInv' and supplier_id='", cboSupplier.SelectedValue), "')"));
				strSql = strSql + " ) as tblVendorAccountLedgerwithDebitCredit WHERE     (trans_date < '" + Strings.Format(dtpFromDate.Value.Date, "dd/MMM/yyyy") + "') GROUP BY supplier_id) DERIVEDTBL RIGHT OUTER JOIN ";
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(strSql + "  dbo.tblDefSuppliers ON DERIVEDTBL.supplier_id = dbo.tblDefSuppliers.supplier_id where dbo.tblDefSuppliers.supplier_id= ", cboSupplier.SelectedValue), ""));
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

	private void rptSupplierLedger_FormClosing(object sender, FormClosingEventArgs e)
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
				if (btnPrint.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnGenerateReport_Click(btnPrint, e2);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "A-04 Supplier Ledger Report");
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
			FillCombos();
			SetConfigurationBaseSetting();
			SetButtonImages();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ReSetControls();
			UiCtrlReportTemplate1.ConfigureControl();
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				cboSupplier.SelectedIndex = 0;
			}
			else
			{
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cboSupplier.Name)["Key_Values"]);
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
