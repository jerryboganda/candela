using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class rptMonthlySaleTrendReport : Form, IGeneral
{
	private enum EnumGridSaleTrend
	{
		ProductCode,
		ProductName,
		Color,
		Qty,
		SaleMonth
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMonthlySaleTrendReport")]
	private TabControl _TabMonthlySaleTrendReport;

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

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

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

	[AccessedThroughProperty("lblrptTitle")]
	private Label _lblrptTitle;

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

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkHideSizes")]
	private CheckBox _chkHideSizes;

	[AccessedThroughProperty("chkHideMonths")]
	private CheckBox _chkHideMonths;

	[AccessedThroughProperty("chkHideZeroColumns")]
	private CheckBox _chkHideZeroColumns;

	[AccessedThroughProperty("chkHideZeroRows")]
	private CheckBox _chkHideZeroRows;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private int intColCount;

	private int intGlbColCount;

	private DataTable DtProductSale;

	internal virtual TabControl TabMonthlySaleTrendReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMonthlySaleTrendReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMonthlySaleTrendReport = value;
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

	internal virtual Label lblrptTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblrptTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblrptTitle = value;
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

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductGroup = value;
		}
	}

	internal virtual CheckBox chkHideSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideMonths_CheckedChanged;
			if (_chkHideSizes != null)
			{
				_chkHideSizes.CheckedChanged -= value2;
			}
			_chkHideSizes = value;
			if (_chkHideSizes != null)
			{
				_chkHideSizes.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHideMonths
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideMonths;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideMonths_CheckedChanged;
			if (_chkHideMonths != null)
			{
				_chkHideMonths.CheckedChanged -= value2;
			}
			_chkHideMonths = value;
			if (_chkHideMonths != null)
			{
				_chkHideMonths.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHideZeroColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideZeroColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideMonths_CheckedChanged;
			if (_chkHideZeroColumns != null)
			{
				_chkHideZeroColumns.CheckedChanged -= value2;
			}
			_chkHideZeroColumns = value;
			if (_chkHideZeroColumns != null)
			{
				_chkHideZeroColumns.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHideZeroRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideZeroRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideMonths_CheckedChanged;
			if (_chkHideZeroRows != null)
			{
				_chkHideZeroRows.CheckedChanged -= value2;
			}
			_chkHideZeroRows = value;
			if (_chkHideZeroRows != null)
			{
				_chkHideZeroRows.CheckedChanged += value2;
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

	public rptMonthlySaleTrendReport()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.TabMonthlySaleTrendReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkHideZeroColumns = new System.Windows.Forms.CheckBox();
		this.chkHideMonths = new System.Windows.Forms.CheckBox();
		this.chkHideZeroRows = new System.Windows.Forms.CheckBox();
		this.chkHideSizes = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lblrptTitle = new System.Windows.Forms.Label();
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
		this.TabMonthlySaleTrendReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabMonthlySaleTrendReport.Controls.Add(this.TabPgCriteria);
		this.TabMonthlySaleTrendReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabMonthlySaleTrendReport = this.TabMonthlySaleTrendReport;
		System.Drawing.Point location = new System.Drawing.Point(5, 31);
		tabMonthlySaleTrendReport.Location = location;
		System.Windows.Forms.TabControl tabMonthlySaleTrendReport2 = this.TabMonthlySaleTrendReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMonthlySaleTrendReport2.Margin = margin;
		this.TabMonthlySaleTrendReport.Name = "TabMonthlySaleTrendReport";
		System.Windows.Forms.TabControl tabMonthlySaleTrendReport3 = this.TabMonthlySaleTrendReport;
		location = new System.Drawing.Point(0, 0);
		tabMonthlySaleTrendReport3.Padding = location;
		this.TabMonthlySaleTrendReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMonthlySaleTrendReport4 = this.TabMonthlySaleTrendReport;
		System.Drawing.Size size = new System.Drawing.Size(1026, 525);
		tabMonthlySaleTrendReport4.Size = size;
		this.TabMonthlySaleTrendReport.TabIndex = 0;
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
		size = new System.Drawing.Size(1018, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 458);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(239, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 3;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 4);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 2;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 427);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 12;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(7, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 412);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.grpDateRange);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(768, 62);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.Label1);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(9, 9);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(232, 43);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 0;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 1;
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
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 71);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(768, 425);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 400);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1018, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkHideZeroColumns);
		this.GroupBox2.Controls.Add(this.chkHideMonths);
		this.GroupBox2.Controls.Add(this.chkHideZeroRows);
		this.GroupBox2.Controls.Add(this.chkHideSizes);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.chkHideZeroColumns.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHideZeroColumns;
		location = new System.Drawing.Point(705, 30);
		checkBox3.Location = location;
		this.chkHideZeroColumns.Name = "chkHideZeroColumns";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHideZeroColumns;
		size = new System.Drawing.Size(116, 17);
		checkBox4.Size = size;
		this.chkHideZeroColumns.TabIndex = 4;
		this.chkHideZeroColumns.Text = "Hide Zero Columns";
		this.chkHideZeroColumns.UseVisualStyleBackColor = true;
		this.chkHideMonths.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHideMonths;
		location = new System.Drawing.Point(914, 30);
		checkBox5.Location = location;
		this.chkHideMonths.Name = "chkHideMonths";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHideMonths;
		size = new System.Drawing.Size(86, 17);
		checkBox6.Size = size;
		this.chkHideMonths.TabIndex = 4;
		this.chkHideMonths.Text = "Hide Months";
		this.chkHideMonths.UseVisualStyleBackColor = true;
		this.chkHideZeroRows.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHideZeroRows;
		location = new System.Drawing.Point(596, 30);
		checkBox7.Location = location;
		this.chkHideZeroRows.Name = "chkHideZeroRows";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHideZeroRows;
		size = new System.Drawing.Size(103, 17);
		checkBox8.Size = size;
		this.chkHideZeroRows.TabIndex = 4;
		this.chkHideZeroRows.Text = "Hide Zero Rows";
		this.chkHideZeroRows.UseVisualStyleBackColor = true;
		this.chkHideSizes.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkHideSizes;
		location = new System.Drawing.Point(827, 30);
		checkBox9.Location = location;
		this.chkHideSizes.Name = "chkHideSizes";
		System.Windows.Forms.CheckBox checkBox10 = this.chkHideSizes;
		size = new System.Drawing.Size(76, 17);
		checkBox10.Size = size;
		this.chkHideSizes.TabIndex = 4;
		this.chkHideSizes.Text = "Hide Sizes";
		this.chkHideSizes.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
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
		size = new System.Drawing.Size(999, 436);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(584, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.lblrptTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblrptTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblrptTitle;
		location = new System.Drawing.Point(2, 3);
		label3.Location = location;
		this.lblrptTitle.Name = "lblrptTitle";
		System.Windows.Forms.Label label4 = this.lblrptTitle;
		size = new System.Drawing.Size(584, 24);
		label4.Size = size;
		this.lblrptTitle.TabIndex = 10;
		this.lblrptTitle.Text = "C-51  Monthly Sales Trend Report";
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
		size = new System.Drawing.Size(1027, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(792, 33);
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
		size = new System.Drawing.Size(232, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 13;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.lblrptTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 26);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMonthlySaleTrendReport);
		this.KeyPreview = true;
		this.Name = "rptMonthlySaleTrendReport";
		this.Text = "C-51  Monthly Sales Trend Report";
		this.TabMonthlySaleTrendReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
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
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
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
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				string[] array = default(string[]);
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					array = ModUtlVariables.gstrSelectedAttribute.Split(',');
				}
				if (array == null)
				{
					int num = 0;
				}
				else
				{
					array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num = array.Length;
				}
				bool flag = false;
				int num2 = grdAllRecords.RootTable.Columns.Count - 1;
				int num3 = 3;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num3].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[num3].AggregateFunction = AggregateFunction.Sum;
					num3++;
				}
				int num6 = grdAllRecords.RootTable.Columns.Count - 1;
				int num7 = 4;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num7].Key, "Total Sales", TextCompare: false) == 0)
					{
						flag = true;
					}
					if ((!flag || Operators.CompareString(grdAllRecords.RootTable.Columns[num7].Key, "Total Sales", TextCompare: false) == 0) && 0 == 0 && grdAllRecords.RootTable.Columns.Count >= intGlbColCount)
					{
						grdAllRecords.RootTable.Columns[num7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[num7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					}
					num7++;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array2 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num9 = array2.Length - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num5 = num9;
						if (num11 <= num5)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array2[num10].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array2[num10].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num10++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					grdAllRecords.RootTable.Columns[3].Visible = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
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
				StringBuilder stringBuilder = new StringBuilder();
				DALReports dALReports = new DALReports();
				string value = "";
				if (!IsValidate())
				{
					return;
				}
				DtProductSale = new DataTable();
				Cursor = Cursors.WaitCursor;
				if (chkProductGroup.Checked)
				{
					frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
					frmAttributeSelection2.ShowInTaskbar = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
					frmAttributeSelection2.ShowDialog();
				}
				else
				{
					ModUtlVariables.gstrSelectedAttribute = "";
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine("SELECT TOP 100 PERCENT dbo.tblProductItem.Product_Item_ID as Product_Item_ID,dbo.tblDefProducts.Product_number as [Product Code], dbo.tblDefProducts.Item_Name as [Product Name],");
				stringBuilder.AppendLine("dbo.tblDefCombinitions.field_code as Color,ROUND(SUM(dbo.tblSalesLineItems.qty), " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ") as Qty,");
				stringBuilder.AppendLine("LEFT(DATENAME([month], dbo.tblSales.sale_date), 3) + '-' + DATENAME([Year], dbo.tblSales.sale_date) AS [Sale Month]");
				stringBuilder.AppendLine(" FROM dbo.tblSalesLineItems");
				stringBuilder.AppendLine(" INNER Join dbo.tblSales ON dbo.tblSalesLineItems.sale_id = dbo.tblSales.sale_id AND");
				stringBuilder.AppendLine(" dbo.tblSalesLineItems.shop_id = dbo.tblSales.shop_id INNER Join");
				Application.DoEvents();
				stringBuilder.AppendLine(" dbo.tblProductItem ON dbo.tblSalesLineItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder.AppendLine(" dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN");
				stringBuilder.AppendLine(" dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id");
				stringBuilder.AppendLine(" INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id");
				stringBuilder.AppendLine(" WHERE  (dbo.tblSales.sale_date between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' and  '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "' )");
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + strShopIDs + ")");
				stringBuilder.AppendLine($" AND {ctrlProductSelection.WhereString} ");
				Application.DoEvents();
				stringBuilder.AppendLine(" GROUP BY dbo.tblDefCombinitions.field_code, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.item_Name,dbo.tblProductItem.Product_Item_ID,");
				stringBuilder.AppendLine(" LEFT(DATENAME([month], dbo.tblSales.sale_date), 3) + '-' + DATENAME([Year], dbo.tblSales.sale_date)");
				stringBuilder.AppendLine(" ORDER BY dbo.tblDefProducts.Product_Number, dbo.tblDefCombinitions.field_code,LEFT(DATENAME([month], dbo.tblSales.sale_date), 3) + '-' + DATENAME([Year], dbo.tblSales.sale_date)");
				if (DtProductSale.Rows.Count > 0)
				{
					DtProductSale.Rows.Clear();
				}
				Application.DoEvents();
				Application.DoEvents();
				DtProductSale = dALReports.GetDataTable(stringBuilder.ToString());
				DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()];
				dataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[" + dataTable.Columns[1].ColumnName.ToString() + "] in (" + ctrlProductSelection.lstLineItems.SelectedIDs + ")", "[Size Code]").ToTable();
				DataColumn dataColumn;
				foreach (DataRow row in dataTable.Rows)
				{
					Application.DoEvents();
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = row["Size Code"].ToString();
					Application.DoEvents();
					if (!DtProductSale.Columns.Contains("" + row["Size Code"].ToString()))
					{
						DtProductSale.Columns.Add(dataColumn);
					}
				}
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Total Stock";
				DtProductSale.Columns.Add(dataColumn);
				int num = 0;
				int num2 = (int)DateAndTime.DateDiff(DateInterval.Month, dtpFromDate.Value.Date, dtpToDate.Value.Date);
				num = 0;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					dataColumn2.ColumnName = dtpFromDate.Value.AddMonths(num).ToString("MMM").ToString() + "-" + dtpFromDate.Value.AddMonths(num).Year;
					Application.DoEvents();
					if (!DtProductSale.Columns.Contains("" + dtpFromDate.Value.AddMonths(num).ToString("MMM").ToString() + "-" + dtpFromDate.Value.AddMonths(num).Year))
					{
						DtProductSale.Columns.Add(dataColumn2);
					}
					num++;
				}
				int num5 = DtProductSale.Rows.Count - 1;
				num = 0;
				string left = default(string);
				string left2 = default(string);
				while (true)
				{
					int num6 = num;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					Application.DoEvents();
					bool flag;
					if ((Operators.CompareString(left, DtProductSale.Rows[num]["Product Code"].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left2, DtProductSale.Rows[num]["Color"].ToString(), TextCompare: false) == 0))
					{
						flag = true;
					}
					else
					{
						flag = false;
						value = Conversions.ToString(num);
						left = DtProductSale.Rows[num]["Product Code"].ToString();
						left2 = DtProductSale.Rows[num]["Color"].ToString();
					}
					int num7 = 5;
					int num8 = DtProductSale.Columns.Count - 1;
					int num9 = num7;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						Application.DoEvents();
						if (Operators.CompareString(DtProductSale.Rows[num]["Sale Month"].ToString(), DtProductSale.Columns[num9].ColumnName, TextCompare: false) == 0)
						{
							DtProductSale.Rows[Conversions.ToInteger(value)][num9] = Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(DtProductSale.Rows[Conversions.ToInteger(value)][num9])), 0, RuntimeHelpers.GetObjectValue(DtProductSale.Rows[Conversions.ToInteger(value)][num9])), Conversions.ToDouble(DtProductSale.Rows[num]["Qty"].ToString()));
						}
						num9++;
					}
					if (flag)
					{
						DtProductSale.Rows[num].Delete();
					}
					num++;
				}
				DtProductSale.Columns.Remove("Sale Month");
				DtProductSale.Columns.Remove("Qty");
				DataColumn dataColumn3 = new DataColumn("Total Sales");
				dataColumn3.DataType = typeof(double);
				DtProductSale.Columns.Add(dataColumn3);
				int num11 = 3;
				double num12 = 0.0;
				int num13 = DtProductSale.Rows.Count - 1;
				num = 0;
				int num16;
				while (true)
				{
					int num14 = num;
					int num4 = num13;
					if (num14 > num4)
					{
						break;
					}
					Application.DoEvents();
					int num15 = DtProductSale.Columns.Count - 2;
					num16 = num11;
					while (true)
					{
						int num17 = num16;
						num4 = num15;
						if (num17 > num4)
						{
							break;
						}
						Application.DoEvents();
						if (DtProductSale.Rows[num].RowState != DataRowState.Deleted)
						{
							num12 += Conversions.ToDouble(Interaction.IIf(Operators.CompareString(DtProductSale.Rows[num][num16 + 1].ToString(), string.Empty, TextCompare: false) == 0, 0, DtProductSale.Rows[num][num16 + 1].ToString()));
						}
						num16++;
					}
					if (DtProductSale.Rows[num].RowState != DataRowState.Deleted)
					{
						DtProductSale.Rows[num]["Total Sales"] = num12;
					}
					num12 = 0.0;
					num++;
				}
				num16 = DtProductSale.Columns.Count;
				DtProductSale.AcceptChanges();
				num16--;
				intGlbColCount = num16;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				MergeStock(DtProductSale);
				DtProductSale = global::Utility.Utility.GetFilterDataFromDataTable(DtProductSale, "", "[Product Code], Color").ToTable("Prod");
				if (chkProductGroup.Checked && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					Application.DoEvents();
					DtProductSale = ModUtlGlobalFunctions.MergeProductAttribute(DtProductSale, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = DtProductSale;
				grdAllRecords.RetrieveStructure();
				if (DtProductSale != null)
				{
					if (DtProductSale.Rows.Count > 0)
					{
						chkHideMonths_CheckedChanged(this, null);
						TabMonthlySaleTrendReport.SelectTab(TabPgResult);
						Cursor = Cursors.Default;
						Application.DoEvents();
						ApplyGridSettings();
						UiCtrlGridBar1.txtGridTitle.Text = string.Format("Monthly Sale Trend Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
					else
					{
						ModUtlGlobalFunctions.EndProgressBar(this);
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
						Cursor = Cursors.Default;
					}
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

	public void MergeStock(DataTable dtMain)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			DALReports dALReports = new DALReports();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			Application.DoEvents();
			text = " SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS [Product Code], dbo.tblDefProducts.item_name AS [Product Name],   dbo.tblDefSizes.field_code AS [Size], tblDefCombinitions.field_code AS Colour, SUM(dbo.tblShopProductInventory.quantity) AS Quantity, dbo.tblDefProductPrice.product_price AS Price,  SUM(ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProductPrice.product_price, 2)) AS [Value], ISNULL(dbo.tblProductItem.Avg_Cost_Price,   0) AS [Cost Price], SUM(ROUND(dbo.tblShopProductInventory.quantity * ISNULL(dbo.tblProductItem.Avg_Cost_Price, 0), 2)) AS [Cost Value],   SUM(ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProductPrice.product_price, 2)  - ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProducts.Average_cost, 2)) AS Difference, SUM(dbo.tblShopProductInventory.closing_inv)   AS ClosingInv   , tblProductItem.Product_Item_ID FROM         dbo.tblDefProducts INNER JOIN  dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN   dbo.tblShopProductInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblShopProductInventory.Product_Item_ID INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id";
			text += $" AND {ctrlProductSelection.WhereString} ";
			text = text + " And (tblShopProductInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")) ";
			Application.DoEvents();
			Application.DoEvents();
			text += " group by  dbo.tblDefProducts.Product_number, dbo.tblDefProducts.item_name, dbo.tblDefSizes.field_code, dbo.tblDefProductPrice.product_price,  ISNULL(dbo.tblProductItem.Avg_Cost_Price, 0), tblDefCombinitions.field_Name,tblDefCombinitions.field_code , tblProductItem.Product_Item_ID";
			text += " ORDER BY dbo.tblDefProducts.Product_number DESC, dbo.tblDefCombinitions.field_code DESC";
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Rows.Clear();
			}
			Application.DoEvents();
			Application.DoEvents();
			dataTable = dALReports.GetDataTable(text);
			if (dataTable == null || dataTable.Rows.Count <= 0)
			{
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			foreach (DataRow row in dataTable.Rows)
			{
				Application.DoEvents();
				DataTable dataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dtMain, "[Product Code]='" + row["Product Code"].ToString() + "' and Color='" + row["Colour"].ToString() + "' ").ToTable("DTF");
				if (dataTable3.Rows.Count <= 0)
				{
					DataRow dataRow2 = dtMain.NewRow();
					dataRow2["Product Code"] = row["Product Code"].ToString();
					dataRow2["Product Name"] = row["Product Name"].ToString();
					dataRow2["Color"] = row["Colour"].ToString();
					dataRow2["product_item_id"] = row["Product_item_id"].ToString();
					dtMain.Rows.InsertAt(dataRow2, 0);
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			foreach (DataRow row2 in dtMain.Rows)
			{
				DataTable dataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product Code]='" + row2["Product Code"].ToString() + "' and Colour='" + row2["Color"].ToString() + "' ", "Size").ToTable("DTF");
				if (dataTable3.Rows.Count <= 0)
				{
					continue;
				}
				foreach (DataColumn column in dtMain.Columns)
				{
					foreach (DataRow row3 in dataTable3.Rows)
					{
						if (Operators.ConditionalCompareObjectEqual(row3["Size"], column.ColumnName.ToString(), TextCompare: false))
						{
							row2[column.ColumnName] = row3["Quantity"].ToString();
							row2["Total Stock"] = Conversion.Val(row2["Total Stock"].ToString()) + Conversion.Val(row3["Quantity"].ToString());
						}
					}
				}
			}
			intColCount = dataTable.Columns.Count;
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			ctrlProductSelection.lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			ctrlProductSelection.lstLineItems.btnInverse.Enabled = false;
			ctrlProductSelection.lstLineItems.btnSelectAll.Enabled = false;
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
			strShopIDs = e.IDs;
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
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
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

	private void chkHideMonths_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount <= 0)
				{
					return;
				}
				if (chkHideZeroRows.Checked)
				{
					DataTable dataTable = new DataTable();
					dataTable = global::Utility.Utility.GetFilterDataFromDataTable(DtProductSale, "[Total Stock]<>0 or [Total Sales]<> 0").ToTable("DtDel");
					grdAllRecords.DataSource = dataTable;
				}
				else
				{
					grdAllRecords.DataSource = DtProductSale;
				}
				int num = grdAllRecords.RootTable.Columns.Count - 2;
				int num2 = 4;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (num2 > grdAllRecords.RootTable.Columns["Total Stock"].Index)
						{
							grdAllRecords.RootTable.Columns[num2].Visible = Conversions.ToBoolean(Interaction.IIf(chkHideMonths.Checked, false, true));
						}
						else if (num2 < grdAllRecords.RootTable.Columns["Total Stock"].Index)
						{
							grdAllRecords.RootTable.Columns[num2].Visible = Conversions.ToBoolean(Interaction.IIf(chkHideSizes.Checked, false, true));
						}
						if (chkHideZeroColumns.Checked && Operators.ConditionalCompareObjectEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[num2], AggregateFunction.Sum), 0, TextCompare: false))
						{
							grdAllRecords.RootTable.Columns[num2].Visible = false;
						}
						num2++;
						continue;
					}
					break;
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
}
