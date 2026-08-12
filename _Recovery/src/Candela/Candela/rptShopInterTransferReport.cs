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
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptShopInterTransferReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopID,
		OpeningBalance,
		OpeningAmount,
		StockInW,
		StockInWAmount,
		StockInS,
		StockInSAmount,
		StockOutW,
		StockoutWAmount,
		StockOutS,
		StockoutSAmount,
		Sales,
		SalesAmount,
		SalesReturn,
		SalesReturnAmount,
		NetSales,
		NetSalesAmount,
		ProductionIn,
		ProductionInAmount,
		ProductionOut,
		ProductionOutAmount,
		Physical,
		PhysicalAmount,
		ClosingBalance,
		ClosingAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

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

	[AccessedThroughProperty("btnShowHide")]
	private Button _btnShowHide;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string pbDateFormat;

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

	internal virtual TabControl TabShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopSalesReport = value;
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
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

	internal virtual Button btnShowHide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowHide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowHide_Click;
			if (_btnShowHide != null)
			{
				_btnShowHide.Click -= value2;
			}
			_btnShowHide = value;
			if (_btnShowHide != null)
			{
				_btnShowHide.Click += value2;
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

	public rptShopInterTransferReport()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		__ENCAddToList(this);
		pbDateFormat = "yyyy-MM-dd";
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
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnShowHide = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Label3 = new System.Windows.Forms.Label();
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
		this.GroupBox4.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		System.Drawing.Point location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		System.Drawing.Size size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 33);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1028, 522);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 8;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 496);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 457);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 4;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox3.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox4.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 434);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(767, 61);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 73);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 418);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 398);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 496);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnShowHide);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.btnShowHide.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnShowHide;
		location = new System.Drawing.Point(6, 19);
		button3.Location = location;
		this.btnShowHide.Name = "btnShowHide";
		System.Windows.Forms.Button button4 = this.btnShowHide;
		size = new System.Drawing.Size(81, 28);
		button4.Size = size;
		this.btnShowHide.TabIndex = 4;
		this.btnShowHide.Text = "Show 0";
		this.btnShowHide.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		size = new System.Drawing.Size(999, 429);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(87, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(918, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(786, 34);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(234, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(0, 0);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(536, 24);
		label4.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "E-21  Shop Inter Transfer Report";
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
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1022, 29);
		panel5.Size = size;
		this.Panel2.TabIndex = 9;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabShopSalesReport);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptShopInterTransferReport";
		this.Text = "E-21 Shop Inter TransferReport";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			lstShopInfo.ConfigureControl();
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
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

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				column.FormatString = string.Empty;
				column.AggregateFunction = AggregateFunction.Sum;
			}
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[20].Visible = false;
			grdAllRecords.RootTable.Columns[22].Visible = false;
			grdAllRecords.RootTable.Columns[24].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.HeaderLines = 2;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void SetConfigurationBaseSetting()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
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
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) >= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	private void ShowResult()
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				DateTime dateTime = DateTime.MinValue;
				DateTime minValue = DateTime.MinValue;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				long num = 0L;
				string empty2 = string.Empty;
				DateTime minValue2 = DateTime.MinValue;
				DateTime minValue3 = DateTime.MinValue;
				if (!IsValidate())
				{
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				minValue = dtpFromDate.Value.AddDays(-1.0);
				DataTable dataTable = new DataTable();
				Application.DoEvents();
				DataColumn column = new DataColumn("Shop ID", typeof(int));
				dataTable.Columns.Add(column);
				column = new DataColumn("Opn. Balance", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("OpenAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Stock In - W", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("StockInWAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Stock In - S", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("StockInSAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Stock Out - W", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("StockOutWAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Stock Out - S", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("StockOutSAmount", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("Sales", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("SalesAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Sales Return", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("SalesReturnAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Net Sales", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("NetSalesAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Prod/Purch In", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("ProductionINAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Prod/Purch Out", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("ProductionOutAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Physical", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				column = new DataColumn("PhysicalAmount", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("Closing Balance", typeof(double));
				dataTable.Columns.Add(column);
				column = new DataColumn("ClosingAmount", typeof(double));
				dataTable.Columns.Add(column);
				Application.DoEvents();
				UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable.Columns[0], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				if (Operators.CompareString(ctrlProductSelection.WhereString, string.Empty, TextCompare: false) != 0)
				{
					Application.DoEvents();
					empty = " SELECT tblShopProductInventory.shop_id , SUM(tblShopProductInventory.quantity) as quantity, SUM(tblShopProductInventory.quantity * tblDefProductPrice.product_price) AS Amount FROM tblShopProductInventory INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   WHERE (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND \n" + ctrlProductSelection.WhereString + "   AND (tblShopProductInventory.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND (tblDefProductPrice.end_date IS NULL)  Group BY tblShopProductInventory.shop_id";
				}
				else
				{
					Application.DoEvents();
					empty = " SELECT tblShopProductInventory.shop_id , SUM(tblShopProductInventory.quantity) as quantity, SUM(tblShopProductInventory.quantity * tblDefProductPrice.product_price) AS Amount FROM tblShopProductInventory INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0)   AND (tblShopProductInventory.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND (tblDefProductPrice.end_date IS NULL)  Group BY tblShopProductInventory.shop_id";
				}
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable2 = new DALReports().GetDataTable(empty);
				if (dataTable2.Rows.Count <= 0)
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeNotExisitsValidation"));
					Cursor = Cursors.Default;
					return;
				}
				foreach (DataRow row in dataTable2.Rows)
				{
					Application.DoEvents();
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = RuntimeHelpers.GetObjectValue(row["Shop_ID"]);
					dataRow2[1] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					dataRow2[2] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					dataTable.Rows.Add(dataRow2);
				}
				Application.DoEvents();
				flag = true;
				flag2 = true;
				empty = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + lstShopInfo.SelectedIDs + " AND Status = 'Close'";
				Application.DoEvents();
				DataRow dataRow3 = new DALReports().ReturnDataRow(empty);
				if ((dataRow3 != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[0]))) ? true : false)
				{
					flag3 = true;
					dateTime = Conversions.ToDate(dataRow3[0]);
					empty = "SELECT pcheck_id From tblPhysicalInventoryChecks WHERE (shop_id = " + lstShopInfo.SelectedIDs + ") AND (check_date = '" + Strings.Format(dateTime, "yyyy-MM-dd") + "')";
					Application.DoEvents();
					dataRow3 = new DALReports().ReturnDataRow(empty);
					if (dataRow3 != null)
					{
						num = (long)Math.Round(Conversion.Val(dataRow3[0].ToString()));
					}
					if (DateTime.Compare(dateTime.Date, minValue.Date) == 0)
					{
						if (Operators.CompareString(ctrlProductSelection.WhereString, "", TextCompare: false) == 0)
						{
							Application.DoEvents();
							empty = "SELECT tblPhysicalInventoryItems.shop_id , SUM(tblPhysicalInventoryItems.Physical_Quantity) as quantity, SUM(tblPhysicalInventoryItems.Physical_Quantity * tblDefProductPrice.product_price) AS Amount FROM tblDefProducts INNER JOIN  tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblPhysicalInventoryItems ON tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID WHERE (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + ") AND (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND   (tblPhysicalInventoryItems.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND ((start_date <=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00') AND (end_date >=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' OR end_date IS NULL))  Group By tblPhysicalInventoryItems.shop_id ORDER BY tblPhysicalInventoryItems.shop_id ";
						}
						else
						{
							Application.DoEvents();
							empty = "SELECT tblPhysicalInventoryItems.shop_id , SUM(tblPhysicalInventoryItems.Physical_Quantity) as quantity, SUM(tblPhysicalInventoryItems.Physical_Quantity * tblDefProductPrice.product_price) AS Amount FROM tblDefProducts INNER JOIN  tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblPhysicalInventoryItems ON tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID WHERE (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + ") AND (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND \n" + ctrlProductSelection.WhereString + "  AND (tblPhysicalInventoryItems.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND ((start_date <=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (end_date >= '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00') OR end_date IS NULL))  Group By tblPhysicalInventoryItems.shop_id ORDER BY tblPhysicalInventoryItems.shop_id ";
						}
						Application.DoEvents();
						Application.DoEvents();
						dataTable2 = new DALReports().GetDataTable(empty);
						if (dataTable2.Rows.Count != 0)
						{
							foreach (DataRow row2 in dataTable2.Rows)
							{
								Application.DoEvents();
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2[0] = RuntimeHelpers.GetObjectValue(row2["Shop_ID"]);
								dataRow2[1] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row2["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row2["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
								dataRow2[2] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row2["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row2["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
								dataTable.Rows.Add(dataRow2);
							}
						}
					}
					else if (DateTime.Compare(dateTime.Date, minValue.Date) > 0)
					{
						empty = "SELECT MAX(check_date) AS Check_Date From tblPhysicalInventoryChecks WHERE (shop_id = " + lstShopInfo.SelectedIDs + ") AND (status = 'Close') AND (check_date <= '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59')";
						Application.DoEvents();
						dataRow3 = new DALReports().ReturnDataRow(empty);
						if ((dataRow3 != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[0]))) ? true : false)
						{
							flag3 = true;
							flag2 = false;
							dateTime = Conversions.ToDate(dataRow3[0]);
							empty = "SELECT pcheck_id From tblPhysicalInventoryChecks WHERE (shop_id = " + lstShopInfo.SelectedIDs + ") AND (check_date = '" + Strings.Format(dateTime, "yyyy-MM-dd") + "')";
							Application.DoEvents();
							dataRow3 = new DALReports().ReturnDataRow(empty);
							if (dataRow3 != null)
							{
								num = (long)Math.Round(Conversion.Val(dataRow3[0].ToString()));
							}
							if (DateTime.Compare(dateTime.Date, minValue.Date) == 0)
							{
								if (Operators.CompareString(ctrlProductSelection.WhereString, "", TextCompare: false) == 0)
								{
									Application.DoEvents();
									empty = "SELECT tblPhysicalInventoryItems.shop_id, SUM(tblPhysicalInventoryItems.Physical_Quantity)As Physical_Quantity,  SUM(tblPhysicalInventoryItems.Physical_Quantity * tblDefProductPrice.product_price) AS Amount FROM tblDefProducts INNER JOIN  tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblPhysicalInventoryItems ON tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID WHERE (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + ") AND (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND   (tblPhysicalInventoryItems.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND ((start_date <=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (end_date >= '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' OR end_date IS NULL))  Group BY tblPhysicalInventoryItems.shop_id  ORDER BY  tblPhysicalInventoryItems.shop_id ";
								}
								else
								{
									Application.DoEvents();
									empty = "SELECT tblPhysicalInventoryItems.shop_id, SUM(tblPhysicalInventoryItems.Physical_Quantity)As Physical_Quantity,  SUM(tblPhysicalInventoryItems.Physical_Quantity * tblDefProductPrice.product_price) AS Amount FROM tblDefProducts INNER JOIN  tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblPhysicalInventoryItems ON tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID WHERE (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + ") AND (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0 ) AND " + ctrlProductSelection.WhereString + "  AND (tblPhysicalInventoryItems.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND ((start_date <=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (end_date >=  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' OR end_date IS NULL))  Group BY tblPhysicalInventoryItems.shop_id  ORDER BY  tblPhysicalInventoryItems.shop_id ";
								}
								Application.DoEvents();
								Application.DoEvents();
								dataTable2 = new DALReports().GetDataTable(empty);
								if (dataTable2.Rows.Count != 0)
								{
									foreach (DataRow row3 in dataTable2.Rows)
									{
										Application.DoEvents();
										DataRow dataRow2 = dataTable.NewRow();
										dataRow2[0] = RuntimeHelpers.GetObjectValue(row3["Shop_ID"]);
										dataRow2[1] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row3["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row3["quantity"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
										dataRow2[2] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row3["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row3["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
										dataTable.Rows.Add(dataRow2);
									}
								}
							}
							else
							{
								dateTime = dateTime.AddDays(1.0);
							}
						}
						else
						{
							flag3 = false;
							Application.DoEvents();
							if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"), string.Empty, TextCompare: false) != 0)
							{
								dateTime = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
							}
							else
							{
								flag = false;
							}
						}
					}
					else
					{
						dateTime = dateTime.AddDays(1.0);
					}
				}
				else
				{
					flag3 = false;
					Application.DoEvents();
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"), string.Empty, TextCompare: false) != 0)
					{
						dateTime = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
					}
					else
					{
						flag = false;
					}
				}
				if (!flag)
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNtFoundBussStartDt"));
					return;
				}
				Application.DoEvents();
				Application.DoEvents();
				if (flag3 & (DateTime.Compare(minValue.Date, dateTime.Date) >= 0) & flag2)
				{
					Application.DoEvents();
					Application.DoEvents();
					empty = "SELECT tblShopProductInventory.shop_id, SUM(ISNULL(tblShopProductInventory.Closing_Inv, 0) + ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0) + ISNULL(S_Adjustment.Adjustment, 0) - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN  '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + lstShopInfo.SelectedIDs + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS STockOut FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN  '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production FROM tblProductionInventory WHERE (transaction_date BETWEEN  '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + lstShopInfo.SelectedIDs + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND " + ctrlProductSelection.WhereString + "  AND (tblShopProductInventory.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND (tblDefProductPrice.end_date IS NULL)  Group BY tblShopProductInventory.shop_id";
				}
				else if (flag2 & !flag3)
				{
					Application.DoEvents();
					Application.DoEvents();
					empty = "SELECT tblShopProductInventory.shop_id, SUM(ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0)  + ISNULL(S_Adjustment.Adjustment, 0) - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + lstShopInfo.SelectedIDs + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS STockOut FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN  '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00') GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production FROM tblProductionInventory WHERE (transaction_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + lstShopInfo.SelectedIDs + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND " + ctrlProductSelection.WhereString + " AND (tblShopProductInventory.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND (tblDefProductPrice.end_date IS NULL)  Group BY tblShopProductInventory.shop_id";
				}
				else if (!flag2)
				{
					Application.DoEvents();
					Application.DoEvents();
					empty = "SELECT tblShopProductInventory.shop_id, SUM( ISNULL(Phy.Physical_Quantity, 0) + ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0) + ISNULL(S_Adjustment.Adjustment, 0) - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN  '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + lstShopInfo.SelectedIDs + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS STockOut FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN  '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + minValue.Date.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date  BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date  BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(minValue, "yyyy-MM-dd") + " 23:59:59' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + lstShopInfo.SelectedIDs + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production FROM tblProductionInventory WHERE (transaction_date BETWEEN '" + dateTime.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + minValue.Date.ToString("yyyy-MM-dd") + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + lstShopInfo.SelectedIDs + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID LEFT OUTER JOIN  (Select shop_id ,tblPhysicalInventoryItems.Product_Item_ID,tblPhysicalInventoryItems.Physical_Quantity From tblPhysicalInventoryItems Where  (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + " ))Phy ON tblShopProductInventory.shop_id = Phy.shop_id AND  tblShopProductInventory.product_item_id = Phy.product_item_id  INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblDefProducts.line_item_id IN (" + ctrlProductSelection.BasicLineItemIDs + ")) AND (tblDefProducts.status <> 0) AND " + ctrlProductSelection.WhereString + "  AND (tblShopProductInventory.shop_id =  " + lstShopInfo.SelectedIDs + " ) AND (tblDefProductPrice.end_date IS NULL)  Group BY tblShopProductInventory.shop_id";
				}
				Application.DoEvents();
				Application.DoEvents();
				dataTable2 = new DALReports().GetDataTable(empty);
				if (dataTable2.Rows.Count != 0)
				{
					foreach (DataRow row4 in dataTable2.Rows)
					{
						Application.DoEvents();
						dataRow3 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row4[0]));
						if (dataRow3 != null)
						{
							dataRow3[1] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row4["ClosingStock"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row4["ClosingStock"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						}
					}
				}
				minValue2 = dtpFromDate.Value;
				minValue3 = dtpToDate.Value;
				Application.DoEvents();
				Application.DoEvents();
				DataTable stockIn = GetStockIn(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable stockOut = GetStockOut(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable stockInS = GetStockInS(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable stockOutS = GetStockOutS(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable salesandSalesReturn = GetSalesandSalesReturn(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable productionINandOUT = GetProductionINandOUT(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				Application.DoEvents();
				DataTable physical = GetPhysical(lstShopInfo.SelectedIDs, minValue2, minValue3, ctrlProductSelection.WhereString);
				if (stockIn.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", stockIn.Columns["receive_shop_id"], isPrimaryKey: true);
					stockIn.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				if (stockOut.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", stockOut.Columns["dispatch_shop_id"], isPrimaryKey: true);
					stockOut.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				if (stockInS.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", stockInS.Columns["receive_shop_id"], isPrimaryKey: true);
					stockInS.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				if (stockOutS.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", stockOutS.Columns["dispatch_shop_id"], isPrimaryKey: true);
					stockOutS.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				if (salesandSalesReturn.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", salesandSalesReturn.Columns["shop_id"], isPrimaryKey: true);
					salesandSalesReturn.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				if (productionINandOUT.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", productionINandOUT.Columns["shop_id"], isPrimaryKey: true);
					productionINandOUT.Constraints.Add(constraint2);
				}
				if (physical.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PK", physical.Columns["shop_id"], isPrimaryKey: true);
					physical.Constraints.Add(constraint2);
				}
				Application.DoEvents();
				string empty3 = string.Empty;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				double num17 = 0.0;
				double num18 = 0.0;
				double num19 = 0.0;
				double num20 = 0.0;
				double num21 = 0.0;
				double num22 = 0.0;
				double num23 = 0.0;
				double num24 = 0.0;
				double num25 = 0.0;
				DataRow dataRow7 = null;
				foreach (DataRow row5 in dataTable.Rows)
				{
					Application.DoEvents();
					dataRow7 = ((stockIn.Rows.Count <= 0) ? null : stockIn.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[3] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["StockInQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["StockInQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[4] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					dataRow7 = ((stockOut.Rows.Count <= 0) ? null : stockOut.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[7] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["STockOutqty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["STockOutqty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[8] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					dataRow7 = ((stockInS.Rows.Count <= 0) ? null : stockInS.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[5] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["StockInQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["StockInQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[6] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					dataRow7 = ((stockOutS.Rows.Count <= 0) ? null : stockOutS.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[9] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["STockOutqty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["STockOutqty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[10] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					dataRow7 = ((salesandSalesReturn.Rows.Count <= 0) ? null : salesandSalesReturn.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[11] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalSalesQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalSalesQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[12] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["TotalSalesAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["TotalSalesAmount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[13] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["ReturnQty"].ToString()) * -1.0, global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["ReturnQty"].ToString()) * -1.0, global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[14] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["ReturnAmount"].ToString()) * -1.0, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["ReturnAmount"].ToString()) * -1.0, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					Application.DoEvents();
					row5[15] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row5[11].ToString()) - Conversion.Val(row5[13].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row5[11].ToString()) - Conversion.Val(row5[13].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True).ToString()));
					row5[16] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row5[12].ToString()) - Conversion.Val(row5[14].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True).ToString(), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row5[12].ToString()) - Conversion.Val(row5[14].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True).ToString()));
					dataRow7 = ((productionINandOUT.Rows.Count <= 0) ? null : productionINandOUT.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[17] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["SIQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["SIQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[18] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["SIAmt"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["SIAmt"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[19] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["SOQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["SOQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[20] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["SOAmt"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["SOAmt"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					dataRow7 = ((physical.Rows.Count <= 0) ? null : physical.Rows.Find(RuntimeHelpers.GetObjectValue(row5[0])));
					if (dataRow7 != null)
					{
						Application.DoEvents();
						row5[21] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["PhysicalQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["PhysicalQty"].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
						row5[22] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(dataRow7["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(dataRow7["Amount"].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					}
					Application.DoEvents();
					row5[23] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row5[1].ToString()) + Conversion.Val(row5[5].ToString()) + Conversion.Val(row5[3].ToString()) + Conversion.Val(row5[13].ToString()) + Conversion.Val(row5[17].ToString()) + Conversion.Val(row5[21].ToString()) - Conversion.Val(row5[9].ToString()) - Conversion.Val(row5[7].ToString()) - Conversion.Val(row5[11].ToString()) - Conversion.Val(row5[19].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row5[1].ToString()) + Conversion.Val(row5[5].ToString()) + Conversion.Val(row5[3].ToString()) + Conversion.Val(row5[13].ToString()) + Conversion.Val(row5[17].ToString()) + Conversion.Val(row5[21].ToString()) - Conversion.Val(row5[9].ToString()) - Conversion.Val(row5[7].ToString()) - Conversion.Val(row5[11].ToString()) - Conversion.Val(row5[19].ToString()), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
					row5[24] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.FormatNumber(Conversion.Val(row5[2].ToString()) + Conversion.Val(row5[6].ToString()) + Conversion.Val(row5[4].ToString()) + Conversion.Val(row5[14].ToString()) + Conversion.Val(row5[18].ToString()) + Conversion.Val(row5[22].ToString()) - Conversion.Val(row5[10].ToString()) - Conversion.Val(row5[8].ToString()) - Conversion.Val(row5[12].ToString()) - Conversion.Val(row5[20].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True), "", TextCompare: false) == 0, 0, Strings.FormatNumber(Conversion.Val(row5[2].ToString()) + Conversion.Val(row5[6].ToString()) + Conversion.Val(row5[4].ToString()) + Conversion.Val(row5[14].ToString()) + Conversion.Val(row5[18].ToString()) + Conversion.Val(row5[22].ToString()) - Conversion.Val(row5[10].ToString()) - Conversion.Val(row5[8].ToString()) - Conversion.Val(row5[12].ToString()) - Conversion.Val(row5[20].ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True)));
				}
				grdAllRecords.DataSource = null;
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					TabShopSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					Application.DoEvents();
					ApplyGridSettings();
					btnShowHide.Text = "Hide 0";
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Shop Inter Transfer Report of " + lstShopInfo.SelectedItems + " Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				Cursor = Cursors.Default;
				throw ex2;
			}
		}
	}

	private DataTable GetStockIn(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT tblStrs.receive_shop_id, SUM(isnull(tblStrItems.receive_quantity,0)) AS StockInQty, SUM(isnull(tblStrItems.receive_quantity * tblDefProductPrice.product_price,0)) AS TotalAmount FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN    tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id  WHERE " + strWhereCertia + " AND  (tblStrs.receive_shop_id = " + strShopId + ") AND (tblStrs.receive_status = 'Received') AND (tblStrs.receive_date between  '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59' )  AND (tblDefProductPrice.end_date IS NULL) AND (tblDefShops.shop_group_id =1)  GROUP BY tblStrs.receive_shop_id ORDER BY  tblStrs.receive_shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetStockOut(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT tblStrs.dispatch_shop_id , (SUM(  ISNULL(tblStrItems.dispatch_quantity, 0)) - SUM( ISNULL(ChildStrs.ChildStrQty, 0))  - ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0)) AS STockOutqty, (SUM(ISNULL(tblStrItems.dispatch_quantity, 0)) - sum(ISNULL(ChildStrs.ChildStrQty,0)) - SUM(isnull(tblStrItemAdjustment.str_Shop_Adj,0)))* sum( DISTINCT ISNULL(tblDefProductPrice.product_price, 0)) AS TotalAmount FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND        tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductitem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN    tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id  LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_shop_id = " + strShopId + ")  AND " + strWhereCertia + " AND (tblStrs.dispatch_date BETWEEN '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59') AND (tblDefProductPrice.end_date IS NULL) AND (tblDefShops.shop_group_id =1)  GROUP BY tblStrs.dispatch_shop_id ORDER BY tblStrs.dispatch_shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetStockInS(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT tblStrs.receive_shop_id, SUM(isnull(tblStrItems.receive_quantity,0)) AS StockInQty, SUM(isnull(tblStrItems.receive_quantity * tblDefProductPrice.product_price,0)) AS TotalAmount FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN    tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id  WHERE " + strWhereCertia + "  AND  (tblStrs.receive_shop_id = " + strShopId + ") AND (tblStrs.receive_status = 'Received') AND (tblStrs.receive_date between  '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59' )  AND (tblDefProductPrice.end_date IS NULL)AND (tblDefShops.shop_group_id =2)  GROUP BY tblStrs.receive_shop_id ORDER BY  tblStrs.receive_shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetStockOutS(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT tblStrs.dispatch_shop_id , (SUM(  ISNULL(tblStrItems.dispatch_quantity, 0)) - SUM( ISNULL(ChildStrs.ChildStrQty, 0))  - ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0)) AS STockOutqty, (SUM(ISNULL(tblStrItems.dispatch_quantity, 0)) - sum(ISNULL(ChildStrs.ChildStrQty,0)) - SUM(isnull(tblStrItemAdjustment.str_Shop_Adj,0)))* sum( DISTINCT ISNULL(tblDefProductPrice.product_price, 0)) AS TotalAmount FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND        tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductitem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update'  ) AND (tblStrs.dispatch_shop_id = " + strShopId + ")  AND " + strWhereCertia + " AND (tblStrs.dispatch_date BETWEEN '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59') AND (tblDefProductPrice.end_date IS NULL) AND (tblDefShops.shop_group_id =2) GROUP BY tblStrs.dispatch_shop_id ORDER BY tblStrs.dispatch_shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetSalesandSalesReturn(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT test.shop_id, (SUM(test.salesqty)+SUM(isnull(test.returnqty,0))) AS TotalSalesQty, (SUM(test.salesamount)+SUM(isnull(test.returnamount,0))) AS TotalSalesAmount, isnull(SUM(test.returnqty),0) AS ReturnQty, isnull(SUM(test.returnamount),0) AS ReturnAmount, (sum(test.Discount)+sum(test.Mem_Discount)+sum(test.mark_discount)-sum(test.adjustment_amount)) as Discount  From (SELECT tblSales.shop_id, abs(tblSalesLineItems.qty) AS SalesQty, (tblSalesLineItems.Unit_price * abs(tblSalesLineItems.qty)) AS SalesAmount, CASE WHEN tblsaleslineitems.qty < 0 THEN isnull(tblsaleslineitems.qty,0) END AS ReturnQty, CASE WHEN tblsaleslineitems.qty < 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Discount, isnull(tblsaleslineitems.mem_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Mem_Discount, (isnull(tblsales.Mark_Discount,0)* ((tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty),0))/(SELECT CASE WHEN SUM(unit_price * abs(qty))=0 THEN 1 ELSE SUM(unit_price * abs(qty)) END FROM tblsaleslineitems WHERE sale_id = tblsales.sale_id AND shop_id = tblsales.shop_id))) AS mark_discount, (isnull(tblsales.adjustment_amount,0)* ((tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty),0))/(SELECT CASE WHEN SUM(unit_price * abs(qty))=0 THEN 1 ELSE SUM(unit_price * abs(qty)) END FROM tblsaleslineitems WHERE sale_id = tblsales.sale_id AND shop_id = tblsales.shop_id))) AS adjustment_amount, tblSales.Sale_date FROM tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.product_item_id = tblProductItem.product_item_id INNER JOIN      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN             tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE " + strWhereCertia + " AND (tblDefProductPrice.end_date is null ) And (tblSales.shop_id = " + strShopId + ") AND  tblSales.sale_date BETWEEN '" + Strings.Format(dtSD, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtED, "yyyy-MM-dd") + " 23:59:59' )as test Group by test.shop_id order by test.shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetProductionINandOUT(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = "SELECT shop_id, sum(isnull(Production.StockOut,0)) as SOQty, sum(isnull(Production.stockoutAmount,0)) as SOAmt, sum(isnull(Production.stockin,0)) as SIQty, sum(isnull(Production.stockinamount,0)) as SIAmt From  (select tblProductionInventory.shop_id, CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity,0)) END AS StockOut, CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity * tblDefProductPrice.product_price,0)) END AS StockOutAmount, CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity,0) END AS StockIn, CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity * tblDefProductPrice.product_price,0) END AS StockInAmount FROM tblProductItem INNER JOIN tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE (tblProductionInventory.transaction_date between '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59') AND (tblProductionInventory.shop_id =" + strShopId + ")  AND (tblDefProductPrice.end_date IS NULL)AND " + strWhereCertia + " ) as Production GROUP BY shop_id ORDER BY shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetPhysical(string strShopId, DateTime dtSD, DateTime dtED, string strWhereCertia)
	{
		try
		{
			string strSql = " SELECT     tblShopWastageDetails.shop_id, sum(tblShopWastageDetails.Qty) AS PhysicalQty, SUM(isnull(tblShopWastageDetails.Qty* tblDefProductPrice.product_price,0))as Amount FROM         tblProductItem  INNER JOIN      tblShopWastageDetails ON tblProductItem.Product_Item_ID = tblShopWastageDetails.Product_Item_ID INNER JOIN      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN      tblDefCombinitions ON tblDefCombinitions.Combinition_id = tblProductItem.Combinition_ID INNER JOIN                      tblDefWastages ON tblShopWastageDetails.wastage_id = tblDefWastages.wastage_id WHERE  tblShopWastageDetails.Dated  between '" + dtSD.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtED.Date.ToString("yyyy-MM-dd") + " 23:59:59'             AND (tblShopWastageDetails.shop_id = " + strShopId + ")              AND (tblDefProductPrice.end_date IS NULL)                 AND " + strWhereCertia + "  AND  (tblDefWastages.field_name = 'PhyInv Wastage') GROUP BY tblShopWastageDetails.shop_id ORDER BY tblShopWastageDetails.shop_id";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnShowHide_Click(object sender, EventArgs e)
	{
		try
		{
			foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetTotalRow().Cells)
			{
				if (Operators.ConditionalCompareObjectEqual(item.Value, 0, TextCompare: false))
				{
					switch (item.Column.Index)
					{
					case 1:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 3:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 5:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 7:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 9:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 11:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 13:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 15:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 17:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 19:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 21:
						item.Column.Visible = !item.Column.Visible;
						break;
					case 23:
						item.Column.Visible = !item.Column.Visible;
						break;
					}
				}
			}
			if (Operators.CompareString(btnShowHide.Text, "Hide 0", TextCompare: false) == 0)
			{
				btnShowHide.Text = "Show 0";
			}
			else
			{
				btnShowHide.Text = "Hide 0";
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

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			dtpFromDate.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (tbl == null)
			{
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
