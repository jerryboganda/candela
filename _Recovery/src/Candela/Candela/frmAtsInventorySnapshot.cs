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
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAtsInventorySnapshot : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Rate,
		Amount,
		colLineItem,
		colGender,
		colLifeType,
		colCalenderSeason,
		colCategoryNew,
		colSubCategoryNew,
		colValueAdditon,
		colPackagingCode,
		colAgeGroup,
		colProductGroup,
		colAcquireType,
		colManufactureType,
		colPurchaseType,
		colCostType,
		colCostRate,
		colSecondaryCost,
		colCostValue,
		SaleTax,
		SaleTaxValue,
		CostValueInclTax,
		LocationID,
		AllocatedQty,
		BalanceQty,
		SecondaryCostAmuount,
		LifeType,
		Location
	}

	private enum EnumGridSummary
	{
		ProductCode,
		ProductName,
		Quantity,
		RetailRate,
		RetailAmount,
		CostRate,
		CostAmount,
		LocationID,
		AllocatedQty,
		BalanceQty,
		SecondaryCost,
		SecondaryCostAmount,
		LifeType,
		Location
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

	[AccessedThroughProperty("TabPgSummary")]
	private TabControl _TabPgSummary;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grdSummary")]
	private GridEX _grdSummary;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("optCostPrice")]
	private RadioButton _optCostPrice;

	[AccessedThroughProperty("optRetailPrice")]
	private RadioButton _optRetailPrice;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("chkCostInclTax")]
	private CheckBox _chkCostInclTax;

	[AccessedThroughProperty("btnApplyVendorCost")]
	private Button _btnApplyVendorCost;

	[AccessedThroughProperty("lblVendorCost")]
	private Label _lblVendorCost;

	[AccessedThroughProperty("chkShopBasePrice")]
	private CheckBox _chkShopBasePrice;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private DataTable Dt;

	private bool AllowCostPrice;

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

	internal virtual TabControl TabPgSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSummary = value;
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
			_lstShopInfo = value;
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
			RowLoadEventHandler value2 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow += value2;
			}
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= value2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += value2;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual GridEX grdSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSummary = value;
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

	internal virtual RadioButton optCostPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCostPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCostPrice_CheckedChanged;
			if (_optCostPrice != null)
			{
				_optCostPrice.CheckedChanged -= value2;
			}
			_optCostPrice = value;
			if (_optCostPrice != null)
			{
				_optCostPrice.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRetailPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetailPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optRetailPrice_CheckedChanged;
			if (_optRetailPrice != null)
			{
				_optRetailPrice.CheckedChanged -= value2;
			}
			_optRetailPrice = value;
			if (_optRetailPrice != null)
			{
				_optRetailPrice.CheckedChanged += value2;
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

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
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
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged -= value2;
			}
			_CheckBox1 = value;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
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

	internal virtual CheckBox chkCostInclTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCostInclTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkCostInclTax != null)
			{
				_chkCostInclTax.CheckedChanged -= value2;
			}
			_chkCostInclTax = value;
			if (_chkCostInclTax != null)
			{
				_chkCostInclTax.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnApplyVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApplyVendorCost_Click;
			if (_btnApplyVendorCost != null)
			{
				_btnApplyVendorCost.Click -= value2;
			}
			_btnApplyVendorCost = value;
			if (_btnApplyVendorCost != null)
			{
				_btnApplyVendorCost.Click += value2;
			}
		}
	}

	internal virtual Label lblVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVendorCost = value;
		}
	}

	internal virtual CheckBox chkShopBasePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopBasePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShopBasePrice = value;
		}
	}

	public frmAtsInventorySnapshot()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.FormClosing += frmAtsInventorySnapshot_FormClosing;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		Dt = new DataTable("DTable");
		AllowCostPrice = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmAtsInventorySnapshot));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnprint = new System.Windows.Forms.Button();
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
		this.TabPgSummary = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkShopBasePrice = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblVendorCost = new System.Windows.Forms.Label();
		this.btnApplyVendorCost = new System.Windows.Forms.Button();
		this.chkCostInclTax = new System.Windows.Forms.CheckBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdSummary = new Janus.Windows.GridEX.GridEX();
		this.optCostPrice = new System.Windows.Forms.RadioButton();
		this.optRetailPrice = new System.Windows.Forms.RadioButton();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel1.SuspendLayout();
		this.TabPgSummary.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSummary).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.btnprint);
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
		this.btnprint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button = this.btnprint;
		location = new System.Drawing.Point(911, 0);
		button.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button2 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnprint.TabIndex = 10;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.TabPgSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPgSummary.Controls.Add(this.TabPgCriteria);
		this.TabPgSummary.Controls.Add(this.TabPgResult);
		this.TabPgSummary.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabPgSummary = this.TabPgSummary;
		location = new System.Drawing.Point(0, 35);
		tabPgSummary.Location = location;
		System.Windows.Forms.TabControl tabPgSummary2 = this.TabPgSummary;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSummary2.Margin = margin;
		this.TabPgSummary.Name = "TabPgSummary";
		System.Windows.Forms.TabControl tabPgSummary3 = this.TabPgSummary;
		location = new System.Drawing.Point(0, 0);
		tabPgSummary3.Padding = location;
		this.TabPgSummary.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPgSummary4 = this.TabPgSummary;
		size = new System.Drawing.Size(1028, 518);
		tabPgSummary4.Size = size;
		this.TabPgSummary.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.chkProductGroup);
		this.TabPgCriteria.Controls.Add(this.RadioButton2);
		this.TabPgCriteria.Controls.Add(this.RadioButton1);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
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
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.chkProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(659, 463);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 18;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.RadioButton2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.RadioButton2;
		location = new System.Drawing.Point(669, 462);
		radioButton.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton2;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.RadioButton2.TabIndex = 6;
		this.RadioButton2.Text = "New";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.RadioButton2.Visible = false;
		this.RadioButton1.AutoSize = true;
		this.RadioButton1.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton1;
		location = new System.Drawing.Point(722, 462);
		radioButton3.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton1;
		size = new System.Drawing.Size(41, 17);
		radioButton4.Size = size;
		this.RadioButton1.TabIndex = 6;
		this.RadioButton1.TabStop = true;
		this.RadioButton1.Text = "Old";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.RadioButton1.Visible = false;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 451);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(237, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 447);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(2, 22);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 411);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox1.Controls.Add(this.chkShopBasePrice);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(767, 447);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkShopBasePrice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShopBasePrice;
		location = new System.Drawing.Point(617, 25);
		checkBox3.Location = location;
		this.chkShopBasePrice.Name = "chkShopBasePrice";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShopBasePrice;
		size = new System.Drawing.Size(111, 17);
		checkBox4.Size = size;
		this.chkShopBasePrice.TabIndex = 2;
		this.chkShopBasePrice.Text = "Shop Based Price";
		this.chkShopBasePrice.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(462, 8);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(142, 43);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Snapshot Date";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(6, 16);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(130, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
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
		size = new System.Drawing.Size(1020, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.lblVendorCost);
		this.GroupBox2.Controls.Add(this.btnApplyVendorCost);
		this.GroupBox2.Controls.Add(this.chkCostInclTax);
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.CheckBox1);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 486);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.lblVendorCost.AutoSize = true;
		this.lblVendorCost.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
		System.Windows.Forms.Label label = this.lblVendorCost;
		location = new System.Drawing.Point(397, 42);
		label.Location = location;
		this.lblVendorCost.Name = "lblVendorCost";
		System.Windows.Forms.Label label2 = this.lblVendorCost;
		size = new System.Drawing.Size(112, 13);
		label2.Size = size;
		this.lblVendorCost.TabIndex = 9;
		this.lblVendorCost.Text = "Vendor Cost is applied";
		this.lblVendorCost.Visible = false;
		System.Windows.Forms.Button button25 = this.btnApplyVendorCost;
		location = new System.Drawing.Point(267, 39);
		button25.Location = location;
		this.btnApplyVendorCost.Name = "btnApplyVendorCost";
		System.Windows.Forms.Button button26 = this.btnApplyVendorCost;
		size = new System.Drawing.Size(123, 24);
		button26.Size = size;
		this.btnApplyVendorCost.TabIndex = 8;
		this.btnApplyVendorCost.Text = "Apply Vendor Cost";
		this.btnApplyVendorCost.UseVisualStyleBackColor = true;
		this.btnApplyVendorCost.Visible = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCostInclTax;
		location = new System.Drawing.Point(167, 42);
		checkBox5.Location = location;
		this.chkCostInclTax.Name = "chkCostInclTax";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCostInclTax;
		size = new System.Drawing.Size(106, 20);
		checkBox6.Size = size;
		this.chkCostInclTax.TabIndex = 7;
		this.chkCostInclTax.Text = "Cost Incl Tax";
		this.chkCostInclTax.UseVisualStyleBackColor = true;
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button27 = this.Button1;
		location = new System.Drawing.Point(870, 10);
		button27.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button28 = this.Button1;
		size = new System.Drawing.Size(134, 39);
		button28.Size = size;
		this.Button1.TabIndex = 6;
		this.Button1.Text = "Summary Report >>>";
		this.Button1.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 68);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 414);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox1;
		location = new System.Drawing.Point(113, 42);
		checkBox7.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox1;
		size = new System.Drawing.Size(60, 20);
		checkBox8.Size = size;
		this.CheckBox1.TabIndex = 2;
		this.CheckBox1.Text = "Cost";
		this.CheckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductDetail;
		location = new System.Drawing.Point(7, 44);
		checkBox9.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductDetail;
		size = new System.Drawing.Size(100, 18);
		checkBox10.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(688, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.ComboBox1);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(700, 9);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(163, 40);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Data Filtering";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 17);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label1.TabIndex = 5;
		this.Label1.Text = "&View";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.Enabled = false;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[5] { "Complete Data", "Delete Empty Rows", "Show Empty Rows", "Show + ve Qty", "Show -  ve Qty" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(38, 14);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(120, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 4;
		this.TabPage1.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 492);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "Summary Report";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox4.Controls.Add(this.optCostPrice);
		this.GroupBox4.Controls.Add(this.optRetailPrice);
		this.GroupBox4.Controls.Add(this.grdSummary);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(5, 3);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(1011, 486);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSummary;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(789, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdSummary.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout2.LayoutString = resources.GetString("grdSummary_DesignTimeLayout.LayoutString");
		this.grdSummary.DesignTimeLayout = gridEXLayout2;
		this.grdSummary.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSummary.EmptyRows = true;
		this.grdSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSummary.GroupByBoxVisible = false;
		this.grdSummary.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSummary;
		location = new System.Drawing.Point(6, 53);
		gridEX3.Location = location;
		this.grdSummary.Name = "grdSummary";
		this.grdSummary.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSummary;
		size = new System.Drawing.Size(999, 427);
		gridEX4.Size = size;
		this.grdSummary.TabIndex = 3;
		this.grdSummary.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSummary.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.optCostPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.optCostPrice.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optCostPrice;
		location = new System.Drawing.Point(897, 25);
		radioButton5.Location = location;
		this.optCostPrice.Name = "optCostPrice";
		System.Windows.Forms.RadioButton radioButton6 = this.optCostPrice;
		size = new System.Drawing.Size(73, 17);
		radioButton6.Size = size;
		this.optCostPrice.TabIndex = 4;
		this.optCostPrice.TabStop = true;
		this.optCostPrice.Text = "Cost Price";
		this.optCostPrice.UseVisualStyleBackColor = true;
		this.optRetailPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.optRetailPrice.AutoSize = true;
		this.optRetailPrice.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optRetailPrice;
		location = new System.Drawing.Point(801, 25);
		radioButton7.Location = location;
		this.optRetailPrice.Name = "optRetailPrice";
		System.Windows.Forms.RadioButton radioButton8 = this.optRetailPrice;
		size = new System.Drawing.Size(79, 17);
		radioButton8.Size = size;
		this.optRetailPrice.TabIndex = 4;
		this.optRetailPrice.TabStop = true;
		this.optRetailPrice.Text = "Retail Price";
		this.optRetailPrice.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(3, 5);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(305, 24);
		label6.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "D-26 Inventory Snapshot Report";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 0);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 33);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(782, 36);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
		uiCtrlReportTemplate3.Padding = margin;
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate4 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(238, 22);
		uiCtrlReportTemplate4.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 0;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPgSummary);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAtsInventorySnapshot";
		this.Text = "D-26 Inventory Snapshot Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgSummary.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSummary).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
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
		DataView dataView = (DataView)grdAllRecords.DataSource;
		DataTable dataTable = dataView.ToTable();
		dataTable.Columns["calculatedqty"].ColumnName = "temp";
		dataTable.Columns["closingstock"].ColumnName = "calculatedqty";
		dataTable.Columns["temp"].ColumnName = "closingstock";
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Stock Reports\\CurrentInventoryReport.rdlc");
		global::Utility.Utility.gReportDataTable = dataTable;
		hashtable.Add("DataTable", global::Utility.Utility.gReportDataTable);
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "", TextCompare: false) == 0)
		{
			hashtable.Add("strCompanyName", " ");
		}
		else
		{
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		}
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "", TextCompare: false) == 0)
		{
			hashtable.Add("StrCompanyAddress", " ");
		}
		else
		{
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		}
		hashtable.Add("FromDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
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
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.Print = false;
		reportViewerFor.paramlist = hashtable;
		reportViewerFor.InvoiceType = "CurrentInventoryReport";
		reportViewerFor.ShowDialog();
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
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
				if (Operators.CompareString(Condition.ToString(), "", TextCompare: false) == 0)
				{
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
					grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
					grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
					grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
					grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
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
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[11].Visible = false;
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[14].Visible = false;
					grdAllRecords.RootTable.Columns[15].Visible = false;
					grdAllRecords.RootTable.Columns[16].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					grdAllRecords.RootTable.Columns[19].Visible = false;
					grdAllRecords.RootTable.Columns[20].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = false;
					string text = new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowUOMonD26").ToString();
					object obj = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
					if ((Operators.CompareString(text.ToUpper(), "TRUE", TextCompare: false) == 0 && Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Production_Module"), "f").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null, null), null, "Position", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null, null), null, "Visible", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						grdAllRecords.RootTable.Columns["Location"].Visible = true;
					}
					else
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null, null), null, "Visible", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
						grdAllRecords.RootTable.Columns["Location"].Visible = false;
					}
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[21].Visible = false;
						grdAllRecords.RootTable.Columns[23].Visible = false;
						grdAllRecords.RootTable.Columns[26].Visible = false;
						grdAllRecords.RootTable.Columns[25].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[21].Visible = CheckBox1.Checked;
						grdAllRecords.RootTable.Columns[23].Visible = CheckBox1.Checked;
						grdAllRecords.RootTable.Columns[26].Visible = chkCostInclTax.Checked;
						grdAllRecords.RootTable.Columns[25].Visible = chkCostInclTax.Checked;
					}
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost & ModUtlVariables.gObjUserInfo.IsCostUser & CheckBox1.Checked)
					{
						grdAllRecords.RootTable.Columns[22].Caption = "Secondary Cost";
						grdAllRecords.RootTable.Columns[22].Visible = true;
						grdAllRecords.RootTable.Columns[22].Position = grdAllRecords.RootTable.Columns[25].Position - 2;
						grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[32].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[32].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[32].Position = grdAllRecords.RootTable.Columns[25].Position - 1;
						grdAllRecords.RootTable.Columns[32].Visible = true;
						grdAllRecords.RootTable.Columns[32].Caption = "Sec. Cost Amt";
					}
					else
					{
						grdAllRecords.RootTable.Columns[22].Visible = false;
						grdAllRecords.RootTable.Columns[32].Visible = false;
					}
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns["LocationID"].Visible = false;
						grdAllRecords.RootTable.Columns["AllocatedQty"].Visible = true;
						grdAllRecords.RootTable.Columns["BalanceQty"].Visible = true;
						grdAllRecords.RootTable.Columns["AllocatedQty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns["AllocatedQty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns["AllocatedQty"].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns["BalanceQty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns["BalanceQty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns["BalanceQty"].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns["AllocatedQty"].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns["BalanceQty"].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns["LocationID"].Position = grdAllRecords.RootTable.Columns[3].Position + 1;
						grdAllRecords.RootTable.Columns["AllocatedQty"].Position = grdAllRecords.RootTable.Columns[4].Position + 1;
						grdAllRecords.RootTable.Columns["BalanceQty"].Position = grdAllRecords.RootTable.Columns["AllocatedQty"].Position + 1;
					}
				}
				else
				{
					grdSummary.RootTable.Columns[1].Caption = "Product Name";
					grdSummary.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSummary.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSummary.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSummary.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
					grdSummary.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
					grdSummary.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
					grdSummary.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
					grdSummary.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
					grdSummary.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdSummary.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
					grdSummary.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdSummary.RootTable.Columns[5].Visible = false;
					grdSummary.RootTable.Columns[3].Visible = false;
					optRetailPrice_CheckedChanged(this, null);
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdSummary.RootTable.Columns[6].Visible = false;
						grdSummary.RootTable.Columns[5].Visible = false;
					}
					else
					{
						grdSummary.RootTable.Columns[6].Visible = true;
						grdSummary.RootTable.Columns[5].Visible = true;
					}
					string text2 = new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowUOMonD26").ToString();
					object obj2 = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
					if ((Operators.CompareString(text2.ToUpper(), "TRUE", TextCompare: false) == 0 && Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Production_Module"), "f").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdSummary.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj2) }, null, null, null), null, "Position", new object[1] { 2 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdSummary.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj2) }, null, null, null), null, "Visible", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						grdSummary.RootTable.Columns["Location"].Visible = true;
					}
					else
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdSummary.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj2) }, null, null, null), null, "Visible", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
						grdSummary.RootTable.Columns["Location"].Visible = false;
					}
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdSummary.RootTable.Columns[7].Visible = false;
						grdSummary.RootTable.Columns[9].Visible = true;
						grdSummary.RootTable.Columns[8].Visible = true;
						grdSummary.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
						grdSummary.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
						grdSummary.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdSummary.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdSummary.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
						grdSummary.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdSummary.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdSummary.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
						grdSummary.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
						grdSummary.RootTable.Columns[7].Position = 2;
						grdSummary.RootTable.Columns[8].Position = grdSummary.RootTable.Columns[2].Position + 1;
						grdSummary.RootTable.Columns[9].Position = grdSummary.RootTable.Columns[8].Position + 1;
					}
					int index = 10;
					int index2 = 11;
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						index = 7;
						index2 = 8;
					}
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost & ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdSummary.RootTable.Columns[index].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdSummary.RootTable.Columns[index].Visible = optCostPrice.Checked;
						grdSummary.RootTable.Columns[index2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdSummary.RootTable.Columns[index2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdSummary.RootTable.Columns[index2].AggregateFunction = AggregateFunction.Sum;
						grdSummary.RootTable.Columns[index2].Visible = optCostPrice.Checked;
						grdSummary.RootTable.Columns[index2].Caption = "Sec. Cost Amt";
						grdSummary.RootTable.Columns[index2].TextAlignment = TextAlignment.Far;
						grdSummary.RootTable.Columns[index].TextAlignment = TextAlignment.Far;
					}
					else
					{
						grdSummary.RootTable.Columns[index2].Visible = false;
						grdSummary.RootTable.Columns[index].Visible = false;
					}
					grdSummary.RootTable.Columns[1].Width = 320;
					grdAllRecords.RootTable.Columns[1].Width = 320;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				btnApplyVendorCost.Visible = true;
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Operators.CompareString(left, "3", TextCompare: false) == 0)
			{
				chkShopBasePrice.Visible = true;
				return;
			}
			chkShopBasePrice.Checked = false;
			chkShopBasePrice.Visible = false;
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
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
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

	private void ShowResult(bool GetData = true)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (GetData)
			{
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
				string text = "N";
				try
				{
					text = ((!chkShopBasePrice.Checked) ? "N" : "Y");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text = "N";
					ProjectData.ClearProjectError();
				}
				ComboBox1.Enabled = true;
				Dt = null;
				Dt = new AtsInventorySnapshotDal().GetRecords(Conversions.ToDate(Conversions.ToString(dtpFromDate.Value.Date) + " 11:59:59 PM"), Conversions.ToInteger(lstShopInfo.ListItem.SelectedValue), ctrlProductSelection.WhereString.ToString(), Conversions.ToString(Interaction.IIf(RadioButton2.Checked, "New", "Old")), ApplyFormat: false, text);
				Application.DoEvents();
			}
			StringBuilder stringBuilder = new StringBuilder();
			Application.DoEvents();
			if (ComboBox1.SelectedIndex == 0)
			{
				stringBuilder.AppendLine(" ");
			}
			else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Delete Empty Rows", TextCompare: false))
			{
				stringBuilder.AppendLine(" [ClosingStock] <> 0 ");
			}
			else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Show Empty Rows", TextCompare: false))
			{
				stringBuilder.AppendLine(" [ClosingStock] = 0 ");
			}
			else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Show + ve Qty", TextCompare: false))
			{
				stringBuilder.AppendLine(" [ClosingStock] > 0 ");
			}
			else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Show -  ve Qty", TextCompare: false))
			{
				stringBuilder.AppendLine(" [ClosingStock] < 0 ");
			}
			Application.DoEvents();
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				Application.DoEvents();
				Dt = ModUtlGlobalFunctions.MergeProductAttribute(Dt, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			Application.DoEvents();
			DataColumn dataColumn = new DataColumn("CostValueInclTax", typeof(double));
			DataColumn dataColumn2 = new DataColumn("SaleTaxValue", typeof(double));
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
			{
				dataColumn2.Expression = "isnull(number_of_pieces,0) + (isnull(number_of_pieces,0) * isnull(sale_tax,1) / 100)";
			}
			else
			{
				dataColumn2.Expression = "isnull(costrate,0) + (isnull(costrate,0) * isnull(sale_tax,1) / 100)";
			}
			DataColumn dataColumn3 = new DataColumn("SecondaryCostAmount", typeof(double));
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
			{
				dataColumn3.Expression = "isnull(number_of_pieces,0) * isnull(ClosingStock,0)";
			}
			else
			{
				dataColumn3.Expression = "0";
			}
			if (!Dt.Columns.Contains("SaleTaxValue"))
			{
				Dt.Columns.Add(dataColumn2);
			}
			dataColumn.Expression = "isnull(SaleTaxValue,0) * isnull(closingStock,0)";
			if (!Dt.Columns.Contains("CostValueInclTax"))
			{
				Dt.Columns.Add(dataColumn);
			}
			if (!Dt.Columns.Contains("SecondaryCostAmount"))
			{
				Dt.Columns.Add(dataColumn3);
			}
			object obj = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			if (!Dt.Columns.Contains("Location"))
			{
				Dt.Columns.Add("Location", typeof(string));
				Dt.Columns["Location"].Expression = "'" + Strings.Replace(lstShopInfo.ListItem.Text, "'", "''") + "'";
			}
			if (Dt.Columns.Contains("field_name"))
			{
				Dt.Columns["field_name"].SetOrdinal(Dt.Columns.IndexOf("Location"));
				if (!Dt.Columns.Contains(Conversions.ToString(obj)))
				{
					Dt.Columns["field_name"].ColumnName = Conversions.ToString(obj);
				}
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				if (stringBuilder.ToString().Trim().Length > 0)
				{
					grdAllRecords.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(Dt, stringBuilder.ToString());
				}
				else
				{
					grdAllRecords.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(Dt, stringBuilder.ToString());
				}
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine(" Select  cboProductGender.field_name [LocationID], tblProductItem.product_item_id,isnull(STRS.[Allocated Qty],0) as [AllocatedQty] , 0.0 as [BalanceQty] ");
				stringBuilder2.AppendLine(" from tblDefProducts left outer join CboProductGender on CboProductGender.product_gender_id = tblDefProducts.Gender ");
				stringBuilder2.AppendLine(" left outer join tblProductItem on tblProductItem.product_id = tbldefproducts.product_id ");
				stringBuilder2.AppendLine(" left outer join ");
				stringBuilder2.AppendLine(" (Select isnull(Sum(str_quantity),0) as [Allocated Qty],product_item_id from tblStrItems ");
				stringBuilder2.AppendLine(" inner join   tblStrs on tblStrItems.str_id= tblStrs.str_id AND  tblStrItems.dispatch_shop_id = tblStrs.dispatch_Shop_id where (dispatch_status='Awaited' AND tblStrItems.dispatch_shop_id in(" + lstShopInfo.SelectedIDs + ") AND tblStrs.issue_date <='" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 23:59:59')");
				stringBuilder2.AppendLine(" group by product_item_id) STRS on tblProductItem.Product_item_id = STRS.product_item_id ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				Dt.PrimaryKey = new DataColumn[1] { Dt.Columns["Product_item_id"] };
				dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["Product_item_id"] };
				Dt.Merge(dataTable);
				Dt.AcceptChanges();
				Dt.Columns["BalanceQty"].Expression = "[ClosingStock]- isnull([AllocatedQty],0)";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(Dt, "ProductCode<>''");
				Dt = filterDataFromDataTable.ToTable();
				if (stringBuilder.ToString().Trim().Length > 0)
				{
					grdAllRecords.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(Dt, stringBuilder.ToString());
				}
				else
				{
					grdAllRecords.DataSource = Dt;
				}
			}
			Application.DoEvents();
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			if (grdAllRecords.RecordCount > 0)
			{
				Button1.Enabled = true;
				TabPgSummary.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				chkProductDetail_CheckedChanged(CheckBox1, null);
				chkProductDetail_CheckedChanged(chkCostInclTax, null);
				Application.DoEvents();
				UiCtrlGridBar1.txtGridTitle.Text = "Inventory Snapshot of '" + lstShopInfo.ListItem.Text + "' on " + dtpFromDate.Text;
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			else
			{
				Application.DoEvents();
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Button1.Enabled = false;
				Cursor = Cursors.Default;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex4;
		}
	}

	private void frmAtsInventorySnapshot_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			if ((Operators.CompareString(Label2.Text, "D-26 Inventory Snapshot Report", TextCompare: false) == 0) | (Operators.CompareString(Label2.Text, "D-26 Inventory Snapshot Report(For Receipt Printer)", TextCompare: false) == 0))
			{
				btnprint.Visible = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			ctrlProductSelection.ConfigureControl();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpFromDate;
			ComboBox1.AccessibleDescription = "Text";
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ComboBox1.SelectedIndex = 0;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				CheckBox1.Visible = false;
				CheckBox1.Checked = false;
				chkCostInclTax.Checked = false;
				chkCostInclTax.Visible = false;
				optCostPrice.Checked = false;
				optCostPrice.Visible = false;
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[23].Visible = false;
				grdSummary.RootTable.Columns[6].Visible = false;
				grdSummary.RootTable.Columns[5].Visible = false;
			}
			grdAllRecords.RootTable.Columns["Packaging Code"].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
			grdAllRecords.RootTable.Columns["Age Group"].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns["Gender"].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns["Life Type"].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns["Value Addition"].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
			grdAllRecords.RootTable.Columns["Age Group"].Key = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns["Gender"].Key = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns["Life Type"].Key = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns["Value Addition"].Key = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
			grdAllRecords.RootTable.Columns["Packaging Code"].Key = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "D-26 Inventory Snapshot Report");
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			lblVendorCost.Visible = false;
			if (IsValidate())
			{
				ShowResult();
				if ((grdAllRecords.RecordCount > 0) & (Operators.CompareString(Label2.Text, "D-26 Inventory Snapshot Report(For Receipt Printer)", TextCompare: false) == 0))
				{
					btnprint.Visible = true;
				}
				else
				{
					btnprint.Visible = false;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[1].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[2].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[3].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[2].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
				}
			}
			else if (Operators.CompareString(name, CheckBox1.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[21].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[23].Visible = checkBox.Checked;
				ApplyGridSettings();
			}
			else if (Operators.CompareString(name, chkCostInclTax.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[25].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[26].Visible = checkBox.Checked;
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

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (ComboBox1.Enabled)
			{
				ShowResult(GetData: false);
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

	public DataTable MakeDAteAsColumn(DataTable objDT, DateTime StartDate, DateTime EndDate, string FigureType)
	{
		DataTable result = default(DataTable);
		return result;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (Dt.Rows.Count <= 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (ComboBox1.SelectedIndex == 0)
				{
					stringBuilder.AppendLine(" ");
				}
				else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Delete Empty Rows", TextCompare: false))
				{
					stringBuilder.AppendLine(" [ClosingStock] <> 0 ");
				}
				else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Show Empty Rows", TextCompare: false))
				{
					stringBuilder.AppendLine(" [ClosingStock] = 0 ");
				}
				else if (Operators.ConditionalCompareObjectEqual(ComboBox1.SelectedItem, "Show + ve Qty", TextCompare: false))
				{
					stringBuilder.AppendLine(" [ClosingStock] > 0 ");
				}
				else
				{
					stringBuilder.AppendLine(" [ClosingStock] < 0 ");
				}
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(Dt, stringBuilder.ToString());
				filterDataFromDataTable.Sort = "Product_Code";
				DataTable dataTable2 = filterDataFromDataTable.ToTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Product Code";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Item Name";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "System Inventory";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Retail Rate";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Retail Amount";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Cost Rate";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Cost Amount";
				dataTable.Columns.Add(dataColumn);
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(string);
					dataColumn.ColumnName = "Location ID";
					dataTable.Columns.Add(dataColumn);
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = "Allocated Qty";
					dataTable.Columns.Add(dataColumn);
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = "Balance Qty";
					dataTable.Columns.Add(dataColumn);
				}
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Secondary Cost";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Secondary Cost Amount";
				dataTable.Columns.Add(dataColumn);
				object obj = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
				dataTable.Columns.Add(Conversions.ToString(obj), typeof(string));
				dataTable.Columns.Add("Location", typeof(string));
				int num = dataTable2.Rows.Count - 1;
				int num2 = 0;
				string left = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (num2 == 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["Product_Code"]);
						dataRow[1] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["item_Name"]);
						if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							dataRow[7] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["LocationID"]);
						}
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left, dataTable2.Rows[num2]["Product_Code"], TextCompare: false))))
					{
						left = Conversions.ToString(dataTable2.Rows[num2]["Product_Code"]);
						if (num2 > 0)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[0] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["Product_Code"]);
							dataRow[1] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["item_Name"]);
							if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								dataRow[7] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["LocationID"]);
							}
							dataTable.Rows.InsertAt(dataRow, 0);
						}
					}
					int num5 = dataTable.Columns.Count - 1;
					int num6 = 2;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if ((num6 != 7 || Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) != 0) && 0 == 0)
						{
							if (Conversion.Val(dataTable.Rows[0][num6].ToString()) == 0.0)
							{
								dataTable.Rows[0][num6] = 0;
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "System Inventory", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = Operators.AddObject(dataTable.Rows[0][num6], dataTable2.Rows[num2]["ClosingStock"].ToString());
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Retail Rate", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = dataTable2.Rows[num2]["Price"].ToString();
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Retail Amount", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = Operators.AddObject(dataTable.Rows[0][num6], dataTable2.Rows[num2]["Amount"].ToString());
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Cost Rate", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = dataTable2.Rows[num2]["CostRate"].ToString();
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Cost Amount", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = Operators.AddObject(dataTable.Rows[0][num6], Conversion.Val(dataTable2.Rows[num2]["CostRate"].ToString()) * Conversion.Val(dataTable2.Rows[num2]["ClosingStock"].ToString()));
							}
							if (((Operators.CompareString(dataTable.Columns[num6].ColumnName, "Allocated Qty", TextCompare: false) == 0 && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false) && Operators.CompareString(dataTable2.Rows[num2]["AllocatedQty"].ToString(), string.Empty, TextCompare: false) != 0)
							{
								dataTable.Rows[0][num6] = Operators.AddObject(dataTable.Rows[0][num6], Conversion.Val(dataTable2.Rows[num2]["AllocatedQty"].ToString()));
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Secondary Cost", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = Conversion.Val(dataTable2.Rows[num2]["number_of_pieces"].ToString());
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Secondary Cost Amount", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = Operators.AddObject(dataTable.Rows[0][num6], Conversion.Val(dataTable2.Rows[num2]["number_of_pieces"].ToString()) * Conversion.Val(dataTable2.Rows[num2]["ClosingStock"].ToString()));
							}
							if (Operators.ConditionalCompareObjectEqual(dataTable.Columns[num6].ColumnName, obj, TextCompare: false))
							{
								dataTable.Rows[0][num6] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(dataTable2.Rows[num2], null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null, null));
							}
							if (Operators.CompareString(dataTable.Columns[num6].ColumnName, "Location", TextCompare: false) == 0)
							{
								dataTable.Rows[0][num6] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["Location"]);
							}
						}
						num6++;
					}
					num2++;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowRackInformation").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataTable.Columns["Balance Qty"].Expression = " [System Inventory] - [Allocated Qty] ";
				}
				grdSummary.DataSource = null;
				grdSummary.DataSource = dataTable;
				grdSummary.RetrieveStructure();
				if (grdSummary.RecordCount > 0)
				{
					UiCtrlGridBar2.txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("Inventory Snapshot Summary of '" + lstShopInfo.ListItem.Text, "' at '"), Interaction.IIf(optCostPrice.Checked, optCostPrice.Text, optRetailPrice.Text)), "' on "), dtpFromDate.Text));
					TabPgSummary.SelectTab(TabPage1);
					Cursor = Cursors.Default;
					AllowCostPrice = true;
					ApplyGridSettings("Summary");
					optRetailPrice_CheckedChanged(null, null);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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

	private void optRetailPrice_CheckedChanged(object sender, EventArgs e)
	{
		if (AllowCostPrice)
		{
			if (optRetailPrice.Checked)
			{
				grdSummary.RootTable.Columns[6].Visible = false;
				grdSummary.RootTable.Columns[5].Visible = false;
				grdSummary.RootTable.Columns[4].Visible = true;
				grdSummary.RootTable.Columns[3].Visible = true;
			}
			else
			{
				grdSummary.RootTable.Columns[6].Visible = true;
				grdSummary.RootTable.Columns[5].Visible = true;
				grdSummary.RootTable.Columns[4].Visible = false;
				grdSummary.RootTable.Columns[3].Visible = false;
			}
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime();
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
			}
			else
			{
				chkProductDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkProductDetail.Name)["Key_Values"]);
				optRetailPrice.Checked = Conversions.ToBoolean(tbl.Rows.Find(optRetailPrice.Name)["Key_Values"]);
				optCostPrice.Checked = Conversions.ToBoolean(tbl.Rows.Find(optCostPrice.Name)["Key_Values"]);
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

	private void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			FunAddReportPramaters();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void optCostPrice_CheckedChanged(object sender, EventArgs e)
	{
		ApplyGridSettings("Summary");
	}

	private void btnApplyVendorCost_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DataTable dt = Dt;
				string strSql = "Select ProductItemID, VendorCost ,  DiscountPercentage, Discount, PurchasQty, FOC from tblVendorCost   ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num = dt.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						DataRow[] array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("ProductItemID = ", dt.Rows[num2]["Product_Item_ID"])));
						if (array.Length != 0)
						{
							DataRow dataRow = array[0];
							if (dataRow != null)
							{
								dt.Rows[num2]["CostRate"] = RuntimeHelpers.GetObjectValue(dataRow["VendorCost"]);
								dt.Rows[num2]["CostValue"] = Operators.MultiplyObject(dt.Rows[num2]["closingstock"], dt.Rows[num2]["CostRate"]);
								if (Operators.CompareString(dt.Columns["SaleTaxValue"].Expression, "", TextCompare: false) == 0)
								{
									if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
									{
										dt.Rows[num2]["SaleTaxValue"] = Operators.AddObject(dt.Rows[num2]["number_of_pieces"], Operators.DivideObject(Operators.MultiplyObject(dt.Rows[num2]["number_of_pieces"], dt.Rows[num2]["sale_tax"]), 100));
									}
									else
									{
										dt.Rows[num2]["SaleTaxValue"] = Operators.AddObject(dt.Rows[num2]["CostRate"], Operators.DivideObject(Operators.MultiplyObject(dt.Rows[num2]["CostRate"], dt.Rows[num2]["sale_tax"]), 100));
									}
								}
							}
						}
						num2++;
					}
				}
				grdAllRecords.DataSource = dt;
				lblVendorCost.BackColor = Color.BurlyWood;
				lblVendorCost.Visible = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}
}
