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
public class frmDepartmentWiseSaleReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDepartmentWise
	{
		DepartmentName,
		Sales,
		SaleReturn,
		SalePercent,
		SaleRetuenPercent
	}

	private enum EnumGridCashierWise
	{
		EmployeeName,
		Sale,
		SaleReturn,
		NetSale
	}

	private enum EnumGridShiftWise
	{
		Shop,
		DateOfShift,
		NameOfDay,
		Shift1,
		Shift2,
		TotalSales
	}

	private enum EnumGridTAb
	{
		Criteria,
		DepartmentWise,
		CashierWise,
		ShiftWise
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgLineItemWieSale")]
	private TabPage _TabPgLineItemWieSale;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabLineItemWiseSales")]
	private TabControl _TabLineItemWiseSales;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("dtpto")]
	private DateTimePicker _dtpto;

	[AccessedThroughProperty("grpTime")]
	private GroupBox _grpTime;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpfrom")]
	private DateTimePicker _dtpfrom;

	[AccessedThroughProperty("RdoShiftWiseReport")]
	private RadioButton _RdoShiftWiseReport;

	[AccessedThroughProperty("rdoDepartmentWiseSaleReport")]
	private RadioButton _rdoDepartmentWiseSaleReport;

	[AccessedThroughProperty("tabPgSalePersonWise")]
	private TabPage _tabPgSalePersonWise;

	[AccessedThroughProperty("TabPgShiftWiseSales")]
	private TabPage _TabPgShiftWiseSales;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GrdSalePerSon")]
	private GridEX _GrdSalePerSon;

	[AccessedThroughProperty("GrdShiftWise")]
	private GridEX _GrdShiftWise;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	private NameValueCollection mobjControlList;

	private string strQry;

	private List<TabPage> tpc;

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

	internal virtual TabPage TabPgLineItemWieSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgLineItemWieSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgLineItemWieSale = value;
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
			_btnCancel = value;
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
			_btnDelete = value;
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
			_btnSave = value;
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
			_btnNew = value;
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

	internal virtual TabControl TabLineItemWiseSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabLineItemWiseSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabLineItemWiseSales = value;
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

	internal virtual DateTimePicker dtpto
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpto = value;
		}
	}

	internal virtual GroupBox grpTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTime = value;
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

	internal virtual DateTimePicker dtpfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpfrom = value;
		}
	}

	internal virtual RadioButton RdoShiftWiseReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _RdoShiftWiseReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RdoShiftWiseReport = value;
		}
	}

	internal virtual RadioButton rdoDepartmentWiseSaleReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDepartmentWiseSaleReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDepartmentWiseSaleReport_CheckedChanged;
			if (_rdoDepartmentWiseSaleReport != null)
			{
				_rdoDepartmentWiseSaleReport.CheckedChanged -= value2;
			}
			_rdoDepartmentWiseSaleReport = value;
			if (_rdoDepartmentWiseSaleReport != null)
			{
				_rdoDepartmentWiseSaleReport.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tabPgSalePersonWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgSalePersonWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgSalePersonWise = value;
		}
	}

	internal virtual TabPage TabPgShiftWiseSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShiftWiseSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShiftWiseSales = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual GridEX GrdSalePerSon
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdSalePerSon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdSalePerSon = value;
		}
	}

	internal virtual GridEX GrdShiftWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdShiftWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdShiftWise = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	public frmDepartmentWiseSaleReport()
	{
		base.KeyDown += frmDepartmentWiseSaleReport_KeyDown;
		base.Load += frmDepartmentWiseSaleReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		tpc = new List<TabPage>();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgLineItemWieSale = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.lstShopInfo = new Candela.uiListControl();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.RdoShiftWiseReport = new System.Windows.Forms.RadioButton();
		this.rdoDepartmentWiseSaleReport = new System.Windows.Forms.RadioButton();
		this.grpTime = new System.Windows.Forms.GroupBox();
		this.dtpto = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpfrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabLineItemWiseSales = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.tabPgSalePersonWise = new System.Windows.Forms.TabPage();
		this.GrdSalePerSon = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPgShiftWiseSales = new System.Windows.Forms.TabPage();
		this.GrdShiftWise = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgLineItemWieSale.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpTime.SuspendLayout();
		this.TabLineItemWiseSales.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.tabPgSalePersonWise.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSalePerSon).BeginInit();
		this.TabPgShiftWiseSales.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdShiftWise).BeginInit();
		this.SuspendLayout();
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(9, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.ShowErrors = false;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(993, 434);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgLineItemWieSale.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgLineItemWieSale = this.TabPgLineItemWieSale;
		location = new System.Drawing.Point(4, 22);
		tabPgLineItemWieSale.Location = location;
		this.TabPgLineItemWieSale.Name = "TabPgLineItemWieSale";
		System.Windows.Forms.TabPage tabPgLineItemWieSale2 = this.TabPgLineItemWieSale;
		size = new System.Drawing.Size(1020, 499);
		tabPgLineItemWieSale2.Size = size;
		this.TabPgLineItemWieSale.TabIndex = 1;
		this.TabPgLineItemWieSale.Text = "Line Item Wise Sales";
		this.TabPgLineItemWieSale.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(133, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.CheckBox1);
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(406, 43);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(187, 55);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(81, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 3;
		this.CheckBox1.Text = "CheckBox1";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(117, 16);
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
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(5, 117);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(767, 378);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button3.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button4 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj3.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(2, 2);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel2.Size = size;
		this.Panel2.TabIndex = 14;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(0, 3);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(558, 24);
		label4.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "C-15 Shift Wise Sales Report";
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
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(2, 557);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 13;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox7.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox8.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.RdoShiftWiseReport);
		this.GroupBox3.Controls.Add(this.rdoDepartmentWiseSaleReport);
		this.GroupBox3.Controls.Add(this.grpTime);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 111);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.RdoShiftWiseReport.AutoSize = true;
		System.Windows.Forms.RadioButton rdoShiftWiseReport = this.RdoShiftWiseReport;
		location = new System.Drawing.Point(459, 52);
		rdoShiftWiseReport.Location = location;
		this.RdoShiftWiseReport.Name = "RdoShiftWiseReport";
		System.Windows.Forms.RadioButton rdoShiftWiseReport2 = this.RdoShiftWiseReport;
		size = new System.Drawing.Size(154, 17);
		rdoShiftWiseReport2.Size = size;
		this.RdoShiftWiseReport.TabIndex = 3;
		this.RdoShiftWiseReport.Text = "Shift Wise Summary Report";
		this.RdoShiftWiseReport.UseVisualStyleBackColor = true;
		this.rdoDepartmentWiseSaleReport.AutoSize = true;
		this.rdoDepartmentWiseSaleReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoDepartmentWiseSaleReport;
		location = new System.Drawing.Point(459, 28);
		radioButton.Location = location;
		this.rdoDepartmentWiseSaleReport.Name = "rdoDepartmentWiseSaleReport";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoDepartmentWiseSaleReport;
		size = new System.Drawing.Size(154, 17);
		radioButton2.Size = size;
		this.rdoDepartmentWiseSaleReport.TabIndex = 2;
		this.rdoDepartmentWiseSaleReport.TabStop = true;
		this.rdoDepartmentWiseSaleReport.Text = "Line Item Wise Sale Report";
		this.rdoDepartmentWiseSaleReport.UseVisualStyleBackColor = true;
		this.grpTime.BackColor = System.Drawing.SystemColors.Control;
		this.grpTime.Controls.Add(this.dtpto);
		this.grpTime.Controls.Add(this.Label2);
		this.grpTime.Controls.Add(this.dtpfrom);
		System.Windows.Forms.GroupBox groupBox11 = this.grpTime;
		location = new System.Drawing.Point(11, 58);
		groupBox11.Location = location;
		this.grpTime.Name = "grpTime";
		System.Windows.Forms.GroupBox groupBox12 = this.grpTime;
		size = new System.Drawing.Size(404, 43);
		groupBox12.Size = size;
		this.grpTime.TabIndex = 1;
		this.grpTime.TabStop = false;
		this.grpTime.Text = "Time Range";
		this.dtpto.CustomFormat = "hh:mm tt";
		this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpto;
		location = new System.Drawing.Point(131, 19);
		dateTimePicker5.Location = location;
		this.dtpto.Name = "dtpto";
		this.dtpto.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpto;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtpto.TabIndex = 13;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(115, 16);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "_";
		this.dtpfrom.CustomFormat = "hh:mm tt";
		this.dtpfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpfrom;
		location = new System.Drawing.Point(7, 19);
		dateTimePicker7.Location = location;
		this.dtpfrom.Name = "dtpfrom";
		this.dtpfrom.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpfrom;
		size = new System.Drawing.Size(99, 20);
		dateTimePicker8.Size = size;
		this.dtpfrom.TabIndex = 12;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 456);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabLineItemWiseSales.Controls.Add(this.TabPgCriteria);
		this.TabLineItemWiseSales.Controls.Add(this.TabPgLineItemWieSale);
		this.TabLineItemWiseSales.Controls.Add(this.tabPgSalePersonWise);
		this.TabLineItemWiseSales.Controls.Add(this.TabPgShiftWiseSales);
		System.Windows.Forms.TabControl tabLineItemWiseSales = this.TabLineItemWiseSales;
		location = new System.Drawing.Point(1, 34);
		tabLineItemWiseSales.Location = location;
		System.Windows.Forms.TabControl tabLineItemWiseSales2 = this.TabLineItemWiseSales;
		margin = new System.Windows.Forms.Padding(0);
		tabLineItemWiseSales2.Margin = margin;
		this.TabLineItemWiseSales.Name = "TabLineItemWiseSales";
		System.Windows.Forms.TabControl tabLineItemWiseSales3 = this.TabLineItemWiseSales;
		location = new System.Drawing.Point(0, 0);
		tabLineItemWiseSales3.Padding = location;
		this.TabLineItemWiseSales.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabLineItemWiseSales4 = this.TabLineItemWiseSales;
		size = new System.Drawing.Size(1028, 525);
		tabLineItemWiseSales4.Size = size;
		this.TabLineItemWiseSales.TabIndex = 11;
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
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.tabPgSalePersonWise.Controls.Add(this.GrdSalePerSon);
		this.tabPgSalePersonWise.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage = this.tabPgSalePersonWise;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgSalePersonWise.Name = "tabPgSalePersonWise";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgSalePersonWise;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgSalePersonWise;
		size = new System.Drawing.Size(1020, 499);
		tabPage3.Size = size;
		this.tabPgSalePersonWise.TabIndex = 2;
		this.tabPgSalePersonWise.Text = "Sale Person Wise Sales";
		this.tabPgSalePersonWise.UseVisualStyleBackColor = true;
		this.GrdSalePerSon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdSalePerSon = this.GrdSalePerSon;
		location = new System.Drawing.Point(7, 37);
		grdSalePerSon.Location = location;
		this.GrdSalePerSon.Name = "GrdSalePerSon";
		Janus.Windows.GridEX.GridEX grdSalePerSon2 = this.GrdSalePerSon;
		size = new System.Drawing.Size(1010, 456);
		grdSalePerSon2.Size = size;
		this.GrdSalePerSon.TabIndex = 1;
		this.GrdSalePerSon.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 6);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GrdSalePerSon;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1012, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		this.TabPgShiftWiseSales.Controls.Add(this.GrdShiftWise);
		this.TabPgShiftWiseSales.Controls.Add(this.UiCtrlGridBar3);
		System.Windows.Forms.TabPage tabPgShiftWiseSales = this.TabPgShiftWiseSales;
		location = new System.Drawing.Point(4, 22);
		tabPgShiftWiseSales.Location = location;
		this.TabPgShiftWiseSales.Name = "TabPgShiftWiseSales";
		System.Windows.Forms.TabPage tabPgShiftWiseSales2 = this.TabPgShiftWiseSales;
		size = new System.Drawing.Size(1020, 499);
		tabPgShiftWiseSales2.Size = size;
		this.TabPgShiftWiseSales.TabIndex = 3;
		this.TabPgShiftWiseSales.Text = "Shift Wise Sales";
		this.TabPgShiftWiseSales.UseVisualStyleBackColor = true;
		this.GrdShiftWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdShiftWise = this.GrdShiftWise;
		location = new System.Drawing.Point(5, 37);
		grdShiftWise.Location = location;
		this.GrdShiftWise.Name = "GrdShiftWise";
		Janus.Windows.GridEX.GridEX grdShiftWise2 = this.GrdShiftWise;
		size = new System.Drawing.Size(1010, 456);
		grdShiftWise2.Size = size;
		this.GrdShiftWise.TabIndex = 3;
		this.GrdShiftWise.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 6);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.GrdShiftWise;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(1012, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 2;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabLineItemWiseSales);
		this.KeyPreview = true;
		this.Name = "frmDepartmentWiseSaleReport";
		this.Text = "C-15 Shift Wise Sales Report";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgLineItemWieSale.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpTime.ResumeLayout(false);
		this.grpTime.PerformLayout();
		this.TabLineItemWiseSales.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.tabPgSalePersonWise.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdSalePerSon).EndInit();
		this.TabPgShiftWiseSales.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdShiftWise).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Condition, EnumGridTAb.DepartmentWise.ToString(), TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].Visible = true;
				grdAllRecords.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			}
			else if (Operators.CompareString(Condition, EnumGridTAb.CashierWise.ToString(), TextCompare: false) == 0)
			{
				GrdSalePerSon.RootTable.Columns[0].Visible = true;
				GrdSalePerSon.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
				GrdSalePerSon.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdSalePerSon.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdSalePerSon.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				GrdSalePerSon.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdSalePerSon.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdSalePerSon.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdSalePerSon.RootTable.Columns[0].EditType = EditType.NoEdit;
				GrdSalePerSon.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdSalePerSon.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdSalePerSon.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdSalePerSon.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				GrdSalePerSon.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				GrdSalePerSon.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				GrdSalePerSon.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				GrdSalePerSon.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdSalePerSon.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdSalePerSon.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdSalePerSon.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdSalePerSon.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdSalePerSon.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdSalePerSon.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			}
			else if (Operators.CompareString(Condition, EnumGridTAb.ShiftWise.ToString(), TextCompare: false) == 0)
			{
				GrdShiftWise.RootTable.Columns[0].Visible = true;
				GrdShiftWise.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				GrdShiftWise.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				GrdShiftWise.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				GrdShiftWise.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				GrdShiftWise.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[4].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[0].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[5].EditType = EditType.NoEdit;
				GrdShiftWise.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				GrdShiftWise.RootTable.Columns[1].FilterEditType = FilterEditType.CalendarCombo;
				GrdShiftWise.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				GrdShiftWise.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdShiftWise.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				GrdShiftWise.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				GrdShiftWise.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				GrdShiftWise.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdShiftWise.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdShiftWise.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdShiftWise.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdShiftWise.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GrdShiftWise.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEXSortKey gridEXSortKey = new GridEXSortKey();
				gridEXSortKey.Column = GrdShiftWise.RootTable.Columns[1];
				gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Ascending;
				GrdShiftWise.RootTable.SortKeys.Clear();
				GrdShiftWise.RootTable.SortKeys.Add(gridEXSortKey);
				GrdShiftWise.RootTable.Groups.Clear();
				GridEXGroup gridEXGroup = new GridEXGroup(GrdShiftWise.RootTable.Columns[0]);
				gridEXGroup.GroupPrefix = string.Empty;
				GrdShiftWise.RootTable.Groups.Add(gridEXGroup);
				GrdShiftWise.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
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
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder.AppendLine("declare @StartDate as Datetime         ");
			stringBuilder.AppendLine("  declare @EndDate  as DateTime         ");
			stringBuilder.AppendLine("  declare @Starttime as Datetime         ");
			stringBuilder.AppendLine("  declare @Endtime  as DateTime         ");
			stringBuilder.AppendLine("  set @StartDate ='" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @EndDate =   '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @Starttime ='" + dtpfrom.Value.ToString("hh:mm tt") + "'        ");
			stringBuilder.AppendLine("  set @Endtime = '" + dtpto.Value.ToString("hh:mm tt") + "'           ");
			stringBuilder.AppendLine("select  SalesTable.field_name as [Line Item] ,SalesTable.Sales as [Sales] ,  abs(returntable.ReturnSales) as [Return]  from (            ");
			stringBuilder.AppendLine("SELECT               ");
			stringBuilder.AppendLine("SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)           ");
			stringBuilder.AppendLine("   - case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)           ");
			stringBuilder.AppendLine("                  - tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty)  as [Sales] ,          ");
			stringBuilder.AppendLine("   tblDefLineItems.field_name, tblDefLineItems.line_item_id          ");
			stringBuilder.AppendLine(" FROM         tblSales INNER JOIN          ");
			stringBuilder.AppendLine("                     tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN          ");
			stringBuilder.AppendLine("                     tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN          ");
			stringBuilder.AppendLine("                     tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN          ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine("                     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id            ");
			stringBuilder.AppendLine(" WHERE     (tblSalesLineItems.is_return_item IN (0))            ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			stringBuilder.AppendLine(" and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate ");
			stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Starttime AND @endtime ");
			stringBuilder.AppendLine(" GROUP BY tblDefLineItems.line_item_id, tblDefLineItems.field_name,   tblSalesLineItems.is_return_item             ");
			stringBuilder.AppendLine("  ) SalesTable   full outer join           ");
			stringBuilder.AppendLine(" (  SELECT SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)           ");
			stringBuilder.AppendLine("                       - case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)          ");
			stringBuilder.AppendLine("                       - tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty)  as [ReturnSales] ,          ");
			stringBuilder.AppendLine("          ");
			stringBuilder.AppendLine(" tblDefLineItems.field_name, tblDefLineItems.line_item_id          ");
			stringBuilder.AppendLine(" FROM         tblSales INNER JOIN          ");
			stringBuilder.AppendLine("   tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN          ");
			stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN          ");
			stringBuilder.AppendLine("               tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN          ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine("           tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id            ");
			stringBuilder.AppendLine("  WHERE     (tblSalesLineItems.is_return_item IN (1))            ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			stringBuilder.AppendLine("   and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate         ");
			stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Starttime AND @endtime         ");
			stringBuilder.AppendLine("   GROUP BY tblDefLineItems.line_item_id, tblDefLineItems.field_name,   tblSalesLineItems.is_return_item        ");
			stringBuilder.AppendLine("  ) as  ReturnTable     on ReturnTable.line_item_id =  salestable.line_item_id           ");
			stringBuilder.AppendLine(" GROUP BY salestable.sales, salestable.field_name ,returntable.returnsales           ");
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.Columns.Add("Sale %", Type.GetType("System.Double"), "([Sales]* 100)/ Sum([Sales])");
			dataTable.Columns.Add("Sale Return %", Type.GetType("System.Double"), "([Return]* 100)/ Sum([Return])");
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					ShowResult();
					TabLineItemWiseSales.SelectTab(TabPgLineItemWieSale);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings(EnumGridTAb.DepartmentWise.ToString());
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Line item Wise Sale Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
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
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (DateTime.Compare(dtpfrom.Value, dtpto.Value) >= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpfrom.Focus();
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

	private void frmDepartmentWiseSaleReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmDepartmentWiseSaleReport_Load(object sender, EventArgs e)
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
			dtpfrom.Value = CBOCollectionDAL.GetServerDateTime().AddHours(-1.0);
			dtpto.Value = CBOCollectionDAL.GetServerDateTime();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
			UiCtrlGridBar2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular);
			UiCtrlGridBar3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (rdoDepartmentWiseSaleReport.Checked)
			{
				GetAllRecords();
			}
			else if (RdoShiftWiseReport.Checked)
			{
				ShowResultForShift();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void rdoDepartmentWiseSaleReport_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder.AppendLine(" declare @StartDate as Datetime         ");
			stringBuilder.AppendLine("  declare @EndDate  as DateTime         ");
			stringBuilder.AppendLine("  declare @Starttime as Datetime         ");
			stringBuilder.AppendLine("  declare @Endtime  as DateTime         ");
			stringBuilder.AppendLine("  set @StartDate ='" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @EndDate =   '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @Starttime ='" + dtpfrom.Value.ToString("hh:mm tt") + "'        ");
			stringBuilder.AppendLine("  set @Endtime = '" + dtpto.Value.ToString("hh:mm tt") + "'           ");
			stringBuilder.AppendLine(" select  SalesTable.Cashier as [Cashier] ,SalesTable.Sales as [Sales] ,  abs(returntable.ReturnSales) as [Return]  from (           ");
			stringBuilder.AppendLine("SELECT   tbldefshopemployees.shop_employee_id ,   tblDefShopEmployees.field_name  as [Cashier] ,            ");
			stringBuilder.AppendLine("SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)          ");
			stringBuilder.AppendLine("- case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)          ");
			stringBuilder.AppendLine("- tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty)  as [Sales]              ");
			stringBuilder.AppendLine("FROM         tblSales INNER JOIN         ");
			stringBuilder.AppendLine("   tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN         ");
			stringBuilder.AppendLine("tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN         ");
			stringBuilder.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN         ");
			stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN         ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefShopEmployees on    tblSales.employee_id = tblDefShopEmployees.Shop_employee_id          ");
			stringBuilder.AppendLine("WHERE     (tblSalesLineItems.is_return_item IN (0))              ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			stringBuilder.AppendLine("   and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate         ");
			stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Starttime AND @endtime  ");
			stringBuilder.AppendLine("GROUP BY    tblSalesLineItems.is_return_item  ,tblDefShopEmployees.field_name , tbldefshopemployees.shop_employee_id         ");
			stringBuilder.AppendLine(") as  SalesTable full outer join          ");
			stringBuilder.AppendLine("(         ");
			stringBuilder.AppendLine("SELECT   tbldefshopemployees.shop_employee_id ,   tblDefShopEmployees.field_name  as [Cashier] ,            ");
			stringBuilder.AppendLine("SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)           ");
			stringBuilder.AppendLine("- case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)           ");
			stringBuilder.AppendLine("- tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty)  as [ReturnSales]             ");
			stringBuilder.AppendLine("FROM         tblSales INNER JOIN          ");
			stringBuilder.AppendLine("   tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN          ");
			stringBuilder.AppendLine("tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN          ");
			stringBuilder.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN          ");
			stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN          ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefShopEmployees on    tblSales.employee_id = tblDefShopEmployees.Shop_employee_id           ");
			stringBuilder.AppendLine("WHERE     (tblSalesLineItems.is_return_item IN (1))              ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			stringBuilder.AppendLine("   and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate  ");
			stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Starttime AND @endtime ");
			stringBuilder.AppendLine("GROUP BY    tblSalesLineItems.is_return_item  ,tblDefShopEmployees.field_name , tbldefshopemployees.shop_employee_id          ");
			stringBuilder.AppendLine(")  as returntable           ");
			stringBuilder.AppendLine("on ReturnTable.shop_employee_id =  salestable.shop_employee_id           ");
			stringBuilder.AppendLine("GROUP BY salestable.sales, salestable.Cashier ,returntable.returnsales            ");
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.Columns.Add(EnumGridCashierWise.NetSale.ToString(), Type.GetType("System.Double"), "(isnull([Sales],0)-isnull([Return],0))");
			GrdSalePerSon.DataSource = null;
			Application.DoEvents();
			GrdSalePerSon.DataSource = dataTable;
			GrdSalePerSon.RetrieveStructure();
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				TabLineItemWiseSales.SelectTab(TabPgLineItemWieSale);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettings(EnumGridTAb.CashierWise.ToString());
				UiCtrlGridBar2.txtGridTitle.Text = string.Format("Salesperson Wise Sale Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void ShowResultForShift()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder.AppendLine("declare @StartDate as Datetime         ");
			stringBuilder.AppendLine("  declare @EndDate  as DateTime         ");
			stringBuilder.AppendLine("  declare @Starttime as Datetime         ");
			stringBuilder.AppendLine("  declare @Endtime  as DateTime         ");
			stringBuilder.AppendLine("  set @StartDate ='" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @EndDate =   '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'         ");
			stringBuilder.AppendLine("  set @Starttime ='" + dtpfrom.Value.ToString("hh:mm tt") + "'        ");
			stringBuilder.AppendLine("  set @Endtime = '" + dtpto.Value.ToString("hh:mm tt") + "'           ");
			stringBuilder.AppendLine("  SELECT  t.Shop_name as [Shop Name] ,  t.Sdate as [Date],t.NAmeOfDay [Day],  t.Shift1 as [Shift 1] , t2.shift2 as [Shift 2] from (         ");
			stringBuilder.AppendLine("  SELECT     shop_name, SDate, NameOfDay, SUM(Sales) AS shift1  , shop_id as id         ");
			stringBuilder.AppendLine("  FROM         (SELECT     SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)          ");
			stringBuilder.AppendLine("                           - case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)          ");
			stringBuilder.AppendLine("      - tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty) AS Sales, tblSales.shop_id, CONVERT(VARCHAR(10), tblSales.sale_date,          ");
			stringBuilder.AppendLine("  105) AS SDate, DATENAME(dw, tblSales.sale_date) AS NameOfDay, tblDefShops.shop_name         ");
			stringBuilder.AppendLine("  FROM          tblSales INNER JOIN         ");
			stringBuilder.AppendLine("  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN         ");
			stringBuilder.AppendLine("  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN         ");
			stringBuilder.AppendLine("  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN         ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine("  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN         ");
			stringBuilder.AppendLine("  tblDefShops ON tblDefShops.shop_id = tblSales.shop_id         ");
			stringBuilder.AppendLine("  WHERE               ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("   tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			stringBuilder.AppendLine("   and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate          ");
			stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Starttime AND @endtime         ");
			stringBuilder.AppendLine("  GROUP BY tblSales.shop_id, tblSales.sale_date, tblDefShops.shop_name) AS Shift1Table         ");
			stringBuilder.AppendLine("  GROUP BY SDate, NameOfDay, shop_name ,shop_id            ");
			Application.DoEvents();
			stringBuilder.AppendLine("  ) as t          ");
			stringBuilder.AppendLine("  left join  (         ");
			stringBuilder.AppendLine("  SELECT     shop_name, SDate, NameOfDay, SUM(Sales) AS shift2 , shop_id as id2          ");
			stringBuilder.AppendLine("  FROM         (SELECT     SUM((((tblSalesLineItems.Unit_price * tblSalesLineItems.qty - tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)          ");
			stringBuilder.AppendLine("                           - case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) + tblSalesLineItems.product_adj_Discount)          ");
			stringBuilder.AppendLine("      - tblSalesLineItems.product_mkt_Discount * tblSalesLineItems.qty) AS Sales, tblSales.shop_id, CONVERT(VARCHAR(10), tblSales.sale_date,          ");
			stringBuilder.AppendLine("  105) AS SDate, DATENAME(dw, tblSales.sale_date) AS NameOfDay, tblDefShops.shop_name         ");
			stringBuilder.AppendLine("  FROM          tblSales INNER JOIN         ");
			stringBuilder.AppendLine("    tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN         ");
			stringBuilder.AppendLine("  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN         ");
			stringBuilder.AppendLine("  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN         ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ");
			stringBuilder.AppendLine("  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN         ");
			stringBuilder.AppendLine("  tblDefShops ON tblDefShops.shop_id = tblSales.shop_id         ");
			stringBuilder.AppendLine("  WHERE           ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("   tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			stringBuilder.AppendLine("  and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between @StartDate And @EndDate AND          ");
			stringBuilder.AppendLine("  (dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between @Endtime   AND  '23:59:59')          ");
			stringBuilder.AppendLine("  GROUP BY tblSales.shop_id, tblSales.sale_date, tblDefShops.shop_name) AS Shift2Table         ");
			stringBuilder.AppendLine("  GROUP BY SDate, NameOfDay, shop_name    ,shop_id        ");
			stringBuilder.AppendLine("  ) as t2          ");
			stringBuilder.AppendLine("  on  t.sdate = t2.sdate and   t.id =  t2.id2          ");
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.Columns.Add(EnumGridShiftWise.TotalSales.ToString(), Type.GetType("System.Double"), "(isnull([Shift 1],0)+isnull([Shift 2],0))");
			GrdShiftWise.DataSource = null;
			Application.DoEvents();
			GrdShiftWise.DataSource = dataTable;
			GrdShiftWise.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabLineItemWiseSales.SelectTab(TabPgShiftWiseSales);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings(EnumGridTAb.ShiftWise.ToString());
					UiCtrlGridBar3.txtGridTitle.Text = string.Format("Shift Wise Sale Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
