using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class frmShopAuditing : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		product_item_id = 0,
		Shop_id = 1,
		Shop_Name = 2,
		PorductName = 4,
		ProductCode = 3,
		Colors = 5,
		Production = 6,
		STockIn = 7,
		STockOut = 8,
		Balance = 9,
		SystemInv = 10,
		Diff = 11
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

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

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("chkApplyDate")]
	private CheckBox _chkApplyDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string pbDateFormat;

	private DataTable rsShopAndProducts;

	private DataTable rsStockIn_Production;

	private DataTable rsStockIn;

	private DataTable rsStockIn_StrReceived;

	private DataTable rsStockIn_SaleReturns;

	private DataTable rsStockIn_WastagePlus;

	private DataTable rsStockIn_AdjustmentPlus;

	private DataTable rsStockOut_StrDispatched;

	private DataTable rsStockOut_Sales;

	private DataTable rsStockOut_WastageMinus;

	private DataTable rsStockOut_AdjustmentMinus;

	private DataTable rsStockOut;

	private DataTable rsStockBal;

	private string strSQL;

	private int sngShopID;

	private int lngProductItemID;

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

	internal virtual CheckBox chkApplyDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplyDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkApplyDate_CheckedChanged;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged -= value2;
			}
			_chkApplyDate = value;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged += value2;
			}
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
			EventHandler value2 = Button1_Click;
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

	public frmShopAuditing()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		pbDateFormat = "yyyy-MMM-dd";
		rsShopAndProducts = new DataTable();
		rsStockIn_Production = new DataTable();
		rsStockIn = new DataTable();
		rsStockIn_StrReceived = new DataTable();
		rsStockIn_SaleReturns = new DataTable();
		rsStockIn_WastagePlus = new DataTable();
		rsStockIn_AdjustmentPlus = new DataTable();
		rsStockOut_StrDispatched = new DataTable();
		rsStockOut_Sales = new DataTable();
		rsStockOut_WastageMinus = new DataTable();
		rsStockOut_AdjustmentMinus = new DataTable();
		rsStockOut = new DataTable();
		rsStockBal = new DataTable();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.chkApplyDate = new System.Windows.Forms.CheckBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label2 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 29);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 523);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox13);
		this.TabPgCriteria.Controls.Add(this.GroupBox12);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 497);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 459);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(237, 36);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox13;
		location = new System.Drawing.Point(413, 456);
		groupBox.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox13;
		size = new System.Drawing.Size(357, 38);
		groupBox2.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		this.GroupBox13.Visible = false;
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
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox12;
		location = new System.Drawing.Point(5, 456);
		groupBox3.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox12;
		size = new System.Drawing.Size(404, 38);
		groupBox4.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Visible = false;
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
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox5.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 453);
		groupBox6.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 430);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 11;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(2, 22);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 397);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.chkApplyDate);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 453);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(662, 19);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.chkApplyDate.AutoSize = true;
		this.chkApplyDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkApplyDate;
		location = new System.Drawing.Point(505, 22);
		checkBox3.Location = location;
		this.chkApplyDate.Name = "chkApplyDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkApplyDate;
		size = new System.Drawing.Size(49, 17);
		checkBox4.Size = size;
		this.chkApplyDate.TabIndex = 1;
		this.chkApplyDate.Text = "Date";
		this.chkApplyDate.UseVisualStyleBackColor = true;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(560, 19);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 428);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 497);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnPrint);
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
		System.Windows.Forms.Button button23 = this.btnPrint;
		location = new System.Drawing.Point(888, 12);
		button23.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button24 = this.btnPrint;
		size = new System.Drawing.Size(48, 35);
		button24.Size = size;
		this.btnPrint.TabIndex = 11;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 438);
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
		size = new System.Drawing.Size(858, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(4, 0);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(500, 24);
		label2.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "B-01 Shop Audit Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(782, 31);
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
		size = new System.Drawing.Size(239, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 3;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 26);
		panel5.Size = size;
		this.Panel2.TabIndex = 15;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopAuditing";
		this.Text = "B-01 Shop Audit Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnPrint.ImageKey = "Print";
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsInventorySnapshotDal().GetShops(ModUtlVariables.gObjUserInfo);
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
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].Caption = "Combination";
				grdAllRecords.RootTable.Columns[6].Caption = "Production";
				grdAllRecords.RootTable.Columns[7].Caption = "Stock In";
				grdAllRecords.RootTable.Columns[8].Caption = "Total Stock Out";
				grdAllRecords.RootTable.Columns[10].Caption = "System Inventory";
				grdAllRecords.RootTable.Columns[9].Caption = "Shop Inventory";
				grdAllRecords.RootTable.Columns[11].Caption = "Difference";
				grdAllRecords.RootTable.Groups.Clear();
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num2++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[2]);
				gridEXGroup2.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
				grdAllRecords.RootTable.Columns[2].HideWhenGrouped = InheritableBoolean.True;
				GridEXGroup gridEXGroup3 = new GridEXGroup(grdAllRecords.RootTable.Columns[4]);
				gridEXGroup3.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup3);
				grdAllRecords.RootTable.Columns[4].HideWhenGrouped = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[2].Caption = "Shop";
				grdAllRecords.RootTable.Columns[4].Caption = "Product Name";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
			{
				grpShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				grpShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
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
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Audit Reports\\rptShopAuditing.rpt");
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
		funSetShopAndProducts();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ShowResult()
	{
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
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
			string text = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0) ? "SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_name,case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS ProductCode,tblDefProducts.item_name AS ProductName, tblDefCombinitions.field_code AS Colors, ISNULL(Production.Production, 0) AS Production, ISNULL(StrReceive.StrReceivedQty, 0) -  ISNULL(TotReturns.TotReturns, 0) AS StockIn, ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0) + ISNULL(WastageMinus.WastageMinus, 0) + ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut, 0.00 AS Balance, tblShopProductInventory.quantity AS SystemInv, 0.00 AS Diff " : "SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_name,  tblDefProducts.Product_number AS ProductCode,tblDefProducts.item_name AS ProductName, tblDefCombinitions.field_code AS Colors, ISNULL(Production.Production, 0) as Production , ISNULL(StrReceive.StrReceivedQty, 0) -  ISNULL(TotReturns.TotReturns, 0) AS StockIn, ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0) + ISNULL(WastageMinus.WastageMinus, 0) + ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut, 0.00 AS Balance, tblShopProductInventory.quantity AS SystemInv, 0.00 AS Diff ");
			Application.DoEvents();
			text += " FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
			if (chkApplyDate.Checked)
			{
				text = text + " WHERE (transaction_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "') ";
			}
			text += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.Combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(isnull(tblStrItems.net_dispatch_qty,0)) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id ";
			Application.DoEvents();
			text += " ";
			text += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
			Application.DoEvents();
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "') ";
			}
			Application.DoEvents();
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID LEFT OUTER JOIN (  ";
			text += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastageMinus";
			text += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			text += "  Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
			Application.DoEvents();
			if (chkApplyDate.Checked)
			{
				text = text + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "')";
			}
			text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			Application.DoEvents();
			text += " ) WastageMinus ON tblShopProductInventory.shop_id = WastageMinus.Shop_id AND tblShopProductInventory.Product_Item_ID = WastageMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "') ";
			}
			Application.DoEvents();
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "') ";
			}
			Application.DoEvents();
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
			text += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN ( ";
			text += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus";
			text += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			text += "  Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
			Application.DoEvents();
			if (chkApplyDate.Checked)
			{
				text = text + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "')";
			}
			text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			text += "  ) WastagePlus ON tblShopProductInventory.Product_Item_ID = WastagePlus.Product_Item_ID AND tblShopProductInventory.shop_id = WastagePlus.Shop_id LEFT OUTER JOIN (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "')";
			}
			Application.DoEvents();
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
			text += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, "yyyy-MM-dd") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd") + "')";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
			text += " INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id ";
			text = text + " WHERE tblShopProductInventory.shop_id IN (" + lstShopInfo.SelectedIDs + ") AND (tblDefProducts.status <> 0)";
			if (ctrlProductSelection.WhereString.Length > 0)
			{
				text = text + " and " + ctrlProductSelection.WhereString;
			}
			text += " ORDER BY tblDefShops.sort_order, tblDefShops.shop_code, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DALReports().GetDataTable(text);
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			foreach (DataRow row in dataTable.Rows)
			{
				Application.DoEvents();
				row[9] = Conversion.Val(Operators.SubtractObject(Operators.AddObject(row[7], Conversion.Val(RuntimeHelpers.GetObjectValue(row[6]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row[8]))));
				row[11] = Conversion.Val(RuntimeHelpers.GetObjectValue(row[9])) - Conversion.Val(RuntimeHelpers.GetObjectValue(row[10]));
			}
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			Application.DoEvents();
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			if (grdAllRecords.RecordCount > 0)
			{
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettings();
				ModUtlGlobalFunctions.EndProgressBar(this);
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				UiCtrlGridBar1.txtGridTitle.Text = "Shop Audit Report";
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
			throw ex2;
		}
	}

	private void StockBalance()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			string text = "    if exists(select * from sysobjects where name = 'StockBalance' and xtype in ('U')) drop table StockBalance";
			text += " SELECT tblShopProductInventory.Product_Item_ID , ISNULL(Production.Production, 0) + ISNULL(StrReceive.StrReceivedQty, 0) - ISNULL(TotReturns.TotReturns, 0) + ISNULL(WastagePlus.WastagePlus, 0) + ISNULL(AdjustmentPlus.AdjustmentPlus, 0) AS StockIn, ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0)  - ISNULL(WastageMinus.WastageMinus, 0) - ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut";
			text += " into StockBalance FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
			if (chkApplyDate.Checked)
			{
				text = text + " WHERE (transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
			if (chkApplyDate.Checked)
			{
			}
			text += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID LEFT OUTER JOIN (";
			text += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastageMinus";
			text += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			text += " Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
			if (chkApplyDate.Checked)
			{
				text = text + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			text += " ) WastageMinus ON tblShopProductInventory.shop_id = WastageMinus.Shop_id AND tblShopProductInventory.Product_Item_ID = WastageMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
			text += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN (";
			text += "  SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus";
			text += "   FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			text += "   Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
			if (chkApplyDate.Checked)
			{
				text = text + "  AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			text += "  ) WastagePlus ON tblShopProductInventory.Product_Item_ID = WastagePlus.Product_Item_ID AND tblShopProductInventory.shop_id = WastagePlus.Shop_id LEFT OUTER JOIN (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
			text += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
			text = text + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void TotalStockOut()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'TotalStockOut' and xtype in ('U')) drop table TotalStockOut";
			strSQL += " SELECT tblShopProductInventory.Product_Item_ID , ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0)  - ISNULL(WastageMinus.WastageMinus, 0) - ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut";
			strSQL += " into TotalStockOut FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " WHERE (transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
			strSQL += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
			if (chkApplyDate.Checked)
			{
			}
			strSQL += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID LEFT OUTER JOIN (  ";
			strSQL += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastageMinus";
			strSQL += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			strSQL += " Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			strSQL += " ) WastageMinus ON tblShopProductInventory.shop_id = WastageMinus.Shop_id AND tblShopProductInventory.Product_Item_ID = WastageMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
			strSQL += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
			strSQL += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
			strSQL += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN   ";
			strSQL += "   (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
			strSQL += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
			strSQL += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
			strSQL = strSQL + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockOut_AdjustmentMinus()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockOut_AdjustmentMinus' and xtype in ('U')) drop table StockOut_AdjustmentMinus";
			strSQL = strSQL + " SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.str_master_id AS MasterSTR, tblStrs.str_number, tblStrItemAdjustment.str_Shop_Adj AS AdjustmentMinus into StockOut_AdjustmentMinus FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND tblStrItemAdjustment.str_Shop_Adj < 0 AND tblStrs.dispatch_status = 'Inventory Adjusted'";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockOut_WastageMinus()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockOut_WastageMinus' and xtype in ('U')) drop table StockOut_WastageMinus";
			strSQL = strSQL + " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id, 'PhyInv Wastage' AS Wastage_code, 'PhyInv Wastage' AS Wastage_name, - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS Qty, tblPhysicalInventoryChecks.check_date  into StockOut_WastageMinus FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id  WHERE     (tblPhysicalInventoryItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (tblPhysicalInventoryChecks.shop_id =  " + Conversions.ToString(sngShopID) + ") AND (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockOut_Sales()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'STockOut_Sales' and xtype in ('U')) drop table StockOut_Sales";
			strSQL = strSQL + " SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, tblSales.sale_date AS Dated, tblSalesLineItems.sale_id AS InvoiceNo, tblSalesLineItems.qty AS Sale_qty into StockOut_Sales  FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE tblSalesLineItems.is_return_item = 0 AND tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL = strSQL + " AND tblSalesLineItems.shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblSales.sale_date";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockOut_StrDispatched()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockOut_StrDispatched' and xtype in ('U')) drop table StockOut_StrDispatched";
			strSQL = strSQL + " SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.dispatch_date, tblStrs.str_master_id AS MasterStr, tblStrs.str_number, tblStrItems.net_dispatch_qty AS StrDispatchedQty, tblStrs.str_status, tblStrItems.net_dispatch_qty AS OrigionalDispatchedQty into StockOut_StrDispatched FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Adjusted' OR tblStrs.dispatch_status = 'Inventory Update') ORDER BY tblStrs.dispatch_date, tblStrs.str_master_id, tblStrs.str_number";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void TotalStockIn()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			string text = "    if exists(select * from sysobjects where name = 'TotalStockIn' and xtype in ('U')) drop table TotalStockIn";
			text += " SELECT tblShopProductInventory.Product_Item_ID , ISNULL(Production.Production, 0) + ISNULL(StrReceive.StrReceivedQty, 0) - ISNULL(TotReturns.TotReturns, 0) + ISNULL(WastagePlus.WastagePlus, 0) + ISNULL(AdjustmentPlus.AdjustmentPlus, 0) AS StockIn";
			text += " into TotalStockIn FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
			if (chkApplyDate.Checked)
			{
				text = text + " WHERE (transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
			if (chkApplyDate.Checked)
			{
			}
			text += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID  ";
			text += "  LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  AND tblStrItemAdjustment.str_Id = tblStrItems.str_id INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
			text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  AND tblStrItemAdjustment.str_Id = tblStrItems.str_id INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
			text += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN (  ";
			text += "  SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus";
			text += "   FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
			text += "   Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
			if (chkApplyDate.Checked)
			{
				text = text + "  AND  (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
			text += "  ) WastagePlus ON tblShopProductInventory.Product_Item_ID = WastagePlus.Product_Item_ID AND tblShopProductInventory.shop_id = WastagePlus.Shop_id LEFT OUTER JOIN (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
			text += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
			text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
			text = text + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockIn_AdjustmentPlus()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockIn_AdjustmentPlus' and xtype in ('U')) drop table StockIn_AdjustmentPlus";
			strSQL = strSQL + " SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.str_master_id AS MasterSTR, tblStrs.str_number, tblStrItemAdjustment.str_Shop_Adj AS AdjustmentPlus into StockIn_AdjustmentPlus FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID AND tblStrItemAdjustment.str_Id = tblStrItems.str_id INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND tblStrItemAdjustment.str_Shop_Adj > 0 AND tblStrs.dispatch_status = 'Inventory Adjusted'";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockIn_WastagePlus()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockIn_WastagePlus' and xtype in ('U')) drop table StockIn_WastagePlus";
			strSQL = strSQL + " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id, 'PhyInv Wastage' AS Wastage_code, 'PhyInv Wastage' AS Wastage_name, - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus, tblPhysicalInventoryChecks.check_date  into StockIn_WastagePlus FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id  WHERE     (tblPhysicalInventoryItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (tblPhysicalInventoryChecks.shop_id =  " + Conversions.ToString(sngShopID) + ") AND (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockIn_SaleReturn()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockIn_SaleReturn' and xtype in ('U')) drop table StockIn_SaleReturn";
			strSQL = strSQL + " SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, tblSales.sale_date AS Dated, tblSalesLineItems.sale_id AS InvoiceNo, tblSalesLineItems.qty * - 1 AS Return_qty into StockIn_SaleReturn FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE tblSalesLineItems.is_return_item <> 0 AND tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL = strSQL + " AND tblSalesLineItems.shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblSales.sale_date";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private void StockIn_StrReceived()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockIn_StrReceived' and xtype in ('U')) drop table StockIn_StrReceived";
			strSQL = strSQL + " SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, tblStrs.receive_date, tblStrs.str_master_id AS MasterStr, tblStrs.str_number, tblStrItems.receive_quantity AS StrReceivedQty, tblStrs.str_status into StockIn_StrReceived FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrs.receive_status = 'Received' AND tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL = strSQL + " AND tblStrs.receive_shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblStrs.receive_date, tblStrs.str_master_id, tblStrs.str_number";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
	}

	private DataTable StockIn_Production()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			strSQL = "    if exists(select * from sysobjects where name = 'StockIn_Production' and xtype in ('U')) drop table StockIn_Production";
			strSQL = strSQL + " SELECT Product_Item_ID, shop_id, transaction_date, Batch_No, transfer_quantity AS Production, comments into StockIn_Production FROM tblProductionInventory WHERE Product_Item_ID = " + Conversions.ToString(lngProductItemID);
			if (chkApplyDate.Checked)
			{
				strSQL = strSQL + " AND (transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			strSQL = strSQL + " AND shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY transaction_date, Batch_No";
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
		DataTable result = default(DataTable);
		return result;
	}

	private bool funSetShopAndProducts()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			result = true;
			strSQL = "    if exists(select * from sysobjects where name = 'ShopAndProducts' and xtype in ('U')) drop table ShopAndProducts";
			if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
			{
				strSQL = strSQL + " SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_code, tblDefShops.shop_name, tblDefProducts.Product_number As BarCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS ProductCombinitinoCode, tblDefCombinitions.field_code AS ColorCode into ShopAndProducts FROM tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(sngShopID) + " AND tblShopProductInventory.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code,  tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
			}
			else
			{
				strSQL = strSQL + "  SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_code, tblDefShops.shop_name, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code As BarCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS ProductCombinitinoCode, tblDefCombinitions.field_code AS ColorCode into ShopAndProducts FROM tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(sngShopID) + " AND tblShopProductInventory.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
			}
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		sqlConnection.Close();
		return result;
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddYears(-1);
			}
			chkApplyDate_CheckedChanged(this, null);
			SetButtonImages();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpToDate;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ShowResult();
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkApplyDate_CheckedChanged(object sender, EventArgs e)
	{
		dtpFromDate.Enabled = chkApplyDate.Checked;
		dtpToDate.Enabled = chkApplyDate.Checked;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		sngShopID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Value);
		lngProductItemID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value);
		if (Conversion.Val(lngProductItemID) == 0.0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdValidation"));
			return;
		}
		StockBalance();
		TotalStockOut();
		StockOut_AdjustmentMinus();
		StockOut_WastageMinus();
		StockOut_Sales();
		StockOut_StrDispatched();
		TotalStockIn();
		StockIn_AdjustmentPlus();
		StockIn_WastagePlus();
		StockIn_SaleReturn();
		StockIn_StrReceived();
		StockIn_Production();
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		funSetShopAndProducts();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkApplyDate.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				chkApplyDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkApplyDate.Name)["Key_Values"]);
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
