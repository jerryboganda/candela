using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmrptGMROI : Form, IGeneral
{
	private enum EnumGridDetail
	{
		PID,
		PName,
		PCode,
		CostPrice,
		RetailPrice,
		SalesQty,
		SalesValue,
		GrosMargin,
		Discounts,
		NetGrossMargin,
		GrossMarginPercentage,
		ShopStockQty,
		ShopStockValue,
		WarehouseStockQty,
		WarehouseStockValue,
		TotalStockQty,
		TotalStockValue,
		AgInvTemp,
		AvgInvAtCost,
		SalesToStockRatio,
		GMROIPercentage,
		GMROI,
		InvTurnOverRate,
		OpeningStockQty,
		OpeningStockValue,
		PurchaseQty,
		PuchaseValue,
		FirstDelivery,
		LastDelivery
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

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

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("chkStock")]
	private CheckBox _chkStock;

	[AccessedThroughProperty("chkSales")]
	private CheckBox _chkSales;

	[AccessedThroughProperty("chkPurchase")]
	private CheckBox _chkPurchase;

	[AccessedThroughProperty("chkQty")]
	private CheckBox _chkQty;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("txtInterval")]
	private TextBox _txtInterval;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("chkShowPurchase")]
	private CheckBox _chkShowPurchase;

	[AccessedThroughProperty("chkShowStock")]
	private CheckBox _chkShowStock;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private StringBuilder strSQL;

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

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupBox8_Enter;
			if (_GroupBox8 != null)
			{
				_GroupBox8.Enter -= value2;
			}
			_GroupBox8 = value;
			if (_GroupBox8 != null)
			{
				_GroupBox8.Enter += value2;
			}
		}
	}

	internal virtual CheckBox chkStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkStock != null)
			{
				_chkStock.CheckedChanged -= value2;
			}
			_chkStock = value;
			if (_chkStock != null)
			{
				_chkStock.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkSales != null)
			{
				_chkSales.CheckedChanged -= value2;
			}
			_chkSales = value;
			if (_chkSales != null)
			{
				_chkSales.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkPurchase != null)
			{
				_chkPurchase.CheckedChanged -= value2;
			}
			_chkPurchase = value;
			if (_chkPurchase != null)
			{
				_chkPurchase.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkQty != null)
			{
				_chkQty.CheckedChanged -= value2;
			}
			_chkQty = value;
			if (_chkQty != null)
			{
				_chkQty.CheckedChanged += value2;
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

	internal virtual TextBox txtInterval
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInterval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchFrom_KeyPress;
			if (_txtInterval != null)
			{
				_txtInterval.KeyPress -= value2;
			}
			_txtInterval = value;
			if (_txtInterval != null)
			{
				_txtInterval.KeyPress += value2;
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

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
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

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	internal virtual CheckBox chkShowPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkShowPurchase != null)
			{
				_chkShowPurchase.CheckedChanged -= value2;
			}
			_chkShowPurchase = value;
			if (_chkShowPurchase != null)
			{
				_chkShowPurchase.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkShowStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQty_CheckedChanged;
			if (_chkShowStock != null)
			{
				_chkShowStock.CheckedChanged -= value2;
			}
			_chkShowStock = value;
			if (_chkShowStock != null)
			{
				_chkShowStock.CheckedChanged += value2;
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

	public frmrptGMROI()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strShopIDs = "";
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
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShops = new Candela.uiListControl();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkStock = new System.Windows.Forms.CheckBox();
		this.chkPurchase = new System.Windows.Forms.CheckBox();
		this.txtInterval = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkShowPurchase = new System.Windows.Forms.CheckBox();
		this.chkShowStock = new System.Windows.Forms.CheckBox();
		this.chkSales = new System.Windows.Forms.CheckBox();
		this.chkQty = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(321, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 10;
		this.lblTitle.Text = "C-01 GMROI Report";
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
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 11;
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
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 456);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShops);
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = null;
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.OnlyActiveShops = false;
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = false;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = false;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShops.TabIndex = 14;
		this.lstShops.Visible = false;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 425);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 13;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.txtInterval);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 56);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkStock);
		this.GroupBox5.Controls.Add(this.chkPurchase);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(433, 10);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(233, 37);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 4;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Options To View";
		System.Windows.Forms.CheckBox checkBox3 = this.chkStock;
		location = new System.Drawing.Point(132, 15);
		checkBox3.Location = location;
		this.chkStock.Name = "chkStock";
		System.Windows.Forms.CheckBox checkBox4 = this.chkStock;
		size = new System.Drawing.Size(87, 18);
		checkBox4.Size = size;
		this.chkStock.TabIndex = 3;
		this.chkStock.Text = "Stock";
		this.chkStock.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPurchase;
		location = new System.Drawing.Point(15, 15);
		checkBox5.Location = location;
		this.chkPurchase.Name = "chkPurchase";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPurchase;
		size = new System.Drawing.Size(89, 18);
		checkBox6.Size = size;
		this.chkPurchase.TabIndex = 1;
		this.chkPurchase.Text = "Purchase";
		this.chkPurchase.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtInterval;
		location = new System.Drawing.Point(357, 20);
		textBox.Location = location;
		this.txtInterval.Name = "txtInterval";
		System.Windows.Forms.TextBox textBox2 = this.txtInterval;
		size = new System.Drawing.Size(55, 20);
		textBox2.Size = size;
		this.txtInterval.TabIndex = 2;
		this.txtInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(260, 24);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(91, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Avg. Cost Interval";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 7);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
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
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(5, 68);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(767, 427);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 2;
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
		size = new System.Drawing.Size(752, 402);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.GroupBox8);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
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
		size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.chkShowPurchase);
		this.GroupBox8.Controls.Add(this.chkShowStock);
		this.GroupBox8.Controls.Add(this.chkSales);
		this.GroupBox8.Controls.Add(this.chkQty);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(6, 13);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(330, 34);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Options To View";
		this.chkShowPurchase.Checked = true;
		this.chkShowPurchase.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkShowPurchase;
		location = new System.Drawing.Point(84, 13);
		checkBox7.Location = location;
		this.chkShowPurchase.Name = "chkShowPurchase";
		System.Windows.Forms.CheckBox checkBox8 = this.chkShowPurchase;
		size = new System.Drawing.Size(80, 18);
		checkBox8.Size = size;
		this.chkShowPurchase.TabIndex = 4;
		this.chkShowPurchase.Text = "Purchase";
		this.chkShowPurchase.UseVisualStyleBackColor = true;
		this.chkShowStock.Checked = true;
		this.chkShowStock.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.chkShowStock;
		location = new System.Drawing.Point(5, 13);
		checkBox9.Location = location;
		this.chkShowStock.Name = "chkShowStock";
		System.Windows.Forms.CheckBox checkBox10 = this.chkShowStock;
		size = new System.Drawing.Size(73, 18);
		checkBox10.Size = size;
		this.chkShowStock.TabIndex = 3;
		this.chkShowStock.Text = "Stock";
		this.chkShowStock.UseVisualStyleBackColor = true;
		this.chkSales.Checked = true;
		this.chkSales.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkSales;
		location = new System.Drawing.Point(259, 13);
		checkBox11.Location = location;
		this.chkSales.Name = "chkSales";
		System.Windows.Forms.CheckBox checkBox12 = this.chkSales;
		size = new System.Drawing.Size(67, 18);
		checkBox12.Size = size;
		this.chkSales.TabIndex = 2;
		this.chkSales.Text = "Sales";
		this.chkSales.UseVisualStyleBackColor = true;
		this.chkQty.Checked = true;
		this.chkQty.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkQty;
		location = new System.Drawing.Point(170, 13);
		checkBox13.Location = location;
		this.chkQty.Name = "chkQty";
		System.Windows.Forms.CheckBox checkBox14 = this.chkQty;
		size = new System.Drawing.Size(68, 18);
		checkBox14.Size = size;
		this.chkQty.TabIndex = 0;
		this.chkQty.Text = "Qty";
		this.chkQty.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(342, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(663, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		this.Panel1.TabIndex = 12;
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
		location = new System.Drawing.Point(780, 34);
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
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 13;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		System.Windows.Forms.CheckBox checkBox15 = this.CheckBox1;
		location = new System.Drawing.Point(114, 15);
		checkBox15.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox16 = this.CheckBox1;
		size = new System.Drawing.Size(67, 18);
		checkBox16.Size = size;
		this.CheckBox1.TabIndex = 2;
		this.CheckBox1.Text = "Sales";
		this.CheckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.CheckBox2;
		location = new System.Drawing.Point(15, 15);
		checkBox17.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox18 = this.CheckBox2;
		size = new System.Drawing.Size(86, 18);
		checkBox18.Size = size;
		this.CheckBox2.TabIndex = 0;
		this.CheckBox2.Text = "Qty";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmrptGMROI";
		this.Text = "C-01 GMROI Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.FrozenColumns = 5;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = Color.FromArgb(255, 255, 204);
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = Color.FromArgb(255, 255, 204);
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = Color.FromArgb(221, 255, 255);
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = Color.FromArgb(221, 255, 255);
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = Color.FromArgb(221, 255, 255);
				grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = Color.FromArgb(221, 255, 255);
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].CellStyle.BackColor = Color.FromArgb(223, 223, 255);
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[18].CellStyle.BackColor = Color.FromArgb(244, 221, 222);
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].CellStyle.BackColor = Color.FromArgb(244, 221, 222);
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].CellStyle.BackColor = Color.FromArgb(244, 221, 222);
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[20].CellStyle.BackColor = Color.FromArgb(244, 221, 222);
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].CellStyle.BackColor = Color.FromArgb(244, 221, 222);
				grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[23].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[27].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[28].CellStyle.BackColor = Color.FromArgb(255, 238, 221);
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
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
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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
			if (Operators.CompareString(txtInterval.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Enter interval (minimum 2)");
				txtInterval.Focus();
				return false;
			}
			if (Conversions.ToDouble(txtInterval.Text.Trim()) < 2.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Minimum interval should be 2");
				txtInterval.Focus();
				return false;
			}
			if (Conversion.Val(txtInterval.Text.Trim()) > (double)dtpToDate.Value.Subtract(dtpFromDate.Value).Days)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Minimum interval should be less than " + dtpToDate.Value.Subtract(dtpFromDate.Value).Days);
				txtInterval.Focus();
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

	private void ShowResult()
	{
		checked
		{
			frmDualProgressBar frmDualProgressBar2 = default(frmDualProgressBar);
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!IsValidate())
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				if ((chkProductGroup.Checked && chkProductGroup.Visible) ? true : false)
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
				Application.DoEvents();
				Thread.Sleep(2000);
				frmDualProgressBar2 = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic(Name, 2, "Getting Product Information");
				Application.DoEvents();
				frmDualProgressBar2.PBMain.Maximum = 6;
				if (!chkStock.Checked)
				{
					frmDualProgressBar2.PBMain.Maximum--;
				}
				if (!chkPurchase.Checked)
				{
					frmDualProgressBar2.PBMain.Maximum--;
				}
				frmDualProgressBar2.lblMain.Text = "Getting Product Information";
				frmDualProgressBar2.PB.Maximum = 3;
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" select tbldefproducts.product_id ,tbldefproducts.Item_Name as [Product Name] ,");
				stringBuilder.AppendLine(" tbldefproducts.Product_Code as [Product Code], max(Avg_Cost_Price) as [Cost Price],");
				stringBuilder.AppendLine(" max(isnull(Retail.product_price,0))as [Retail Price] from tblProductItem left outer join");
				stringBuilder.AppendLine(" (SELECT     product_price, tblDefProductPrice.product_item_id");
				stringBuilder.AppendLine(" FROM          tblDefProductPrice, ");
				stringBuilder.AppendLine(" (");
				stringBuilder.AppendLine(" select max(start_Date) maxi, product_item_id from tbldefProductPrice");
				stringBuilder.AppendLine(" WHERE (start_date >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' AND end_Date <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "') OR end_date IS NULL ");
				stringBuilder.AppendLine(" group by product_item_id");
				stringBuilder.AppendLine(" ) as P");
				stringBuilder.AppendLine(" WHERE (start_date >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' AND end_Date <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "') OR end_date IS NULL ");
				stringBuilder.AppendLine(" and p.Product_item_ID = tbldefproductprice.product_item_id and p.maxi = tbldefproductprice.start_Date) as Retail");
				stringBuilder.AppendLine(" on Retail.product_item_id = tblProductItem.product_item_id   inner join tbldefproducts on");
				stringBuilder.AppendLine(" tbldefproducts.product_id = tblproductItem.Product_id");
				stringBuilder.AppendLine(" where 1=1 ");
				stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", " "));
				stringBuilder.AppendLine(" group by tbldefproducts.product_id, tbldefproducts.Item_Name , tbldefproducts.Product_Code ");
				stringBuilder.AppendLine(" order by tbldefproducts.item_name");
				Application.DoEvents();
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				Application.DoEvents();
				frmDualProgressBar2.PBMain.Value++;
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
					Cursor = Cursors.Default;
					return;
				}
				UniqueConstraint constraint = new UniqueConstraint("Product_Id", dataTable.Columns["product_id"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				Application.DoEvents();
				dataTable.Columns.Add("Total Sales Qty", typeof(double));
				dataTable.Columns.Add("Total Sales Value", typeof(double));
				dataTable.Columns.Add("Gross Margin", typeof(double));
				dataTable.Columns.Add("Discounts", typeof(double));
				dataTable.Columns.Add("Net Gross Margin", typeof(double), "[Gross Margin] - Discounts");
				dataTable.Columns.Add("Gross Margin %", typeof(double), " iif([Total Sales Value] > 0 , [Net Gross Margin] / [Total Sales Value] * 100, 0 ) ");
				dataTable.Columns.Add("Shop Stock Qty", typeof(double));
				dataTable.Columns.Add("Shop Stock Value", typeof(double));
				dataTable.Columns.Add("Warehouse Stock Qty", typeof(double));
				dataTable.Columns.Add("Warehouse Stock Value", typeof(double));
				dataTable.Columns.Add("Total Stock Qty", typeof(double), "isnull([Shop Stock Qty],0) + isnull([Warehouse Stock Qty],0)");
				dataTable.Columns.Add("Total Stock Value", typeof(double), " isnull([Shop Stock Value],0) + isnull([Warehouse Stock Value],0)");
				dataTable.Columns.Add("AvgInvTemp", typeof(double));
				dataTable.Columns.Add("Avg Inv at Cost", typeof(double));
				dataTable.Columns.Add("Sales to Stock Ratio", typeof(double), "iif([Avg Inv at Cost] > 0, [Total Sales Value] / [Avg Inv at Cost],0)");
				dataTable.Columns.Add("GMROI", typeof(double), "iif([Avg Inv at Cost] > 0 ,  [Gross Margin] *  [Total Sales Value] / [Avg Inv at Cost], 0)");
				dataTable.Columns.Add("GMROI %", typeof(double), "iif([Avg Inv at Cost] > 0 ,[Gross Margin %] *  [Total Sales Value] / [Avg Inv at Cost], 0 )");
				dataTable.Columns.Add("Inv Turn Over Rate", typeof(double), "iif([Avg Inv at Cost] > 0 ,[Cost Price] *  [Total Sales Qty] / [Avg Inv at Cost],0)");
				dataTable.Columns.Add("Opening Stock Qty", typeof(double));
				dataTable.Columns.Add("Opening Stock Value", typeof(double));
				dataTable.Columns.Add("Purchase Qty", typeof(double));
				dataTable.Columns.Add("Purchase Value", typeof(double));
				dataTable.Columns.Add("First Delivery", typeof(DateTime));
				dataTable.Columns.Add("Last Delivery", typeof(DateTime));
				Application.DoEvents();
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.PB.Maximum = 3;
				frmDualProgressBar2.lblMain.Text = "Geting Sales Information";
				frmDualProgressBar2.lblStatus.Text = "Geting Sales Information";
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT     ISNULL(SUM(ISNULL(tblSalesLineItems.qty, 0)), 0) AS TotalQty, ISNULL(SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)), 0)  ");
				stringBuilder.AppendLine(" AS TotalValue, tblProductItem.Product_ID ");
				stringBuilder.AppendLine(" , sum((isnull(Unit_price,0) - isnull(avg_Cost,0)) * isnull(qty,0) ) as GrossMargin  ");
				stringBuilder.AppendLine(" ,ISNULL(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)), 0)  ");
				stringBuilder.AppendLine("                       + ISNULL(SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)), 0)  ");
				stringBuilder.AppendLine("   + ISNULL(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)), 0) - ISNULL(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)), 0) as Discounts ");
				stringBuilder.AppendLine(" FROM         tblSales INNER JOIN ");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ");
				stringBuilder.AppendLine(" WHERE     (CONVERT(datetime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "') ");
				stringBuilder.AppendLine(" GROUP BY tblProductItem.Product_ID ");
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				if (dataTable2.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PID", dataTable2.Columns["Product_ID"], isPrimaryKey: true);
					dataTable2.Constraints.Add(constraint2);
					Application.DoEvents();
					frmDualProgressBar2.Value = 0;
					frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count + 3;
					frmDualProgressBar2.lblStatus.Text = "Merging sales into main table";
					foreach (DataRow row in dataTable.Rows)
					{
						DataRow dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_ID"]));
						if (dataRow2 != null)
						{
							row["Total Sales Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["TotalQty"]);
							row["Total Sales Value"] = RuntimeHelpers.GetObjectValue(dataRow2["TotalValue"]);
							row["Gross Margin"] = RuntimeHelpers.GetObjectValue(dataRow2["GrossMargin"]);
							row["Discounts"] = RuntimeHelpers.GetObjectValue(dataRow2["Discounts"]);
						}
						Application.DoEvents();
						frmDualProgressBar2.PB.Value++;
					}
				}
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.PBMain.Value++;
				frmDualProgressBar2.lblStatus.Text = "";
				if (chkStock.Checked)
				{
					Application.DoEvents();
					frmDualProgressBar2.lblMain.Text = "Getting Stock";
					frmDualProgressBar2.lblStatus.Text = "Getting Stock for shops";
					frmDualProgressBar2.PB.Maximum = 3;
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("select shop_id  from tbldefshops");
					stringBuilder.AppendLine(" where(shop_group_id = 2)");
					stringBuilder.AppendLine(" order by shop_id");
					lstShops.ListItem.DataSource = null;
					lstShops.ListItem.DisplayMember = "shop_id";
					lstShops.ListItem.ValueMember = "shop_id";
					lstShops.ListItem.DataSource = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
					lstShops.SelectAll();
					lstShops.Visible = false;
					if (strShopIDs.Length > 0)
					{
						Application.DoEvents();
						frmDualProgressBar2.lblStatus.Text = "Executing Sp Stock for shops";
						Application.DoEvents();
						DataTable dataTable3 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
						Application.DoEvents();
						frmDualProgressBar2.PB.Value++;
						if (dataTable3.Rows.Count > 0)
						{
							UniqueConstraint constraint3 = new UniqueConstraint("PID", dataTable3.Columns["Product_id"], isPrimaryKey: true);
							dataTable3.Constraints.Add(constraint3);
							frmDualProgressBar2.PB.Value = 0;
							frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
							frmDualProgressBar2.lblStatus.Text = "Merging stock into main table";
							foreach (DataRow row2 in dataTable.Rows)
							{
								DataRow dataRow2 = dataTable3.Rows.Find(RuntimeHelpers.GetObjectValue(row2["Product_ID"]));
								if (dataRow2 != null)
								{
									row2["Shop Stock Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingQty"]);
									row2["Shop Stock Value"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingValue"]);
								}
								Application.DoEvents();
								frmDualProgressBar2.PB.Value++;
							}
						}
					}
					Application.DoEvents();
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.lblStatus.Text = "Getting Stock for warehouses";
					frmDualProgressBar2.PB.Maximum = 3;
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("select shop_id  from tbldefshops");
					stringBuilder.AppendLine(" where(shop_group_id = 1)");
					stringBuilder.AppendLine(" order by shop_id");
					lstShops.ListItem.DisplayMember = "shop_id";
					lstShops.ListItem.ValueMember = "shop_id";
					lstShops.ListItem.DataSource = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
					lstShops.SelectAll();
					lstShops.Visible = false;
					strShopIDs = lstShops.SelectedIDs;
					if (strShopIDs.Length > 0)
					{
						Application.DoEvents();
						frmDualProgressBar2.lblStatus.Text = "Executing Sp Stock for warehouses";
						Application.DoEvents();
						DataTable dataTable4 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
						Application.DoEvents();
						frmDualProgressBar2.PB.Value++;
						if (dataTable4.Rows.Count > 0)
						{
							UniqueConstraint constraint4 = new UniqueConstraint("PID", dataTable4.Columns["Product_id"], isPrimaryKey: true);
							dataTable4.Constraints.Add(constraint4);
							Application.DoEvents();
							frmDualProgressBar2.PB.Value = 0;
							frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
							frmDualProgressBar2.lblStatus.Text = "Merging stock into main table";
							foreach (DataRow row3 in dataTable.Rows)
							{
								DataRow dataRow2 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product_ID"]));
								if (dataRow2 != null)
								{
									row3["Warehouse Stock Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingQty"]);
									row3["Warehouse Stock Value"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingValue"]);
								}
								Application.DoEvents();
								frmDualProgressBar2.PB.Value++;
							}
						}
					}
					Application.DoEvents();
					frmDualProgressBar2.PBMain.Value++;
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.lblStatus.Text = string.Empty;
				}
				Application.DoEvents();
				frmDualProgressBar2.PBMain.Value++;
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.lblMain.Text = "Calculating GMROI";
				frmDualProgressBar2.PB.Maximum = 2;
				frmDualProgressBar2.PB.Value++;
				stringBuilder = new StringBuilder();
				double num = 0.0;
				lstShops.ConfigureControl();
				lstShops.Visible = false;
				lstShops.SelectAll();
				strShopIDs = lstShops.SelectedIDs;
				Application.DoEvents();
				frmDualProgressBar2.lblStatus.Text = "calculate inventory for first date";
				Application.DoEvents();
				DataTable dataTable5 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
				frmDualProgressBar2.PB.Value++;
				UniqueConstraint constraint5 = new UniqueConstraint("PID", dataTable5.Columns["Product_id"], isPrimaryKey: true);
				dataTable5.Constraints.Add(constraint5);
				Application.DoEvents();
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
				frmDualProgressBar2.lblStatus.Text = "merging inventory in the main table";
				foreach (DataRow row4 in dataTable.Rows)
				{
					DataRow dataRow2 = dataTable5.Rows.Find(RuntimeHelpers.GetObjectValue(row4["Product_ID"]));
					if (dataRow2 != null)
					{
						row4["AvgInvTemp"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingValue"]);
					}
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
				}
				Application.DoEvents();
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.lblStatus.Text = "calculating inventory for last date";
				frmDualProgressBar2.PB.Maximum = 2;
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				Application.DoEvents();
				dataTable5 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
				Application.DoEvents();
				frmDualProgressBar2.PB.Value++;
				constraint5 = new UniqueConstraint("PID", dataTable5.Columns["Product_id"], isPrimaryKey: true);
				dataTable5.Constraints.Add(constraint5);
				Application.DoEvents();
				frmDualProgressBar2.PB.Value = 0;
				frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
				frmDualProgressBar2.lblStatus.Text = "merging inventory in the main table";
				foreach (DataRow row5 in dataTable.Rows)
				{
					DataRow dataRow2 = dataTable5.Rows.Find(RuntimeHelpers.GetObjectValue(row5["Product_ID"]));
					if (dataRow2 != null)
					{
						row5["AvgInvTemp"] = Conversion.Val(row5["AvgInvTemp"].ToString()) + Conversion.Val(dataRow2["ClosingValue"].ToString());
					}
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
				}
				int num2 = dtpToDate.Value.Subtract(dtpFromDate.Value).Days - 2;
				num2 = (int)Math.Round(Math.Round((double)num2 / Conversion.Val(txtInterval.Text), MidpointRounding.ToEven));
				ProgressBar pBMain = frmDualProgressBar2.PBMain;
				pBMain.Maximum = (int)Math.Round((double)pBMain.Maximum + (Conversion.Val(txtInterval.Text) - 1.0));
				frmDualProgressBar2.PB.Value = 0;
				DateTime t = dtpFromDate.Value;
				int num3 = (int)Math.Round(Conversion.Val(txtInterval.Text) - 1.0);
				int num4 = 1;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					Application.DoEvents();
					frmDualProgressBar2.lblMain.Text = "Calculating inventory for " + Conversions.ToString(num4) + " of " + Conversions.ToString(Conversion.Val(txtInterval.Text) - 1.0) + " interval";
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
					frmDualProgressBar2.lblStatus.Text = "merging inventory in main table";
					t = t.AddDays(num2);
					if (DateTime.Compare(t, dtpToDate.Value) < 0)
					{
						dataTable5 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + t.Date.ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
						constraint5 = new UniqueConstraint("PID", dataTable5.Columns["Product_id"], isPrimaryKey: true);
						dataTable5.Constraints.Add(constraint5);
						foreach (DataRow row6 in dataTable.Rows)
						{
							DataRow dataRow2 = dataTable5.Rows.Find(RuntimeHelpers.GetObjectValue(row6["Product_ID"]));
							if (dataRow2 != null)
							{
								row6["AvgInvTemp"] = Conversion.Val(row6["AvgInvTemp"].ToString()) + Conversion.Val(dataRow2["ClosingValue"].ToString());
							}
							Application.DoEvents();
							frmDualProgressBar2.PB.Value++;
						}
					}
					Application.DoEvents();
					frmDualProgressBar2.PBMain.Value++;
					num4++;
				}
				dataTable.Columns["Avg Inv at Cost"].Expression = "[AvgInvTemp] / " + txtInterval.Text;
				frmDualProgressBar2.PB.Value = 0;
				if (chkPurchase.Checked)
				{
					Application.DoEvents();
					frmDualProgressBar2.lblMain.Text = "calculating purchase";
					frmDualProgressBar2.lblStatus.Text = "calculating opening stock";
					frmDualProgressBar2.PB.Maximum = 2;
					frmDualProgressBar2.PB.Value++;
					Application.DoEvents();
					DataTable dataTable6 = new DAL.DALReports().GetDataTable("exec SPStockForGMROI '" + dtpToDate.Value.Date.AddDays(-1.0).ToString("yyyy-MM-dd") + "', '" + lstShops.SelectedIDs + "' , " + Conversions.ToString(lstShops.ListItem.SelectedItems.Count) + ",'Product'");
					frmDualProgressBar2.PB.Value++;
					UniqueConstraint constraint6 = new UniqueConstraint("PID", dataTable6.Columns["Product_id"], isPrimaryKey: true);
					dataTable6.Constraints.Add(constraint6);
					Application.DoEvents();
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
					frmDualProgressBar2.lblStatus.Text = "merging stock in main table";
					foreach (DataRow row7 in dataTable.Rows)
					{
						DataRow dataRow2 = dataTable6.Rows.Find(RuntimeHelpers.GetObjectValue(row7["Product_ID"]));
						if (dataRow2 != null)
						{
							row7["Opening Stock Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingQty"]);
							row7["Opening Stock Value"] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingValue"]);
						}
						Application.DoEvents();
						frmDualProgressBar2.PB.Value++;
					}
					Application.DoEvents();
					frmDualProgressBar2.lblStatus.Text = "calculating purchase qty";
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = 2;
					Application.DoEvents();
					frmDualProgressBar2.PB.Value++;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" SELECT     Product_ID, SUM(transfer_quantity) AS Production, sum(transfer_quantity * isnull(product_unit_price,0)) ProductionValue");
					stringBuilder.AppendLine(" FROM tblProductionInventory ");
					stringBuilder.AppendLine(" inner Join ");
					stringBuilder.AppendLine(" tblproductitem PIt on pit.product_item_id= tblProductionInventory.product_item_id  ");
					stringBuilder.AppendLine(" inner join tblsupplierinvoice SI on SI.batch_no = tblProductionInventory.Batch_no and ");
					stringBuilder.AppendLine(" SI.Shop_ID = tblProductionInventory.Shop_ID ");
					stringBuilder.AppendLine(" WHERE   tblProductionInventory.Batch_Type = 'Purchase' ");
					stringBuilder.AppendLine(" and   convert(datetime, convert(varchar, left(invoice_date,11), 102),102) BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
					stringBuilder.AppendLine(" GROUP BY Product_ID ");
					DataTable dataTable7 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					frmDualProgressBar2.PB.Value++;
					if (dataTable7.Rows.Count > 0)
					{
						UniqueConstraint constraint7 = new UniqueConstraint("PID", dataTable7.Columns["Product_ID"], isPrimaryKey: true);
						dataTable7.Constraints.Add(constraint7);
						frmDualProgressBar2.PB.Value = 0;
						frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
						frmDualProgressBar2.lblStatus.Text = "merging purchase in main table";
						foreach (DataRow row8 in dataTable.Rows)
						{
							DataRow dataRow2 = dataTable7.Rows.Find(RuntimeHelpers.GetObjectValue(row8["Product_id"]));
							if (dataRow2 != null)
							{
								row8["Purchase Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["Production"]);
								row8["Purchase Value"] = RuntimeHelpers.GetObjectValue(dataRow2["ProductionValue"]);
							}
							frmDualProgressBar2.PB.Value++;
						}
					}
					frmDualProgressBar2.lblStatus.Text = "calculating purchase return qty";
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = 2;
					frmDualProgressBar2.PB.Value++;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" SELECT     Product_ID, SUM(transfer_quantity) AS Production, sum(transfer_quantity * isnull(product_unit_price,0)) ProductionValue");
					stringBuilder.AppendLine(" FROM tblProductionInventory ");
					stringBuilder.AppendLine(" inner Join ");
					stringBuilder.AppendLine(" tblproductitem PIt on pit.product_item_id= tblProductionInventory.product_item_id  ");
					stringBuilder.AppendLine(" inner join tblsuppPurchaseReturn SI on SI.Return_batchno = tblProductionInventory.Batch_no and ");
					stringBuilder.AppendLine(" SI.Shop_ID = tblProductionInventory.Shop_ID ");
					stringBuilder.AppendLine(" WHERE   tblProductionInventory.Batch_Type = 'Return' ");
					stringBuilder.AppendLine(" and   convert(datetime, convert(varchar, left(return_date,11), 102),102) BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
					stringBuilder.AppendLine(" GROUP BY Product_ID ");
					DataTable dataTable8 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					frmDualProgressBar2.PB.Value++;
					if (dataTable8.Rows.Count > 0)
					{
						UniqueConstraint constraint8 = new UniqueConstraint("PID", dataTable8.Columns["Product_ID"], isPrimaryKey: true);
						dataTable8.Constraints.Add(constraint8);
						frmDualProgressBar2.PB.Value = 0;
						frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
						frmDualProgressBar2.lblStatus.Text = "subtract and merge purchase return  in main table";
						foreach (DataRow row9 in dataTable.Rows)
						{
							DataRow dataRow2 = dataTable8.Rows.Find(RuntimeHelpers.GetObjectValue(row9["Product_id"]));
							if (dataRow2 != null)
							{
								row9["Purchase Qty"] = Operators.SubtractObject(Conversion.Val(row9["Purchase Qty"].ToString()), dataRow2["Production"]);
								row9["Purchase Value"] = Operators.SubtractObject(Conversion.Val(row9["Purchase Value"].ToString()), dataRow2["ProductionValue"]);
							}
							frmDualProgressBar2.PB.Value++;
						}
					}
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = 2;
					frmDualProgressBar2.lblStatus.Text = "calculating first and last delivery dates of products";
					frmDualProgressBar2.PB.Value++;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" SELECT     Product_ID, min(invoice_date) First , max(invoice_date) Last ");
					stringBuilder.AppendLine(" FROM tblProductionInventory ");
					stringBuilder.AppendLine(" inner Join ");
					stringBuilder.AppendLine(" tblproductitem PIt on pit.product_item_id= tblProductionInventory.product_item_id  ");
					stringBuilder.AppendLine(" inner join tblsupplierinvoice SI on SI.batch_no = tblProductionInventory.Batch_no and ");
					stringBuilder.AppendLine(" SI.Shop_ID = tblProductionInventory.Shop_ID ");
					stringBuilder.AppendLine(" WHERE   tblProductionInventory.Batch_Type = 'Purchase' ");
					stringBuilder.AppendLine(" and   convert(datetime, convert(varchar, left(invoice_date,11), 102),102) BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
					stringBuilder.AppendLine(" GROUP BY Product_ID ");
					DataTable dataTable9 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					frmDualProgressBar2.PB.Value++;
					frmDualProgressBar2.PB.Value = 0;
					frmDualProgressBar2.PB.Maximum = dataTable.Rows.Count;
					frmDualProgressBar2.lblStatus.Text = "merging delivery dates in main table";
					if (dataTable9.Rows.Count > 0)
					{
						UniqueConstraint constraint9 = new UniqueConstraint("PID", dataTable9.Columns["Product_ID"], isPrimaryKey: true);
						dataTable9.Constraints.Add(constraint9);
						foreach (DataRow row10 in dataTable.Rows)
						{
							DataRow dataRow2 = dataTable9.Rows.Find(RuntimeHelpers.GetObjectValue(row10["Product_id"]));
							if (dataRow2 != null)
							{
								row10["First Delivery"] = RuntimeHelpers.GetObjectValue(dataRow2["First"]);
								row10["Last Delivery"] = RuntimeHelpers.GetObjectValue(dataRow2["Last"]);
							}
							frmDualProgressBar2.PB.Value++;
						}
					}
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductBasedAttribute(dataTable, "Product_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (chkStock.Checked)
				{
					chkShowStock.Checked = true;
					chkShowStock.Enabled = true;
				}
				else
				{
					chkShowStock.Checked = false;
					chkShowStock.Enabled = false;
				}
				if (chkPurchase.Checked)
				{
					chkShowPurchase.Checked = true;
					chkShowPurchase.Enabled = true;
				}
				else
				{
					chkShowPurchase.Checked = false;
					chkShowPurchase.Enabled = false;
				}
				chkQty_CheckedChanged(chkSales, null);
				chkQty_CheckedChanged(chkQty, null);
				chkQty_CheckedChanged(chkShowPurchase, null);
				chkQty_CheckedChanged(chkShowStock, null);
				TextBox txtGridTitle = UiCtrlGridBar1.txtGridTitle;
				object instance = dtpFromDate.Value.Date;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array2 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				object left = Operators.ConcatenateObject(Operators.ConcatenateObject("GMROI Report From ", right), " To ");
				object instance2 = dtpToDate.Value.Date;
				object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array4 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array3, null, null, array4);
				if (array4[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(left, right2));
				TabShopSalesReport.SelectedTab = TabPgResult;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
				frmDualProgressBar2?.Dispose();
			}
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				txtInterval.Text = Conversions.ToString(2);
				chkPurchase.Checked = true;
				chkQty.Checked = true;
				chkSales.Checked = true;
				chkStock.Checked = true;
			}
			else
			{
				txtInterval.Text = Conversions.ToString(tbl.Rows.Find(txtInterval.Name)["Key_Values"]);
				chkPurchase.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkPurchase.Name)["Key_Values"]);
				chkQty.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkQty.Name)["Key_Values"]);
				chkSales.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSales.Name)["Key_Values"]);
				chkStock.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkStock.Name)["Key_Values"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkQty_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable == null)
			{
				return;
			}
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkSales.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[6].Visible = chkSales.Checked;
				if ((chkSales.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkQty.Name, TextCompare: false) == 0)
			{
				if ((chkStock.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[11].Visible = true;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[15].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[11].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[15].Visible = false;
				}
				if ((chkPurchase.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[25].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[25].Visible = false;
				}
				if ((chkSales.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkShowStock.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[12].Visible = chkShowStock.Checked;
				grdAllRecords.RootTable.Columns[14].Visible = chkShowStock.Checked;
				grdAllRecords.RootTable.Columns[16].Visible = chkShowStock.Checked;
				if ((chkShowStock.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[11].Visible = true;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[15].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[11].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[15].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkShowPurchase.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[24].Visible = chkShowPurchase.Checked;
				grdAllRecords.RootTable.Columns[26].Visible = chkShowPurchase.Checked;
				grdAllRecords.RootTable.Columns[27].Visible = chkShowPurchase.Checked;
				grdAllRecords.RootTable.Columns[28].Visible = chkShowPurchase.Checked;
				if ((chkShowPurchase.Checked && chkQty.Checked) ? true : false)
				{
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[25].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[25].Visible = false;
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

	private void GroupBox8_Enter(object sender, EventArgs e)
	{
	}
}
