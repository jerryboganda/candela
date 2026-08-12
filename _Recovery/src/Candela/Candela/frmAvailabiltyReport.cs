using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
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
public class frmAvailabiltyReport : Form, IGeneral
{
	private enum enumGridMaster
	{
		ShopName,
		AvgDailySale,
		ShopId,
		ClosingQty,
		BranchStockValue,
		AvailabilityPerTop100,
		StockValueTop100,
		StockDaysTop100,
		AvailabilityPerTop80TopLineItems,
		StockValueTop80TopLineItems,
		StockDaysTop80TopLineItems,
		AvailabilityPerBot20TopLineItems,
		StockValueBot20TopLineItems,
		StockDaysBot20TopLineItems,
		AvailabilityPerTop80BotLineItems,
		StockValueTop80BotLineItems,
		StockDaysTop80BotLineItems,
		AvailabilityPerBot20BotLineItems,
		StockValueBot20BotLineItems,
		StockDaysBot20BotLineItems,
		AvailabilityPerOverAll,
		StockDaysOverAll,
		ViewDetail
	}

	private enum enumGridDetail
	{
		Code,
		ItemName,
		lineItemId,
		lineItem,
		Price,
		CategoryId,
		Category,
		Comb,
		Size,
		Supplier,
		ManufacturedBy,
		SaleQty,
		SaleValue,
		TopProducts,
		Stock,
		StockValue,
		StockCost,
		ShopName,
		ShopId,
		ProductItemId,
		Criteria,
		RunningTotal,
		Top80PerStockOut,
		Lower20PerStockOut,
		StockDays,
		Top80PerSold,
		Lower20PerSold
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

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("lstLineItemsBot20")]
	private uiListControl _lstLineItemsBot20;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("lstLineItemsTop80")]
	private uiListControl _lstLineItemsTop80;

	[AccessedThroughProperty("TabAvailabiltyReport")]
	private TabControl _TabAvailabiltyReport;

	[AccessedThroughProperty("grdDetailRecord")]
	private GridEX _grdDetailRecord;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("optGlobal")]
	private RadioButton _optGlobal;

	[AccessedThroughProperty("optLocal")]
	private RadioButton _optLocal;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtStockDaysLimit")]
	private TextBox _txtStockDaysLimit;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("grdPPStatus")]
	private GridEX _grdPPStatus;

	[AccessedThroughProperty("btnClearGrid")]
	private Button _btnClearGrid;

	[AccessedThroughProperty("grpCountSold")]
	private GroupBox _grpCountSold;

	[AccessedThroughProperty("txtLower20Sold")]
	private TextBox _txtLower20Sold;

	[AccessedThroughProperty("txtTop80Sold")]
	private TextBox _txtTop80Sold;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grpCountStock")]
	private GroupBox _grpCountStock;

	[AccessedThroughProperty("txtLower20Stock")]
	private TextBox _txtLower20Stock;

	[AccessedThroughProperty("txtTop80Stock")]
	private TextBox _txtTop80Stock;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	private NameValueCollection mobjControlList;

	private double NoOfDays;

	private DateTime time;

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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
			}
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

	internal virtual uiListControl lstLineItemsBot20
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItemsBot20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstLineItemsBot20 = value;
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
			EventHandler value2 = btnGenerateReport_Click_1;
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

	internal virtual uiListControl lstLineItemsTop80
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItemsTop80;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstLineItemsTop80 = value;
		}
	}

	internal virtual TabControl TabAvailabiltyReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAvailabiltyReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabAvailabiltyReport_SelectedIndexChanged;
			if (_TabAvailabiltyReport != null)
			{
				_TabAvailabiltyReport.SelectedIndexChanged -= value2;
			}
			_TabAvailabiltyReport = value;
			if (_TabAvailabiltyReport != null)
			{
				_TabAvailabiltyReport.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GridEX grdDetailRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDetailRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDetailRecord = value;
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

	internal virtual RadioButton optGlobal
	{
		[DebuggerNonUserCode]
		get
		{
			return _optGlobal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optGlobal = value;
		}
	}

	internal virtual RadioButton optLocal
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLocal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optLocal = value;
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

	internal virtual TextBox txtStockDaysLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStockDaysLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtStockDaysLimit_KeyPress;
			if (_txtStockDaysLimit != null)
			{
				_txtStockDaysLimit.KeyPress -= value2;
			}
			_txtStockDaysLimit = value;
			if (_txtStockDaysLimit != null)
			{
				_txtStockDaysLimit.KeyPress += value2;
			}
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual GridEX grdPPStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPPStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPPStatus = value;
		}
	}

	internal virtual Button btnClearGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearGrid_Click;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click -= value2;
			}
			_btnClearGrid = value;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpCountSold
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCountSold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCountSold = value;
		}
	}

	internal virtual TextBox txtLower20Sold
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLower20Sold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLower20Sold = value;
		}
	}

	internal virtual TextBox txtTop80Sold
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTop80Sold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTop80Sold = value;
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

	internal virtual GroupBox grpCountStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCountStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCountStock = value;
		}
	}

	internal virtual TextBox txtLower20Stock
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLower20Stock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLower20Stock = value;
		}
	}

	internal virtual TextBox txtTop80Stock
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTop80Stock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTop80Stock = value;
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

	[DebuggerNonUserCode]
	public frmAvailabiltyReport()
	{
		base.KeyDown += frmAvailabiltyReport_KeyDown;
		base.Load += frmAvailabiltyReport_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmAvailabiltyReport));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.grpCountStock = new System.Windows.Forms.GroupBox();
		this.txtLower20Stock = new System.Windows.Forms.TextBox();
		this.txtTop80Stock = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.grpCountSold = new System.Windows.Forms.GroupBox();
		this.txtLower20Sold = new System.Windows.Forms.TextBox();
		this.txtTop80Sold = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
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
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtStockDaysLimit = new System.Windows.Forms.TextBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.optGlobal = new System.Windows.Forms.RadioButton();
		this.optLocal = new System.Windows.Forms.RadioButton();
		this.grdDetailRecord = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnClearGrid = new System.Windows.Forms.Button();
		this.grdPPStatus = new Janus.Windows.GridEX.GridEX();
		this.lstShopInfo = new Candela.uiListControl();
		this.lstLineItemsBot20 = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.lstLineItemsTop80 = new Candela.uiListControl();
		this.TabAvailabiltyReport = new System.Windows.Forms.TabControl();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel1.SuspendLayout();
		this.grpCountStock.SuspendLayout();
		this.grpCountSold.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetailRecord).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPPStatus).BeginInit();
		this.TabAvailabiltyReport.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.grpCountStock);
		this.Panel1.Controls.Add(this.grpCountSold);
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 607);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(982, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.grpCountStock.Controls.Add(this.txtLower20Stock);
		this.grpCountStock.Controls.Add(this.txtTop80Stock);
		this.grpCountStock.Controls.Add(this.Label7);
		this.grpCountStock.Controls.Add(this.Label8);
		this.grpCountStock.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.GroupBox groupBox = this.grpCountStock;
		location = new System.Drawing.Point(550, 0);
		groupBox.Location = location;
		this.grpCountStock.Name = "grpCountStock";
		System.Windows.Forms.GroupBox groupBox2 = this.grpCountStock;
		size = new System.Drawing.Size(192, 50);
		groupBox2.Size = size;
		this.grpCountStock.TabIndex = 12;
		this.grpCountStock.TabStop = false;
		this.grpCountStock.Text = "Stock Out";
		this.grpCountStock.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtLower20Stock;
		location = new System.Drawing.Point(140, 19);
		textBox.Location = location;
		this.txtLower20Stock.Name = "txtLower20Stock";
		this.txtLower20Stock.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtLower20Stock;
		size = new System.Drawing.Size(36, 20);
		textBox2.Size = size;
		this.txtLower20Stock.TabIndex = 5;
		this.txtLower20Stock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtTop80Stock;
		location = new System.Drawing.Point(51, 20);
		textBox3.Location = location;
		this.txtTop80Stock.Name = "txtTop80Stock";
		this.txtTop80Stock.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtTop80Stock;
		size = new System.Drawing.Size(36, 20);
		textBox4.Size = size;
		this.txtTop80Stock.TabIndex = 4;
		this.txtTop80Stock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(91, 23);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label7.TabIndex = 1;
		this.Label7.Text = "Bott. 20%";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label8;
		location = new System.Drawing.Point(4, 23);
		label3.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label4 = this.Label8;
		size = new System.Drawing.Size(49, 13);
		label4.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Top 80%";
		this.grpCountSold.Controls.Add(this.txtLower20Sold);
		this.grpCountSold.Controls.Add(this.txtTop80Sold);
		this.grpCountSold.Controls.Add(this.Label4);
		this.grpCountSold.Controls.Add(this.Label3);
		this.grpCountSold.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.GroupBox groupBox3 = this.grpCountSold;
		location = new System.Drawing.Point(742, 0);
		groupBox3.Location = location;
		this.grpCountSold.Name = "grpCountSold";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCountSold;
		size = new System.Drawing.Size(192, 50);
		groupBox4.Size = size;
		this.grpCountSold.TabIndex = 10;
		this.grpCountSold.TabStop = false;
		this.grpCountSold.Text = "Sold";
		this.grpCountSold.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtLower20Sold;
		location = new System.Drawing.Point(140, 19);
		textBox5.Location = location;
		this.txtLower20Sold.Name = "txtLower20Sold";
		this.txtLower20Sold.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtLower20Sold;
		size = new System.Drawing.Size(36, 20);
		textBox6.Size = size;
		this.txtLower20Sold.TabIndex = 5;
		this.txtLower20Sold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox7 = this.txtTop80Sold;
		location = new System.Drawing.Point(51, 19);
		textBox7.Location = location;
		this.txtTop80Sold.Name = "txtTop80Sold";
		this.txtTop80Sold.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtTop80Sold;
		size = new System.Drawing.Size(36, 20);
		textBox8.Size = size;
		this.txtTop80Sold.TabIndex = 4;
		this.txtTop80Sold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(90, 23);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(52, 13);
		label6.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "Bott. 20%";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(4, 22);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Top 80%";
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(934, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(568, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(514, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(460, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(406, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(352, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(971, 538);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(965, 535);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(959, 489);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(-3, 6);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(962, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		size = new System.Drawing.Size(971, 538);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.grdDetailRecord);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(963, 64);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnLoadFile;
		location = new System.Drawing.Point(611, 28);
		button21.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button22 = this.btnLoadFile;
		size = new System.Drawing.Size(151, 23);
		button22.Size = size;
		this.btnLoadFile.TabIndex = 35;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.txtStockDaysLimit);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox6;
		location = new System.Drawing.Point(409, 9);
		groupBox9.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox6;
		size = new System.Drawing.Size(130, 43);
		groupBox10.Size = size;
		this.GroupBox6.TabIndex = 34;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Stock Days Limit";
		this.txtStockDaysLimit.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox9 = this.txtStockDaysLimit;
		location = new System.Drawing.Point(6, 17);
		textBox9.Location = location;
		this.txtStockDaysLimit.MaxLength = 250;
		this.txtStockDaysLimit.Name = "txtStockDaysLimit";
		System.Windows.Forms.TextBox textBox10 = this.txtStockDaysLimit;
		size = new System.Drawing.Size(118, 20);
		textBox10.Size = size;
		this.txtStockDaysLimit.TabIndex = 74;
		this.txtStockDaysLimit.Tag = "";
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.optGlobal);
		this.GroupBox5.Controls.Add(this.optLocal);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(273, 9);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(130, 43);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Top 100 Items";
		this.optGlobal.AutoSize = true;
		this.optGlobal.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optGlobal;
		location = new System.Drawing.Point(6, 19);
		radioButton.Location = location;
		this.optGlobal.Name = "optGlobal";
		System.Windows.Forms.RadioButton radioButton2 = this.optGlobal;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.optGlobal.TabIndex = 32;
		this.optGlobal.TabStop = true;
		this.optGlobal.Text = "Global";
		this.optGlobal.UseVisualStyleBackColor = true;
		this.optLocal.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optLocal;
		location = new System.Drawing.Point(71, 19);
		radioButton3.Location = location;
		this.optLocal.Name = "optLocal";
		System.Windows.Forms.RadioButton radioButton4 = this.optLocal;
		size = new System.Drawing.Size(51, 17);
		radioButton4.Size = size;
		this.optLocal.TabIndex = 33;
		this.optLocal.Text = "Local";
		this.optLocal.UseVisualStyleBackColor = true;
		this.grdDetailRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDetailRecord.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdDetailRecord.DesignTimeLayout = gridEXLayout2;
		this.grdDetailRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDetailRecord.EmptyRows = true;
		this.grdDetailRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDetailRecord.GroupByBoxVisible = false;
		this.grdDetailRecord.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDetailRecord;
		location = new System.Drawing.Point(654, 19);
		gridEX3.Location = location;
		this.grdDetailRecord.Name = "grdDetailRecord";
		this.grdDetailRecord.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDetailRecord;
		size = new System.Drawing.Size(70, 27);
		gridEX4.Size = size;
		this.grdDetailRecord.TabIndex = 28;
		this.grdDetailRecord.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDetailRecord.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDetailRecord.Visible = false;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(258, 43);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(137, 16);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(120, 17);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker5.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnLoadFile);
		this.GroupBox1.Controls.Add(this.btnClearGrid);
		this.GroupBox1.Controls.Add(this.grdPPStatus);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.lstLineItemsBot20);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.lstLineItemsTop80);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox15.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(963, 471);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnClearGrid;
		location = new System.Drawing.Point(710, 364);
		button23.Location = location;
		this.btnClearGrid.Name = "btnClearGrid";
		System.Windows.Forms.Button button24 = this.btnClearGrid;
		size = new System.Drawing.Size(52, 23);
		button24.Size = size;
		this.btnClearGrid.TabIndex = 36;
		this.btnClearGrid.Text = "Clear";
		this.btnClearGrid.UseVisualStyleBackColor = true;
		this.grdPPStatus.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout3.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdPPStatus.DesignTimeLayout = gridEXLayout3;
		this.grdPPStatus.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPPStatus.EmptyRows = true;
		this.grdPPStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdPPStatus.GroupByBoxVisible = false;
		this.grdPPStatus.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdPPStatus;
		location = new System.Drawing.Point(610, 57);
		gridEX5.Location = location;
		this.grdPPStatus.Name = "grdPPStatus";
		this.grdPPStatus.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdPPStatus;
		size = new System.Drawing.Size(153, 346);
		gridEX6.Size = size;
		this.grdPPStatus.TabIndex = 29;
		this.grdPPStatus.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPPStatus.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(380, 12);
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
		size = new System.Drawing.Size(225, 412);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 27;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstLineItemsBot20.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItemsBot20.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItemsBot20.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItemsBot20.disableWhenChecked = false;
		this.lstLineItemsBot20.HeadingLabelName = null;
		this.lstLineItemsBot20.HeadingText = "Group B";
		Candela.uiListControl obj3 = this.lstLineItemsBot20;
		location = new System.Drawing.Point(197, 12);
		obj3.Location = location;
		this.lstLineItemsBot20.Name = "lstLineItemsBot20";
		this.lstLineItemsBot20.ShopOwnerID = null;
		this.lstLineItemsBot20.ShowAddNewButton = false;
		this.lstLineItemsBot20.ShowFilterButton = true;
		this.lstLineItemsBot20.ShowInverse = true;
		this.lstLineItemsBot20.ShowMagnifierButton = true;
		this.lstLineItemsBot20.ShowNoCheck = false;
		this.lstLineItemsBot20.ShowResetAllButton = true;
		this.lstLineItemsBot20.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstLineItemsBot20;
		size = new System.Drawing.Size(177, 412);
		obj4.Size = size;
		this.lstLineItemsBot20.TabIndex = 26;
		this.lstLineItemsBot20.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button25 = this.btnGenerateReport;
		location = new System.Drawing.Point(784, 413);
		button25.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button26 = this.btnGenerateReport;
		size = new System.Drawing.Size(179, 58);
		button26.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.lstLineItemsTop80.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItemsTop80.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItemsTop80.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItemsTop80.disableWhenChecked = false;
		this.lstLineItemsTop80.HeadingLabelName = null;
		this.lstLineItemsTop80.HeadingText = "Group A";
		Candela.uiListControl obj5 = this.lstLineItemsTop80;
		location = new System.Drawing.Point(14, 12);
		obj5.Location = location;
		this.lstLineItemsTop80.Name = "lstLineItemsTop80";
		this.lstLineItemsTop80.ShopOwnerID = null;
		this.lstLineItemsTop80.ShowAddNewButton = false;
		this.lstLineItemsTop80.ShowFilterButton = true;
		this.lstLineItemsTop80.ShowInverse = true;
		this.lstLineItemsTop80.ShowMagnifierButton = true;
		this.lstLineItemsTop80.ShowNoCheck = false;
		this.lstLineItemsTop80.ShowResetAllButton = true;
		this.lstLineItemsTop80.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstLineItemsTop80;
		size = new System.Drawing.Size(177, 412);
		obj6.Size = size;
		this.lstLineItemsTop80.TabIndex = 25;
		this.lstLineItemsTop80.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.TabAvailabiltyReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabAvailabiltyReport.Controls.Add(this.TabPgCriteria);
		this.TabAvailabiltyReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabAvailabiltyReport = this.TabAvailabiltyReport;
		location = new System.Drawing.Point(3, 34);
		tabAvailabiltyReport.Location = location;
		System.Windows.Forms.TabControl tabAvailabiltyReport2 = this.TabAvailabiltyReport;
		margin = new System.Windows.Forms.Padding(0);
		tabAvailabiltyReport2.Margin = margin;
		this.TabAvailabiltyReport.Name = "TabAvailabiltyReport";
		System.Windows.Forms.TabControl tabAvailabiltyReport3 = this.TabAvailabiltyReport;
		location = new System.Drawing.Point(0, 0);
		tabAvailabiltyReport3.Padding = location;
		this.TabAvailabiltyReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAvailabiltyReport4 = this.TabAvailabiltyReport;
		size = new System.Drawing.Size(979, 564);
		tabAvailabiltyReport4.Size = size;
		this.TabAvailabiltyReport.TabIndex = 14;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(982, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 28;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(0, 3);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(558, 24);
		label12.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "D -35 Availability Report";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(982, 657);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAvailabiltyReport);
		this.KeyPreview = true;
		this.Name = "frmAvailabiltyReport";
		this.Text = "Availability Report";
		this.Panel1.ResumeLayout(false);
		this.grpCountStock.ResumeLayout(false);
		this.grpCountStock.PerformLayout();
		this.grpCountSold.ResumeLayout(false);
		this.grpCountSold.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetailRecord).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPPStatus).EndInit();
		this.TabAvailabiltyReport.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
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

	private void frmAvailabiltyReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			lstShopInfo.ConfigureControl();
			FillCombos();
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			grdPPStatus.RecordNavigatorText = "";
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.EmptyRows = false;
			grdAllRecords.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Average;
			grdAllRecords.RootTable.Columns[22].Selectable = true;
			grdAllRecords.RootTable.Columns[22].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[22].ButtonDisplayMode = CellButtonDisplayMode.Always;
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if (column.Index != 0)
				{
					column.TextAlignment = TextAlignment.Far;
					column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			DataTable all = new LineItemDAL().GetAll();
			lstLineItemsTop80.ListItem.DisplayMember = "Line Item Name";
			lstLineItemsTop80.ListItem.ValueMember = "Line Item ID";
			lstLineItemsTop80.ListItem.DataSource = all;
			DataTable all2 = new LineItemDAL().GetAll();
			lstLineItemsBot20.ListItem.DisplayMember = "Line Item Name";
			lstLineItemsBot20.ListItem.ValueMember = "Line Item ID";
			lstLineItemsBot20.ListItem.DataSource = all2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	private void btnGenerateReport_Click_1(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if ((lstLineItemsBot20.SelectedIDs.Length < 1) | (lstLineItemsTop80.SelectedIDs.Length < 1))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
					return;
				}
				if (lstShopInfo.SelectedIDs.Length < 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Shop");
					return;
				}
				if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDate"));
					return;
				}
				if ((txtStockDaysLimit.Text.Length > 0 && !Versioned.IsNumeric(txtStockDaysLimit.Text)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Stock days limit must be numeric value.");
					return;
				}
				time = DateTime.Now;
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Cursor = Cursors.WaitCursor;
				if (TabAvailabiltyReport.TabPages.Count > 2)
				{
					int num = TabAvailabiltyReport.TabPages.Count - 1;
					int num2 = 2;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						TabAvailabiltyReport.TabPages.RemoveAt(2);
						num2++;
					}
				}
				DateTime date = dtpFromDate.Value.Date;
				DateTime dateTime = dtpToDate.Value.Date.AddDays(1.0);
				NoOfDays = (date - dateTime).TotalDays;
				if (NoOfDays < 0.0)
				{
					NoOfDays *= -1.0;
				}
				string selectedIDs = lstShopInfo.SelectedIDs;
				string empty = string.Empty;
				double num5 = -9999999999.0;
				string text = string.Empty;
				GridEXRow[] rows = grdPPStatus.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					text = ((Operators.CompareString(text.Trim(), string.Empty, TextCompare: false) != 0) ? (text + "," + gridEXRow.Cells[0].Value.ToString()) : gridEXRow.Cells[0].Value.ToString());
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					text = "-1";
				}
				if ((Operators.CompareString(txtStockDaysLimit.Text.Trim(), string.Empty, TextCompare: false) != 0 && Versioned.IsNumeric(txtStockDaysLimit.Text)) ? true : false)
				{
					num5 = Conversions.ToDouble(txtStockDaysLimit.Text);
				}
				empty = "Exec Sp_Get_AvailabilityReportData_Detail '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "','" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + "', '" + lstLineItemsTop80.SelectedIDs + "," + lstLineItemsBot20.SelectedIDs + "','" + selectedIDs + "','All'," + Conversions.ToString(lstShopInfo.ListItem.SelectedItems.Count) + "," + Conversions.ToString(NoOfDays) + ", " + Conversions.ToString(num5) + ", '" + text + "' ";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				DataTable dataTable = new DALReports().GetDataTable("select * from tempSaleTable order by saleValue desc");
				decimal num6 = 0m;
				dataTable.Columns["Top 80% StockOut"].Expression = " iif(RunningTotal<=80,iif(ClosingQty<=0,iif(Sales > 0,'True','False'),'False'),'False') ";
				dataTable.Columns["Lower 20% StockOut"].Expression = " iif(RunningTotal > 80,iif(ClosingQty<=0,iif(Sales > 0,'True','False'),'False'),'False') ";
				dataTable.Columns["Stock Days"].Expression = " iif(isnull(isnull(sales,0)/" + NoOfDays + ",1) = 0,1,isnull(isnull(sales,0)/" + NoOfDays + ",0)) ";
				dataTable.Columns["Top 80% sold"].Expression = " iif(RunningTotal < =80,iif(sales > 0,1,0),0) ";
				dataTable.Columns["Lower 20% Sold"].Expression = " iif(RunningTotal > 80,iif(sales > 0,1,0),0) ";
				int num7 = dataTable.Rows.Count - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					int num4 = num7;
					if (num9 > num4)
					{
						break;
					}
					if (num8 == 0)
					{
						num6 = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num8]["criteria"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num8]["criteria"])));
						dataTable.Rows[num8]["RunningTotal"] = num6;
					}
					else
					{
						num6 = Conversions.ToDecimal(Operators.AddObject(num6, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num8]["criteria"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num8]["criteria"]))));
						dataTable.Rows[num8]["RunningTotal"] = num6;
					}
					num8++;
				}
				empty = "truncate table tmptmpdetailtable";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				if (dataTable.Rows.Count > 0)
				{
					using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					using SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection);
					sqlBulkCopy.DestinationTableName = "tmptmpdetailtable";
					sqlBulkCopy.ColumnMappings.Add("Code", "Code");
					sqlBulkCopy.ColumnMappings.Add("item_name", "Item_Name");
					sqlBulkCopy.ColumnMappings.Add("Comb", "Comb");
					sqlBulkCopy.ColumnMappings.Add("Size", "Size");
					sqlBulkCopy.ColumnMappings.Add("sales", "sales");
					sqlBulkCopy.ColumnMappings.Add("saleValue", "saleValue");
					sqlBulkCopy.ColumnMappings.Add("Price", "Price");
					sqlBulkCopy.ColumnMappings.Add("ShopName", "ShopName");
					sqlBulkCopy.ColumnMappings.Add("ShopID", "ShopID");
					sqlBulkCopy.ColumnMappings.Add("product_item_id", "product_item_id");
					sqlBulkCopy.ColumnMappings.Add("ClosingQty", "ClosingQty");
					sqlBulkCopy.ColumnMappings.Add("ClosingValue", "ClosingValue");
					sqlBulkCopy.ColumnMappings.Add("ClosingCostValue", "ClosingCostValue");
					sqlBulkCopy.ColumnMappings.Add("criteria", "criteria");
					sqlBulkCopy.ColumnMappings.Add("RunningTotal", "RunningTotal");
					sqlBulkCopy.ColumnMappings.Add("Category_id", "Category_id");
					sqlBulkCopy.ColumnMappings.Add("category_name", "category_name");
					sqlBulkCopy.ColumnMappings.Add("LineItemId", "LineItemId");
					sqlBulkCopy.ColumnMappings.Add("[Top 80% StockOut]", "Top80PerStockOut");
					sqlBulkCopy.ColumnMappings.Add("[Lower 20% StockOut]", "Lower20PerStockOut");
					sqlBulkCopy.ColumnMappings.Add("[Stock Days]", "StockDays");
					sqlBulkCopy.ColumnMappings.Add("[Top 80% sold]", "Top80PerSold");
					sqlBulkCopy.ColumnMappings.Add("[Lower 20% Sold]", "Lower20PerSold");
					sqlConnection.Open();
					sqlBulkCopy.WriteToServer(dataTable);
					sqlConnection.Close();
				}
				empty = " set identity_insert TmpDetailTable on   Insert into TmpDetailTable(Code,Item_name,Comb,Size,sales,saleValue,Price,ShopName,ShopID,product_item_id,  ClosingQty,ClosingValue,ClosingCostValue,criteria,  RunningTotal,Category_id,Category_name,LineItemId,Top80PerStockOut,Lower20perStockOut,stockDays,Top80PerSold,Lower20PerSold,  TopProducts,ID)    Select Code,Item_name,Comb,Size,sales,saleValue,Price,ShopName,ShopID,product_item_id,ClosingQty,ClosingValue,ClosingCostValue,criteria,RunningTotal,Category_id,Category_name,LineItemId,Top80PerStockOut,Lower20perStockOut,stockDays,Top80PerSold,Lower20PerSold,TopProducts,ID   from tmptmpDetailtable   where [StockDays] > " + num5 + " and product_item_id not in (SELECT Value FROM fn_Split('" + text + "', ',')) set identity_insert TmpDetailTable off";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				if (optGlobal.Checked)
				{
					empty = "Update tmpdetailTable set TopProducts='TH' where product_item_id in ( select Top 100 Product_item_id from (select SUm((tblSalesLineItems.qty * tblSalesLineItems.Unit_price)-  (  ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)  +  CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN isnull(tblsaleslineitems.mem_discount_amount, 0) ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)  +  ISNULL(tblSalesLineItems.product_mkt_Discount, 0)  -  ISNULL(tblSalesLineItems.product_adj_Discount, 0)  )) as sale,product_item_id  From tblsaleslineitems  Group By Product_item_id) as a order by sale desc ) ";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				}
				else
				{
					empty = "Update tmpdetailTable set TopProducts='TH' where product_item_id in ( select Top 100 Product_item_id from (select SUm((tblSalesLineItems.qty * tblSalesLineItems.Unit_price)-  (  ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)  +  CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN isnull(tblsaleslineitems.mem_discount_amount, 0) ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)  +  ISNULL(tblSalesLineItems.product_mkt_Discount, 0)  -  ISNULL(tblSalesLineItems.product_adj_Discount, 0)  )) as sale,product_item_id  From tblsaleslineitems where shop_id=" + lstShopInfo.SelectedIDs + " Group By Product_item_id) as a order by sale desc ) ";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				}
				ShowResult();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ShowResult()
	{
		try
		{
			string selectedIDs = lstShopInfo.SelectedIDs;
			string selectedIDs2 = lstLineItemsTop80.SelectedIDs;
			string selectedIDs3 = lstLineItemsBot20.SelectedIDs;
			StringBuilder stringBuilder = new StringBuilder();
			Application.DoEvents();
			stringBuilder.AppendLine(" if exists (select * from tempdb.dbo.sysobjects o where o.xtype in ('U') and o.id = object_ID(N'tempdb..[#TmpTable]') )  ");
			stringBuilder.AppendLine(" Drop table #TmpTable ");
			stringBuilder.AppendLine(" create table #TmpTable (ClosingQty money null, ClosingValue money null,ShopID numeric null)  ");
			stringBuilder.AppendLine(" Insert into #TmpTable  ");
			stringBuilder.AppendLine(" exec SP_Get_StockSumforShop '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + "', '" + selectedIDs + "', " + Conversions.ToString(lstShopInfo.ListItem.SelectedItems.Count) + ", 'Shopsum' ");
			stringBuilder.AppendLine(" Select distinct Shop.Shop_Name, isnull(SUM(T.SaleValue)/" + Conversions.ToString(NoOfDays) + ",0) as [AverageDailySales],Tmp.ShopId, Tmp.ClosingQty, isnull(ST100.STVal,0) as [BranchSTValue], isnull(Av100.Avper,0) as [AvPer100], isnull(STTop100.STVal,0) as [STVal100], ");
			stringBuilder.AppendLine(" isnull(StockDays100.StockDays,0) as [StockDays100], isnull(Top80PerSaleAvail.Avail,0) as AvPer80, isnull(st80.STVal,0) as [STVal80], ");
			stringBuilder.AppendLine(" isnull(StockDays80.StockDays80,0) as [StockDays80], isnull(Bottom20Per.Avail,0) as AvPer20,isnull(STVal20.stval,0) as [STVal20], isnull(stockDays20.stockDays20,0) as [stockDays20], ");
			stringBuilder.AppendLine(" isnull(Top80PerSaleAvailConsumer.Avail,0) as AvPer801, isnull(st80Consumer.STVal,0) as [STVal801],  ");
			stringBuilder.AppendLine(" isnull(StockDays80Consumer.StockDays80,0) as [StockDays801], isnull(Bottom20PerConsumer.Avail,0) as AvPer201, ");
			stringBuilder.AppendLine(" isnull(STVal20Consumer.stval,0) as [STVal201], isnull(stockDays20Consumer.stockDays20,0) as [stockDays201],  ");
			stringBuilder.AppendLine(" isnull( 100 - ((isnull(Top80PerSaleAvail.M1,0) + isnull(Bottom20Per.N1,0) + isnull(OverAllAvail.M2,0) + isnull(OverAllAvail.N2,0)) * 1.00/Case When(isnull(OverAllAvail.K1,0)+isnull(OverAllAvail.k2,0)) = 0 Then 1 Else isnull(OverAllAvail.K1,0)+isnull(OverAllAvail.k2,0) End) * 100,0) as OverAllAvailPer, ");
			stringBuilder.AppendLine(" isnull(isnull(ST100.STVal,0) / (Case When SUM(T.SaleValue)/" + Conversions.ToString(NoOfDays) + "= 0 Then 1 Else SUM(T.SaleValue)/ " + Conversions.ToString(NoOfDays) + " End),0) as OverAllStockDays, 'Detail' as [View Detail]     from #TmpTable TMP  ");
			stringBuilder.AppendLine(" left outer join tmpDetailTable T on T.ShopId = TMP.ShopId ");
			stringBuilder.AppendLine(" Left Outer join ( ");
			stringBuilder.AppendLine(" select 100 -  isnull(AvPer,0) as AvPer, sh.shop_id as ShopId from tblDefShops sh left outer join ( ");
			stringBuilder.AppendLine(" select COUNT(Code) as [AvPer], shopId from TmpDetailTable  ");
			stringBuilder.AppendLine(" Where  topProducts = 'TH' and sales > 0 and isnull(ClosingQty,0) = 0 and ShopId in (" + selectedIDs + ") Group by shopId) b on sh.shop_id = b.shopId where sh.shop_id in (" + selectedIDs + ") ) as Av100 on AV100.ShopId = TMP.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" Select SPI.shopId [ShopId], SUM(SPI.ClosingValue) as [STVal] from TmpDetailTable SPI  ");
			stringBuilder.AppendLine(" inner join tblProductItem PI on SPI.Product_Item_ID = PI.Product_ITem_id ");
			stringBuilder.AppendLine(" where SPI.ShopID in (" + selectedIDs + ") Group by SPI.shopId ) as ST100 on ST100.shopId = TMP.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select shopId, AVG(stockDays)  as [StockDays] from TmpDetailTable where topProducts = 'TH' and shopId in (" + selectedIDs + ") group by shopid) as  StockDays100 on StockDays100.ShopId = TMP.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" Select SPI.shopId [ShopId], SUM(SPI.ClosingValue) as [STVal] from TmpDetailTable SPI  ");
			stringBuilder.AppendLine(" where SPI.ShopID in (" + selectedIDs + ") and topProducts = 'TH'  Group by SPI.shopId ) as STTop100 on STTop100.shopId = TMP.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as ShopId,isnull(a.Top80PerStockOut,0) as M1, (1 - (isnull(a.Top80PerStockOut,0) * 1.00/isnull(b.Top80PerSold,1))) * 100 as Avail from   ");
			stringBuilder.AppendLine(" tbldefshops sh left outer join (select shopid, case when count(Top80PerStockOut)=0   ");
			stringBuilder.AppendLine(" Then 1 else count(Top80PerStockOut) end as Top80PerStockOut  from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and Top80PerStockOut = 'True' ");
			stringBuilder.AppendLine(" and LineItemId in (" + selectedIDs2 + ") group by shopid) a  on  a.shopid = sh.shop_id left outer join ( ");
			stringBuilder.AppendLine(" select shopid, case when Count(Top80PerSold) = 0 THen 1 else Count(Top80PerSold) end as Top80PerSold from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(top80PerSold,0) = 1 and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid ) b on b.shopid=sh.shop_id where sh.shop_id in (" + selectedIDs + ") ) as Top80PerSaleAvail on Top80PerSaleAvail.shopid = TMP.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, Sum(ClosingValue) as StVal from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) <=80  and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid) as St80 on st80.Shopid = TMP.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select shopId, AVG(StockDays) as [StockDays80] from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) <=80 and sales > 0 and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid) as StockDays80 on StockDays80.ShopId = tmp.ShopId ");
			stringBuilder.AppendLine(" Left outer join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, isnull(a.Lower20PerStockOut,0) as N1, (1 - (isnull(a.Lower20PerStockOut,0) * 1.00/isnull(b.Lower20PerSold,1))) * 100 as Avail from  ");
			stringBuilder.AppendLine(" tbldefshops sh left outer join (select shopid, case when count  ");
			stringBuilder.AppendLine(" (Lower20PerStockOut)=0 Then 1 else count(Lower20PerStockOut) end as Lower20PerStockOut  from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and Lower20PerStockOut = 'True' and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid ) a on  a.shopid = sh.shop_id left outer join (  ");
			stringBuilder.AppendLine(" select shopid, case when Count(Lower20PerSold) = 0 THen 1 else Count(Lower20PerSold) end as Lower20PerSold from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(Lower20PerSold,0) = 1 and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid ) b on b.shopid=sh.shop_id where sh.shop_id in (" + selectedIDs + ") ) as Bottom20Per on Bottom20Per.ShopId = tmp.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, Sum(ClosingValue) as StVal from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) > 80 and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid) as STVal20 on STVal20.shopId = tmp.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select shopId, AVG(StockDays) as [StockDays20] from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) > 80 and sales > 0 and LineItemId in (" + selectedIDs2 + ") ");
			stringBuilder.AppendLine(" group by shopid) as stockDays20 on stockDays20.shopid = tmp.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, isnull(a.Top80PerStockOut,0) as M1, (1 - (isnull(a.Top80PerStockOut,0) * 1.00/isnull(b.Top80PerSold,1))) * 100 as Avail from   ");
			stringBuilder.AppendLine(" tbldefshops sh left outer join (select shopid, case when count(Top80PerStockOut)=0   ");
			stringBuilder.AppendLine(" Then 1 else count(Top80PerStockOut) end as Top80PerStockOut  from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and Top80PerStockOut = 'True' and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) a  on  a.shopid = sh.shop_id left outer join ( ");
			stringBuilder.AppendLine(" select shopid, case when Count(Top80PerSold) = 0 THen 1 else Count(Top80PerSold) end as Top80PerSold from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(top80PerSold,0) = 1 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) b on b.shopid=sh.shop_id where sh.shop_id in (" + selectedIDs + ")) as Top80PerSaleAvailConsumer on Top80PerSaleAvailConsumer.shopid = TMP.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, Sum(ClosingValue) as StVal from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) <=80 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) as St80Consumer on St80Consumer.Shopid = TMP.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, AVG(StockDays) as [StockDays80] from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) <=80 and sales > 0 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) as StockDays80Consumer on StockDays80Consumer.ShopId = tmp.ShopId ");
			stringBuilder.AppendLine(" Left outer join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as ShopId, isnull(a.Lower20PerStockOut,0) as N2, (1 - (isnull(a.Lower20PerStockOut,0) * 1.00/isnull(b.Lower20PerSold,1))) * 100 as Avail from  ");
			stringBuilder.AppendLine(" tbldefshops sh left outer join (select shopid, case when count  ");
			stringBuilder.AppendLine(" (Lower20PerStockOut)=0 Then 1 else count(Lower20PerStockOut) end as Lower20PerStockOut  from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and Lower20PerStockOut = 'True' and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) a on  a.shopid = sh.shop_id left outer join ( ");
			stringBuilder.AppendLine(" select shopid, case when Count(Lower20PerSold) = 0 THen 1 else Count(Lower20PerSold) end as Lower20PerSold from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(Lower20PerSold,0) = 1 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) b on b.shopid=sh.shop_id where sh.shop_id in (" + selectedIDs + ") ) as Bottom20PerConsumer on Bottom20PerConsumer.ShopId = tmp.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, Sum(ClosingValue) as StVal from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) > 80 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid ) as STVal20Consumer on STVal20Consumer.shopId = tmp.ShopId ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select distinct shopId, AVG(StockDays) as [StockDays20] from TmpDetailTable D ");
			stringBuilder.AppendLine(" where shopId in (" + selectedIDs + ") and isnull(runningTotal,0) > 80 and sales > 0 and LineItemId in (" + selectedIDs3 + ") ");
			stringBuilder.AppendLine(" group by shopid) as stockDays20Consumer on stockDays20Consumer.shopid = tmp.shopid ");
			stringBuilder.AppendLine(" left outer join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, M2,N2,k1,k2 from (  select a.shopid, a.M2,b.N2,C.k1, D.k2 from ( ( ");
			stringBuilder.AppendLine(" Select sh.shop_Id as shopId, M2 as M2 from ( ");
			stringBuilder.AppendLine(" select d.shopId, Count(D.Product_Item_Id) as M2 from TmpDetailTable D where shopId in (" + selectedIDs + ") and Top80PerStockOut = 'True'   ");
			stringBuilder.AppendLine(" and LineItemId in (" + selectedIDs3 + ") group by shopid ) as q Right outer join tblDefShops sh on q.shopId =  sh.Shop_id where sh.shop_id in (" + selectedIDs + ") ) a join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, N2 from (  ");
			stringBuilder.AppendLine(" select D.shopId, Count(D.Product_Item_Id) as N2 from TmpDetailTable D where shopId in (" + selectedIDs + ") and Lower20PerStockOut = 'True' ");
			stringBuilder.AppendLine(" and LineItemId in (" + selectedIDs3 + ") group by shopid ) as q Right outer join tblDefShops sh on q.shopId =  sh.Shop_id where sh.shop_id in(" + selectedIDs + ") ) b on a.shopid = b.shopid join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, K1 from (  ");
			stringBuilder.AppendLine(" select D.shopId, Count(D.Product_Item_Id) as K1 from TmpDetailTable D where shopId in (" + selectedIDs + ") and Sales > 0 ");
			stringBuilder.AppendLine(" and LineItemId in (" + selectedIDs2 + ") group by shopid ) as q Right outer join tblDefShops sh on q.shopId =  sh.Shop_id where sh.shop_id in (" + selectedIDs + ") ) c on b.shopid = c.shopid join ( ");
			stringBuilder.AppendLine(" select sh.shop_id as shopId, K2 from (  ");
			stringBuilder.AppendLine(" select D.shopId, Count(D.Product_Item_Id) as K2 from TmpDetailTable D where shopId in (" + selectedIDs + ") and Sales > 0 ");
			stringBuilder.AppendLine(" and LineItemId in (" + selectedIDs3 + ") group by shopid) as q Right outer join tblDefShops sh on q.shopId =  sh.Shop_id where sh.shop_id in (" + selectedIDs + ") ) d on c.shopid = d.shopid ) )as x Right outer join tblDefShops sh on x.shopId =  sh.Shop_id where sh.Shop_id in (" + selectedIDs + ") ) as OverAllAvail on OverAllAvail.shopid = tmp.shopid");
			stringBuilder.AppendLine(" left outer join tblDefShops Shop on Shop.Shop_Id = TMP.ShopId ");
			stringBuilder.AppendLine(" Group by Shop.Shop_Name, TMP.ShopId, Tmp.ClosingQty,Tmp.ClosingValue, Av100.AvPer, ST100.STVal, StockDays100.StockDays, Top80PerSaleAvail.Avail, st80.STVal, StockDays80.StockDays80, ");
			stringBuilder.AppendLine(" Top80PerSaleAvailConsumer.Avail,st80Consumer.STVal,StockDays80Consumer.StockDays80,Bottom20PerConsumer.Avail,STVal20Consumer.stval, stockDays20Consumer.stockDays20,  ");
			stringBuilder.AppendLine(" Bottom20Per.Avail, STVal20.stval, stockDays20.stockDays20, Top80PerSaleAvail.M1, Bottom20Per.N1, OverAllAvail.M2, OverAllAvail.N2, OverAllAvail.k1, OverAllAvail.k2");
			stringBuilder.AppendLine(" ,STTop100.STVal ");
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = dataTable;
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabAvailabiltyReport.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Availability Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			int num = Conversions.ToInteger(grdAllRecords.GetValue(2));
			foreach (TabPage tabPage3 in TabAvailabiltyReport.TabPages)
			{
				if (Operators.CompareString(tabPage3.Name, num.ToString(), TextCompare: false) == 0)
				{
					TabAvailabiltyReport.SelectedTab = TabAvailabiltyReport.TabPages[tabPage3.Name];
					ModUtlGlobalFunctions.EndProgressBar(this);
					return;
				}
			}
			TabPage tabPage2 = new TabPage();
			tabPage2.Name = Conversions.ToString(num);
			tabPage2.Text = Conversions.ToString(grdAllRecords.GetValue(0));
			GridEX gridEX = default(GridEX);
			foreach (Control control4 in TabAvailabiltyReport.TabPages[1].Controls)
			{
				Control control2 = new Control();
				control2 = CopyControl(control4, num);
				foreach (Control control5 in control4.Controls)
				{
					if (Operators.CompareString(control5.GetType().ToString(), "Janus.Windows.GridEX.GridEX", TextCompare: false) == 0)
					{
						gridEX = new GridEX();
						gridEX.Name = "grdDetailRecord" + num;
						gridEX.Size = control5.Size;
						gridEX.Location = control5.Location;
						gridEX.Font = control5.Font;
						GridDesignSettings(gridEX);
						gridEX.DataSource = GetDetail(num);
						gridEX.RetrieveStructure();
						ApplyDetailGridSetting(gridEX);
						control2.Controls.Add(gridEX);
					}
					else
					{
						control2.Controls.Add(CopyControl(control5, num, gridEX));
					}
				}
				tabPage2.Controls.Add(control2);
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			TabAvailabiltyReport.TabPages.Add(tabPage2);
			TabAvailabiltyReport.Refresh();
			TabAvailabiltyReport.SelectedTab = TabAvailabiltyReport.TabPages[tabPage2.Name];
			TabAvailabiltyReport.Refresh();
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  This function will create replica of any control passed as parameter. Function is not handeling Janus Gridex.
	///  </summary>
	/// <param name="ctrlSource">source control</param>
	/// <param name="Id"></param>
	/// <returns>control</returns>
	/// <remarks></remarks>
	public Control CopyControl(Control ctrlSource, int Id, GridEX myGrid = null)
	{
		Type type = ctrlSource.GetType();
		Control result = default(Control);
		try
		{
			Control control = (Control)type.InvokeMember("", BindingFlags.CreateInstance, null, null, null);
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite)
				{
					if (Operators.CompareString(propertyInfo.Name, "Name", TextCompare: false) == 0)
					{
						control.Name = ctrlSource.Name + "copy" + Id;
					}
					else if (Operators.CompareString(propertyInfo.Name, "MyGrid", TextCompare: false) == 0)
					{
						propertyInfo.SetValue(control, myGrid, null);
					}
					else
					{
						propertyInfo.SetValue(control, RuntimeHelpers.GetObjectValue(propertyInfo.GetValue(ctrlSource, null)), null);
					}
				}
			}
			if (Operators.CompareString(control.GetType().ToString(), "Candela.uiCtrlGridBar", TextCompare: false) == 0)
			{
				control = GridBarsetting((uiCtrlGridBar)control);
			}
			result = control;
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

	public DataTable GetDetail(int shopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		checked
		{
			try
			{
				string empty = string.Empty;
				empty = " SELECT Code,D.Item_Name as [Item_Name],LineItemId,L.field_Name as [Line Item],Price,D.Category_id,category_name as [Category],Comb, Size,  S.field_name as [Supplier], a.ManufacturedBy as [Manufactured By] , sales as [Sale Qty],isnull(saleValue,0) as [Sale Value],TopProducts as [Top Product],isnull(ClosingQty,0) as [Stock],  isnull(ClosingValue,0) as [Stock Value],isnull(ClosingCostValue,0) as [Stock Cost Value],   ShopName,ShopID,D.product_item_id,  isnull(criteria,0) as [Criteria],RunningTotal as [RunningTotal],Top80PerStockOut as [Top 80% StockOut],   Lower20PerStockOut as [Lower 20% StockOut],  StockDays as [Stock Days],Case When Top80PerSold = 1 Then 'True' else 'False' End as [Top 80% Sold],Case when Lower20PerSold = 1 Then 'True' else 'False' End as [Lower 20% Sold]  FROM TmpDetailTable D INNER JOIN TblDefLineItems L on L.Line_Item_Id = D.LineItemId Inner join tblproductItem P on D.Product_Item_id = P.Product_Item_Id  Inner join tblDefProducts DP on DP.Product_id = P.Product_id left outer join tblDefSuppliers S on S.supplier_id = DP.supplier_Id  left outer join (select CboId as ID, Engl_Us as [ManufacturedBy] from CbotableCollection where cboTableName = 'cboProductManufacturedBy') a on a.Id = DP.Manufacture_type  Where (shopId is null or shopId = " + Conversions.ToString(shopId) + "   ) ";
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandTimeout = 9000;
				sqlCommand.CommandText = empty;
				DataTable dataTable = new DataTable();
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
				DataTable schemaTable = sqlDataReader.GetSchemaTable();
				List<DataColumn> list = new List<DataColumn>();
				if (schemaTable != null)
				{
					foreach (DataRow row in schemaTable.Rows)
					{
						string columnName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["ColumnName"]));
						DataColumn dataColumn = new DataColumn(columnName, (Type)row["DataType"]);
						list.Add(dataColumn);
						dataTable.Columns.Add(dataColumn);
					}
				}
				while (sqlDataReader.Read())
				{
					DataRow dataRow2 = dataTable.NewRow();
					int num2 = list.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						dataRow2[list[num3]] = RuntimeHelpers.GetObjectValue(sqlDataReader[num3]);
						num3++;
					}
					dataTable.Rows.Add(dataRow2);
					num++;
				}
				sqlConnection.Close();
				sqlCommand.Dispose();
				return dataTable;
			}
			catch (SqlException ex)
			{
				ProjectData.SetProjectError(ex);
				SqlException ex2 = ex;
				sqlConnection.Close();
				throw ex2;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				sqlConnection.Close();
				throw ex4;
			}
			finally
			{
			}
		}
	}

	private void ApplyDetailGridSetting(GridEX grid)
	{
		try
		{
			grid.AllowEdit = InheritableBoolean.False;
			grid.RootTable.Columns[2].Visible = false;
			grid.RootTable.Columns[5].Visible = false;
			grid.RootTable.Columns[18].Visible = false;
			grid.RootTable.Columns[17].Visible = false;
			grid.RootTable.Columns[19].Visible = false;
			grid.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
			grid.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grid.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grid.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[20].FormatString = "";
			grid.RootTable.Columns[21].FormatString = "";
			grid.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grid.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grid.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grid.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grid.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grid.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grid.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grid.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grid.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grid.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GridDesignSettings(GridEX grid)
	{
		try
		{
			grid.DefaultAlphaLevel = 125;
			grid.DefaultAlphaMode = AlphaMode.UseAlpha;
			grid.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grid.TotalRow = InheritableBoolean.True;
			grid.AlternatingColors = true;
			grid.RecordNavigator = true;
			grid.AllowRemoveColumns = InheritableBoolean.True;
			grid.VisualStyle = VisualStyle.Office2003;
			grid.AlternatingRowFormatStyle.BackColor = Color.FromArgb(225, 236, 252);
			grid.GroupTotals = GroupTotals.Always;
			grid.VisualStyle = VisualStyle.Office2007;
			grid.TotalRowPosition = TotalRowPosition.BottomFixed;
			grid.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			grid.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
			grid.DefaultFilterRowComparison = FilterConditionOperator.Contains;
			grid.GroupByBoxVisible = true;
			grid.GroupTotals = GroupTotals.Always;
			grid.HideColumnsWhenGrouped = InheritableBoolean.True;
			grid.FilterMode = FilterMode.Automatic;
			grid.FilterRowInfoText = "Search here....";
			grid.FilterMode = FilterMode.Automatic;
			grid.FilterRowInfoText = "Search here....";
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				grid.Left = checked(grid.Parent.Size.Width - (grid.Left + grid.Width));
				grid.RightToLeft = RightToLeft.Yes;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private uiCtrlGridBar GridBarsetting(uiCtrlGridBar gbar)
	{
		checked
		{
			try
			{
				bool result = false;
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				try
				{
					bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if ((Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
				{
					gbar.btnEmail.Enabled = false;
					gbar.btnSaveLayout.Enabled = false;
				}
				DataRow[] array = default(DataRow[]);
				if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
				{
					array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Control Type] = 'DataDictionary' AND [Control Name] in('lblGridTtile', 'btnGridControlCSV', 'btnSaveLayout', 'btnApplyGridFormatting')");
				}
				DataRow dataRow;
				if (array != null && array.Length != 0)
				{
					DataRow[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						dataRow = array2[i];
						if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "lblGridTtile", TextCompare: false))
						{
							gbar.lblGridTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "btnSaveLayout", TextCompare: false))
						{
							ModUtlVariables.gObjToolTip.SetToolTip(gbar.btnSaveLayout, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "btnApplyGridFormatting", TextCompare: false))
						{
							ModUtlVariables.gObjToolTip.SetToolTip(gbar.btnApplyGridFormatting, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
						}
						else
						{
							ModUtlVariables.gObjToolTip.SetToolTip(gbar.btnCSV, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
						}
					}
				}
				gbar.txtGridTitle.Text = string.Format("Availability Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
				{
					gbar.Left = gbar.Parent.Size.Width - (gbar.Left + gbar.Width);
					gbar.RightToLeft = RightToLeft.Yes;
				}
				dataRow = null;
				array = null;
				if (mobjControlList["btnExport"] == null)
				{
					gbar.btnExport.Enabled = false;
					gbar.btnCSV.Enabled = false;
				}
				if (mobjControlList["btnPrint"] == null)
				{
					gbar.btnPrint.Enabled = false;
				}
				return gbar;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmAvailabiltyReport_KeyDown(object sender, KeyEventArgs e)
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet == null)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables["MyDataTable"];
			string text = string.Empty;
			foreach (DataRow row in dataTable.Rows)
			{
				text = ((Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + ",'" + row[0].ToString().Trim() + "'") : ("'" + row[0].ToString() + "'"));
			}
			DataTable productItemIds = getProductItemIds(text);
			grdPPStatus.DataSource = productItemIds;
			grdPPStatus.RetrieveStructure();
			grdPPStatus.RootTable.Columns[0].Visible = false;
			grdPPStatus.RecordNavigatorText = "";
			grdPPStatus.AllowColumnDrag = false;
			grdPPStatus.GroupByBoxVisible = false;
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
			Cursor = Cursors.Arrow;
		}
	}

	private DataTable getProductItemIds(string productCodes)
	{
		try
		{
			string text = "";
			text = " select P.Product_Item_id, D.Product_code as [Product Code] from tblDefProducts D   Inner Join tblProductItem P on D.Product_id = P.Product_id   where D.product_code in ( " + productCodes + " ) ";
			return new DALReports().GetDataTable(text.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnClearGrid_Click(object sender, EventArgs e)
	{
		try
		{
			grdPPStatus.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabAvailabiltyReport_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabAvailabiltyReport.SelectedIndex > 1)
			{
				CountinGrid();
				grpCountStock.Visible = true;
				grpCountSold.Visible = true;
			}
			else
			{
				grpCountStock.Visible = false;
				grpCountSold.Visible = false;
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

	private void CountinGrid()
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				foreach (Control control3 in TabAvailabiltyReport.TabPages[TabAvailabiltyReport.SelectedIndex].Controls)
				{
					foreach (Control control4 in control3.Controls)
					{
						if (Operators.CompareString(control4.GetType().ToString(), "Janus.Windows.GridEX.GridEX", TextCompare: false) != 0)
						{
							continue;
						}
						GridEX gridEX = (GridEX)control4;
						DataTable dataTable = (DataTable)gridEX.DataSource;
						foreach (DataRow row in dataTable.Rows)
						{
							if (Operators.CompareString(row[22].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								num++;
							}
							if (Operators.CompareString(row[23].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								num2++;
							}
							if (Operators.CompareString(row[25].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								num3++;
							}
							if (Operators.CompareString(row[26].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								num4++;
							}
						}
						txtTop80Stock.Text = Conversions.ToString(num);
						txtLower20Stock.Text = Conversions.ToString(num2);
						txtTop80Sold.Text = Conversions.ToString(num3);
						txtLower20Sold.Text = Conversions.ToString(num4);
						return;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void txtStockDaysLimit_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-'))
			{
				e.Handled = true;
			}
			if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
			{
				e.Handled = false;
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
