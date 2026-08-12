using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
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
public class frmDiscounts : Form, IGeneral
{
	private enum EnumGridDiscountMaster
	{
		DiscountID = 0,
		DiscountName = 1,
		DiscountCode = 2,
		DiscountStartDate = 3,
		DiscountEndDate = 4,
		SortOrder = 5,
		Comments = 6,
		DiscountType = 7,
		DiscountText = 8,
		ChargedTo = 9,
		Discount = 10,
		DiscountCategory = 11,
		WhichProducts = 12,
		WhichShops = 13,
		MktApplicableFor = 14,
		IsAllTime = 15,
		DiscountStartTime = 16,
		DiscountEndtime = 17,
		IsAllDays = 18,
		DaysofWeeks = 19,
		DiscountDuration = 20,
		Is_campaign = 21,
		Which_Customer_Type = 22,
		EnteredUser = 23,
		EnterDate = 24,
		EditedUser = 25,
		EditedDate = 26,
		IsShopBasedPrice = 28
	}

	private enum EnumGridShopList
	{
		@checked,
		ShopId,
		ShopCode,
		ShopName
	}

	private enum EnumGridProductList
	{
		LineItem,
		Checked,
		ProductID,
		ProductNumber,
		ProductName,
		Discount,
		DiscountType,
		SelectProductItemID,
		size,
		Combination,
		ProductItemId,
		Action,
		DiscountProductID,
		DiscountCategory,
		RetailPrice,
		IsNegativePrice
	}

	private enum EnumProductSearch
	{
		SINGLEPRODUCT,
		MULTIPLEPRODUCT
	}

	private enum EnumGridDaysList
	{
		@checked,
		ID,
		Days
	}

	private enum EnumDiscountValue
	{
		Flat_Price,
		Flat_Discount,
		Percentage,
		Qty_Disc_Percentage,
		Value_Discount,
		Unit_Discount,
		Qty_Disc_Value,
		Buy_X_Get_Y_Free,
		Buy_1_Get_1_Free,
		Quantity_Break_Discount,
		Products_Discount_on_Qty,
		Invoice_Discount_on_Qty,
		Invoice_Discount_on_Amount
	}

	private enum EnumChargeToValue
	{
		Invoice,
		Product
	}

	private enum EnumOptionSelected
	{
		All,
		Selected
	}

	private enum EnumMultiLableText
	{
		Price,
		Percentage,
		Quantity,
		Unit,
		Discount
	}

	private enum EnumMultiTaskLabel
	{
		Percentage,
		InvAmt,
		Value
	}

	private enum EnumGridCustomerType
	{
		@checked,
		Id,
		CustomerCode,
		CustomerName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDiscount")]
	private TabControl _TabDiscount;

	[AccessedThroughProperty("TabPgDiscount")]
	private TabPage _TabPgDiscount;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpMultipleMemberSearch")]
	private GroupBox _grpMultipleMemberSearch;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblDiscEndDate")]
	private Label _lblDiscEndDate;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblDiscStartDate")]
	private Label _lblDiscStartDate;

	[AccessedThroughProperty("cboDiscountType")]
	private ComboBox _cboDiscountType;

	[AccessedThroughProperty("lblDiscType")]
	private Label _lblDiscType;

	[AccessedThroughProperty("lblDiscName")]
	private Label _lblDiscName;

	[AccessedThroughProperty("txtDiscName")]
	private TextBox _txtDiscName;

	[AccessedThroughProperty("grpAvaliableRange")]
	private GroupBox _grpAvaliableRange;

	[AccessedThroughProperty("lblEndTime")]
	private Label _lblEndTime;

	[AccessedThroughProperty("lblStartTime")]
	private Label _lblStartTime;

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

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("cboChargeTo")]
	private ComboBox _cboChargeTo;

	[AccessedThroughProperty("lblChargeTo")]
	private Label _lblChargeTo;

	[AccessedThroughProperty("lblPercentage")]
	private Label _lblPercentage;

	[AccessedThroughProperty("txtDiscPer")]
	private TextBox _txtDiscPer;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkAllTimes")]
	private CheckBox _chkAllTimes;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("optSelectedSale")]
	private RadioButton _optSelectedSale;

	[AccessedThroughProperty("optAllSale")]
	private RadioButton _optAllSale;

	[AccessedThroughProperty("optSelectedShops")]
	private RadioButton _optSelectedShops;

	[AccessedThroughProperty("optAllShops")]
	private RadioButton _optAllShops;

	[AccessedThroughProperty("optSelectedProducts")]
	private RadioButton _optSelectedProducts;

	[AccessedThroughProperty("optAllProducts")]
	private RadioButton _optAllProducts;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("btnSelectedDays")]
	private Button _btnSelectedDays;

	[AccessedThroughProperty("optSelectedDays")]
	private RadioButton _optSelectedDays;

	[AccessedThroughProperty("optAllDays")]
	private RadioButton _optAllDays;

	[AccessedThroughProperty("btnSelectedShops")]
	private Button _btnSelectedShops;

	[AccessedThroughProperty("btnSelectedProducts")]
	private Button _btnSelectedProducts;

	[AccessedThroughProperty("lblSelectedDays")]
	private Label _lblSelectedDays;

	[AccessedThroughProperty("lblAllDays")]
	private Label _lblAllDays;

	[AccessedThroughProperty("btnCloseShopList")]
	private Button _btnCloseShopList;

	[AccessedThroughProperty("btnCloseDaysList")]
	private Button _btnCloseDaysList;

	[AccessedThroughProperty("lblMultiTask")]
	private Label _lblMultiTask;

	[AccessedThroughProperty("txtMultiTask")]
	private TextBox _txtMultiTask;

	[AccessedThroughProperty("ChkDiscCategory")]
	private CheckBox _ChkDiscCategory;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grpProdContainer")]
	private GroupBox _grpProdContainer;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("dtpEndTime")]
	private DateTimePicker _dtpEndTime;

	[AccessedThroughProperty("dtpStartTime")]
	private DateTimePicker _dtpStartTime;

	[AccessedThroughProperty("grpShop")]
	private GroupBox _grpShop;

	[AccessedThroughProperty("grdShops")]
	private GridEX _grdShops;

	[AccessedThroughProperty("grpDays")]
	private GroupBox _grpDays;

	[AccessedThroughProperty("grdDaysSelection")]
	private GridEX _grdDaysSelection;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ChkAllShops")]
	private CheckBox _ChkAllShops;

	[AccessedThroughProperty("grpMembership")]
	private GroupBox _grpMembership;

	[AccessedThroughProperty("chkIsCampaignDisc")]
	private CheckBox _chkIsCampaignDisc;

	[AccessedThroughProperty("rdSelectedCustomers")]
	private RadioButton _rdSelectedCustomers;

	[AccessedThroughProperty("btnCustomerTypes")]
	private Button _btnCustomerTypes;

	[AccessedThroughProperty("rdAllCustomers")]
	private RadioButton _rdAllCustomers;

	[AccessedThroughProperty("grpCustomerTypes")]
	private GroupBox _grpCustomerTypes;

	[AccessedThroughProperty("grdCustomerTypes")]
	private GridEX _grdCustomerTypes;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnValidateDiscount")]
	private Button _btnValidateDiscount;

	[AccessedThroughProperty("btnShowBuyXGetYFree")]
	private Button _btnShowBuyXGetYFree;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnCustomerType")]
	private ToolStripMenuItem _btnCustomerType;

	[AccessedThroughProperty("btnSR")]
	private ToolStripMenuItem _btnSR;

	[AccessedThroughProperty("grpGetInvoiceDiscount")]
	private GroupBox _grpGetInvoiceDiscount;

	[AccessedThroughProperty("grdInvoiceDiscount")]
	private GridEX _grdInvoiceDiscount;

	[AccessedThroughProperty("chkCustomerType")]
	private CheckBox _chkCustomerType;

	[AccessedThroughProperty("grpProducts")]
	private GroupBox _grpProducts;

	[AccessedThroughProperty("btnSKULoader")]
	private Button _btnSKULoader;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("chkSelectAllProdinGrid")]
	private CheckBox _chkSelectAllProdinGrid;

	[AccessedThroughProperty("btnCloseGrid")]
	private Button _btnCloseGrid;

	[AccessedThroughProperty("grpProdCtrlContainer")]
	private GroupBox _grpProdCtrlContainer;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("btnProductExecute")]
	private Button _btnProductExecute;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("UiCtrlProductCode")]
	private uiCtrlProductCode _UiCtrlProductCode;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("btnProductsQriteria")]
	private Button _btnProductsQriteria;

	[AccessedThroughProperty("UiCtrlGridBarProduct")]
	private uiCtrlGridBar _UiCtrlGridBarProduct;

	[AccessedThroughProperty("grdProducts")]
	private GridEX _grdProducts;

	[AccessedThroughProperty("IsShopBasedPrice")]
	private CheckBox _IsShopBasedPrice;

	private NameValueCollection mobjControlList;

	private Discount mobjModel;

	private int intDiscountType;

	private int intPKID;

	private bool blnDiscountLoad;

	private bool blnNewSelection;

	private string SelectedShopsID;

	private string SelectedCustomerTypeID;

	private string SelectedProductItemID;

	private string ListOfSelectedProductDisc;

	private string ListOfSelectedProductDiscType;

	private bool blnisNewSelection;

	private string WhichProduct;

	private string PvtMODE;

	private int DiscRound;

	private string ListOfDeletedIDs;

	private string strNonExistentProducts;

	private bool blnIsControlReset;

	private StringBuilder strProdNotFound;

	private bool blnClearGridPressed;

	private string strSavedType;

	private string strNewType;

	private double dblSavedDiscValue;

	private ReportTemplate objModalXReportTemplate;

	private ReportTemplate objModalYReportTemplate;

	private int SavedDiscountType;

	private string ShopBasedId;

	private string _QtyDiscountConfig;

	private DataTable _DtProductsX;

	private DataTable _DtProductsY;

	private DataTable _DtProductsTier;

	private int _intQuantityOfX;

	private int _intDiscountPerOnY;

	private string _XReportReference;

	private string _XTemplateName;

	private int _XTempateID;

	private string _XReportTitle;

	private byte _XDefaultFlag;

	private byte _XDateTypeRangeFlagFrom;

	private DateTime? _XFromDate;

	private DateTime? _XToDate;

	private double _XRelativeDaysFrom;

	private string _XFromProductCode;

	private string _XToProductCode;

	private byte _XBasciAdvanceQueryTypeFlag;

	private string _XAdvanceQuery;

	private string _XAdvanceComments;

	private string _XLineItemIDs;

	private string _XCategoryIDs;

	private string _XGroupIDs;

	private string _XShopIDs;

	private string _XProductBaseAttribute1;

	private string _XProductBaseAttribute2;

	private string _XSalePersonIDs;

	private byte _XDateTypeRangeFlagTo;

	private double _XRelativeDaysTo;

	private Hashtable _XHashTable;

	private bool _blnXYProductsRefereshed;

	private string _YReportReference;

	private string _YTemplateName;

	private int _YTempateID;

	private string _YReportTitle;

	private byte _YDefaultFlag;

	private byte _YDateTypeRangeFlagFrom;

	private DateTime? _YFromDate;

	private DateTime? _YToDate;

	private double _YRelativeDaysFrom;

	private string _YFromProductCode;

	private string _YToProductCode;

	private byte _YBasciAdvanceQueryTypeFlag;

	private string _YAdvanceQuery;

	private string _YAdvanceComments;

	private string _YLineItemIDs;

	private string _YCategoryIDs;

	private string _YGroupIDs;

	private string _YShopIDs;

	private string _YProductBaseAttribute1;

	private string _YProductBaseAttribute2;

	private string _YSalePersonIDs;

	private byte _YDateTypeRangeFlagTo;

	private double _YRelativeDaysTo;

	private Hashtable _YHashTable;

	internal virtual TabControl TabDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDiscount = value;
		}
	}

	internal virtual TabPage TabPgDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgDiscount = value;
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

	internal virtual GroupBox grpMultipleMemberSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMultipleMemberSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMultipleMemberSearch = value;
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

	internal virtual Label lblDiscEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual Label lblDiscStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscStartDate = value;
		}
	}

	internal virtual ComboBox cboDiscountType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboDiscountType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboDiscountType_SelectedIndexChanged;
			if (_cboDiscountType != null)
			{
				_cboDiscountType.SelectedIndexChanged -= value2;
			}
			_cboDiscountType = value;
			if (_cboDiscountType != null)
			{
				_cboDiscountType.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblDiscType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscType = value;
		}
	}

	internal virtual Label lblDiscName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscName = value;
		}
	}

	internal virtual TextBox txtDiscName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscName = value;
		}
	}

	internal virtual GroupBox grpAvaliableRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAvaliableRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAvaliableRange = value;
		}
	}

	internal virtual Label lblEndTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndTime = value;
		}
	}

	internal virtual Label lblStartTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartTime = value;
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

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual ComboBox cboChargeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboChargeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboChargeTo_SelectedIndexChanged;
			if (_cboChargeTo != null)
			{
				_cboChargeTo.SelectedIndexChanged -= value2;
			}
			_cboChargeTo = value;
			if (_cboChargeTo != null)
			{
				_cboChargeTo.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblChargeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblChargeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblChargeTo = value;
		}
	}

	internal virtual Label lblPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPercentage = value;
		}
	}

	internal virtual TextBox txtDiscPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtDiscPer_Validated;
			EventHandler value3 = txtDiscPer_TextChanged;
			if (_txtDiscPer != null)
			{
				_txtDiscPer.Validated -= value2;
				_txtDiscPer.TextChanged -= value3;
			}
			_txtDiscPer = value;
			if (_txtDiscPer != null)
			{
				_txtDiscPer.Validated += value2;
				_txtDiscPer.TextChanged += value3;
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

	internal virtual CheckBox chkAllTimes
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllTimes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllTimes_CheckedChanged;
			if (_chkAllTimes != null)
			{
				_chkAllTimes.CheckedChanged -= value2;
			}
			_chkAllTimes = value;
			if (_chkAllTimes != null)
			{
				_chkAllTimes.CheckedChanged += value2;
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

	internal virtual RadioButton optSelectedSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSelectedSale = value;
		}
	}

	internal virtual RadioButton optAllSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllSale = value;
		}
	}

	internal virtual RadioButton optSelectedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelectedShops_CheckedChanged;
			if (_optSelectedShops != null)
			{
				_optSelectedShops.CheckedChanged -= value2;
			}
			_optSelectedShops = value;
			if (_optSelectedShops != null)
			{
				_optSelectedShops.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAllShops_CheckedChanged;
			if (_optAllShops != null)
			{
				_optAllShops.CheckedChanged -= value2;
			}
			_optAllShops = value;
			if (_optAllShops != null)
			{
				_optAllShops.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSelectedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelectedProducts_CheckedChanged;
			if (_optSelectedProducts != null)
			{
				_optSelectedProducts.CheckedChanged -= value2;
			}
			_optSelectedProducts = value;
			if (_optSelectedProducts != null)
			{
				_optSelectedProducts.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAllProducts_CheckedChanged;
			if (_optAllProducts != null)
			{
				_optAllProducts.CheckedChanged -= value2;
			}
			_optAllProducts = value;
			if (_optAllProducts != null)
			{
				_optAllProducts.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSortOrder_TextChanged;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.TextChanged -= value2;
			}
			_txtSortOrder = value;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.TextChanged += value2;
			}
		}
	}

	internal virtual Button btnSelectedDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectedDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectedDays_Click;
			if (_btnSelectedDays != null)
			{
				_btnSelectedDays.Click -= value2;
			}
			_btnSelectedDays = value;
			if (_btnSelectedDays != null)
			{
				_btnSelectedDays.Click += value2;
			}
		}
	}

	internal virtual RadioButton optSelectedDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelectedDays_CheckedChanged;
			if (_optSelectedDays != null)
			{
				_optSelectedDays.CheckedChanged -= value2;
			}
			_optSelectedDays = value;
			if (_optSelectedDays != null)
			{
				_optSelectedDays.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAllDays_CheckedChanged;
			if (_optAllDays != null)
			{
				_optAllDays.CheckedChanged -= value2;
			}
			_optAllDays = value;
			if (_optAllDays != null)
			{
				_optAllDays.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnSelectedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectedShops_EnabledChanged;
			EventHandler value3 = btnSelectedShops_Click;
			if (_btnSelectedShops != null)
			{
				_btnSelectedShops.EnabledChanged -= value2;
				_btnSelectedShops.Click -= value3;
			}
			_btnSelectedShops = value;
			if (_btnSelectedShops != null)
			{
				_btnSelectedShops.EnabledChanged += value2;
				_btnSelectedShops.Click += value3;
			}
		}
	}

	internal virtual Button btnSelectedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectedProducts_EnabledChanged;
			EventHandler value3 = btnSelectedProducts_Click;
			if (_btnSelectedProducts != null)
			{
				_btnSelectedProducts.EnabledChanged -= value2;
				_btnSelectedProducts.Click -= value3;
			}
			_btnSelectedProducts = value;
			if (_btnSelectedProducts != null)
			{
				_btnSelectedProducts.EnabledChanged += value2;
				_btnSelectedProducts.Click += value3;
			}
		}
	}

	internal virtual Label lblSelectedDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedDays = value;
		}
	}

	internal virtual Label lblAllDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllDays = value;
		}
	}

	internal virtual Button btnCloseShopList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseShopList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseShopList_Click;
			if (_btnCloseShopList != null)
			{
				_btnCloseShopList.Click -= value2;
			}
			_btnCloseShopList = value;
			if (_btnCloseShopList != null)
			{
				_btnCloseShopList.Click += value2;
			}
		}
	}

	internal virtual Button btnCloseDaysList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseDaysList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseDaysList_Click;
			if (_btnCloseDaysList != null)
			{
				_btnCloseDaysList.Click -= value2;
			}
			_btnCloseDaysList = value;
			if (_btnCloseDaysList != null)
			{
				_btnCloseDaysList.Click += value2;
			}
		}
	}

	internal virtual Label lblMultiTask
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMultiTask;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMultiTask = value;
		}
	}

	internal virtual TextBox txtMultiTask
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMultiTask;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMultiTask_Validated;
			EventHandler value3 = txtMultiTask_TextChanged;
			if (_txtMultiTask != null)
			{
				_txtMultiTask.Validated -= value2;
				_txtMultiTask.TextChanged -= value3;
			}
			_txtMultiTask = value;
			if (_txtMultiTask != null)
			{
				_txtMultiTask.Validated += value2;
				_txtMultiTask.TextChanged += value3;
			}
		}
	}

	internal virtual CheckBox ChkDiscCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkDiscCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkDiscCategory = value;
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

	internal virtual GroupBox grpProdContainer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProdContainer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProdContainer = value;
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

	internal virtual DateTimePicker dtpEndTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndTime = value;
		}
	}

	internal virtual DateTimePicker dtpStartTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartTime = value;
		}
	}

	internal virtual GroupBox grpShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpShop_Enter;
			if (_grpShop != null)
			{
				_grpShop.Enter -= value2;
			}
			_grpShop = value;
			if (_grpShop != null)
			{
				_grpShop.Enter += value2;
			}
		}
	}

	internal virtual GridEX grdShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShops = value;
		}
	}

	internal virtual GroupBox grpDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDays = value;
		}
	}

	internal virtual GridEX grdDaysSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDaysSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDaysSelection = value;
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

	internal virtual CheckBox ChkAllShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkAllShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkAllShops_CheckedChanged;
			if (_ChkAllShops != null)
			{
				_ChkAllShops.CheckedChanged -= value2;
			}
			_ChkAllShops = value;
			if (_ChkAllShops != null)
			{
				_ChkAllShops.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpMembership
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMembership;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMembership = value;
		}
	}

	internal virtual CheckBox chkIsCampaignDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsCampaignDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsCampaignDisc_CheckedChanged;
			if (_chkIsCampaignDisc != null)
			{
				_chkIsCampaignDisc.CheckedChanged -= value2;
			}
			_chkIsCampaignDisc = value;
			if (_chkIsCampaignDisc != null)
			{
				_chkIsCampaignDisc.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdSelectedCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdSelectedCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdSelectedCustomers = value;
		}
	}

	internal virtual Button btnCustomerTypes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerTypes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerTypes_Click;
			if (_btnCustomerTypes != null)
			{
				_btnCustomerTypes.Click -= value2;
			}
			_btnCustomerTypes = value;
			if (_btnCustomerTypes != null)
			{
				_btnCustomerTypes.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdAllCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdAllCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdAllCustomers_CheckedChanged;
			if (_rdAllCustomers != null)
			{
				_rdAllCustomers.CheckedChanged -= value2;
			}
			_rdAllCustomers = value;
			if (_rdAllCustomers != null)
			{
				_rdAllCustomers.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpCustomerTypes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerTypes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerTypes = value;
		}
	}

	internal virtual GridEX grdCustomerTypes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerTypes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomerTypes = value;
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

	internal virtual Button btnValidateDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnValidateDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnValidateDiscount_Click;
			if (_btnValidateDiscount != null)
			{
				_btnValidateDiscount.Click -= value2;
			}
			_btnValidateDiscount = value;
			if (_btnValidateDiscount != null)
			{
				_btnValidateDiscount.Click += value2;
			}
		}
	}

	internal virtual Button btnShowBuyXGetYFree
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowBuyXGetYFree;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowBuyXGetYFree_Click;
			if (_btnShowBuyXGetYFree != null)
			{
				_btnShowBuyXGetYFree.Click -= value2;
			}
			_btnShowBuyXGetYFree = value;
			if (_btnShowBuyXGetYFree != null)
			{
				_btnShowBuyXGetYFree.Click += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnDefProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefProducts_Click;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click -= value2;
			}
			_btnDefProducts = value;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerType_Click;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click -= value2;
			}
			_btnCustomerType = value;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSR_Click;
			if (_btnSR != null)
			{
				_btnSR.Click -= value2;
			}
			_btnSR = value;
			if (_btnSR != null)
			{
				_btnSR.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpGetInvoiceDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGetInvoiceDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGetInvoiceDiscount = value;
		}
	}

	internal virtual GridEX grdInvoiceDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdInvoiceDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdInvoiceDiscount_CellUpdated;
			if (_grdInvoiceDiscount != null)
			{
				_grdInvoiceDiscount.CellUpdated -= value2;
			}
			_grdInvoiceDiscount = value;
			if (_grdInvoiceDiscount != null)
			{
				_grdInvoiceDiscount.CellUpdated += value2;
			}
		}
	}

	internal virtual CheckBox chkCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCustomerType_CheckedChanged;
			if (_chkCustomerType != null)
			{
				_chkCustomerType.CheckedChanged -= value2;
			}
			_chkCustomerType = value;
			if (_chkCustomerType != null)
			{
				_chkCustomerType.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProducts = value;
		}
	}

	internal virtual Button btnSKULoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSKULoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSKULoader_Click;
			if (_btnSKULoader != null)
			{
				_btnSKULoader.Click -= value2;
			}
			_btnSKULoader = value;
			if (_btnSKULoader != null)
			{
				_btnSKULoader.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkSelectAllProdinGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllProdinGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllProdinGrid_CheckedChanged;
			if (_chkSelectAllProdinGrid != null)
			{
				_chkSelectAllProdinGrid.CheckedChanged -= value2;
			}
			_chkSelectAllProdinGrid = value;
			if (_chkSelectAllProdinGrid != null)
			{
				_chkSelectAllProdinGrid.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnCloseGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseGrid_Click;
			if (_btnCloseGrid != null)
			{
				_btnCloseGrid.Click -= value2;
			}
			_btnCloseGrid = value;
			if (_btnCloseGrid != null)
			{
				_btnCloseGrid.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpProdCtrlContainer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProdCtrlContainer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpProdCtrlContainer_VisibleChanged;
			if (_grpProdCtrlContainer != null)
			{
				_grpProdCtrlContainer.VisibleChanged -= value2;
			}
			_grpProdCtrlContainer = value;
			if (_grpProdCtrlContainer != null)
			{
				_grpProdCtrlContainer.VisibleChanged += value2;
			}
		}
	}

	internal virtual Button btnProductCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductCancel_Click;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click -= value2;
			}
			_btnProductCancel = value;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnProductExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductExecute_Click;
			if (_btnProductExecute != null)
			{
				_btnProductExecute.Click -= value2;
			}
			_btnProductExecute = value;
			if (_btnProductExecute != null)
			{
				_btnProductExecute.Click += value2;
			}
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

	internal virtual uiCtrlProductCode UiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode_GetProduct;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct -= obj;
			}
			_UiCtrlProductCode = value;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual Button btnClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.Click -= value2;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.Click += value2;
			}
		}
	}

	internal virtual Button btnProductsQriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductsQriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductsQriteria_Click;
			if (_btnProductsQriteria != null)
			{
				_btnProductsQriteria.Click -= value2;
			}
			_btnProductsQriteria = value;
			if (_btnProductsQriteria != null)
			{
				_btnProductsQriteria.Click += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBarProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarProduct = value;
		}
	}

	internal virtual GridEX grdProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = grdProducts_KeyPress;
			if (_grdProducts != null)
			{
				_grdProducts.KeyPress -= value2;
			}
			_grdProducts = value;
			if (_grdProducts != null)
			{
				_grdProducts.KeyPress += value2;
			}
		}
	}

	internal virtual CheckBox IsShopBasedPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _IsShopBasedPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IsShopBasedPrice_Click;
			if (_IsShopBasedPrice != null)
			{
				_IsShopBasedPrice.Click -= value2;
			}
			_IsShopBasedPrice = value;
			if (_IsShopBasedPrice != null)
			{
				_IsShopBasedPrice.Click += value2;
			}
		}
	}

	public string QtyDiscountConfig
	{
		get
		{
			return _QtyDiscountConfig;
		}
		set
		{
			_QtyDiscountConfig = value;
		}
	}

	public DataTable DtProductsX
	{
		get
		{
			return _DtProductsX;
		}
		set
		{
			_DtProductsX = value;
		}
	}

	public DataTable DtProductsY
	{
		get
		{
			return _DtProductsY;
		}
		set
		{
			_DtProductsY = value;
		}
	}

	public DataTable DtProductsTier
	{
		get
		{
			return _DtProductsTier;
		}
		set
		{
			_DtProductsTier = value;
		}
	}

	public int intQuantityOfX
	{
		get
		{
			return _intQuantityOfX;
		}
		set
		{
			_intQuantityOfX = value;
		}
	}

	public int intDiscountPerOnY
	{
		get
		{
			return _intDiscountPerOnY;
		}
		set
		{
			_intDiscountPerOnY = value;
		}
	}

	public Hashtable XHashTable
	{
		get
		{
			return _XHashTable;
		}
		set
		{
			_XHashTable = value;
		}
	}

	public double XRelativeDaysTo
	{
		get
		{
			return _XRelativeDaysTo;
		}
		set
		{
			_XRelativeDaysTo = value;
		}
	}

	public byte XDateTypeRangeFlagTo
	{
		get
		{
			return _XDateTypeRangeFlagTo;
		}
		set
		{
			_XDateTypeRangeFlagTo = value;
		}
	}

	public string XSalePersonIDs
	{
		get
		{
			return _XSalePersonIDs;
		}
		set
		{
			_XSalePersonIDs = value;
		}
	}

	public string XProductBaseAttribute2
	{
		get
		{
			return _XProductBaseAttribute2;
		}
		set
		{
			_XProductBaseAttribute2 = value;
		}
	}

	public string XProductBaseAttribute1
	{
		get
		{
			return _XProductBaseAttribute1;
		}
		set
		{
			_XProductBaseAttribute1 = value;
		}
	}

	public string XShopIDs
	{
		get
		{
			return _XShopIDs;
		}
		set
		{
			_XShopIDs = value;
		}
	}

	public string XGroupIDs
	{
		get
		{
			return _XGroupIDs;
		}
		set
		{
			_XGroupIDs = value;
		}
	}

	public string XCategoryIDs
	{
		get
		{
			return _XCategoryIDs;
		}
		set
		{
			_XCategoryIDs = value;
		}
	}

	public string XLineItemIDs
	{
		get
		{
			return _XLineItemIDs;
		}
		set
		{
			_XLineItemIDs = value;
		}
	}

	public string XAdvanceComments
	{
		get
		{
			return _XAdvanceComments;
		}
		set
		{
			_XAdvanceComments = value;
		}
	}

	public string XAdvanceQuery
	{
		get
		{
			return _XAdvanceQuery;
		}
		set
		{
			_XAdvanceQuery = value;
		}
	}

	public byte XBasicAdvanceQueryTypeFlag
	{
		get
		{
			return _XBasciAdvanceQueryTypeFlag;
		}
		set
		{
			_XBasciAdvanceQueryTypeFlag = value;
		}
	}

	public string XToProductCode
	{
		get
		{
			return _XToProductCode;
		}
		set
		{
			_XToProductCode = value;
		}
	}

	public string XFromProductCode
	{
		get
		{
			return _XFromProductCode;
		}
		set
		{
			_XFromProductCode = value;
		}
	}

	public double XRelativeDaysFrom
	{
		get
		{
			return _XRelativeDaysFrom;
		}
		set
		{
			_XRelativeDaysFrom = value;
		}
	}

	public DateTime? XToDate
	{
		get
		{
			return _XToDate;
		}
		set
		{
			_XToDate = value;
		}
	}

	public DateTime? XFromDate
	{
		get
		{
			return _XFromDate;
		}
		set
		{
			_XFromDate = value;
		}
	}

	public byte XDateTypeRangeFlagFrom
	{
		get
		{
			return _XDateTypeRangeFlagFrom;
		}
		set
		{
			_XDateTypeRangeFlagFrom = value;
		}
	}

	public byte XDefaultFlag
	{
		get
		{
			return _XDefaultFlag;
		}
		set
		{
			_XDefaultFlag = value;
		}
	}

	public string XReportTitle
	{
		get
		{
			return _XReportTitle;
		}
		set
		{
			_XReportTitle = value;
		}
	}

	public int XTemplateID
	{
		get
		{
			return _XTempateID;
		}
		set
		{
			_XTempateID = value;
		}
	}

	public string XReportReference
	{
		get
		{
			return _XReportReference;
		}
		set
		{
			_XReportReference = value;
		}
	}

	public string XTemplateName
	{
		get
		{
			return _XTemplateName;
		}
		set
		{
			_XTemplateName = value;
		}
	}

	public bool blnXYProductsRefereshed
	{
		get
		{
			return _blnXYProductsRefereshed;
		}
		set
		{
			_blnXYProductsRefereshed = value;
		}
	}

	public Hashtable YHashTable
	{
		get
		{
			return _YHashTable;
		}
		set
		{
			_YHashTable = value;
		}
	}

	public double YRelativeDaysTo
	{
		get
		{
			return _YRelativeDaysTo;
		}
		set
		{
			_YRelativeDaysTo = value;
		}
	}

	public byte YDateTypeRangeFlagTo
	{
		get
		{
			return _YDateTypeRangeFlagTo;
		}
		set
		{
			_YDateTypeRangeFlagTo = value;
		}
	}

	public string YSalePersonIDs
	{
		get
		{
			return _YSalePersonIDs;
		}
		set
		{
			_YSalePersonIDs = value;
		}
	}

	public string YProductBaseAttribute2
	{
		get
		{
			return _YProductBaseAttribute2;
		}
		set
		{
			_YProductBaseAttribute2 = value;
		}
	}

	public string YProductBaseAttribute1
	{
		get
		{
			return _YProductBaseAttribute1;
		}
		set
		{
			_YProductBaseAttribute1 = value;
		}
	}

	public string YShopIDs
	{
		get
		{
			return _YShopIDs;
		}
		set
		{
			_YShopIDs = value;
		}
	}

	public string YGroupIDs
	{
		get
		{
			return _YGroupIDs;
		}
		set
		{
			_YGroupIDs = value;
		}
	}

	public string YCategoryIDs
	{
		get
		{
			return _YCategoryIDs;
		}
		set
		{
			_YCategoryIDs = value;
		}
	}

	public string YLineItemIDs
	{
		get
		{
			return _YLineItemIDs;
		}
		set
		{
			_YLineItemIDs = value;
		}
	}

	public string YAdvanceComments
	{
		get
		{
			return _YAdvanceComments;
		}
		set
		{
			_YAdvanceComments = value;
		}
	}

	public string YAdvanceQuery
	{
		get
		{
			return _YAdvanceQuery;
		}
		set
		{
			_YAdvanceQuery = value;
		}
	}

	public byte YBasicAdvanceQueryTypeFlag
	{
		get
		{
			return _YBasciAdvanceQueryTypeFlag;
		}
		set
		{
			_YBasciAdvanceQueryTypeFlag = value;
		}
	}

	public string YToProductCode
	{
		get
		{
			return _YToProductCode;
		}
		set
		{
			_YToProductCode = value;
		}
	}

	public string YFromProductCode
	{
		get
		{
			return _YFromProductCode;
		}
		set
		{
			_YFromProductCode = value;
		}
	}

	public double YRelativeDaysFrom
	{
		get
		{
			return _YRelativeDaysFrom;
		}
		set
		{
			_YRelativeDaysFrom = value;
		}
	}

	public DateTime? YToDate
	{
		get
		{
			return _YToDate;
		}
		set
		{
			_YToDate = value;
		}
	}

	public DateTime? YFromDate
	{
		get
		{
			return _YFromDate;
		}
		set
		{
			_YFromDate = value;
		}
	}

	public byte YDateTypeRangeFlagFrom
	{
		get
		{
			return _YDateTypeRangeFlagFrom;
		}
		set
		{
			_YDateTypeRangeFlagFrom = value;
		}
	}

	public byte YDefaultFlag
	{
		get
		{
			return _YDefaultFlag;
		}
		set
		{
			_YDefaultFlag = value;
		}
	}

	public string YReportTitle
	{
		get
		{
			return _YReportTitle;
		}
		set
		{
			_YReportTitle = value;
		}
	}

	public int YTemplateID
	{
		get
		{
			return _YTempateID;
		}
		set
		{
			_YTempateID = value;
		}
	}

	public string YReportReference
	{
		get
		{
			return _YReportReference;
		}
		set
		{
			_YReportReference = value;
		}
	}

	public string YTemplateName
	{
		get
		{
			return _YTemplateName;
		}
		set
		{
			_YTemplateName = value;
		}
	}

	public frmDiscounts()
	{
		base.AutoSizeChanged += frmDiscounts_AutoSizeChanged;
		base.Leave += frmDiscounts_Leave;
		base.Load += frmDiscount_Load;
		base.Activated += frmDiscount_Activated;
		base.KeyPress += frmDiscounts_KeyPress;
		base.FormClosing += frmDiscounts_FormClosing;
		base.Resize += frmEmployeeType_Resize;
		base.KeyDown += frmDiscount_KeyDown;
		__ENCAddToList(this);
		DiscRound = 2;
		strNonExistentProducts = "Following products are not defined in system...\r\n\r\n";
		blnIsControlReset = false;
		strProdNotFound = new StringBuilder();
		strSavedType = "";
		strNewType = "";
		dblSavedDiscValue = 0.0;
		SavedDiscountType = 0;
		ShopBasedId = null;
		_intQuantityOfX = 0;
		_intDiscountPerOnY = 0;
		_XReportReference = string.Empty;
		_XTemplateName = string.Empty;
		_XTempateID = 0;
		_XReportTitle = string.Empty;
		_XDefaultFlag = 0;
		_XDateTypeRangeFlagFrom = 0;
		_XRelativeDaysFrom = 0.0;
		_XFromProductCode = string.Empty;
		_XToProductCode = string.Empty;
		_XBasciAdvanceQueryTypeFlag = 0;
		_XAdvanceQuery = string.Empty;
		_XAdvanceComments = string.Empty;
		_XLineItemIDs = string.Empty;
		_XCategoryIDs = string.Empty;
		_XGroupIDs = string.Empty;
		_XShopIDs = string.Empty;
		_XProductBaseAttribute1 = string.Empty;
		_XProductBaseAttribute2 = string.Empty;
		_XSalePersonIDs = string.Empty;
		_XDateTypeRangeFlagTo = 0;
		_XRelativeDaysTo = 0.0;
		_blnXYProductsRefereshed = false;
		_YReportReference = string.Empty;
		_YTemplateName = string.Empty;
		_YTempateID = 0;
		_YReportTitle = string.Empty;
		_YDefaultFlag = 0;
		_YDateTypeRangeFlagFrom = 0;
		_YRelativeDaysFrom = 0.0;
		_YFromProductCode = string.Empty;
		_YToProductCode = string.Empty;
		_YBasciAdvanceQueryTypeFlag = 0;
		_YAdvanceQuery = string.Empty;
		_YAdvanceComments = string.Empty;
		_YLineItemIDs = string.Empty;
		_YCategoryIDs = string.Empty;
		_YGroupIDs = string.Empty;
		_YShopIDs = string.Empty;
		_YProductBaseAttribute1 = string.Empty;
		_YProductBaseAttribute2 = string.Empty;
		_YSalePersonIDs = string.Empty;
		_YDateTypeRangeFlagTo = 0;
		_YRelativeDaysTo = 0.0;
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
		this.TabDiscount = new System.Windows.Forms.TabControl();
		this.TabPgDiscount = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpMultipleMemberSearch = new System.Windows.Forms.GroupBox();
		this.grpProducts = new System.Windows.Forms.GroupBox();
		this.btnSKULoader = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.chkSelectAllProdinGrid = new System.Windows.Forms.CheckBox();
		this.btnCloseGrid = new System.Windows.Forms.Button();
		this.grpProdCtrlContainer = new System.Windows.Forms.GroupBox();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.btnProductExecute = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.UiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnProductsQriteria = new System.Windows.Forms.Button();
		this.UiCtrlGridBarProduct = new Candela.uiCtrlGridBar();
		this.grdProducts = new Janus.Windows.GridEX.GridEX();
		this.grpCustomerTypes = new System.Windows.Forms.GroupBox();
		this.chkCustomerType = new System.Windows.Forms.CheckBox();
		this.grdCustomerTypes = new Janus.Windows.GridEX.GridEX();
		this.Button1 = new System.Windows.Forms.Button();
		this.grpShop = new System.Windows.Forms.GroupBox();
		this.ChkAllShops = new System.Windows.Forms.CheckBox();
		this.grdShops = new Janus.Windows.GridEX.GridEX();
		this.btnCloseShopList = new System.Windows.Forms.Button();
		this.grpGetInvoiceDiscount = new System.Windows.Forms.GroupBox();
		this.grdInvoiceDiscount = new Janus.Windows.GridEX.GridEX();
		this.btnShowBuyXGetYFree = new System.Windows.Forms.Button();
		this.chkIsCampaignDisc = new System.Windows.Forms.CheckBox();
		this.grpMembership = new System.Windows.Forms.GroupBox();
		this.rdSelectedCustomers = new System.Windows.Forms.RadioButton();
		this.btnCustomerTypes = new System.Windows.Forms.Button();
		this.rdAllCustomers = new System.Windows.Forms.RadioButton();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grpDays = new System.Windows.Forms.GroupBox();
		this.grdDaysSelection = new Janus.Windows.GridEX.GridEX();
		this.btnCloseDaysList = new System.Windows.Forms.Button();
		this.ChkDiscCategory = new System.Windows.Forms.CheckBox();
		this.lblMultiTask = new System.Windows.Forms.Label();
		this.txtMultiTask = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.optSelectedSale = new System.Windows.Forms.RadioButton();
		this.optAllSale = new System.Windows.Forms.RadioButton();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.optSelectedShops = new System.Windows.Forms.RadioButton();
		this.btnSelectedShops = new System.Windows.Forms.Button();
		this.optAllShops = new System.Windows.Forms.RadioButton();
		this.grpProdContainer = new System.Windows.Forms.GroupBox();
		this.optSelectedProducts = new System.Windows.Forms.RadioButton();
		this.btnSelectedProducts = new System.Windows.Forms.Button();
		this.optAllProducts = new System.Windows.Forms.RadioButton();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnSelectedDays = new System.Windows.Forms.Button();
		this.optSelectedDays = new System.Windows.Forms.RadioButton();
		this.optAllDays = new System.Windows.Forms.RadioButton();
		this.lblSelectedDays = new System.Windows.Forms.Label();
		this.lblAllDays = new System.Windows.Forms.Label();
		this.cboChargeTo = new System.Windows.Forms.ComboBox();
		this.lblChargeTo = new System.Windows.Forms.Label();
		this.lblPercentage = new System.Windows.Forms.Label();
		this.txtDiscPer = new System.Windows.Forms.TextBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblDiscEndDate = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblDiscStartDate = new System.Windows.Forms.Label();
		this.cboDiscountType = new System.Windows.Forms.ComboBox();
		this.lblDiscType = new System.Windows.Forms.Label();
		this.lblDiscName = new System.Windows.Forms.Label();
		this.txtDiscName = new System.Windows.Forms.TextBox();
		this.grpAvaliableRange = new System.Windows.Forms.GroupBox();
		this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
		this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
		this.lblEndTime = new System.Windows.Forms.Label();
		this.chkAllTimes = new System.Windows.Forms.CheckBox();
		this.lblStartTime = new System.Windows.Forms.Label();
		this.btnValidateDiscount = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSR = new System.Windows.Forms.ToolStripMenuItem();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.IsShopBasedPrice = new System.Windows.Forms.CheckBox();
		this.TabDiscount.SuspendLayout();
		this.TabPgDiscount.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpMultipleMemberSearch.SuspendLayout();
		this.grpProducts.SuspendLayout();
		this.grpProdCtrlContainer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProducts).BeginInit();
		this.grpCustomerTypes.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerTypes).BeginInit();
		this.grpShop.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).BeginInit();
		this.grpGetInvoiceDiscount.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdInvoiceDiscount).BeginInit();
		this.grpMembership.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpDays.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDaysSelection).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpProdContainer.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpAvaliableRange.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabDiscount.Controls.Add(this.TabPgDiscount);
		System.Windows.Forms.TabControl tabDiscount = this.TabDiscount;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		tabDiscount.Location = location;
		System.Windows.Forms.TabControl tabDiscount2 = this.TabDiscount;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDiscount2.Margin = margin;
		this.TabDiscount.Name = "TabDiscount";
		System.Windows.Forms.TabControl tabDiscount3 = this.TabDiscount;
		location = new System.Drawing.Point(0, 0);
		tabDiscount3.Padding = location;
		this.TabDiscount.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDiscount4 = this.TabDiscount;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabDiscount4.Size = size;
		this.TabDiscount.TabIndex = 1;
		this.TabPgDiscount.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDiscount = this.TabPgDiscount;
		location = new System.Drawing.Point(4, 22);
		tabPgDiscount.Location = location;
		System.Windows.Forms.TabPage tabPgDiscount2 = this.TabPgDiscount;
		margin = new System.Windows.Forms.Padding(0);
		tabPgDiscount2.Margin = margin;
		this.TabPgDiscount.Name = "TabPgDiscount";
		System.Windows.Forms.TabPage tabPgDiscount3 = this.TabPgDiscount;
		size = new System.Drawing.Size(1020, 530);
		tabPgDiscount3.Size = size;
		this.TabPgDiscount.TabIndex = 0;
		this.TabPgDiscount.Text = "Discount";
		this.TabPgDiscount.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpMultipleMemberSearch);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 5);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 524);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpMultipleMemberSearch.Controls.Add(this.grpProducts);
		this.grpMultipleMemberSearch.Controls.Add(this.grpCustomerTypes);
		this.grpMultipleMemberSearch.Controls.Add(this.grpShop);
		this.grpMultipleMemberSearch.Controls.Add(this.grpGetInvoiceDiscount);
		this.grpMultipleMemberSearch.Controls.Add(this.btnShowBuyXGetYFree);
		this.grpMultipleMemberSearch.Controls.Add(this.chkIsCampaignDisc);
		this.grpMultipleMemberSearch.Controls.Add(this.grpMembership);
		this.grpMultipleMemberSearch.Controls.Add(this.UiCtrlGridBar1);
		this.grpMultipleMemberSearch.Controls.Add(this.grpDays);
		this.grpMultipleMemberSearch.Controls.Add(this.ChkDiscCategory);
		this.grpMultipleMemberSearch.Controls.Add(this.lblMultiTask);
		this.grpMultipleMemberSearch.Controls.Add(this.txtMultiTask);
		this.grpMultipleMemberSearch.Controls.Add(this.GroupBox3);
		this.grpMultipleMemberSearch.Controls.Add(this.lblComments);
		this.grpMultipleMemberSearch.Controls.Add(this.txtComments);
		this.grpMultipleMemberSearch.Controls.Add(this.lblSortOrder);
		this.grpMultipleMemberSearch.Controls.Add(this.txtSortOrder);
		this.grpMultipleMemberSearch.Controls.Add(this.GroupBox2);
		this.grpMultipleMemberSearch.Controls.Add(this.cboChargeTo);
		this.grpMultipleMemberSearch.Controls.Add(this.lblChargeTo);
		this.grpMultipleMemberSearch.Controls.Add(this.lblPercentage);
		this.grpMultipleMemberSearch.Controls.Add(this.txtDiscPer);
		this.grpMultipleMemberSearch.Controls.Add(this.lblCode);
		this.grpMultipleMemberSearch.Controls.Add(this.txtCode);
		this.grpMultipleMemberSearch.Controls.Add(this.dtpStartDate);
		this.grpMultipleMemberSearch.Controls.Add(this.lblDiscEndDate);
		this.grpMultipleMemberSearch.Controls.Add(this.dtpEndDate);
		this.grpMultipleMemberSearch.Controls.Add(this.lblDiscStartDate);
		this.grpMultipleMemberSearch.Controls.Add(this.cboDiscountType);
		this.grpMultipleMemberSearch.Controls.Add(this.lblDiscType);
		this.grpMultipleMemberSearch.Controls.Add(this.lblDiscName);
		this.grpMultipleMemberSearch.Controls.Add(this.txtDiscName);
		this.grpMultipleMemberSearch.Controls.Add(this.grpAvaliableRange);
		this.grpMultipleMemberSearch.Controls.Add(this.btnValidateDiscount);
		this.grpMultipleMemberSearch.Controls.Add(this.grdAllRecords);
		this.grpMultipleMemberSearch.Controls.Add(this.IsShopBasedPrice);
		System.Windows.Forms.GroupBox groupBox3 = this.grpMultipleMemberSearch;
		location = new System.Drawing.Point(6, 8);
		groupBox3.Location = location;
		this.grpMultipleMemberSearch.Name = "grpMultipleMemberSearch";
		System.Windows.Forms.GroupBox groupBox4 = this.grpMultipleMemberSearch;
		size = new System.Drawing.Size(998, 513);
		groupBox4.Size = size;
		this.grpMultipleMemberSearch.TabIndex = 0;
		this.grpMultipleMemberSearch.TabStop = false;
		this.grpProducts.BackColor = System.Drawing.Color.Gray;
		this.grpProducts.Controls.Add(this.btnSKULoader);
		this.grpProducts.Controls.Add(this.btnLoadProducts);
		this.grpProducts.Controls.Add(this.chkSelectAllProdinGrid);
		this.grpProducts.Controls.Add(this.btnCloseGrid);
		this.grpProducts.Controls.Add(this.grpProdCtrlContainer);
		this.grpProducts.Controls.Add(this.UiCtrlProductCode);
		this.grpProducts.Controls.Add(this.btnClear);
		this.grpProducts.Controls.Add(this.btnProductsQriteria);
		this.grpProducts.Controls.Add(this.UiCtrlGridBarProduct);
		this.grpProducts.Controls.Add(this.grdProducts);
		System.Windows.Forms.GroupBox groupBox5 = this.grpProducts;
		location = new System.Drawing.Point(130, 111);
		groupBox5.Location = location;
		this.grpProducts.Name = "grpProducts";
		System.Windows.Forms.GroupBox groupBox6 = this.grpProducts;
		size = new System.Drawing.Size(795, 395);
		groupBox6.Size = size;
		this.grpProducts.TabIndex = 44;
		this.grpProducts.TabStop = false;
		this.grpProducts.Visible = false;
		System.Windows.Forms.Button button = this.btnSKULoader;
		location = new System.Drawing.Point(641, 14);
		button.Location = location;
		this.btnSKULoader.Name = "btnSKULoader";
		System.Windows.Forms.Button button2 = this.btnSKULoader;
		size = new System.Drawing.Size(73, 22);
		button2.Size = size;
		this.btnSKULoader.TabIndex = 42;
		this.btnSKULoader.Text = "SKU Loader";
		this.btnSKULoader.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnLoadProducts;
		location = new System.Drawing.Point(557, 14);
		button3.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button4 = this.btnLoadProducts;
		size = new System.Drawing.Size(84, 22);
		button4.Size = size;
		this.btnLoadProducts.TabIndex = 41;
		this.btnLoadProducts.Text = "Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		this.chkSelectAllProdinGrid.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAllProdinGrid;
		location = new System.Drawing.Point(155, 18);
		checkBox.Location = location;
		this.chkSelectAllProdinGrid.Name = "chkSelectAllProdinGrid";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAllProdinGrid;
		size = new System.Drawing.Size(37, 17);
		checkBox2.Size = size;
		this.chkSelectAllProdinGrid.TabIndex = 39;
		this.chkSelectAllProdinGrid.Text = "All";
		this.chkSelectAllProdinGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCloseGrid;
		location = new System.Drawing.Point(714, 14);
		button5.Location = location;
		this.btnCloseGrid.Name = "btnCloseGrid";
		System.Windows.Forms.Button button6 = this.btnCloseGrid;
		size = new System.Drawing.Size(70, 22);
		button6.Size = size;
		this.btnCloseGrid.TabIndex = 38;
		this.btnCloseGrid.Tag = "";
		this.btnCloseGrid.Text = "Close Grid";
		this.btnCloseGrid.UseVisualStyleBackColor = true;
		this.grpProdCtrlContainer.Controls.Add(this.btnProductCancel);
		this.grpProdCtrlContainer.Controls.Add(this.btnProductExecute);
		this.grpProdCtrlContainer.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox7 = this.grpProdCtrlContainer;
		location = new System.Drawing.Point(8, 40);
		groupBox7.Location = location;
		this.grpProdCtrlContainer.Name = "grpProdCtrlContainer";
		System.Windows.Forms.GroupBox groupBox8 = this.grpProdCtrlContainer;
		size = new System.Drawing.Size(776, 349);
		groupBox8.Size = size;
		this.grpProdCtrlContainer.TabIndex = 37;
		this.grpProdCtrlContainer.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnProductCancel;
		location = new System.Drawing.Point(582, 31);
		button7.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button8 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 22);
		button8.Size = size;
		this.btnProductCancel.TabIndex = 35;
		this.btnProductCancel.Tag = "";
		this.btnProductCancel.Text = "Cancel";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnProductExecute;
		location = new System.Drawing.Point(673, 31);
		button9.Location = location;
		this.btnProductExecute.Name = "btnProductExecute";
		System.Windows.Forms.Button button10 = this.btnProductExecute;
		size = new System.Drawing.Size(85, 22);
		button10.Size = size;
		this.btnProductExecute.TabIndex = 34;
		this.btnProductExecute.Tag = "";
		this.btnProductExecute.Text = "Execute";
		this.btnProductExecute.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(7, 9);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(769, 331);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 33;
		this.ctrlProductSelection.Visible = false;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.UiCtrlProductCode.AllowHold = false;
		this.UiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode.ApplyLineItemFilter = false;
		this.UiCtrlProductCode.BarcodeType = "";
		this.UiCtrlProductCode.batchNo = "";
		this.UiCtrlProductCode.ClearAfterSelection = true;
		this.UiCtrlProductCode.CombinitionCode = "";
		this.UiCtrlProductCode.CombinitionID = 0;
		this.UiCtrlProductCode.CombinitionName = "";
		this.UiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode.ConFactor = 1.0;
		this.UiCtrlProductCode.CostPrice = 0.0;
		this.UiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode.EditMask = "";
		this.UiCtrlProductCode.EnableMissedSale = false;
		this.UiCtrlProductCode.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode.FilterByLineItemCombo = null;
		this.UiCtrlProductCode.HSCode = "";
		this.UiCtrlProductCode.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode.IsNestedBarcode = false;
		this.UiCtrlProductCode.IsNewRecord = false;
		this.UiCtrlProductCode.IsOneLoadLineItem = false;
		this.UiCtrlProductCode.IsWeightedBarcode = false;
		this.UiCtrlProductCode.KeepFocus = true;
		this.UiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.LastSelectedLineItem = null;
		this.UiCtrlProductCode.LineItemID = 0;
		this.UiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.UiCtrlProductCode;
		location = new System.Drawing.Point(216, 14);
		obj3.Location = location;
		this.UiCtrlProductCode.Name = "UiCtrlProductCode";
		this.UiCtrlProductCode.NestedBarcodeID = 0L;
		this.UiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode.NewMode = false;
		this.UiCtrlProductCode.NotForDiscount = false;
		this.UiCtrlProductCode.Price = 0.0;
		this.UiCtrlProductCode.ProdControl = null;
		this.UiCtrlProductCode.ProductCode = "";
		this.UiCtrlProductCode.ProductCombinitionID = 0;
		this.UiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductID = 0;
		this.UiCtrlProductCode.ProductItemID = 0;
		this.UiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.Remarks = "";
		this.UiCtrlProductCode.RFIDProduct = false;
		this.UiCtrlProductCode.RFIDScanned = true;
		this.UiCtrlProductCode.RFIDWhere = false;
		this.UiCtrlProductCode.RRP = 0.0;
		this.UiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.UiCtrlProductCode;
		size = new System.Drawing.Size(185, 20);
		obj4.Size = size;
		this.UiCtrlProductCode.SizeCode = "";
		this.UiCtrlProductCode.SizeID = 0;
		this.UiCtrlProductCode.SizeName = "";
		this.UiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.Stock = 0.0;
		this.UiCtrlProductCode.SupplierID = "";
		this.UiCtrlProductCode.TabIndex = 36;
		this.UiCtrlProductCode.Tag = "";
		this.UiCtrlProductCode.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode.Unit = "";
		this.UiCtrlProductCode.UsingForSessions = false;
		this.UiCtrlProductCode.VAT = 0.0;
		this.UiCtrlProductCode.VatType = "";
		this.UiCtrlProductCode.VatValue = 0.0;
		this.UiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Button button11 = this.btnClear;
		location = new System.Drawing.Point(496, 14);
		button11.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button12 = this.btnClear;
		size = new System.Drawing.Size(61, 22);
		button12.Size = size;
		this.btnClear.TabIndex = 34;
		this.btnClear.Tag = "";
		this.btnClear.Text = "Clear Grid";
		this.btnClear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnProductsQriteria;
		location = new System.Drawing.Point(411, 14);
		button13.Location = location;
		this.btnProductsQriteria.Name = "btnProductsQriteria";
		System.Windows.Forms.Button button14 = this.btnProductsQriteria;
		size = new System.Drawing.Size(85, 22);
		button14.Size = size;
		this.btnProductsQriteria.TabIndex = 32;
		this.btnProductsQriteria.Tag = "";
		this.btnProductsQriteria.Text = "Select Product";
		this.btnProductsQriteria.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBarProduct = this.UiCtrlGridBarProduct;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBarProduct.Location = location;
		this.UiCtrlGridBarProduct.MyGrid = this.grdProducts;
		this.UiCtrlGridBarProduct.Name = "UiCtrlGridBarProduct";
		Candela.uiCtrlGridBar uiCtrlGridBarProduct2 = this.UiCtrlGridBarProduct;
		size = new System.Drawing.Size(166, 25);
		uiCtrlGridBarProduct2.Size = size;
		this.UiCtrlGridBarProduct.TabIndex = 31;
		this.UiCtrlGridBarProduct.TabStop = false;
		this.grdProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProducts.EmptyRows = true;
		this.grdProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProducts.GroupByBoxVisible = false;
		this.grdProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProducts;
		location = new System.Drawing.Point(4, 37);
		gridEX.Location = location;
		this.grdProducts.Name = "grdProducts";
		this.grdProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProducts;
		size = new System.Drawing.Size(780, 352);
		gridEX2.Size = size;
		this.grdProducts.TabIndex = 28;
		this.grdProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpCustomerTypes.Controls.Add(this.chkCustomerType);
		this.grpCustomerTypes.Controls.Add(this.grdCustomerTypes);
		this.grpCustomerTypes.Controls.Add(this.Button1);
		System.Windows.Forms.GroupBox groupBox9 = this.grpCustomerTypes;
		location = new System.Drawing.Point(575, 105);
		groupBox9.Location = location;
		this.grpCustomerTypes.Name = "grpCustomerTypes";
		System.Windows.Forms.GroupBox groupBox10 = this.grpCustomerTypes;
		size = new System.Drawing.Size(353, 247);
		groupBox10.Size = size;
		this.grpCustomerTypes.TabIndex = 37;
		this.grpCustomerTypes.TabStop = false;
		this.grpCustomerTypes.Visible = false;
		this.chkCustomerType.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCustomerType;
		location = new System.Drawing.Point(29, 44);
		checkBox3.Location = location;
		this.chkCustomerType.Name = "chkCustomerType";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCustomerType;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkCustomerType.TabIndex = 30;
		this.chkCustomerType.UseVisualStyleBackColor = true;
		this.grdCustomerTypes.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCustomerTypes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCustomerTypes.EmptyRows = true;
		this.grdCustomerTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomerTypes.GroupByBoxVisible = false;
		this.grdCustomerTypes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCustomerTypes;
		location = new System.Drawing.Point(5, 40);
		gridEX3.Location = location;
		this.grdCustomerTypes.Name = "grdCustomerTypes";
		this.grdCustomerTypes.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdCustomerTypes;
		size = new System.Drawing.Size(342, 174);
		gridEX4.Size = size;
		this.grdCustomerTypes.TabIndex = 29;
		this.grdCustomerTypes.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCustomerTypes.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button15 = this.Button1;
		location = new System.Drawing.Point(265, 219);
		button15.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button16 = this.Button1;
		size = new System.Drawing.Size(82, 21);
		button16.Size = size;
		this.Button1.TabIndex = 29;
		this.Button1.Tag = "";
		this.Button1.Text = "Close List";
		this.Button1.UseVisualStyleBackColor = true;
		this.grpShop.Controls.Add(this.ChkAllShops);
		this.grpShop.Controls.Add(this.grdShops);
		this.grpShop.Controls.Add(this.btnCloseShopList);
		System.Windows.Forms.GroupBox groupBox11 = this.grpShop;
		location = new System.Drawing.Point(573, 105);
		groupBox11.Location = location;
		this.grpShop.Name = "grpShop";
		System.Windows.Forms.GroupBox groupBox12 = this.grpShop;
		size = new System.Drawing.Size(353, 247);
		groupBox12.Size = size;
		this.grpShop.TabIndex = 36;
		this.grpShop.TabStop = false;
		this.grpShop.Visible = false;
		this.ChkAllShops.AutoSize = true;
		System.Windows.Forms.CheckBox chkAllShops = this.ChkAllShops;
		location = new System.Drawing.Point(42, 44);
		chkAllShops.Location = location;
		this.ChkAllShops.Name = "ChkAllShops";
		System.Windows.Forms.CheckBox chkAllShops2 = this.ChkAllShops;
		size = new System.Drawing.Size(15, 14);
		chkAllShops2.Size = size;
		this.ChkAllShops.TabIndex = 30;
		this.ChkAllShops.UseVisualStyleBackColor = true;
		this.grdShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShops.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShops.EmptyRows = true;
		this.grdShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShops.GroupByBoxVisible = false;
		this.grdShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdShops;
		location = new System.Drawing.Point(5, 40);
		gridEX5.Location = location;
		this.grdShops.Name = "grdShops";
		this.grdShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdShops;
		size = new System.Drawing.Size(342, 174);
		gridEX6.Size = size;
		this.grdShops.TabIndex = 29;
		this.grdShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShops.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button17 = this.btnCloseShopList;
		location = new System.Drawing.Point(265, 219);
		button17.Location = location;
		this.btnCloseShopList.Name = "btnCloseShopList";
		System.Windows.Forms.Button button18 = this.btnCloseShopList;
		size = new System.Drawing.Size(82, 21);
		button18.Size = size;
		this.btnCloseShopList.TabIndex = 29;
		this.btnCloseShopList.Tag = "";
		this.btnCloseShopList.Text = "Close List";
		this.btnCloseShopList.UseVisualStyleBackColor = true;
		this.grpGetInvoiceDiscount.Controls.Add(this.grdInvoiceDiscount);
		System.Windows.Forms.GroupBox groupBox13 = this.grpGetInvoiceDiscount;
		location = new System.Drawing.Point(562, 154);
		groupBox13.Location = location;
		this.grpGetInvoiceDiscount.Name = "grpGetInvoiceDiscount";
		System.Windows.Forms.GroupBox groupBox14 = this.grpGetInvoiceDiscount;
		size = new System.Drawing.Size(431, 94);
		groupBox14.Size = size;
		this.grpGetInvoiceDiscount.TabIndex = 43;
		this.grpGetInvoiceDiscount.TabStop = false;
		this.grpGetInvoiceDiscount.Text = "Spend Amount Get Discount";
		this.grdInvoiceDiscount.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.None;
		this.grdInvoiceDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdInvoiceDiscount.GroupByBoxVisible = false;
		this.grdInvoiceDiscount.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdInvoiceDiscount;
		location = new System.Drawing.Point(5, 31);
		gridEX7.Location = location;
		this.grdInvoiceDiscount.Name = "grdInvoiceDiscount";
		this.grdInvoiceDiscount.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdInvoiceDiscount;
		size = new System.Drawing.Size(412, 55);
		gridEX8.Size = size;
		this.grdInvoiceDiscount.TabIndex = 29;
		this.grdInvoiceDiscount.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.btnShowBuyXGetYFree.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button19 = this.btnShowBuyXGetYFree;
		location = new System.Drawing.Point(837, 77);
		button19.Location = location;
		this.btnShowBuyXGetYFree.Name = "btnShowBuyXGetYFree";
		System.Windows.Forms.Button button20 = this.btnShowBuyXGetYFree;
		size = new System.Drawing.Size(156, 28);
		button20.Size = size;
		this.btnShowBuyXGetYFree.TabIndex = 42;
		this.btnShowBuyXGetYFree.Text = "Buy X Get Y Free";
		this.btnShowBuyXGetYFree.UseVisualStyleBackColor = true;
		this.btnShowBuyXGetYFree.Visible = false;
		this.chkIsCampaignDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkIsCampaignDisc;
		location = new System.Drawing.Point(724, 13);
		checkBox5.Location = location;
		this.chkIsCampaignDisc.Name = "chkIsCampaignDisc";
		System.Windows.Forms.CheckBox checkBox6 = this.chkIsCampaignDisc;
		size = new System.Drawing.Size(86, 17);
		checkBox6.Size = size;
		this.chkIsCampaignDisc.TabIndex = 40;
		this.chkIsCampaignDisc.Text = "Campaign";
		this.chkIsCampaignDisc.UseVisualStyleBackColor = true;
		this.chkIsCampaignDisc.Visible = false;
		this.grpMembership.Controls.Add(this.rdSelectedCustomers);
		this.grpMembership.Controls.Add(this.btnCustomerTypes);
		this.grpMembership.Controls.Add(this.rdAllCustomers);
		System.Windows.Forms.GroupBox groupBox15 = this.grpMembership;
		location = new System.Drawing.Point(721, 36);
		groupBox15.Location = location;
		this.grpMembership.Name = "grpMembership";
		System.Windows.Forms.GroupBox groupBox16 = this.grpMembership;
		size = new System.Drawing.Size(274, 37);
		groupBox16.Size = size;
		this.grpMembership.TabIndex = 39;
		this.grpMembership.TabStop = false;
		this.grpMembership.Text = "Membership";
		System.Windows.Forms.RadioButton radioButton = this.rdSelectedCustomers;
		location = new System.Drawing.Point(99, 14);
		radioButton.Location = location;
		this.rdSelectedCustomers.Name = "rdSelectedCustomers";
		System.Windows.Forms.RadioButton radioButton2 = this.rdSelectedCustomers;
		size = new System.Drawing.Size(132, 17);
		radioButton2.Size = size;
		this.rdSelectedCustomers.TabIndex = 15;
		this.rdSelectedCustomers.TabStop = true;
		this.rdSelectedCustomers.Text = "Selected Customers";
		this.rdSelectedCustomers.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnCustomerTypes;
		location = new System.Drawing.Point(237, 13);
		button21.Location = location;
		this.btnCustomerTypes.Name = "btnCustomerTypes";
		System.Windows.Forms.Button button22 = this.btnCustomerTypes;
		size = new System.Drawing.Size(30, 19);
		button22.Size = size;
		this.btnCustomerTypes.TabIndex = 17;
		this.btnCustomerTypes.Tag = "HideText";
		this.btnCustomerTypes.Text = "...";
		this.btnCustomerTypes.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdAllCustomers;
		location = new System.Drawing.Point(8, 14);
		radioButton3.Location = location;
		this.rdAllCustomers.Name = "rdAllCustomers";
		System.Windows.Forms.RadioButton radioButton4 = this.rdAllCustomers;
		size = new System.Drawing.Size(103, 17);
		radioButton4.Size = size;
		this.rdAllCustomers.TabIndex = 16;
		this.rdAllCustomers.TabStop = true;
		this.rdAllCustomers.Text = "All Customers";
		this.rdAllCustomers.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 265);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(984, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 297);
		gridEX9.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdAllRecords;
		size = new System.Drawing.Size(987, 210);
		gridEX10.Size = size;
		this.grdAllRecords.TabIndex = 38;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpDays.Controls.Add(this.grdDaysSelection);
		this.grpDays.Controls.Add(this.btnCloseDaysList);
		System.Windows.Forms.GroupBox groupBox17 = this.grpDays;
		location = new System.Drawing.Point(395, 65);
		groupBox17.Location = location;
		this.grpDays.Name = "grpDays";
		System.Windows.Forms.GroupBox groupBox18 = this.grpDays;
		size = new System.Drawing.Size(142, 160);
		groupBox18.Size = size;
		this.grpDays.TabIndex = 37;
		this.grpDays.TabStop = false;
		this.grpDays.Visible = false;
		this.grdDaysSelection.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDaysSelection.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDaysSelection.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDaysSelection.EmptyRows = true;
		this.grdDaysSelection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDaysSelection.GroupByBoxVisible = false;
		this.grdDaysSelection.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdDaysSelection;
		location = new System.Drawing.Point(4, 11);
		gridEX11.Location = location;
		this.grdDaysSelection.Name = "grdDaysSelection";
		this.grdDaysSelection.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdDaysSelection;
		size = new System.Drawing.Size(133, 123);
		gridEX12.Size = size;
		this.grdDaysSelection.TabIndex = 20;
		this.grdDaysSelection.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		System.Windows.Forms.Button button23 = this.btnCloseDaysList;
		location = new System.Drawing.Point(52, 136);
		button23.Location = location;
		this.btnCloseDaysList.Name = "btnCloseDaysList";
		System.Windows.Forms.Button button24 = this.btnCloseDaysList;
		size = new System.Drawing.Size(88, 22);
		button24.Size = size;
		this.btnCloseDaysList.TabIndex = 31;
		this.btnCloseDaysList.Tag = "";
		this.btnCloseDaysList.Text = "Close List";
		this.btnCloseDaysList.UseVisualStyleBackColor = true;
		this.ChkDiscCategory.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkDiscCategory = this.ChkDiscCategory;
		location = new System.Drawing.Point(455, 122);
		chkDiscCategory.Location = location;
		this.ChkDiscCategory.Name = "ChkDiscCategory";
		System.Windows.Forms.CheckBox chkDiscCategory2 = this.ChkDiscCategory;
		size = new System.Drawing.Size(99, 17);
		chkDiscCategory2.Size = size;
		this.ChkDiscCategory.TabIndex = 19;
		this.ChkDiscCategory.Text = "Clearance Sale";
		this.ChkDiscCategory.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblMultiTask;
		location = new System.Drawing.Point(8, 200);
		label.Location = location;
		this.lblMultiTask.Name = "lblMultiTask";
		System.Windows.Forms.Label label2 = this.lblMultiTask;
		size = new System.Drawing.Size(79, 15);
		label2.Size = size;
		this.lblMultiTask.TabIndex = 14;
		this.lblMultiTask.Text = "Any Caption";
		System.Windows.Forms.TextBox textBox = this.txtMultiTask;
		location = new System.Drawing.Point(124, 197);
		textBox.Location = location;
		this.txtMultiTask.MaxLength = 7;
		this.txtMultiTask.Name = "txtMultiTask";
		System.Windows.Forms.TextBox textBox2 = this.txtMultiTask;
		size = new System.Drawing.Size(126, 20);
		textBox2.Size = size;
		this.txtMultiTask.TabIndex = 15;
		this.txtMultiTask.Tag = "IsRequired";
		this.txtMultiTask.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.grpProdContainer);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox3;
		location = new System.Drawing.Point(438, 7);
		groupBox19.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox3;
		size = new System.Drawing.Size(280, 98);
		groupBox20.Size = size;
		this.GroupBox3.TabIndex = 18;
		this.GroupBox3.TabStop = false;
		this.GroupBox6.Controls.Add(this.optSelectedSale);
		this.GroupBox6.Controls.Add(this.optAllSale);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(4, 65);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(270, 29);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.RadioButton radioButton5 = this.optSelectedSale;
		location = new System.Drawing.Point(120, 10);
		radioButton5.Location = location;
		this.optSelectedSale.Name = "optSelectedSale";
		System.Windows.Forms.RadioButton radioButton6 = this.optSelectedSale;
		size = new System.Drawing.Size(113, 17);
		radioButton6.Size = size;
		this.optSelectedSale.TabIndex = 1;
		this.optSelectedSale.TabStop = true;
		this.optSelectedSale.Text = "Selected Sale";
		this.optSelectedSale.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAllSale;
		location = new System.Drawing.Point(7, 8);
		radioButton7.Location = location;
		this.optAllSale.Name = "optAllSale";
		System.Windows.Forms.RadioButton radioButton8 = this.optAllSale;
		size = new System.Drawing.Size(103, 17);
		radioButton8.Size = size;
		this.optAllSale.TabIndex = 0;
		this.optAllSale.TabStop = true;
		this.optAllSale.Text = "All Sale";
		this.optAllSale.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.optSelectedShops);
		this.GroupBox5.Controls.Add(this.btnSelectedShops);
		this.GroupBox5.Controls.Add(this.optAllShops);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox5;
		location = new System.Drawing.Point(4, 36);
		groupBox23.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox5;
		size = new System.Drawing.Size(270, 29);
		groupBox24.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.RadioButton radioButton9 = this.optSelectedShops;
		location = new System.Drawing.Point(120, 8);
		radioButton9.Location = location;
		this.optSelectedShops.Name = "optSelectedShops";
		System.Windows.Forms.RadioButton radioButton10 = this.optSelectedShops;
		size = new System.Drawing.Size(110, 17);
		radioButton10.Size = size;
		this.optSelectedShops.TabIndex = 0;
		this.optSelectedShops.TabStop = true;
		this.optSelectedShops.Text = "Selected Shops";
		this.optSelectedShops.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSelectedShops;
		location = new System.Drawing.Point(236, 7);
		button25.Location = location;
		this.btnSelectedShops.Name = "btnSelectedShops";
		System.Windows.Forms.Button button26 = this.btnSelectedShops;
		size = new System.Drawing.Size(30, 19);
		button26.Size = size;
		this.btnSelectedShops.TabIndex = 14;
		this.btnSelectedShops.Tag = "HideText";
		this.btnSelectedShops.Text = "...";
		this.btnSelectedShops.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optAllShops;
		location = new System.Drawing.Point(7, 8);
		radioButton11.Location = location;
		this.optAllShops.Name = "optAllShops";
		System.Windows.Forms.RadioButton radioButton12 = this.optAllShops;
		size = new System.Drawing.Size(103, 17);
		radioButton12.Size = size;
		this.optAllShops.TabIndex = 2;
		this.optAllShops.TabStop = true;
		this.optAllShops.Text = "All Shops";
		this.optAllShops.UseVisualStyleBackColor = true;
		this.grpProdContainer.Controls.Add(this.optSelectedProducts);
		this.grpProdContainer.Controls.Add(this.btnSelectedProducts);
		this.grpProdContainer.Controls.Add(this.optAllProducts);
		System.Windows.Forms.GroupBox groupBox25 = this.grpProdContainer;
		location = new System.Drawing.Point(4, 7);
		groupBox25.Location = location;
		this.grpProdContainer.Name = "grpProdContainer";
		System.Windows.Forms.GroupBox groupBox26 = this.grpProdContainer;
		size = new System.Drawing.Size(270, 29);
		groupBox26.Size = size;
		this.grpProdContainer.TabIndex = 0;
		this.grpProdContainer.TabStop = false;
		System.Windows.Forms.RadioButton radioButton13 = this.optSelectedProducts;
		location = new System.Drawing.Point(120, 10);
		radioButton13.Location = location;
		this.optSelectedProducts.Name = "optSelectedProducts";
		System.Windows.Forms.RadioButton radioButton14 = this.optSelectedProducts;
		size = new System.Drawing.Size(113, 17);
		radioButton14.Size = size;
		this.optSelectedProducts.TabIndex = 1;
		this.optSelectedProducts.TabStop = true;
		this.optSelectedProducts.Text = "Selected Products";
		this.optSelectedProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnSelectedProducts;
		location = new System.Drawing.Point(235, 9);
		button27.Location = location;
		this.btnSelectedProducts.Name = "btnSelectedProducts";
		System.Windows.Forms.Button button28 = this.btnSelectedProducts;
		size = new System.Drawing.Size(30, 19);
		button28.Size = size;
		this.btnSelectedProducts.TabIndex = 13;
		this.btnSelectedProducts.Tag = "HideText";
		this.btnSelectedProducts.Text = "...";
		this.btnSelectedProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optAllProducts;
		location = new System.Drawing.Point(7, 10);
		radioButton15.Location = location;
		this.optAllProducts.Name = "optAllProducts";
		System.Windows.Forms.RadioButton radioButton16 = this.optAllProducts;
		size = new System.Drawing.Size(103, 17);
		radioButton16.Size = size;
		this.optAllProducts.TabIndex = 0;
		this.optAllProducts.TabStop = true;
		this.optAllProducts.Text = "All Products";
		this.optAllProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblComments;
		location = new System.Drawing.Point(265, 154);
		label3.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label4 = this.lblComments;
		size = new System.Drawing.Size(66, 15);
		label4.Size = size;
		this.lblComments.TabIndex = 22;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(332, 153);
		textBox3.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(222, 95);
		textBox4.Size = size;
		this.txtComments.TabIndex = 23;
		this.txtComments.Tag = "";
		System.Windows.Forms.Label label5 = this.lblSortOrder;
		location = new System.Drawing.Point(601, 123);
		label5.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label6 = this.lblSortOrder;
		size = new System.Drawing.Size(60, 15);
		label6.Size = size;
		this.lblSortOrder.TabIndex = 20;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.TextBox textBox5 = this.txtSortOrder;
		location = new System.Drawing.Point(661, 120);
		textBox5.Location = location;
		this.txtSortOrder.MaxLength = 3;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox6 = this.txtSortOrder;
		size = new System.Drawing.Size(56, 20);
		textBox6.Size = size;
		this.txtSortOrder.TabIndex = 21;
		this.txtSortOrder.Tag = "";
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GroupBox2.Controls.Add(this.btnSelectedDays);
		this.GroupBox2.Controls.Add(this.optSelectedDays);
		this.GroupBox2.Controls.Add(this.optAllDays);
		this.GroupBox2.Controls.Add(this.lblSelectedDays);
		this.GroupBox2.Controls.Add(this.lblAllDays);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox2;
		location = new System.Drawing.Point(259, 79);
		groupBox27.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox2;
		size = new System.Drawing.Size(173, 61);
		groupBox28.Size = size;
		this.GroupBox2.TabIndex = 17;
		this.GroupBox2.TabStop = false;
		this.btnSelectedDays.Enabled = false;
		System.Windows.Forms.Button button29 = this.btnSelectedDays;
		location = new System.Drawing.Point(133, 36);
		button29.Location = location;
		this.btnSelectedDays.Name = "btnSelectedDays";
		System.Windows.Forms.Button button30 = this.btnSelectedDays;
		size = new System.Drawing.Size(30, 19);
		button30.Size = size;
		this.btnSelectedDays.TabIndex = 4;
		this.btnSelectedDays.Tag = "HideText";
		this.btnSelectedDays.Text = "...";
		this.btnSelectedDays.UseVisualStyleBackColor = true;
		this.optSelectedDays.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optSelectedDays;
		location = new System.Drawing.Point(110, 39);
		radioButton17.Location = location;
		this.optSelectedDays.Name = "optSelectedDays";
		System.Windows.Forms.RadioButton radioButton18 = this.optSelectedDays;
		size = new System.Drawing.Size(14, 13);
		radioButton18.Size = size;
		this.optSelectedDays.TabIndex = 3;
		this.optSelectedDays.TabStop = true;
		this.optSelectedDays.UseVisualStyleBackColor = true;
		this.optAllDays.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.optAllDays;
		location = new System.Drawing.Point(110, 15);
		radioButton19.Location = location;
		this.optAllDays.Name = "optAllDays";
		System.Windows.Forms.RadioButton radioButton20 = this.optAllDays;
		size = new System.Drawing.Size(14, 13);
		radioButton20.Size = size;
		this.optAllDays.TabIndex = 1;
		this.optAllDays.TabStop = true;
		this.optAllDays.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label7 = this.lblSelectedDays;
		location = new System.Drawing.Point(9, 38);
		label7.Location = location;
		this.lblSelectedDays.Name = "lblSelectedDays";
		System.Windows.Forms.Label label8 = this.lblSelectedDays;
		size = new System.Drawing.Size(86, 15);
		label8.Size = size;
		this.lblSelectedDays.TabIndex = 2;
		this.lblSelectedDays.Text = "Selected Days";
		System.Windows.Forms.Label label9 = this.lblAllDays;
		location = new System.Drawing.Point(9, 14);
		label9.Location = location;
		this.lblAllDays.Name = "lblAllDays";
		System.Windows.Forms.Label label10 = this.lblAllDays;
		size = new System.Drawing.Size(55, 15);
		label10.Size = size;
		this.lblAllDays.TabIndex = 0;
		this.lblAllDays.Text = "All Days";
		this.cboChargeTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboChargeTo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboChargeTo;
		location = new System.Drawing.Point(124, 170);
		comboBox.Location = location;
		this.cboChargeTo.Name = "cboChargeTo";
		System.Windows.Forms.ComboBox comboBox2 = this.cboChargeTo;
		size = new System.Drawing.Size(126, 21);
		comboBox2.Size = size;
		this.cboChargeTo.TabIndex = 13;
		this.cboChargeTo.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblChargeTo;
		location = new System.Drawing.Point(8, 172);
		label11.Location = location;
		this.lblChargeTo.Name = "lblChargeTo";
		System.Windows.Forms.Label label12 = this.lblChargeTo;
		size = new System.Drawing.Size(79, 16);
		label12.Size = size;
		this.lblChargeTo.TabIndex = 12;
		this.lblChargeTo.Text = "Charge To";
		System.Windows.Forms.Label label13 = this.lblPercentage;
		location = new System.Drawing.Point(8, 147);
		label13.Location = location;
		this.lblPercentage.Name = "lblPercentage";
		System.Windows.Forms.Label label14 = this.lblPercentage;
		size = new System.Drawing.Size(63, 15);
		label14.Size = size;
		this.lblPercentage.TabIndex = 10;
		this.lblPercentage.Text = "Percentage";
		System.Windows.Forms.TextBox textBox7 = this.txtDiscPer;
		location = new System.Drawing.Point(124, 144);
		textBox7.Location = location;
		this.txtDiscPer.MaxLength = 7;
		this.txtDiscPer.Name = "txtDiscPer";
		System.Windows.Forms.TextBox textBox8 = this.txtDiscPer;
		size = new System.Drawing.Size(126, 20);
		textBox8.Size = size;
		this.txtDiscPer.TabIndex = 11;
		this.txtDiscPer.Tag = "IsRequired";
		this.txtDiscPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label15 = this.lblCode;
		location = new System.Drawing.Point(8, 42);
		label15.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label16 = this.lblCode;
		size = new System.Drawing.Size(102, 15);
		label16.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox9 = this.txtCode;
		location = new System.Drawing.Point(124, 39);
		textBox9.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox10 = this.txtCode;
		size = new System.Drawing.Size(126, 20);
		textBox10.Size = size;
		this.txtCode.TabIndex = 3;
		this.txtCode.Tag = "IsRequired";
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpStartDate;
		location = new System.Drawing.Point(124, 65);
		dateTimePicker.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpStartDate;
		size = new System.Drawing.Size(126, 20);
		dateTimePicker2.Size = size;
		this.dtpStartDate.TabIndex = 5;
		System.Windows.Forms.Label label17 = this.lblDiscEndDate;
		location = new System.Drawing.Point(8, 93);
		label17.Location = location;
		this.lblDiscEndDate.Name = "lblDiscEndDate";
		System.Windows.Forms.Label label18 = this.lblDiscEndDate;
		size = new System.Drawing.Size(116, 17);
		label18.Size = size;
		this.lblDiscEndDate.TabIndex = 6;
		this.lblDiscEndDate.Text = "Discount End Date";
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEndDate;
		location = new System.Drawing.Point(124, 91);
		dateTimePicker3.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEndDate;
		size = new System.Drawing.Size(126, 20);
		dateTimePicker4.Size = size;
		this.dtpEndDate.TabIndex = 7;
		System.Windows.Forms.Label label19 = this.lblDiscStartDate;
		location = new System.Drawing.Point(8, 67);
		label19.Location = location;
		this.lblDiscStartDate.Name = "lblDiscStartDate";
		System.Windows.Forms.Label label20 = this.lblDiscStartDate;
		size = new System.Drawing.Size(116, 17);
		label20.Size = size;
		this.lblDiscStartDate.TabIndex = 4;
		this.lblDiscStartDate.Text = "Discount Start Date";
		this.cboDiscountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDiscountType.DropDownWidth = 200;
		this.cboDiscountType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboDiscountType;
		location = new System.Drawing.Point(124, 117);
		comboBox3.Location = location;
		this.cboDiscountType.Name = "cboDiscountType";
		System.Windows.Forms.ComboBox comboBox4 = this.cboDiscountType;
		size = new System.Drawing.Size(126, 21);
		comboBox4.Size = size;
		this.cboDiscountType.TabIndex = 9;
		this.cboDiscountType.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblDiscType;
		location = new System.Drawing.Point(8, 120);
		label21.Location = location;
		this.lblDiscType.Name = "lblDiscType";
		System.Windows.Forms.Label label22 = this.lblDiscType;
		size = new System.Drawing.Size(79, 15);
		label22.Size = size;
		this.lblDiscType.TabIndex = 8;
		this.lblDiscType.Text = "Discount Type";
		System.Windows.Forms.Label label23 = this.lblDiscName;
		location = new System.Drawing.Point(8, 16);
		label23.Location = location;
		this.lblDiscName.Name = "lblDiscName";
		System.Windows.Forms.Label label24 = this.lblDiscName;
		size = new System.Drawing.Size(102, 15);
		label24.Size = size;
		this.lblDiscName.TabIndex = 0;
		this.lblDiscName.Text = "Discount Name";
		System.Windows.Forms.TextBox textBox11 = this.txtDiscName;
		location = new System.Drawing.Point(124, 13);
		textBox11.Location = location;
		this.txtDiscName.MaxLength = 50;
		this.txtDiscName.Name = "txtDiscName";
		System.Windows.Forms.TextBox textBox12 = this.txtDiscName;
		size = new System.Drawing.Size(126, 20);
		textBox12.Size = size;
		this.txtDiscName.TabIndex = 1;
		this.txtDiscName.Tag = "IsRequired";
		this.grpAvaliableRange.Controls.Add(this.dtpEndTime);
		this.grpAvaliableRange.Controls.Add(this.dtpStartTime);
		this.grpAvaliableRange.Controls.Add(this.lblEndTime);
		this.grpAvaliableRange.Controls.Add(this.chkAllTimes);
		this.grpAvaliableRange.Controls.Add(this.lblStartTime);
		System.Windows.Forms.GroupBox groupBox29 = this.grpAvaliableRange;
		location = new System.Drawing.Point(259, 8);
		groupBox29.Location = location;
		this.grpAvaliableRange.Name = "grpAvaliableRange";
		System.Windows.Forms.GroupBox groupBox30 = this.grpAvaliableRange;
		size = new System.Drawing.Size(173, 69);
		groupBox30.Size = size;
		this.grpAvaliableRange.TabIndex = 16;
		this.grpAvaliableRange.TabStop = false;
		this.dtpEndTime.CustomFormat = "hh:mm tt";
		this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpEndTime;
		location = new System.Drawing.Point(73, 43);
		dateTimePicker5.Location = location;
		this.dtpEndTime.Name = "dtpEndTime";
		this.dtpEndTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpEndTime;
		size = new System.Drawing.Size(90, 20);
		dateTimePicker6.Size = size;
		this.dtpEndTime.TabIndex = 4;
		this.dtpStartTime.CustomFormat = "hh:mm tt";
		this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStartTime;
		location = new System.Drawing.Point(73, 19);
		dateTimePicker7.Location = location;
		this.dtpStartTime.Name = "dtpStartTime";
		this.dtpStartTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStartTime;
		size = new System.Drawing.Size(90, 20);
		dateTimePicker8.Size = size;
		this.dtpStartTime.TabIndex = 2;
		System.Windows.Forms.Label label25 = this.lblEndTime;
		location = new System.Drawing.Point(9, 48);
		label25.Location = location;
		this.lblEndTime.Name = "lblEndTime";
		System.Windows.Forms.Label label26 = this.lblEndTime;
		size = new System.Drawing.Size(55, 15);
		label26.Size = size;
		this.lblEndTime.TabIndex = 3;
		this.lblEndTime.Text = "End Time";
		this.chkAllTimes.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkAllTimes;
		location = new System.Drawing.Point(7, 0);
		checkBox7.Location = location;
		this.chkAllTimes.Name = "chkAllTimes";
		System.Windows.Forms.CheckBox checkBox8 = this.chkAllTimes;
		size = new System.Drawing.Size(70, 17);
		checkBox8.Size = size;
		this.chkAllTimes.TabIndex = 0;
		this.chkAllTimes.Text = "All Times";
		this.chkAllTimes.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label27 = this.lblStartTime;
		location = new System.Drawing.Point(9, 23);
		label27.Location = location;
		this.lblStartTime.Name = "lblStartTime";
		System.Windows.Forms.Label label28 = this.lblStartTime;
		size = new System.Drawing.Size(55, 15);
		label28.Size = size;
		this.lblStartTime.TabIndex = 1;
		this.lblStartTime.Text = "Start Time";
		this.btnValidateDiscount.Image = Candela.My.Resources.Resources.Cancel;
		this.btnValidateDiscount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button31 = this.btnValidateDiscount;
		location = new System.Drawing.Point(837, 9);
		button31.Location = location;
		this.btnValidateDiscount.Name = "btnValidateDiscount";
		System.Windows.Forms.Button button32 = this.btnValidateDiscount;
		size = new System.Drawing.Size(155, 28);
		button32.Size = size;
		this.btnValidateDiscount.TabIndex = 41;
		this.btnValidateDiscount.Text = "Validate Products";
		this.btnValidateDiscount.UseVisualStyleBackColor = true;
		this.btnValidateDiscount.Visible = false;
		this.Panel1.Controls.Add(this.ToolStrip1);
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
		this.Panel1.TabIndex = 2;
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(648, 6);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnDefProducts, this.btnCustomerType, this.btnSR });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnDefProducts;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnCustomerType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerType.Name = "btnCustomerType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnCustomerType;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem2.Size = size;
		this.btnCustomerType.Text = "Customer Type";
		this.btnSR.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSR.Name = "btnSR";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnSR;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem3.Size = size;
		this.btnSR.Text = "Sales && Return";
		System.Windows.Forms.Button button33 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button33.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button34 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button35.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button36 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button37.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button38 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button39.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button40 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button41.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button42 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button43.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button44 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button45 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button45.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button46 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button47 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button47.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button48 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button48.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button49.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button50 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button50.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button51 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button51.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button52 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button52.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.IsShopBasedPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox isShopBasedPrice = this.IsShopBasedPrice;
		location = new System.Drawing.Point(6, 227);
		isShopBasedPrice.Location = location;
		this.IsShopBasedPrice.Name = "IsShopBasedPrice";
		System.Windows.Forms.CheckBox isShopBasedPrice2 = this.IsShopBasedPrice;
		size = new System.Drawing.Size(244, 17);
		isShopBasedPrice2.Size = size;
		this.IsShopBasedPrice.TabIndex = 47;
		this.IsShopBasedPrice.Text = "Apply Shop Based Prices";
		this.IsShopBasedPrice.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDiscount);
		this.KeyPreview = true;
		this.Name = "frmDiscounts";
		this.Text = "Discount";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabDiscount.ResumeLayout(false);
		this.TabPgDiscount.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpMultipleMemberSearch.ResumeLayout(false);
		this.grpMultipleMemberSearch.PerformLayout();
		this.grpProducts.ResumeLayout(false);
		this.grpProducts.PerformLayout();
		this.grpProdCtrlContainer.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProducts).EndInit();
		this.grpCustomerTypes.ResumeLayout(false);
		this.grpCustomerTypes.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerTypes).EndInit();
		this.grpShop.ResumeLayout(false);
		this.grpShop.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).EndInit();
		this.grpGetInvoiceDiscount.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdInvoiceDiscount).EndInit();
		this.grpMembership.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpDays.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDaysSelection).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.grpProdContainer.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpAvaliableRange.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns["QtydiscountConfiguration"].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[5].Width = 70;
			grdAllRecords.RootTable.Columns[4].Width = 100;
			grdAllRecords.RootTable.Columns[6].Width = 160;
			grdAllRecords.RootTable.Columns[8].Width = 140;
			grdAllRecords.RootTable.Columns[9].Width = 80;
			grdAllRecords.RootTable.Columns[10].Width = 60;
			grdAllRecords.RootTable.Columns[11].Width = 60;
			grdAllRecords.RootTable.Columns[13].Width = 80;
			grdAllRecords.RootTable.Columns[12].Width = 100;
			grdAllRecords.RootTable.Columns[14].Width = 120;
			grdAllRecords.RootTable.Columns[15].Width = 60;
			grdAllRecords.RootTable.Columns[16].Width = 90;
			grdAllRecords.RootTable.Columns[17].Width = 90;
			grdAllRecords.RootTable.Columns[18].Width = 60;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[22].Width = 60;
				grdAllRecords.RootTable.Columns[22].Visible = true;
			}
			grdAllRecords.RootTable.Columns[16].FormatString = "hh:mm tt";
			grdAllRecords.RootTable.Columns[17].FormatString = "hh:mm tt";
			grdAllRecords.RootTable.Columns[23].FormatString = "";
			grdAllRecords.RootTable.Columns[25].FormatString = "";
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[16].FormatString = "hh:mm tt";
			grdAllRecords.RootTable.Columns[17].FormatString = "hh:mm tt";
			grdAllRecords.RootTable.Columns[28].Visible = false;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				optSelectedShops.Enabled = true;
				optAllShops.Enabled = true;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (optSelectedShops.Checked)
				{
					optSelectedShops.Enabled = true;
					optAllShops.Enabled = false;
				}
				else if (optAllShops.Checked)
				{
					optAllShops.Enabled = true;
					optSelectedShops.Enabled = false;
				}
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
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
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[16].Value), "yyyy-MM-dd"), Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd"), TextCompare: false) < 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDiscountCantBeDeleted"));
				}
				else
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						PvtMODE = Conversions.ToString(3);
						Application.DoEvents();
						ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgDeletingDisc"), this);
						Application.DoEvents();
						FillModel();
						Application.DoEvents();
						if (new DiscountDAL().Delete(mobjModel))
						{
							Application.DoEvents();
							int num = grdAllRecords.Row;
							Application.DoEvents();
							grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
							GetAllRecords();
							grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
							Application.DoEvents();
							if (num > grdAllRecords.RowCount - 1)
							{
								num = grdAllRecords.RowCount - 1;
							}
							if (num >= 0)
							{
								grdAllRecords.Row = num;
							}
							grdAllRecords_SelectionChanged(null, null);
							Application.DoEvents();
						}
					}
				}
				ModUtlGlobalFunctions.EndProgressBar(this);
				PvtMODE = Conversions.ToString(1);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				PopulateCustomerTypesGrid();
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetChargeToList.ToString()], "");
			cboChargeTo.ValueMember = "Charge To ID";
			cboChargeTo.DisplayMember = "Charge To Name";
			cboChargeTo.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()], "");
			cboDiscountType.ValueMember = "Discount Type ID";
			cboDiscountType.DisplayMember = "Discount Type Name";
			blnIsControlReset = true;
			cboDiscountType.DataSource = filterDataFromDataTable2;
			blnIsControlReset = false;
			poulateShopGrid();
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
		try
		{
			mobjModel = new Discount();
			if (Conversions.ToDouble(PvtMODE) != 3.0)
			{
				BuildListOfSelectedShopID();
			}
			Discount discount = mobjModel;
			discount.DiscountID = intPKID;
			discount.DiscountName = funRemoveReserveChar(txtDiscName.Text);
			discount.DiscountCode = funRemoveReserveChar(txtCode.Text);
			discount.Discountstartdate = dtpStartDate.Value;
			discount.DiscountEndDate = dtpEndDate.Value;
			discount.SortOrder = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text, string.Empty, TextCompare: false) == 0, 0, txtSortOrder.Text));
			discount.Comments = funRemoveReserveChar(txtComments.Text);
			discount.DiscountType = cboDiscountType.SelectedValue.ToString();
			discount.WhichProducts = Conversions.ToString(Interaction.IIf(optSelectedProducts.Checked, EnumOptionSelected.Selected.ToString(), EnumOptionSelected.All.ToString()));
			discount.DiscountCategory = Conversions.ToString(ChkDiscCategory.Checked);
			discount.WhichShops = Conversions.ToString(Interaction.IIf(optSelectedShops.Checked, EnumOptionSelected.Selected.ToString(), EnumOptionSelected.All.ToString()));
			discount.MktApplicableFor = Conversions.ToString(Interaction.IIf(optAllSale.Checked, EnumOptionSelected.All.ToString(), EnumOptionSelected.Selected.ToString()));
			discount.ClearGridPressed = blnClearGridPressed;
			if (global::Utility.Utility.blnIsLoyaltyClubOn & chkIsCampaignDisc.Checked)
			{
				discount.WhichCustomerTYpe = Conversions.ToString(Interaction.IIf(rdAllCustomers.Checked, "All", "Selected"));
				if (rdSelectedCustomers.Checked)
				{
					BuildListOfSelectedCustomerTypeID();
					discount.ListOfSelectedCustomerTypeID = SelectedCustomerTypeID;
					discount.DtCustomerType = (DataTable)grdCustomerTypes.DataSource;
				}
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				discount.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			if (optAllDays.Checked)
			{
				discount.IsAllDays = true;
				discount.SelectedDaysIDs = DayOfWeek.Monday.ToString() + "," + DayOfWeek.Tuesday.ToString() + "," + DayOfWeek.Wednesday.ToString() + "," + DayOfWeek.Thursday.ToString() + "," + DayOfWeek.Friday.ToString() + "," + DayOfWeek.Saturday.ToString() + "," + DayOfWeek.Sunday;
			}
			else
			{
				discount.IsAllDays = false;
				discount.SelectedDaysIDs = GetListOfSelectedDays();
			}
			DateTime discountStartTime = new DateTime(discount.Discountstartdate.Date.Year, discount.Discountstartdate.Date.Month, discount.Discountstartdate.Date.Day, dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, dtpStartTime.Value.Second);
			DateTime discountEndTime = new DateTime(discount.DiscountEndDate.Date.Year, discount.DiscountEndDate.Date.Month, discount.DiscountEndDate.Date.Day, dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, dtpStartTime.Value.Second);
			discount.DiscountStartTime = discountStartTime;
			discount.DiscountEndTime = discountEndTime;
			discount.IsAllTime = chkAllTimes.Checked;
			discount.ChargedTo = Conversions.ToString(cboChargeTo.SelectedValue);
			discount.QtyDiscountConfiguration = QtyDiscountConfig;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) == 0))
			{
				discount.DiscountDuration = intQuantityOfX;
			}
			else
			{
				discount.DiscountDuration = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMultiTask.Text, string.Empty, TextCompare: false) == 0, 0, Math.Round(Conversions.ToDouble(txtMultiTask.Text), DiscRound)));
			}
			double num = (discount.DiscountValue = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0) ? ((double)intDiscountPerOnY) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) != 0) ? Math.Round(Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscPer.Text.Trim(), string.Empty, TextCompare: false) == 0, 0, txtDiscPer.Text)), DiscRound) : 100.0)));
			discount.IsCampaign = chkIsCampaignDisc.Checked;
			if (optSelectedShops.Checked)
			{
				discount.ListOfSelectedShopId = SelectedShopsID;
			}
			if (optSelectedProducts.Checked)
			{
				discount.ListOfSelectedProductIDs = SelectedProductItemID;
				discount.ListOfSelectedProductDisc = ListOfSelectedProductDisc;
				discount.ListOfSelectedProductDiscType = ListOfSelectedProductDiscType;
			}
			if ((optAllShops.Checked && optAllProducts.Checked) ? true : false)
			{
				discount.DiscCase = 1;
			}
			else if ((optSelectedProducts.Checked && optAllShops.Checked) ? true : false)
			{
				discount.DiscCase = 2;
			}
			else if ((optAllProducts.Checked && optSelectedShops.Checked) ? true : false)
			{
				discount.DiscCase = 3;
			}
			else if ((optSelectedProducts.Checked && optSelectedShops.Checked) ? true : false)
			{
				discount.DiscCase = 4;
			}
			discount.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			discount.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			discount.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			discount.EditedDate = CBOCollectionDAL.GetServerDateTime();
			discount.ActivityLog.ShopID = -1;
			discount.ActivityLog.ScreenTitle = TabPgDiscount.Text;
			discount.ActivityLog.LogGroup = "Configuration";
			discount.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSavedType, strNewType, TextCompare: false) != 0) | (dblSavedDiscValue != num)) & btnUpdate.Enabled)
			{
				UpdateDiscounTypeINProductGrid();
			}
			discount.IsShopBasedPrice = IsShopBasedPrice.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0)
			{
				discount.DtProductsOfXCategory = DtProductsX;
				discount.DtProductsOfYCategory = DtProductsY;
				frmDiscountPopup frmDiscountPopup2 = new frmDiscountPopup();
				if (blnXYProductsRefereshed)
				{
					objModalXReportTemplate = new ReportTemplate();
					ReportTemplate reportTemplate = objModalXReportTemplate;
					reportTemplate.ReportReference = "X";
					reportTemplate.TemplateName = txtCode.Text.Trim();
					reportTemplate.ReportTitle = txtDiscName.Text.Trim();
					reportTemplate.BasicAdvanceQueryTypeFlag = XBasicAdvanceQueryTypeFlag;
					reportTemplate.AdvanceQuery = XAdvanceQuery;
					reportTemplate.AdvanceComments = XAdvanceComments;
					reportTemplate.LineItemIDs = XLineItemIDs;
					reportTemplate.CategoryIDs = XCategoryIDs;
					reportTemplate.GroupIDs = XGroupIDs;
					reportTemplate.ProductBaseAttribute1 = XProductBaseAttribute1;
					reportTemplate.ProductBaseAttribute2 = XProductBaseAttribute2;
					reportTemplate.FromProductCode = XFromProductCode;
					reportTemplate.ToProductCode = XToProductCode;
					reportTemplate.HashTable = XHashTable;
					reportTemplate = null;
					discount.ReportTemplateOfX = objModalXReportTemplate;
					objModalYReportTemplate = new ReportTemplate();
					ReportTemplate reportTemplate2 = objModalYReportTemplate;
					reportTemplate2.ReportReference = "Y";
					reportTemplate2.TemplateName = txtCode.Text.Trim();
					reportTemplate2.ReportTitle = txtDiscName.Text.Trim();
					reportTemplate2.BasicAdvanceQueryTypeFlag = YBasicAdvanceQueryTypeFlag;
					reportTemplate2.AdvanceQuery = YAdvanceQuery;
					reportTemplate2.AdvanceComments = YAdvanceComments;
					reportTemplate2.LineItemIDs = YLineItemIDs;
					reportTemplate2.CategoryIDs = YCategoryIDs;
					reportTemplate2.GroupIDs = YGroupIDs;
					reportTemplate2.ProductBaseAttribute1 = YProductBaseAttribute1;
					reportTemplate2.ProductBaseAttribute2 = YProductBaseAttribute2;
					reportTemplate2.FromProductCode = YFromProductCode;
					reportTemplate2.ToProductCode = YToProductCode;
					reportTemplate2.HashTable = YHashTable;
					reportTemplate2 = null;
					discount.ReportTemplateOfY = objModalYReportTemplate;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0)
			{
				discount.DtProductsOfXCategory = DtProductsX;
				frmDiscountPopup frmDiscountPopup3 = new frmDiscountPopup();
				if (blnXYProductsRefereshed)
				{
					objModalXReportTemplate = new ReportTemplate();
					ReportTemplate reportTemplate3 = objModalXReportTemplate;
					reportTemplate3.ReportReference = "X";
					reportTemplate3.TemplateName = txtCode.Text.Trim();
					reportTemplate3.ReportTitle = txtDiscName.Text.Trim();
					reportTemplate3.BasicAdvanceQueryTypeFlag = XBasicAdvanceQueryTypeFlag;
					reportTemplate3.AdvanceQuery = XAdvanceQuery;
					reportTemplate3.AdvanceComments = XAdvanceComments;
					reportTemplate3.LineItemIDs = XLineItemIDs;
					reportTemplate3.CategoryIDs = XCategoryIDs;
					reportTemplate3.GroupIDs = XGroupIDs;
					reportTemplate3.ProductBaseAttribute1 = XProductBaseAttribute1;
					reportTemplate3.ProductBaseAttribute2 = XProductBaseAttribute2;
					reportTemplate3.FromProductCode = XFromProductCode;
					reportTemplate3.ToProductCode = XToProductCode;
					reportTemplate3.HashTable = XHashTable;
					reportTemplate3 = null;
					discount.ReportTemplateOfX = objModalXReportTemplate;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0)
			{
				discount.DtProductsTier = DtProductsTier;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0))
			{
				discount.DtProducts = DtProductsTier;
				if (blnXYProductsRefereshed)
				{
					objModalXReportTemplate = new ReportTemplate();
					ReportTemplate reportTemplate4 = objModalXReportTemplate;
					reportTemplate4.ReportReference = "X";
					reportTemplate4.TemplateName = txtCode.Text.Trim();
					reportTemplate4.ReportTitle = txtDiscName.Text.Trim();
					reportTemplate4.BasicAdvanceQueryTypeFlag = XBasicAdvanceQueryTypeFlag;
					reportTemplate4.AdvanceQuery = XAdvanceQuery;
					reportTemplate4.AdvanceComments = XAdvanceComments;
					reportTemplate4.LineItemIDs = XLineItemIDs;
					reportTemplate4.CategoryIDs = XCategoryIDs;
					reportTemplate4.GroupIDs = XGroupIDs;
					reportTemplate4.ProductBaseAttribute1 = XProductBaseAttribute1;
					reportTemplate4.ProductBaseAttribute2 = XProductBaseAttribute2;
					reportTemplate4.FromProductCode = XFromProductCode;
					reportTemplate4.ToProductCode = XToProductCode;
					reportTemplate4.HashTable = XHashTable;
					reportTemplate4 = null;
					discount.ReportTemplateOfX = objModalXReportTemplate;
				}
			}
			else
			{
				discount.DtProducts = (DataTable)grdProducts.DataSource;
			}
			if (!optAllShops.Checked)
			{
				discount.DtShops = (DataTable)grdShops.DataSource;
				discount.DtShops.AcceptChanges();
				discount = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			DataTable all = new DiscountDAL().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		bool flag = false;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				txtDiscName.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				txtCode.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
				return false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0))
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(QtyDiscountConfig, "", TextCompare: false) == 0) | (QtyDiscountConfig == null))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscConfig"));
					return false;
				}
				string[] array = QtyDiscountConfig.Split(',');
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0].Split('-')[0], "0", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscConfig"));
					return false;
				}
			}
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.Edit:
				if (new DiscountDAL().validateDisc("", txtDiscName.Text, intPKID))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
					txtDiscName.Text = string.Empty;
					txtDiscName.Focus();
					return false;
				}
				if (new DiscountDAL().validateDisc(txtCode.Text, "", intPKID))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
					txtCode.Text = string.Empty;
					txtCode.Focus();
					return false;
				}
				break;
			case global::Utility.Utility.EnumDataMode.New:
				if (new DiscountDAL().validateDisc("", txtDiscName.Text, intPKID))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
					txtDiscName.Text = string.Empty;
					txtDiscName.Focus();
					return false;
				}
				if (new DiscountDAL().validateDisc(txtCode.Text, "", intPKID))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
					txtCode.Text = string.Empty;
					txtCode.Focus();
					return false;
				}
				break;
			}
			if (!Information.IsDate(dtpStartDate.Value))
			{
				dtpStartDate.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (!Information.IsDate(dtpEndDate.Value))
			{
				dtpEndDate.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (DateTime.Compare(dtpEndDate.Value, dtpStartDate.Value) < 0)
			{
				dtpEndDate.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndDateValidation"));
				return false;
			}
			if ((optAllProducts.Checked && cboDiscountType.SelectedIndex < 1) ? true : false)
			{
				cboDiscountType.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Value_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) != 0) ? true : false)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscPer.Text, string.Empty, TextCompare: false) == 0)
				{
					txtDiscPer.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					return false;
				}
				if (!Versioned.IsNumeric(txtDiscPer.Text))
				{
					txtDiscPer.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					return false;
				}
			}
			if (intPKID > 0 && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject((!Conversions.ToBoolean(SavedDiscountType == 8) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(cboDiscountType.SelectedValue, 8, TextCompare: false))) ? ((object)false) : ((object)true), (!Conversions.ToBoolean(SavedDiscountType != 8) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboDiscountType.SelectedValue, 8, TextCompare: false))) ? ((object)false) : ((object)true))))
			{
				cboDiscountType.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYSwitching"));
				return false;
			}
			if (intPKID > 0 && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject((!Conversions.ToBoolean(SavedDiscountType == 9) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(cboDiscountType.SelectedValue, 9, TextCompare: false))) ? ((object)false) : ((object)true), (!Conversions.ToBoolean(SavedDiscountType != 9) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboDiscountType.SelectedValue, 9, TextCompare: false))) ? ((object)false) : ((object)true))))
			{
				cboDiscountType.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBuy1Get1FreeSwitching"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Qty_Disc_Percentage.ToString()), TextCompare: false) == 0 && ((Conversion.Val(txtMultiTask.Text) < 0.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMultiTask.Text, string.Empty, TextCompare: false) == 0)))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtMultiTask.Focus();
				return false;
			}
			if ((!Versioned.IsNumeric(txtMultiTask.Text) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) != 0) ? true : false)
			{
				txtMultiTask.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
				return false;
			}
			if (((txtMultiTask.Visible && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) != 0) ? true : false) && (((Conversion.Val(txtMultiTask.Text) <= 0.0) ? 1u : 0u) | (uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMultiTask.Text, string.Empty, TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0) ? 1 : 0)) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtMultiTask.Focus();
				return false;
			}
			if (cboChargeTo.SelectedIndex < 1)
			{
				cboChargeTo.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Invoice.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()), TextCompare: false) != 0) ? true : false)
			{
				if ((optSelectedProducts.Checked && grdProducts.RecordCount == 0) ? true : false)
				{
					grpProdCtrlContainer.Visible = true;
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
					return false;
				}
			}
			else if ((intPKID == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Invoice.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) == 0) ? true : false)
			{
				if ((optSelectedProducts.Checked && MyProject.Forms.frmMultiTierDiscount.grdAllRecords.RecordCount == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
					return false;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0 && intPKID == 0) ? true : false)
			{
				if (DtProductsX == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXProd"));
					return false;
				}
				if (DtProductsX.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXProd"));
					return false;
				}
				if (DtProductsY == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingYProd"));
					return false;
				}
				if (DtProductsY.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingYProd"));
					return false;
				}
				if (intQuantityOfX == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXQty"));
					return false;
				}
				if (intDiscountPerOnY == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingYPer"));
					return false;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0 && intPKID == 0) ? true : false)
			{
				if (DtProductsX == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXProd"));
					return false;
				}
				if (DtProductsX.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXProd"));
					return false;
				}
				if (intQuantityOfX == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select Quantity");
					return false;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0 && intPKID > 0) ? true : false)
			{
				if (intQuantityOfX == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select Quantity");
					return false;
				}
			}
			else if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Product.ToString(), TextCompare: false) == 0) ? true : false)
			{
				if (intPKID == 0)
				{
					if (DtProductsTier == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
						return false;
					}
					if (DtProductsTier.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
						return false;
					}
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()).ToString(), TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Invoice.ToString(), TextCompare: false) == 0) ? true : false)
			{
				DataTable dataTable = (DataTable)grdInvoiceDiscount.DataSource;
				double num = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0].ItemArray[0], "", TextCompare: false), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0].ItemArray[0]))));
				double num2 = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0].ItemArray[2], "", TextCompare: false), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0].ItemArray[2]))));
				double num3 = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0].ItemArray[3], "", TextCompare: false), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0].ItemArray[3]))));
				double num4 = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0].ItemArray[4], "", TextCompare: false), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0].ItemArray[4]))));
				double num5 = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0].ItemArray[5], "", TextCompare: false), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0].ItemArray[5]))));
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[0].ItemArray[0], "", TextCompare: false), Convert.ToDouble(RuntimeHelpers.GetObjectValue(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLessEqual(dataTable.Rows[0].ItemArray[0], 0, TextCompare: false))))))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroXAmount"));
					return false;
				}
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[0].ItemArray[1], "", TextCompare: false), Convert.ToDouble(RuntimeHelpers.GetObjectValue(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLessEqual(dataTable.Rows[0].ItemArray[1], 0, TextCompare: false))))))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroXDisc"));
					return false;
				}
				if ((num2 > 0.0 && num3 <= 0.0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroYDisc"));
					return false;
				}
				if ((num4 > 0.0 && num5 <= 0.0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroZDisc"));
					return false;
				}
				if ((num2 > 0.0 && num2 <= num) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidYAmount"));
					return false;
				}
				if ((num4 > 0.0 && num4 <= num2) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidZAmount"));
					return false;
				}
				if ((num2 <= 0.0 && num4 > 0.0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroYAmount"));
					return false;
				}
				QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable.Rows[0].ItemArray[0], "-"), dataTable.Rows[0].ItemArray[1]), ","));
				QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig, dataTable.Rows[0].ItemArray[2]), "-"), dataTable.Rows[0].ItemArray[3]), ","));
				QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig, dataTable.Rows[0].ItemArray[4]), "-"), dataTable.Rows[0].ItemArray[5]), ""));
			}
			if (optSelectedDays.Checked && !ISDaySelected())
			{
				btnSelectedDays.Enabled = true;
				btnSelectedDays_Click(null, null);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneDay"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Invoice.ToString(), TextCompare: false) != 0)
			{
				if ((optSelectedProducts.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) != 0) ? true : false)
				{
					if (!ISProductSelected())
					{
						btnSelectedProducts.Enabled = true;
						btnSelectedProducts_Click(null, null);
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtleastOnePrd"));
						return false;
					}
				}
				else if ((optSelectedProducts.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0) ? true : false)
				{
					if (_DtProductsTier != null && !ISProductSelectedMulti())
					{
						btnSelectedProducts.Enabled = true;
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtleastOnePrd"));
						return false;
					}
				}
				else if (((optSelectedProducts.Checked && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Product.ToString(), TextCompare: false) == 0) ? true : false) && intPKID == 0)
				{
					if (_DtProductsTier == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
						return false;
					}
					if ((optSelectedProducts.Checked && DtProductsTier.Rows.Count == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
						return false;
					}
				}
			}
			if (optSelectedShops.Checked && !ISShopSelected())
			{
				btnSelectedShops.Enabled = true;
				btnSelectedShops_Click(null, null);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				return false;
			}
			if ((global::Utility.Utility.blnIsLoyaltyClubOn & chkIsCampaignDisc.Checked) && rdSelectedCustomers.Checked && !ISCustomerTypeSelected())
			{
				Button1.Enabled = true;
				Button1_Click(null, null);
				ModUtlGlobalFunctions.ShowValidationMessage("No customer type is selected. Kindly select at least one customer type");
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text, string.Empty, TextCompare: false) != 0)
			{
				if (!Versioned.IsNumeric(txtSortOrder.Text))
				{
					txtSortOrder.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					return false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				txtSortOrder.Text = "0";
			}
			FillModel();
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (ISDiscountExist())
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDiscExistValidation"));
					dtpStartDate.Focus();
					return false;
				}
			}
			else if (Mode != global::Utility.Utility.EnumDataMode.Edit)
			{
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

	private bool ISDiscountExist()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Invoice.ToString(), TextCompare: false) == 0)
			{
				if (new DiscountDAL().ISMarketingDiscountExist(mobjModel))
				{
					return true;
				}
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeTo.Text, EnumChargeToValue.Product.ToString(), TextCompare: false) == 0)
			{
				if (new DiscountDAL().ISProductDiscountExist(mobjModel))
				{
					if ((Conversions.ToDouble(mobjModel.DiscountType) != 8.0 && Conversions.ToDouble(mobjModel.DiscountType) != 9.0 && Conversions.ToDouble(mobjModel.DiscountType) != 10.0) ? true : false)
					{
						btnValidateDiscount.Visible = true;
					}
					return true;
				}
				btnValidateDiscount.Visible = false;
				return false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	private void BuildListOfSelectedProductItemID()
	{
		checked
		{
			try
			{
				if (optAllProducts.Checked)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProducts.DataSource;
				int count = dataTable.Rows.Count;
				SelectedProductItemID = "0";
				ListOfSelectedProductDisc = "0";
				ListOfSelectedProductDiscType = "0";
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][1]))
					{
						SelectedProductItemID = SelectedProductItemID + "," + dataTable.Rows[num2][10].ToString();
						ListOfSelectedProductDisc = ListOfSelectedProductDisc + "," + dataTable.Rows[num2][5].ToString();
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][6].ToString(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][6].ToString(), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0))
						{
							btnSelectedProducts_Click(null, null);
							throw new Exception("Discount Type is not selected for the selected product;selection missing in Product List/Grid");
						}
						if (!Versioned.IsNumeric(grdProducts.GetRow(num2).Cells[6].Value.ToString()))
						{
							ListOfSelectedProductDiscType = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ListOfSelectedProductDiscType + ",", cboDiscountType.SelectedValue));
						}
						else
						{
							ListOfSelectedProductDiscType = ListOfSelectedProductDiscType + "," + dataTable.Rows[num2][6].ToString();
						}
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPKID = 0;
			QtyDiscountConfig = "";
			blnClearGridPressed = false;
			txtDiscName.Text = string.Empty;
			txtCode.Text = string.Empty;
			txtSortOrder.Text = Conversions.ToString(0);
			txtComments.Text = string.Empty;
			txtDiscName.Text = string.Empty;
			txtDiscPer.Text = string.Empty;
			txtMultiTask.Text = string.Empty;
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(6.0);
			dtpStartTime.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + " 12:00 AM";
			dtpEndTime.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + " 11:59 PM";
			chkAllTimes.Checked = true;
			optAllDays.Checked = true;
			optAllProducts.Checked = true;
			optSelectedShops.Checked = true;
			ChkDiscCategory.Checked = false;
			optAllSale.Checked = true;
			cboDiscountType.SelectedIndex = 0;
			cboChargeTo.SelectedIndex = 0;
			txtDiscName.Focus();
			PopulateDaysList();
			poulateShopGrid();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			PvtMODE = Conversions.ToString(0);
			grpProdCtrlContainer.Visible = false;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				rdAllCustomers.Checked = true;
				chkIsCampaignDisc.Checked = false;
			}
			if (!chkIsCampaignDisc.Checked)
			{
				grpMembership.Enabled = false;
				rdSelectedCustomers.Enabled = false;
				rdAllCustomers.Enabled = false;
			}
			SavedDiscountType = 0;
			DtProductsX = null;
			DtProductsY = null;
			_DtProductsTier = null;
			IsShopBasedPrice.Checked = false;
			IsShopBasedPrice.Enabled = true;
			rdAllCustomers.Visible = false;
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
		checked
		{
			try
			{
				bool flag = false;
				if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					goto IL_097c;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult != DialogResult.Yes)
				{
					goto IL_097c;
				}
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
				if (mobjModel.ReportTemplateOfX == null)
				{
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
					{
						goto IL_033b;
					}
					DataTable dtProductsTier = _DtProductsTier;
					DataView dataView = new DataView(dtProductsTier);
					dataView.RowFilter = "Price>OriginalPrice and Checked=True";
					dtProductsTier = dataView.ToTable();
					if (dtProductsTier.Rows.Count > 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidDiscount"));
						MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
						MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
						MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
						MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
						MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = true;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = false;
						ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
						MyProject.Forms.frmMultiTierDiscount.ShowDialog();
						_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
					}
					else
					{
						dataView = new DataView(_DtProductsTier);
						dataView.RowFilter = "Checked=True";
						dataView.Sort = "ProductCode ASC, FromQty ASC";
						DataTable dt = dataView.ToTable();
						ValidateQtyRange(dt);
						dataView.RowFilter = "IsInValid=1";
						dtProductsTier = dataView.ToTable();
						if (dtProductsTier.Rows.Count <= 0)
						{
							goto IL_033b;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidTierDiscount"));
						MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
						MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
						MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
						MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
						MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = true;
						ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
						MyProject.Forms.frmMultiTierDiscount.ShowDialog();
						_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
					}
				}
				else
				{
					if (mobjModel.ReportTemplateOfX.AdvanceQuery.Length >= 12000)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Number of products exceeded from limit. Please decrease the number of selected products and try again.");
						goto IL_097c;
					}
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
					{
						goto IL_07cb;
					}
					DataTable dtProductsTier2 = _DtProductsTier;
					DataView dataView2 = new DataView(dtProductsTier2);
					dataView2.RowFilter = "Price>OriginalPrice and Checked=True";
					dtProductsTier2 = dataView2.ToTable();
					if (dtProductsTier2.Rows.Count > 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidDiscount"));
						MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
						MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
						MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
						MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
						MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = true;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = false;
						ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
						MyProject.Forms.frmMultiTierDiscount.ShowDialog();
						_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
					}
					else
					{
						dataView2 = new DataView(_DtProductsTier);
						dataView2.RowFilter = "Checked=True";
						dataView2.Sort = "ProductCode ASC, FromQty ASC";
						DataTable dt2 = dataView2.ToTable();
						ValidateQtyRange(dt2);
						dataView2.RowFilter = "IsInValid=1";
						dtProductsTier2 = dataView2.ToTable();
						if (dtProductsTier2.Rows.Count <= 0)
						{
							goto IL_07cb;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidTierDiscount"));
						MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
						MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
						MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
						MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
						MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = false;
						MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = true;
						ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
						MyProject.Forms.frmMultiTierDiscount.ShowDialog();
						_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
					}
				}
				goto end_IL_0002;
				IL_07cb:
				if (!(((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Price.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Discount.ToString()).ToString(), TextCompare: false) == 0)) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
				{
					goto IL_08a0;
				}
				grdProducts.Update();
				DataTable table = (DataTable)grdProducts.DataSource;
				DataView dataView3 = new DataView(table);
				dataView3.RowFilter = "Discount>RetailPrice and SelectMe=True";
				table = dataView3.ToTable();
				if (table.Rows.Count <= 0)
				{
					goto IL_08a0;
				}
				ApplyGridFormat();
				goto end_IL_0002;
				IL_08a0:
				Application.DoEvents();
				if (new DiscountDAL().Add(mobjModel))
				{
					Application.DoEvents();
					blnIsControlReset = true;
					GetAllRecords();
					Application.DoEvents();
					short num = (short)(grdAllRecords.RowCount - 1);
					short num2 = 0;
					while (true)
					{
						short num3 = num2;
						short num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[1].Value, mobjModel.DiscountName, TextCompare: false))
						{
							grdAllRecords.Row = num2;
							break;
						}
						num2 = (short)unchecked(num2 + 1);
					}
					Application.DoEvents();
					ReSetControls();
					blnIsControlReset = false;
					Application.DoEvents();
				}
				goto IL_097c;
				IL_097c:
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				goto end_IL_0002;
				IL_033b:
				if (!(((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Price.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Discount.ToString()).ToString(), TextCompare: false) == 0)) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
				{
					goto IL_0410;
				}
				grdProducts.Update();
				table = (DataTable)grdProducts.DataSource;
				dataView3 = new DataView(table);
				dataView3.RowFilter = "Discount>RetailPrice and SelectMe=True";
				table = dataView3.ToTable();
				if (table.Rows.Count <= 0)
				{
					goto IL_0410;
				}
				ApplyGridFormat();
				goto end_IL_0002;
				IL_0410:
				Application.DoEvents();
				if (new DiscountDAL().Add(mobjModel))
				{
					Application.DoEvents();
					blnIsControlReset = true;
					GetAllRecords();
					Application.DoEvents();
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
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[1].Value, mobjModel.DiscountName, TextCompare: false))
						{
							grdAllRecords.Row = num6;
							break;
						}
						num6 = (short)unchecked(num6 + 1);
					}
					Application.DoEvents();
					ReSetControls();
					blnIsControlReset = false;
					Application.DoEvents();
				}
				goto IL_097c;
				end_IL_0002:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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
		checked
		{
			try
			{
				bool flag = false;
				Cursor = Cursors.WaitCursor;
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						if (!(((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Price.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Flat_Discount.ToString()).ToString(), TextCompare: false) == 0)) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
						{
							goto IL_011d;
						}
						grdProducts.Update();
						DataTable table = (DataTable)grdProducts.DataSource;
						DataView dataView = new DataView(table);
						dataView.RowFilter = "Discount>RetailPrice and SelectMe=True";
						table = dataView.ToTable();
						if (table.Rows.Count <= 0)
						{
							goto IL_011d;
						}
						ApplyGridFormat();
					}
				}
				goto end_IL_0002;
				IL_0410:
				Application.DoEvents();
				if (new DiscountDAL().Update(mobjModel))
				{
					Application.DoEvents();
					int discountID = mobjModel.DiscountID;
					grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
					Application.DoEvents();
					blnIsControlReset = true;
					GetAllRecords();
					blnIsControlReset = false;
					mobjModel.DiscountID = discountID;
					Application.DoEvents();
					short num = (short)(grdAllRecords.RowCount - 1);
					short num2 = 0;
					while (true)
					{
						short num3 = num2;
						short num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.DiscountID, TextCompare: false))
						{
							grdAllRecords.Row = num2;
							break;
						}
						num2 = (short)unchecked(num2 + 1);
					}
					grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
					Application.DoEvents();
					grdAllRecords_SelectionChanged(null, null);
					Application.DoEvents();
					ModUtlGlobalFunctions.EndProgressBar(this);
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
				}
				goto end_IL_0002;
				IL_011d:
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatingRecInfo"), this);
				if (_DtProductsTier == null || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0) & optSelectedProducts.Checked & (cboChargeTo.SelectedIndex == 1)))
				{
					goto IL_0410;
				}
				DataTable dtProductsTier = _DtProductsTier;
				DataView dataView2 = new DataView(dtProductsTier);
				dataView2.RowFilter = "Price>OriginalPrice and Checked=True";
				dtProductsTier = dataView2.ToTable();
				if (dtProductsTier.Rows.Count > 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidDiscount"));
					MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
					MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
					MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
					MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
					MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = true;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
					MyProject.Forms.frmMultiTierDiscount.ShowDialog();
					_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
				}
				else
				{
					dataView2 = new DataView(_DtProductsTier);
					dataView2.RowFilter = "Checked=True";
					dataView2.Sort = "ProductCode ASC, FromQty ASC";
					DataTable dt = dataView2.ToTable();
					ValidateQtyRange(dt);
					dataView2.RowFilter = "IsInValid=1 and Checked=True";
					dtProductsTier = dataView2.ToTable();
					if (dtProductsTier.Rows.Count <= 0)
					{
						goto IL_0410;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidTierDiscount"));
					MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
					MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
					MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
					MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
					MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = false;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = true;
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
					MyProject.Forms.frmMultiTierDiscount.ShowDialog();
					_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
				}
				end_IL_0002:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				Cursor = Cursors.Default;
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

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.DecryptWithALP(global::Utility.Utility.GetSystemConfigurationValue("Version"))) == 1.0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				optAllShops.Checked = true;
				grpShop.Enabled = false;
			}
			grpProducts.Width = 806;
			grpProducts.Height = 501;
			ctrlProductSelection.Width = 752;
			ctrlProductSelection.Height = 312;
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

	private bool ISProductSelected()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProducts.DataSource;
				int count = dataTable.Rows.Count;
				intDiscountType = 0;
				int num = count - 1;
				int num2 = 0;
				int num5 = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][1]))
					{
						num5++;
						return true;
					}
					num2++;
				}
				if (num5 > 0)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private bool ISProductSelectedMulti()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
				int count = dataTable.Rows.Count;
				intDiscountType = 0;
				int num = count - 1;
				int num2 = 0;
				int num5 = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][1]))
					{
						num5++;
						return true;
					}
					num2++;
				}
				if (num5 > 0)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private bool ISShopSelected()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdShops.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				int num = 0;
				int num2 = count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num3][0]))
					{
						num++;
						return true;
					}
					num3++;
				}
				if (num > 0)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private bool ISDaySelected()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdDaysSelection.DataSource;
				int count = dataTable.Rows.Count;
				int num = count - 1;
				int num2 = 0;
				int num5 = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][0]))
					{
						num5++;
						return true;
					}
					num2++;
				}
				if (num5 > 0)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private void BuildListOfSelectedShopID()
	{
		checked
		{
			try
			{
				if (optAllShops.Checked)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdShops.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				SelectedShopsID = "0";
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(dataTable.Rows[num2][0]))
						{
							SelectedShopsID = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(SelectedShopsID + ",", dataTable.Rows[num2][1]));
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
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private string GetListOfSelectedDays()
	{
		string text = "";
		string[] array = new string[7]
		{
			DayOfWeek.Monday.ToString(),
			DayOfWeek.Tuesday.ToString(),
			DayOfWeek.Wednesday.ToString(),
			DayOfWeek.Thursday.ToString(),
			DayOfWeek.Friday.ToString(),
			DayOfWeek.Saturday.ToString(),
			DayOfWeek.Sunday.ToString()
		};
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdDaysSelection.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][0]))
					{
						text = ((text.ToString().Trim().Length != 0) ? (text + "," + array[num2].Trim()) : array[num2].Trim());
					}
					num2++;
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private void PrintReport()
	{
		try
		{
			MessageBox.Show("Currently Print functionality is missing...due to incompletion of Application structure", "Pausing Functionality", MessageBoxButtons.OK);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string funFilterReserveText(string Txt)
	{
		string text = default(string);
		try
		{
			text = Strings.Replace(Txt, "_", " ", 1, -1, CompareMethod.Text);
			text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return text;
	}

	private void poulateShopGrid()
	{
		try
		{
			DataTable shopList = new DiscountDAL().GetShopList();
			grdShops.DataSource = shopList;
			grdShops.RetrieveStructure();
			ApplyShopGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void REPoulateDaysGrid(string ParamSelectedOption, string ParamarrDays)
	{
		string[] array = new string[7]
		{
			DayOfWeek.Monday.ToString(),
			DayOfWeek.Tuesday.ToString(),
			DayOfWeek.Wednesday.ToString(),
			DayOfWeek.Thursday.ToString(),
			DayOfWeek.Friday.ToString(),
			DayOfWeek.Saturday.ToString(),
			DayOfWeek.Sunday.ToString()
		};
		checked
		{
			try
			{
				string[] array2 = Strings.Split(ParamarrDays, ",");
				ArrayList arrayList = new ArrayList();
				int num = array2.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					arrayList.Add(array2[num2]);
					num2++;
				}
				DataTable dataTable = (DataTable)grdDaysSelection.DataSource;
				dataTable?.AcceptChanges();
				num2 = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						row[0] = true;
					}
					btnSelectedDays.Enabled = false;
					optAllDays.Checked = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.Selected.ToString(), TextCompare: false) == 0)
				{
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (arrayList.Contains(array[num2]))
						{
							row2[0] = true;
						}
						else
						{
							row2[0] = false;
						}
						num2++;
					}
					btnSelectedDays.Enabled = true;
					optSelectedDays.Checked = true;
				}
				dataTable.AcceptChanges();
				grdDaysSelection.DataSource = dataTable;
				grdDaysSelection.RetrieveStructure();
				ApplyDaysGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void REPoulateShopGrid(string ParamSelectedOption)
	{
		checked
		{
			try
			{
				mobjModel = new Discount();
				Discount discount = mobjModel;
				discount.DiscountID = intPKID;
				discount = null;
				DataTable shopList = new DiscountDAL().GetShopList();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
				{
					optAllShops.Checked = true;
					btnSelectedShops.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.Selected.ToString(), TextCompare: false) == 0)
				{
					DataTable selectedShopList = new DiscountDAL().GetSelectedShopList(mobjModel);
					ArrayList arrayList = new ArrayList();
					int num = selectedShopList.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						arrayList.Add(selectedShopList.Rows[num2][0].ToString());
						num2++;
					}
					int num5 = shopList.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num6 = num2;
						int num4 = num5;
						if (num6 > num4)
						{
							break;
						}
						if (arrayList.Contains(shopList.Rows[num2]["Shop Id"].ToString()))
						{
							shopList.Rows[num2]["Checked"] = true;
						}
						else
						{
							shopList.Rows[num2]["Checked"] = false;
						}
						num2++;
					}
					optSelectedShops.Checked = true;
					btnSelectedShops.Enabled = true;
				}
				grdShops.DataSource = shopList;
				grdShops.RetrieveStructure();
				ApplyShopGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void REPoulateProductGrid(string ParamSelectedOption)
	{
		try
		{
			mobjModel = new Discount();
			Discount discount = mobjModel;
			discount.DiscountID = intPKID;
			discount = null;
			grdProducts.DataSource = null;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) != 0 && IsShopBasedPrice.Checked)
			{
				BuildListOfSelectedShopID();
				ShopBasedId = Conversions.ToString(Interaction.IIf(SelectedShopsID == null, "", SelectedShopsID.Split(',')[1]));
			}
			DataTable enteredProductList = new DiscountDAL().GetEnteredProductList(intPKID, "", 0L, "", ShopBasedId);
			enteredProductList.Columns[15].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
			{
				optAllProducts.Checked = true;
				btnSelectedProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.Selected.ToString(), TextCompare: false) == 0)
			{
				optSelectedProducts.Checked = true;
			}
			if (grdProducts.RecordCount < 1)
			{
				UniqueConstraint constraint = new UniqueConstraint("ProditemID", enteredProductList.Columns[10], isPrimaryKey: true);
				enteredProductList.Constraints.Add(constraint);
				grdProducts.DataSource = enteredProductList;
				grdProducts.RetrieveStructure();
				ApplyProductGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UpdateDiscounTypeINProductGrid()
	{
		checked
		{
			try
			{
				if (blnIsControlReset || optAllProducts.Checked)
				{
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatingDiscType"), this);
				if (grdProducts.RecordCount <= 0)
				{
					return;
				}
				Application.DoEvents();
				DataTable dataTable = (DataTable)grdProducts.DataSource;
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
					Application.DoEvents();
					if ((dataTable.Rows[num2].RowState == DataRowState.Added && Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable.Rows[num2][5], "")) == 0.0) ? true : false)
					{
						dataTable.Rows[num2][6] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
						dataTable.Rows[num2][5] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscPer.Text.Trim(), string.Empty, TextCompare: false) == 0, 0, Math.Round(Conversions.ToDouble(txtDiscPer.Text), DiscRound)));
					}
					num2++;
				}
				grdProducts.Refetch();
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void SetDiscounTypeINProductGrid()
	{
		checked
		{
			try
			{
				if (blnIsControlReset || optAllProducts.Checked)
				{
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatingDiscType"), this);
				if (intPKID >= 1 || grdProducts.RecordCount <= 0)
				{
					return;
				}
				Application.DoEvents();
				DataTable dataTable = (DataTable)grdProducts.DataSource;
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
					Application.DoEvents();
					dataTable.Rows[num2][6] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
					num2++;
				}
				grdProducts.Refetch();
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void AppendProductListToGrid(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string empty = string.Empty;
		checked
		{
			try
			{
				string text = default(string);
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					text = " Where " + WhereClause;
					text += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					text = " Where " + ctrlProductSelection.WhereString;
					text += " AND tblDefProducts.status = 1";
					break;
				}
				text += " AND tblDefProductPrice.end_date is null";
				string discType = Conversions.ToString(cboDiscountType.SelectedValue);
				long discValue = (long)Math.Round(Conversion.Val(txtDiscPer.Text));
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProducts.DataSource;
				DataTable productListToAppend = new DiscountDAL().GetProductListToAppend(intPKID, discType, discValue, text, ShopBasedId);
				if (dataTable.PrimaryKey.Length == 0)
				{
					dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["Product Item Id"] };
				}
				int num = productListToAppend.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(productListToAppend.Rows[num2]["Product Item Id"].ToString());
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["Line Item"] = productListToAppend.Rows[num2]["Line Item"].ToString();
						dataRow["SelectMe"] = true;
						dataRow["Product ID"] = productListToAppend.Rows[num2]["Product ID"].ToString();
						dataRow["Product Number"] = productListToAppend.Rows[num2]["Product Number"].ToString();
						dataRow["Product Name"] = productListToAppend.Rows[num2]["Product Name"].ToString();
						dataRow["Discount"] = Conversion.Val(txtDiscPer.Text);
						dataRow["Discount Type"] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
						dataRow["Select Product ItemID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Select Product ItemID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Select Product ItemID"])), 0, productListToAppend.Rows[num2]["Select Product ItemID"].ToString()));
						dataRow["size"] = productListToAppend.Rows[num2]["size"].ToString();
						dataRow["Combination"] = productListToAppend.Rows[num2]["Combination"].ToString();
						dataRow["Product Item Id"] = productListToAppend.Rows[num2]["Product Item Id"].ToString();
						dataRow["Action"] = productListToAppend.Rows[num2]["Action"].ToString();
						dataRow["Discount Product ID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Discount Product ID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Discount Product ID"])), 0, productListToAppend.Rows[num2]["Discount Product ID"].ToString()));
						dataRow["RetailPrice"] = productListToAppend.Rows[num2]["RetailPrice"].ToString();
						dataTable.Rows.Add(dataRow);
					}
					num2++;
				}
				productListToAppend.Columns[15].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
				grdProducts.Refetch();
				ApplyProductGridSettings();
				Application.DoEvents();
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

	private void frmDiscounts_AutoSizeChanged(object sender, EventArgs e)
	{
	}

	private void frmDiscounts_Leave(object sender, EventArgs e)
	{
	}

	private void frmEmployeeType_Resize(object sender, EventArgs e)
	{
	}

	private void frmDiscount_Load(object sender, EventArgs e)
	{
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				grpMembership.Visible = true;
				chkIsCampaignDisc.Visible = true;
				chkIsCampaignDisc.Checked = false;
			}
			else
			{
				grpMembership.Visible = false;
			}
			Visible = true;
			Application.DoEvents();
			DiscRound = 2;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			UiCtrlProductCode.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			PvtMODE = Conversions.ToString(0);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			PvtMODE = Conversions.ToString(1);
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
			UiCtrlGridBarProduct.txtGridTitle.Visible = false;
			UiCtrlGridBarProduct.btnExport.Visible = true;
			UiCtrlGridBarProduct.btnPrint.Visible = false;
			UiCtrlGridBarProduct.lblGridTitle.Visible = false;
			grpProdCtrlContainer.Visible = false;
			ChkDiscCategory.Visible = false;
			optAllShops.Visible = false;
			optSelectedShops.Checked = true;
			try
			{
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
				{
					IsShopBasedPrice.Visible = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				IsShopBasedPrice.Visible = true;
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

	private void frmDiscount_Activated(object sender, EventArgs e)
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
				PvtMODE = Conversions.ToString(0);
				ReSetControls();
				optAllShops.Visible = false;
				optSelectedShops.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
				if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
				{
					optAllShops.Visible = false;
					optSelectedShops.Checked = true;
				}
				else
				{
					optAllShops.Visible = true;
					optAllShops.Enabled = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				PvtMODE = Conversions.ToString(1);
				grdAllRecords_SelectionChanged(null, null);
				if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
				{
					optAllShops.Visible = false;
					optSelectedShops.Checked = true;
				}
				else
				{
					optAllShops.Visible = true;
					optAllShops.Enabled = false;
				}
				PvtMODE = Conversions.ToString(0);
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			blnClearGridPressed = false;
			Cursor = Cursors.WaitCursor;
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				Application.DoEvents();
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPKID = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
					IsShopBasedPrice.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(28).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
					IsShopBasedPrice.Enabled = false;
					txtDiscName.Text = grdAllRecords.GetValue(1).ToString();
					txtCode.Text = grdAllRecords.GetValue(2).ToString();
					dtpStartTime.Text = grdAllRecords.GetValue(16).ToString();
					dtpEndTime.Text = grdAllRecords.GetValue(17).ToString();
					txtSortOrder.Text = grdAllRecords.GetValue(5).ToString();
					txtComments.Text = grdAllRecords.GetValue(6).ToString();
					QtyDiscountConfig = grdAllRecords.GetValue("QtydiscountConfiguration").ToString();
					blnIsControlReset = true;
					cboDiscountType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(7).ToString()));
					SavedDiscountType = Conversions.ToInteger(cboDiscountType.SelectedValue);
					blnIsControlReset = false;
					cboChargeTo.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), ModUtlVariables.gstrComboZeroIndexString, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(9).ToString(), "Product", TextCompare: false) == 0, 1, 2))));
					Application.DoEvents();
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, Strings.Replace(EnumDiscountValue.Qty_Disc_Percentage.ToString(), "_", " "), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, Strings.Replace(EnumDiscountValue.Unit_Discount.ToString(), "_", " "), TextCompare: false) == 0))
					{
						txtDiscPer.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(10).ToString()), DiscRound));
					}
					else
					{
						txtDiscPer.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(10).ToString()), DiscRound));
					}
					txtMultiTask.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString())), DiscRound));
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3))))
					{
						dtpStartDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
					}
					else
					{
						dtpStartDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(3).ToString());
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(4))))
					{
						dtpEndDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
					}
					else
					{
						dtpEndDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(4).ToString());
					}
					ChkDiscCategory.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(11).ToString().ToUpper()) == Conversions.ToBoolean("TRUE"), true, false));
					chkAllTimes.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(15).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "ALL", TextCompare: false) == 0)
					{
						optAllSale.Checked = true;
					}
					else
					{
						optSelectedSale.Checked = true;
					}
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(18).ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						REPoulateDaysGrid(EnumOptionSelected.All.ToString(), grdAllRecords.GetValue(19).ToString());
					}
					else
					{
						REPoulateDaysGrid(EnumOptionSelected.Selected.ToString(), grdAllRecords.GetValue(19).ToString());
					}
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(13).ToString().ToUpper(), "ALL", TextCompare: false) == 0)
					{
						REPoulateShopGrid(EnumOptionSelected.All.ToString());
					}
					else
					{
						REPoulateShopGrid(EnumOptionSelected.Selected.ToString());
					}
					Application.DoEvents();
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) != 0) ? true : false)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(12).ToString().ToUpper(), "ALL", TextCompare: false) == 0)
						{
							REPoulateProductGrid(EnumOptionSelected.All.ToString());
						}
						else
						{
							REPoulateProductGrid(EnumOptionSelected.Selected.ToString());
						}
					}
					if (global::Utility.Utility.blnIsLoyaltyClubOn)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(22).ToString().ToUpper(), "ALL", TextCompare: false) == 0)
						{
							REPoulateCustomerTypeID(EnumOptionSelected.All.ToString());
						}
						else
						{
							REPoulateCustomerTypeID(EnumOptionSelected.Selected.ToString());
						}
						chkIsCampaignDisc.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "True", TextCompare: false) == 0, "True", "False"));
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					Application.DoEvents();
					grpProdCtrlContainer.Visible = false;
				}
				strSavedType = cboDiscountType.Text;
				strNewType = strSavedType;
				dblSavedDiscValue = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscPer.Text.Trim(), string.Empty, TextCompare: false) == 0, 0, Math.Round(Conversions.ToDouble(txtDiscPer.Text), DiscRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0)
				{
					frmDiscountPopup frmDiscountPopup2 = new frmDiscountPopup();
					frmDiscountPopup2.intPKDiscountId = intPKID;
					frmDiscountPopup2.txtQtyOfX.Text = Conversions.ToString(Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString())));
					frmDiscountPopup2.txtIntDiscPerOnY.Text = Conversions.ToString(Conversions.ToInteger(grdAllRecords.GetValue(10).ToString()));
					intQuantityOfX = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString()));
					intDiscountPerOnY = Conversions.ToInteger(grdAllRecords.GetValue(10).ToString());
					DtProductsX = null;
					DtProductsY = null;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0)
				{
					intQuantityOfX = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString()));
				}
				if (intPKID != 0)
				{
					_DtProductsTier = null;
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
		finally
		{
			if (!blnIsControlReset)
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			Cursor = Cursors.Default;
		}
	}

	private void frmDiscount_KeyDown(object sender, KeyEventArgs e)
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
				if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
				{
					optAllShops.Visible = false;
					optSelectedShops.Checked = true;
				}
				else
				{
					optAllShops.Visible = true;
					optAllShops.Enabled = false;
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
				optAllShops.Visible = false;
				optSelectedShops.Checked = true;
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
				if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
				{
					optAllShops.Visible = false;
					optSelectedShops.Checked = true;
				}
				else
				{
					optAllShops.Visible = true;
					optAllShops.Enabled = false;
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
				if ((e.Control & (e.KeyCode == Keys.P)) || e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Discount");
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

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
				string text = string.Empty;
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
				}
				e.Row.Cells[1].Value = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " (", grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[1], AggregateFunction.Count)), ") ");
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

	public void ApplyShopGridSettings()
	{
		try
		{
			grdShops.RootTable.Columns[2].FormatString = "";
			grdShops.RootTable.Columns[1].Visible = false;
			grdShops.RootTable.Columns[3].Width = 160;
			grdShops.RootTable.Columns[2].Width = 120;
			grdShops.RootTable.Columns[0].Width = 50;
			grdShops.RootTable.Columns[0].Caption = "";
			grdShops.AllowEdit = InheritableBoolean.True;
			grdShops.RootTable.Columns[0].EditType = EditType.CheckBox;
			grdShops.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdShops.RootTable.Columns[3].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdShops.Name, grdShops);
			grdShops.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object ApplyGridFormat(string Condition = "")
	{
		try
		{
			if (grdProducts.RootTable != null)
			{
				btnSelectedProducts.PerformClick();
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidDiscount"));
				GridEXSortKey gridEXSortKey = new GridEXSortKey();
				gridEXSortKey.Column = grdProducts.RootTable.Columns[15];
				gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
				grdProducts.RootTable.SortKeys.Clear();
				grdProducts.RootTable.SortKeys.Add(gridEXSortKey);
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdProducts.RootTable.Columns[15], ConditionOperator.Equal, 1);
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdProducts.RootTable.FormatConditions.Add(gridEXFormatCondition);
				grdProducts.Row = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	public void ApplyProductGridSettings()
	{
		try
		{
			grdProducts.RootTable.Columns[5].FormatString = "";
			grdProducts.RootTable.Columns[10].FormatString = "";
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdProducts.RootTable.Columns[8].Visible = false;
				grdProducts.RootTable.Columns[9].Visible = false;
			}
			grdProducts.RootTable.Columns[2].Visible = false;
			grdProducts.RootTable.Columns[7].Visible = false;
			grdProducts.RootTable.Columns[10].Visible = false;
			grdProducts.RootTable.Columns[12].Visible = false;
			grdProducts.RootTable.Columns[11].Visible = false;
			grdProducts.RootTable.Columns[10].Visible = false;
			if (grdProducts.RootTable.Columns.Count > 13)
			{
				grdProducts.RootTable.Columns[13].Visible = false;
			}
			grdProducts.RootTable.Columns[0].Width = 120;
			grdProducts.RootTable.Columns[4].Width = 150;
			grdProducts.RootTable.Columns[14].Width = 100;
			grdProducts.RootTable.Columns[14].Position = 5;
			grdProducts.RootTable.Columns[14].Caption = "Retail Price";
			grdProducts.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdProducts.RootTable.Columns[15].Visible = false;
			grdProducts.RootTable.Columns[1].Width = 40;
			grdProducts.RootTable.Columns[3].Width = 100;
			grdProducts.RootTable.Columns[5].Width = 60;
			grdProducts.RootTable.Columns[6].Width = 100;
			grdProducts.RootTable.Columns[8].Width = 60;
			grdProducts.RootTable.Columns[9].Width = 80;
			grdProducts.RootTable.Columns[1].Caption = "";
			grdProducts.AllowEdit = InheritableBoolean.True;
			grdProducts.RootTable.Columns[1].EditType = EditType.CheckBox;
			grdProducts.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[14].EditType = EditType.NoEdit;
			grdProducts.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdProducts.RootTable.Columns[6].HasValueList = true;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()], "");
			grdProducts.RootTable.Columns[6].ValueList.PopulateValueList(filterDataFromDataTable, "Discount Type ID", "Discount Type Name");
			grdProducts.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdProducts.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdProducts.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdProducts.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdProducts.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdProducts.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdProducts.RootTable.Columns[1].FilterEditType = FilterEditType.NoEdit;
			grdProducts.RootTable.Columns[14].FilterEditType = FilterEditType.TextBox;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdProducts.Name, grdProducts);
			grdProducts.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyDaysGridSettings()
	{
		checked
		{
			try
			{
				grdDaysSelection.RootTable.Columns[1].Visible = false;
				grdDaysSelection.RootTable.Columns[0].Width = 30;
				grdDaysSelection.RootTable.Columns[2].Width = 100;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmDiscounts.ToString() + "' AND [Control Name] like 'grdDaysSelection%'");
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					int num = filterDataFromDataTable.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						foreach (GridEXColumn column in grdDaysSelection.RootTable.Columns)
						{
							string[] array = (string[])NewLateBinding.LateGet(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName], null, "Split", new object[1] { "." }, null, null, null);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, array[1], TextCompare: false) == 0)
							{
								column.Caption = Conversions.ToString(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
								column.HeaderStyle.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
								break;
							}
						}
						num2++;
					}
					grdDaysSelection.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
				}
				grdDaysSelection.RootTable.Columns[0].Caption = "";
				grdDaysSelection.AllowEdit = InheritableBoolean.True;
				grdDaysSelection.RootTable.Columns[0].EditType = EditType.CheckBox;
				grdDaysSelection.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdDaysSelection.RecordNavigator = false;
				grdDaysSelection.TotalRow = InheritableBoolean.False;
				grdDaysSelection.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
				grdDaysSelection.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public string funRemoveReserveChar(string Txt)
	{
		try
		{
			return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PopulateDaysList()
	{
		string[] array = new string[7]
		{
			DayOfWeek.Monday.ToString(),
			DayOfWeek.Tuesday.ToString(),
			DayOfWeek.Wednesday.ToString(),
			DayOfWeek.Thursday.ToString(),
			DayOfWeek.Friday.ToString(),
			DayOfWeek.Saturday.ToString(),
			DayOfWeek.Sunday.ToString()
		};
		try
		{
			DataTable daysList = new DiscountDAL().GetDaysList();
			grdDaysSelection.DataSource = daysList;
			grdDaysSelection.RetrieveStructure();
			ApplyDaysGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCloseShopList_Click(object sender, EventArgs e)
	{
		try
		{
			grpShop.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSelectedShops_Click(object sender, EventArgs e)
	{
		try
		{
			grpShop.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSelectedProducts_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (IsShopBasedPrice.Checked)
				{
					if (ISMultiShopSelected())
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Only one store can be selected in case of 'shop based' prices");
						return;
					}
					BuildListOfSelectedShopID();
					ShopBasedId = Conversions.ToString(Interaction.IIf(SelectedShopsID == null, "", SelectedShopsID.Split(',')[1]));
				}
				else
				{
					ShopBasedId = null;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Please wait loading....", this);
					frmDiscountPopup frmDiscountPopup2 = new frmDiscountPopup();
					if ((intPKID > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0) ? true : false)
					{
						frmDiscountPopup2.intPKDiscountId = intPKID;
						frmDiscountPopup2.txtQtyOfX.Text = Conversions.ToString(Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString())));
						frmDiscountPopup2.txtIntDiscPerOnY.Text = Conversions.ToString(Conversions.ToInteger(grdAllRecords.GetValue(10).ToString()));
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(frmDiscountPopup2, frmDiscountPopup2.Name.ToString());
					ModUtlGlobalFunctions.EndProgressBar();
					frmDiscountPopup2.ShowDialog();
					DtProductsX = (DataTable)frmDiscountPopup2.grdProductsX.DataSource;
					DtProductsY = (DataTable)frmDiscountPopup2.grdProductsY.DataSource;
					blnXYProductsRefereshed = true;
					XAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionX.WhereString;
					XBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex == 0, 0, frmDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex));
					XAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionX.WhereString;
					XAdvanceComments = frmDiscountPopup2.ctrlProductSelectionX.txtComments.Text;
					XLineItemIDs = frmDiscountPopup2.ctrlProductSelectionX.lstLineItems.SelectedIDs;
					XCategoryIDs = frmDiscountPopup2.ctrlProductSelectionX.lstCategory.SelectedIDs;
					XGroupIDs = frmDiscountPopup2.ctrlProductSelectionX.lstProductGroup.SelectedIDs;
					XProductBaseAttribute1 = frmDiscountPopup2.ctrlProductSelectionX.lstProductVar4.SelectedIDs;
					XProductBaseAttribute2 = frmDiscountPopup2.ctrlProductSelectionX.lstProductVar1.SelectedIDs;
					XFromProductCode = frmDiscountPopup2.ctrlProductSelectionX.txtProductFrom.txtProductCode.Text;
					XToProductCode = frmDiscountPopup2.ctrlProductSelectionX.txtProductTo.txtProductCode.Text;
					YBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmDiscountPopup2.ctrlProductSelectionY.tbProductAttributes.SelectedIndex == 0, 0, frmDiscountPopup2.ctrlProductSelectionY.tbProductAttributes.SelectedIndex));
					YAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionY.WhereString;
					YAdvanceComments = frmDiscountPopup2.ctrlProductSelectionY.txtComments.Text;
					YLineItemIDs = frmDiscountPopup2.ctrlProductSelectionY.lstLineItems.SelectedIDs;
					YCategoryIDs = frmDiscountPopup2.ctrlProductSelectionY.lstCategory.SelectedIDs;
					YGroupIDs = frmDiscountPopup2.ctrlProductSelectionY.lstProductGroup.SelectedIDs;
					YProductBaseAttribute1 = frmDiscountPopup2.ctrlProductSelectionY.lstProductVar4.SelectedIDs;
					YProductBaseAttribute2 = frmDiscountPopup2.ctrlProductSelectionY.lstProductVar1.SelectedIDs;
					YFromProductCode = frmDiscountPopup2.ctrlProductSelectionY.txtProductFrom.txtProductCode.Text;
					YToProductCode = frmDiscountPopup2.ctrlProductSelectionY.txtProductTo.txtProductCode.Text;
					XHashTable = new Hashtable();
					YHashTable = new Hashtable();
					XHashTable = frmDiscountPopup2.ManageTemplate(frmDiscountPopup2, XHashTable);
					YHashTable = frmDiscountPopup2.ManageTemplate(frmDiscountPopup2, YHashTable);
					intQuantityOfX = (int)Math.Round(Conversion.Val(frmDiscountPopup2.txtQtyOfX.Text));
					intDiscountPerOnY = (int)Math.Round(Conversion.Val(frmDiscountPopup2.txtIntDiscPerOnY.Text));
					DtProductsX = (DataTable)frmDiscountPopup2.grdProductsX.DataSource;
					DtProductsY = (DataTable)frmDiscountPopup2.grdProductsY.DataSource;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Please wait loading....", this);
					frmUnitDiscountPopup frmUnitDiscountPopup2 = new frmUnitDiscountPopup();
					frmUnitDiscountPopup2.StartPosition = FormStartPosition.CenterParent;
					frmUnitDiscountPopup2.WindowState = FormWindowState.Normal;
					frmUnitDiscountPopup2.ShowInTaskbar = false;
					if ((intPKID > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0) ? true : false)
					{
						frmUnitDiscountPopup2.intPKDiscountId = intPKID;
						frmUnitDiscountPopup2.txtQtyOfX.Text = Conversions.ToString(Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString())));
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(frmUnitDiscountPopup2, frmUnitDiscountPopup2.Name.ToString());
					ModUtlGlobalFunctions.EndProgressBar();
					frmUnitDiscountPopup2.ShowDialog();
					DtProductsX = (DataTable)frmUnitDiscountPopup2.grdProductsX.DataSource;
					blnXYProductsRefereshed = true;
					XAdvanceQuery = frmUnitDiscountPopup2.ctrlProductSelectionX.WhereString;
					XBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmUnitDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex == 0, 0, frmUnitDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex));
					XAdvanceQuery = frmUnitDiscountPopup2.ctrlProductSelectionX.WhereString;
					XAdvanceComments = frmUnitDiscountPopup2.ctrlProductSelectionX.txtComments.Text;
					XLineItemIDs = frmUnitDiscountPopup2.ctrlProductSelectionX.lstLineItems.SelectedIDs;
					XCategoryIDs = frmUnitDiscountPopup2.ctrlProductSelectionX.lstCategory.SelectedIDs;
					XGroupIDs = frmUnitDiscountPopup2.ctrlProductSelectionX.lstProductGroup.SelectedIDs;
					XProductBaseAttribute1 = frmUnitDiscountPopup2.ctrlProductSelectionX.lstProductVar4.SelectedIDs;
					XProductBaseAttribute2 = frmUnitDiscountPopup2.ctrlProductSelectionX.lstProductVar1.SelectedIDs;
					XFromProductCode = frmUnitDiscountPopup2.ctrlProductSelectionX.txtProductFrom.txtProductCode.Text;
					XToProductCode = frmUnitDiscountPopup2.ctrlProductSelectionX.txtProductTo.txtProductCode.Text;
					XHashTable = new Hashtable();
					XHashTable = frmUnitDiscountPopup2.ManageTemplate(frmUnitDiscountPopup2, XHashTable);
					intQuantityOfX = (int)Math.Round(Conversion.Val(frmUnitDiscountPopup2.txtQtyOfX.Text));
					DtProductsX = (DataTable)frmUnitDiscountPopup2.grdProductsX.DataSource;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0)
				{
					MyProject.Forms.frmMultiTierDiscount.StartPosition = FormStartPosition.CenterParent;
					MyProject.Forms.frmMultiTierDiscount.WindowState = FormWindowState.Normal;
					MyProject.Forms.frmMultiTierDiscount.intPKDiscountId = intPKID;
					MyProject.Forms.frmMultiTierDiscount.dtProductHelp = _DtProductsTier;
					MyProject.Forms.frmMultiTierDiscount.ShowInTaskbar = false;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidation = false;
					MyProject.Forms.frmMultiTierDiscount.CalledFromValidationMissingOverlapping = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmMultiTierDiscount, MyProject.Forms.frmMultiTierDiscount.Name);
					MyProject.Forms.frmMultiTierDiscount.ShowDialog();
					_DtProductsTier = (DataTable)MyProject.Forms.frmMultiTierDiscount.grdAllRecords.DataSource;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowProgressBar("Please wait loading....", this);
					frmBuyXGetDiscount frmBuyXGetDiscount2 = new frmBuyXGetDiscount();
					frmBuyXGetDiscount2.StartPosition = FormStartPosition.CenterParent;
					frmBuyXGetDiscount2.WindowState = FormWindowState.Normal;
					frmBuyXGetDiscount2.intPKDiscountId = intPKID;
					frmBuyXGetDiscount2.ShowInTaskbar = false;
					if (intPKID > 0)
					{
						frmBuyXGetDiscount2.intPKDiscountId = intPKID;
						frmBuyXGetDiscount2.QtyDiscountConfig = QtyDiscountConfig;
					}
					blnXYProductsRefereshed = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)
					{
						frmBuyXGetDiscount2.lblQty1.Text = "Products Get";
						frmBuyXGetDiscount2.lblQty2.Text = "Products Get";
						frmBuyXGetDiscount2.lblQty3.Text = "Products Get";
						frmBuyXGetDiscount2.ChargedTo = "Invoice";
					}
					else
					{
						frmBuyXGetDiscount2.lblQty1.Text = " Product at";
						frmBuyXGetDiscount2.lblQty2.Text = "rd Product at";
						frmBuyXGetDiscount2.lblQty3.Text = "th Product at";
						frmBuyXGetDiscount2.ChargedTo = "Products";
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(frmBuyXGetDiscount2, frmBuyXGetDiscount2.Name);
					ModUtlGlobalFunctions.EndProgressBar(this);
					frmBuyXGetDiscount2.ShowDialog();
					blnXYProductsRefereshed = true;
					XAdvanceQuery = frmBuyXGetDiscount2.ctrlProductSelectionX.WhereString;
					XBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmBuyXGetDiscount2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex == 0, 0, frmBuyXGetDiscount2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex));
					XAdvanceQuery = frmBuyXGetDiscount2.ctrlProductSelectionX.WhereString;
					XAdvanceComments = frmBuyXGetDiscount2.ctrlProductSelectionX.txtComments.Text;
					XLineItemIDs = frmBuyXGetDiscount2.ctrlProductSelectionX.lstLineItems.SelectedIDs;
					XCategoryIDs = frmBuyXGetDiscount2.ctrlProductSelectionX.lstCategory.SelectedIDs;
					XGroupIDs = frmBuyXGetDiscount2.ctrlProductSelectionX.lstProductGroup.SelectedIDs;
					XProductBaseAttribute1 = frmBuyXGetDiscount2.ctrlProductSelectionX.lstProductVar4.SelectedIDs;
					XProductBaseAttribute2 = frmBuyXGetDiscount2.ctrlProductSelectionX.lstProductVar1.SelectedIDs;
					XFromProductCode = frmBuyXGetDiscount2.ctrlProductSelectionX.txtProductFrom.txtProductCode.Text;
					XToProductCode = frmBuyXGetDiscount2.ctrlProductSelectionX.txtProductTo.txtProductCode.Text;
					XHashTable = new Hashtable();
					XHashTable = frmBuyXGetDiscount2.ManageTemplate(frmBuyXGetDiscount2, XHashTable);
					_DtProductsTier = (DataTable)frmBuyXGetDiscount2.grdProductsX.DataSource;
					QtyDiscountConfig = frmBuyXGetDiscount2.QtyDiscountConfig;
				}
				else
				{
					grpProducts.Visible = true;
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
	}

	private void btnSelectedDays_Click(object sender, EventArgs e)
	{
		try
		{
			grpDays.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCloseDaysList_Click(object sender, EventArgs e)
	{
		try
		{
			grpDays.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboDiscountType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			lblPercentage.Visible = true;
			txtDiscPer.Visible = true;
			lblChargeTo.Visible = true;
			cboChargeTo.Visible = true;
			cboChargeTo.SelectedIndex = 1;
			lblMultiTask.Visible = true;
			txtMultiTask.Visible = true;
			grpProdContainer.Enabled = true;
			btnShowBuyXGetYFree.Visible = true;
			optSelectedProducts.Enabled = true;
			optAllProducts.Checked = true;
			optAllProducts.Enabled = true;
			_DtProductsTier = null;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name]= 'frmDiscounts' AND [Control Name] = 'lblPercentage'");
			string[] array = default(string[]);
			if (filterDataFromDataTable.Count > 0)
			{
				array = Strings.Split(filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString(), "=");
			}
			else
			{
				array[0] = "";
				array[1] = "";
				array[2] = "";
				array[4] = "";
				array[3] = "";
			}
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name]= 'frmDiscounts' AND [Control Name] = 'lblMultiTask'");
			string[] array2 = default(string[]);
			if (filterDataFromDataTable2.Count > 0)
			{
				array2 = Strings.Split(filterDataFromDataTable2[0][global::Utility.Utility.gstrSystemLanguage].ToString(), "=");
			}
			else
			{
				array2[0] = "";
				array2[1] = "";
			}
			btnShowBuyXGetYFree.Visible = false;
			string left = cboDiscountType.Text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Flat_Price.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[0];
				txtMultiTask.Visible = false;
				lblMultiTask.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = false;
				txtMultiTask.Text = Conversions.ToString(0);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Percentage.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[1];
				txtMultiTask.Visible = false;
				lblMultiTask.Visible = false;
				cboChargeTo.Enabled = true;
				txtMultiTask.Text = Conversions.ToString(0);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Qty_Disc_Percentage.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[2];
				lblMultiTask.Text = array2[0];
				txtMultiTask.Visible = true;
				lblMultiTask.Visible = true;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = false;
				grpProdContainer.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Qty_Disc_Value.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[2];
				lblMultiTask.Text = array2[2];
				txtMultiTask.Visible = true;
				lblMultiTask.Visible = true;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = false;
				grpProdContainer.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Unit_Discount.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[3];
				txtMultiTask.Visible = false;
				lblMultiTask.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = false;
				txtMultiTask.Text = Conversions.ToString(0);
				grpProdContainer.Enabled = true;
				optAllProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optSelectedProducts.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Value_Discount.ToString()).ToString(), TextCompare: false) == 0)
			{
				cboChargeTo.Enabled = false;
				lblPercentage.Text = array[1];
				lblMultiTask.Text = array2[1];
				txtMultiTask.Visible = true;
				lblMultiTask.Visible = true;
				cboChargeTo.SelectedIndex = 2;
				cboChargeTo.Enabled = false;
				grpProdContainer.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Flat_Discount.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Text = array[4];
				cboChargeTo.Enabled = true;
				txtMultiTask.Visible = false;
				lblMultiTask.Visible = false;
				txtMultiTask.Text = Conversions.ToString(0);
				optAllProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optSelectedProducts.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = true;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optAllProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Buy_1_Get_1_Free.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = true;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optAllProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = true;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = true;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optAllProducts.Enabled = false;
				btnSelectedProducts.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 2;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = false;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = false;
				optAllProducts.Enabled = false;
				grdInvoiceDiscount.FilterMode = FilterMode.None;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				cboChargeTo.Enabled = true;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = true;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optAllProducts.Enabled = false;
				btnSelectedProducts.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, funFilterReserveText(EnumDiscountValue.Quantity_Break_Discount.ToString()).ToString(), TextCompare: false) == 0)
			{
				lblPercentage.Visible = false;
				txtDiscPer.Visible = false;
				lblChargeTo.Visible = false;
				cboChargeTo.Visible = false;
				cboChargeTo.SelectedIndex = 1;
				lblMultiTask.Visible = false;
				txtMultiTask.Visible = false;
				grpProdContainer.Enabled = true;
				btnSelectedProducts.Enabled = true;
				optSelectedProducts.Enabled = false;
				optSelectedProducts.Checked = true;
				optAllProducts.Enabled = false;
			}
			else
			{
				lblPercentage.Text = array[0];
				lblMultiTask.Text = array2[0];
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Amount.ToString()).ToString(), TextCompare: false) == 0)
			{
				grpGetInvoiceDiscount.Visible = true;
				CreateGridInvoiceDiscount();
				Label label = lblChargeTo;
				Point location = new Point(8, 172);
				label.Location = location;
				ComboBox comboBox = cboChargeTo;
				location = new Point(124, 170);
				comboBox.Location = location;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)
			{
				grpGetInvoiceDiscount.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()).ToString(), TextCompare: false) == 0)
			{
				grpGetInvoiceDiscount.Visible = false;
			}
			else
			{
				grpGetInvoiceDiscount.Visible = false;
				QtyDiscountConfig = "";
				Label label2 = lblChargeTo;
				Point location = new Point(8, 172);
				label2.Location = location;
				ComboBox comboBox2 = cboChargeTo;
				location = new Point(124, 170);
				comboBox2.Location = location;
			}
			SetDiscounTypeINProductGrid();
			strNewType = cboDiscountType.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optSelectedProducts_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optSelectedProducts.Checked)
			{
				if (optSelectedProducts.Checked)
				{
					btnSelectedProducts.Enabled = true;
				}
				grdProducts.DataSource = null;
				intDiscountType = Conversions.ToInteger(cboDiscountType.SelectedValue);
				string text = cboDiscountType.Text;
				long num = checked((long)Math.Round(Conversion.Val(txtDiscPer.Text)));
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

	private void optSelectedShops_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optSelectedShops.Checked)
			{
				btnSelectedShops.Enabled = true;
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

	private void optAllProducts_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			btnSelectedProducts.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optAllShops_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			btnSelectedShops.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optAllDays_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			btnSelectedDays.Enabled = false;
			grpDays.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optSelectedDays_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optSelectedDays.Checked)
			{
				btnSelectedDays.Enabled = true;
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

	private void btnSelectedProducts_EnabledChanged(object sender, EventArgs e)
	{
		try
		{
			if (!btnSelectedProducts.Enabled)
			{
				grpProducts.Visible = false;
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

	private void btnSelectedShops_EnabledChanged(object sender, EventArgs e)
	{
		try
		{
			if (!btnSelectedShops.Enabled)
			{
				grpShop.Visible = false;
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

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void grdProducts_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\u001b' && grpProducts.Visible)
		{
			grpProducts.Visible = false;
		}
	}

	private void chkAllTimes_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllTimes.Checked)
			{
				dtpStartTime.Enabled = false;
				dtpEndTime.Enabled = false;
				dtpStartTime.Value = Conversions.ToDate(Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + " 12:00 AM");
				dtpEndTime.Value = Conversions.ToDate(Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + " 11:59 PM");
			}
			else
			{
				dtpStartTime.Enabled = true;
				dtpEndTime.Enabled = true;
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

	private void cboChargeTo_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboChargeTo.SelectedValue, 1, TextCompare: false))
			{
				grpProdContainer.Enabled = true;
				optAllSale.Enabled = false;
				optSelectedSale.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboChargeTo.SelectedValue, 2, TextCompare: false))
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Products_Discount_on_Qty.ToString()), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Invoice_Discount_on_Qty.ToString()), TextCompare: false) == 0))
				{
					grpProdContainer.Enabled = true;
				}
				else
				{
					grpProdContainer.Enabled = false;
				}
				optAllSale.Enabled = true;
				optSelectedSale.Enabled = true;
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

	private void txtDiscPer_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtDiscPer.Text.Trim()))
			{
				txtDiscPer.Text = "";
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

	private void txtMultiTask_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtMultiTask.Text.Trim()))
			{
				txtMultiTask.Text = "";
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

	private void txtSortOrder_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtSortOrder.Text.Trim()))
			{
				txtSortOrder.Text = "";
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

	private void txtDiscPer_Validated(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, "Percentage", TextCompare: false) == 0 && Conversion.Val(txtDiscPer.Text) > 100.0) ? true : false)
			{
				txtDiscPer.Text = string.Empty;
				txtDiscPer.Focus();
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

	private void txtMultiTask_Validated(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, "Quantity Discount", TextCompare: false) == 0 && Conversion.Val(txtMultiTask.Text) > 100.0) ? true : false)
			{
				txtMultiTask.Text = string.Empty;
				txtMultiTask.Focus();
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

	private void grdAllRecords_FormattingRow_1(object sender, RowLoadEventArgs e)
	{
	}

	private void grpShop_Enter(object sender, EventArgs e)
	{
	}

	private void btnProductsQriteria_Click(object sender, EventArgs e)
	{
		try
		{
			grpProdCtrlContainer.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDiscounts_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == '\u001b')
			{
				if ((!grpProdCtrlContainer.Visible && grpProducts.Visible) ? true : false)
				{
					grpProducts.Visible = false;
				}
				if (grpProdCtrlContainer.Visible)
				{
					grpProdCtrlContainer.Visible = false;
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

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount > 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgClearPrdctsValidation"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					blnClearGridPressed = true;
					grdProducts.DataSource = null;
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

	private void GetProductList(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string text = string.Empty;
		checked
		{
			try
			{
				if (grdProducts.RecordCount > 0)
				{
					return;
				}
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					text = WhereClause;
					text += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					text = ctrlProductSelection.WhereString;
					text += " AND tblDefProducts.status = 1";
					break;
				}
				text += " AND tblDefProductPrice.end_date is null";
				DataTable productList = new DiscountDAL().GetProductList(intPKID, cboDiscountType.Text, (long)Math.Round(Conversion.Val(txtDiscPer.Text)), text, "", ShopBasedId);
				if (productList.Rows.Count > 0)
				{
					int num = 0;
					int num2 = productList.Rows.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						productList.Rows[num]["SelectMe"] = true;
						productList.Rows[num]["Discount"] = Conversion.Val(txtDiscPer.Text);
						productList.Rows[num]["Discount Type"] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
						num++;
					}
				}
				productList.Columns[15].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
				if (productList.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ProditemID", productList.Columns[10], isPrimaryKey: true);
					productList.Constraints.Add(constraint);
				}
				grdProducts.DataSource = productList;
				grdProducts.RetrieveStructure();
				Application.DoEvents();
				ApplyProductGridSettings();
				Application.DoEvents();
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

	private void btnCloseProductList_Click(object sender, EventArgs e)
	{
		grpProducts.Visible = false;
	}

	private void UiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingProdInGrid"), this);
			Application.DoEvents();
			string whereClause = " tblDefProducts.Product_number ='" + UiCtrlProductCode.ProductCode + "'";
			if (grdProducts.RecordCount > 0)
			{
				AppendProductListToGrid(EnumProductSearch.SINGLEPRODUCT, whereClause);
			}
			else
			{
				GetProductList(EnumProductSearch.SINGLEPRODUCT, whereClause);
			}
			Application.DoEvents();
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnProductCancel_Click(object sender, EventArgs e)
	{
		grpProdCtrlContainer.Visible = false;
	}

	private void btnProductExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (grpProdCtrlContainer.Visible)
			{
				grpProdCtrlContainer.Visible = false;
				if ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) && 0 == 0)
				{
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingSelectedProd"), this);
					Application.DoEvents();
					if (grdProducts.RecordCount > 0)
					{
						AppendProductListToGrid(EnumProductSearch.MULTIPLEPRODUCT);
					}
					if (grdProducts.RecordCount == 0)
					{
						GetProductList(EnumProductSearch.MULTIPLEPRODUCT);
					}
					Application.DoEvents();
				}
			}
			else if (grpProducts.Visible)
			{
				grpProducts.Visible = false;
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

	private void grpProdCtrlContainer_VisibleChanged(object sender, EventArgs e)
	{
		try
		{
			if (grpProdCtrlContainer.Visible)
			{
				ctrlProductSelection.Visible = true;
				btnProductExecute.Visible = true;
				btnProductCancel.Visible = true;
			}
			else
			{
				ctrlProductSelection.Visible = false;
				btnProductExecute.Visible = false;
				btnProductCancel.Visible = false;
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

	private void btnCloseGrid_Click(object sender, EventArgs e)
	{
		grpProducts.Visible = false;
		if (btnSave.Enabled)
		{
			if (grdProducts.DataSource != null)
			{
				IsShopBasedPrice.Enabled = false;
			}
			else
			{
				IsShopBasedPrice.Enabled = true;
			}
		}
	}

	private void chkSelectAllProdinGrid_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProducts.DataSource;
			if (!chkSelectAllProdinGrid.Checked)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					row["SelectMe"] = false;
				}
			}
			else
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["SelectMe"] = true;
				}
			}
			grdProducts.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
				ModUtlGlobalFunctions.ShowProgressBar("Populating products", this);
				DataTable dataTable = physicalAuditSessionsDAL.LoadItemsFromFile_Fast_ForDiscount(OpenFileDialog1.FileName);
				DataTable dataTable2 = new DataTable();
				ModUtlGlobalFunctions.EndProgressBar();
				if (dataTable2.Columns.Count <= 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(string);
					if (!dataTable2.Columns.Contains("Line Item"))
					{
						dataColumn.ColumnName = "Line Item";
						dataTable2.Columns.Add(dataColumn);
					}
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(bool);
					if (!dataTable2.Columns.Contains("SelectMe"))
					{
						dataColumn2.ColumnName = "SelectMe";
						dataTable2.Columns.Add(dataColumn2);
					}
					DataColumn column = new DataColumn("Product ID", typeof(int));
					dataTable2.Columns.Add(column);
					DataColumn column2 = new DataColumn("Product Number", typeof(string));
					dataTable2.Columns.Add(column2);
					DataColumn column3 = new DataColumn("Product Name", typeof(string));
					dataTable2.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Discount", typeof(double));
					dataTable2.Columns.Add(column4);
					DataColumn column5 = new DataColumn("Discount Type", typeof(string));
					dataTable2.Columns.Add(column5);
					DataColumn column6 = new DataColumn("Select Product ItemID", typeof(int));
					dataTable2.Columns.Add(column6);
					DataColumn column7 = new DataColumn("size", typeof(string));
					dataTable2.Columns.Add(column7);
					DataColumn column8 = new DataColumn("Combination", typeof(string));
					dataTable2.Columns.Add(column8);
					DataColumn column9 = new DataColumn("Product Item Id", typeof(int));
					dataTable2.Columns.Add(column9);
					DataColumn column10 = new DataColumn("Action", typeof(string));
					dataTable2.Columns.Add(column10);
					DataColumn column11 = new DataColumn("Discount Product ID", typeof(int));
					dataTable2.Columns.Add(column11);
					DataColumn column12 = new DataColumn("DiscountCategory", typeof(string));
					dataTable2.Columns.Add(column12);
					DataColumn column13 = new DataColumn("RetailPrice", typeof(double));
					dataTable2.Columns.Add(column13);
					DataColumn column14 = new DataColumn("IsNegativePrice", typeof(int));
					dataTable2.Columns.Add(column14);
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingProdInGrid"), this);
				Application.DoEvents();
				DataTable dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				DataTable dataTable4 = null;
				if (IsShopBasedPrice.Checked)
				{
					dataTable4 = new DALReports().GetDataTable("select * from tblDefProductPriceShopBased where shop_id=" + ShopBasedId + "");
				}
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
					LineItemDAL lineItemDAL = new LineItemDAL();
					DataRow[] array = dataTable3.Select("[Product Item ID] = " + dataTable.Rows[num2]["Product_Item_Id"].ToString());
					if (array != null && array.Length > 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							if (dataRow == null)
							{
								continue;
							}
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2["Line Item"] = RuntimeHelpers.GetObjectValue(GetLineItemName(Conversions.ToInteger(dataRow["Line Item ID"].ToString()))[0]);
							dataRow2["SelectMe"] = true;
							dataRow2["Product ID"] = dataRow["Product ID"].ToString();
							dataRow2["Product Number"] = dataRow["Product Code"].ToString();
							dataRow2["Product Name"] = dataRow["Product Name"].ToString();
							dataRow2["Discount"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Quantity"]));
							dataRow2["Discount Type"] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
							dataRow2["Select Product ItemID"] = 0;
							dataRow2["size"] = dataRow["size"].ToString();
							dataRow2["Combination"] = dataRow["Combinition"].ToString();
							dataRow2["Product Item Id"] = dataRow["Product Item Id"].ToString();
							dataRow2["Action"] = "";
							dataRow2["Discount Product ID"] = 0;
							dataRow2["DiscountCategory"] = string.Empty;
							if (!IsShopBasedPrice.Checked)
							{
								dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(dataRow["Price"]);
							}
							else
							{
								DataRow[] array3 = dataTable4.Select("item_id = " + dataTable.Rows[num2]["Product_Item_Id"].ToString());
								if (array3.Length > 0)
								{
									dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(array3[0]["Price"]);
								}
								else
								{
									dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(dataRow["Price"]);
								}
							}
							dataTable2.Rows.Add(dataRow2);
							dataTable2.Columns["IsNegativePrice"].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
						}
					}
					num2++;
				}
				dataTable2 = RemoveDuplicateRows(dataTable2, "Product Number");
				grdProducts.DataSource = dataTable2;
				grdProducts.RetrieveStructure();
				ApplyProductGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				UiCtrlProductCode.txtProductCode.Text = "";
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void ChkAllShops_CheckedChanged(object sender, EventArgs e)
	{
		bool flag = (ChkAllShops.Checked ? true : false);
		DataTable dataTable = new DataTable();
		dataTable = (DataTable)grdShops.DataSource;
		dataTable.AcceptChanges();
		int count = dataTable.Rows.Count;
		checked
		{
			int num = count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					dataTable.Rows[num2][0] = flag;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void ApplyCustomerTypeGridSettings()
	{
		try
		{
			grdCustomerTypes.RootTable.Columns[2].FormatString = "";
			grdCustomerTypes.RootTable.Columns[1].Visible = false;
			grdCustomerTypes.RootTable.Columns[3].Width = 160;
			grdCustomerTypes.RootTable.Columns[2].Width = 120;
			grdCustomerTypes.RootTable.Columns[0].Width = 20;
			grdCustomerTypes.RootTable.Columns[0].Caption = "";
			grdCustomerTypes.AllowEdit = InheritableBoolean.True;
			grdCustomerTypes.RootTable.Columns[0].EditType = EditType.CheckBox;
			grdCustomerTypes.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdCustomerTypes.RootTable.Columns[3].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdCustomerTypes.Name, grdCustomerTypes);
			grdCustomerTypes.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void BuildListOfSelectedCustomerTypeID()
	{
		checked
		{
			try
			{
				if (rdAllCustomers.Checked)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdCustomerTypes.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				SelectedCustomerTypeID = "0";
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(dataTable.Rows[num2][0]))
						{
							SelectedCustomerTypeID = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(SelectedCustomerTypeID + ",", dataTable.Rows[num2][1]));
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
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private void PopulateCustomerTypesGrid()
	{
		try
		{
			DataTable customerType = new DiscountDAL().GetCustomerType();
			grdCustomerTypes.DataSource = customerType;
			grdCustomerTypes.RetrieveStructure();
			ApplyCustomerTypeGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool ISCustomerTypeSelected()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdCustomerTypes.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				int num = 0;
				int num2 = count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num3][0]))
					{
						num++;
						return true;
					}
					num3++;
				}
				if (num > 0)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private void btnCustomerTypes_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text, "", TextCompare: false) == 0)
		{
			grpCustomerTypes.Visible = true;
			return;
		}
		REPoulateCustomerTypeID(EnumOptionSelected.Selected.ToString());
		grpCustomerTypes.Visible = true;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		grpCustomerTypes.Visible = false;
	}

	private void rdAllCustomers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdAllCustomers.Checked)
			{
				btnCustomerTypes.Enabled = false;
				grpCustomerTypes.Visible = false;
			}
			else
			{
				btnCustomerTypes.Enabled = true;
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

	private void REPoulateCustomerTypeID(string ParamSelectedOption)
	{
		checked
		{
			try
			{
				mobjModel = new Discount();
				Discount discount = mobjModel;
				discount.DiscountID = intPKID;
				discount = null;
				DataTable customerType = new DiscountDAL().GetCustomerType();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
				{
					rdAllCustomers.Checked = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ParamSelectedOption, EnumOptionSelected.Selected.ToString(), TextCompare: false) == 0)
				{
					DataTable selectedCustomerType = new DiscountDAL().GetSelectedCustomerType(mobjModel);
					ArrayList arrayList = new ArrayList();
					int num = selectedCustomerType.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						arrayList.Add(selectedCustomerType.Rows[num2][0].ToString());
						num2++;
					}
					int num5 = customerType.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num6 = num2;
						int num4 = num5;
						if (num6 > num4)
						{
							break;
						}
						if (arrayList.Contains(customerType.Rows[num2]["id"].ToString()))
						{
							customerType.Rows[num2]["Checked"] = true;
						}
						else
						{
							customerType.Rows[num2]["Checked"] = false;
						}
						num2++;
					}
					rdSelectedCustomers.Checked = true;
					Button1.Enabled = true;
				}
				grdCustomerTypes.DataSource = customerType;
				grdCustomerTypes.RetrieveStructure();
				ApplyCustomerTypeGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void chkIsCampaignDisc_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (chkIsCampaignDisc.Checked)
				{
					grpMembership.Enabled = true;
					rdSelectedCustomers.Enabled = true;
					rdSelectedCustomers.Checked = true;
					if (!btnSave.Enabled)
					{
						return;
					}
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdCustomerTypes.DataSource;
					dataTable.AcceptChanges();
					int count = dataTable.Rows.Count;
					int num = count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							dataTable.Rows[num2][0] = true;
							num2++;
							continue;
						}
						break;
					}
				}
				else
				{
					grpMembership.Enabled = false;
					rdSelectedCustomers.Enabled = false;
					rdAllCustomers.Enabled = false;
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

	private void chkCustomerType_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				bool flag = (chkCustomerType.Checked ? true : false);
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdCustomerTypes.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						dataTable.Rows[num2][0] = flag;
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

	/// <summary>
	///  this sub routine is written against the CR # 4995 , this will used to validate the discount for duplicate products 
	///  this sub also uncheck/highlight the duplicate products in Product Grid
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void btnValidateDiscount_Click(object sender, EventArgs e)
	{
		try
		{
			bool flag = false;
			bool flag2 = false;
			string text = string.Empty;
			if (optAllProducts.Checked)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOnlyForSelectedProducts"));
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar(Text);
			try
			{
				FillModel();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
				return;
			}
			string commandText = "SELECT discount_id [Discount ID] , discount_name ,  discount_start_date [Disc Start Date], discount_end_date [Disc End Date], which_products [Which Product], which_shops [Which Shop] From tblDefDiscounts  WHERE ((Convert(Datetime,'" + Strings.Format(mobjModel.Discountstartdate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(datetime,'" + Strings.Format(mobjModel.DiscountEndDate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(Datetime,discount_start_date,106) BETWEEN convert(DateTime,'" + Strings.Format(mobjModel.Discountstartdate, "dd-MMM-yyyy") + "',106) AND  Convert(DateTime,'" + Strings.Format(mobjModel.DiscountEndDate, "dd-MMM-yyyy") + "',106)) OR (convert(DateTime,discount_end_date,106) BETWEEN Convert(DateTime,'" + Strings.Format(mobjModel.Discountstartdate, "dd-MMM-yyyy") + "',106) AND Convert(DateTime,'" + Strings.Format(mobjModel.DiscountEndDate, "dd-MMM-yyyy") + "',106)))   and charged_to = " + Conversions.ToString(1) + " and discount_id <> " + Conversions.ToString(mobjModel.DiscountID) + " Order by which_products";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				return;
			}
			while (sqlDataReader.Read())
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
					{
						foreach (DataRow row in mobjModel.DtProducts.Rows)
						{
							row["SelectMe"] = false;
						}
						grdProducts.DataSource = mobjModel.DtProducts;
						btnSelectedProducts.PerformClick();
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", sqlDataReader["discount_name"]), RuntimeHelpers.GetObjectValue(sqlDataReader["discount_name"]))));
					}
					else
					{
						if (!(new DiscountDAL().funShopFound(mobjModel, Conversions.ToLong(sqlDataReader["Discount ID"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)))
						{
							continue;
						}
						foreach (DataRow row2 in mobjModel.DtProducts.Rows)
						{
							row2["SelectMe"] = false;
						}
						grdProducts.DataSource = mobjModel.DtProducts;
						btnSelectedProducts.PerformClick();
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", sqlDataReader["discount_name"]), RuntimeHelpers.GetObjectValue(sqlDataReader["discount_name"]))));
					}
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: false) != 0)
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: false) == 0)
					{
						List<int> list = new DiscountDAL().ValidateDuplicateProducts(mobjModel, Conversions.ToLong(sqlDataReader["Discount ID"]));
						if (list.Count <= 0)
						{
							continue;
						}
						if (mobjModel.DtProducts.Constraints.Count <= 0)
						{
							UniqueConstraint constraint = new UniqueConstraint("ProductItemID", mobjModel.DtProducts.Columns["Product Item ID"], isPrimaryKey: true);
							mobjModel.DtProducts.Constraints.Add(constraint);
						}
						foreach (int item in list)
						{
							DataRow dataRow3 = mobjModel.DtProducts.Rows.Find(item);
							if (dataRow3 != null)
							{
								dataRow3["SelectMe"] = false;
							}
						}
						grdProducts.DataSource = mobjModel.DtProducts;
						grdProducts.RootTable.SortKeys.Add("SelectMe", Janus.Windows.GridEX.SortOrder.Ascending);
						btnSelectedProducts.PerformClick();
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", sqlDataReader["discount_name"]), RuntimeHelpers.GetObjectValue(sqlDataReader["discount_name"]))));
					}
					else
					{
						if (!(new DiscountDAL().funShopFound(mobjModel, Conversions.ToLong(sqlDataReader["Discount ID"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: false) == 0)))
						{
							continue;
						}
						List<int> list2 = new DiscountDAL().ValidateDuplicateProducts(mobjModel, Conversions.ToLong(sqlDataReader["Discount ID"]));
						if (list2.Count <= 0)
						{
							continue;
						}
						if (mobjModel.DtProducts.Constraints.Count <= 0)
						{
							UniqueConstraint constraint2 = new UniqueConstraint("ProductItemID", mobjModel.DtProducts.Columns["Product Item ID"], isPrimaryKey: true);
							mobjModel.DtProducts.Constraints.Add(constraint2);
						}
						foreach (int item2 in list2)
						{
							DataRow dataRow4 = mobjModel.DtProducts.Rows.Find(item2);
							if (dataRow4 != null)
							{
								dataRow4["SelectMe"] = false;
							}
						}
						grdProducts.DataSource = mobjModel.DtProducts;
						grdProducts.RootTable.SortKeys.Add("SelectMe", Janus.Windows.GridEX.SortOrder.Ascending);
						btnSelectedProducts.PerformClick();
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", sqlDataReader["discount_name"]), RuntimeHelpers.GetObjectValue(sqlDataReader["discount_name"]))));
					}
				}
			}
			if (text.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDiscountOverlapping") + " " + text);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
			btnValidateDiscount.Visible = false;
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnShowBuyXGetYFree_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmDiscountPopup frmDiscountPopup2 = new frmDiscountPopup();
				if ((intPKID > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboDiscountType.Text, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), TextCompare: false) == 0) ? true : false)
				{
					frmDiscountPopup2.intPKDiscountId = intPKID;
					frmDiscountPopup2.txtQtyOfX.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), 0, grdAllRecords.GetValue(20).ToString()));
					frmDiscountPopup2.txtIntDiscPerOnY.Text = grdAllRecords.GetValue(10).ToString();
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				frmDiscountPopup2.ShowDialog();
				DtProductsX = (DataTable)frmDiscountPopup2.grdProductsX.DataSource;
				DtProductsY = (DataTable)frmDiscountPopup2.grdProductsY.DataSource;
				blnXYProductsRefereshed = true;
				XAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionX.WhereString;
				XBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex == 0, 0, frmDiscountPopup2.ctrlProductSelectionX.tbProductAttributes.SelectedIndex));
				XAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionX.WhereString;
				XAdvanceComments = frmDiscountPopup2.ctrlProductSelectionX.txtComments.Text;
				XLineItemIDs = frmDiscountPopup2.ctrlProductSelectionX.lstLineItems.SelectedIDs;
				XCategoryIDs = frmDiscountPopup2.ctrlProductSelectionX.lstCategory.SelectedIDs;
				XGroupIDs = frmDiscountPopup2.ctrlProductSelectionX.lstProductGroup.SelectedIDs;
				XProductBaseAttribute1 = frmDiscountPopup2.ctrlProductSelectionX.lstProductVar4.SelectedIDs;
				XProductBaseAttribute2 = frmDiscountPopup2.ctrlProductSelectionX.lstProductVar1.SelectedIDs;
				XFromProductCode = frmDiscountPopup2.ctrlProductSelectionX.txtProductFrom.txtProductCode.Text;
				XToProductCode = frmDiscountPopup2.ctrlProductSelectionX.txtProductTo.txtProductCode.Text;
				YBasicAdvanceQueryTypeFlag = Conversions.ToByte(Interaction.IIf(frmDiscountPopup2.ctrlProductSelectionY.tbProductAttributes.SelectedIndex == 0, 0, frmDiscountPopup2.ctrlProductSelectionY.tbProductAttributes.SelectedIndex));
				YAdvanceQuery = frmDiscountPopup2.ctrlProductSelectionY.WhereString;
				YAdvanceComments = frmDiscountPopup2.ctrlProductSelectionY.txtComments.Text;
				YLineItemIDs = frmDiscountPopup2.ctrlProductSelectionY.lstLineItems.SelectedIDs;
				YCategoryIDs = frmDiscountPopup2.ctrlProductSelectionY.lstCategory.SelectedIDs;
				YGroupIDs = frmDiscountPopup2.ctrlProductSelectionY.lstProductGroup.SelectedIDs;
				YProductBaseAttribute1 = frmDiscountPopup2.ctrlProductSelectionY.lstProductVar4.SelectedIDs;
				YProductBaseAttribute2 = frmDiscountPopup2.ctrlProductSelectionY.lstProductVar1.SelectedIDs;
				YFromProductCode = frmDiscountPopup2.ctrlProductSelectionY.txtProductFrom.txtProductCode.Text;
				YToProductCode = frmDiscountPopup2.ctrlProductSelectionY.txtProductTo.txtProductCode.Text;
				XHashTable = new Hashtable();
				YHashTable = new Hashtable();
				XHashTable = frmDiscountPopup2.ManageTemplate(frmDiscountPopup2, XHashTable);
				YHashTable = frmDiscountPopup2.ManageTemplate(frmDiscountPopup2, YHashTable);
				intQuantityOfX = (int)Math.Round(Conversion.Val(frmDiscountPopup2.txtQtyOfX.Text));
				intDiscountPerOnY = (int)Math.Round(Conversion.Val(frmDiscountPopup2.txtIntDiscPerOnY.Text));
				DtProductsX = (DataTable)frmDiscountPopup2.grdProductsX.DataSource;
				DtProductsY = (DataTable)frmDiscountPopup2.grdProductsY.DataSource;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmDiscounts_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private DataTable LoadItemsFromFile(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				UniqueConstraint constraint = new UniqueConstraint("Product Code", dataTable.Columns["Product Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Item_Id");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num3], "", TextCompare: false) != 0)
					{
						string[] array3 = array2[num3].Split(',');
						if (array3[0].Contains("-"))
						{
							array = array3[0].Split('-');
						}
						else
						{
							try
							{
								Array.Resize(ref array, 3);
								array[0] = array3[0];
								array[1] = "999";
								array[2] = "999";
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
								ProjectData.ClearProjectError();
								goto IL_0499;
							}
						}
						DataRow dataRow = dataTable2.NewRow();
						if (array3[0].Contains("="))
						{
							array3[0] = array3[0].Remove(array3[0].IndexOf("="));
						}
						DataRow dataRow2 = dataTable.Rows.Find(array3[0]);
						if (dataRow2 == null)
						{
							DataRow[] array4;
							try
							{
								array4 = dataTable.Select("[Customer SKU Code]='" + array3[0] + "'");
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
								ProjectData.ClearProjectError();
								goto IL_0499;
							}
							if (array4.Length == 0)
							{
								array4 = dataTable.Select("[Customer SKU Code 2]='" + array3[0] + "'");
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 3]='" + array3[0] + "'");
								}
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 4]='" + array3[0] + "'");
								}
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 5]='" + array3[0] + "'");
								}
							}
							if (array4.Length != 0)
							{
								dataRow2 = array4[0];
							}
						}
						if (dataRow2 != null)
						{
							dataRow["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Item ID"]);
							dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Code"]);
							dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Name"]);
							if (array3.Length > 1)
							{
								try
								{
									if (string.IsNullOrEmpty(array3[1]))
									{
										dataRow["Quantity"] = Conversion.Val(txtDiscPer.Text);
									}
									else
									{
										dataRow["Quantity"] = Conversion.Val(array3[1]);
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									dataRow["Quantity"] = 0;
									ProjectData.ClearProjectError();
								}
							}
							else
							{
								dataRow["Quantity"] = Conversion.Val(txtDiscPer.Text);
							}
							dataTable2.Rows.Add(dataRow);
							num = num3;
						}
						else
						{
							strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
						}
					}
					goto IL_0499;
					IL_0499:
					num3++;
				}
				Application.DoEvents();
				Application.DoEvents();
				return dataTable2;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
			}
		}
	}

	private void UiCtrlProductCode_GeSKUBasedProduct(int ProductItemId)
	{
		try
		{
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingProdInGrid"), this);
			Application.DoEvents();
			string whereClause = " tblProductItem.Product_Item_ID ='" + Conversions.ToString(ProductItemId) + "'";
			if (grdProducts.RecordCount > 0)
			{
				AppendProductListToGrid(EnumProductSearch.SINGLEPRODUCT, whereClause);
			}
			else
			{
				GetProductList(EnumProductSearch.SINGLEPRODUCT, whereClause);
			}
			Application.DoEvents();
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnSKULoader_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
				DataTable dataTable = physicalAuditSessionsDAL.LoadItemsFromFile_Fast(OpenFileDialog1.FileName);
				DataTable dataTable2 = new DataTable();
				if (dataTable2.Columns.Count <= 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(string);
					if (!dataTable2.Columns.Contains("Line Item"))
					{
						dataColumn.ColumnName = "Line Item";
						dataTable2.Columns.Add(dataColumn);
					}
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(bool);
					if (!dataTable2.Columns.Contains("SelectMe"))
					{
						dataColumn2.ColumnName = "SelectMe";
						dataTable2.Columns.Add(dataColumn2);
					}
					DataColumn column = new DataColumn("Product ID", typeof(int));
					dataTable2.Columns.Add(column);
					DataColumn column2 = new DataColumn("Product Number", typeof(string));
					dataTable2.Columns.Add(column2);
					DataColumn column3 = new DataColumn("Product Name", typeof(string));
					dataTable2.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Discount", typeof(double));
					dataTable2.Columns.Add(column4);
					DataColumn column5 = new DataColumn("Discount Type", typeof(string));
					dataTable2.Columns.Add(column5);
					DataColumn column6 = new DataColumn("Select Product ItemID", typeof(int));
					dataTable2.Columns.Add(column6);
					DataColumn column7 = new DataColumn("size", typeof(string));
					dataTable2.Columns.Add(column7);
					DataColumn column8 = new DataColumn("Combination", typeof(string));
					dataTable2.Columns.Add(column8);
					DataColumn column9 = new DataColumn("Product Item Id", typeof(int));
					dataTable2.Columns.Add(column9);
					DataColumn column10 = new DataColumn("Action", typeof(string));
					dataTable2.Columns.Add(column10);
					DataColumn column11 = new DataColumn("Discount Product ID", typeof(int));
					dataTable2.Columns.Add(column11);
					DataColumn column12 = new DataColumn("DiscountCategory", typeof(string));
					dataTable2.Columns.Add(column12);
					DataColumn column13 = new DataColumn("RetailPrice", typeof(double));
					dataTable2.Columns.Add(column13);
					DataColumn column14 = new DataColumn("IsNegativePrice", typeof(int));
					dataTable2.Columns.Add(column14);
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingProdInGrid"), this);
				Application.DoEvents();
				DataTable dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				DataTable dataTable4 = null;
				if (IsShopBasedPrice.Checked)
				{
					dataTable4 = new DALReports().GetDataTable("select * from tblDefProductPriceShopBased where shop_id=" + ShopBasedId + "");
				}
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
					LineItemDAL lineItemDAL = new LineItemDAL();
					DataRow[] array = dataTable3.Select("[Product Item ID] = " + dataTable.Rows[num2]["Product_Item_Id"].ToString());
					if (array != null && array.Length > 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							if (dataRow == null)
							{
								continue;
							}
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2["Line Item"] = RuntimeHelpers.GetObjectValue(GetLineItemName(Conversions.ToInteger(dataRow["Line Item ID"].ToString()))[0]);
							dataRow2["SelectMe"] = true;
							dataRow2["Product ID"] = dataRow["Product ID"].ToString();
							dataRow2["Product Number"] = dataRow["Product Code"].ToString();
							dataRow2["Product Name"] = dataRow["Product Name"].ToString();
							dataRow2["Discount"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Quantity"]));
							dataRow2["Discount Type"] = RuntimeHelpers.GetObjectValue(cboDiscountType.SelectedValue);
							dataRow2["Select Product ItemID"] = 0;
							dataRow2["size"] = dataRow["size"].ToString();
							dataRow2["Combination"] = dataRow["Combinition"].ToString();
							dataRow2["Product Item Id"] = dataRow["Product Item Id"].ToString();
							dataRow2["Action"] = "";
							dataRow2["Discount Product ID"] = 0;
							dataRow2["DiscountCategory"] = string.Empty;
							if (!IsShopBasedPrice.Checked)
							{
								dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(dataRow["Price"]);
							}
							else
							{
								DataRow[] array3 = dataTable4.Select("item_id = " + dataTable.Rows[num2]["Product_Item_Id"].ToString());
								if (array3.Length > 0)
								{
									dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(array3[0]["Price"]);
								}
								else
								{
									dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(dataRow["Price"]);
								}
							}
							dataTable2.Rows.Add(dataRow2);
							dataTable2.Columns["IsNegativePrice"].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
						}
					}
					num2++;
				}
				dataTable2 = RemoveDuplicateRows(dataTable2, "Product Number");
				grdProducts.DataSource = dataTable2;
				grdProducts.RetrieveStructure();
				ApplyProductGridSettings();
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
	}

	private DataRow GetLineItemName(int Id)
	{
		DataRow result = default(DataRow);
		try
		{
			string strSql = "Select field_name as [Line Item Name] from tblDefLineItems where line_item_id = " + Conversions.ToString(Id);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				result = dataRow;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void RemoveDuplicateRows(ref DataTable rDataTable)
	{
		List<string> list = new List<string>();
		foreach (DataColumn column in rDataTable.Columns)
		{
			list.Add(column.ColumnName);
		}
		DataTable dataTable = rDataTable.DefaultView.ToTable(distinct: true, list.ToArray());
		rDataTable = rDataTable.Clone();
		foreach (DataRow row in dataTable.Rows)
		{
			rDataTable.ImportRow(row);
		}
	}

	public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
	{
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row2 in dTable.Rows)
		{
			if (hashtable.Contains(RuntimeHelpers.GetObjectValue(row2[colName])))
			{
				arrayList.Add(row2);
			}
			else
			{
				hashtable.Add(RuntimeHelpers.GetObjectValue(row2[colName]), string.Empty);
			}
		}
		foreach (DataRow item in arrayList)
		{
			dTable.Rows.Remove(item);
		}
		return dTable;
	}

	public void ValidateQtyRange(DataTable dt)
	{
		checked
		{
			try
			{
				DataTable dataTable = dt.DefaultView.ToTable(true, "ProductCode");
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = dt.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", row["ProductCode"]), "'")));
					int num = 0;
					int index = 0;
					int num2 = array.Length - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						DataRow dataRow2 = (DataRow)array.GetValue(num3);
						if (num3 == 0)
						{
							DataRow[] array2 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", row["ProductCode"]), "' and FromQty= "), dataRow2["FromQty"]), " and ToQty="), dataRow2["ToQty"]), " ")));
							array2[0]["IsInValid"] = false;
							num = Conversions.ToInteger(dataRow2["ToQty"]);
						}
						else
						{
							int num6 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["FromQty"], num));
							if (num6 == 1)
							{
								DataRow[] array3 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", row["ProductCode"]), "' and FromQty= "), dataRow2["FromQty"]), " and ToQty="), dataRow2["ToQty"]), " ")));
								array3[0]["IsInValid"] = false;
								num = Conversions.ToInteger(dataRow2["ToQty"]);
								index = num3;
							}
							else if (num6 <= 0)
							{
								DataRow[] array4 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", row["ProductCode"]), "' and FromQty= "), dataRow2["FromQty"]), " and ToQty="), dataRow2["ToQty"]), " ")));
								DataRow[] array5 = array4;
								foreach (DataRow dataRow3 in array5)
								{
									dataRow3["IsInValid"] = true;
								}
								DataRow dataRow4 = (DataRow)array.GetValue(index);
								DataRow[] array6 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", dataRow4["ProductCode"]), "' and FromQty= "), dataRow4["FromQty"]), " and ToQty="), dataRow4["ToQty"]), " ")));
								DataRow[] array7 = array6;
								foreach (DataRow dataRow5 in array7)
								{
									dataRow5["IsInValid"] = true;
								}
								num = Conversions.ToInteger(dataRow2["ToQty"]);
								index = num3;
							}
							else if (num6 > 1)
							{
								DataRow[] array8 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", row["ProductCode"]), "' and FromQty= "), dataRow2["FromQty"]), " and ToQty="), dataRow2["ToQty"]), " ")));
								DataRow[] array9 = array8;
								foreach (DataRow dataRow6 in array9)
								{
									dataRow6["IsInValid"] = true;
								}
								DataRow dataRow7 = (DataRow)array.GetValue(index);
								DataRow[] array10 = _DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode= '", dataRow7["ProductCode"]), "' and FromQty= "), dataRow7["FromQty"]), " and ToQty="), dataRow7["ToQty"]), " ")));
								DataRow[] array11 = array10;
								foreach (DataRow dataRow8 in array11)
								{
									dataRow8["IsInValid"] = true;
								}
								num = Conversions.ToInteger(dataRow2["ToQty"]);
								index = num3;
							}
						}
						num3++;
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

	private void btnCustomerType_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnDefProducts_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSR_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmSaleAndReturn);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void CreateGridInvoiceDiscount()
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn();
			dataColumn.ColumnName = "XAmount";
			dataColumn.Caption = "X Amount";
			dataColumn.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.ColumnName = "XDisc";
			dataColumn2.Caption = "X Disc %";
			dataColumn2.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.ColumnName = "YAmount";
			dataColumn3.Caption = "Y Amount";
			dataColumn3.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.ColumnName = "YDisc";
			dataColumn4.Caption = "Y Disc %";
			dataColumn4.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.ColumnName = "ZAmount";
			dataColumn5.Caption = "Z Amount";
			dataColumn5.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.ColumnName = "ZDisc";
			dataColumn6.Caption = "Z Disc %";
			dataColumn6.DataType = typeof(string);
			dataTable.Columns.Add(dataColumn6);
			DataRow dataRow = dataTable.NewRow();
			if (QtyDiscountConfig == null)
			{
				QtyDiscountConfig = "";
			}
			if (QtyDiscountConfig.Length > 0)
			{
				string[] array = QtyDiscountConfig.Split(',');
				dataRow["XAmount"] = array[0].Split('-')[0];
				dataRow["XDisc"] = array[0].Split('-')[1];
				if (array.Length > 1)
				{
					dataRow["YAmount"] = array[1].Split('-')[0];
					dataRow["YDisc"] = array[1].Split('-')[1];
				}
				else
				{
					dataRow["YAmount"] = 0;
					dataRow["YDisc"] = 0;
				}
				if (array.Length > 2)
				{
					dataRow["ZAmount"] = array[2].Split('-')[0];
					dataRow["ZDisc"] = array[2].Split('-')[1];
				}
				else
				{
					dataRow["ZAmount"] = 0;
					dataRow["ZDisc"] = 0;
				}
			}
			else
			{
				dataRow["XAmount"] = 0;
				dataRow["XDisc"] = 0;
				dataRow["YAmount"] = 0;
				dataRow["YDisc"] = 0;
				dataRow["ZAmount"] = 0;
				dataRow["ZDisc"] = 0;
			}
			dataTable.Rows.Add(dataRow);
			grdInvoiceDiscount.DataSource = dataTable;
			grdInvoiceDiscount.RetrieveStructure();
			grdInvoiceDiscount.RootTable.Columns[0].Width = 100;
			grdInvoiceDiscount.RootTable.Columns[1].Width = 60;
			grdInvoiceDiscount.RootTable.Columns[2].Width = 100;
			grdInvoiceDiscount.RootTable.Columns[3].Width = 60;
			grdInvoiceDiscount.RootTable.Columns[4].Width = 100;
			grdInvoiceDiscount.RootTable.Columns[5].Width = 60;
			grdInvoiceDiscount.RootTable.TotalRow = InheritableBoolean.False;
			grdInvoiceDiscount.RecordNavigator = false;
			foreach (GridEXColumn column in grdInvoiceDiscount.RootTable.Columns)
			{
				column.EditType = EditType.TextBox;
				column.FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				column.TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				column.TextAlignment = TextAlignment.Far;
				if (column.Index < 2)
				{
					column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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

	private void grdInvoiceDiscount_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			foreach (GridEXColumn column in grdInvoiceDiscount.RootTable.Columns)
			{
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(grdInvoiceDiscount.GetValue(column.Index))))
				{
					if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdInvoiceDiscount.GetValue(column.Index))) < 0.0)
					{
						grdInvoiceDiscount.SetValue(column.Index, 0);
					}
				}
				else
				{
					grdInvoiceDiscount.SetValue(column.Index, 0);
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

	private bool ISMultiShopSelected()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdShops.DataSource;
				dataTable.AcceptChanges();
				int count = dataTable.Rows.Count;
				int num = 0;
				int num2 = count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num3][0]))
					{
						num++;
						if (num > 2)
						{
							break;
						}
					}
					num3++;
				}
				if ((num < 2) & (num != 0))
				{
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
			finally
			{
				DataTable dataTable = null;
			}
		}
	}

	private void IsShopBasedPrice_Click(object sender, EventArgs e)
	{
		if (ISMultiShopSelected())
		{
			IsShopBasedPrice.AutoCheck = false;
			IsShopBasedPrice.Checked = false;
			IsShopBasedPrice.AutoCheck = true;
			ModUtlGlobalFunctions.ShowInformationMessage("Only one store can be selected in case of 'shop based' prices");
		}
	}
}
