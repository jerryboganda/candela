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
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRPO : Form, IGeneral
{
	private enum EnumAllGridPO
	{
		MRPOID,
		Shop,
		PoId,
		PODate,
		SupplierId,
		SupplierName,
		DeliveryDate,
		InvLevel,
		OrderQty,
		OrderValue,
		ShopQty,
		ShopValue,
		FinalQty,
		FinalValue,
		ChangeInValue,
		PoStatus,
		MPROStatus,
		RPOShopID,
		CreatedTime,
		POEditingHours
	}

	private enum EnumDtlGridPO
	{
		PODetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductUnit,
		UnitRate,
		SalesTax,
		DiscPercentage,
		DiscValue,
		DiscTotal,
		ProductNRate,
		Inventorylevel,
		StoreInventory,
		POInTransitQty,
		StrInTransitQty,
		ProductPrice,
		MarginPercent,
		OrderQty,
		Amount,
		ShopQty,
		ShopAmount,
		FinalQty,
		FinalAmount,
		Sampling,
		Scheme,
		FOC,
		TotalQty,
		TotalShopQty,
		TotalFinalQty,
		CostPrice,
		UnitQty,
		Manufacturer,
		PurchaseFactor,
		SupplierCode,
		SupplierID,
		ST_Amt,
		Total_ST_Amt,
		Tax_At_Retail_Price
	}

	private enum EnumMRPOGrid
	{
		MRPOID,
		MRPONO,
		MRPODate,
		InvLevel,
		Supplier,
		LineItem,
		Status,
		Process,
		ManualClose,
		SystemQty,
		ShopQty,
		FinalQty,
		SystemValue,
		ShopValue,
		FinalValue,
		ChangeInValue
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPurchaseOrder")]
	private TabControl _TabPurchaseOrder;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkShowTaxDetails")]
	private CheckBox _chkShowTaxDetails;

	[AccessedThroughProperty("chkFOC")]
	private CheckBox _chkFOC;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chk_Munfacturer")]
	private CheckBox _chk_Munfacturer;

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

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("UiCtrlSessions")]
	private uiCtrlSessions _UiCtrlSessions;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("btnAddProduct")]
	private Button _btnAddProduct;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("lblPONo")]
	private Label _lblPONo;

	[AccessedThroughProperty("txtPONo")]
	private TextBox _txtPONo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btn_Supp_Wise_Load_Products")]
	private Button _btn_Supp_Wise_Load_Products;

	[AccessedThroughProperty("btn_LoadProducts")]
	private Button _btn_LoadProducts;

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("gboxLevel")]
	private GroupBox _gboxLevel;

	[AccessedThroughProperty("rdo_AvgSalesBase")]
	private RadioButton _rdo_AvgSalesBase;

	[AccessedThroughProperty("btnAllShopInv")]
	private Button _btnAllShopInv;

	[AccessedThroughProperty("btn_GenerateOrder")]
	private Button _btn_GenerateOrder;

	[AccessedThroughProperty("rdo_None")]
	private RadioButton _rdo_None;

	[AccessedThroughProperty("rdo_Sale")]
	private RadioButton _rdo_Sale;

	[AccessedThroughProperty("rdoMax")]
	private RadioButton _rdoMax;

	[AccessedThroughProperty("rdoMin")]
	private RadioButton _rdoMin;

	[AccessedThroughProperty("rdoOptimal")]
	private RadioButton _rdoOptimal;

	[AccessedThroughProperty("dtpDeliveryDate")]
	private DateTimePicker _dtpDeliveryDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblDeliveryDate")]
	private Label _lblDeliveryDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("lblhidden")]
	private Label _lblhidden;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtPOEditingHours")]
	private TextBox _txtPOEditingHours;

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

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("grdMRPO")]
	private GridEX _grdMRPO;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("rdoFinalized")]
	private RadioButton _rdoFinalized;

	[AccessedThroughProperty("rdoOpen")]
	private RadioButton _rdoOpen;

	[AccessedThroughProperty("rdoClosed")]
	private RadioButton _rdoClosed;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("dtpLastDate")]
	private DateTimePicker _dtpLastDate;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[AccessedThroughProperty("lblLastDate")]
	private Label _lblLastDate;

	[AccessedThroughProperty("chkRounding")]
	private CheckBox _chkRounding;

	[AccessedThroughProperty("btnCopyPOToShop")]
	private Button _btnCopyPOToShop;

	[AccessedThroughProperty("btnCopyShopToFinal")]
	private Button _btnCopyShopToFinal;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grdAGPO")]
	private GridEX _grdAGPO;

	[AccessedThroughProperty("chkSubtractWH")]
	private CheckBox _chkSubtractWH;

	[AccessedThroughProperty("chkAGPORounding")]
	private CheckBox _chkAGPORounding;

	private NameValueCollection mobjControlList;

	private RPO mobjModel;

	private PurchaseOrder mobjModelPO;

	private int intPkId;

	private int Mode;

	private bool EditableRatePo;

	private global::Utility.Utility.EnumDataMode LastMode;

	private DateTime fromdate;

	private DateTime todate;

	private string Shopids;

	private string ShopidsMinus;

	private bool isLoadProductEnable;

	private bool datalogentery;

	private Day WeekDay;

	private bool AvgSale;

	private double IncAvg;

	private int InventoryDays;

	private int SalesDays;

	private int time;

	private bool temp;

	private SMSConfigurationDAL objdall;

	private bool BlockedProductsforPO;

	private string isPOSession;

	private bool blnAllShopInv;

	private double dblTotalDiscount;

	private double dblTotalStAmount;

	private string POIDs;

	private int Percentage_alert;

	private decimal CurrentConsumedPO;

	private bool StrContainsZeroQty;

	private DataTable dtTemplates;

	private frmSelectShopDialogBox objDialogBOx;

	private List<int> lstQty;

	private string strProductItemIds;

	private DataTable dtProducts;

	internal virtual TabControl TabPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = TabPurchaseOrder_MouseDown;
			EventHandler value3 = TabPurchaseOrder_Click;
			TabControlCancelEventHandler value4 = TabPurchaseOrder_Selecting;
			TabControlEventHandler value5 = TabPurchaseOrder_Selected;
			if (_TabPurchaseOrder != null)
			{
				_TabPurchaseOrder.MouseDown -= value2;
				_TabPurchaseOrder.Click -= value3;
				_TabPurchaseOrder.Selecting -= value4;
				_TabPurchaseOrder.Selected -= value5;
			}
			_TabPurchaseOrder = value;
			if (_TabPurchaseOrder != null)
			{
				_TabPurchaseOrder.MouseDown += value2;
				_TabPurchaseOrder.Click += value3;
				_TabPurchaseOrder.Selecting += value4;
				_TabPurchaseOrder.Selected += value5;
			}
		}
	}

	internal virtual TabPage TabPgPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgPurchaseOrder_Click;
			if (_TabPgPurchaseOrder != null)
			{
				_TabPgPurchaseOrder.Click -= value2;
			}
			_TabPgPurchaseOrder = value;
			if (_TabPgPurchaseOrder != null)
			{
				_TabPgPurchaseOrder.Click += value2;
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
			EventHandler value2 = lstShopInfo_ParentChanged;
			EventHandler value3 = lstShopInfo_Validated;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.ParentChanged -= value2;
				_lstShopInfo.Validated -= value3;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.ParentChanged += value2;
				_lstShopInfo.Validated += value3;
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

	internal virtual CheckBox chkShowTaxDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowTaxDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowTaxDetails_CheckedChanged;
			if (_chkShowTaxDetails != null)
			{
				_chkShowTaxDetails.CheckedChanged -= value2;
			}
			_chkShowTaxDetails = value;
			if (_chkShowTaxDetails != null)
			{
				_chkShowTaxDetails.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkFOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFOC_CheckedChanged;
			if (_chkFOC != null)
			{
				_chkFOC.CheckedChanged -= value2;
			}
			_chkFOC = value;
			if (_chkFOC != null)
			{
				_chkFOC.CheckedChanged += value2;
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

	internal virtual CheckBox chk_Munfacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk_Munfacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chk_Munfacturer_CheckedChanged;
			if (_chk_Munfacturer != null)
			{
				_chk_Munfacturer.CheckedChanged -= value2;
			}
			_chk_Munfacturer = value;
			if (_chk_Munfacturer != null)
			{
				_chk_Munfacturer.CheckedChanged += value2;
			}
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
			EventHandler value2 = btnExecute_Click;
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
			RowActionEventHandler value2 = grdDtlRecords_RowDoubleClick;
			UpdatingCellEventHandler value3 = grdDtlRecords_UpdatingCell;
			EventHandler value4 = grdDtlRecords_SelectionChanged;
			ColumnActionEventHandler value5 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value6 = grdDtlRecords_CellUpdated;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick -= value2;
				_grdDtlRecords.UpdatingCell -= value3;
				_grdDtlRecords.SelectionChanged -= value4;
				_grdDtlRecords.ColumnButtonClick -= value5;
				_grdDtlRecords.CellUpdated -= value6;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick += value2;
				_grdDtlRecords.UpdatingCell += value3;
				_grdDtlRecords.SelectionChanged += value4;
				_grdDtlRecords.ColumnButtonClick += value5;
				_grdDtlRecords.CellUpdated += value6;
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

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
		}
	}

	internal virtual uiCtrlSessions UiCtrlSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlSessions.UpdateData obj = UiCtrlSessions_GetUpdatedData;
			if (_UiCtrlSessions != null)
			{
				_UiCtrlSessions.GetUpdatedData -= obj;
			}
			_UiCtrlSessions = value;
			if (_UiCtrlSessions != null)
			{
				_UiCtrlSessions.GetUpdatedData += obj;
			}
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

	internal virtual Button btnAddProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddProduct_Click;
			if (_btnAddProduct != null)
			{
				_btnAddProduct.Click -= value2;
			}
			_btnAddProduct = value;
			if (_btnAddProduct != null)
			{
				_btnAddProduct.Click += value2;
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
			EventHandler value2 = uiCtrlProductCode_Load;
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.Load -= value2;
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.Load += value2;
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkKeepFocus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkKeepFocus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkKeepFocus_CheckedChanged;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged -= value2;
			}
			_chkKeepFocus = value;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged += value2;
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

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual Label lblPONo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPONo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPONo = value;
		}
	}

	internal virtual TextBox txtPONo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPONo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPONo = value;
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

	internal virtual PictureBox PictureBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox2 = value;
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

	internal virtual Button btn_Supp_Wise_Load_Products
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Supp_Wise_Load_Products;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Supp_Wise_Load_Products_Click;
			if (_btn_Supp_Wise_Load_Products != null)
			{
				_btn_Supp_Wise_Load_Products.Click -= value2;
			}
			_btn_Supp_Wise_Load_Products = value;
			if (_btn_Supp_Wise_Load_Products != null)
			{
				_btn_Supp_Wise_Load_Products.Click += value2;
			}
		}
	}

	internal virtual Button btn_LoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_LoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btn_LoadProducts != null)
			{
				_btn_LoadProducts.Click -= value2;
			}
			_btn_LoadProducts = value;
			if (_btn_LoadProducts != null)
			{
				_btn_LoadProducts.Click += value2;
			}
		}
	}

	internal virtual uiCtrlAddSupplier UiCtrlAddSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlAddSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler obj = UiCtrlAddSupplier1_SupplierAdded;
			if (_UiCtrlAddSupplier1 != null)
			{
				_UiCtrlAddSupplier1.SupplierAdded -= obj;
			}
			_UiCtrlAddSupplier1 = value;
			if (_UiCtrlAddSupplier1 != null)
			{
				_UiCtrlAddSupplier1.SupplierAdded += obj;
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

	internal virtual RadioButton rdo_AvgSalesBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdo_AvgSalesBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdo_AvgSalesBase_CheckedChanged;
			if (_rdo_AvgSalesBase != null)
			{
				_rdo_AvgSalesBase.CheckedChanged -= value2;
			}
			_rdo_AvgSalesBase = value;
			if (_rdo_AvgSalesBase != null)
			{
				_rdo_AvgSalesBase.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnAllShopInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAllShopInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAllShopInv_Click;
			if (_btnAllShopInv != null)
			{
				_btnAllShopInv.Click -= value2;
			}
			_btnAllShopInv = value;
			if (_btnAllShopInv != null)
			{
				_btnAllShopInv.Click += value2;
			}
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
			EventHandler value2 = btnExecute_Click;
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
			_rdo_None = value;
		}
	}

	internal virtual RadioButton rdo_Sale
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdo_Sale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdo_Sale_CheckedChanged;
			if (_rdo_Sale != null)
			{
				_rdo_Sale.CheckedChanged -= value2;
			}
			_rdo_Sale = value;
			if (_rdo_Sale != null)
			{
				_rdo_Sale.CheckedChanged += value2;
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
			_rdoMax = value;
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
			_rdoMin = value;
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
			_rdoOptimal = value;
		}
	}

	internal virtual DateTimePicker dtpDeliveryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeliveryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeliveryDate = value;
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
			EventHandler value2 = cboSupplier_SelectedIndexChanged;
			KeyEventHandler value3 = cboSupplier_KeyPress;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged -= value2;
				_cboSupplier.KeyDown -= value3;
			}
			_cboSupplier = value;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged += value2;
				_cboSupplier.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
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
			_txtRefNo = value;
		}
	}

	internal virtual Label lblDeliveryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeliveryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeliveryDate = value;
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
			EventHandler value2 = TabpgRecords_Enter;
			if (_TabpgRecords != null)
			{
				_TabpgRecords.Enter -= value2;
			}
			_TabpgRecords = value;
			if (_TabpgRecords != null)
			{
				_TabpgRecords.Enter += value2;
			}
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
			KeyEventHandler value2 = grdAllRecords_KeyDown;
			EventHandler value3 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.DoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.DoubleClick += value3;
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

	internal virtual TextBox txtPOEditingHours
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOEditingHours;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPOEditingHours = value;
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

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual GridEX grdMRPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMRPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdMRPO_DoubleClick;
			ColumnActionEventHandler value3 = grdMRPO_ColumnButtonClick;
			if (_grdMRPO != null)
			{
				_grdMRPO.DoubleClick -= value2;
				_grdMRPO.ColumnButtonClick -= value3;
			}
			_grdMRPO = value;
			if (_grdMRPO != null)
			{
				_grdMRPO.DoubleClick += value2;
				_grdMRPO.ColumnButtonClick += value3;
			}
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual RadioButton rdoFinalized
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoFinalized;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoFinalized = value;
		}
	}

	internal virtual RadioButton rdoOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoOpen = value;
		}
	}

	internal virtual RadioButton rdoClosed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoClosed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoClosed = value;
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

	internal virtual ComboBox cboSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplierRecords = value;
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

	internal virtual CheckBox chkViewAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkViewAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkViewAll_CheckedChanged;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged -= value2;
			}
			_chkViewAll = value;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged += value2;
			}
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

	internal virtual Button btnCopyPOToShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyPOToShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyPOToShop_Click;
			if (_btnCopyPOToShop != null)
			{
				_btnCopyPOToShop.Click -= value2;
			}
			_btnCopyPOToShop = value;
			if (_btnCopyPOToShop != null)
			{
				_btnCopyPOToShop.Click += value2;
			}
		}
	}

	internal virtual Button btnCopyShopToFinal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyShopToFinal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyShopToFinal_Click;
			if (_btnCopyShopToFinal != null)
			{
				_btnCopyShopToFinal.Click -= value2;
			}
			_btnCopyShopToFinal = value;
			if (_btnCopyShopToFinal != null)
			{
				_btnCopyShopToFinal.Click += value2;
			}
		}
	}

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop = value;
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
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

	internal virtual GridEX grdAGPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAGPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAGPO = value;
		}
	}

	internal virtual CheckBox chkSubtractWH
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubtractWH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubtractWH = value;
		}
	}

	internal virtual CheckBox chkAGPORounding
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAGPORounding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAGPORounding = value;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmRPO));
		this.TabPurchaseOrder = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkRounding = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnCopyShopToFinal = new System.Windows.Forms.Button();
		this.btnCopyPOToShop = new System.Windows.Forms.Button();
		this.chk_Munfacturer = new System.Windows.Forms.CheckBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.UiCtrlSessions = new Candela.uiCtrlSessions();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.btnAddProduct = new System.Windows.Forms.Button();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.chkFOC = new System.Windows.Forms.CheckBox();
		this.chkShowTaxDetails = new System.Windows.Forms.CheckBox();
		this.gboxLevel = new System.Windows.Forms.GroupBox();
		this.rdo_AvgSalesBase = new System.Windows.Forms.RadioButton();
		this.btnAllShopInv = new System.Windows.Forms.Button();
		this.btn_GenerateOrder = new System.Windows.Forms.Button();
		this.rdo_None = new System.Windows.Forms.RadioButton();
		this.rdo_Sale = new System.Windows.Forms.RadioButton();
		this.rdoMax = new System.Windows.Forms.RadioButton();
		this.rdoMin = new System.Windows.Forms.RadioButton();
		this.rdoOptimal = new System.Windows.Forms.RadioButton();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.lblPONo = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtPONo = new System.Windows.Forms.TextBox();
		this.txtPOEditingHours = new System.Windows.Forms.TextBox();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btn_Supp_Wise_Load_Products = new System.Windows.Forms.Button();
		this.btn_LoadProducts = new System.Windows.Forms.Button();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblDeliveryDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.lblhidden = new System.Windows.Forms.Label();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.grdAGPO = new Janus.Windows.GridEX.GridEX();
		this.grdMRPO = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkAGPORounding = new System.Windows.Forms.CheckBox();
		this.chkSubtractWH = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblPayment = new System.Windows.Forms.Label();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.dtpLastDate = new System.Windows.Forms.DateTimePicker();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.lblLastDate = new System.Windows.Forms.Label();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.rdoFinalized = new System.Windows.Forms.RadioButton();
		this.rdoOpen = new System.Windows.Forms.RadioButton();
		this.rdoClosed = new System.Windows.Forms.RadioButton();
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
		this.TabPurchaseOrder.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.gboxLevel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage1.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAGPO).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdMRPO).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPurchaseOrder.Controls.Add(this.TabPgPurchaseOrder);
		this.TabPurchaseOrder.Controls.Add(this.TabpgRecords);
		this.TabPurchaseOrder.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabPurchaseOrder = this.TabPurchaseOrder;
		System.Drawing.Point location = new System.Drawing.Point(0, -1);
		tabPurchaseOrder.Location = location;
		System.Windows.Forms.TabControl tabPurchaseOrder2 = this.TabPurchaseOrder;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPurchaseOrder2.Margin = margin;
		this.TabPurchaseOrder.Name = "TabPurchaseOrder";
		System.Windows.Forms.TabControl tabPurchaseOrder3 = this.TabPurchaseOrder;
		location = new System.Drawing.Point(0, 0);
		tabPurchaseOrder3.Padding = location;
		this.TabPurchaseOrder.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPurchaseOrder4 = this.TabPurchaseOrder;
		System.Drawing.Size size = new System.Drawing.Size(1049, 556);
		tabPurchaseOrder4.Size = size;
		this.TabPurchaseOrder.TabIndex = 1;
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox3);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseOrder.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		this.TabPgPurchaseOrder.Controls.Add(this.lblhidden);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = margin;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1041, 530);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "RPO";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.chkRounding);
		this.GroupBox3.Controls.Add(this.lstShopInfo);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(701, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(331, 214);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 19;
		this.GroupBox3.TabStop = false;
		this.chkRounding.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRounding;
		location = new System.Drawing.Point(134, 191);
		checkBox.Location = location;
		this.chkRounding.Name = "chkRounding";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRounding;
		size = new System.Drawing.Size(126, 17);
		checkBox2.Size = size;
		this.chkRounding.TabIndex = 5;
		this.chkRounding.Text = "Downward Rounding";
		this.chkRounding.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(24, 4);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(284, 204);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 1;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox2.Controls.Add(this.btnCopyShopToFinal);
		this.GroupBox2.Controls.Add(this.btnCopyPOToShop);
		this.GroupBox2.Controls.Add(this.chk_Munfacturer);
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 213);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1022, 314);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button = this.btnCopyShopToFinal;
		location = new System.Drawing.Point(918, 12);
		button.Location = location;
		this.btnCopyShopToFinal.Name = "btnCopyShopToFinal";
		System.Windows.Forms.Button button2 = this.btnCopyShopToFinal;
		size = new System.Drawing.Size(100, 22);
		button2.Size = size;
		this.btnCopyShopToFinal.TabIndex = 24;
		this.btnCopyShopToFinal.Text = "Fill Final Qty";
		this.btnCopyShopToFinal.UseVisualStyleBackColor = true;
		this.btnCopyShopToFinal.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCopyPOToShop;
		location = new System.Drawing.Point(834, 12);
		button3.Location = location;
		this.btnCopyPOToShop.Name = "btnCopyPOToShop";
		System.Windows.Forms.Button button4 = this.btnCopyPOToShop;
		size = new System.Drawing.Size(106, 21);
		button4.Size = size;
		this.btnCopyPOToShop.TabIndex = 23;
		this.btnCopyPOToShop.Text = "Fill Shop Qty";
		this.btnCopyPOToShop.UseVisualStyleBackColor = true;
		this.btnCopyPOToShop.Visible = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chk_Munfacturer;
		location = new System.Drawing.Point(826, 14);
		checkBox3.Location = location;
		this.chk_Munfacturer.Name = "chk_Munfacturer";
		System.Windows.Forms.CheckBox checkBox4 = this.chk_Munfacturer;
		size = new System.Drawing.Size(152, 19);
		checkBox4.Size = size;
		this.chk_Munfacturer.TabIndex = 22;
		this.chk_Munfacturer.Text = "Group On Manfacturer";
		this.chk_Munfacturer.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button5 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button5.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button6 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button7.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button8 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 309);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecords;
		size = new System.Drawing.Size(1009, 271);
		gridEX2.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(816, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.gboxProduct.Controls.Add(this.UiCtrlSessions);
		this.gboxProduct.Controls.Add(this.btnCriteriaLoader);
		this.gboxProduct.Controls.Add(this.btnAddProduct);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.gboxProduct;
		location = new System.Drawing.Point(9, 150);
		groupBox7.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox8 = this.gboxProduct;
		size = new System.Drawing.Size(696, 66);
		groupBox8.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		this.UiCtrlSessions.Action = null;
		this.UiCtrlSessions.DispatchProducts = null;
		Candela.uiCtrlSessions obj3 = this.UiCtrlSessions;
		location = new System.Drawing.Point(533, 9);
		obj3.Location = location;
		this.UiCtrlSessions.Name = "UiCtrlSessions";
		this.UiCtrlSessions.PhysicalInvChecks = null;
		this.UiCtrlSessions.ResetPhysical = false;
		Candela.uiCtrlSessions obj4 = this.UiCtrlSessions;
		size = new System.Drawing.Size(122, 29);
		obj4.Size = size;
		this.UiCtrlSessions.STRAction = null;
		this.UiCtrlSessions.SupplierInvoice = null;
		this.UiCtrlSessions.TabIndex = 20;
		this.UiCtrlSessions.TblUpdates = null;
		this.UiCtrlSessions.UseFor = "Purchase Order";
		this.UiCtrlSessions.Visible = false;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button9 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(482, 14);
		button9.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button10 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button10.Size = size;
		this.btnCriteriaLoader.TabIndex = 19;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.btnAddProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddProduct.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProduct.BackgroundImage");
		this.btnAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProduct.ImageKey = "Help.ico";
		System.Windows.Forms.Button button11 = this.btnAddProduct;
		location = new System.Drawing.Point(334, 12);
		button11.Location = location;
		this.btnAddProduct.Name = "btnAddProduct";
		System.Windows.Forms.Button button12 = this.btnAddProduct;
		size = new System.Drawing.Size(20, 20);
		button12.Size = size;
		this.btnAddProduct.TabIndex = 12;
		this.btnAddProduct.TabStop = false;
		this.btnAddProduct.Tag = "HideText";
		this.btnAddProduct.Text = " F";
		this.btnAddProduct.UseVisualStyleBackColor = true;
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
		this.uiCtrlProductCode.HSCode = "";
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
		location = new System.Drawing.Point(118, 12);
		obj5.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.NotForDiscount = false;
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
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj6 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(213, 20);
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
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkKeepFocus;
		location = new System.Drawing.Point(360, 13);
		checkBox5.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox6 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox6.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHoldProduct;
		location = new System.Drawing.Point(360, 29);
		checkBox7.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox8.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(12, 13);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.chkFOC);
		this.GroupBox1.Controls.Add(this.chkShowTaxDetails);
		this.GroupBox1.Controls.Add(this.gboxLevel);
		this.GroupBox1.Controls.Add(this.chkProductDetail);
		this.GroupBox1.Controls.Add(this.lblPONo);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.txtPONo);
		this.GroupBox1.Controls.Add(this.txtPOEditingHours);
		this.GroupBox1.Controls.Add(this.PictureBox2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btn_Supp_Wise_Load_Products);
		this.GroupBox1.Controls.Add(this.btn_LoadProducts);
		this.GroupBox1.Controls.Add(this.UiCtrlAddSupplier1);
		this.GroupBox1.Controls.Add(this.dtpDeliveryDate);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.lblDeliveryDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(696, 143);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.lblCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblCode;
		location = new System.Drawing.Point(545, 118);
		label3.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label4 = this.lblCode;
		size = new System.Drawing.Size(141, 22);
		label4.Size = size;
		this.lblCode.TabIndex = 0;
		this.lblCode.Text = "000000-000-000";
		System.Windows.Forms.CheckBox checkBox9 = this.chkFOC;
		location = new System.Drawing.Point(309, 121);
		checkBox9.Location = location;
		this.chkFOC.Name = "chkFOC";
		System.Windows.Forms.CheckBox checkBox10 = this.chkFOC;
		size = new System.Drawing.Size(130, 17);
		checkBox10.Size = size;
		this.chkFOC.TabIndex = 4;
		this.chkFOC.Text = "Show FOC Column";
		this.chkFOC.UseVisualStyleBackColor = true;
		this.chkFOC.Visible = false;
		System.Windows.Forms.CheckBox checkBox11 = this.chkShowTaxDetails;
		location = new System.Drawing.Point(309, 102);
		checkBox11.Location = location;
		this.chkShowTaxDetails.Name = "chkShowTaxDetails";
		System.Windows.Forms.CheckBox checkBox12 = this.chkShowTaxDetails;
		size = new System.Drawing.Size(161, 17);
		checkBox12.Size = size;
		this.chkShowTaxDetails.TabIndex = 5;
		this.chkShowTaxDetails.Text = "Show Tax/Disc Detail";
		this.chkShowTaxDetails.UseVisualStyleBackColor = true;
		this.chkShowTaxDetails.Visible = false;
		this.gboxLevel.Controls.Add(this.rdo_AvgSalesBase);
		this.gboxLevel.Controls.Add(this.btnAllShopInv);
		this.gboxLevel.Controls.Add(this.btn_GenerateOrder);
		this.gboxLevel.Controls.Add(this.rdo_None);
		this.gboxLevel.Controls.Add(this.rdo_Sale);
		this.gboxLevel.Controls.Add(this.rdoMax);
		this.gboxLevel.Controls.Add(this.rdoMin);
		this.gboxLevel.Controls.Add(this.rdoOptimal);
		System.Windows.Forms.GroupBox groupBox11 = this.gboxLevel;
		location = new System.Drawing.Point(309, 34);
		groupBox11.Location = location;
		this.gboxLevel.Name = "gboxLevel";
		System.Windows.Forms.GroupBox groupBox12 = this.gboxLevel;
		size = new System.Drawing.Size(390, 67);
		groupBox12.Size = size;
		this.gboxLevel.TabIndex = 5;
		this.gboxLevel.TabStop = false;
		this.gboxLevel.Text = "By Inventory Level";
		this.rdo_AvgSalesBase.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdo_AvgSalesBase;
		location = new System.Drawing.Point(253, 19);
		radioButton.Location = location;
		this.rdo_AvgSalesBase.Name = "rdo_AvgSalesBase";
		System.Windows.Forms.RadioButton radioButton2 = this.rdo_AvgSalesBase;
		size = new System.Drawing.Size(73, 17);
		radioButton2.Size = size;
		this.rdo_AvgSalesBase.TabIndex = 8;
		this.rdo_AvgSalesBase.TabStop = true;
		this.rdo_AvgSalesBase.Text = "Avg Sales";
		this.rdo_AvgSalesBase.UseVisualStyleBackColor = true;
		this.rdo_AvgSalesBase.Visible = false;
		System.Windows.Forms.Button button13 = this.btnAllShopInv;
		location = new System.Drawing.Point(179, 35);
		button13.Location = location;
		this.btnAllShopInv.Name = "btnAllShopInv";
		System.Windows.Forms.Button button14 = this.btnAllShopInv;
		size = new System.Drawing.Size(81, 23);
		button14.Size = size;
		this.btnAllShopInv.TabIndex = 7;
		this.btnAllShopInv.Text = "All Shop Inv";
		this.btnAllShopInv.UseVisualStyleBackColor = true;
		this.btnAllShopInv.Visible = false;
		System.Windows.Forms.Button button15 = this.btn_GenerateOrder;
		location = new System.Drawing.Point(218, 39);
		button15.Location = location;
		this.btn_GenerateOrder.Name = "btn_GenerateOrder";
		System.Windows.Forms.Button button16 = this.btn_GenerateOrder;
		size = new System.Drawing.Size(110, 23);
		button16.Size = size;
		this.btn_GenerateOrder.TabIndex = 5;
		this.btn_GenerateOrder.Text = "Generate order";
		this.btn_GenerateOrder.UseVisualStyleBackColor = true;
		this.btn_GenerateOrder.Visible = false;
		this.rdo_None.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdo_None;
		location = new System.Drawing.Point(332, 19);
		radioButton3.Location = location;
		this.rdo_None.Name = "rdo_None";
		System.Windows.Forms.RadioButton radioButton4 = this.rdo_None;
		size = new System.Drawing.Size(51, 17);
		radioButton4.Size = size;
		this.rdo_None.TabIndex = 4;
		this.rdo_None.TabStop = true;
		this.rdo_None.Text = "None";
		this.rdo_None.UseVisualStyleBackColor = true;
		this.rdo_None.Visible = false;
		this.rdo_Sale.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdo_Sale;
		location = new System.Drawing.Point(201, 19);
		radioButton5.Location = location;
		this.rdo_Sale.Name = "rdo_Sale";
		System.Windows.Forms.RadioButton radioButton6 = this.rdo_Sale;
		size = new System.Drawing.Size(46, 17);
		radioButton6.Size = size;
		this.rdo_Sale.TabIndex = 3;
		this.rdo_Sale.TabStop = true;
		this.rdo_Sale.Text = "Sale";
		this.rdo_Sale.UseVisualStyleBackColor = true;
		this.rdo_Sale.Visible = false;
		this.rdoMax.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoMax;
		location = new System.Drawing.Point(151, 19);
		radioButton7.Location = location;
		this.rdoMax.Name = "rdoMax";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoMax;
		size = new System.Drawing.Size(45, 17);
		radioButton8.Size = size;
		this.rdoMax.TabIndex = 2;
		this.rdoMax.TabStop = true;
		this.rdoMax.Text = "Max";
		this.rdoMax.UseVisualStyleBackColor = true;
		this.rdoMin.AutoSize = true;
		this.rdoMin.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoMin;
		location = new System.Drawing.Point(38, 19);
		radioButton9.Location = location;
		this.rdoMin.Name = "rdoMin";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoMin;
		size = new System.Drawing.Size(42, 17);
		radioButton10.Size = size;
		this.rdoMin.TabIndex = 0;
		this.rdoMin.TabStop = true;
		this.rdoMin.Text = "Min";
		this.rdoMin.UseVisualStyleBackColor = true;
		this.rdoOptimal.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoOptimal;
		location = new System.Drawing.Point(86, 19);
		radioButton11.Location = location;
		this.rdoOptimal.Name = "rdoOptimal";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoOptimal;
		size = new System.Drawing.Size(60, 17);
		radioButton12.Size = size;
		this.rdoOptimal.TabIndex = 1;
		this.rdoOptimal.TabStop = true;
		this.rdoOptimal.Text = "Optimal";
		this.rdoOptimal.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkProductDetail;
		location = new System.Drawing.Point(478, 102);
		checkBox13.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox14 = this.chkProductDetail;
		size = new System.Drawing.Size(142, 17);
		checkBox14.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.chkProductDetail.Visible = false;
		System.Windows.Forms.Label label5 = this.lblPONo;
		location = new System.Drawing.Point(331, 3);
		label5.Location = location;
		this.lblPONo.Name = "lblPONo";
		System.Windows.Forms.Label label6 = this.lblPONo;
		size = new System.Drawing.Size(59, 17);
		label6.Size = size;
		this.lblPONo.TabIndex = 18;
		this.lblPONo.Text = "RPO No.";
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(478, 4);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(109, 16);
		label8.Size = size;
		this.Label3.TabIndex = 74;
		this.Label3.Text = "RPO Editing Hours:";
		this.Label3.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtPONo;
		location = new System.Drawing.Point(395, 2);
		textBox.Location = location;
		this.txtPONo.MaxLength = 50;
		this.txtPONo.Name = "txtPONo";
		System.Windows.Forms.TextBox textBox2 = this.txtPONo;
		size = new System.Drawing.Size(75, 20);
		textBox2.Size = size;
		this.txtPONo.TabIndex = 12;
		this.txtPONo.Tag = "ReadOnly";
		System.Windows.Forms.TextBox textBox3 = this.txtPOEditingHours;
		location = new System.Drawing.Point(601, 4);
		textBox3.Location = location;
		this.txtPOEditingHours.MaxLength = 50;
		this.txtPOEditingHours.Name = "txtPOEditingHours";
		System.Windows.Forms.TextBox textBox4 = this.txtPOEditingHours;
		size = new System.Drawing.Size(75, 20);
		textBox4.Size = size;
		this.txtPOEditingHours.TabIndex = 73;
		this.txtPOEditingHours.Tag = "";
		this.txtPOEditingHours.Visible = false;
		this.PictureBox2.BackColor = System.Drawing.Color.Transparent;
		this.PictureBox2.Image = Candela.My.Resources.Resources.WarningSign;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(190, -1);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(26, 21);
		pictureBox2.Size = size;
		this.PictureBox2.TabIndex = 72;
		this.PictureBox2.TabStop = false;
		this.PictureBox2.Visible = false;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(218, -3);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(468, 20);
		label10.Size = size;
		this.Label1.TabIndex = 23;
		System.Windows.Forms.Button button17 = this.btn_Supp_Wise_Load_Products;
		location = new System.Drawing.Point(185, 103);
		button17.Location = location;
		this.btn_Supp_Wise_Load_Products.Name = "btn_Supp_Wise_Load_Products";
		System.Windows.Forms.Button button18 = this.btn_Supp_Wise_Load_Products;
		size = new System.Drawing.Size(84, 25);
		button18.Size = size;
		this.btn_Supp_Wise_Load_Products.TabIndex = 22;
		this.btn_Supp_Wise_Load_Products.Text = "Load Products";
		this.btn_Supp_Wise_Load_Products.UseVisualStyleBackColor = true;
		this.btn_LoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button19 = this.btn_LoadProducts;
		location = new System.Drawing.Point(95, 103);
		button19.Location = location;
		this.btn_LoadProducts.Name = "btn_LoadProducts";
		System.Windows.Forms.Button button20 = this.btn_LoadProducts;
		size = new System.Drawing.Size(84, 25);
		button20.Size = size;
		this.btn_LoadProducts.TabIndex = 22;
		this.btn_LoadProducts.Text = "Load Products";
		this.btn_LoadProducts.UseVisualStyleBackColor = true;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(300, 17);
		uiCtrlAddSupplier2.Location = location;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlAddSupplier3.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = null;
		this.UiCtrlAddSupplier1.TabIndex = 20;
		this.dtpDeliveryDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeliveryDate;
		location = new System.Drawing.Point(95, 74);
		dateTimePicker.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(199, 20);
		dateTimePicker2.Size = size;
		this.dtpDeliveryDate.TabIndex = 3;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(95, 18);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(199, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 0;
		System.Windows.Forms.Label label11 = this.lblSupplier;
		location = new System.Drawing.Point(12, 19);
		label11.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label12 = this.lblSupplier;
		size = new System.Drawing.Size(77, 17);
		label12.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.TextBox textBox5 = this.txtRefNo;
		location = new System.Drawing.Point(95, 43);
		textBox5.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox6 = this.txtRefNo;
		size = new System.Drawing.Size(199, 20);
		textBox6.Size = size;
		this.txtRefNo.TabIndex = 1;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label13 = this.lblDeliveryDate;
		location = new System.Drawing.Point(12, 78);
		label13.Location = location;
		this.lblDeliveryDate.Name = "lblDeliveryDate";
		System.Windows.Forms.Label label14 = this.lblDeliveryDate;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblDeliveryDate.TabIndex = 10;
		this.lblDeliveryDate.Text = "Delivery Date";
		System.Windows.Forms.Label label15 = this.lblRefNo;
		location = new System.Drawing.Point(12, 48);
		label15.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label16 = this.lblRefNo;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Reference No.";
		this.lblhidden.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblhidden;
		location = new System.Drawing.Point(15, 207);
		label17.Location = location;
		this.lblhidden.Name = "lblhidden";
		System.Windows.Forms.Label label18 = this.lblhidden;
		size = new System.Drawing.Size(0, 13);
		label18.Size = size;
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
		size = new System.Drawing.Size(1041, 530);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(6, 1);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 59);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(8, 66);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(996, 457);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		size = new System.Drawing.Size(986, 362);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabPage1.Controls.Add(this.GroupBox9);
		this.TabPage1.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1041, 530);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "MRPO";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.grdAGPO);
		this.GroupBox9.Controls.Add(this.grdMRPO);
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox9;
		location = new System.Drawing.Point(7, 119);
		groupBox17.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox9;
		size = new System.Drawing.Size(996, 408);
		groupBox18.Size = size;
		this.GroupBox9.TabIndex = 12;
		this.GroupBox9.TabStop = false;
		this.grdAGPO.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAGPO.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAGPO.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAGPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAGPO.GroupByBoxVisible = false;
		this.grdAGPO.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAGPO;
		location = new System.Drawing.Point(71, 190);
		gridEX5.Location = location;
		this.grdAGPO.Name = "grdAGPO";
		this.grdAGPO.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAGPO;
		size = new System.Drawing.Size(920, 142);
		gridEX6.Size = size;
		this.grdAGPO.TabIndex = 7;
		this.grdAGPO.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAGPO.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAGPO.Visible = false;
		this.grdMRPO.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdMRPO.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMRPO.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdMRPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMRPO.GroupByBoxVisible = false;
		this.grdMRPO.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdMRPO;
		location = new System.Drawing.Point(3, 40);
		gridEX7.Location = location;
		this.grdMRPO.Name = "grdMRPO";
		this.grdMRPO.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdMRPO;
		size = new System.Drawing.Size(986, 362);
		gridEX8.Size = size;
		this.grdMRPO.TabIndex = 4;
		this.grdMRPO.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMRPO.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdMRPO;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.GroupBox5.Controls.Add(this.chkAGPORounding);
		this.GroupBox5.Controls.Add(this.chkSubtractWH);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.lblPayment);
		this.GroupBox5.Controls.Add(this.cboShop);
		this.GroupBox5.Controls.Add(this.btnSearch);
		this.GroupBox5.Controls.Add(this.cboSupplierRecords);
		this.GroupBox5.Controls.Add(this.lblSupplierRecords);
		this.GroupBox5.Controls.Add(this.chkViewAll);
		this.GroupBox5.Controls.Add(this.dtpLastDate);
		this.GroupBox5.Controls.Add(this.dtpStartDate);
		this.GroupBox5.Controls.Add(this.lblStartDate);
		this.GroupBox5.Controls.Add(this.lblLastDate);
		this.GroupBox5.Controls.Add(this.GroupBox10);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox5;
		location = new System.Drawing.Point(3, 3);
		groupBox19.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox5;
		size = new System.Drawing.Size(1006, 113);
		groupBox20.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.chkAGPORounding.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkAGPORounding;
		location = new System.Drawing.Point(878, 89);
		checkBox15.Location = location;
		this.chkAGPORounding.Name = "chkAGPORounding";
		System.Windows.Forms.CheckBox checkBox16 = this.chkAGPORounding;
		size = new System.Drawing.Size(126, 17);
		checkBox16.Size = size;
		this.chkAGPORounding.TabIndex = 51;
		this.chkAGPORounding.Text = "Downward Rounding";
		this.chkAGPORounding.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkSubtractWH;
		location = new System.Drawing.Point(715, 89);
		checkBox17.Location = location;
		this.chkSubtractWH.Name = "chkSubtractWH";
		System.Windows.Forms.CheckBox checkBox18 = this.chkSubtractWH;
		size = new System.Drawing.Size(170, 18);
		checkBox18.Size = size;
		this.chkSubtractWH.TabIndex = 50;
		this.chkSubtractWH.Text = "Subtract warehouse inventory";
		this.chkSubtractWH.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(715, 19);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(280, 30);
		label20.Size = size;
		this.Label2.TabIndex = 49;
		this.Label2.Text = "Following shop will be used to subtract  warehouse inventory from final demand, at the time of process AGPO";
		System.Windows.Forms.Label label21 = this.lblPayment;
		location = new System.Drawing.Point(580, 63);
		label21.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label22 = this.lblPayment;
		size = new System.Drawing.Size(129, 20);
		label22.Size = size;
		this.lblPayment.TabIndex = 48;
		this.lblPayment.Text = "Select warehouse for PO";
		this.cboShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboShop;
		location = new System.Drawing.Point(715, 59);
		comboBox3.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboShop;
		size = new System.Drawing.Size(241, 21);
		comboBox4.Size = size;
		this.cboShop.TabIndex = 47;
		this.cboShop.Tag = "IsRequired";
		System.Windows.Forms.Button button21 = this.btnSearch;
		location = new System.Drawing.Point(217, 36);
		button21.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button22 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button22.Size = size;
		this.btnSearch.TabIndex = 46;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplierRecords;
		location = new System.Drawing.Point(72, 11);
		comboBox5.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplierRecords;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.cboSupplierRecords.TabIndex = 45;
		System.Windows.Forms.Label label23 = this.lblSupplierRecords;
		location = new System.Drawing.Point(6, 17);
		label23.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label24 = this.lblSupplierRecords;
		size = new System.Drawing.Size(64, 15);
		label24.Size = size;
		this.lblSupplierRecords.TabIndex = 44;
		this.lblSupplierRecords.Text = "Supplier";
		System.Windows.Forms.CheckBox checkBox19 = this.chkViewAll;
		location = new System.Drawing.Point(72, 89);
		checkBox19.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox20 = this.chkViewAll;
		size = new System.Drawing.Size(212, 18);
		checkBox20.Size = size;
		this.chkViewAll.TabIndex = 41;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.dtpLastDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpLastDate;
		location = new System.Drawing.Point(72, 63);
		dateTimePicker3.Location = location;
		this.dtpLastDate.Name = "dtpLastDate";
		this.dtpLastDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpLastDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker4.Size = size;
		this.dtpLastDate.TabIndex = 40;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpStartDate;
		location = new System.Drawing.Point(72, 38);
		dateTimePicker5.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		this.dtpStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker6.Size = size;
		this.dtpStartDate.TabIndex = 39;
		System.Windows.Forms.Label label25 = this.lblStartDate;
		location = new System.Drawing.Point(6, 39);
		label25.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label26 = this.lblStartDate;
		size = new System.Drawing.Size(64, 20);
		label26.Size = size;
		this.lblStartDate.TabIndex = 43;
		this.lblStartDate.Text = "Start Date";
		System.Windows.Forms.Label label27 = this.lblLastDate;
		location = new System.Drawing.Point(6, 67);
		label27.Location = location;
		this.lblLastDate.Name = "lblLastDate";
		System.Windows.Forms.Label label28 = this.lblLastDate;
		size = new System.Drawing.Size(75, 16);
		label28.Size = size;
		this.lblLastDate.TabIndex = 42;
		this.lblLastDate.Text = "Last Date";
		this.GroupBox10.Controls.Add(this.rdoFinalized);
		this.GroupBox10.Controls.Add(this.rdoOpen);
		this.GroupBox10.Controls.Add(this.rdoClosed);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox10;
		location = new System.Drawing.Point(296, 11);
		groupBox21.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox10;
		size = new System.Drawing.Size(263, 52);
		groupBox22.Size = size;
		this.GroupBox10.TabIndex = 37;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "MRPO Status";
		this.rdoFinalized.AutoSize = true;
		this.rdoFinalized.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoFinalized;
		location = new System.Drawing.Point(88, 20);
		radioButton13.Location = location;
		this.rdoFinalized.Name = "rdoFinalized";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoFinalized;
		size = new System.Drawing.Size(60, 17);
		radioButton14.Size = size;
		this.rdoFinalized.TabIndex = 5;
		this.rdoFinalized.TabStop = true;
		this.rdoFinalized.Text = "Finalize";
		this.rdoFinalized.UseVisualStyleBackColor = true;
		this.rdoOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoOpen;
		location = new System.Drawing.Point(6, 20);
		radioButton15.Location = location;
		this.rdoOpen.Name = "rdoOpen";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton16.Size = size;
		this.rdoOpen.TabIndex = 3;
		this.rdoOpen.Text = "Open";
		this.rdoOpen.UseVisualStyleBackColor = true;
		this.rdoClosed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rdoClosed;
		location = new System.Drawing.Point(167, 20);
		radioButton17.Location = location;
		this.rdoClosed.Name = "rdoClosed";
		System.Windows.Forms.RadioButton radioButton18 = this.rdoClosed;
		size = new System.Drawing.Size(60, 17);
		radioButton18.Size = size;
		this.rdoClosed.TabIndex = 4;
		this.rdoClosed.Text = "Closed ";
		this.rdoClosed.UseVisualStyleBackColor = true;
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
		this.Panel1.TabIndex = 11;
		System.Windows.Forms.Button button23 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button23.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button24 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button25.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button26 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button27.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button28 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button29.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button30 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button31.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button32 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button33.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button34 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button35.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button36 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button37.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button38 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button39.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button40 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button41.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button42 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1058, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPurchaseOrder);
		this.KeyPreview = true;
		this.Name = "frmRPO";
		this.Text = "PO For Review";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.gboxLevel.ResumeLayout(false);
		this.gboxLevel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAGPO).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdMRPO).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCriteriaLoader.ImageKey = "OpenPopUP";
		btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnExecute.ImageKey = "Eexecute";
		btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCancelSearch.ImageKey = "Exit";
		try
		{
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					MDIParent1 mDIParent = (MDIParent1)openForm;
				}
			}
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

	public void FillCombos(string Condition = "")
	{
		DataTable all = new SupplierDAL().GetAll("DeActive");
		DataRow dataRow = all.NewRow();
		dataRow["Supplier ID"] = 0;
		dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		cboSupplier.DisplayMember = "Supplier Name";
		cboSupplier.ValueMember = "Supplier ID";
		cboSupplier.DataSource = all;
		AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
		foreach (DataRow row in all.Rows)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
			{
				autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
			}
		}
		cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
		DataTable all2 = new SupplierDAL().GetAll("DeActive");
		DataRow dataRow3 = all2.NewRow();
		dataRow3["Supplier ID"] = 0;
		dataRow3["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all2.Rows.InsertAt(dataRow3, 0);
		cboSupplierRecords.DisplayMember = "Supplier Name";
		cboSupplierRecords.ValueMember = "Supplier ID";
		cboSupplierRecords.DataSource = all2;
		DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "closing_date is null ");
		cboShop.DataSource = filterDataFromDataTable;
		cboShop.DisplayMember = "Shop";
		cboShop.ValueMember = "Shop ID";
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
			text = "1 = 1 ";
			if (!chkViewAll.Checked)
			{
				if (dtpStartDate.Checked & dtpLastDate.Checked)
				{
					text = text + " and tblMRPO.Transactiondate >= '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd") + " 12:00:00 AM' and tblMRPO.Transactiondate <= '" + dtpLastDate.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
				}
				if (cboSupplierRecords.SelectedIndex > 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tblMRPO.supplier_id = ", cboSupplierRecords.SelectedValue), " "));
				}
			}
			string text2 = default(string);
			if (rdoOpen.Checked)
			{
				text2 = rdoOpen.Text;
			}
			else if (rdoFinalized.Checked)
			{
				text2 = rdoFinalized.Text;
			}
			else if (rdoClosed.Checked)
			{
				text2 = rdoClosed.Text;
			}
			text = text + " and  tblMRPO.MRPOstatus = '" + text2 + "'";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and  tblRPO.MRPOID = ", grdMRPO.GetValue(0)));
			string text3 = text;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				text = text + " and  tblRPO.RPOShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			DataTable all = new RPODAL().GetAll(text);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			grdAllRecords.Enabled = true;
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

	private void GetALLMRPO()
	{
		string text = "";
		text = "1 = 1 ";
		if (!chkViewAll.Checked)
		{
			if (dtpStartDate.Checked & dtpLastDate.Checked)
			{
				text = text + " and [MRPO Date] >= '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd") + " 12:00:00 AM' and [MRPO Date] <= '" + dtpLastDate.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
			}
			if (cboSupplierRecords.SelectedIndex > 0)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and supplier_id = ", cboSupplierRecords.SelectedValue), " "));
			}
		}
		string text2 = default(string);
		if (rdoOpen.Checked)
		{
			text2 = rdoOpen.Text;
		}
		else if (rdoFinalized.Checked)
		{
			text2 = rdoFinalized.Text;
		}
		else if (rdoClosed.Checked)
		{
			text2 = rdoClosed.Text;
		}
		text = text + " and  [MRPO status] = '" + text2 + "'";
		string strCondition = text;
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
		{
			text = text + " and  tblRPO.RPOShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		DataTable allMRPO = new RPODAL().GetAllMRPO(strCondition);
		grdMRPO.DataSource = allMRPO;
		grdMRPO.RetrieveStructure();
		ApplyGridSettings_MRPO();
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
		{
		}
	}

	public void GetDetailRecords(string Condition = "")
	{
		int num = 6;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		checked
		{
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
							ModUtlGlobalFunctions.ShowInformationMessage("This product already exists in the grid.");
							return;
						}
					}
				}
				string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMin.Checked, "min_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdo_Sale.Checked, "Sale", "None"))))))));
				if (((btnNew.Enabled && !btnSave.Enabled) ? true : false) && rdo_Sale.Checked)
				{
					strLevelType = "None";
				}
				int shopID = ((!btnSave.Enabled) ? Conversions.ToInteger(grdAllRecords.GetValue(17)) : ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				DataTable detail = new RPODAL().GetDetail(shopID, uiCtrlProductCode.ProductItemID, strLevelType, fromdate, todate, "", Shopids);
				if (detail.Rows.Count > 0 && uiCtrlProductCode.WhichKeyPressed == uiCtrlProductCode.SKUShopWiseHelpKeyWithQty)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						detail.Rows[detail.Rows.Count - 1][19] = Math.Ceiling(uiCtrlProductCode.Qty);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[detail.Rows.Count - 1][34], 1, TextCompare: false))
						{
							detail.Rows[detail.Rows.Count - 1][32] = Math.Ceiling(uiCtrlProductCode.Qty);
						}
						else
						{
							detail.Rows[detail.Rows.Count - 1][32] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[detail.Rows.Count - 1][28], detail.Rows[detail.Rows.Count - 1][34]), detail.Rows[detail.Rows.Count - 1][27]) }, null, null, null));
						}
					}
					else
					{
						detail.Rows[detail.Rows.Count - 1][19] = uiCtrlProductCode.Qty;
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[detail.Rows.Count - 1][34], 1, TextCompare: false))
						{
							detail.Rows[detail.Rows.Count - 1][32] = uiCtrlProductCode.Qty;
						}
						else
						{
							detail.Rows[detail.Rows.Count - 1][32] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[detail.Rows.Count - 1][28], detail.Rows[detail.Rows.Count - 1][34]), detail.Rows[detail.Rows.Count - 1][27]);
						}
					}
				}
				DataTable dataTable2 = new DataTable();
				if ((btnSave.Enabled && grdDtlRecords.RecordCount == 0) ? true : false)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && detail.Rows.Count > 0)
					{
						DataRow vendorCostInfo = new RPODAL().GetVendorCostInfo(Conversions.ToInteger(detail.Rows[0][1]), 0.0);
						if (vendorCostInfo != null)
						{
							detail.Rows[0]["Unit Rate"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["VendorCost"]);
							detail.Rows[0]["DiscPerc"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["DiscountPercentage"]);
							detail.Rows[0]["DiscValue"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["Discount"]);
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo["PurchasQty"])) > 0.0)
							{
								detail.Rows[0]["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo["PurchasQty"])), vendorCostInfo["FOC"]);
							}
							num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][7], detail.Rows[0][9]), 100)));
							num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num2));
							num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num3), detail.Rows[0][19]));
							detail.Rows[0][11] = num5;
							detail.Rows[0][28] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][19], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(detail.Rows[0]["FOC"], detail.Rows[0][34]));
							detail.Rows[0][32] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][28], detail.Rows[0][34]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(detail.Columns[38].Expression, "", TextCompare: false) == 0)
							{
								detail.Rows[0][38] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][37], detail.Rows[0][28]);
							}
						}
					}
					grdDtlRecords.DataSource = detail;
				}
				else
				{
					dataTable2 = (DataTable)grdDtlRecords.DataSource;
					if (detail.Rows.Count > 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							DataRow vendorCostInfo2 = new RPODAL().GetVendorCostInfo(Conversions.ToInteger(detail.Rows[0][1]), 0.0);
							if (vendorCostInfo2 != null)
							{
								detail.Rows[0]["Unit Rate"] = RuntimeHelpers.GetObjectValue(vendorCostInfo2["VendorCost"]);
								detail.Rows[0]["DiscPerc"] = RuntimeHelpers.GetObjectValue(vendorCostInfo2["DiscountPercentage"]);
								detail.Rows[0]["DiscValue"] = RuntimeHelpers.GetObjectValue(vendorCostInfo2["Discount"]);
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo2["PurchasQty"])) > 0.0)
								{
									detail.Rows[0]["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo2["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo2["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo2["PurchasQty"])), vendorCostInfo2["FOC"]);
								}
								num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][7], detail.Rows[0][9]), 100)));
								num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num2));
								num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num3), detail.Rows[0][19]));
								detail.Rows[0]["DiscTotal"] = num5;
								detail.Rows[0]["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][19], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(detail.Rows[0]["FOC"], detail.Rows[0]["Purchase Factor"]));
								detail.Rows[0][32] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][28], detail.Rows[0]["Purchase Factor"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(detail.Columns[38].Expression, "", TextCompare: false) == 0)
								{
									detail.Rows[0][38] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][37], detail.Rows[0][28]);
								}
							}
						}
						dataTable2.ImportRow(detail.Rows[0]);
						if (btnNew.Enabled)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[0][19], 0, TextCompare: false))
							{
								dataTable2.Rows[dataTable2.Rows.Count - 1][19] = 0;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
							{
								dataTable2.Rows[dataTable2.Rows.Count - 1][19] = Math.Ceiling(uiCtrlProductCode.Qty);
							}
							else
							{
								dataTable2.Rows[dataTable2.Rows.Count - 1][19] = uiCtrlProductCode.Qty;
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
						if (!dataTable2.Columns.Contains(detail.Columns[34].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[34].ColumnName, detail.Columns[34].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[34].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[34].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[12].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[12].ColumnName, detail.Columns[12].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[12].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[12].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[35].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[35].ColumnName, detail.Columns[35].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[35].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[35].ColumnName]);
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 180;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[5].Width = 180;
			grdAllRecords.RootTable.Columns[6].Width = 90;
			grdAllRecords.RootTable.Columns[8].Width = 80;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].Width = 100;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].Width = 80;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].Width = 100;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].Width = 80;
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[13].Width = 100;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			grdAllRecords.RootTable.Columns[7].Width = 60;
			grdAllRecords.RootTable.Columns[15].Width = 90;
			grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			try
			{
				datalogentery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridSettings_MRPO(string Condition = "")
	{
		try
		{
			grdMRPO.RootTable.Columns[0].FormatString = "";
			grdMRPO.RootTable.Columns[1].FormatString = "";
			grdMRPO.RootTable.Columns[7].Selectable = true;
			grdMRPO.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
			grdMRPO.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdMRPO.RootTable.Columns[7].ButtonText = "Process";
			grdMRPO.RootTable.Columns[8].Selectable = true;
			grdMRPO.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdMRPO.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdMRPO.RootTable.Columns[8].ButtonText = "Manual Close";
			grdMRPO.RootTable.Columns[8].Caption = "Manual Close";
			grdMRPO.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdMRPO.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMRPO.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdMRPO.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdMRPO.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMRPO.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				btnAddProduct.Visible = true;
			}
			else
			{
				btnAddProduct.Visible = false;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			Mode = 0;
			grdDtlRecords.DataSource = null;
			intPkId = 0;
			txtRefNo.Text = string.Empty;
			cboSupplier.SelectedIndex = 0;
			txtPOEditingHours.Text = "12";
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			uiCtrlProductCode.Text = string.Empty;
			rdoMin.Checked = true;
			cboSupplier.Focus();
			txtPONo.Text = string.Empty;
			btnAllShopInv.BackColor = btn_GenerateOrder.BackColor;
			blnAllShopInv = false;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				btnAllShopInv.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
			}
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			gboxProduct.Enabled = true;
			gboxLevel.Enabled = true;
			chk_Munfacturer.CheckedChanged -= chk_Munfacturer_CheckedChanged;
			chk_Munfacturer.Checked = false;
			uiCtrlProductCode.Enabled = true;
			chk_Munfacturer.CheckedChanged += chk_Munfacturer_CheckedChanged;
			lblCode.Text = "0000000-000-000";
			UiCtrlGridBar1.txtGridTitle.Text = "";
			TabPurchaseOrder.TabIndex = 0;
			rdoOpen.Checked = true;
			cboShop.SelectedIndex = 0;
			cboSupplier.Focus();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			GetALLMRPO();
			TabPurchaseOrder.SelectTab(0);
			lstShopInfo.Enabled = true;
			POIDs = string.Empty;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				txtPOEditingHours.Enabled = false;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			LastMode = Mode;
			btn_Supp_Wise_Load_Products.Visible = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				btn_LoadProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnCriteriaLoader.Enabled = true;
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
				{
					btnSave.Enabled = true;
				}
				else
				{
					btnSave.Enabled = false;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				btn_LoadProducts.Enabled = true;
				btn_Supp_Wise_Load_Products.Enabled = true;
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
					UiCtrlGridBar2.btnExport.Enabled = false;
					UiCtrlGridBar1.btnCSV.Enabled = false;
					UiCtrlGridBar2.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnExport.Enabled = true;
					UiCtrlGridBar2.btnExport.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
				btnCopyShopToFinal.Visible = false;
				txtPOEditingHours.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnCriteriaLoader.Enabled = false;
				btn_LoadProducts.Enabled = false;
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
					{
						btnCopyShopToFinal.Visible = true;
						btnCopyPOToShop.Visible = false;
					}
					else
					{
						btnCopyPOToShop.Visible = true;
						btnCopyShopToFinal.Visible = false;
					}
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					btnDelete.Enabled = true;
				}
				btn_LoadProducts.Enabled = false;
				btn_Supp_Wise_Load_Products.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnPrint.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				txtPOEditingHours.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = false;
				btnAddProduct.Enabled = false;
			}
			EditableRatePo = Conversions.ToBoolean(Interaction.IIf(mobjControlList["Editable Rate Of PO"] == null, false, true));
			if (grdDtlRecords.RowCount > 0)
			{
				if (EditableRatePo)
				{
					grdDtlRecords.RootTable.Columns[7].Selectable = true;
					grdDtlRecords.MoveFirst();
				}
				else
				{
					grdDtlRecords.RootTable.Columns[7].Selectable = false;
					grdDtlRecords.MoveFirst();
				}
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = true;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			RPODAL rPODAL = new RPODAL();
			if (!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & btnUpdate.Enabled))
			{
				goto IL_00d0;
			}
			string strSql = "select CreatedTime, RPOStatus, POEditingHours from tblMRPO inner join tblRPO on tblMRPO.MRPOID = tblRPO.MRPOID  where tblMRPO.MRPOID = " + grdAllRecords.GetValue(0).ToString() + " and  convert(nvarchar(15),CreatedTime,102) =   convert(nvarchar(15),getdate(),102) and convert(nvarchar(15),getdate(),108) < '23:31:30' and  tblRPO.RPOShopID = " + grdAllRecords.GetValue(17).ToString() + "";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				goto IL_00d0;
			}
			string message = "You cannot update this record at this time as the allocated timeframe has elapsed.  ";
			ModUtlGlobalFunctions.ShowValidationMessage(message);
			result = false;
			goto end_IL_0002;
			IL_01e4:
			if (btnUpdate.Enabled && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdMRPO.GetValue(6).ToString(), "Closed", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This record has been closed, so cannot be updated");
				result = false;
			}
			else
			{
				if ((!btnUpdate.Enabled & btnSave.Enabled) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Some products are having zero quantity, do you want to get them removed?", MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					StrContainsZeroQty = true;
				}
				if (btnSave.Enabled)
				{
					FillModel("FromValidate");
				}
				else
				{
					FillModel();
				}
				if (new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPO"));
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(15), "Close", TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntDeletePO"));
						result = false;
					}
					else
					{
						try
						{
							result = new RPODAL().IsValidateForDelete(mobjModel);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString(ex2.Message));
							result = false;
							ProjectData.ClearProjectError();
						}
					}
				}
				else
				{
					new RPODAL().IsValidateForSave(mobjModel);
					result = true;
				}
			}
			goto end_IL_0002;
			IL_00d0:
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | ((Mode == global::Utility.Utility.EnumDataMode.Edit) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0))))
			{
				goto IL_01e4;
			}
			if (cboSupplier.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cboSupplier.Focus();
				result = false;
			}
			else if (Conversion.Val(txtPOEditingHours.Text) == 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("PO Editing hours should be greater than 0");
				txtPOEditingHours.Focus();
				result = false;
			}
			else if (lstShopInfo.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a shop");
				lstShopInfo.Focus();
				result = false;
			}
			else
			{
				if (grdDtlRecords.RecordCount != 0)
				{
					goto IL_01e4;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				uiCtrlProductCode.Focus();
				result = false;
			}
			end_IL_0002:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		BlockedProductsforPO = false;
		checked
		{
			try
			{
				mobjModel = new RPO();
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				RPO rPO = mobjModel;
				rPO.rpo_id = intPkId;
				if (rdo_AvgSalesBase.Checked)
				{
					rPO.po_inv_level = "Avg Sale";
				}
				else if (rdoMax.Checked)
				{
					rPO.po_inv_level = "Max";
				}
				else if (rdoMin.Checked)
				{
					rPO.po_inv_level = "Min";
				}
				else if (rdoOptimal.Checked)
				{
					rPO.po_inv_level = "opt";
				}
				else if (rdo_Sale.Checked)
				{
					rPO.po_inv_level = "Sale";
				}
				else
				{
					rPO.po_inv_level = "None";
				}
				rPO.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
				rPO.Delivery_Date = dtpDeliveryDate.Value;
				rPO.rpo_date = Conversions.ToDate(Conversions.ToString(dtpDeliveryDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				rPO.rpo_ref_no = txtRefNo.Text;
				rPO.comments = "";
				rPO.ShopList = lstShopInfo.SelectedIDs;
				rPO.POEditingHours = (short)Math.Round(Conversion.Val(txtPOEditingHours.Text));
				rPO.UserId = ModUtlVariables.gObjUserInfo.UserID;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					rPO.ExchanageRate = ModUtlVariables.ExchangeRate;
				}
				rPO.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				rPO.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
				rPO.ActivityLog.LogGroup = "Purchase";
				rPO.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				if (btnUpdate.Enabled)
				{
					rPO.shop_id = Conversions.ToInteger(lstShopInfo.SelectedIDs);
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						if (Conversion.Val(grdDtlRecords.GetTotalRow().Cells[21].Text) > 0.0)
						{
							rPO.rpostatus = "Updated by Shop";
						}
						else
						{
							rPO.rpostatus = "Open";
						}
					}
					else if (Conversion.Val(grdDtlRecords.GetTotalRow().Cells[23].Text) > 0.0)
					{
						rPO.rpostatus = "Finalize";
					}
					else
					{
						rPO.rpostatus = "Open";
					}
				}
				if (btnUpdate.Enabled)
				{
					rPO.mrpo_id = Conversions.ToInteger(grdAllRecords.GetValue(0));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "FromValidate", TextCompare: false) == 0)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (!(!btnUpdate.Enabled & btnSave.Enabled) || (unchecked((uint)((Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][19])) == 0.0 && Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][21])) == 0.0 && Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][23])) == 0.0) ? 1 : 0)) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) ? 1u : 0u) & ((!StrContainsZeroQty) ? 1u : 0u)) == 0)
					{
						rPO.PODetail = new RPODetail();
						rPO.PODetail.product_item_id = Convert.ToInt32(dataTable.Rows[num2][1].ToString());
						try
						{
							rPO.PODetail.rpo_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][19]));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								rPO.PODetail.rpo_qty = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.shop_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][21]));
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							rPO.PODetail.shop_qty = 0.0;
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.final_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][23]));
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							rPO.PODetail.final_qty = 0.0;
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.InvLevel = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][13]));
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								rPO.PODetail.InvLevel = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.POIntransit = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][15]));
						}
						catch (Exception ex9)
						{
							ProjectData.SetProjectError(ex9);
							Exception ex10 = ex9;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								rPO.PODetail.POIntransit = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.STRIntransit = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][16]));
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								rPO.PODetail.STRIntransit = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						try
						{
							rPO.PODetail.StoreInv = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][14]));
						}
						catch (Exception ex13)
						{
							ProjectData.SetProjectError(ex13);
							Exception ex14 = ex13;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
							{
								rPO.PODetail.StoreInv = 0.0;
							}
							ProjectData.ClearProjectError();
						}
						rPO.PODetail.Product_Unit_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][7]));
						rPO.PODetail.Purchase_Unit = dataTable.Rows[num2][6].ToString();
						try
						{
							if (btnUpdate.Enabled)
							{
								rPO.PODetail.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][34]));
							}
							else
							{
								rPO.PODetail.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][33]));
							}
						}
						catch (Exception ex15)
						{
							ProjectData.SetProjectError(ex15);
							Exception ex16 = ex15;
							rPO.PODetail.Purchase_factor = 1.0;
							ProjectData.ClearProjectError();
						}
						rPO.PODetail.Net_Unit_Rate = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][12]));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							rPO.PODetail.SaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][37]));
							rPO.PODetail.TotalSaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][38]));
							rPO.PODetail.SaleTaxPercent = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][8]));
						}
						else
						{
							rPO.PODetail.SaleTax = 0.0;
							rPO.PODetail.TotalSaleTax = 0.0;
							rPO.PODetail.SaleTaxPercent = 0.0;
						}
						rPO.PODetail.DiscPerc = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][9]));
						rPO.PODetail.DiscValue = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][10]));
						rPO.PODetail.DiscTotal = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11]));
						rPO.PODetail.Product_Retail_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][17]));
						rPO.PODetail.Supplier_Article_code = dataTable.Rows[num2][35].ToString();
						if (btnUpdate.Enabled)
						{
							rPO.PODetail.shop_id = Conversions.ToInteger(grdAllRecords.GetValue(17).ToString());
						}
						rPO.PODetail.TaxAtRetailPrice = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][39]));
						try
						{
							rPO.PODetail.rpo_detail_id = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0])));
						}
						catch (Exception ex17)
						{
							ProjectData.SetProjectError(ex17);
							Exception ex18 = ex17;
							rPO.PODetail.rpo_detail_id = 0;
							ProjectData.ClearProjectError();
						}
						rPO.PODetail.Sampling = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][25]));
						rPO.PODetail.Scheme = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][26]));
						if (!new RPODAL().IsBlockedforPO(rPO.PODetail.product_item_id))
						{
							rPO.PurchaseOrderDetail.Add(rPO.PODetail);
						}
						else
						{
							BlockedProductsforPO = true;
						}
					}
					num2++;
				}
				rPO = null;
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				throw ex20;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if (!((TabPurchaseOrder.SelectedIndex == 2) | (TabPurchaseOrder.SelectedIndex == 1)) && IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					if ((mobjModel.PurchaseOrderDetail.Count == 0 && BlockedProductsforPO) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductBlockedforPO"));
					}
					else
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult == DialogResult.Yes)
						{
							SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
							sqlConnection.Open();
							SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
							try
							{
								RPODAL rPODAL = new RPODAL();
								string[] array = lstShopInfo.SelectedIDs.Split(',');
								int mrpo_id = rPODAL.AddMRPO(mobjModel, sqlTransaction);
								int num = array.Length - 1;
								int num2 = 0;
								while (true)
								{
									int num3 = num2;
									int num4 = num;
									if (num3 > num4)
									{
										break;
									}
									DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
									dataTable.AcceptChanges();
									DataTable dataTable2 = GetPoDetail(Conversions.ToInteger(array[num2]), dataTable, isLoadProductEnable);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
									{
										dataTable2 = new RPODAL().ApplyVendorCost(dataTable2);
									}
									grdDtlRecords.DataSource = dataTable2;
									if (Conversion.Val(grdDtlRecords.GetTotalRow().Cells[19].Text) <= 0.0)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
										if (array.Length == 1)
										{
											sqlTransaction.Rollback();
											result = false;
											return result;
										}
									}
									else
									{
										ModUtlGlobalFunctions.ShowProgressBar("Saving PO for shop " + Conversions.ToString(num2 + 1));
										FillModel();
										mobjModel.mrpo_id = mrpo_id;
										mobjModel.shop_id = Conversions.ToInteger(array[num2]);
										if (mobjModel.mrpo_id > 0)
										{
											if (num2 != array.Length)
											{
												if (rPODAL.AddMaster(mobjModel, sqlTransaction))
												{
													ModUtlGlobalFunctions.EndProgressBar();
													goto IL_02b3;
												}
												ModUtlGlobalFunctions.ShowErrorMessage("There is an issue while saving PO. Please try again");
												sqlTransaction.Rollback();
											}
										}
										else
										{
											ModUtlGlobalFunctions.ShowErrorMessage("There is an issue while saving Master PO. Please try again");
											sqlTransaction.Rollback();
										}
										ModUtlGlobalFunctions.EndProgressBar();
									}
									goto IL_02b3;
									IL_02b3:
									num2++;
								}
								sqlTransaction.Commit();
								StrContainsZeroQty = false;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								sqlTransaction.Rollback();
								ProjectData.ClearProjectError();
							}
							finally
							{
								sqlConnection.Close();
								int mrpo_id = 0;
							}
							GetALLMRPO();
							short num5 = (short)(grdAllRecords.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num8 = num5;
								if (num7 > num8)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[2].Value, mobjModel.rpo_id, TextCompare: false))
								{
									grdAllRecords.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							chk_Munfacturer.Checked = false;
							ShowDetail();
							ReSetControls(Conversions.ToString(0));
							ModUtlGlobalFunctions.EndProgressBar();
							if (BlockedProductsforPO)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductBlockedforPODeleted"));
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (!((TabPurchaseOrder.SelectedIndex == 2) | (TabPurchaseOrder.SelectedIndex == 1)))
				{
					bool flag = false;
					if (TabPurchaseOrder.SelectedIndex == 1)
					{
						ShowDetail("ButtonClick");
					}
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
					{
						if ((mobjModel.PurchaseOrderDetail.Count == 0) & BlockedProductsforPO)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductBlockedforPO"));
						}
						else
						{
							DialogResult dialogResult = DialogResult.Yes;
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							if (dialogResult == DialogResult.Yes)
							{
								ModUtlGlobalFunctions.ShowProgressBar("Updating.....");
								if (new RPODAL().Update(mobjModel))
								{
									bool flag2;
									try
									{
										flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportPOGrid"));
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										flag2 = false;
										ProjectData.ClearProjectError();
									}
									try
									{
										if (flag2)
										{
											ModUtlGlobalFunctions.ExportToCSV(Conversions.ToString(mobjModel.rpo_id) + "-" + Conversions.ToString(mobjModel.shop_id) + "-U", "POGridSave", grdDtlRecords);
										}
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										ProjectData.ClearProjectError();
									}
									isPOSession = string.Empty;
									GetALLMRPO();
									if (datalogentery)
									{
										short num = (short)(grdAllRecords.RowCount - 1);
										short num2 = 0;
										while (true)
										{
											short num3 = num2;
											short num4 = num;
											if (num3 <= num4)
											{
												if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[2].Value, mobjModel.rpo_id, TextCompare: false))
												{
													grdAllRecords.Row = num2;
													break;
												}
												num2 = (short)unchecked(num2 + 1);
												continue;
											}
											break;
										}
									}
									else
									{
										short num5 = (short)(grdAllRecords.RowCount - 1);
										short num6 = 0;
										while (true)
										{
											short num7 = num6;
											short num4 = num5;
											if (num7 > num4)
											{
												break;
											}
											if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[2].Value, mobjModel.rpo_id, TextCompare: false))
											{
												grdAllRecords.Row = num6;
												break;
											}
											num6 = (short)unchecked(num6 + 1);
										}
									}
									chk_Munfacturer.Checked = false;
									ShowDetail();
									if (ModUtlVariables.gblnShowAfterUpdateMessages)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									}
									if (BlockedProductsforPO)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductBlockedforPODeleted"));
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				isPOSession = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				Mode = 1;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(16), "Open", TextCompare: false))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar("Deleting....");
						mobjModel = new RPO();
						RPO rPO = mobjModel;
						rPO.mrpo_id = Conversions.ToInteger(grdAllRecords.GetValue(0));
						rPO.ActivityLog.ShopID = Conversions.ToInteger(lstShopInfo.SelectedIDs);
						rPO.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
						rPO.ActivityLog.LogGroup = "Purchase";
						rPO.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						rPO = null;
						if (new RPODAL().Deleted(mobjModel))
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
							int num = grdDtlRecords.Row;
							GetALLMRPO();
							grdAllRecords.DataSource = null;
							grdDtlRecords.DataSource = null;
							ApplySecurity(global::Utility.Utility.EnumDataMode.New);
							if (num > grdDtlRecords.RowCount - 1)
							{
								num = grdDtlRecords.RowCount - 1;
							}
							if (num >= 0)
							{
								grdDtlRecords.Row = num;
							}
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("You can only delete open RPO");
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				txtRefNo.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void ApplyDetailGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdDtlRecords.RootTable.Columns[0].Visible = false;
				grdDtlRecords.RootTable.Columns[1].FormatString = "";
				grdDtlRecords.RootTable.Columns[1].Visible = false;
				grdDtlRecords.RootTable.Columns[6].FormatString = "";
				grdDtlRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[6].Caption = "Unit";
				grdDtlRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].Caption = "PT%";
				grdDtlRecords.RootTable.Columns[8].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[9].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[10].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[34].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[34].Visible = true;
				grdDtlRecords.RootTable.Columns[34].Position = 7;
				grdDtlRecords.RootTable.Columns[34].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].Visible = false;
				grdDtlRecords.RootTable.Columns[35].FormatString = "";
				grdDtlRecords.RootTable.Columns[35].Visible = false;
				grdDtlRecords.RootTable.Columns[36].Visible = false;
				grdDtlRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[19].FormatString = "###,###,##0";
					grdDtlRecords.RootTable.Columns[19].TotalFormatString = "###,###,##0";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				}
				grdDtlRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				gintQtyRound = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				grdDtlRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', gintQtyRound)));
				grdDtlRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', gintQtyRound)));
				grdDtlRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[2].Width = 130;
				grdDtlRecords.RootTable.Columns[3].Width = 220;
				grdDtlRecords.RootTable.Columns[4].Width = 60;
				grdDtlRecords.RootTable.Columns[5].Width = 75;
				grdDtlRecords.RootTable.Columns[6].Width = 60;
				grdDtlRecords.RootTable.Columns[7].Width = 60;
				grdDtlRecords.RootTable.Columns[13].Width = 60;
				grdDtlRecords.RootTable.Columns[14].Width = 60;
				grdDtlRecords.RootTable.Columns[15].Width = 60;
				grdDtlRecords.RootTable.Columns[16].Width = 60;
				grdDtlRecords.RootTable.Columns[19].Width = 60;
				grdDtlRecords.RootTable.Columns[20].Width = 60;
				grdDtlRecords.RootTable.Columns[5].Selectable = true;
				grdDtlRecords.RootTable.Columns[15].Selectable = true;
				grdDtlRecords.RootTable.Columns[13].Selectable = true;
				grdDtlRecords.RootTable.Columns[2].Selectable = true;
				grdDtlRecords.RootTable.Columns[1].Selectable = false;
				grdDtlRecords.RootTable.Columns[3].Selectable = true;
				grdDtlRecords.RootTable.Columns[12].Selectable = false;
				grdDtlRecords.RootTable.Columns[17].Selectable = false;
				grdDtlRecords.RootTable.Columns[7].Selectable = false;
				grdDtlRecords.RootTable.Columns[34].Selectable = false;
				grdDtlRecords.RootTable.Columns[8].Selectable = true;
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[10].Selectable = true;
				grdDtlRecords.RootTable.Columns[4].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[16].Selectable = true;
				grdDtlRecords.RootTable.Columns[35].Selectable = false;
				grdDtlRecords.RootTable.Columns[20].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (EditableRatePo)
				{
					grdDtlRecords.RootTable.Columns[7].Selectable = true;
					grdDtlRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[7].Selectable = false;
				}
				grdDtlRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
				{
					grdDtlRecords.RootTable.Columns[16].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDtlRecords.Name, grdDtlRecords);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
					grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[4].Visible = false;
					grdDtlRecords.RootTable.Columns[5].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[7].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[19].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
				grdDtlRecords.RootTable.Columns[33].Visible = false;
				grdDtlRecords.FilterMode = FilterMode.Automatic;
				grdDtlRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[19].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[20].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[13].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[15].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[16].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[25].Width = 80;
				grdDtlRecords.RootTable.Columns[25].MaxLength = 8;
				grdDtlRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].Width = 80;
				grdDtlRecords.RootTable.Columns[26].MaxLength = 8;
				grdDtlRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[27].Width = 80;
				grdDtlRecords.RootTable.Columns[27].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[27].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[28].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[25].Selectable = true;
				grdDtlRecords.RootTable.Columns[26].Selectable = true;
				grdDtlRecords.RootTable.Columns[25].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[26].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[27].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[31].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[31].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[31].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[31].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[31].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[32].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[32].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[32].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[17].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[18].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[7].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[20].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[37].Selectable = true;
				grdDtlRecords.RootTable.Columns[37].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[37].Caption = "PT Amount";
				grdDtlRecords.RootTable.Columns[37].Position = 9;
				grdDtlRecords.RootTable.Columns[38].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[38].Selectable = true;
				grdDtlRecords.RootTable.Columns[38].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[38].Caption = "Total PT Amount";
				grdDtlRecords.RootTable.Columns[38].Position = 10;
				grdDtlRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.IsCostUser) ? true : false)
				{
					grdDtlRecords.RootTable.Columns[8].Visible = chkShowTaxDetails.Checked;
					grdDtlRecords.RootTable.Columns[37].Visible = chkShowTaxDetails.Checked;
					grdDtlRecords.RootTable.Columns[38].Visible = chkShowTaxDetails.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[8].Visible = false;
					grdDtlRecords.RootTable.Columns[37].Visible = false;
					grdDtlRecords.RootTable.Columns[38].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[37].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[38].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[37].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[38].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[37].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[38].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[39].Visible = false;
				grdDtlRecords.RootTable.Columns[20].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				if (mobjControlList["AllowQtyEdit"] == null)
				{
					grdDtlRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
				}
				if (mobjControlList["AllowDiscFOCEditing"] == null)
				{
					grdDtlRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[25].EditType = EditType.NoEdit;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[25].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[21].FormatString = "###,###,##0";
					grdDtlRecords.RootTable.Columns[21].TotalFormatString = "###,###,##0";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				}
				grdDtlRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[23].FormatString = "###,###,##0";
					grdDtlRecords.RootTable.Columns[23].TotalFormatString = "###,###,##0";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				}
				grdDtlRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[30].FormatString = "###,###,##0";
					grdDtlRecords.RootTable.Columns[30].TotalFormatString = "###,###,##0";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[30].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				}
				grdDtlRecords.RootTable.Columns[30].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[30].AggregateFunction = AggregateFunction.Sum;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[29].FormatString = "###,###,##0";
					grdDtlRecords.RootTable.Columns[29].TotalFormatString = "###,###,##0";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				}
				grdDtlRecords.RootTable.Columns[29].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[29].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
				short num = (short)(grdDtlRecords.RootTable.Columns.Count - 1);
				short num2 = 8;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2 = (short)unchecked(num2 + 1);
				}
				chkFOC.Checked = false;
				chkFOC_CheckedChanged(this, null);
				chkShowTaxDetails.Checked = false;
				chkShowTaxDetails_CheckedChanged(this, null);
				if (grdDtlRecords.RootTable.Columns.Contains("DiffQty"))
				{
					grdDtlRecords.RootTable.Columns["DiffQty"].Position = 26;
					grdDtlRecords.RootTable.Columns["DiffValue"].Position = 27;
					grdDtlRecords.RootTable.Columns["DiffQty"].CellStyle.BackColor = Color.Red;
					grdDtlRecords.RootTable.Columns["DiffValue"].CellStyle.BackColor = Color.Red;
					grdDtlRecords.RootTable.Columns["DiffQty"].CellStyle.ForeColor = Color.White;
					grdDtlRecords.RootTable.Columns["DiffValue"].CellStyle.ForeColor = Color.White;
					grdDtlRecords.RootTable.Columns["DiffQty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns["DiffQty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns["DiffQty"].AggregateFunction = AggregateFunction.Sum;
					grdDtlRecords.RootTable.Columns["DiffValue"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDtlRecords.RootTable.Columns["DiffValue"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDtlRecords.RootTable.Columns["DiffValue"].AggregateFunction = AggregateFunction.Sum;
				}
				if (btnUpdate.Enabled)
				{
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
					{
						grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = Color.Yellow;
						grdDtlRecords.RootTable.Columns[21].CellStyle.BackColor = Color.DarkGray;
						grdDtlRecords.RootTable.Columns[21].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[23].CellStyle.BackColor = Color.DarkGray;
						grdDtlRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = Color.DarkGray;
						grdDtlRecords.RootTable.Columns[21].CellStyle.BackColor = Color.Yellow;
						grdDtlRecords.RootTable.Columns[23].CellStyle.BackColor = Color.DarkGray;
						grdDtlRecords.RootTable.Columns[23].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
					}
					grdDtlRecords.RootTable.Columns[19].Visible = true;
					grdDtlRecords.RootTable.Columns[21].Visible = true;
					grdDtlRecords.RootTable.Columns[22].Visible = true;
					grdDtlRecords.RootTable.Columns[23].Visible = true;
					grdDtlRecords.RootTable.Columns[24].Visible = true;
					grdDtlRecords.RootTable.Columns["DiffQty"].Visible = true;
					grdDtlRecords.RootTable.Columns["DiffValue"].Visible = true;
					grdDtlRecords.RootTable.Columns[32].Caption = "Final Unit Qty";
					grdDtlRecords.RootTable.Columns[31].Visible = true;
					grdDtlRecords.RootTable.Columns[20].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
					grdDtlRecords.RootTable.Columns[13].Visible = true;
					grdDtlRecords.RootTable.Columns[14].Visible = true;
					grdDtlRecords.RootTable.Columns[15].Visible = true;
					grdDtlRecords.RootTable.Columns[16].Visible = true;
				}
				grdDtlRecords.RootTable.Columns[7].Caption = "Cost (Pack)";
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

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			Mode = 1;
			if ((TabPurchaseOrder.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
			{
				ReSetControls();
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(2).ToString())));
			lstShopInfo.SelectItemsByIDs(grdAllRecords.GetValue(17).ToString());
			lstShopInfo.Enabled = false;
			cboSupplier.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
			txtPOEditingHours.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(19).ToString()), "", grdAllRecords.GetValue(19).ToString()));
			dtpDeliveryDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "Max", TextCompare: false) == 0)
			{
				rdoMax.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "Min", TextCompare: false) == 0)
			{
				rdoMin.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "Avg Sale", TextCompare: false) == 0)
			{
				rdo_AvgSalesBase.CheckedChanged -= rdo_AvgSalesBase_CheckedChanged;
				rdo_AvgSalesBase.Checked = true;
				rdo_AvgSalesBase.CheckedChanged += rdo_AvgSalesBase_CheckedChanged;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "opt", TextCompare: false) == 0)
			{
				rdoOptimal.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "Sale", TextCompare: false) == 0)
			{
				rdo_Sale.CheckedChanged -= rdo_Sale_CheckedChanged;
				rdo_Sale.Checked = true;
				rdo_Sale.CheckedChanged += rdo_Sale_CheckedChanged;
			}
			else
			{
				rdo_None.Checked = true;
			}
			txtPONo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			DataTable dataTable = ((!chk_Munfacturer.Checked) ? new RPODAL().RetrieveRecord(intPkId, group: false, Conversions.ToInteger(grdAllRecords.GetValue(17).ToString())) : new RPODAL().RetrieveRecord(intPkId, group: true, Conversions.ToInteger(grdAllRecords.GetValue(17).ToString())));
			DataColumn column = new DataColumn("DiffQty", typeof(double));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("DiffValue", typeof(double));
			dataTable.Columns.Add(column2);
			dataTable.Columns["DiffQty"].Expression = "isnull([Shop Qty],0) - isnull([PO Qty],0)";
			dataTable.Columns["DiffValue"].Expression = "isnull([Shop Amount],0) - isnull([Amount],0)";
			grdDtlRecords.DataSource = dataTable;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			gboxLevel.Enabled = false;
			if (grdDtlRecords.RecordCount > 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) == 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpDeliveryDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) != 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpDeliveryDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else
			{
				UiCtrlGridBar1.txtGridTitle.Text = "";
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

	public void FunAddReportPramaters(int intFlag, int Report)
	{
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void frmPurchaseOrder_FormClosed(object sender, FormClosedEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmPurchaseOrder_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmDefPurchaseOrder_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				ToolTip toolTip = new ToolTip();
				DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()];
				DataRow[] array = dataTable.Select("[Control Name]='gMsgAllShopinvButton'");
				toolTip.InitialDelay = 300;
				toolTip.ReshowDelay = 100;
				toolTip.SetToolTip(btnAllShopInv, Conversions.ToString(array[0][global::Utility.Utility.gstrSystemLanguage]));
				ToolTip toolTip2 = new ToolTip();
				DataRow[] array2 = dataTable.Select("[Control Name]='gMsgLoadProductsSuppWiseBtn'");
				toolTip2.InitialDelay = 300;
				toolTip2.ReshowDelay = 100;
				toolTip2.SetToolTip(btn_Supp_Wise_Load_Products, Conversions.ToString(array2[0][global::Utility.Utility.gstrSystemLanguage]));
				ToolTip toolTip3 = new ToolTip();
				DataRow[] array3 = dataTable.Select("[Control Name]='btn_LoadProducts'");
				toolTip2.InitialDelay = 300;
				toolTip2.ReshowDelay = 100;
				toolTip2.SetToolTip(btn_LoadProducts, Conversions.ToString(array3[0][global::Utility.Utility.gstrSystemLanguage]));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			EditableRatePo = Conversions.ToBoolean(Interaction.IIf(mobjControlList["Editable Rate Of PO"] == null, false, true));
			SetButtonImages();
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
			dtpLastDate.Value = CBOCollectionDAL.GetServerDateTime();
			DateTimePicker dateTimePicker = dtpStartDate;
			DateTime value = new DateTime(dtpLastDate.Value.AddDays(-7.0).Year, dtpLastDate.Value.AddDays(-7.0).Month, dtpLastDate.Value.AddDays(-7.0).Day);
			dateTimePicker.Value = value;
			ReSetControls();
			lblCode.Font = new Font(lblCode.Font, FontStyle.Bold);
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			UiCtrlAddSupplier1.SupplierCombo = cboSupplier;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				chk_Munfacturer.Visible = true;
			}
			else
			{
				chk_Munfacturer.Visible = false;
			}
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			UiCtrlGridBar2.txtGridTitle.Text = "Purchase Order for Review";
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefPurchaseOrder_Activated(object sender, EventArgs e)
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				TabPurchaseOrder.SelectedIndex = 0;
				ShowDetail();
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

	private void frmDefPurchaseOrder_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Purchase Order");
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
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ShowDetail();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdDtlRecords, null);
				}
			}
			else if ((e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F2))
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F9)
			{
				grdDtlRecords.Focus();
				grdDtlRecords.Col = 22;
				grdDtlRecords.MoveLast();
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

	private void chkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkViewAll.Checked)
			{
				cboSupplierRecords.Enabled = false;
				dtpStartDate.Enabled = false;
				dtpLastDate.Enabled = false;
			}
			else
			{
				cboSupplierRecords.Enabled = true;
				dtpStartDate.Enabled = true;
				dtpLastDate.Enabled = true;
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (new RPODAL().IsBlockedforPO(uiCtrlProductCode.ProductItemID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductBlockedforPO"));
				return;
			}
			GetDetailRecords();
			if (!chkKeepFocus.Checked)
			{
				grdDtlRecords.Focus();
				grdDtlRecords.Col = 22;
				grdDtlRecords.MoveLast();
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

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		grdDtlRecords.GetRow().Cells[19].Value = Conversion.Val(grdDtlRecords.GetRow().Cells[19].Text.Replace(",", ""));
		if ((e.Column.Index == 25) | (e.Column.Index == 26))
		{
			grdDtlRecords.SetValue(27, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(26), grdDtlRecords.GetValue(25)));
			grdDtlRecords.SetValue(28, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(34), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))), grdDtlRecords.GetValue(19)));
		}
		else if (e.Column.Index == 19)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				DataRow vendorCostInfo = new RPODAL().GetVendorCostInfo(Conversions.ToInteger(grdDtlRecords.GetValue(1)), Conversions.ToDouble(grdDtlRecords.GetValue(19)));
				double num = default(double);
				if (vendorCostInfo != null && Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo["PurchasQty"])) > 0.0)
				{
					num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(34)), vendorCostInfo["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(34)), vendorCostInfo["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(34)), vendorCostInfo["PurchasQty"])), vendorCostInfo["FOC"]));
				}
				grdDtlRecords.SetValue(26, num);
				grdDtlRecords.SetValue(27, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(26), grdDtlRecords.GetValue(25)));
			}
			grdDtlRecords.SetValue(28, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(34), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))), grdDtlRecords.GetValue(19)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(38)), grdDtlRecords.GetValue(11)));
			}
			else
			{
				grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(11)));
			}
		}
		else if (e.Column.Index == 23)
		{
			grdDtlRecords.SetValue(28, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(34), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))), grdDtlRecords.GetValue(23)));
		}
		else if (e.Column.Index == 21)
		{
			grdDtlRecords.SetValue(28, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(34), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))), grdDtlRecords.GetValue(21)));
		}
		else if (e.Column.Index == 38)
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(38), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(28), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(28))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), grdDtlRecords.GetValue(32)))));
				}
				else
				{
					grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(38), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(28), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(28)))));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), grdDtlRecords.GetValue(37)), 0, TextCompare: false), 1, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), grdDtlRecords.GetValue(37)))), 100));
				}
				else
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(37), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(7), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7)))));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(38), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(28), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(28)))));
				ProjectData.ClearProjectError();
			}
		}
		else if (e.Column.Index == 8)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(19))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
		}
		else if (e.Column.Index == 37)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), true, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), grdDtlRecords.GetValue(37)), 0, TextCompare: false))
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), grdDtlRecords.GetValue(37))), 100));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Sales tax amount should be less than product price");
				}
			}
			else
			{
				grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(37), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(7), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7)))));
			}
		}
		else if ((e.Column.Index == 9) | (e.Column.Index == 10))
		{
			double num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(9)), 100)));
			double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num2));
			double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num3), grdDtlRecords.GetValue(19)));
			grdDtlRecords.SetValue(11, num4);
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(38)), grdDtlRecords.GetValue(11)));
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(19), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
			double num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(9)), 100)));
			double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num2));
			double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num3), grdDtlRecords.GetValue(19)));
			grdDtlRecords.SetValue(11, num4);
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(38)), grdDtlRecords.GetValue(11)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(39))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(34)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(19), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				grdDtlRecords.SetValue(38, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(37), grdDtlRecords.GetValue(28)));
			}
			else
			{
				grdDtlRecords.SetValue(38, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(37), grdDtlRecords.GetValue(19)));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			grdDtlRecords.SetValue(38, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(37), grdDtlRecords.GetValue(19)));
			ProjectData.ClearProjectError();
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(38)), grdDtlRecords.GetValue(11)));
		}
		else
		{
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(11)));
		}
		grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(28), grdDtlRecords.GetValue(34)));
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(32), 0, TextCompare: false))
		{
			grdDtlRecords.SetValue(31, 0);
		}
		else
		{
			grdDtlRecords.SetValue(31, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(20), grdDtlRecords.GetValue(32)));
		}
		grdDtlRecords.Refresh();
		grdDtlRecords.UpdateData();
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Mode == 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(15), "Close", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntDeletePO"));
			}
			else if ((Mode == 1 && grdDtlRecords.RecordCount > 0) ? true : false)
			{
				grdDtlRecords.Delete();
			}
			else if (Mode == 0)
			{
				grdDtlRecords.Delete();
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

	private void grdDtlRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.GetRow() != null && grdDtlRecords.GetRow().RowType != RowType.FilterRow)
			{
				if (grdDtlRecords.RowCount == 0)
				{
					lblCode.Text = "0000000-000-000";
				}
				else if (grdDtlRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdDtlRecords.Row = checked(grdDtlRecords.Row - 1);
				}
				else if ((grdDtlRecords.CurrentRow.RowType != RowType.GroupHeader && grdDtlRecords.CurrentRow.RowType != RowType.GroupFooter) ? true : false)
				{
					lblCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdDtlRecords.GetValue(2).ToString()), " ", grdDtlRecords.GetValue(2).ToString()));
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
			if (grdDtlRecords.DataSource != null)
			{
				grdDtlRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
					grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[4].Visible = false;
					grdDtlRecords.RootTable.Columns[5].Visible = false;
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

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabPurchaseOrder.SelectedIndex = 0;
				ShowDetail();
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

	private void chkKeepFocus_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.KeepFocus = chkKeepFocus.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 19)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					string s = e.Value.ToString();
					int result = Conversions.ToInteger(e.Value);
					bool num = int.TryParse(s, out result);
					e.Value = result;
					if (!num)
					{
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(19), 0, TextCompare: false))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
			if (Mode == 0)
			{
				if ((e.Column.Index == 7) | (e.Column.Index == 19))
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
				}
			}
			else if ((e.Column.Index == 7) | (e.Column.Index == 19))
			{
				ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
			}
			if (e.Column.Index != 7)
			{
				return;
			}
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + grdDtlRecords.GetValue(3).ToString().Replace("'", "''") + "'");
			if (filterDataFromDataTable.Count == 0)
			{
				if (ModUtlGlobalFunctions.ShowInformationMessage("Some of newly defined products not load in system. Click OK to load these products") != DialogResult.OK)
				{
					return;
				}
				try
				{
					ModUtlGlobalFunctions.ShowProgressBar("Refreshing data ...", this);
					ModUtlGlobalFunctions.AddCategoryListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductGroupListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddSizeListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddCombinitionListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddProductListToHashTable();
					Application.DoEvents();
					ModUtlGlobalFunctions.AddSKUListToHashTable();
					Application.DoEvents();
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + grdDtlRecords.GetValue(3).ToString().Trim()
						.Replace("'", "''") + "'");
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0][20], 2, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPercCostNotChange"));
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void TabPurchaseOrder_Click(object sender, EventArgs e)
	{
		if ((TabPurchaseOrder.SelectedIndex == 1) | (TabPurchaseOrder.SelectedIndex == 2))
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			return;
		}
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		ReSetControls();
	}

	private void TabPurchaseOrder_MouseDown(object sender, MouseEventArgs e)
	{
	}

	private void btnAddProduct_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = (MDIParent1)((MdiClient)Parent).Parent;
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	public void UiCtrlAddSupplier1_SupplierAdded(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = dataTable;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplierRecords.AutoCompleteCustomSource = autoCompleteStringCollection;
			if (cboSupplierRecords.Items.Count > 0)
			{
				cboSupplierRecords.SelectedIndex = 0;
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

	private void cboSupplier_KeyPress(object sender, KeyEventArgs e)
	{
		if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
		{
			if (e.KeyCode == Keys.F2)
			{
				UiCtrlAddSupplier1.btnAddSupplier_Click(null, null);
			}
		}
		else if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop && e.KeyCode == Keys.F2)
		{
			UiCtrlAddSupplier1.btnAddSupplier_Click(null, null);
		}
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_LoadProducts.Name, TextCompare: false) == 0 && grdDtlRecords.RecordCount > 0)
			{
				DialogResult dialogResult = DialogResult.No;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageDeleteProducts"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.No)
				{
					return;
				}
			}
			ModUtlGlobalFunctions.ShowProgressBar("Loading Data.......", this);
			DataTable dataTable = default(DataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExecute.Name, TextCompare: false) == 0)
			{
				Application.DoEvents();
				isLoadProductEnable = false;
				if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
				{
					UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
				}
				object waitCursor = Cursors.WaitCursor;
				string strSql = "SELECT     tblDefProductPrice.product_item_id AS [Product Item ID]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
				dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No data found");
					return;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_LoadProducts.Name, TextCompare: false) == 0)
			{
				isLoadProductEnable = true;
				if (cboSupplier.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					cboSupplier.Focus();
					return;
				}
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblDefProductPrice.product_item_id AS [Product Item ID]  FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where  tblDefProducts.status = 1 and  tblDefProducts.supplier_id = ", cboSupplier.SelectedValue), " AND tblDefProductPrice.end_date Is Null"));
				dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No data found");
					return;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_GenerateOrder.Name, TextCompare: false) == 0)
			{
				dataTable = (DataTable)grdDtlRecords.DataSource;
				dataTable.AcceptChanges();
				if (!isLoadProductEnable)
				{
					isLoadProductEnable = false;
				}
				else
				{
					isLoadProductEnable = true;
				}
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No data found");
					return;
				}
			}
			grdDtlRecords.DataSource = null;
			DataTable dataTable2 = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_GenerateOrder.Name, TextCompare: false) != 0 || !blnAllShopInv) && 0 == 0) ? GetPoDetail(0, dataTable, isLoadProductEnable) : GetPoDetail(0, dataTable, isLoadProductEnable));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable2 = new RPODAL().ApplyVendorCost(dataTable2);
			}
			grdDtlRecords.DataSource = dataTable2;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) == 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpDeliveryDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) != 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpDeliveryDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else
			{
				UiCtrlGridBar1.txtGridTitle.Text = "";
			}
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

	private void TabpgRecords_Enter(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = dataTable;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplierRecords.AutoCompleteCustomSource = autoCompleteStringCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UiCtrlScreenLock1_GetLogIn()
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		ApplySecurity(LastMode);
	}

	private void grdDtlRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Sale and Purchase History.");
				frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
				frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdDtlRecords.GetRow().Cells[1].Text);
				frmProductPurchaseHistory2.ShopID = Conversions.ToInteger(lstShopInfo.SelectedIDs);
				frmProductPurchaseHistory2.SupplierID = Conversions.ToInteger(cboSupplier.SelectedValue);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmProductPurchaseHistory2, frmProductPurchaseHistory2.Name);
				if (formSecurityControls["Purchase"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgPurchase);
				}
				if (formSecurityControls["Sale"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgSales);
				}
				if (formSecurityControls["ProductInfo"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgProduct);
				}
				ModUtlGlobalFunctions.EndProgressBar();
				frmProductPurchaseHistory2.ShowDialog();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void uiCtrlProductCode_Load(object sender, EventArgs e)
	{
	}

	private bool ZeroRate()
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7))) == 0.0)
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))) == 0.0)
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

	private void rdo_Sale_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdo_Sale.Checked)
			{
				frmSaleCriteria frmSaleCriteria2 = new frmSaleCriteria();
				frmSaleCriteria2.ShowInTaskbar = false;
				frmSaleCriteria2.StartPosition = FormStartPosition.CenterParent;
				frmSaleCriteria2.GetValue += GetValue;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmSaleCriteria2, frmSaleCriteria2.Name);
				frmSaleCriteria2.ShowDialog();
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

	private void rdo_AvgSalesBase_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdo_AvgSalesBase.Checked)
			{
				frmSaleCriteria frmSaleCriteria2 = new frmSaleCriteria();
				frmSaleCriteria2.ShowInTaskbar = false;
				frmSaleCriteria2.StartPosition = FormStartPosition.Manual;
				Point location = checked(new Point(GroupBox5.Location.X - 250, GroupBox5.Location.Y + 200));
				frmSaleCriteria2.Location = location;
				frmSaleCriteria2.IsAvgSalesBased = rdo_AvgSalesBase.Checked;
				frmSaleCriteria2.GetValue += GetValue;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmSaleCriteria2, frmSaleCriteria2.Name);
				frmSaleCriteria2.ShowDialog();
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

	private void GetValue(object sender, EventArgs e)
	{
		try
		{
			frmSaleCriteria frmSaleCriteria2 = (frmSaleCriteria)sender;
			fromdate = frmSaleCriteria2.dtpFromDate.Value;
			todate = frmSaleCriteria2.dtpToDate.Value;
			Shopids = frmSaleCriteria2.lstShopInfo.SelectedIDs;
			WeekDay = (Day)Conversions.ToInteger(Enum.Parse(typeof(Day), frmSaleCriteria2.cmbDays.Text));
			AvgSale = frmSaleCriteria2.chkAvg.Checked;
			try
			{
				IncAvg = Conversions.ToDouble(frmSaleCriteria2.txtAvg.Text.Trim());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				IncAvg = 0.0;
				ProjectData.ClearProjectError();
			}
			if (rdo_AvgSalesBase.Checked)
			{
				InventoryDays = Convert.ToInt32(frmSaleCriteria2.txtinvdays.Text.Trim());
				SalesDays = Convert.ToInt32(RuntimeHelpers.GetObjectValue(frmSaleCriteria2.ComboBoxSalesDays.SelectedItem));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void chk_Munfacturer_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chk_Munfacturer.Checked)
			{
				uiCtrlProductCode.Enabled = false;
				grdDtlRecords.RootTable.Groups.Clear();
				GridEXGroup gridEXGroup = new GridEXGroup(grdDtlRecords.RootTable.Columns[33]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdDtlRecords.RootTable.Groups.Add(gridEXGroup);
				grdDtlRecords.RootTable.Columns[33].HideWhenGrouped = InheritableBoolean.True;
			}
			else
			{
				grdDtlRecords.RootTable.Groups.Clear();
				grdDtlRecords.RootTable.Columns[33].Visible = false;
				uiCtrlProductCode.Enabled = true;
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

	private DataTable GetPoDetail(int vShopid, DataTable dt, bool isLoadProduct, bool isPOSession = false)
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int num = ((vShopid != 0) ? vShopid : ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new RPODAL().GetProductInformation(Group: true) : new RPODAL().GetProductInformation(Group: false));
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
			DataTable storeInventory = new RPODAL().GetStoreInventory(num);
			DataTable sTRIntQTY = new RPODAL().GetSTRIntQTY(num);
			DataTable inventoryLevel = new RPODAL().GetInventoryLevel(strLevelType, num);
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new RPODAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new RPODAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			if (rdo_AvgSalesBase.Checked)
			{
				dataTable4 = new RPODAL().GetAvgSalesBaseQty("tblDefProductPrice.end_date Is Null", SalesDays, todate, InventoryDays);
			}
			DataTable weightedProductPrice = new RPODAL().GetWeightedProductPrice(num);
			DataTable pOInterQty = new RPODAL().GetPOInterQty(num);
			storeInventory?.Constraints.Add("StoreInv", storeInventory.Columns["Product_Item_ID"], primaryKey: true);
			sTRIntQTY?.Constraints.Add("STRInt", sTRIntQTY.Columns["Product_Item_ID"], primaryKey: true);
			inventoryLevel?.Constraints.Add("Invlevel", inventoryLevel.Columns["Product_Item_ID"], primaryKey: true);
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
						row3["ProductNRate"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Sales Tax"]))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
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
							row3["Total Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Quantity"]);
							row3["Unit Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Quantity"]);
						}
					}
				}
				else if (rdo_Sale.Checked)
				{
					if (dataTable4 == null)
					{
						continue;
					}
					DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						row3["Total Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						Type typeFromHandle = typeof(Math);
						object[] array2 = new object[1];
						object[] array3 = array2;
						DataRow dataRow4 = dataRow3;
						DataRow dataRow5 = dataRow4;
						int columnIndex = 0;
						array3[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnIndex]);
						object[] array4 = array2;
						object[] arguments = array4;
						bool[] array5 = new bool[1] { true };
						object obj = NewLateBinding.LateGet(null, typeFromHandle, "Ceiling", arguments, null, null, array5);
						if (array5[0])
						{
							dataRow4[columnIndex] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						row3["Unit Qty"] = RuntimeHelpers.GetObjectValue(obj);
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
					row3["Unit Qty"] = 0;
					row3["Total Qty"] = 0;
				}
				else if (rdo_AvgSalesBase.Checked)
				{
					if (dataTable4 != null)
					{
						DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
						if (dataRow3 != null)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
							row3["Total Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
							Type typeFromHandle2 = typeof(Math);
							object[] array4 = new object[1];
							object[] array6 = array4;
							DataRow dataRow4 = dataRow3;
							DataRow dataRow6 = dataRow4;
							int columnIndex = 0;
							array6[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnIndex]);
							object[] array2 = array4;
							object[] arguments2 = array2;
							bool[] array5 = new bool[1] { true };
							object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Ceiling", arguments2, null, null, array5);
							if (array5[0])
							{
								dataRow4[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
							}
							row3["Unit Qty"] = RuntimeHelpers.GetObjectValue(obj2);
						}
					}
					row3["Total Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Order Qty"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					row3["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Order Qty"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Purchase Factor"])));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
					row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Order Qty"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
				else if (!chkRounding.Checked)
				{
					row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					row3["Total Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					row3["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Purchase Factor"])));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
				else
				{
					row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					row3["Total Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					row3["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) < 0.0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"]))), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"])))) }, null, null, null), Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Purchase Factor"])));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
			}
			dataTable2.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0) ";
			}
			else
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
			}
			dataTable2.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			DataColumn column = new DataColumn("DiffQty", typeof(double));
			dataTable2.Columns.Add(column);
			DataColumn column2 = new DataColumn("DiffValue", typeof(double));
			dataTable2.Columns.Add(column2);
			dataTable2.Columns["DiffQty"].Expression = "isnull([Shop Qty],0) - isnull([Order Qty],0)";
			dataTable2.Columns["DiffValue"].Expression = "isnull([Shop value],0) - isnull([Amount],0)";
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetPoDetailSession(DataTable dt, bool isLoadProduct, bool isPOSession = false, string sessionIds = "")
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new RPODAL().GetProductInformationSession(Group: true, sessionIds) : new RPODAL().GetProductInformationSession(Group: false, sessionIds));
			DataTable dataTable3 = dt.Copy();
			dataSet.Tables.Add(dataTable3);
			dataSet.Tables.Add(dataTable);
			dataTable2 = dataTable.Clone();
			DataRelation relation = dataSet.Relations.Add("Relation", dataTable3.Columns["Product_Item_ID"], dataTable.Columns["Product Item ID"], createConstraints: false);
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
			DataTable storeInventorySession = new RPODAL().GetStoreInventorySession(shopID, sessionIds);
			DataTable sTRIntQTYSession = new RPODAL().GetSTRIntQTYSession(shopID, sessionIds);
			DataTable inventoryLevelSession = new RPODAL().GetInventoryLevelSession(strLevelType, shopID, sessionIds);
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new RPODAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new RPODAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			DataTable weightedProductPriceSession = new RPODAL().GetWeightedProductPriceSession(shopID, sessionIds);
			DataTable pOInterQtySession = new RPODAL().GetPOInterQtySession(shopID, sessionIds);
			storeInventorySession?.Constraints.Add("StoreInv", storeInventorySession.Columns["Product_Item_ID"], primaryKey: true);
			sTRIntQTYSession?.Constraints.Add("STRInt", sTRIntQTYSession.Columns["Product_Item_ID"], primaryKey: true);
			inventoryLevelSession?.Constraints.Add("Invlevel", inventoryLevelSession.Columns["Product_Item_ID"], primaryKey: true);
			dataTable4?.Constraints.Add("SaleQty", dataTable4.Columns["Product_Item_ID"], primaryKey: true);
			pOInterQtySession?.Constraints.Add("POInt", pOInterQtySession.Columns["Product_Item_ID"], primaryKey: true);
			if (isPOSession)
			{
				dataTable3.Constraints.Add("POSession", dataTable3.Columns["Product_Item_ID"], primaryKey: true);
			}
			foreach (DataRow row3 in dataTable2.Rows)
			{
				if (sTRIntQTYSession != null)
				{
					DataRow dataRow3 = sTRIntQTYSession.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["STR Intransit"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (storeInventorySession != null)
				{
					DataRow dataRow3 = storeInventorySession.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Shop Inv"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (inventoryLevelSession != null)
				{
					DataRow dataRow3 = inventoryLevelSession.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Inv Level"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]);
					}
				}
				if (weightedProductPriceSession != null)
				{
					DataRow[] array = weightedProductPriceSession.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id = ", row3["Product Item ID"])));
					DataRow dataRow3 = array[0];
					if (dataRow3 != null)
					{
						if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3["Unit Rate"], "")) == 0.0)
						{
							row3["Unit Rate"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
							row3["ProductNRate"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row3["Sales Tax"], 100))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
						}
						else
						{
							row3["ProductNRate"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Unit Rate"])), 0, RuntimeHelpers.GetObjectValue(row3["Unit Rate"])), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row3["Sales Tax"], 100))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Unit Rate"])), 0, RuntimeHelpers.GetObjectValue(row3["Unit Rate"])));
						}
					}
				}
				if (pOInterQtySession != null)
				{
					DataRow dataRow3 = pOInterQtySession.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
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
				else if (rdo_Sale.Checked)
				{
					if (dataTable4 == null)
					{
						continue;
					}
					DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						if (!chkRounding.Checked)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
						else
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(row3["Shop Inv"], 0, TextCompare: false))
				{
					if (!chkRounding.Checked)
					{
						row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Order Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
				else
				{
					if (!chkRounding.Checked)
					{
						row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Order Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
			}
			dataTable2.Columns["Total Qty"].Expression = " (isnull(FOC,0) / isnull([Purchase factor],1)) + isnull([Order Qty],0)";
			dataTable2.Columns["Unit Qty"].Expression = " isnull([Total Qty],0) *  isnull([Purchase factor],1)";
			dataTable2.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0) ";
			}
			else
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
			}
			dataTable2.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetPoDetailForAllShops(int vShopid, DataTable dt, bool isLoadProduct, bool isPOSession = false)
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int num = ((vShopid != 0) ? vShopid : ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new RPODAL().GetProductInformation(Group: true) : new RPODAL().GetProductInformation(Group: false));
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
			DataTable invforAllShops = new RPODAL().GetInvforAllShops(strLevelType, Conversions.ToString(num), "0", Conversions.ToString(Interaction.IIf(chkRounding.Checked, "D", "U")));
			DataTable sTRIntQTY = new RPODAL().GetSTRIntQTY(num);
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new RPODAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new RPODAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			DataTable weightedProductPrice = new RPODAL().GetWeightedProductPrice(num);
			DataTable pOInterQty = new RPODAL().GetPOInterQty(num);
			invforAllShops?.Constraints.Add("StoreInv", invforAllShops.Columns["Product_Item_ID"], primaryKey: true);
			sTRIntQTY?.Constraints.Add("STRInt", sTRIntQTY.Columns["Product_Item_ID"], primaryKey: true);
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
				if (invforAllShops != null)
				{
					DataRow dataRow3 = invforAllShops.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						row3["Shop Inv"] = RuntimeHelpers.GetObjectValue(dataRow3["SInv"]);
						row3["Inv Level"] = RuntimeHelpers.GetObjectValue(dataRow3["iL"]);
					}
				}
				if (weightedProductPrice != null)
				{
					DataRow[] array = weightedProductPrice.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id = ", row3["Product Item ID"])));
					DataRow dataRow3 = array[0];
					if (dataRow3 != null)
					{
						row3["Unit Rate"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
						row3["ProductNRate"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), 0, RuntimeHelpers.GetObjectValue(dataRow3[1])));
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
				else if (rdo_Sale.Checked)
				{
					if (dataTable4 == null)
					{
						continue;
					}
					DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
					if (dataRow3 != null)
					{
						if (!chkRounding.Checked)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
						else
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreaterEqual(row3["Shop Inv"], 0, TextCompare: false), blnAllShopInv)))
				{
					if (!chkRounding.Checked)
					{
						row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Order Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
					if (!chkRounding.Checked)
					{
						row3["Total Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Total Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					if (!chkRounding.Checked)
					{
						row3["Unit Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Unit Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
				}
				else
				{
					if (!chkRounding.Checked)
					{
						row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Order Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
					if (!chkRounding.Checked)
					{
						row3["Total Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Total Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					if (!chkRounding.Checked)
					{
						row3["Unit Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					else
					{
						row3["Unit Qty"] = Math.Floor(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
				}
			}
			dataTable2.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0) ";
			}
			else
			{
				dataTable2.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
			}
			dataTable2.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModel_AGPO()
	{
		BlockedProductsforPO = false;
		checked
		{
			try
			{
				mobjModelPO = new PurchaseOrder();
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				PurchaseOrder purchaseOrder = mobjModelPO;
				purchaseOrder.UserType = "HO";
				purchaseOrder.po_date = DateTime.Now;
				purchaseOrder.po_inv_level = Conversions.ToString(grdAGPO.GetRow(0).Cells["po_inv_level"].Value);
				purchaseOrder.supplier_id = Conversions.ToInteger(grdAGPO.GetRow(0).Cells["supplier_id"].Value);
				purchaseOrder.status = 1;
				purchaseOrder.po_type = "Purchase";
				purchaseOrder.Delivery_Date = DateTime.Now;
				purchaseOrder.Destination_address = "";
				purchaseOrder.po_ref_no = "";
				purchaseOrder.comments = "From AGPO";
				purchaseOrder.shop_id = Conversions.ToInteger(cboShop.SelectedValue);
				purchaseOrder.UserId = ModUtlVariables.gObjUserInfo.UserID;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					purchaseOrder.ExchanageRate = ModUtlVariables.ExchangeRate;
				}
				purchaseOrder.po_id = 0;
				purchaseOrder.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				purchaseOrder.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
				purchaseOrder.ActivityLog.LogGroup = "Purchase";
				purchaseOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				int num = grdAGPO.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((grdAGPO.GetRow(num2).RowType != RowType.GroupHeader && grdAGPO.GetRow(num2).RowType != RowType.GroupFooter) ? true : false)
					{
						grdAGPO.Row = num2;
						purchaseOrder.PODetail = new PurchaseOrderDetail();
						purchaseOrder.PODetail.UserType = purchaseOrder.UserType;
						purchaseOrder.PODetail.product_item_id = Convert.ToInt32(grdAGPO.GetValue("product_item_id").ToString());
						try
						{
							purchaseOrder.PODetail.po_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("qty")));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							purchaseOrder.PODetail.po_qty = 0.0;
							ProjectData.ClearProjectError();
						}
						purchaseOrder.PODetail.Comments = "";
						purchaseOrder.PODetail.Product_Unit_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("Product_Unit_Price")));
						purchaseOrder.PODetail.Purchase_Unit = grdAGPO.GetValue("Purchase_Unit").ToString();
						try
						{
							purchaseOrder.PODetail.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("purchase_factor")));
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							purchaseOrder.PODetail.Purchase_factor = 1.0;
							ProjectData.ClearProjectError();
						}
						try
						{
							purchaseOrder.PODetail.WarehouseInv = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("WHInv")));
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							purchaseOrder.PODetail.Purchase_factor = 1.0;
							ProjectData.ClearProjectError();
						}
						purchaseOrder.PODetail.Net_Unit_Rate = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("Net_Unit_Rate")));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							purchaseOrder.PODetail.SaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("saletax")));
							purchaseOrder.PODetail.TotalSaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("total_st_amount")));
							purchaseOrder.PODetail.SaleTaxPercent = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("salestaxpercent")));
						}
						else
						{
							purchaseOrder.PODetail.SaleTax = 0.0;
							purchaseOrder.PODetail.TotalSaleTax = 0.0;
							purchaseOrder.PODetail.SaleTaxPercent = 0.0;
						}
						purchaseOrder.PODetail.DiscPerc = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("discpercent")));
						purchaseOrder.PODetail.DiscValue = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("discvalue")));
						purchaseOrder.PODetail.DiscTotal = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("disctotal")));
						purchaseOrder.PODetail.Product_Retail_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("product_retail_price")));
						purchaseOrder.PODetail.Supplier_Article_code = "";
						purchaseOrder.PODetail.shop_id = Conversions.ToInteger(cboShop.SelectedValue);
						purchaseOrder.PODetail.TaxAtRetailPrice = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("tax_at_retail_price")));
						if (!new PurchaseOrderDAL().IsBlockedforPO(purchaseOrder.PODetail.product_item_id))
						{
							purchaseOrder.PurchaseOrderDetail.Add(purchaseOrder.PODetail);
						}
						else
						{
							BlockedProductsforPO = true;
						}
						try
						{
							purchaseOrder.PODetail.po_detail_id = 0;
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							purchaseOrder.PODetail.po_detail_id = 0;
							ProjectData.ClearProjectError();
						}
						purchaseOrder.PODetail.Sampling = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("product_sampling")));
						purchaseOrder.PODetail.Scheme = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdAGPO.GetValue("product_scheme")));
					}
					num2++;
				}
				purchaseOrder = null;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				throw ex10;
			}
		}
	}

	private void GetRPODetail_ForAGPO(int RPOID)
	{
		try
		{
			string text;
			string text2;
			if (chkAGPORounding.Checked)
			{
				text = "Floor(CONVERT(numeric(12,4),";
				text2 = "))";
				string text3 = ")";
			}
			else
			{
				text = "";
				text2 = "";
				string text3 = "";
			}
			string strSql = (chkSubtractWH.Checked ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select  Main.Product_item_id, Main.po_inv_level, Main.supplier_id, Main.Exchange_Rate, Main.CreatedBy, case when ((Isnull(Main.qty,0) - " + text, " isnull(WHInv.quantity,0)) "), text2), ") < 0 then 0 "), " else   (Isnull(Main.qty,0) - "), text), " case when (isnull(WHInv.quantity,0) < 0) then 0 else isnull(WHInv.quantity,0) end) "), text2), " End as Qty,  Main.Product_Unit_Price AS product_unit_price, "), " Main.Purchase_Unit AS purchase_unit, Main.Purchase_factor AS purchase_factor, Main.Net_Unit_Rate AS Net_Unit_Rate,   "), " Main.SaleTax AS saletax, Main.Product_Retail_Price  AS product_retail_price, Main.Product_Sampling AS product_sampling,  "), " Main.Product_Scheme AS product_scheme, Main.TaxCode AS taxcode, Main.TaxCode AS taxcodeid, Main.Total_ST_Amount AS total_st_amount,  "), " Main.Tax_At_Retail_Price, Main.original_qty AS original_qty, Main.DiscPercent AS discpercent, Main.DiscValue AS discvalue, Main.DiscTotal AS disctotal, Main.SalesTaxPercent AS salestaxpercent, isnull(WHInv.quantity,0) as WHInv "), " from (SELECT        tblRPODetail.Product_item_id, tblMRPO.po_inv_level, tblMRPO.supplier_id, tblMRPO.Exchange_Rate, tblMRPO.CreatedBy, "), " SUM(case when isnull(tblRPODetail.final_qty,0) = 0 then (case when isnull(tblRPODetail.shop_qty,0) =0  then tblRPODetail.po_qty  else tblRPODetail.shop_qty end) else tblRPODetail.final_qty end ) AS Qty, "), " AVG(tblRPODetail.Product_Unit_Price) AS product_unit_price, MAX(tblRPODetail.Purchase_Unit) AS purchase_unit, AVG(tblRPODetail.Purchase_factor) AS purchase_factor, AVG(tblRPODetail.Net_Unit_Rate) AS Net_Unit_Rate, SUM(tblRPODetail.SaleTax) AS saletax, "), " AVG(tblRPODetail.Product_Retail_Price) AS product_retail_price, SUM(tblRPODetail.Product_Sampling) AS product_sampling, SUM(tblRPODetail.Product_Scheme) AS product_scheme, MAX(tblRPODetail.TaxCode) AS taxcode, "), " MAX(tblRPODetail.TaxCodeID) AS taxcodeid, SUM(tblRPODetail.Total_ST_Amount) AS total_st_amount, sum(convert(int,tblRPODetail.Tax_At_Retail_Price)) as Tax_At_Retail_Price, SUM(tblRPODetail.original_qty) AS original_qty, AVG(tblRPODetail.DiscPercent) "), " AS discpercent, SUM(tblRPODetail.DiscValue) AS discvalue, SUM(tblRPODetail.DiscTotal) AS disctotal, AVG(tblRPODetail.SalesTaxPercent) AS salestaxpercent "), " FROM  tblRPODetail INNER JOIN tblRPO ON tblRPO.RPOID = tblRPODetail.RPOID AND tblRPO.RPOShopID = tblRPODetail.shop_id INNER JOIN tblMRPO ON tblMRPO.MRPOID = tblRPO.MRPOID  "), " where tblrpo.MRPOID  = "), Conversions.ToString(RPOID)), " "), " group by tblRPODetail.Product_item_id, tblMRPO.po_inv_level, tblMRPO.supplier_id, tblMRPO.Exchange_Rate, tblMRPO.CreatedBy "), " ) Main LEFT OUTER JOIN (SELECT        sh.Product_Item_ID, sh.quantity / CASE WHEN isnull(pur_con_factor, 0) = 0 THEN 1 ELSE pur_con_factor END AS quantity "), " FROM  tblShopProductInventory AS sh INNER JOIN tblProductItem AS p ON sh.Product_Item_ID = p.Product_Item_ID INNER JOIN "), " tblDefProducts AS pd ON pd.product_id = p.Product_ID "), " WHERE (sh.shop_id = "), cboShop.SelectedValue), ")) AS WHInv ON WHInv.Product_Item_ID = Main.Product_item_id")) : ("select Product_item_id, tblMRPO.po_inv_level, tblMRPO.supplier_id, tblMRPO.Exchange_Rate, tblMRPO.CreatedBy,  SUM(case when isnull(tblRPODetail.final_qty,0) = 0 then (case when isnull(tblRPODetail.shop_qty,0) =0  then tblRPODetail.po_qty  else tblRPODetail.shop_qty end) else tblRPODetail.final_qty end ) as Qty,  avg(product_unit_price) product_unit_price, max(purchase_unit) purchase_unit, avg(purchase_factor) purchase_factor, avg(Net_Unit_Rate) Net_Unit_Rate,  sum(saletax) saletax, avg(product_retail_price) product_retail_price, sum(product_sampling) product_sampling, sum(product_scheme) product_scheme, max(taxcode) taxcode, max(taxcodeid) taxcodeid, sum(total_st_amount) total_st_amount,  sum(convert(int,tax_at_retail_price)) as tax_at_retail_price, sum(original_qty) original_qty, avg(discpercent) discpercent, sum(discvalue) discvalue, sum(disctotal) disctotal,  avg(salestaxpercent) salestaxpercent, 0 as WHInv from tblRPODetail inner join tblrpo on tblrpo.RPOID = tblRPODetail.RPOID and tblrpo.RPOShopID = tblRPODetail.shop_id inner join tblMRPO on tblMRPO.MRPOID = tblrpo.MRPOID  where tblrpo.MRPOID  = " + Conversions.ToString(RPOID) + "  group by Product_item_id, tblMRPO.po_inv_level, tblMRPO.supplier_id, tblMRPO.Exchange_Rate, tblMRPO.CreatedBy"));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					grdAGPO.DataSource = dataTable;
					grdAGPO.RetrieveStructure();
				}
				else
				{
					grdAGPO.DataSource = null;
				}
			}
			else
			{
				grdAGPO.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseOrder.SelectedIndex == 2)
			{
				GetALLMRPO();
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

	public frmRPO()
	{
		base.FormClosed += frmPurchaseOrder_FormClosed;
		base.InputLanguageChanging += frmPurchaseOrder_InputLanguageChanging;
		base.Load += frmDefPurchaseOrder_Load;
		base.Activated += frmDefPurchaseOrder_Activated;
		base.KeyDown += frmDefPurchaseOrder_KeyDown;
		__ENCAddToList(this);
		Shopids = "";
		ShopidsMinus = "";
		isLoadProductEnable = false;
		WeekDay = Day.Default;
		AvgSale = false;
		IncAvg = 0.0;
		temp = false;
		objdall = new SMSConfigurationDAL();
		BlockedProductsforPO = false;
		isPOSession = string.Empty;
		blnAllShopInv = false;
		dblTotalDiscount = 0.0;
		dblTotalStAmount = 0.0;
		POIDs = string.Empty;
		Percentage_alert = 0;
		CurrentConsumedPO = 0m;
		StrContainsZeroQty = false;
		objDialogBOx = new frmSelectShopDialogBox();
		lstQty = new List<int>();
		strProductItemIds = "";
		InitializeComponent();
	}

	private void UiCtrlSessions_GetUpdatedData(uiCtrlSessions sender)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				Cursor = Cursors.WaitCursor;
				DataTable tblUpdates = sender.TblUpdates;
				DataTable dataTable = tblUpdates.Clone();
				if (tblUpdates == null)
				{
					return;
				}
				if (!dataTable.Columns.Contains("Product_Item_ID"))
				{
					DataColumn column = new DataColumn("Product Item ID", typeof(decimal));
					dataTable.Columns.Add(column);
				}
				dataTable.Constraints.Add("PKey", dataTable.Columns["ProductCode"], primaryKey: true);
				tblUpdates.Constraints.Add("Detail", tblUpdates.Columns["ProductCode"], primaryKey: true);
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, tblUpdates.Rows.Count, "Gathering Product Details..");
				foreach (DataRow row in tblUpdates.Rows)
				{
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value) + " Records of " + Conversions.ToString(tblUpdates.Rows.Count);
					Application.DoEvents();
					DataRow dataRow2 = tblUpdates.Rows.Find(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
					if (dataRow2 == null)
					{
						continue;
					}
					DataRow[] array = tblUpdates.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode='", row["ProductCode"]), "'")));
					decimal num = 0m;
					DataRow[] array2 = array;
					foreach (DataRow dataRow3 in array2)
					{
						num = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataRow3["Quantity"]));
					}
					if (dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row["ProductCode"])) == null)
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dataRow2["Product_Item_ID"]);
						dataRow4["ProductCode"] = RuntimeHelpers.GetObjectValue(row["ProductCode"]);
						dataRow4["ProductName"] = RuntimeHelpers.GetObjectValue(row["ProductName"]);
						if (decimal.Compare(num, 0m) < 0)
						{
							dataRow4["Quantity"] = 0;
						}
						else
						{
							dataRow4["Quantity"] = num;
						}
						dataRow4["Cost"] = RuntimeHelpers.GetObjectValue(row["Cost"]);
						dataTable.Rows.Add(dataRow4);
					}
				}
				grdDtlRecords.DataSource = null;
				dataTable.PrimaryKey = null;
				DataTable dataTable2 = null;
				dataTable2 = GetPoDetailSession(dataTable, isLoadProduct: false, isPOSession: true, sender._SessionIds);
				grdDtlRecords.SelectionChanged -= grdDtlRecords_SelectionChanged;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataTable2 = new RPODAL().ApplyVendorCost(dataTable2);
				}
				DataColumn column2 = new DataColumn("DiffQty", typeof(double));
				dataTable2.Columns.Add(column2);
				DataColumn column3 = new DataColumn("DiffValue", typeof(double));
				dataTable2.Columns.Add(column3);
				dataTable2.Columns["DiffQty"].Expression = "isnull([Shop Qty],0) - isnull([PO Qty],0)";
				dataTable2.Columns["DiffValue"].Expression = "isnull([Shop Amount],0) - isnull([Amount],0)";
				grdDtlRecords.DataSource = dataTable2;
				grdDtlRecords.SelectionChanged += grdDtlRecords_SelectionChanged;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "";
				if (UiCtrlSessions.Action.Contains("merged"))
				{
					isPOSession = "Merged";
				}
				else
				{
					isPOSession = "Opened";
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
				Cursor = Cursors.Default;
				frmProgressBar_Dynamic2?.Dispose();
			}
		}
	}

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
			{
				POIDs = string.Empty;
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				grdDtlRecords.DataSource = dataTable.Clone();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnAllShopInv_Click(object sender, EventArgs e)
	{
		if (!blnAllShopInv)
		{
			btnAllShopInv.BackColor = Color.Red;
			blnAllShopInv = true;
		}
		else
		{
			btnAllShopInv.BackColor = btn_GenerateOrder.BackColor;
			blnAllShopInv = false;
		}
	}

	private void btnPnlClose_Click(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_ParentChanged(object sender, EventArgs e)
	{
	}

	private void chkFOC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!btnSave.Enabled)
			{
				grdDtlRecords.RootTable.Columns[25].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[26].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[27].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[31].Visible = false;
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

	public DialogResult ShowMergeConfirmationMessage(string Message, MessageBoxDefaultButton DefaultButton)
	{
		try
		{
			MessageBoxManager.Yes = "Merge";
			MessageBoxManager.No = "Clear Grid";
			MessageBoxManager.Register();
			return MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, DefaultButton);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	private void chkShowTaxDetails_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!btnSave.Enabled)
			{
				grdDtlRecords.RootTable.Columns[37].Visible = chkShowTaxDetails.Checked;
				grdDtlRecords.RootTable.Columns[38].Visible = chkShowTaxDetails.Checked;
				grdDtlRecords.RootTable.Columns[8].Visible = chkShowTaxDetails.Checked;
				grdDtlRecords.RootTable.Columns[9].Visible = chkShowTaxDetails.Checked;
				grdDtlRecords.RootTable.Columns[11].Visible = chkShowTaxDetails.Checked;
				grdDtlRecords.RootTable.Columns[10].Visible = chkShowTaxDetails.Checked;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btn_Supp_Wise_Load_Products_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				GetAllRecordsAgainstSupplier();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Select supplier first");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void GetAllRecordsAgainstSupplier(string Condition = "")
	{
		try
		{
			if (grdDtlRecords.RecordCount > 0)
			{
				DialogResult dialogResult = DialogResult.No;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageDeleteProducts"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.No)
				{
					return;
				}
			}
			ModUtlGlobalFunctions.ShowProgressBar("Loading Data.......", this);
			grdDtlRecords.DataSource = null;
			int suppID = Conversions.ToInteger(cboSupplier.SelectedValue);
			DataTable productsOfSupplier = new RPODAL().GetProductsOfSupplier(suppID);
			if (productsOfSupplier.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No Products found against this Supplier");
				return;
			}
			DataTable dataTable = GetPoDetail(0, productsOfSupplier, isLoadProduct: true);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable = new RPODAL().ApplyVendorCost(dataTable);
			}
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	public void FunAddBarCodePramaters(bool isPrintPreview, double LeftMargin, double RightMargin, double TopMargin, string rptFileName)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RecordCount != 0)
				{
					Update();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RecordCount != 0)
				{
					Delete();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowDetail();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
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
					if (grdAllRecords.Row < grdAllRecords.RowCount - 1)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
				}
				ShowDetail();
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

	private void lstShopInfo_Validated(object sender, EventArgs e)
	{
		if (!blnAllShopInv)
		{
			btnAllShopInv.BackColor = Color.Red;
			blnAllShopInv = true;
		}
		else
		{
			btnAllShopInv.BackColor = btn_GenerateOrder.BackColor;
			blnAllShopInv = false;
		}
	}

	private void btnCopyPOToShop_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Copying Quantity");
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdDtlRecords.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Conversion.Val(row[19].ToString()) != 0.0)
				{
					row[21] = Conversion.Val(row[19].ToString());
				}
			}
			grdDtlRecords.Refetch();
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

	private void btnCopyShopToFinal_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Copying Quantity");
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdDtlRecords.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				if ((Conversion.Val(row[21].ToString()) != 0.0) | (Conversion.Val(row[19].ToString()) != 0.0))
				{
					row[23] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversion.Val(row[21].ToString()) != 0.0, Conversion.Val(row[21].ToString()), Conversion.Val(row[19].ToString())));
				}
			}
			grdDtlRecords.Refetch();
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

	private void grdMRPO_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (e.Column.Index == 7)
				{
					if (Conversions.ToBoolean((!Conversions.ToBoolean((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdMRPO.GetValue(6), "Closed", TextCompare: false)) ? true : false) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(grdMRPO.GetValue(6), "Finalize", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(DateTime.Now, "yyyy-MM-dd hh:mm:ss"), Strings.Format(RuntimeHelpers.GetObjectValue(grdMRPO.GetValue(2)), "yyyy-MM-dd 23:31:31"), TextCompare: false) > 0))) ? ((object)false) : ((object)true)))
					{
						if (cboShop.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Please select shop to create AGPO");
							cboShop.Focus();
							return;
						}
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to process?", MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.Yes)
						{
							return;
						}
						if (chkSubtractWH.Checked)
						{
							object obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT STUFF((SELECT ',' + convert(nvarchar(500),[RPOShopID]) FROM tblRPO where MRPOID = ", grdMRPO.GetValue(0)), " FOR XML PATH('')),1,1,'') as [ShopID]");
							DataRow dataRow = new DAL.DALReports().ReturnDataRow(Conversions.ToString(obj));
							string[] array = default(string[]);
							if (dataRow != null)
							{
								array = (string[])NewLateBinding.LateGet(dataRow[0], null, "Split", new object[1] { ',' }, null, null, null);
							}
							if (array.Length > 0)
							{
								int num = array.Length - 1;
								int num2 = 0;
								while (true)
								{
									int num3 = num2;
									int num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboShop.SelectedValue, array[num2], TextCompare: false))
									{
										ModUtlGlobalFunctions.ShowInformationMessage("You have created RPO for selected shop, please select any other shop");
										cboShop.Focus();
										return;
									}
									num2++;
								}
							}
						}
						GetRPODetail_ForAGPO(Conversions.ToInteger(grdMRPO.GetValue(0)));
						FillModel_AGPO();
						mobjModelPO.mrpo_id = Conversions.ToInteger(grdMRPO.GetValue(0));
						RPODAL rPODAL = new RPODAL();
						try
						{
							if (rPODAL.AddAGPO(mobjModelPO, Conversions.ToInteger(grdMRPO.GetValue(0))))
							{
								ModUtlGlobalFunctions.ShowInformationMessage("PO has been processed successfully");
								GetALLMRPO();
							}
							return;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
							ProjectData.ClearProjectError();
							return;
						}
					}
					ModUtlGlobalFunctions.ShowInformationMessage("Admin/HO user can process it only when its status is Finalized OR current time is greater than RPO Creation time");
				}
				else
				{
					if (e.Column.Index != 8)
					{
						return;
					}
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Only Admin or HO use can manually close the RPO");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdMRPO.GetValue(6), "Closed", TextCompare: false))
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to manually close this record?", MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.Yes)
						{
							FillModel("FromValidate");
							mobjModel.mrpo_id = Conversions.ToInteger(grdMRPO.GetValue(0));
							RPODAL rPODAL2 = new RPODAL();
							if (rPODAL2.ManualUpdate_MRPOStatus(mobjModel))
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Status updated successfully");
							}
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("This MRPO is already closed");
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				MessageBox.Show(ex4.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdMRPO_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdMRPO.RowCount > 0 && grdMRPO.GetRow().RowType != RowType.FilterRow)
			{
				TabPurchaseOrder.SelectedIndex = 1;
				GetAllRecords();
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

	private void TabPgPurchaseOrder_Click(object sender, EventArgs e)
	{
	}

	private void TabPurchaseOrder_Selected(object sender, TabControlEventArgs e)
	{
	}

	private void TabPurchaseOrder_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if ((e.TabPageIndex == 1) | (e.TabPageIndex == 2))
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		else
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
	}
}
