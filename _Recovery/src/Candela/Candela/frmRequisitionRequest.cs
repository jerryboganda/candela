using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
internal class frmRequisitionRequest : Form, IGeneral
{
	private enum EnumDtlGridRO
	{
		RODetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductUnit,
		UnitRate,
		SalesTax,
		DiscPercent,
		DiscValue,
		DiscTotal,
		ProductNRate,
		Inventorylevel,
		StoreInventory,
		POInTransitQty,
		StrInTransitQty,
		ProductPrice,
		MarginPercent,
		PackQty,
		LooseUnitQty,
		PurchaseFactor,
		OrderQty,
		Amount,
		Sampling,
		Scheme,
		FOC,
		TotalQty,
		CostPrice,
		UnitQty,
		Comments,
		Manufacturer,
		SupplierCode,
		SupplierID,
		St_Amnt,
		TotalStAmount,
		TaxAtRetailPrice,
		ValueAtRetail,
		Delete
	}

	private enum EnumAllGridRO
	{
		ROId = 0,
		RORefrenceNum = 1,
		RODate = 2,
		RequestQty = 3,
		ShopId = 4,
		ApprovedQty = 5,
		STRQty = 6,
		BalanceQty = 7,
		Status = 8,
		ApprovedStatus = 9,
		InvLevel = 10,
		RequisitionSource = InvLevel
	}

	private enum EnumMissedSales
	{
		ProductItemID,
		ProductName,
		ProductCode,
		RetailPrice,
		OrderQty,
		ValueAtRetail,
		Comments,
		MissedSaleId,
		Quantity,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabRequisitionRequest")]
	private TabControl _TabRequisitionRequest;

	[AccessedThroughProperty("TabPgRequisitionRequest")]
	private TabPage _TabPgRequisitionRequest;

	[AccessedThroughProperty("pnlShopSelection")]
	private Panel _pnlShopSelection;

	[AccessedThroughProperty("chkRounding")]
	private CheckBox _chkRounding;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("lstShopExclude")]
	private uiListControl _lstShopExclude;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnPnlClose")]
	private Button _btnPnlClose;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("gboxLevel")]
	private GroupBox _gboxLevel;

	[AccessedThroughProperty("btn_GenerateOrder")]
	private Button _btn_GenerateOrder;

	[AccessedThroughProperty("rdo_None")]
	private RadioButton _rdo_None;

	[AccessedThroughProperty("rdoMax")]
	private RadioButton _rdoMax;

	[AccessedThroughProperty("rdoMin")]
	private RadioButton _rdoMin;

	[AccessedThroughProperty("rdoOptimal")]
	private RadioButton _rdoOptimal;

	[AccessedThroughProperty("dtpIssueDate")]
	private DateTimePicker _dtpIssueDate;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("lblhidden")]
	private Label _lblhidden;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("dtpLastDate")]
	private DateTimePicker _dtpLastDate;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[AccessedThroughProperty("lblLastDate")]
	private Label _lblLastDate;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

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

	[AccessedThroughProperty("txtRefNoSearch")]
	private TextBox _txtRefNoSearch;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("rdoMissedSaleItems")]
	private RadioButton _rdoMissedSaleItems;

	[AccessedThroughProperty("chkMissedSales")]
	private CheckBox _chkMissedSales;

	[AccessedThroughProperty("dtpMissedSalesDate")]
	private DateTimePicker _dtpMissedSalesDate;

	[AccessedThroughProperty("chkValue")]
	private CheckBox _chkValue;

	private NameValueCollection mobjControlList;

	private RequisitionRequest mobjModel;

	private int Mode;

	private global::Utility.Utility.EnumDataMode LastMode;

	private DateTime fromdate;

	private DateTime todate;

	private string Shopids;

	private bool isLoadProductEnable;

	internal virtual TabControl TabRequisitionRequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabRequisitionRequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabRequisitionRequest_SelectedIndexChanged;
			if (_TabRequisitionRequest != null)
			{
				_TabRequisitionRequest.SelectedIndexChanged -= value2;
			}
			_TabRequisitionRequest = value;
			if (_TabRequisitionRequest != null)
			{
				_TabRequisitionRequest.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgRequisitionRequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRequisitionRequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgPurchaseOrder_Click;
			if (_TabPgRequisitionRequest != null)
			{
				_TabPgRequisitionRequest.Click -= value2;
			}
			_TabPgRequisitionRequest = value;
			if (_TabPgRequisitionRequest != null)
			{
				_TabPgRequisitionRequest.Click += value2;
			}
		}
	}

	internal virtual Panel pnlShopSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlShopSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlShopSelection = value;
		}
	}

	internal virtual CheckBox chkRounding
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRounding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRounding = value;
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
			_GroupBox8 = value;
		}
	}

	internal virtual uiListControl lstShopExclude
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopExclude;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopExclude = value;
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

	internal virtual Button btnPnlClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPnlClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnPnlClose = value;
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

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_GenerateOrder_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual GridEX grdDtlRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value3 = grdDtlRecords_CellUpdated;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.ColumnButtonClick -= value2;
				_grdDtlRecords.CellUpdated -= value3;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.ColumnButtonClick += value2;
				_grdDtlRecords.CellUpdated += value3;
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

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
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
			EventHandler value2 = GroupBox1_Enter;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter -= value2;
			}
			_GroupBox1 = value;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter += value2;
			}
		}
	}

	internal virtual GroupBox gboxLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxLevel = value;
		}
	}

	internal virtual Button btn_GenerateOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_GenerateOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_GenerateOrder_Click;
			if (_btn_GenerateOrder != null)
			{
				_btn_GenerateOrder.Click -= value2;
			}
			_btn_GenerateOrder = value;
			if (_btn_GenerateOrder != null)
			{
				_btn_GenerateOrder.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdo_None
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdo_None;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdo_None_CheckedChanged;
			if (_rdo_None != null)
			{
				_rdo_None.CheckedChanged -= value2;
			}
			_rdo_None = value;
			if (_rdo_None != null)
			{
				_rdo_None.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoMax_CheckedChanged;
			if (_rdoMax != null)
			{
				_rdoMax.CheckedChanged -= value2;
			}
			_rdoMax = value;
			if (_rdoMax != null)
			{
				_rdoMax.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoMin_CheckedChanged;
			if (_rdoMin != null)
			{
				_rdoMin.CheckedChanged -= value2;
			}
			_rdoMin = value;
			if (_rdoMin != null)
			{
				_rdoMin.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoOptimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOptimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoOptimal_CheckedChanged;
			if (_rdoOptimal != null)
			{
				_rdoOptimal.CheckedChanged -= value2;
			}
			_rdoOptimal = value;
			if (_rdoOptimal != null)
			{
				_rdoOptimal.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIssueDate = value;
		}
	}

	internal virtual TextBox txtRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtRefNo_TextChanged;
			if (_txtRefNo != null)
			{
				_txtRefNo.TextChanged -= value2;
			}
			_txtRefNo = value;
			if (_txtRefNo != null)
			{
				_txtRefNo.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssueDate = value;
		}
	}

	internal virtual Label lblRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefNo = value;
		}
	}

	internal virtual Label lblhidden
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblhidden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblhidden = value;
		}
	}

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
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

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual Label lblSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierRecords = value;
		}
	}

	internal virtual DateTimePicker dtpLastDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpLastDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpLastDate = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
		}
	}

	internal virtual Label lblStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartDate = value;
		}
	}

	internal virtual Label lblLastDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastDate = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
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

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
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
			PaintEventHandler value2 = Panel1_Paint;
			if (_Panel1 != null)
			{
				_Panel1.Paint -= value2;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				_Panel1.Paint += value2;
			}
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TextBox txtRefNoSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNoSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtRefNoSearch_TextChanged;
			if (_txtRefNoSearch != null)
			{
				_txtRefNoSearch.TextChanged -= value2;
			}
			_txtRefNoSearch = value;
			if (_txtRefNoSearch != null)
			{
				_txtRefNoSearch.TextChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoMissedSaleItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoMissedSaleItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoMissedSaleItems_CheckedChanged;
			if (_rdoMissedSaleItems != null)
			{
				_rdoMissedSaleItems.CheckedChanged -= value2;
			}
			_rdoMissedSaleItems = value;
			if (_rdoMissedSaleItems != null)
			{
				_rdoMissedSaleItems.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkMissedSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMissedSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkMissedSales_CheckedChanged;
			if (_chkMissedSales != null)
			{
				_chkMissedSales.CheckedChanged -= value2;
			}
			_chkMissedSales = value;
			if (_chkMissedSales != null)
			{
				_chkMissedSales.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpMissedSalesDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpMissedSalesDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpMissedSalesDate_ValueChanged;
			if (_dtpMissedSalesDate != null)
			{
				_dtpMissedSalesDate.ValueChanged -= value2;
			}
			_dtpMissedSalesDate = value;
			if (_dtpMissedSalesDate != null)
			{
				_dtpMissedSalesDate.ValueChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkValue_CheckedChanged;
			if (_chkValue != null)
			{
				_chkValue.CheckedChanged -= value2;
			}
			_chkValue = value;
			if (_chkValue != null)
			{
				_chkValue.CheckedChanged += value2;
			}
		}
	}

	public frmRequisitionRequest()
	{
		base.Load += frmRequisitionRequest_Load;
		base.KeyDown += frmRequisitionRequest_KeyDown;
		__ENCAddToList(this);
		Shopids = "";
		isLoadProductEnable = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmRequisitionRequest));
		this.TabRequisitionRequest = new System.Windows.Forms.TabControl();
		this.TabPgRequisitionRequest = new System.Windows.Forms.TabPage();
		this.pnlShopSelection = new System.Windows.Forms.Panel();
		this.chkRounding = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.lstShopExclude = new Candela.uiListControl();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnPnlClose = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkValue = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.lblProduct = new System.Windows.Forms.Label();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.gboxLevel = new System.Windows.Forms.GroupBox();
		this.chkMissedSales = new System.Windows.Forms.CheckBox();
		this.dtpMissedSalesDate = new System.Windows.Forms.DateTimePicker();
		this.rdoMax = new System.Windows.Forms.RadioButton();
		this.rdoOptimal = new System.Windows.Forms.RadioButton();
		this.rdoMin = new System.Windows.Forms.RadioButton();
		this.rdoMissedSaleItems = new System.Windows.Forms.RadioButton();
		this.btn_GenerateOrder = new System.Windows.Forms.Button();
		this.rdo_None = new System.Windows.Forms.RadioButton();
		this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.lblhidden = new System.Windows.Forms.Label();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtRefNoSearch = new System.Windows.Forms.TextBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.dtpLastDate = new System.Windows.Forms.DateTimePicker();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.lblLastDate = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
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
		this.TabRequisitionRequest.SuspendLayout();
		this.TabPgRequisitionRequest.SuspendLayout();
		this.pnlShopSelection.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.gboxLevel.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabRequisitionRequest.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabRequisitionRequest.Controls.Add(this.TabPgRequisitionRequest);
		this.TabRequisitionRequest.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabRequisitionRequest = this.TabRequisitionRequest;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		tabRequisitionRequest.Location = location;
		System.Windows.Forms.TabControl tabRequisitionRequest2 = this.TabRequisitionRequest;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabRequisitionRequest2.Margin = margin;
		this.TabRequisitionRequest.Name = "TabRequisitionRequest";
		System.Windows.Forms.TabControl tabRequisitionRequest3 = this.TabRequisitionRequest;
		location = new System.Drawing.Point(0, 0);
		tabRequisitionRequest3.Padding = location;
		this.TabRequisitionRequest.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabRequisitionRequest4 = this.TabRequisitionRequest;
		System.Drawing.Size size = new System.Drawing.Size(1030, 542);
		tabRequisitionRequest4.Size = size;
		this.TabRequisitionRequest.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.TabRequisitionRequest.TabIndex = 1;
		this.TabPgRequisitionRequest.Controls.Add(this.pnlShopSelection);
		this.TabPgRequisitionRequest.Controls.Add(this.GroupBox2);
		this.TabPgRequisitionRequest.Controls.Add(this.GroupBox1);
		this.TabPgRequisitionRequest.Controls.Add(this.lblhidden);
		System.Windows.Forms.TabPage tabPgRequisitionRequest = this.TabPgRequisitionRequest;
		location = new System.Drawing.Point(4, 22);
		tabPgRequisitionRequest.Location = location;
		System.Windows.Forms.TabPage tabPgRequisitionRequest2 = this.TabPgRequisitionRequest;
		margin = new System.Windows.Forms.Padding(0);
		tabPgRequisitionRequest2.Margin = margin;
		this.TabPgRequisitionRequest.Name = "TabPgRequisitionRequest";
		System.Windows.Forms.TabPage tabPgRequisitionRequest3 = this.TabPgRequisitionRequest;
		size = new System.Drawing.Size(1022, 516);
		tabPgRequisitionRequest3.Size = size;
		this.TabPgRequisitionRequest.TabIndex = 0;
		this.TabPgRequisitionRequest.Text = "Order Requisition";
		this.TabPgRequisitionRequest.UseVisualStyleBackColor = true;
		this.pnlShopSelection.Controls.Add(this.chkRounding);
		this.pnlShopSelection.Controls.Add(this.GroupBox8);
		this.pnlShopSelection.Controls.Add(this.btnPnlClose);
		System.Windows.Forms.Panel panel = this.pnlShopSelection;
		location = new System.Drawing.Point(235, 152);
		panel.Location = location;
		this.pnlShopSelection.Name = "pnlShopSelection";
		System.Windows.Forms.Panel panel2 = this.pnlShopSelection;
		size = new System.Drawing.Size(240, 364);
		panel2.Size = size;
		this.pnlShopSelection.TabIndex = 11;
		this.pnlShopSelection.Visible = false;
		this.chkRounding.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRounding;
		location = new System.Drawing.Point(11, 341);
		checkBox.Location = location;
		this.chkRounding.Name = "chkRounding";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRounding;
		size = new System.Drawing.Size(126, 17);
		checkBox2.Size = size;
		this.chkRounding.TabIndex = 4;
		this.chkRounding.Text = "Downward Rounding";
		this.chkRounding.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.lstShopExclude);
		this.GroupBox8.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox8;
		location = new System.Drawing.Point(4, 64);
		groupBox.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox8;
		size = new System.Drawing.Size(233, 274);
		groupBox2.Size = size;
		this.GroupBox8.TabIndex = 3;
		this.GroupBox8.TabStop = false;
		this.lstShopExclude.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopExclude.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopExclude.BackColor = System.Drawing.Color.Transparent;
		this.lstShopExclude.disableWhenChecked = false;
		this.lstShopExclude.HeadingLabelName = null;
		this.lstShopExclude.HeadingText = "Excluding Shop";
		Candela.uiListControl obj = this.lstShopExclude;
		location = new System.Drawing.Point(6, 224);
		obj.Location = location;
		this.lstShopExclude.Name = "lstShopExclude";
		this.lstShopExclude.ShopOwnerID = null;
		this.lstShopExclude.ShowAddNewButton = false;
		this.lstShopExclude.ShowFilterButton = false;
		this.lstShopExclude.ShowInverse = false;
		this.lstShopExclude.ShowMagnifierButton = false;
		this.lstShopExclude.ShowNoCheck = false;
		this.lstShopExclude.ShowResetAllButton = false;
		this.lstShopExclude.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopExclude;
		size = new System.Drawing.Size(221, 104);
		obj2.Size = size;
		this.lstShopExclude.TabIndex = 2;
		this.lstShopExclude.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, -61);
		obj3.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(221, 278);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 1;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button = this.btnPnlClose;
		location = new System.Drawing.Point(172, 341);
		button.Location = location;
		this.btnPnlClose.Name = "btnPnlClose";
		System.Windows.Forms.Button button2 = this.btnPnlClose;
		size = new System.Drawing.Size(65, 23);
		button2.Size = size;
		this.btnPnlClose.TabIndex = 2;
		this.btnPnlClose.Text = "Close";
		this.btnPnlClose.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(8, 147);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1018, 354);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox5 = this.grpSearchLoader;
		location = new System.Drawing.Point(77, 9);
		groupBox5.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 328);
		groupBox6.Size = size;
		this.grpSearchLoader.TabIndex = 21;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button3.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button4 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button5.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button6 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 309);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecords;
		location = new System.Drawing.Point(3, 47);
		gridEX.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecords;
		size = new System.Drawing.Size(1009, 301);
		gridEX2.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Dock = System.Windows.Forms.DockStyle.Top;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		margin = new System.Windows.Forms.Padding(3);
		uiCtrlGridBar3.Padding = margin;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1012, 25);
		uiCtrlGridBar4.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkValue);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.lblProduct);
		this.GroupBox1.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox1.Controls.Add(this.gboxLevel);
		this.GroupBox1.Controls.Add(this.dtpIssueDate);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.lblIssueDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1013, 143);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.chkValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkValue;
		location = new System.Drawing.Point(368, 118);
		checkBox3.Location = location;
		this.chkValue.Name = "chkValue";
		System.Windows.Forms.CheckBox checkBox4 = this.chkValue;
		size = new System.Drawing.Size(83, 17);
		checkBox4.Size = size;
		this.chkValue.TabIndex = 21;
		this.chkValue.Text = "Show Value";
		this.chkValue.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHoldProduct;
		location = new System.Drawing.Point(118, 118);
		checkBox5.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkHoldProduct.TabIndex = 20;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button7 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(302, 87);
		button7.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button8 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button8.Size = size;
		this.btnCriteriaLoader.TabIndex = 19;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(6, 97);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 11;
		this.lblProduct.Text = "Product Code";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj5 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(118, 92);
		obj5.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj6 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(178, 20);
		obj6.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 0;
		this.uiCtrlProductCode.Tag = "IsRequired";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.gboxLevel.Controls.Add(this.chkMissedSales);
		this.gboxLevel.Controls.Add(this.dtpMissedSalesDate);
		this.gboxLevel.Controls.Add(this.rdoMax);
		this.gboxLevel.Controls.Add(this.rdoOptimal);
		this.gboxLevel.Controls.Add(this.rdoMin);
		this.gboxLevel.Controls.Add(this.rdoMissedSaleItems);
		this.gboxLevel.Controls.Add(this.btn_GenerateOrder);
		this.gboxLevel.Controls.Add(this.rdo_None);
		System.Windows.Forms.GroupBox groupBox9 = this.gboxLevel;
		location = new System.Drawing.Point(368, 31);
		groupBox9.Location = location;
		this.gboxLevel.Name = "gboxLevel";
		System.Windows.Forms.GroupBox groupBox10 = this.gboxLevel;
		size = new System.Drawing.Size(370, 71);
		groupBox10.Size = size;
		this.gboxLevel.TabIndex = 5;
		this.gboxLevel.TabStop = false;
		this.gboxLevel.Text = "By Inventory Level";
		this.chkMissedSales.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkMissedSales;
		location = new System.Drawing.Point(12, 47);
		checkBox7.Location = location;
		this.chkMissedSales.Name = "chkMissedSales";
		System.Windows.Forms.CheckBox checkBox8 = this.chkMissedSales;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkMissedSales.TabIndex = 7;
		this.chkMissedSales.UseVisualStyleBackColor = true;
		this.chkMissedSales.Visible = false;
		this.dtpMissedSalesDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpMissedSalesDate.Enabled = false;
		this.dtpMissedSalesDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpMissedSalesDate;
		location = new System.Drawing.Point(33, 44);
		dateTimePicker.Location = location;
		this.dtpMissedSalesDate.Name = "dtpMissedSalesDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpMissedSalesDate;
		size = new System.Drawing.Size(159, 20);
		dateTimePicker2.Size = size;
		this.dtpMissedSalesDate.TabIndex = 8;
		this.dtpMissedSalesDate.Visible = false;
		this.rdoMax.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoMax;
		location = new System.Drawing.Point(147, 19);
		radioButton.Location = location;
		this.rdoMax.Name = "rdoMax";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoMax;
		size = new System.Drawing.Size(45, 17);
		radioButton2.Size = size;
		this.rdoMax.TabIndex = 2;
		this.rdoMax.TabStop = true;
		this.rdoMax.Text = "Max";
		this.rdoMax.UseVisualStyleBackColor = true;
		this.rdoOptimal.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoOptimal;
		location = new System.Drawing.Point(73, 19);
		radioButton3.Location = location;
		this.rdoOptimal.Name = "rdoOptimal";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoOptimal;
		size = new System.Drawing.Size(60, 17);
		radioButton4.Size = size;
		this.rdoOptimal.TabIndex = 1;
		this.rdoOptimal.TabStop = true;
		this.rdoOptimal.Text = "Optimal";
		this.rdoOptimal.UseVisualStyleBackColor = true;
		this.rdoMin.AutoSize = true;
		this.rdoMin.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoMin;
		location = new System.Drawing.Point(11, 19);
		radioButton5.Location = location;
		this.rdoMin.Name = "rdoMin";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoMin;
		size = new System.Drawing.Size(42, 17);
		radioButton6.Size = size;
		this.rdoMin.TabIndex = 0;
		this.rdoMin.TabStop = true;
		this.rdoMin.Text = "Min";
		this.rdoMin.UseVisualStyleBackColor = true;
		this.rdoMissedSaleItems.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoMissedSaleItems;
		location = new System.Drawing.Point(214, 19);
		radioButton7.Location = location;
		this.rdoMissedSaleItems.Name = "rdoMissedSaleItems";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoMissedSaleItems;
		size = new System.Drawing.Size(82, 17);
		radioButton8.Size = size;
		this.rdoMissedSaleItems.TabIndex = 6;
		this.rdoMissedSaleItems.TabStop = true;
		this.rdoMissedSaleItems.Text = "Missed Sale";
		this.rdoMissedSaleItems.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btn_GenerateOrder;
		location = new System.Drawing.Point(244, 42);
		button9.Location = location;
		this.btn_GenerateOrder.Name = "btn_GenerateOrder";
		System.Windows.Forms.Button button10 = this.btn_GenerateOrder;
		size = new System.Drawing.Size(117, 23);
		button10.Size = size;
		this.btn_GenerateOrder.TabIndex = 5;
		this.btn_GenerateOrder.Text = "Generate order";
		this.btn_GenerateOrder.UseVisualStyleBackColor = true;
		this.rdo_None.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdo_None;
		location = new System.Drawing.Point(315, 19);
		radioButton9.Location = location;
		this.rdo_None.Name = "rdo_None";
		System.Windows.Forms.RadioButton radioButton10 = this.rdo_None;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.rdo_None.TabIndex = 4;
		this.rdo_None.TabStop = true;
		this.rdo_None.Text = "None";
		this.rdo_None.UseVisualStyleBackColor = true;
		this.dtpIssueDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpIssueDate;
		location = new System.Drawing.Point(118, 61);
		dateTimePicker3.Location = location;
		this.dtpIssueDate.Name = "dtpIssueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpIssueDate;
		size = new System.Drawing.Size(212, 20);
		dateTimePicker4.Size = size;
		this.dtpIssueDate.TabIndex = 2;
		System.Windows.Forms.TextBox textBox = this.txtRefNo;
		location = new System.Drawing.Point(118, 31);
		textBox.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		this.txtRefNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox2 = this.txtRefNo;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtRefNo.TabIndex = 1;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label3 = this.lblIssueDate;
		location = new System.Drawing.Point(6, 67);
		label3.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label4 = this.lblIssueDate;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblIssueDate.TabIndex = 10;
		this.lblIssueDate.Text = "Issue Date";
		System.Windows.Forms.Label label5 = this.lblRefNo;
		location = new System.Drawing.Point(6, 36);
		label5.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label6 = this.lblRefNo;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Requisition No.";
		this.lblhidden.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblhidden;
		location = new System.Drawing.Point(15, 207);
		label7.Location = location;
		this.lblhidden.Name = "lblhidden";
		System.Windows.Forms.Label label8 = this.lblhidden;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.lblhidden.TabIndex = 23;
		this.lblhidden.Visible = false;
		this.TabpgRecords.Controls.Add(this.GroupBox6);
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1022, 516);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.txtRefNoSearch);
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.dtpLastDate);
		this.GroupBox6.Controls.Add(this.dtpStartDate);
		this.GroupBox6.Controls.Add(this.lblStartDate);
		this.GroupBox6.Controls.Add(this.lblLastDate);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 144);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.TextBox textBox3 = this.txtRefNoSearch;
		location = new System.Drawing.Point(119, 19);
		textBox3.Location = location;
		this.txtRefNoSearch.MaxLength = 50;
		this.txtRefNoSearch.Name = "txtRefNoSearch";
		this.txtRefNoSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox4 = this.txtRefNoSearch;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtRefNoSearch.TabIndex = 35;
		this.txtRefNoSearch.Tag = "";
		System.Windows.Forms.Button button11 = this.btnSearch;
		location = new System.Drawing.Point(264, 49);
		button11.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button12 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button12.Size = size;
		this.btnSearch.TabIndex = 34;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.lblSupplierRecords;
		location = new System.Drawing.Point(13, 24);
		label9.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		this.lblSupplierRecords.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.Label label10 = this.lblSupplierRecords;
		size = new System.Drawing.Size(86, 15);
		label10.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Requisition No.";
		this.dtpLastDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpLastDate;
		location = new System.Drawing.Point(119, 75);
		dateTimePicker5.Location = location;
		this.dtpLastDate.Name = "dtpLastDate";
		this.dtpLastDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpLastDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker6.Size = size;
		this.dtpLastDate.TabIndex = 2;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStartDate;
		location = new System.Drawing.Point(119, 49);
		dateTimePicker7.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		this.dtpStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker8.Size = size;
		this.dtpStartDate.TabIndex = 1;
		System.Windows.Forms.Label label11 = this.lblStartDate;
		location = new System.Drawing.Point(13, 53);
		label11.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label12 = this.lblStartDate;
		size = new System.Drawing.Size(64, 20);
		label12.Size = size;
		this.lblStartDate.TabIndex = 28;
		this.lblStartDate.Text = "Start Date";
		System.Windows.Forms.Label label13 = this.lblLastDate;
		location = new System.Drawing.Point(13, 79);
		label13.Location = location;
		this.lblLastDate.Name = "lblLastDate";
		System.Windows.Forms.Label label14 = this.lblLastDate;
		size = new System.Drawing.Size(75, 16);
		label14.Size = size;
		this.lblLastDate.TabIndex = 27;
		this.lblLastDate.Text = "Last Date";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(8, 156);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(996, 357);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 311);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar5.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar6.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 548);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 52);
		panel5.Size = size;
		this.Panel1.TabIndex = 11;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(970, 0);
		button13.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button14 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button15.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button16 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button21.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button22 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button23.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button24 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button25.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button26 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button29.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button30 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button31.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 600);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabRequisitionRequest);
		this.KeyPreview = true;
		this.Name = "frmRequisitionRequest";
		this.Tag = "frmRequisitionRequest";
		this.Text = "Order Requisition";
		this.TabRequisitionRequest.ResumeLayout(false);
		this.TabPgRequisitionRequest.ResumeLayout(false);
		this.TabPgRequisitionRequest.PerformLayout();
		this.pnlShopSelection.ResumeLayout(false);
		this.pnlShopSelection.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.gboxLevel.ResumeLayout(false);
		this.gboxLevel.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "MissedSaleItems", TextCompare: false) == 0)
			{
				grdDtlRecords.RootTable.Columns[0].FormatString = "";
				grdDtlRecords.RootTable.Columns[0].Visible = false;
				grdDtlRecords.RootTable.Columns[1].Visible = true;
				grdDtlRecords.RootTable.Columns[2].Width = 130;
				grdDtlRecords.RootTable.Columns[1].Width = 220;
				grdDtlRecords.RootTable.Columns[7].FormatString = "";
				grdDtlRecords.RootTable.Columns[7].Visible = false;
				grdDtlRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[3].Visible = chkValue.Checked;
				grdDtlRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[5].Visible = chkValue.Checked;
				grdDtlRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[4].Width = 60;
				grdDtlRecords.RootTable.Columns[6].Width = 150;
				grdDtlRecords.RootTable.Columns[6].MaxLength = 150;
				grdDtlRecords.RootTable.Columns[4].Selectable = true;
				grdDtlRecords.RootTable.Columns[6].Selectable = true;
				grdDtlRecords.RootTable.Columns[6].EditType = EditType.TextBox;
				if (mobjControlList["AllowChangeMissedQTY"] == null)
				{
					grdDtlRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				}
				grdDtlRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns.Add("Delete", ColumnType.Text);
				grdDtlRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdDtlRecords.RootTable.Columns[9].ButtonText = "Delete";
				grdDtlRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[8].Caption = "Current Stock";
				grdDtlRecords.RootTable.Columns[8].Position = checked(grdDtlRecords.RootTable.Columns[2].Position + 1);
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			}
			else
			{
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[4].Width = 180;
				grdAllRecords.RootTable.Columns[2].Width = 180;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[1].Width = 180;
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[3].Width = 180;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].Width = 180;
				grdAllRecords.RootTable.Columns[9].Width = 180;
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].FormatString = "";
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
		try
		{
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
				UiCtrlGridBar2.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar2.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
				UiCtrlGridBar2.btnCSV.Enabled = true;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				btnSave.Enabled = false;
				btnNew.Enabled = true;
				grdDtlRecords.Enabled = true;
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

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		try
		{
			if (dtpStartDate.Checked & dtpLastDate.Checked)
			{
				text = " tblRequisitionRequest.ro_date >= '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd") + " 12:00:00 AM' and tblRequisitionRequest.ro_date <= '" + dtpLastDate.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM' and";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtRefNoSearch.Text, "", TextCompare: false) != 0)
			{
				text = text + " tblRequisitionRequest.ro_ref_no = '" + txtRefNoSearch.Text + "' and";
			}
			text = text + " tblRequisitionRequest.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			DataTable all = new RequisitionRequestDAL().GetAll(text);
			if (all != null && all.Rows.Count > 0)
			{
				foreach (DataRow row in all.Rows)
				{
					string commandText = "select ENGL_US from cboTableCollection where cboTableName='cboRequisitonSource' and cboID=" + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Requisition Source"])));
					row["Requisition Source"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				}
			}
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
		if (CheckZeroQty() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
		{
			return false;
		}
		if (rdoMissedSaleItems.Checked)
		{
			FillModel("MissedSale");
		}
		else
		{
			FillModel();
		}
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	private bool CheckZeroQty()
	{
		bool result = default(bool);
		try
		{
			if (grdDtlRecords.RecordCount > 0)
			{
				grdDtlRecords.MoveFirst();
			}
			int recordCount = grdDtlRecords.RecordCount;
			int num = 0;
			while (true)
			{
				int num2 = num;
				int num3 = recordCount;
				if (num2 > num3)
				{
					break;
				}
				if (rdoMissedSaleItems.Checked)
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4))) == 0.0)
					{
						result = true;
						return result;
					}
				}
				else if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(22))) == 0.0)
				{
					result = true;
					return result;
				}
				grdDtlRecords.MoveNext();
				num = checked(num + 1);
			}
			result = false;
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			if (rdoMissedSaleItems.Checked)
			{
				btn_GenerateOrder.Enabled = true;
				uiCtrlProductCode.Enabled = true;
				btnCriteriaLoader.Enabled = true;
				rdo_None.Enabled = true;
				rdoMax.Enabled = true;
				rdoMin.Enabled = true;
				rdoOptimal.Enabled = true;
			}
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			btnSave.Enabled = true;
			btnNew.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
			Mode = 0;
			grdDtlRecords.DataSource = null;
			grdDtlRecords.Enabled = true;
			txtRefNo.Text = string.Empty;
			dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			uiCtrlProductCode.Text = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableMissedSaleRecording").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				rdoMissedSaleItems.Checked = true;
			}
			else
			{
				rdo_None.Checked = true;
			}
			string text = "";
			txtRefNo.Text = text;
			txtRefNo.Enabled = false;
			gboxLevel.Enabled = true;
			if (mobjControlList["EnableInventoryLevel"] == null)
			{
				rdoMin.Enabled = false;
				rdoMax.Enabled = false;
				rdoOptimal.Enabled = false;
				btnCriteriaLoader.Enabled = false;
				uiCtrlProductCode.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "UpdateMode", TextCompare: false) == 0)
			{
				uiCtrlProductCode.Enabled = false;
				btnCriteriaLoader.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "NewMode", TextCompare: false) == 0)
			{
				uiCtrlProductCode.Enabled = true;
				btnCriteriaLoader.Enabled = true;
				TabRequisitionRequest.SelectedTab = TabPgRequisitionRequest;
			}
			chkMissedSales.Checked = false;
			dtpMissedSalesDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpMissedSalesDate.Enabled = false;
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
		btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCriteriaLoader.ImageKey = "OpenPopUP";
		btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnExecute.ImageKey = "Eexecute";
		btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCancelSearch.ImageKey = "Exit";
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (rdoMissedSaleItems.Checked)
			{
				rdo_None.Checked = true;
				rdoMissedSaleItems.Checked = false;
			}
			GetDetailRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecords(string Condition = "")
	{
		int num = 6;
		try
		{
			DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				DataRow[] array = dataTable.Select("[Product Item ID] = " + Conversions.ToString(uiCtrlProductCode.ProductItemID));
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					if (dataRow != null)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							num = (int)ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("This product is already entered. Current quantity: ", dataRow[22]), ""), "\r\n"), " Do you want to add quantity?")), MessageBoxDefaultButton.Button1);
						}
						if (num == 6)
						{
							dataRow[22] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[22], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
							dataTable.AcceptChanges();
							grdDtlRecords.DataSource = dataTable;
							grdDtlRecords.Row = dataTable.Rows.IndexOf(dataRow);
						}
						return;
					}
				}
			}
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMin.Checked, "min_level", "None"))))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable detail = GetDetail(shopID, uiCtrlProductCode.ProductItemID, strLevelType, fromdate, todate, "", Shopids);
			detail.Columns.Add("ST_amnt", typeof(string));
			detail.Columns.Add("Total_St_Amnt", typeof(string));
			detail.Columns.Add("Tax_At_Retail_Price", typeof(string));
			detail.Columns.Add("ValueAtRetail", typeof(double)).Expression = "[Product Price] * [Order Qty] ";
			detail.AcceptChanges();
			DataTable dataTable2 = new DataTable();
			checked
			{
				if (grdDtlRecords.RecordCount == 0)
				{
					DataTable dataTable3 = detail.Clone();
					if (true)
					{
						dataTable3.Columns["Order Qty"].DataType = typeof(decimal);
						foreach (DataRow row in detail.Rows)
						{
							dataTable3.ImportRow(row);
						}
					}
					grdDtlRecords.DataSource = dataTable3;
				}
				else
				{
					dataTable2 = (DataTable)grdDtlRecords.DataSource;
					if (detail.Rows.Count > 0)
					{
						dataTable2.ImportRow(detail.Rows[0]);
						if (btnNew.Enabled)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[0][22], 0, TextCompare: false))
							{
								dataTable2.Rows[dataTable2.Rows.Count - 1][22] = 0;
							}
							else
							{
								dataTable2.Rows[dataTable2.Rows.Count - 1][22] = Math.Ceiling(uiCtrlProductCode.Qty);
							}
						}
					}
					if (Mode == 1)
					{
						if (!dataTable2.Columns.Contains(detail.Columns[6].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[6].ColumnName, detail.Columns[6].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[6].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[6].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[21].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[21].ColumnName, detail.Columns[21].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[21].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[21].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[12].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[12].ColumnName, detail.Columns[12].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[12].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[12].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[17].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[17].ColumnName, detail.Columns[17].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[17].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[17].ColumnName]);
					}
					if (dataTable2 == null)
					{
						grdDtlRecords.DataSource = detail;
					}
					else
					{
						grdDtlRecords.DataSource = dataTable2;
					}
				}
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				if (grdDtlRecords.RecordCount > 1)
				{
					grdDtlRecords.MoveLast();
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

	public void ApplyDetailGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdDtlRecords.RootTable.Columns[7].Visible = false;
				grdDtlRecords.RootTable.Columns[8].Visible = false;
				grdDtlRecords.RootTable.Columns[12].Visible = false;
				grdDtlRecords.RootTable.Columns[7].Visible = false;
				grdDtlRecords.RootTable.Columns[6].Visible = false;
				grdDtlRecords.RootTable.Columns[13].Visible = false;
				grdDtlRecords.RootTable.Columns[14].Caption = "Current Stock";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToUpper(), "EDIT", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[14].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[14].Visible = true;
				}
				grdDtlRecords.RootTable.Columns[15].Visible = false;
				grdDtlRecords.RootTable.Columns[16].Visible = false;
				try
				{
					grdDtlRecords.RootTable.Columns[17].Visible = chkValue.Checked;
					grdDtlRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDtlRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
					grdDtlRecords.RootTable.Columns[37].Visible = chkValue.Checked;
					grdDtlRecords.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDtlRecords.RootTable.Columns[37].TextAlignment = TextAlignment.Far;
					grdDtlRecords.RootTable.Columns[37].AggregateFunction = AggregateFunction.Sum;
					grdDtlRecords.RootTable.Columns[37].Position = grdDtlRecords.RootTable.Columns[22].Position + 1;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				grdDtlRecords.RootTable.Columns[18].Visible = false;
				grdDtlRecords.RootTable.Columns[23].Visible = false;
				grdDtlRecords.RootTable.Columns[31].Visible = false;
				grdDtlRecords.RootTable.Columns[21].Visible = true;
				grdDtlRecords.RootTable.Columns[32].Visible = false;
				grdDtlRecords.RootTable.Columns[33].Visible = false;
				grdDtlRecords.RootTable.Columns[34].Visible = false;
				grdDtlRecords.RootTable.Columns[35].Visible = false;
				grdDtlRecords.RootTable.Columns[36].Visible = false;
				grdDtlRecords.RootTable.Columns[0].Visible = false;
				grdDtlRecords.RootTable.Columns[1].FormatString = "";
				grdDtlRecords.RootTable.Columns[1].Visible = false;
				grdDtlRecords.RootTable.Columns[6].FormatString = "";
				grdDtlRecords.RootTable.Columns[6].Visible = false;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].Visible = false;
				grdDtlRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].Visible = false;
				grdDtlRecords.RootTable.Columns[30].Width = 150;
				grdDtlRecords.RootTable.Columns[3].Visible = true;
				grdDtlRecords.RootTable.Columns[4].Visible = false;
				grdDtlRecords.RootTable.Columns[5].Visible = false;
				grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[23].Visible = false;
				grdDtlRecords.RootTable.Columns[24].Visible = false;
				grdDtlRecords.RootTable.Columns[25].Visible = false;
				grdDtlRecords.RootTable.Columns[26].Visible = false;
				grdDtlRecords.RootTable.Columns[27].Visible = false;
				grdDtlRecords.RootTable.Columns[28].Visible = false;
				grdDtlRecords.RootTable.Columns[29].Visible = false;
				grdDtlRecords.RootTable.Columns[19].Visible = true;
				grdDtlRecords.RootTable.Columns[20].Visible = true;
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[2].Width = 130;
				grdDtlRecords.RootTable.Columns[3].Width = 220;
				grdDtlRecords.RootTable.Columns[4].Width = 60;
				grdDtlRecords.RootTable.Columns[5].Width = 75;
				grdDtlRecords.RootTable.Columns[6].Width = 60;
				grdDtlRecords.RootTable.Columns[7].Width = 60;
				grdDtlRecords.RootTable.Columns[13].Width = 60;
				grdDtlRecords.RootTable.Columns[14].Width = 100;
				grdDtlRecords.RootTable.Columns[30].MaxLength = 150;
				grdDtlRecords.RootTable.Columns[23].Width = 60;
				grdDtlRecords.RootTable.Columns[5].Selectable = true;
				grdDtlRecords.RootTable.Columns[13].Selectable = true;
				grdDtlRecords.RootTable.Columns[2].Selectable = true;
				grdDtlRecords.RootTable.Columns[1].Selectable = false;
				grdDtlRecords.RootTable.Columns[3].Selectable = true;
				grdDtlRecords.RootTable.Columns[12].Selectable = false;
				grdDtlRecords.RootTable.Columns[17].Selectable = false;
				grdDtlRecords.RootTable.Columns[7].Selectable = false;
				grdDtlRecords.RootTable.Columns[8].Selectable = false;
				grdDtlRecords.RootTable.Columns[4].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[23].Selectable = true;
				grdDtlRecords.RootTable.Columns[22].Selectable = true;
				grdDtlRecords.RootTable.Columns[30].Selectable = true;
				grdDtlRecords.RootTable.Columns[30].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[21].Caption = "Purchase Conv Factor";
				grdDtlRecords.RootTable.Columns[21].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[20].Selectable = true;
				grdDtlRecords.RootTable.Columns[20].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[7].Selectable = false;
				grdDtlRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.FilterMode = FilterMode.Automatic;
				grdDtlRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[22].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[21].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[19].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[20].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[23].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[30].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[13].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns.Add("Delete", ColumnType.Text);
				grdDtlRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.RootTable.Columns[38].Selectable = true;
				grdDtlRecords.RootTable.Columns[38].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdDtlRecords.RootTable.Columns[38].ButtonText = "Delete";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				try
				{
					grdDtlRecords.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				grdDtlRecords.RootTable.Columns["Delete"].FilterEditType = FilterEditType.NoEdit;
				grdDtlRecords.RootTable.Columns[9].Visible = false;
				grdDtlRecords.RootTable.Columns[11].Visible = false;
				grdDtlRecords.RootTable.Columns[10].Visible = false;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDtlRecords.Name, grdDtlRecords);
				grdDtlRecords.RootTable.Columns[4].Visible = false;
				grdDtlRecords.RootTable.Columns[5].Visible = false;
				grdDtlRecords.RootTable.Columns[7].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				foreach (GridEXColumn column in grdDtlRecords.RootTable.Columns)
				{
					if (column.Index < 39)
					{
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "edit", TextCompare: false) != 0)
				{
					return;
				}
				int num = 0;
				int num2 = grdDtlRecords.RootTable.Columns.Count - 1;
				num = 0;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[num].CellStyle.BackColor = Color.White;
					num++;
				}
				grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = false;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void TabPgPurchaseOrder_Click(object sender, EventArgs e)
	{
	}

	private void Panel1_Paint(object sender, PaintEventArgs e)
	{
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
			throw ex2;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if ((DataTable)grdDtlRecords.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please Select any product.");
				return;
			}
			if (grdDtlRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				return;
			}
			if (rdoMissedSaleItems.Checked)
			{
				if (Conversion.Val(grdDtlRecords.GetTotalRow().Cells[4].Text) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Quantity can't be zero.");
					txtRefNo.Focus();
					return;
				}
			}
			else if (Conversion.Val(grdDtlRecords.GetTotalRow().Cells[22].Text) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Quantity can't be zero.");
				txtRefNo.Focus();
				return;
			}
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				return;
			}
			if (mobjModel.RequisitionRequestDetail.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Quantity can't be zero.");
				txtRefNo.Focus();
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Saving....");
				if (new RequisitionRequestDAL().Add(mobjModel))
				{
					ReSetControls(Conversions.ToString(0));
					GetAllRecords();
					ModUtlGlobalFunctions.EndProgressBar();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtRefNo.Focus();
			}
			else
			{
				txtRefNo.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new RequisitionRequest();
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				RequisitionRequest requisitionRequest = mobjModel;
				requisitionRequest.ro_id = 0;
				requisitionRequest.ro_date = Conversions.ToDate(Conversions.ToString(dtpIssueDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				requisitionRequest.rq_status = "Open";
				requisitionRequest.approved_status = "Awaited";
				requisitionRequest.comments = "";
				requisitionRequest.ro_ref_no = txtRefNo.Text;
				requisitionRequest.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				requisitionRequest.UserId = ModUtlVariables.gObjUserInfo.UserID;
				requisitionRequest.is_consolidate_by = "";
				requisitionRequest.is_consolidate = false;
				requisitionRequest.ro_inv_level = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "Max", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMin.Checked, "Min", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMissedSaleItems.Checked, "Sale", "None"))))))));
				if (rdoMin.Checked)
				{
					requisitionRequest.RequisitonSource = "1";
				}
				else if (rdoOptimal.Checked)
				{
					requisitionRequest.RequisitonSource = "2";
				}
				else if (rdoMax.Checked)
				{
					requisitionRequest.RequisitonSource = "3";
				}
				else if (rdoMissedSaleItems.Checked)
				{
					requisitionRequest.RequisitonSource = "4";
				}
				else
				{
					requisitionRequest.RequisitonSource = "5";
				}
				int num = grdDtlRecords.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((grdDtlRecords.GetRow(num2).RowType != RowType.GroupHeader && grdDtlRecords.GetRow(num2).RowType != RowType.GroupFooter) ? true : false)
					{
						grdDtlRecords.Row = num2;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "MissedSale", TextCompare: false) == 0)
						{
							if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4))) == 0.0)
							{
								goto IL_049d;
							}
						}
						else if ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(22))) == 0.0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0))
						{
							goto IL_049d;
						}
						requisitionRequest.RoDetail = new RequisitionRequestDetail();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "MissedSale", TextCompare: false) == 0)
						{
							requisitionRequest.RoDetail.missed_sale_id = Convert.ToInt32(grdDtlRecords.GetValue(7).ToString());
							requisitionRequest.RoDetail.product_item_id = Convert.ToInt32(grdDtlRecords.GetValue(0).ToString());
						}
						else
						{
							requisitionRequest.RoDetail.product_item_id = Convert.ToInt32(grdDtlRecords.GetValue(1).ToString());
						}
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "MissedSale", TextCompare: false) == 0)
							{
								requisitionRequest.RoDetail.row_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4)));
							}
							else
							{
								requisitionRequest.RoDetail.row_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(22)));
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								requisitionRequest.RoDetail.row_qty = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						requisitionRequest.RoDetail.approved_qty = requisitionRequest.RoDetail.row_qty;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "MissedSale", TextCompare: false) == 0)
						{
							requisitionRequest.RoDetail.comments = grdDtlRecords.GetValue(6).ToString();
						}
						else
						{
							requisitionRequest.RoDetail.comments = grdDtlRecords.GetValue(30).ToString();
						}
						requisitionRequest.RoDetail.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						requisitionRequest.RequisitionRequestDetail.Add(requisitionRequest.RoDetail);
						requisitionRequest.RoDetail.ro_detail_id = 0;
					}
					goto IL_049d;
					IL_049d:
					num2++;
				}
				requisitionRequest = null;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void GroupBox1_Enter(object sender, EventArgs e)
	{
	}

	private void frmRequisitionRequest_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		ReSetControls();
		SetButtonImages();
		bool result = false;
		try
		{
			bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		chkHoldProduct.Checked = result;
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		try
		{
			GetAllRecords();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRequisitionRequest_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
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
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Order Requisition");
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

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			if (rdoMissedSaleItems.Checked)
			{
				rdo_None.Checked = true;
				rdoMissedSaleItems.Checked = false;
			}
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void AddProductsToGrid(DataTable dt)
	{
		checked
		{
			try
			{
				int num = 0;
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				if (dataTable == null)
				{
					dataTable = new DataTable();
					DataColumn column = new DataColumn("PrdItemID", typeof(string));
					dataTable.Columns.Add(column);
					DataColumn column2 = new DataColumn("PrdCode", typeof(string));
					dataTable.Columns.Add(column2);
					DataColumn column3 = new DataColumn("PrdName", typeof(string));
					dataTable.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Delete", typeof(string));
					dataTable.Columns.Add(column4);
				}
				int num2 = dt.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("PrdItemID=", dt.Rows[num3][0]), "")));
						if (array.Length > 0)
						{
							goto IL_01bb;
						}
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["PrdName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][2]);
					dataRow["PrdItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][0]);
					dataRow["PrdCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][1]);
					dataTable.Rows.Add(dataRow);
					goto IL_01bb;
					IL_01bb:
					num3++;
				}
				grdDtlRecords.DataSource = null;
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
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

	private void btn_GenerateOrder_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				grpSearchLoader.Visible = false;
				Button button = (Button)sender;
				ModUtlGlobalFunctions.ShowProgressBar("Loading Data.......", this);
				DataTable dataTable = default(DataTable);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExecute.Name, TextCompare: false) == 0)
				{
					Application.DoEvents();
					if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
					{
						UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
					}
					object waitCursor = Cursors.WaitCursor;
					string strSql = "SELECT     tblDefProductPrice.product_item_id AS [Product Item ID]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
					dataTable = new DAL.DALReports().GetDataTable(strSql);
					if (dataTable.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.EndProgressBar(this);
						ModUtlGlobalFunctions.ShowInformationMessage("No data found");
						return;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_GenerateOrder.Name, TextCompare: false) == 0)
				{
					if (rdoMissedSaleItems.Checked)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableMissedSaleRecording").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							string text = "select tblMissedSale.Product_Item_ID as [Product Item ID], tbldefproducts.item_name as [Product Name],  tbldefproducts.product_code as [Product Code], tbldefProductPrice.Product_Price [Retail Price],  tblMissedSale.Missed_Qty as [Order Qty], tbldefProductPrice.Product_Price * tblMissedSale.Missed_Qty as [Value at Retail] ,   tblMissedSale.Remarks as [Comments], tblMissedSale.MissedSaleId as [Missed Sale Id]  , SUM(tblShopProductInventory.quantity) AS Quantity FROM  tbldefproducts inner join tblproductItem on tbldefproducts.product_id=tblproductItem.Product_ID inner join tblMissedSale on tblproductitem.product_item_id = tblMissedSale.product_item_id inner join tbldefProductPrice on tblMissedSale.product_item_id = tblDefProductPrice.product_item_id  left outer join tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  where tblMissedSale.Shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and tblMissedSale.Requisition_id is NULL and tbldefProductPrice.End_Date is null ";
							if (chkMissedSales.Checked)
							{
								text = text + " AND (Entered_Date>='" + dtpMissedSalesDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND Entered_Date<='" + dtpMissedSalesDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59')";
							}
							text += "group by tblMissedSale.Product_Item_ID , tblDefProducts.item_name , tblDefProducts.Product_code, tblDefProductPrice.product_price , tblMissedSale.Missed_Qty, tblMissedSale.Remarks , tblMissedSale.MissedSaleId ";
							DataTable dataTable2 = new DAL.DALReports().GetDataTable(text.ToString());
							grdDtlRecords.DataSource = null;
							if (dataTable2.Rows.Count > 0)
							{
								dataTable2.Columns[5].Expression = "[Order Qty] * [Retail Price] ";
								grdDtlRecords.DataSource = dataTable2;
								grdDtlRecords.RetrieveStructure();
								ApplyGridSettings("MissedSaleItems");
								btn_GenerateOrder.Enabled = true;
								uiCtrlProductCode.Enabled = false;
								btnCriteriaLoader.Enabled = false;
								rdo_None.Enabled = false;
								rdoMax.Enabled = false;
								rdoMin.Enabled = false;
								rdoOptimal.Enabled = false;
								btnNew.Enabled = true;
								ModUtlGlobalFunctions.EndProgressBar(this);
							}
							else
							{
								ModUtlGlobalFunctions.EndProgressBar(this);
								ModUtlGlobalFunctions.ShowInformationMessage("No data found");
							}
						}
						else
						{
							ModUtlGlobalFunctions.EndProgressBar(this);
							ModUtlGlobalFunctions.ShowInformationMessage("Missed Sale Recording isn't enaled.");
						}
						return;
					}
					dataTable = (DataTable)grdDtlRecords.DataSource;
					if (dataTable == null)
					{
						ModUtlGlobalFunctions.EndProgressBar(this);
						ModUtlGlobalFunctions.ShowInformationMessage("No data found");
						return;
					}
					dataTable.AcceptChanges();
					if (dataTable.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No data found");
						return;
					}
				}
				grdDtlRecords.DataSource = null;
				DataTable poDetail = GetPoDetail(dataTable, isLoadProductEnable);
				poDetail.Columns["Purchase Factor"].SetOrdinal(poDetail.Columns.IndexOf("Order Qty"));
				poDetail.Columns.Add("LooseUnitQty", typeof(string)).SetOrdinal(poDetail.Columns.IndexOf("Purchase Factor"));
				poDetail.Columns.Add("PackQty", typeof(string)).SetOrdinal(poDetail.Columns.IndexOf("LooseUnitQty"));
				poDetail.Columns.Add("ValueAtRetail", typeof(double)).Expression = "[Product Price] * [Order Qty] ";
				int num = poDetail.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					poDetail.Rows[num2]["PackQty"] = 0;
					poDetail.Rows[num2]["LooseUnitQty"] = 0;
					num2++;
				}
				poDetail.AcceptChanges();
				grdDtlRecords.DataSource = poDetail;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				Cursor = Cursors.Arrow;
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
	}

	private DataTable GetPoDetail(DataTable dt, bool isLoadProduct, bool isPOSession = false)
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = new PurchaseOrderDAL().GetProductInformation(Group: true);
			DataTable dataTable3 = dt.Copy();
			dataSet.Tables.Add(dataTable3);
			dataSet.Tables.Add(dataTable);
			dataTable2 = dataTable.Clone();
			DataRelation relation = dataSet.Relations.Add("Relation", dataTable3.Columns["Product Item ID"], dataTable.Columns["Product Item ID"], createConstraints: false);
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				if (true)
				{
					DataRow[] childRows = row2.GetChildRows(relation);
					foreach (DataRow row in childRows)
					{
						dataTable2.ImportRow(row);
					}
				}
			}
			dataSet.Relations.Remove("Relation");
			DataTable storeInventory = new PurchaseOrderDAL().GetStoreInventory(shopID);
			DataTable sTRIntQTY = new PurchaseOrderDAL().GetSTRIntQTY(shopID);
			DataTable inventoryLevel = new PurchaseOrderDAL().GetInventoryLevel(strLevelType, shopID);
			DataTable weightedProductPrice = new PurchaseOrderDAL().GetWeightedProductPrice(shopID);
			DataTable pOInterQty = new PurchaseOrderDAL().GetPOInterQty(shopID);
			storeInventory?.Constraints.Add("StoreInv", storeInventory.Columns["Product_Item_ID"], primaryKey: true);
			sTRIntQTY?.Constraints.Add("STRInt", sTRIntQTY.Columns["Product_Item_ID"], primaryKey: true);
			inventoryLevel?.Constraints.Add("Invlevel", inventoryLevel.Columns["Product_Item_ID"], primaryKey: true);
			DataTable dataTable4 = default(DataTable);
			dataTable4?.Constraints.Add("SaleQty", dataTable4.Columns["Product_Item_ID"], primaryKey: true);
			pOInterQty?.Constraints.Add("POInt", pOInterQty.Columns["Product_Item_ID"], primaryKey: true);
			if (isPOSession)
			{
				dataTable3.Constraints.Add("POSession", dataTable3.Columns["Product Item ID"], primaryKey: true);
			}
			foreach (DataRow row3 in dataTable2.Rows)
			{
				if (sTRIntQTY != null)
				{
					DataRow dataRow3 = sTRIntQTY.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["STR Intransit"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (storeInventory != null)
				{
					DataRow dataRow3 = storeInventory.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Shop Inv"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (inventoryLevel != null)
				{
					DataRow dataRow3 = inventoryLevel.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Inv Level"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (weightedProductPrice != null)
				{
					DataRow[] array = weightedProductPrice.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id = ", row3["Product Item ID"])));
					DataRow dataRow3 = array[0];
					if (dataRow3 != null)
					{
						row3["Unit Rate"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
						row3["ProductNRate"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Sales Tax"])), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1]))));
					}
				}
				if (pOInterQty != null)
				{
					DataRow dataRow3 = pOInterQty.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["PO Intransit"] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
					}
				}
				if (isPOSession)
				{
					if ((dataTable3 != null && dataTable3.Rows.Count > 0) ? true : false)
					{
						DataRow dataRow3 = dataTable3.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
						if (dataRow3 != null)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Quantity"]);
						}
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
				}
				else
				{
					row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
			}
			dataTable2.Columns["Amount"].Expression = "isnull([Order Qty],0) * isnull([Unit Rate],0)";
			dataTable2.Columns["Margin%"].Expression = " iif([Product Price] = 0, 0,(((isnull([Product Price],0) * isnull([Purchase factor],1)) - isnull([Unit Rate],0)) / (isnull([Product Price],0)*isnull([Purchase Factor],1))) * 100)";
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		if ((e.Column.Index == 19) | (e.Column.Index == 20))
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))))
			{
				grdDtlRecords.SetValue(19, 0);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(20))))
			{
				grdDtlRecords.SetValue(20, 0);
			}
			grdDtlRecords.SetValue(22, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(21)), grdDtlRecords.GetValue(20)));
		}
		grdDtlRecords.Refresh();
		grdDtlRecords.UpdateData();
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdDtlRecords.Delete();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			TabRequisitionRequest.SelectedIndex = 0;
			ReSetControls("UpdateMode");
			int num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Text);
			int num2 = Conversions.ToInteger(grdAllRecords.GetRow().Cells[4].Text);
			string text = grdAllRecords.GetRow().Cells[1].Text;
			dtpIssueDate.Value = Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Text);
			txtRefNo.Text = text;
			string text2 = "select  tblRequisitionRequestDetail.ro_detail_id As [RODetailID],tblRequisitionRequestDetail.product_item_id  AS [Product Item ID],tbldefProducts.Product_code As ProductCode,tbldefProducts.item_name As ProductName, 'size' As Size,'color' As Color,  'single' As ProductUnit, 0 As UnitRate,0 As SalesTax, 0 as DiscPercent, 0 as DiscValue, 0 as DisctTotal, 0 As ProductNRate,0 As Inventorylevel,0 As StoreInventory,0 As POInTransitQty,0 As StrInTransitQty,tbldefProductPrice.Product_Price As ProductPrice,0 As MarginPercent,0 As PackQty,0 As LooseUnitQty, CASE tblDefProducts.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tblDefProducts.Pur_Con_factor END As [PurchaseFactor], tblRequisitionRequestDetail.row_qty  AS [OrderQty] ,0 As Amount ,  0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], tblRequisitionRequestDetail.comments AS [Comments],0 As Manufacturer,0 As SupplierCode,0 As SupplierID FROM  tblRequisitionRequestDetail  inner join tblProductItem On tblProductItem.Product_Item_ID = tblRequisitionRequestDetail.product_item_id  Inner join tbldefProductPrice on tbldefProductPrice.Product_Item_ID = tblRequisitionRequestDetail.Product_Item_ID  inner join tbldefProducts on   tblProductItem.product_id = tbldefProducts.product_Id Where ro_id=" + Conversions.ToString(num) + "and shop_id=" + Conversions.ToString(num2) + "  and  tbldefProductPrice.End_date is null";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text2.ToString());
			dataTable.Columns.Add("ST_Amount");
			dataTable.Columns.Add("TotalStAmount");
			dataTable.Columns.Add("TaxAtRetailprice");
			dataTable.Columns.Add("ValueAtRetail", typeof(double)).Expression = "[ProductPrice] * [OrderQty] ";
			double num3 = 1.0;
			int num4 = checked(dataTable.Rows.Count - 1);
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				num3 = Conversions.ToDouble(dataTable.Rows[num5]["OrderQty"]);
				double num8 = Conversions.ToDouble(dataTable.Rows[num5]["PurchaseFactor"]);
				double num9 = checked((long)Math.Round(num3)) / checked((long)Math.Round(num8));
				double num10 = num3 % num8;
				dataTable.Rows[num5]["PackQty"] = num9;
				dataTable.Rows[num5]["LooseUnitQty"] = num10;
				num5 = checked(num5 + 1);
			}
			dataTable.AcceptChanges();
			grdDtlRecords.DataSource = null;
			grdDtlRecords.DataSource = dataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Max", TextCompare: false) == 0)
			{
				rdoMax.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Min", TextCompare: false) == 0)
			{
				rdoMin.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "opt", TextCompare: false) == 0)
			{
				rdoOptimal.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Sale", TextCompare: false) == 0)
			{
				rdoMissedSaleItems.Checked = true;
			}
			else
			{
				rdo_None.Checked = true;
			}
			gboxLevel.Enabled = false;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings("edit");
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls("NewMode");
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtRefNo_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtRefNo.Text.Trim()))
			{
				txtRefNo.Text = "";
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

	private void txtRefNoSearch_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtRefNoSearch.Text.Trim()))
			{
				txtRefNoSearch.Text = "";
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void TabRequisitionRequest_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabRequisitionRequest.SelectedIndex == 0)
			{
				btnLast.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnSave.Enabled = true;
			}
			else
			{
				btnLast.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnFirst.Enabled = true;
				btnSave.Enabled = false;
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

	public DataTable GetDetail(int ShopID, int Product_Item_ID, string strLevelType, DateTime FromDate, DateTime Todate, string strCondition = "", string ShopIDs = "", bool Group = false)
	{
		double num = 1.0;
		try
		{
			string strSql = "SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				num = Conversions.ToDouble(dataRow[0]);
			}
			strSql = " SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)));
			num2 /= num;
			double num3 = Conversions.ToDouble(new PurchaseOrderDAL().GetInTransitQty(Product_Item_ID, ShopID));
			strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrItems.Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num4 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
			num4 /= num;
			double num5 = default(double);
			double num6 = default(double);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: false) != 0) ? true : false)
			{
				strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve  FROM tblDefProductInvLevelNBlock  WHERE  (shop_id = " + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
				num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				num5 /= num;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: false) == 0)
			{
				strSql = " SELECT     SUM(tblSalesLineItems.qty) FROM         tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  Where tblSales.shop_id in (" + ShopIDs + ") and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(Todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "' and  tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ";
				num6 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)))) ? Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null))) : 0.0);
			}
			int num7 = 0;
			strSql = "SELECT     Gross_Unit_Price FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Batch_type = 'Purchase') and Shop_ID =" + Conversions.ToString(ShopID) + " )  and (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Shop_ID = " + Conversions.ToString(ShopID);
			double num8 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)))) ? Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)) : 0.0);
			if (num8 == 0.0)
			{
				num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ORDER BY po_detail_id DESC") : ("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (Shop_id = " + Conversions.ToString(ShopID) + ")  ORDER BY po_detail_id DESC"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
				if (num8 == 0.0)
				{
					num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ") : ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
				}
			}
			double num9 = ((num2 >= 0.0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: false) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: false) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? (num5 - (num2 + num3 + num4)) : Math.Ceiling(num5 - (num2 + num3 + num4))))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: false) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: false) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? (num5 - (num3 + num4)) : Math.Ceiling(num5 - (num3 + num4))))));
			if (num9 < 0.0)
			{
				num9 = 0.0;
			}
			int num10 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? global::Utility.Utility.gintQtyRound : 0);
			strSql = "SELECT     TOP 100 PERCENT 0 AS [PODetailID],tblProductItem.Product_Item_ID AS [Product Item ID], ";
			strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) != 0) ? (strSql + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (strSql + " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], "));
			strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], ", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax / 100, 0) AS [Sales Tax],  "), " CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscPerc, CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscValue, CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscTotal, "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%],0 as [PackQty], 0 as [LooseUnitQty], CASE tblDefProducts.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Conv Factor], CONVERT( NUMERIC(20,"), num10), "),"), num9), ")   As [Order Qty], CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] ,  0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty],'' AS Comments, cboProductGender.field_name as Manufaturer, "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]   "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], ", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax / 100, 0) AS [Sales Tax],  "), " CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscPerc, CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscValue, CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As DiscTotal, "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price * "), global::Utility.Utility.gBaseCurrency), " AS [Product Price], 0.0 as [Margin%], 0 as [PackQty], 0 as [LooseUnitQty], CASE tblDefProducts.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Conv Factor], CONVERT( NUMERIC(20,"), num10), "),"), num9), ") As [Order Qty],CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] ,  0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty],'' AS Comments,cboProductGender.field_name as Manufaturer, "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID] "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["Amount"].Expression = "isnull([Order Qty],0) * isnull([Unit Rate],0) ";
			dataTable.Columns["Margin%"].Expression = " iif([Product Price] = 0, 0,(((isnull([Product Price],0)*isnull([Purchase Conv Factor],1)) - isnull([Unit Rate],0)) / (isnull([Product Price],0)*isnull([Purchase Conv Factor],1))) * 100)";
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private void rdoMissedSaleItems_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoMissedSaleItems.Checked)
			{
				dtpMissedSalesDate.Visible = true;
				chkMissedSales.Visible = true;
			}
			else
			{
				dtpMissedSalesDate.Visible = false;
				chkMissedSales.Visible = false;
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

	private void chkMissedSales_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkMissedSales.Checked)
			{
				dtpMissedSalesDate.Enabled = true;
				dtpIssueDate.Enabled = false;
			}
			else
			{
				dtpMissedSalesDate.Enabled = false;
				dtpIssueDate.Enabled = true;
				dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void dtpMissedSalesDate_ValueChanged(object sender, EventArgs e)
	{
		dtpIssueDate.Value = dtpMissedSalesDate.Value;
	}

	private void rdoMin_CheckedChanged(object sender, EventArgs e)
	{
		dtpIssueDate.Enabled = true;
		dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		chkMissedSales.Checked = false;
	}

	private void rdoOptimal_CheckedChanged(object sender, EventArgs e)
	{
		dtpIssueDate.Enabled = true;
		dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		chkMissedSales.Checked = false;
	}

	private void rdoMax_CheckedChanged(object sender, EventArgs e)
	{
		dtpIssueDate.Enabled = true;
		dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		chkMissedSales.Checked = false;
	}

	private void rdo_None_CheckedChanged(object sender, EventArgs e)
	{
		dtpIssueDate.Enabled = true;
		dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		chkMissedSales.Checked = false;
	}

	private void chkValue_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoMissedSaleItems.Checked)
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords.RootTable.Columns[5].Visible = chkValue.Checked;
					grdDtlRecords.RootTable.Columns[3].Visible = chkValue.Checked;
				}
				return;
			}
			if (grdDtlRecords.RootTable.Columns.Contains(grdDtlRecords.RootTable.Columns[17]))
			{
				grdDtlRecords.RootTable.Columns[17].Visible = chkValue.Checked;
			}
			if (grdDtlRecords.RootTable.Columns.Contains(grdDtlRecords.RootTable.Columns[37]))
			{
				grdDtlRecords.RootTable.Columns[37].Visible = chkValue.Checked;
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
