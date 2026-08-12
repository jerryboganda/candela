using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDaySummaryReport : Form, IGeneral
{
	public enum EnumGridDaySummaryReport
	{
		ProductItemId,
		ProductNumber,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Amount,
		ProductPrice,
		StockInQty,
		StockInAmt,
		StockOutQty,
		StockOutAmt,
		SaleQty,
		SaleAmt,
		ReturnQty,
		ReturnAmt,
		Discount,
		ProductionInQty,
		ProductionInAmt,
		ProductionOutQty,
		ProductionOutAmt,
		NetSalesQty,
		NetSalesAmt
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDaySummaryReport")]
	private TabControl _TabDaySummaryReport;

	[AccessedThroughProperty("TabPgDaySummaryReport")]
	private TabPage _TabPgDaySummaryReport;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkShowDetail")]
	private CheckBox _chkShowDetail;

	[AccessedThroughProperty("grpBoxReportDetail")]
	private GroupBox _grpBoxReportDetail;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optOnlyAmt")]
	private RadioButton _optOnlyAmt;

	[AccessedThroughProperty("optOnlyQty")]
	private RadioButton _optOnlyQty;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("btnResetPhysicalQty")]
	private Button _btnResetPhysicalQty;

	[AccessedThroughProperty("btnHighlightProduct")]
	private Button _btnHighlightProduct;

	[AccessedThroughProperty("grpBoxShopInfo")]
	private GroupBox _grpBoxShopInfo;

	[AccessedThroughProperty("grpBoxDateRange")]
	private GroupBox _grpBoxDateRange;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("lstBoxShops")]
	private ListBox _lstBoxShops;

	private NameValueCollection mobjControlList;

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

	internal virtual CheckBox chkShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDetail_CheckedChanged;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged -= value2;
			}
			_chkShowDetail = value;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxReportDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxReportDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxReportDetail = value;
		}
	}

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optBoth != null)
			{
				_optBoth.Click -= value2;
			}
			_optBoth = value;
			if (_optBoth != null)
			{
				_optBoth.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOnlyAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOnlyAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optOnlyAmt != null)
			{
				_optOnlyAmt.Click -= value2;
			}
			_optOnlyAmt = value;
			if (_optOnlyAmt != null)
			{
				_optOnlyAmt.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOnlyQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOnlyQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optOnlyQty != null)
			{
				_optOnlyQty.Click -= value2;
			}
			_optOnlyQty = value;
			if (_optOnlyQty != null)
			{
				_optOnlyQty.Click += value2;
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

	internal virtual Button btnResetPhysicalQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetPhysicalQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnResetPhysicalQty = value;
		}
	}

	internal virtual Button btnHighlightProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHighlightProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnHighlightProduct = value;
		}
	}

	internal virtual GroupBox grpBoxShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxShopInfo = value;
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
			_dtToDate = value;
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
			_dtFromDate = value;
		}
	}

	internal virtual Label lblDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateRange = value;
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

	internal virtual ListBox lstBoxShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstBoxShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstBoxShops = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDaySummaryReport()
	{
		base.Resize += frmDaySummaryReport_Resize;
		base.Load += frmDaySummaryReport_Load;
		base.KeyDown += frmDaySummaryReport_KeyDown;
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.TabDaySummaryReport = new System.Windows.Forms.TabControl();
		this.TabPgDaySummaryReport = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnHighlightProduct = new System.Windows.Forms.Button();
		this.btnResetPhysicalQty = new System.Windows.Forms.Button();
		this.chkShowDetail = new System.Windows.Forms.CheckBox();
		this.grpBoxReportDetail = new System.Windows.Forms.GroupBox();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optOnlyAmt = new System.Windows.Forms.RadioButton();
		this.optOnlyQty = new System.Windows.Forms.RadioButton();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpBoxDateRange = new System.Windows.Forms.GroupBox();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblDateRange = new System.Windows.Forms.Label();
		this.grpBoxShopInfo = new System.Windows.Forms.GroupBox();
		this.lstBoxShops = new System.Windows.Forms.ListBox();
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
		this.TabDaySummaryReport.SuspendLayout();
		this.TabPgDaySummaryReport.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpBoxReportDetail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.grpBoxDateRange.SuspendLayout();
		this.grpBoxShopInfo.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabDaySummaryReport.Controls.Add(this.TabPgDaySummaryReport);
		System.Windows.Forms.TabControl tabDaySummaryReport = this.TabDaySummaryReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabDaySummaryReport.Location = location;
		System.Windows.Forms.TabControl tabDaySummaryReport2 = this.TabDaySummaryReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDaySummaryReport2.Margin = margin;
		this.TabDaySummaryReport.Name = "TabDaySummaryReport";
		System.Windows.Forms.TabControl tabDaySummaryReport3 = this.TabDaySummaryReport;
		location = new System.Drawing.Point(0, 0);
		tabDaySummaryReport3.Padding = location;
		this.TabDaySummaryReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDaySummaryReport4 = this.TabDaySummaryReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabDaySummaryReport4.Size = size;
		this.TabDaySummaryReport.TabIndex = 2;
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox2);
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDaySummaryReport = this.TabPgDaySummaryReport;
		location = new System.Drawing.Point(4, 22);
		tabPgDaySummaryReport.Location = location;
		System.Windows.Forms.TabPage tabPgDaySummaryReport2 = this.TabPgDaySummaryReport;
		margin = new System.Windows.Forms.Padding(0);
		tabPgDaySummaryReport2.Margin = margin;
		this.TabPgDaySummaryReport.Name = "TabPgDaySummaryReport";
		System.Windows.Forms.TabPage tabPgDaySummaryReport3 = this.TabPgDaySummaryReport;
		size = new System.Drawing.Size(1020, 535);
		tabPgDaySummaryReport3.Size = size;
		this.TabPgDaySummaryReport.TabIndex = 0;
		this.TabPgDaySummaryReport.Text = "E-22 Day Summary Report";
		this.TabPgDaySummaryReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnHighlightProduct);
		this.GroupBox2.Controls.Add(this.btnResetPhysicalQty);
		this.GroupBox2.Controls.Add(this.chkShowDetail);
		this.GroupBox2.Controls.Add(this.grpBoxReportDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 288);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.btnHighlightProduct.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.btnHighlightProduct.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button = this.btnHighlightProduct;
		location = new System.Drawing.Point(392, 43);
		button.Location = location;
		this.btnHighlightProduct.Name = "btnHighlightProduct";
		System.Windows.Forms.Button button2 = this.btnHighlightProduct;
		size = new System.Drawing.Size(105, 23);
		button2.Size = size;
		this.btnHighlightProduct.TabIndex = 32;
		this.btnHighlightProduct.Text = "Highlight Product";
		this.btnHighlightProduct.UseVisualStyleBackColor = false;
		this.btnResetPhysicalQty.BackColor = System.Drawing.Color.Red;
		this.btnResetPhysicalQty.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button3 = this.btnResetPhysicalQty;
		location = new System.Drawing.Point(242, 43);
		button3.Location = location;
		this.btnResetPhysicalQty.Name = "btnResetPhysicalQty";
		System.Windows.Forms.Button button4 = this.btnResetPhysicalQty;
		size = new System.Drawing.Size(138, 23);
		button4.Size = size;
		this.btnResetPhysicalQty.TabIndex = 31;
		this.btnResetPhysicalQty.Text = "Reset Physical Quantity";
		this.btnResetPhysicalQty.UseVisualStyleBackColor = false;
		this.chkShowDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowDetail;
		location = new System.Drawing.Point(543, 46);
		checkBox.Location = location;
		this.chkShowDetail.Name = "chkShowDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox2.Size = size;
		this.chkShowDetail.TabIndex = 30;
		this.chkShowDetail.Text = "Product Detail";
		this.chkShowDetail.UseVisualStyleBackColor = true;
		this.grpBoxReportDetail.Controls.Add(this.optBoth);
		this.grpBoxReportDetail.Controls.Add(this.optOnlyAmt);
		this.grpBoxReportDetail.Controls.Add(this.optOnlyQty);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxReportDetail;
		location = new System.Drawing.Point(7, 35);
		groupBox3.Location = location;
		this.grpBoxReportDetail.Name = "grpBoxReportDetail";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxReportDetail;
		size = new System.Drawing.Size(223, 34);
		groupBox4.Size = size;
		this.grpBoxReportDetail.TabIndex = 6;
		this.grpBoxReportDetail.TabStop = false;
		this.grpBoxReportDetail.Text = "Report Detail";
		this.optBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optBoth;
		location = new System.Drawing.Point(170, 12);
		radioButton.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.optBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optBoth.TabIndex = 3;
		this.optBoth.TabStop = true;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optOnlyAmt.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOnlyAmt;
		location = new System.Drawing.Point(85, 12);
		radioButton3.Location = location;
		this.optOnlyAmt.Name = "optOnlyAmt";
		System.Windows.Forms.RadioButton radioButton4 = this.optOnlyAmt;
		size = new System.Drawing.Size(85, 17);
		radioButton4.Size = size;
		this.optOnlyAmt.TabIndex = 2;
		this.optOnlyAmt.TabStop = true;
		this.optOnlyAmt.Text = "Only Amount";
		this.optOnlyAmt.UseVisualStyleBackColor = true;
		this.optOnlyQty.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optOnlyQty;
		location = new System.Drawing.Point(15, 12);
		radioButton5.Location = location;
		this.optOnlyQty.Name = "optOnlyQty";
		System.Windows.Forms.RadioButton radioButton6 = this.optOnlyQty;
		size = new System.Drawing.Size(65, 17);
		radioButton6.Size = size;
		this.optOnlyQty.TabIndex = 1;
		this.optOnlyQty.TabStop = true;
		this.optOnlyQty.Text = "Only Qty";
		this.optOnlyQty.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 75);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 209);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(996, 234);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpBoxSearchCriteria.Controls.Add(this.btnGenerateReport);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxDateRange);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 11);
		groupBox7.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(984, 217);
		groupBox8.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnGenerateReport;
		location = new System.Drawing.Point(339, 170);
		button5.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button6 = this.btnGenerateReport;
		size = new System.Drawing.Size(136, 23);
		button6.Size = size;
		this.btnGenerateReport.TabIndex = 8;
		this.btnGenerateReport.Text = "Generate Report >>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpBoxDateRange.Controls.Add(this.dtToDate);
		this.grpBoxDateRange.Controls.Add(this.lblSeparator);
		this.grpBoxDateRange.Controls.Add(this.dtFromDate);
		this.grpBoxDateRange.Controls.Add(this.lblDateRange);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxDateRange;
		location = new System.Drawing.Point(201, 13);
		groupBox9.Location = location;
		this.grpBoxDateRange.Name = "grpBoxDateRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxDateRange;
		size = new System.Drawing.Size(275, 53);
		groupBox10.Size = size;
		this.grpBoxDateRange.TabIndex = 7;
		this.grpBoxDateRange.TabStop = false;
		this.grpBoxDateRange.Text = "Date Range";
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtToDate;
		location = new System.Drawing.Point(169, 21);
		dateTimePicker.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtToDate;
		size = new System.Drawing.Size(95, 20);
		dateTimePicker2.Size = size;
		this.dtToDate.TabIndex = 3;
		this.lblSeparator.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSeparator;
		location = new System.Drawing.Point(147, 25);
		label.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label2 = this.lblSeparator;
		size = new System.Drawing.Size(16, 13);
		label2.Size = size;
		this.lblSeparator.TabIndex = 2;
		this.lblSeparator.Text = "---";
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtFromDate;
		location = new System.Drawing.Point(45, 21);
		dateTimePicker3.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtFromDate;
		size = new System.Drawing.Size(95, 20);
		dateTimePicker4.Size = size;
		this.dtFromDate.TabIndex = 1;
		this.lblDateRange.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateRange;
		location = new System.Drawing.Point(9, 25);
		label3.Location = location;
		this.lblDateRange.Name = "lblDateRange";
		System.Windows.Forms.Label label4 = this.lblDateRange;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblDateRange.TabIndex = 0;
		this.lblDateRange.Text = "Date";
		this.grpBoxShopInfo.Controls.Add(this.lstBoxShops);
		System.Windows.Forms.GroupBox groupBox11 = this.grpBoxShopInfo;
		location = new System.Drawing.Point(9, 13);
		groupBox11.Location = location;
		this.grpBoxShopInfo.Name = "grpBoxShopInfo";
		System.Windows.Forms.GroupBox groupBox12 = this.grpBoxShopInfo;
		size = new System.Drawing.Size(186, 196);
		groupBox12.Size = size;
		this.grpBoxShopInfo.TabIndex = 6;
		this.grpBoxShopInfo.TabStop = false;
		this.grpBoxShopInfo.Text = "Shop Info";
		this.lstBoxShops.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstBoxShops;
		location = new System.Drawing.Point(15, 23);
		listBox.Location = location;
		this.lstBoxShops.Name = "lstBoxShops";
		System.Windows.Forms.ListBox listBox2 = this.lstBoxShops;
		size = new System.Drawing.Size(155, 160);
		listBox2.Size = size;
		this.lstBoxShops.TabIndex = 0;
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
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
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDaySummaryReport);
		this.Name = "frmDaySummaryReport";
		this.Text = "Day Summary Report";
		this.TabDaySummaryReport.ResumeLayout(false);
		this.TabPgDaySummaryReport.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpBoxReportDetail.ResumeLayout(false);
		this.grpBoxReportDetail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxDateRange.ResumeLayout(false);
		this.grpBoxDateRange.PerformLayout();
		this.grpBoxShopInfo.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			optOnlyQty.Checked = true;
			optOnlyAmt_Click(optOnlyQty, null);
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
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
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
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new DaySummaryReportDAL().DisplaySearch(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtFromDate.Value, dtToDate.Value);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		dtFromDate.Value = CBOCollectionDAL.GetServerDateTime();
		dtToDate.Value = CBOCollectionDAL.GetServerDateTime();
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
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		chkShowDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDaySummaryReport_Resize(object sender, EventArgs e)
	{
	}

	private void frmDaySummaryReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmDaySummaryReport.ToString());
			lstBoxShops.Items.Insert(0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
			ReSetControls();
			FillCombos();
			SetConfigurationBaseSetting();
			optOnlyQty.Checked = true;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDaySummaryReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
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
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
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
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		GetAllRecords();
		ApplyGridSettings();
	}

	private void optOnlyAmt_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount != 0)
		{
			RadioButton radioButton = (RadioButton)sender;
			if (Operators.CompareString(radioButton.Name, "optOnlyAmt", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[20].Visible = false;
				grdAllRecords.RootTable.Columns[22].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[14].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[19].Visible = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[23].Visible = true;
			}
			else if (Operators.CompareString(radioButton.Name, "optOnlyQty", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[15].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[20].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[23].Visible = false;
			}
			else if (Operators.CompareString(radioButton.Name, "optBoth", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[15].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[20].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[14].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[19].Visible = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[23].Visible = true;
			}
		}
	}

	private void chkShowDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (chkShowDetail.Checked)
		{
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[4].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = true;
		}
		else
		{
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
		}
	}
}
