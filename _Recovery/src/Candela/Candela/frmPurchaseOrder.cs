using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPurchaseOrder : Form, IGeneral
{
	private enum EnumAllGridPO
	{
		Shop,
		PoId,
		PODate,
		PONumber,
		RefNo,
		SupplierId,
		SupplierName,
		DeliveryDate,
		OrderQty,
		OrderValue,
		InvLevel,
		PoStatus,
		Address,
		ChangePOStatus,
		UserType,
		ApprovalStatus,
		ValidityDate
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
		Sampling,
		Scheme,
		FOC,
		TotalQty,
		CostPrice,
		UnitQty,
		Comments,
		Manufacturer,
		PurchaseFactor,
		SupplierCode,
		SupplierID,
		ST_Amt,
		Total_ST_Amt,
		Tax_At_Retail_Price,
		Delete
	}

	private enum EnumReportToPrint
	{
		POReport,
		PONewReport,
		POReportNewly,
		POReport3Inch,
		PONewReportWitoutCost,
		POReportWithAttr,
		PODiscountReport
	}

	public enum EnumDDLTemplateName
	{
		ID,
		TemplateName,
		Columns,
		Rows,
		LabelWidth,
		LabelHeight,
		LabelTopGap,
		LabelLeftGap,
		VerticalGap,
		HorizontalGap,
		BarWidth,
		BarHeight,
		SheetTopMargin,
		SheetLeftMargin,
		Scale,
		PrinterType
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("TabPurchaseOrder")]
	private TabControl _TabPurchaseOrder;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("dtpDeliveryDate")]
	private DateTimePicker _dtpDeliveryDate;

	[AccessedThroughProperty("dtpIssueDate")]
	private DateTimePicker _dtpIssueDate;

	[AccessedThroughProperty("lblDeliveryDate")]
	private Label _lblDeliveryDate;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("rdoMax")]
	private RadioButton _rdoMax;

	[AccessedThroughProperty("rdoOptimal")]
	private RadioButton _rdoOptimal;

	[AccessedThroughProperty("rdoMin")]
	private RadioButton _rdoMin;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("lblPONo")]
	private Label _lblPONo;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("ChkProductPicture")]
	private CheckBox _ChkProductPicture;

	[AccessedThroughProperty("chkProductPrice")]
	private CheckBox _chkProductPrice;

	[AccessedThroughProperty("txtPONo")]
	private TextBox _txtPONo;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkPOStatus")]
	private CheckBox _chkPOStatus;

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

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("gboxLevel")]
	private GroupBox _gboxLevel;

	[AccessedThroughProperty("btnAddProduct")]
	private Button _btnAddProduct;

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

	[AccessedThroughProperty("rdo_Sale")]
	private RadioButton _rdo_Sale;

	[AccessedThroughProperty("rdo_None")]
	private RadioButton _rdo_None;

	[AccessedThroughProperty("btn_GenerateOrder")]
	private Button _btn_GenerateOrder;

	[AccessedThroughProperty("btn_LoadProducts")]
	private Button _btn_LoadProducts;

	[AccessedThroughProperty("chk_Munfacturer")]
	private CheckBox _chk_Munfacturer;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpLastDate")]
	private DateTimePicker _dtpLastDate;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("ChkProductRate")]
	private CheckBox _ChkProductRate;

	[AccessedThroughProperty("grpHolding")]
	private GroupBox _grpHolding;

	[AccessedThroughProperty("btnHIRetrieve")]
	private Button _btnHIRetrieve;

	[AccessedThroughProperty("btnHold")]
	private Button _btnHold;

	[AccessedThroughProperty("timerForHolding")]
	private Timer _timerForHolding;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnPrintPO")]
	private ToolStripMenuItem _btnPrintPO;

	[AccessedThroughProperty("btnPrintPONew")]
	private ToolStripMenuItem _btnPrintPONew;

	[AccessedThroughProperty("rptPONew")]
	private ToolStripMenuItem _rptPONew;

	[AccessedThroughProperty("POReport3Inch")]
	private ToolStripMenuItem _POReport3Inch;

	[AccessedThroughProperty("rdo_Specialorder")]
	private RadioButton _rdo_Specialorder;

	[AccessedThroughProperty("lblhidden")]
	private Label _lblhidden;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("btnPrintPOWithOutCost")]
	private ToolStripMenuItem _btnPrintPOWithOutCost;

	[AccessedThroughProperty("UiCtrlSessions")]
	private uiCtrlSessions _UiCtrlSessions;

	[AccessedThroughProperty("btnAllShopInv")]
	private Button _btnAllShopInv;

	[AccessedThroughProperty("pnlShopSelection")]
	private Panel _pnlShopSelection;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnPnlClose")]
	private Button _btnPnlClose;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("lstShopExclude")]
	private uiListControl _lstShopExclude;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("chkRounding")]
	private CheckBox _chkRounding;

	[AccessedThroughProperty("cboPO")]
	private MultiColumnCombo _cboPO;

	[AccessedThroughProperty("lblPO")]
	private Label _lblPO;

	[AccessedThroughProperty("chkFOC")]
	private CheckBox _chkFOC;

	[AccessedThroughProperty("btnLoadTempPOS")]
	private Button _btnLoadTempPOS;

	[AccessedThroughProperty("btnPrintPOWithAttribute")]
	private ToolStripMenuItem _btnPrintPOWithAttribute;

	[AccessedThroughProperty("chkShowTaxDetails")]
	private CheckBox _chkShowTaxDetails;

	[AccessedThroughProperty("btn_Supp_Wise_Load_Products")]
	private Button _btn_Supp_Wise_Load_Products;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("btnPrintPODiscount")]
	private ToolStripMenuItem _btnPrintPODiscount;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnGRN")]
	private ToolStripMenuItem _btnGRN;

	[AccessedThroughProperty("btnPOMatarix")]
	private ToolStripMenuItem _btnPOMatarix;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnSysConfig")]
	private ToolStripMenuItem _btnSysConfig;

	[AccessedThroughProperty("btnUser")]
	private ToolStripMenuItem _btnUser;

	[AccessedThroughProperty("btnGroupRights")]
	private ToolStripMenuItem _btnGroupRights;

	[AccessedThroughProperty("rdo_AvgSalesBase")]
	private RadioButton _rdo_AvgSalesBase;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("BothRdo")]
	private RadioButton _BothRdo;

	[AccessedThroughProperty("OpenRdo")]
	private RadioButton _OpenRdo;

	[AccessedThroughProperty("ClosedRdo")]
	private RadioButton _ClosedRdo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("rdoCustomTemp")]
	private RadioButton _rdoCustomTemp;

	[AccessedThroughProperty("rdoStandard")]
	private RadioButton _rdoStandard;

	[AccessedThroughProperty("chkPrintPreview")]
	private CheckBox _chkPrintPreview;

	[AccessedThroughProperty("ddlbarcodes")]
	private ComboBox _ddlbarcodes;

	[AccessedThroughProperty("btnGenerateBarcode")]
	private Button _btnGenerateBarcode;

	[AccessedThroughProperty("PrintDocumentCustomTemp")]
	private PrintDocument _PrintDocumentCustomTemp;

	[AccessedThroughProperty("PrintPreviewDialogCustomTemp")]
	private PrintPreviewDialog _PrintPreviewDialogCustomTemp;

	[AccessedThroughProperty("chkItemCode")]
	private CheckBox _chkItemCode;

	[AccessedThroughProperty("chkCurrentStock")]
	private CheckBox _chkCurrentStock;

	private NameValueCollection mobjControlList;

	private PurchaseOrder mobjModel;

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

	private string CurrentFile;

	private string FilePath;

	private int time;

	private bool temp;

	private string TempFileMaster;

	private string TempFileDetail;

	private SMSConfigurationDAL objdall;

	private bool BlockedProductsforPO;

	private string isPOSession;

	private bool blnAllShopInv;

	private double dblTotalDiscount;

	private double dblTotalStAmount;

	private DataTable dtTempPO;

	private string POIDs;

	private bool limitReached;

	private bool isByPassPOBudgetLimit;

	private bool isLimitConfigured;

	private int Percentage_alert;

	private decimal TotalLimit;

	private decimal CurrentConsumedPO;

	private bool StrContainsZeroQty;

	private DataTable dtTemplates;

	private frmSelectShopDialogBox objDialogBOx;

	private BarcodePrinting BP;

	private BarcodeTemplateDesigner mNDBCtemplate;

	private List<int> lstQty;

	private string strProductItemIds;

	private DataTable dtProducts;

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
			if (_TabPurchaseOrder != null)
			{
				_TabPurchaseOrder.MouseDown -= value2;
				_TabPurchaseOrder.Click -= value3;
			}
			_TabPurchaseOrder = value;
			if (_TabPurchaseOrder != null)
			{
				_TabPurchaseOrder.MouseDown += value2;
				_TabPurchaseOrder.Click += value3;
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
			_TabPgPurchaseOrder = value;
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

	internal virtual Label lblAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAddress = value;
		}
	}

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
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
			EventHandler value2 = dtpIssueDate_LostFocus;
			if (_dtpIssueDate != null)
			{
				_dtpIssueDate.LostFocus -= value2;
			}
			_dtpIssueDate = value;
			if (_dtpIssueDate != null)
			{
				_dtpIssueDate.LostFocus += value2;
			}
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

	internal virtual CheckBox ChkProductPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkProductPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkProductPicture = value;
		}
	}

	internal virtual CheckBox chkProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductPrice = value;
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

	internal virtual CheckBox chkPOStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPOStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPOStatus = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			KeyPressEventHandler value3 = grdAllRecords_KeyPress;
			EventHandler value4 = grdAllRecords_DoubleClick;
			KeyEventHandler value5 = grdAllRecords_KeyDown;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.KeyPress -= value3;
				_grdAllRecords.DoubleClick -= value4;
				_grdAllRecords.KeyDown -= value5;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.KeyPress += value3;
				_grdAllRecords.DoubleClick += value4;
				_grdAllRecords.KeyDown += value5;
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
			UpdatingCellEventHandler value2 = grdDtlRecords_UpdatingCell;
			ColumnActionEventHandler value3 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdDtlRecords_CellUpdated;
			RowActionEventHandler value5 = grdDtlRecords_RowDoubleClick;
			EventHandler value6 = grdDtlRecords_RowCountChanged;
			EventHandler value7 = grdDtlRecords_SelectionChanged;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell -= value2;
				_grdDtlRecords.ColumnButtonClick -= value3;
				_grdDtlRecords.CellUpdated -= value4;
				_grdDtlRecords.RowDoubleClick -= value5;
				_grdDtlRecords.RowCountChanged -= value6;
				_grdDtlRecords.SelectionChanged -= value7;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell += value2;
				_grdDtlRecords.ColumnButtonClick += value3;
				_grdDtlRecords.CellUpdated += value4;
				_grdDtlRecords.RowDoubleClick += value5;
				_grdDtlRecords.RowCountChanged += value6;
				_grdDtlRecords.SelectionChanged += value7;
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

	internal virtual uiCtrlScreenLock UiCtrlScreenLock1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlScreenLock1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlScreenLock.OnLogin obj = UiCtrlScreenLock1_GetLogIn;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn -= obj;
			}
			_UiCtrlScreenLock1 = value;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn += obj;
			}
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

	internal virtual CheckBox ChkProductRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkProductRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkProductRate_CheckedChanged;
			if (_ChkProductRate != null)
			{
				_ChkProductRate.CheckedChanged -= value2;
			}
			_ChkProductRate = value;
			if (_ChkProductRate != null)
			{
				_ChkProductRate.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpHolding_Enter;
			if (_grpHolding != null)
			{
				_grpHolding.Enter -= value2;
			}
			_grpHolding = value;
			if (_grpHolding != null)
			{
				_grpHolding.Enter += value2;
			}
		}
	}

	internal virtual Button btnHIRetrieve
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHIRetrieve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHIRetrieve_Click;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click -= value2;
			}
			_btnHIRetrieve = value;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click += value2;
			}
		}
	}

	internal virtual Button btnHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHold_Click;
			if (_btnHold != null)
			{
				_btnHold.Click -= value2;
			}
			_btnHold = value;
			if (_btnHold != null)
			{
				_btnHold.Click += value2;
			}
		}
	}

	internal virtual Timer timerForHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _timerForHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = timerForHolding_Tick;
			EventHandler value3 = timerForHolding_Disposed;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick -= value2;
				_timerForHolding.Disposed -= value3;
			}
			_timerForHolding = value;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick += value2;
				_timerForHolding.Disposed += value3;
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
			EventHandler value2 = btnReports_Click;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_btnPrintPO != null)
			{
				_btnPrintPO.Click -= value2;
			}
			_btnPrintPO = value;
			if (_btnPrintPO != null)
			{
				_btnPrintPO.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintPONew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPONew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_btnPrintPONew != null)
			{
				_btnPrintPONew.Click -= value2;
			}
			_btnPrintPONew = value;
			if (_btnPrintPONew != null)
			{
				_btnPrintPONew.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rptPONew
	{
		[DebuggerNonUserCode]
		get
		{
			return _rptPONew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_rptPONew != null)
			{
				_rptPONew.Click -= value2;
			}
			_rptPONew = value;
			if (_rptPONew != null)
			{
				_rptPONew.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem POReport3Inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _POReport3Inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_POReport3Inch != null)
			{
				_POReport3Inch.Click -= value2;
			}
			_POReport3Inch = value;
			if (_POReport3Inch != null)
			{
				_POReport3Inch.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdo_Specialorder
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdo_Specialorder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdo_Specialorder_CheckedChanged;
			if (_rdo_Specialorder != null)
			{
				_rdo_Specialorder.CheckedChanged -= value2;
			}
			_rdo_Specialorder = value;
			if (_rdo_Specialorder != null)
			{
				_rdo_Specialorder.CheckedChanged += value2;
			}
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

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnPrintPOWithOutCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPOWithOutCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_btnPrintPOWithOutCost != null)
			{
				_btnPrintPOWithOutCost.Click -= value2;
			}
			_btnPrintPOWithOutCost = value;
			if (_btnPrintPOWithOutCost != null)
			{
				_btnPrintPOWithOutCost.Click += value2;
			}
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
			EventHandler value2 = lstShopInfo_ParentChanged;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
				_lstShopInfo.ParentChanged -= value2;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
				_lstShopInfo.ParentChanged += value2;
			}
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
			EventHandler value2 = btnPnlClose_Click;
			if (_btnPnlClose != null)
			{
				_btnPnlClose.Click -= value2;
			}
			_btnPnlClose = value;
			if (_btnPnlClose != null)
			{
				_btnPnlClose.Click += value2;
			}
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

	internal virtual ToolTip ToolTip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip2 = value;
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

	internal virtual MultiColumnCombo cboPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPO_DropDown;
			EventHandler value3 = cboPO_LostFocus;
			if (_cboPO != null)
			{
				_cboPO.DropDown -= value2;
				_cboPO.LostFocus -= value3;
			}
			_cboPO = value;
			if (_cboPO != null)
			{
				_cboPO.DropDown += value2;
				_cboPO.LostFocus += value3;
			}
		}
	}

	internal virtual Label lblPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPO = value;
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

	internal virtual Button btnLoadTempPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadTempPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadTempPOS_Click;
			if (_btnLoadTempPOS != null)
			{
				_btnLoadTempPOS.Click -= value2;
			}
			_btnLoadTempPOS = value;
			if (_btnLoadTempPOS != null)
			{
				_btnLoadTempPOS.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintPOWithAttribute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPOWithAttribute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_btnPrintPOWithAttribute != null)
			{
				_btnPrintPOWithAttribute.Click -= value2;
			}
			_btnPrintPOWithAttribute = value;
			if (_btnPrintPOWithAttribute != null)
			{
				_btnPrintPOWithAttribute.Click += value2;
			}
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

	internal virtual ToolStripMenuItem btnPrintPODiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPODiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPONew_Click1;
			if (_btnPrintPODiscount != null)
			{
				_btnPrintPODiscount.Click -= value2;
			}
			_btnPrintPODiscount = value;
			if (_btnPrintPODiscount != null)
			{
				_btnPrintPODiscount.Click += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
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

	internal virtual ToolStripMenuItem btnGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRN_Click;
			if (_btnGRN != null)
			{
				_btnGRN.Click -= value2;
			}
			_btnGRN = value;
			if (_btnGRN != null)
			{
				_btnGRN.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPOMatarix
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOMatarix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPOMatarix_Click;
			if (_btnPOMatarix != null)
			{
				_btnPOMatarix.Click -= value2;
			}
			_btnPOMatarix = value;
			if (_btnPOMatarix != null)
			{
				_btnPOMatarix.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSupplier_Click;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click -= value2;
			}
			_btnSupplier = value;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSysConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSysConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSysConfig_Click;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click -= value2;
			}
			_btnSysConfig = value;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUser_Click;
			if (_btnUser != null)
			{
				_btnUser.Click -= value2;
			}
			_btnUser = value;
			if (_btnUser != null)
			{
				_btnUser.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGroupRights_Click;
			if (_btnGroupRights != null)
			{
				_btnGroupRights.Click -= value2;
			}
			_btnGroupRights = value;
			if (_btnGroupRights != null)
			{
				_btnGroupRights.Click += value2;
			}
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

	internal virtual RadioButton BothRdo
	{
		[DebuggerNonUserCode]
		get
		{
			return _BothRdo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BothRdo = value;
		}
	}

	internal virtual RadioButton OpenRdo
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenRdo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenRdo = value;
		}
	}

	internal virtual RadioButton ClosedRdo
	{
		[DebuggerNonUserCode]
		get
		{
			return _ClosedRdo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ClosedRdo = value;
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

	internal virtual RadioButton rdoCustomTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCustomTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCustomTemp = value;
		}
	}

	internal virtual RadioButton rdoStandard
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoStandard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoStandard_CheckedChanged;
			if (_rdoStandard != null)
			{
				_rdoStandard.CheckedChanged -= value2;
			}
			_rdoStandard = value;
			if (_rdoStandard != null)
			{
				_rdoStandard.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkPrintPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintPreview = value;
		}
	}

	internal virtual ComboBox ddlbarcodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlbarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlbarcodes = value;
		}
	}

	internal virtual Button btnGenerateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateBarcode_Click;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click -= value2;
			}
			_btnGenerateBarcode = value;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click += value2;
			}
		}
	}

	internal virtual PrintDocument PrintDocumentCustomTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDocumentCustomTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PrintPageEventHandler value2 = PrintDocumentCustomTemp_PrintPage;
			if (_PrintDocumentCustomTemp != null)
			{
				_PrintDocumentCustomTemp.PrintPage -= value2;
			}
			_PrintDocumentCustomTemp = value;
			if (_PrintDocumentCustomTemp != null)
			{
				_PrintDocumentCustomTemp.PrintPage += value2;
			}
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialogCustomTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialogCustomTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialogCustomTemp = value;
		}
	}

	internal virtual CheckBox chkItemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkItemCode = value;
		}
	}

	internal virtual CheckBox chkCurrentStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCurrentStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCurrentStock = value;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPurchaseOrder));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.TabPurchaseOrder = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.pnlShopSelection = new System.Windows.Forms.Panel();
		this.chkRounding = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.lstShopExclude = new Candela.uiListControl();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnPnlClose = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkShowTaxDetails = new System.Windows.Forms.CheckBox();
		this.chkFOC = new System.Windows.Forms.CheckBox();
		this.chkPOStatus = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chk_Munfacturer = new System.Windows.Forms.CheckBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnLoadTempPOS = new System.Windows.Forms.Button();
		this.cboPO = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.lblPO = new System.Windows.Forms.Label();
		this.UiCtrlSessions = new Candela.uiCtrlSessions();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.btnAddProduct = new System.Windows.Forms.Button();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkItemCode = new System.Windows.Forms.CheckBox();
		this.chkCurrentStock = new System.Windows.Forms.CheckBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.ddlbarcodes = new System.Windows.Forms.ComboBox();
		this.chkPrintPreview = new System.Windows.Forms.CheckBox();
		this.rdoCustomTemp = new System.Windows.Forms.RadioButton();
		this.rdoStandard = new System.Windows.Forms.RadioButton();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnPrintPO = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintPONew = new System.Windows.Forms.ToolStripMenuItem();
		this.rptPONew = new System.Windows.Forms.ToolStripMenuItem();
		this.POReport3Inch = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintPOWithOutCost = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintPOWithAttribute = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintPODiscount = new System.Windows.Forms.ToolStripMenuItem();
		this.ChkProductRate = new System.Windows.Forms.CheckBox();
		this.ChkProductPicture = new System.Windows.Forms.CheckBox();
		this.chkProductPrice = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.lblPONo = new System.Windows.Forms.Label();
		this.txtPONo = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btn_Supp_Wise_Load_Products = new System.Windows.Forms.Button();
		this.btn_LoadProducts = new System.Windows.Forms.Button();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.gboxLevel = new System.Windows.Forms.GroupBox();
		this.rdo_AvgSalesBase = new System.Windows.Forms.RadioButton();
		this.btnAllShopInv = new System.Windows.Forms.Button();
		this.rdo_Specialorder = new System.Windows.Forms.RadioButton();
		this.btn_GenerateOrder = new System.Windows.Forms.Button();
		this.rdo_None = new System.Windows.Forms.RadioButton();
		this.rdo_Sale = new System.Windows.Forms.RadioButton();
		this.rdoMax = new System.Windows.Forms.RadioButton();
		this.rdoMin = new System.Windows.Forms.RadioButton();
		this.rdoOptimal = new System.Windows.Forms.RadioButton();
		this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
		this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblDeliveryDate = new System.Windows.Forms.Label();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.lblhidden = new System.Windows.Forms.Label();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.BothRdo = new System.Windows.Forms.RadioButton();
		this.OpenRdo = new System.Windows.Forms.RadioButton();
		this.ClosedRdo = new System.Windows.Forms.RadioButton();
		this.btnSearch = new System.Windows.Forms.Button();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.dtpLastDate = new System.Windows.Forms.DateTimePicker();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.lblLastDate = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRN = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPOMatarix = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGroupRights = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.UiCtrlScreenLock1 = new Candela.uiCtrlScreenLock();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.grpHolding = new System.Windows.Forms.GroupBox();
		this.btnHIRetrieve = new System.Windows.Forms.Button();
		this.btnHold = new System.Windows.Forms.Button();
		this.timerForHolding = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.PrintDocumentCustomTemp = new System.Drawing.Printing.PrintDocument();
		this.PrintPreviewDialogCustomTemp = new System.Windows.Forms.PrintPreviewDialog();
		this.TabPurchaseOrder.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.pnlShopSelection.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPO).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.gboxLevel.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.ToolStrip2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpHolding.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(982, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabIndex = 6;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabIndex = 7;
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
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button11.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button12 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button13.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button14 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.TabPurchaseOrder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPurchaseOrder.Controls.Add(this.TabPgPurchaseOrder);
		this.TabPurchaseOrder.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabPurchaseOrder = this.TabPurchaseOrder;
		location = new System.Drawing.Point(0, -1);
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
		size = new System.Drawing.Size(1049, 556);
		tabPurchaseOrder4.Size = size;
		this.TabPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Controls.Add(this.pnlShopSelection);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox3);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseOrder.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox5);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox4);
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
		this.TabPgPurchaseOrder.Text = "Purchase Order";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.pnlShopSelection.Controls.Add(this.chkRounding);
		this.pnlShopSelection.Controls.Add(this.GroupBox8);
		this.pnlShopSelection.Controls.Add(this.btnPnlClose);
		System.Windows.Forms.Panel panel = this.pnlShopSelection;
		location = new System.Drawing.Point(235, 160);
		panel.Location = location;
		this.pnlShopSelection.Name = "pnlShopSelection";
		System.Windows.Forms.Panel panel2 = this.pnlShopSelection;
		size = new System.Drawing.Size(240, 369);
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
		location = new System.Drawing.Point(4, 9);
		groupBox.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox8;
		size = new System.Drawing.Size(233, 332);
		groupBox2.Size = size;
		this.GroupBox8.TabIndex = 3;
		this.GroupBox8.TabStop = false;
		this.lstShopExclude.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopExclude.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopExclude.BackColor = System.Drawing.Color.Transparent;
		this.lstShopExclude.disableWhenChecked = false;
		this.lstShopExclude.FBREnabled = false;
		this.lstShopExclude.HeadingLabelName = null;
		this.lstShopExclude.HeadingText = "Excluding Shop";
		Candela.uiListControl obj = this.lstShopExclude;
		location = new System.Drawing.Point(6, 224);
		obj.Location = location;
		this.lstShopExclude.Name = "lstShopExclude";
		this.lstShopExclude.OnlyActiveShops = false;
		this.lstShopExclude.OnlyReplicatedShops = false;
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
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 11);
		obj3.Location = location;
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
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(221, 206);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 1;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button15 = this.btnPnlClose;
		location = new System.Drawing.Point(172, 341);
		button15.Location = location;
		this.btnPnlClose.Name = "btnPnlClose";
		System.Windows.Forms.Button button16 = this.btnPnlClose;
		size = new System.Drawing.Size(65, 23);
		button16.Size = size;
		this.btnPnlClose.TabIndex = 2;
		this.btnPnlClose.Text = "Close";
		this.btnPnlClose.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.chkShowTaxDetails);
		this.GroupBox3.Controls.Add(this.chkFOC);
		this.GroupBox3.Controls.Add(this.chkPOStatus);
		this.GroupBox3.Controls.Add(this.chkProductDetail);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(864, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(174, 70);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 19;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowTaxDetails;
		location = new System.Drawing.Point(5, 4);
		checkBox3.Location = location;
		this.chkShowTaxDetails.Name = "chkShowTaxDetails";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowTaxDetails;
		size = new System.Drawing.Size(142, 17);
		checkBox4.Size = size;
		this.chkShowTaxDetails.TabIndex = 5;
		this.chkShowTaxDetails.Text = "Show Tax Detail";
		this.chkShowTaxDetails.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkFOC;
		location = new System.Drawing.Point(5, 50);
		checkBox5.Location = location;
		this.chkFOC.Name = "chkFOC";
		System.Windows.Forms.CheckBox checkBox6 = this.chkFOC;
		size = new System.Drawing.Size(130, 17);
		checkBox6.Size = size;
		this.chkFOC.TabIndex = 4;
		this.chkFOC.Text = "Show FOC Column";
		this.chkFOC.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkPOStatus;
		location = new System.Drawing.Point(5, 34);
		checkBox7.Location = location;
		this.chkPOStatus.Name = "chkPOStatus";
		System.Windows.Forms.CheckBox checkBox8 = this.chkPOStatus;
		size = new System.Drawing.Size(141, 18);
		checkBox8.Size = size;
		this.chkPOStatus.TabIndex = 3;
		this.chkPOStatus.Text = "Close PO Status";
		this.chkPOStatus.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductDetail;
		location = new System.Drawing.Point(5, 20);
		checkBox9.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductDetail;
		size = new System.Drawing.Size(142, 17);
		checkBox10.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.chk_Munfacturer);
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(9, 213);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1029, 314);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.chk_Munfacturer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.CheckBox checkBox11 = this.chk_Munfacturer;
		location = new System.Drawing.Point(826, 14);
		checkBox11.Location = location;
		this.chk_Munfacturer.Name = "chk_Munfacturer";
		System.Windows.Forms.CheckBox checkBox12 = this.chk_Munfacturer;
		size = new System.Drawing.Size(159, 19);
		checkBox12.Size = size;
		this.chk_Munfacturer.TabIndex = 22;
		this.chk_Munfacturer.Text = "Group On Manfacturer";
		this.chk_Munfacturer.UseVisualStyleBackColor = true;
		this.grpSearchLoader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox7 = this.grpSearchLoader;
		location = new System.Drawing.Point(77, 9);
		groupBox7.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox8 = this.grpSearchLoader;
		size = new System.Drawing.Size(766, 328);
		groupBox8.Size = size;
		this.grpSearchLoader.TabIndex = 21;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button17 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button17.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button18 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button19.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button20 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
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
		size = new System.Drawing.Size(760, 309);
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
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecords;
		size = new System.Drawing.Size(1016, 271);
		gridEX2.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(823, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.gboxProduct.Controls.Add(this.btnLoadTempPOS);
		this.gboxProduct.Controls.Add(this.cboPO);
		this.gboxProduct.Controls.Add(this.lblPO);
		this.gboxProduct.Controls.Add(this.UiCtrlSessions);
		this.gboxProduct.Controls.Add(this.btnCriteriaLoader);
		this.gboxProduct.Controls.Add(this.btnAddProduct);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.gboxProduct;
		location = new System.Drawing.Point(9, 150);
		groupBox9.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox10 = this.gboxProduct;
		size = new System.Drawing.Size(696, 66);
		groupBox10.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnLoadTempPOS;
		location = new System.Drawing.Point(483, 41);
		button21.Location = location;
		this.btnLoadTempPOS.Name = "btnLoadTempPOS";
		System.Windows.Forms.Button button22 = this.btnLoadTempPOS;
		size = new System.Drawing.Size(187, 23);
		button22.Size = size;
		this.btnLoadTempPOS.TabIndex = 24;
		this.btnLoadTempPOS.Text = "Load Temp PO";
		this.btnLoadTempPOS.UseVisualStyleBackColor = true;
		gridEXLayout.LayoutString = resources.GetString("cboPO_DesignTimeLayout.LayoutString");
		this.cboPO.DesignTimeLayout = gridEXLayout;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboPO;
		location = new System.Drawing.Point(118, 39);
		multiColumnCombo.Location = location;
		this.cboPO.Name = "cboPO";
		this.cboPO.SelectedIndex = -1;
		this.cboPO.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboPO;
		size = new System.Drawing.Size(212, 20);
		multiColumnCombo2.Size = size;
		this.cboPO.TabIndex = 21;
		this.cboPO.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		System.Windows.Forms.Label label = this.lblPO;
		location = new System.Drawing.Point(11, 43);
		label.Location = location;
		this.lblPO.Name = "lblPO";
		System.Windows.Forms.Label label2 = this.lblPO;
		size = new System.Drawing.Size(88, 13);
		label2.Size = size;
		this.lblPO.TabIndex = 22;
		this.lblPO.Text = "Temp PO";
		this.UiCtrlSessions.Action = null;
		this.UiCtrlSessions.DispatchProducts = null;
		Candela.uiCtrlSessions obj5 = this.UiCtrlSessions;
		location = new System.Drawing.Point(478, 10);
		obj5.Location = location;
		this.UiCtrlSessions.Name = "UiCtrlSessions";
		this.UiCtrlSessions.PhysicalInvChecks = null;
		this.UiCtrlSessions.ResetPhysical = false;
		Candela.uiCtrlSessions obj6 = this.UiCtrlSessions;
		size = new System.Drawing.Size(154, 29);
		obj6.Size = size;
		this.UiCtrlSessions.STRAction = null;
		this.UiCtrlSessions.SupplierInvoice = null;
		this.UiCtrlSessions.TabIndex = 20;
		this.UiCtrlSessions.TblUpdates = null;
		this.UiCtrlSessions.UseFor = "Purchase Order";
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button23 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(634, 10);
		button23.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button24 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button24.Size = size;
		this.btnCriteriaLoader.TabIndex = 19;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.btnAddProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddProduct.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProduct.BackgroundImage");
		this.btnAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProduct.ImageKey = "Help.ico";
		System.Windows.Forms.Button button25 = this.btnAddProduct;
		location = new System.Drawing.Point(334, 12);
		button25.Location = location;
		this.btnAddProduct.Name = "btnAddProduct";
		System.Windows.Forms.Button button26 = this.btnAddProduct;
		size = new System.Drawing.Size(20, 20);
		button26.Size = size;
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
		Candela.uiCtrlProductCode obj7 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(118, 12);
		obj7.Location = location;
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
		Candela.uiCtrlProductCode obj8 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(213, 20);
		obj8.Size = size;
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
		System.Windows.Forms.CheckBox checkBox13 = this.chkKeepFocus;
		location = new System.Drawing.Point(360, 13);
		checkBox13.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox14 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox14.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkHoldProduct;
		location = new System.Drawing.Point(360, 29);
		checkBox15.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox16 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox16.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblProduct;
		location = new System.Drawing.Point(12, 13);
		label3.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label4 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox5.Controls.Add(this.chkItemCode);
		this.GroupBox5.Controls.Add(this.chkCurrentStock);
		this.GroupBox5.Controls.Add(this.GroupBox9);
		this.GroupBox5.Controls.Add(this.ToolStrip1);
		this.GroupBox5.Controls.Add(this.ChkProductRate);
		this.GroupBox5.Controls.Add(this.ChkProductPicture);
		this.GroupBox5.Controls.Add(this.chkProductPrice);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(708, 77);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(330, 134);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.CheckBox checkBox17 = this.chkItemCode;
		location = new System.Drawing.Point(78, 39);
		checkBox17.Location = location;
		this.chkItemCode.Name = "chkItemCode";
		System.Windows.Forms.CheckBox checkBox18 = this.chkItemCode;
		size = new System.Drawing.Size(81, 20);
		checkBox18.Size = size;
		this.chkItemCode.TabIndex = 64;
		this.chkItemCode.Text = "Item Code";
		this.chkItemCode.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkCurrentStock;
		location = new System.Drawing.Point(159, 39);
		checkBox19.Location = location;
		this.chkCurrentStock.Name = "chkCurrentStock";
		System.Windows.Forms.CheckBox checkBox20 = this.chkCurrentStock;
		size = new System.Drawing.Size(93, 20);
		checkBox20.Size = size;
		this.chkCurrentStock.TabIndex = 63;
		this.chkCurrentStock.Text = "Current Stock";
		this.chkCurrentStock.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.btnGenerateBarcode);
		this.GroupBox9.Controls.Add(this.ddlbarcodes);
		this.GroupBox9.Controls.Add(this.chkPrintPreview);
		this.GroupBox9.Controls.Add(this.rdoCustomTemp);
		this.GroupBox9.Controls.Add(this.rdoStandard);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox9;
		location = new System.Drawing.Point(5, 61);
		groupBox13.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox9;
		size = new System.Drawing.Size(313, 68);
		groupBox14.Size = size;
		this.GroupBox9.TabIndex = 62;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Print Barcode";
		this.btnGenerateBarcode.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button27 = this.btnGenerateBarcode;
		location = new System.Drawing.Point(205, 41);
		button27.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button28 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(107, 21);
		button28.Size = size;
		this.btnGenerateBarcode.TabIndex = 60;
		this.btnGenerateBarcode.Text = "Generate Barcode";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		this.ddlbarcodes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlbarcodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlbarcodes;
		location = new System.Drawing.Point(5, 42);
		comboBox.Location = location;
		this.ddlbarcodes.Name = "ddlbarcodes";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlbarcodes;
		size = new System.Drawing.Size(192, 21);
		comboBox2.Size = size;
		this.ddlbarcodes.TabIndex = 59;
		this.chkPrintPreview.Checked = true;
		this.chkPrintPreview.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox21 = this.chkPrintPreview;
		location = new System.Drawing.Point(206, 20);
		checkBox21.Location = location;
		this.chkPrintPreview.Name = "chkPrintPreview";
		System.Windows.Forms.CheckBox checkBox22 = this.chkPrintPreview;
		size = new System.Drawing.Size(107, 17);
		checkBox22.Size = size;
		this.chkPrintPreview.TabIndex = 58;
		this.chkPrintPreview.Text = "Print Preview";
		this.chkPrintPreview.UseVisualStyleBackColor = true;
		this.rdoCustomTemp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoCustomTemp;
		location = new System.Drawing.Point(90, 19);
		radioButton.Location = location;
		this.rdoCustomTemp.Name = "rdoCustomTemp";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoCustomTemp;
		size = new System.Drawing.Size(112, 17);
		radioButton2.Size = size;
		this.rdoCustomTemp.TabIndex = 57;
		this.rdoCustomTemp.Text = "Custom Templates";
		this.rdoCustomTemp.UseVisualStyleBackColor = true;
		this.rdoStandard.AutoSize = true;
		this.rdoStandard.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoStandard;
		location = new System.Drawing.Point(23, 19);
		radioButton3.Location = location;
		this.rdoStandard.Name = "rdoStandard";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoStandard;
		size = new System.Drawing.Size(68, 17);
		radioButton4.Size = size;
		this.rdoStandard.TabIndex = 56;
		this.rdoStandard.TabStop = true;
		this.rdoStandard.Text = "Standard";
		this.rdoStandard.UseVisualStyleBackColor = true;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(4, 15);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 54;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.btnPrintPO, this.btnPrintPONew, this.rptPONew, this.POReport3Inch, this.btnPrintPOWithOutCost, this.btnPrintPOWithAttribute, this.btnPrintPODiscount });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnPrintPO.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPO.Name = "btnPrintPO";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnPrintPO;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem.Size = size;
		this.btnPrintPO.Text = "Linear Reports";
		this.btnPrintPONew.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPONew.Name = "btnPrintPONew";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPrintPONew;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem2.Size = size;
		this.btnPrintPONew.Text = "Matrix Report";
		this.rptPONew.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rptPONew.Name = "rptPONew";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.rptPONew;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem3.Size = size;
		this.rptPONew.Text = "Landscape Report";
		this.POReport3Inch.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.POReport3Inch.Name = "POReport3Inch";
		System.Windows.Forms.ToolStripMenuItem pOReport3Inch = this.POReport3Inch;
		size = new System.Drawing.Size(221, 22);
		pOReport3Inch.Size = size;
		this.POReport3Inch.Text = "3 Inch Report";
		this.btnPrintPOWithOutCost.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPOWithOutCost.Name = "btnPrintPOWithOutCost";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnPrintPOWithOutCost;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem4.Size = size;
		this.btnPrintPOWithOutCost.Text = "Matrix Report WithOut Cost";
		this.btnPrintPOWithAttribute.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPOWithAttribute.Name = "btnPrintPOWithAttribute";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnPrintPOWithAttribute;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem5.Size = size;
		this.btnPrintPOWithAttribute.Text = "PO With Item Detail";
		this.btnPrintPODiscount.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPODiscount.Name = "btnPrintPODiscount";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnPrintPODiscount;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem6.Size = size;
		this.btnPrintPODiscount.Text = "PO With Discount";
		System.Windows.Forms.CheckBox chkProductRate = this.ChkProductRate;
		location = new System.Drawing.Point(159, 15);
		chkProductRate.Location = location;
		this.ChkProductRate.Name = "ChkProductRate";
		System.Windows.Forms.CheckBox chkProductRate2 = this.ChkProductRate;
		size = new System.Drawing.Size(75, 16);
		chkProductRate2.Size = size;
		this.ChkProductRate.TabIndex = 61;
		this.ChkProductRate.Text = "Cost Price";
		this.ChkProductRate.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox chkProductPicture = this.ChkProductPicture;
		location = new System.Drawing.Point(235, 14);
		chkProductPicture.Location = location;
		this.ChkProductPicture.Name = "ChkProductPicture";
		System.Windows.Forms.CheckBox chkProductPicture2 = this.ChkProductPicture;
		size = new System.Drawing.Size(89, 19);
		chkProductPicture2.Size = size;
		this.ChkProductPicture.TabIndex = 1;
		this.ChkProductPicture.Text = "Product Pic";
		this.ChkProductPicture.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkProductPrice;
		location = new System.Drawing.Point(78, 14);
		checkBox23.Location = location;
		this.chkProductPrice.Name = "chkProductPrice";
		System.Windows.Forms.CheckBox checkBox24 = this.chkProductPrice;
		size = new System.Drawing.Size(81, 19);
		checkBox24.Size = size;
		this.chkProductPrice.TabIndex = 0;
		this.chkProductPrice.Text = "Retail Price";
		this.chkProductPrice.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.lblCode);
		this.GroupBox4.Controls.Add(this.lblPONo);
		this.GroupBox4.Controls.Add(this.txtPONo);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(708, 6);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(153, 70);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Selected Product Code";
		this.lblCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblCode;
		location = new System.Drawing.Point(6, 18);
		label5.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label6 = this.lblCode;
		size = new System.Drawing.Size(141, 22);
		label6.Size = size;
		this.lblCode.TabIndex = 0;
		this.lblCode.Text = "000000-000-000";
		System.Windows.Forms.Label label7 = this.lblPONo;
		location = new System.Drawing.Point(7, 48);
		label7.Location = location;
		this.lblPONo.Name = "lblPONo";
		System.Windows.Forms.Label label8 = this.lblPONo;
		size = new System.Drawing.Size(59, 17);
		label8.Size = size;
		this.lblPONo.TabIndex = 18;
		this.lblPONo.Text = "PO No.";
		System.Windows.Forms.TextBox textBox = this.txtPONo;
		location = new System.Drawing.Point(72, 45);
		textBox.Location = location;
		this.txtPONo.MaxLength = 50;
		this.txtPONo.Name = "txtPONo";
		System.Windows.Forms.TextBox textBox2 = this.txtPONo;
		size = new System.Drawing.Size(75, 20);
		textBox2.Size = size;
		this.txtPONo.TabIndex = 12;
		this.txtPONo.Tag = "ReadOnly";
		this.GroupBox1.Controls.Add(this.PictureBox2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btn_Supp_Wise_Load_Products);
		this.GroupBox1.Controls.Add(this.btn_LoadProducts);
		this.GroupBox1.Controls.Add(this.UiCtrlAddSupplier1);
		this.GroupBox1.Controls.Add(this.gboxLevel);
		this.GroupBox1.Controls.Add(this.dtpDeliveryDate);
		this.GroupBox1.Controls.Add(this.dtpIssueDate);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.lblAddress);
		this.GroupBox1.Controls.Add(this.txtAddress);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.lblDeliveryDate);
		this.GroupBox1.Controls.Add(this.lblIssueDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox17.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox1;
		size = new System.Drawing.Size(696, 143);
		groupBox18.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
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
		System.Windows.Forms.Button button29 = this.btn_Supp_Wise_Load_Products;
		location = new System.Drawing.Point(210, 103);
		button29.Location = location;
		this.btn_Supp_Wise_Load_Products.Name = "btn_Supp_Wise_Load_Products";
		System.Windows.Forms.Button button30 = this.btn_Supp_Wise_Load_Products;
		size = new System.Drawing.Size(84, 25);
		button30.Size = size;
		this.btn_Supp_Wise_Load_Products.TabIndex = 22;
		this.btn_Supp_Wise_Load_Products.Text = "Load Products";
		this.btn_Supp_Wise_Load_Products.UseVisualStyleBackColor = true;
		this.btn_LoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button31 = this.btn_LoadProducts;
		location = new System.Drawing.Point(210, 74);
		button31.Location = location;
		this.btn_LoadProducts.Name = "btn_LoadProducts";
		System.Windows.Forms.Button button32 = this.btn_LoadProducts;
		size = new System.Drawing.Size(84, 25);
		button32.Size = size;
		this.btn_LoadProducts.TabIndex = 22;
		this.btn_LoadProducts.Text = "Load Products";
		this.btn_LoadProducts.UseVisualStyleBackColor = true;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(300, 23);
		uiCtrlAddSupplier2.Location = location;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlAddSupplier3.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = null;
		this.UiCtrlAddSupplier1.TabIndex = 20;
		this.gboxLevel.Controls.Add(this.rdo_AvgSalesBase);
		this.gboxLevel.Controls.Add(this.btnAllShopInv);
		this.gboxLevel.Controls.Add(this.rdo_Specialorder);
		this.gboxLevel.Controls.Add(this.btn_GenerateOrder);
		this.gboxLevel.Controls.Add(this.rdo_None);
		this.gboxLevel.Controls.Add(this.rdo_Sale);
		this.gboxLevel.Controls.Add(this.rdoMax);
		this.gboxLevel.Controls.Add(this.rdoMin);
		this.gboxLevel.Controls.Add(this.rdoOptimal);
		System.Windows.Forms.GroupBox groupBox19 = this.gboxLevel;
		location = new System.Drawing.Point(300, 65);
		groupBox19.Location = location;
		this.gboxLevel.Name = "gboxLevel";
		System.Windows.Forms.GroupBox groupBox20 = this.gboxLevel;
		size = new System.Drawing.Size(390, 67);
		groupBox20.Size = size;
		this.gboxLevel.TabIndex = 5;
		this.gboxLevel.TabStop = false;
		this.gboxLevel.Text = "By Inventory Level And Sale";
		this.rdo_AvgSalesBase.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdo_AvgSalesBase;
		location = new System.Drawing.Point(253, 19);
		radioButton5.Location = location;
		this.rdo_AvgSalesBase.Name = "rdo_AvgSalesBase";
		System.Windows.Forms.RadioButton radioButton6 = this.rdo_AvgSalesBase;
		size = new System.Drawing.Size(73, 17);
		radioButton6.Size = size;
		this.rdo_AvgSalesBase.TabIndex = 8;
		this.rdo_AvgSalesBase.TabStop = true;
		this.rdo_AvgSalesBase.Text = "Avg Sales";
		this.rdo_AvgSalesBase.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnAllShopInv;
		location = new System.Drawing.Point(132, 39);
		button33.Location = location;
		this.btnAllShopInv.Name = "btnAllShopInv";
		System.Windows.Forms.Button button34 = this.btnAllShopInv;
		size = new System.Drawing.Size(81, 23);
		button34.Size = size;
		this.btnAllShopInv.TabIndex = 7;
		this.btnAllShopInv.Text = "All Shop Inv";
		this.btnAllShopInv.UseVisualStyleBackColor = true;
		this.rdo_Specialorder.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdo_Specialorder;
		location = new System.Drawing.Point(37, 44);
		radioButton7.Location = location;
		this.rdo_Specialorder.Name = "rdo_Specialorder";
		System.Windows.Forms.RadioButton radioButton8 = this.rdo_Specialorder;
		size = new System.Drawing.Size(89, 17);
		radioButton8.Size = size;
		this.rdo_Specialorder.TabIndex = 6;
		this.rdo_Specialorder.TabStop = true;
		this.rdo_Specialorder.Text = "Special Order";
		this.rdo_Specialorder.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btn_GenerateOrder;
		location = new System.Drawing.Point(218, 39);
		button35.Location = location;
		this.btn_GenerateOrder.Name = "btn_GenerateOrder";
		System.Windows.Forms.Button button36 = this.btn_GenerateOrder;
		size = new System.Drawing.Size(110, 23);
		button36.Size = size;
		this.btn_GenerateOrder.TabIndex = 5;
		this.btn_GenerateOrder.Text = "Generate order";
		this.btn_GenerateOrder.UseVisualStyleBackColor = true;
		this.rdo_None.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdo_None;
		location = new System.Drawing.Point(332, 19);
		radioButton9.Location = location;
		this.rdo_None.Name = "rdo_None";
		System.Windows.Forms.RadioButton radioButton10 = this.rdo_None;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.rdo_None.TabIndex = 4;
		this.rdo_None.TabStop = true;
		this.rdo_None.Text = "None";
		this.rdo_None.UseVisualStyleBackColor = true;
		this.rdo_Sale.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdo_Sale;
		location = new System.Drawing.Point(201, 19);
		radioButton11.Location = location;
		this.rdo_Sale.Name = "rdo_Sale";
		System.Windows.Forms.RadioButton radioButton12 = this.rdo_Sale;
		size = new System.Drawing.Size(46, 17);
		radioButton12.Size = size;
		this.rdo_Sale.TabIndex = 3;
		this.rdo_Sale.TabStop = true;
		this.rdo_Sale.Text = "Sale";
		this.rdo_Sale.UseVisualStyleBackColor = true;
		this.rdoMax.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoMax;
		location = new System.Drawing.Point(151, 19);
		radioButton13.Location = location;
		this.rdoMax.Name = "rdoMax";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoMax;
		size = new System.Drawing.Size(45, 17);
		radioButton14.Size = size;
		this.rdoMax.TabIndex = 2;
		this.rdoMax.TabStop = true;
		this.rdoMax.Text = "Max";
		this.rdoMax.UseVisualStyleBackColor = true;
		this.rdoMin.AutoSize = true;
		this.rdoMin.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoMin;
		location = new System.Drawing.Point(38, 19);
		radioButton15.Location = location;
		this.rdoMin.Name = "rdoMin";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoMin;
		size = new System.Drawing.Size(42, 17);
		radioButton16.Size = size;
		this.rdoMin.TabIndex = 0;
		this.rdoMin.TabStop = true;
		this.rdoMin.Text = "Min";
		this.rdoMin.UseVisualStyleBackColor = true;
		this.rdoOptimal.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rdoOptimal;
		location = new System.Drawing.Point(86, 19);
		radioButton17.Location = location;
		this.rdoOptimal.Name = "rdoOptimal";
		System.Windows.Forms.RadioButton radioButton18 = this.rdoOptimal;
		size = new System.Drawing.Size(60, 17);
		radioButton18.Size = size;
		this.rdoOptimal.TabIndex = 1;
		this.rdoOptimal.TabStop = true;
		this.rdoOptimal.Text = "Optimal";
		this.rdoOptimal.UseVisualStyleBackColor = true;
		this.dtpDeliveryDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeliveryDate;
		location = new System.Drawing.Point(95, 109);
		dateTimePicker.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker2.Size = size;
		this.dtpDeliveryDate.TabIndex = 3;
		this.dtpIssueDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpIssueDate;
		location = new System.Drawing.Point(95, 77);
		dateTimePicker3.Location = location;
		this.dtpIssueDate.Name = "dtpIssueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpIssueDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker4.Size = size;
		this.dtpIssueDate.TabIndex = 2;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSupplier;
		location = new System.Drawing.Point(95, 23);
		comboBox3.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSupplier;
		size = new System.Drawing.Size(199, 21);
		comboBox4.Size = size;
		this.cboSupplier.TabIndex = 0;
		System.Windows.Forms.Label label11 = this.lblSupplier;
		location = new System.Drawing.Point(12, 23);
		label11.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label12 = this.lblSupplier;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.Label label13 = this.lblAddress;
		location = new System.Drawing.Point(358, 23);
		label13.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label14 = this.lblAddress;
		size = new System.Drawing.Size(80, 15);
		label14.Size = size;
		this.lblAddress.TabIndex = 18;
		this.lblAddress.Text = "Dest: Address";
		System.Windows.Forms.TextBox textBox3 = this.txtAddress;
		location = new System.Drawing.Point(444, 20);
		textBox3.Location = location;
		this.txtAddress.MaxLength = 100;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox4 = this.txtAddress;
		size = new System.Drawing.Size(246, 41);
		textBox4.Size = size;
		this.txtAddress.TabIndex = 4;
		System.Windows.Forms.TextBox textBox5 = this.txtRefNo;
		location = new System.Drawing.Point(95, 48);
		textBox5.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox6 = this.txtRefNo;
		size = new System.Drawing.Size(199, 20);
		textBox6.Size = size;
		this.txtRefNo.TabIndex = 1;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label15 = this.lblDeliveryDate;
		location = new System.Drawing.Point(11, 111);
		label15.Location = location;
		this.lblDeliveryDate.Name = "lblDeliveryDate";
		System.Windows.Forms.Label label16 = this.lblDeliveryDate;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblDeliveryDate.TabIndex = 10;
		this.lblDeliveryDate.Text = "Delivery Date";
		System.Windows.Forms.Label label17 = this.lblIssueDate;
		location = new System.Drawing.Point(12, 79);
		label17.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label18 = this.lblIssueDate;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblIssueDate.TabIndex = 10;
		this.lblIssueDate.Text = "Issue Date";
		System.Windows.Forms.Label label19 = this.lblRefNo;
		location = new System.Drawing.Point(12, 53);
		label19.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label20 = this.lblRefNo;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Reference No.";
		this.lblhidden.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblhidden;
		location = new System.Drawing.Point(15, 207);
		label21.Location = location;
		this.lblhidden.Name = "lblhidden";
		System.Windows.Forms.Label label22 = this.lblhidden;
		size = new System.Drawing.Size(0, 13);
		label22.Size = size;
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
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.Label2);
		this.GroupBox6.Controls.Add(this.GroupBox10);
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.cboSupplierRecords);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.chkViewAll);
		this.GroupBox6.Controls.Add(this.dtpLastDate);
		this.GroupBox6.Controls.Add(this.dtpStartDate);
		this.GroupBox6.Controls.Add(this.lblStartDate);
		this.GroupBox6.Controls.Add(this.lblLastDate);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(1030, 144);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.Label label23 = this.Label2;
		location = new System.Drawing.Point(13, 43);
		label23.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label24 = this.Label2;
		size = new System.Drawing.Size(64, 20);
		label24.Size = size;
		this.Label2.TabIndex = 36;
		this.Label2.Text = "PO Status";
		this.GroupBox10.Controls.Add(this.BothRdo);
		this.GroupBox10.Controls.Add(this.OpenRdo);
		this.GroupBox10.Controls.Add(this.ClosedRdo);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox10;
		location = new System.Drawing.Point(119, 34);
		groupBox23.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox10;
		size = new System.Drawing.Size(212, 27);
		groupBox24.Size = size;
		this.GroupBox10.TabIndex = 35;
		this.GroupBox10.TabStop = false;
		this.BothRdo.AutoSize = true;
		this.BothRdo.Checked = true;
		System.Windows.Forms.RadioButton bothRdo = this.BothRdo;
		location = new System.Drawing.Point(18, 8);
		bothRdo.Location = location;
		this.BothRdo.Name = "BothRdo";
		System.Windows.Forms.RadioButton bothRdo2 = this.BothRdo;
		size = new System.Drawing.Size(47, 17);
		bothRdo2.Size = size;
		this.BothRdo.TabIndex = 5;
		this.BothRdo.TabStop = true;
		this.BothRdo.Text = "Both";
		this.BothRdo.UseVisualStyleBackColor = true;
		this.OpenRdo.AutoSize = true;
		System.Windows.Forms.RadioButton openRdo = this.OpenRdo;
		location = new System.Drawing.Point(83, 8);
		openRdo.Location = location;
		this.OpenRdo.Name = "OpenRdo";
		System.Windows.Forms.RadioButton openRdo2 = this.OpenRdo;
		size = new System.Drawing.Size(51, 17);
		openRdo2.Size = size;
		this.OpenRdo.TabIndex = 3;
		this.OpenRdo.Text = "Open";
		this.OpenRdo.UseVisualStyleBackColor = true;
		this.ClosedRdo.AutoSize = true;
		System.Windows.Forms.RadioButton closedRdo = this.ClosedRdo;
		location = new System.Drawing.Point(139, 8);
		closedRdo.Location = location;
		this.ClosedRdo.Name = "ClosedRdo";
		System.Windows.Forms.RadioButton closedRdo2 = this.ClosedRdo;
		size = new System.Drawing.Size(60, 17);
		closedRdo2.Size = size;
		this.ClosedRdo.TabIndex = 4;
		this.ClosedRdo.Text = "Closed ";
		this.ClosedRdo.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnSearch;
		location = new System.Drawing.Point(264, 66);
		button37.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button38 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button38.Size = size;
		this.btnSearch.TabIndex = 34;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplierRecords;
		location = new System.Drawing.Point(119, 13);
		comboBox5.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplierRecords;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.cboSupplierRecords.TabIndex = 33;
		System.Windows.Forms.Label label25 = this.lblSupplierRecords;
		location = new System.Drawing.Point(13, 19);
		label25.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label26 = this.lblSupplierRecords;
		size = new System.Drawing.Size(64, 15);
		label26.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		System.Windows.Forms.CheckBox checkBox25 = this.chkViewAll;
		location = new System.Drawing.Point(119, 119);
		checkBox25.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox26 = this.chkViewAll;
		size = new System.Drawing.Size(212, 18);
		checkBox26.Size = size;
		this.chkViewAll.TabIndex = 3;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.dtpLastDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpLastDate;
		location = new System.Drawing.Point(119, 93);
		dateTimePicker5.Location = location;
		this.dtpLastDate.Name = "dtpLastDate";
		this.dtpLastDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpLastDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker6.Size = size;
		this.dtpLastDate.TabIndex = 2;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStartDate;
		location = new System.Drawing.Point(119, 68);
		dateTimePicker7.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		this.dtpStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker8.Size = size;
		this.dtpStartDate.TabIndex = 1;
		System.Windows.Forms.Label label27 = this.lblStartDate;
		location = new System.Drawing.Point(13, 69);
		label27.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label28 = this.lblStartDate;
		size = new System.Drawing.Size(64, 20);
		label28.Size = size;
		this.lblStartDate.TabIndex = 28;
		this.lblStartDate.Text = "Start Date";
		System.Windows.Forms.Label label29 = this.lblLastDate;
		location = new System.Drawing.Point(13, 97);
		label29.Location = location;
		this.lblLastDate.Name = "lblLastDate";
		System.Windows.Forms.Label label30 = this.lblLastDate;
		size = new System.Drawing.Size(75, 16);
		label30.Size = size;
		this.lblLastDate.TabIndex = 27;
		this.lblLastDate.Text = "Last Date";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox7;
		location = new System.Drawing.Point(8, 156);
		groupBox25.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox7;
		size = new System.Drawing.Size(1027, 373);
		groupBox26.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		size = new System.Drawing.Size(1024, 333);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1018, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip3 = this.ToolStrip2;
		location = new System.Drawing.Point(778, 6);
		toolStrip3.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip4 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip4.Size = size;
		this.ToolStrip2.TabIndex = 55;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.btnSupplier, this.btnDefProducts, this.btnGRN, this.btnPOMatarix, this.btnSysConfig, this.btnUser, this.btnGroupRights });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2 = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton2.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnSupplier.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSupplier.Name = "btnSupplier";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnSupplier;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem7.Size = size;
		this.btnSupplier.Text = "Suppliers";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnDefProducts;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem8.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnGRN.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRN.Name = "btnGRN";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnGRN;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem9.Size = size;
		this.btnGRN.Text = "GRN";
		this.btnPOMatarix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPOMatarix.Name = "btnPOMatarix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.btnPOMatarix;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem10.Size = size;
		this.btnPOMatarix.Text = "PO Matrix";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11 = this.btnSysConfig;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem11.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.btnUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUser.Name = "btnUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12 = this.btnUser;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem12.Size = size;
		this.btnUser.Text = "Security Users";
		this.btnGroupRights.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGroupRights.Name = "btnGroupRights";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13 = this.btnGroupRights;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem13.Size = size;
		this.btnGroupRights.Text = "Group Rights";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.grpHolding);
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.UiCtrlScreenLock1);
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
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1045, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 10;
		this.UiCtrlScreenLock1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(922, 2);
		uiCtrlScreenLock2.Location = location;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(54, 44);
		uiCtrlScreenLock3.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 43;
		System.Windows.Forms.Button button39 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button39.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button40 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button41.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button42 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button43.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button44 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.grpHolding.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpHolding.Controls.Add(this.btnHIRetrieve);
		this.grpHolding.Controls.Add(this.btnHold);
		this.grpHolding.Enabled = false;
		this.grpHolding.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.grpHolding;
		location = new System.Drawing.Point(631, 3);
		groupBox27.Location = location;
		this.grpHolding.Name = "grpHolding";
		System.Windows.Forms.GroupBox groupBox28 = this.grpHolding;
		size = new System.Drawing.Size(130, 48);
		groupBox28.Size = size;
		this.grpHolding.TabIndex = 20;
		this.grpHolding.TabStop = false;
		this.grpHolding.Text = "Purchase Order Hold";
		System.Windows.Forms.Button button45 = this.btnHIRetrieve;
		location = new System.Drawing.Point(64, 15);
		button45.Location = location;
		this.btnHIRetrieve.Name = "btnHIRetrieve";
		System.Windows.Forms.Button button46 = this.btnHIRetrieve;
		size = new System.Drawing.Size(60, 29);
		button46.Size = size;
		this.btnHIRetrieve.TabIndex = 25;
		this.btnHIRetrieve.Tag = "";
		this.btnHIRetrieve.Text = "Retrieve";
		this.ToolTip1.SetToolTip(this.btnHIRetrieve, "Purchase Order Retrieve");
		this.btnHIRetrieve.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button47 = this.btnHold;
		location = new System.Drawing.Point(6, 15);
		button47.Location = location;
		this.btnHold.Name = "btnHold";
		System.Windows.Forms.Button button48 = this.btnHold;
		size = new System.Drawing.Size(58, 29);
		button48.Size = size;
		this.btnHold.TabIndex = 20;
		this.btnHold.Tag = "";
		this.btnHold.Text = "Hold";
		this.ToolTip1.SetToolTip(this.btnHold, "Purchase Order Hold");
		this.btnHold.UseVisualStyleBackColor = true;
		this.timerForHolding.Interval = 1000;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp.AutoScrollMargin = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp2 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp2.AutoScrollMinSize = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp3 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(400, 300);
		printPreviewDialogCustomTemp3.ClientSize = size;
		this.PrintPreviewDialogCustomTemp.Enabled = true;
		this.PrintPreviewDialogCustomTemp.Icon = (System.Drawing.Icon)resources.GetObject("PrintPreviewDialogCustomTemp.Icon");
		this.PrintPreviewDialogCustomTemp.Name = "PrintPreviewDialog1";
		this.PrintPreviewDialogCustomTemp.Visible = false;
		this.AccessibleDescription = "True";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1058, 607);
		this.ClientSize = size;
		this.Controls.Add(this.TabPurchaseOrder);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmPurchaseOrder";
		this.Text = "Purchase Order";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.PerformLayout();
		this.pnlShopSelection.ResumeLayout(false);
		this.pnlShopSelection.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPO).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.gboxLevel.ResumeLayout(false);
		this.gboxLevel.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.grpHolding.ResumeLayout(false);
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
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			if (!mDIParent.mnuSecurityToolStrip.Visible)
			{
				btnUser.Visible = false;
				btnGroupRights.Visible = false;
			}
			if (!mDIParent.mnuConfiguration.Visible)
			{
				btnDefProducts.Visible = false;
				btnSysConfig.Visible = false;
				btnSupplier.Visible = false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
			{
				btnPOMatarix.Visible = false;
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
		FillTempPO();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsStandardTemplate").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			rdoStandard.Checked = true;
		}
		else
		{
			rdoCustomTemp.Checked = true;
		}
		if (rdoStandard.Checked)
		{
			string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode order by  is_active desc";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			ddlbarcodes.DisplayMember = "barcode_name";
			ddlbarcodes.ValueMember = "barcode_name";
			ddlbarcodes.DataSource = dataTable;
		}
		else if (rdoCustomTemp.Checked)
		{
			dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
			if (dtTemplates.Rows.Count > 0)
			{
				ddlbarcodes.DataSource = dtTemplates;
				ddlbarcodes.ValueMember = "nd_id";
				ddlbarcodes.DisplayMember = "nd_templateName";
			}
		}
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
			if (!chkViewAll.Checked)
			{
				if (dtpStartDate.Checked & dtpLastDate.Checked)
				{
					text = "and tblPurchaseOrders.po_date >= '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd") + " 12:00:00 AM' and tblPurchaseOrders.po_date <= '" + dtpLastDate.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
				}
				if (cboSupplierRecords.SelectedIndex > 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "and tblPurchaseOrders.supplier_id = ", cboSupplierRecords.SelectedValue), " "));
				}
			}
			text = text + "and tblPurchaseOrders.Shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			if (ClosedRdo.Checked)
			{
				text += " and Status = 2 ";
			}
			else if (OpenRdo.Checked)
			{
				text += " and Status = 1 ";
			}
			DataTable all = new PurchaseOrderDAL().GetAll(text);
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

	public void GetDetailRecords(string Condition = "")
	{
		int num = 6;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		try
		{
			DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				DataRow[] array = dataTable.Select("[Product Item ID] = " + Conversions.ToString(uiCtrlProductCode.ProductItemID));
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					if (dataRow == null)
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						num = (int)ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("This product is already entered. Current quantity: ", dataRow[19]), ""), "\r\n"), " Do you want to add quantity?")), MessageBoxDefaultButton.Button1);
					}
					if (num != 6)
					{
						return;
					}
					dataRow[19] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[19], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
					string columnName = dataTable.Columns[19].ColumnName;
					dataTable.Columns[23].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
					dataTable.Columns[24].Expression = " (isnull(FOC,0) / isnull([Purchase Factor],1)) + isnull([" + columnName + "],0)";
					dataTable.Columns[26].Expression = " isnull([Total Qty],0) *  isnull([Purchase Factor],1)";
					num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[7], dataRow[9]), 100)));
					num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[7], num2));
					num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[7], num3), dataRow[19]));
					dataRow[11] = num5;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[33].Expression, "", TextCompare: false) == 0)
					{
						dataRow[33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[32], dataRow[24]);
					}
					dataTable.AcceptChanges();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						DataRow vendorCostInfo = new PurchaseOrderDAL().GetVendorCostInfo(Conversions.ToInteger(dataRow[1]), 0.0);
						if (vendorCostInfo != null)
						{
							dataRow["Unit Rate"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["VendorCost"]);
							dataRow["DiscPerc"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["DiscountPercentage"]);
							dataRow["DiscValue"] = RuntimeHelpers.GetObjectValue(vendorCostInfo["Discount"]);
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo["PurchasQty"])) > 0.0)
							{
								dataRow["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[19], dataRow[29]), vendorCostInfo["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[19], dataRow[29]), vendorCostInfo["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[19], dataRow[29]), vendorCostInfo["PurchasQty"])), vendorCostInfo["FOC"]);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[23].Expression, "", TextCompare: false) == 0)
							{
								dataRow["FOC"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["Scheme"], dataRow["Sampling"]);
							}
							num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[7], dataRow[9]), 100)));
							num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[7], num2));
							num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[7], num3), dataRow[19]));
							dataRow[11] = num5;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[24].Expression, "", TextCompare: false) == 0)
							{
								dataRow[24] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[19], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[23], dataRow[29]));
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[26].Expression, "", TextCompare: false) == 0)
							{
								dataRow[26] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[24], dataRow[29]);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[32].Expression, "", TextCompare: false) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									dataRow[32] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[17], dataRow[29]), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[17], dataRow[29]), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[8], 100))));
								}
								else
								{
									dataRow[32] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[7], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[11], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[19], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataRow[19])))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[8], 100));
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[33].Expression, "", TextCompare: false) == 0)
							{
								dataRow[33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[32], dataRow[24]);
							}
						}
					}
					grdDtlRecords.DataSource = dataTable;
					grdDtlRecords.Row = dataTable.Rows.IndexOf(dataRow);
					return;
				}
			}
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMin.Checked, "min_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdo_Sale.Checked, "Sale", "None"))))))));
			if (((btnNew.Enabled && !btnSave.Enabled) ? true : false) && rdo_Sale.Checked)
			{
				strLevelType = "None";
			}
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable detail = new PurchaseOrderDAL().GetDetail(shopID, uiCtrlProductCode.ProductItemID, strLevelType, fromdate, todate, "", Shopids);
			checked
			{
				if (detail.Rows.Count > 0 && uiCtrlProductCode.WhichKeyPressed == uiCtrlProductCode.SKUShopWiseHelpKeyWithQty)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						detail.Rows[detail.Rows.Count - 1][19] = Math.Ceiling(uiCtrlProductCode.Qty);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[detail.Rows.Count - 1][29], 1, TextCompare: false))
						{
							detail.Rows[detail.Rows.Count - 1][26] = Math.Ceiling(uiCtrlProductCode.Qty);
						}
						else
						{
							detail.Rows[detail.Rows.Count - 1][26] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[detail.Rows.Count - 1][19], detail.Rows[detail.Rows.Count - 1][29]), detail.Rows[detail.Rows.Count - 1][23]) }, null, null, null));
						}
					}
					else
					{
						detail.Rows[detail.Rows.Count - 1][19] = uiCtrlProductCode.Qty;
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(detail.Rows[detail.Rows.Count - 1][29], 1, TextCompare: false))
						{
							detail.Rows[detail.Rows.Count - 1][26] = uiCtrlProductCode.Qty;
						}
						else
						{
							detail.Rows[detail.Rows.Count - 1][26] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[detail.Rows.Count - 1][19], detail.Rows[detail.Rows.Count - 1][29]), detail.Rows[detail.Rows.Count - 1][23]);
						}
					}
				}
				DataTable dataTable2 = new DataTable();
				if ((btnSave.Enabled && grdDtlRecords.RecordCount == 0) ? true : false)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && detail.Rows.Count > 0)
					{
						DataRow vendorCostInfo2 = new PurchaseOrderDAL().GetVendorCostInfo(Conversions.ToInteger(detail.Rows[0][1]), 0.0);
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
							detail.Rows[0][11] = num5;
							detail.Rows[0][24] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][19], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(detail.Rows[0]["FOC"], detail.Rows[0][29]));
							detail.Rows[0][26] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][24], detail.Rows[0][29]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(detail.Columns[33].Expression, "", TextCompare: false) == 0)
							{
								detail.Rows[0][33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][32], detail.Rows[0][24]);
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
							DataRow vendorCostInfo3 = new PurchaseOrderDAL().GetVendorCostInfo(Conversions.ToInteger(detail.Rows[0][1]), 0.0);
							if (vendorCostInfo3 != null)
							{
								detail.Rows[0]["Unit Rate"] = RuntimeHelpers.GetObjectValue(vendorCostInfo3["VendorCost"]);
								detail.Rows[0]["DiscPerc"] = RuntimeHelpers.GetObjectValue(vendorCostInfo3["DiscountPercentage"]);
								detail.Rows[0]["DiscValue"] = RuntimeHelpers.GetObjectValue(vendorCostInfo3["Discount"]);
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo3["PurchasQty"])) > 0.0)
								{
									detail.Rows[0]["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo3["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo3["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][19], detail.Rows[0]["Purchase Factor"]), vendorCostInfo3["PurchasQty"])), vendorCostInfo3["FOC"]);
								}
								num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][7], detail.Rows[0][9]), 100)));
								num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num2));
								num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(detail.Rows[0][7], num3), detail.Rows[0][19]));
								detail.Rows[0]["DiscTotal"] = num5;
								detail.Rows[0]["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(detail.Rows[0][19], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(detail.Rows[0]["FOC"], detail.Rows[0]["Purchase Factor"]));
								detail.Rows[0][26] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][24], detail.Rows[0]["Purchase Factor"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(detail.Columns[33].Expression, "", TextCompare: false) == 0)
								{
									detail.Rows[0][33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][32], detail.Rows[0][24]);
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
						if (!dataTable2.Columns.Contains(detail.Columns[29].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[29].ColumnName, detail.Columns[29].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[29].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[29].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[12].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[12].ColumnName, detail.Columns[12].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[12].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[12].ColumnName]);
						if (!dataTable2.Columns.Contains(detail.Columns[30].ColumnName))
						{
							dataTable2.Columns.Add(new DataColumn(detail.Columns[30].ColumnName, detail.Columns[30].DataType));
						}
						dataTable2.Rows[dataTable2.Rows.Count - 1][detail.Columns[30].ColumnName] = RuntimeHelpers.GetObjectValue(detail.Rows[0][detail.Columns[30].ColumnName]);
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[0].Width = 180;
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[3].Width = 60;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[4].Width = 60;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Width = 180;
			grdAllRecords.RootTable.Columns[7].Width = 90;
			grdAllRecords.RootTable.Columns[8].Width = 80;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].Width = 100;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			grdAllRecords.RootTable.Columns[10].Width = 60;
			grdAllRecords.RootTable.Columns[11].Width = 90;
			grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[13].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[13].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[13].Caption = string.Empty;
			if (chkPOStatus.Enabled)
			{
				grdAllRecords.RootTable.Columns[13].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[13].Visible = false;
			}
			grdAllRecords.RootTable.Columns[14].Position = 13;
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
			if (!datalogentery)
			{
				grdAllRecords.RootTable.Columns[14].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[14].Visible = true;
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[14].Visible = false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval").ToUpper(), "FALSE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval"), string.Empty, TextCompare: false) == 0))
			{
				grdAllRecords.RootTable.Columns[15].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[15].Visible = true;
			}
			grdAllRecords.RootTable.Columns[15].Position = 14;
			grdAllRecords.RootTable.Columns[16].Position = 14;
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
			dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			txtAddress.Text = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			rdoMin.Checked = true;
			chkPOStatus.Checked = false;
			cboSupplier.Focus();
			txtPONo.Text = string.Empty;
			btnAllShopInv.BackColor = btn_GenerateOrder.BackColor;
			blnAllShopInv = false;
			pnlShopSelection.Visible = false;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				btnAllShopInv.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpHolding.Visible = false;
			}
			else
			{
				CheckFileNumberForButtonDisable();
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
			cboSupplier.Focus();
			if (isLimitConfigured)
			{
				isBYPassBudgetLimit();
				getconfigurationForCurrentMonth();
				GetCurrentconsumedPO();
				ShowBannerValue();
			}
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			GetDetailRecords();
			TabPurchaseOrder.SelectTab(0);
			FillTempPO();
			POIDs = string.Empty;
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

	private void CheckFileNumberForButtonDisable()
	{
		int countNoOFHoldingRecords = new PurchaseOrderDAL().GetCountNoOFHoldingRecords(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		if (countNoOFHoldingRecords == 0)
		{
			btnHIRetrieve.Enabled = false;
		}
		else
		{
			btnHIRetrieve.Enabled = true;
		}
		if (grpHolding.Text.Contains("["))
		{
			string[] array = grpHolding.Text.Split('[');
			grpHolding.Text = array[0] + "[" + Conversions.ToString(countNoOFHoldingRecords) + "]";
		}
		else
		{
			grpHolding.Text = grpHolding.Text + "[" + Conversions.ToString(countNoOFHoldingRecords) + "]";
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			LastMode = Mode;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				btn_LoadProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnCriteriaLoader.Enabled = true;
				btnHold.Enabled = true;
				btnHIRetrieve.Enabled = true;
				CheckFileNumberForButtonDisable();
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else if ((isLimitConfigured && decimal.Compare(TotalLimit, 0m) > 0 && decimal.Compare(CurrentConsumedPO, TotalLimit) >= 0 && !isByPassPOBudgetLimit) ? true : false)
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
				btn_LoadProducts.Enabled = true;
				btn_Supp_Wise_Load_Products.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = false;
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
				btnGenerateBarcode.Enabled = false;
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
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btn_LoadProducts.Enabled = false;
				btn_Supp_Wise_Load_Products.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
					{
						btnReports.Enabled = false;
						chkProductPrice.Visible = false;
						ChkProductPicture.Visible = false;
					}
					else
					{
						btnReports.Enabled = false;
					}
				}
				else
				{
					UiCtrlGridBar1.btnPrint.Enabled = true;
					btnHold.Enabled = false;
					btnHIRetrieve.Enabled = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
					{
						btnReports.Enabled = true;
					}
					else
					{
						btnReports.Enabled = true;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						btnPrintPONew.Visible = false;
						btnPrintPOWithOutCost.Visible = false;
					}
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				btnGenerateBarcode.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				btnGenerateBarcode.Enabled = true;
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
			if (mobjControlList["grpHolding"] == null)
			{
				grpHolding.Enabled = false;
			}
			else
			{
				grpHolding.Enabled = true;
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
			if (mobjControlList["chkPOStatus"] == null)
			{
				chkPOStatus.Enabled = false;
			}
			else
			{
				chkPOStatus.Enabled = true;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = true;
			}
			if (mobjControlList["Disable Date"] != null)
			{
				dtpIssueDate.Enabled = false;
			}
			else
			{
				dtpIssueDate.Enabled = true;
			}
			btnLoadTempPOS.Visible = Conversions.ToBoolean(Interaction.IIf(mobjControlList["AllowMergofTempPOs"] == null, false, true));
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
			PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | ((Mode == global::Utility.Utility.EnumDataMode.Edit) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0))))
			{
				goto IL_034f;
			}
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				result = false;
			}
			else if (cboSupplier.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cboSupplier.Focus();
				result = false;
			}
			else if (grdDtlRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				uiCtrlProductCode.Focus();
				result = false;
			}
			else if (!btnUpdate.Enabled & btnSave.Enabled)
			{
				if (!(Conversion.Val(grdDtlRecords.GetTotalRow().Cells[19].Text) <= 0.0))
				{
					goto IL_0297;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
				SendKeys.Send("{F9}");
				result = false;
			}
			else if ((Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(11).ToString(), "Close", TextCompare: false) == 0 && chkPOStatus.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntUpdClosedPO"));
				result = false;
			}
			else if ((Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(purchaseOrderDAL.GetPOStatus(Conversions.ToInteger(grdAllRecords.GetValue(1).ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, grdAllRecords.GetValue(14).ToString()), "Approved", TextCompare: false) == 0 && mobjControlList["ApprovedPOUpdate"] == null) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This PO invoice has been approved, so you can't modify it");
				result = false;
			}
			else
			{
				if (DateTime.Compare(dtpIssueDate.Value.Date, dtpDeliveryDate.Value) <= 0)
				{
					goto IL_0297;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeliveryDtMustGrtThenOrdDt"));
				dtpDeliveryDate.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_034f:
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ZeroRate()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				result = false;
			}
			else
			{
				if ((!btnUpdate.Enabled & btnSave.Enabled) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && CheckZeroQty()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage("Some products are having zero quantity, do you want to get them removed?", MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					StrContainsZeroQty = true;
				}
				FillModel();
				StrContainsZeroQty = false;
				if (new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPO"));
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(11), "Close", TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntDeletePO"));
						result = false;
					}
					else
					{
						try
						{
							result = new PurchaseOrderDAL().IsValidateForDelete(mobjModel);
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
					new PurchaseOrderDAL().IsValidateForSave(mobjModel);
					result = true;
				}
			}
			goto end_IL_0002;
			IL_0297:
			if (!isLimitConfigured || isByPassPOBudgetLimit || decimal.Compare(TotalLimit, 0m) <= 0)
			{
				goto IL_034f;
			}
			grdAllRecords.UpdateData();
			decimal d = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[20], AggregateFunction.Sum))));
			decimal d2 = decimal.Subtract(TotalLimit, CurrentConsumedPO);
			if (decimal.Compare(d, d2) <= 0)
			{
				goto IL_034f;
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLimitReached"));
			result = false;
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
				mobjModel = new PurchaseOrder();
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				PurchaseOrder purchaseOrder = mobjModel;
				if (intPkId == 0)
				{
					string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
					{
						purchaseOrder.UserType = "HO";
					}
					else
					{
						purchaseOrder.UserType = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
					}
				}
				else
				{
					purchaseOrder.UserType = grdAllRecords.GetValue(14).ToString();
				}
				purchaseOrder.po_id = intPkId;
				purchaseOrder.po_no = (int)Math.Round(PurchaseOrderDAL.GetPONo(purchaseOrder.UserType, (short)ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				purchaseOrder.po_date = Conversions.ToDate(Conversions.ToString(dtpIssueDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				purchaseOrder.po_inv_level = Conversions.ToString(Interaction.IIf(rdo_AvgSalesBase.Checked, "Avg Sale", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "Max", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMin.Checked, "Min", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdo_Sale.Checked, "Sale", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdo_None.Checked, "None", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdo_Specialorder.Checked, "SpecialOrder", "opt"))))))))))));
				purchaseOrder.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
				purchaseOrder.status = Conversions.ToInteger(Interaction.IIf(chkPOStatus.Checked, 2, 1));
				purchaseOrder.po_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				purchaseOrder.Delivery_Date = dtpDeliveryDate.Value.Date;
				purchaseOrder.Destination_address = txtAddress.Text;
				purchaseOrder.po_ref_no = txtRefNo.Text;
				purchaseOrder.comments = "";
				purchaseOrder.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				purchaseOrder.UserId = ModUtlVariables.gObjUserInfo.UserID;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					purchaseOrder.ExchanageRate = ModUtlVariables.ExchangeRate;
				}
				purchaseOrder.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				purchaseOrder.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
				purchaseOrder.ActivityLog.LogGroup = "Purchase";
				purchaseOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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
						if (!(!btnUpdate.Enabled & btnSave.Enabled) || !((Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))) == 0.0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) & !StrContainsZeroQty))
						{
							purchaseOrder.PODetail = new PurchaseOrderDetail();
							purchaseOrder.PODetail.UserType = purchaseOrder.UserType;
							purchaseOrder.PODetail.product_item_id = Convert.ToInt32(grdDtlRecords.GetValue(1).ToString());
							try
							{
								purchaseOrder.PODetail.po_qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19)));
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
								{
									purchaseOrder.PODetail.po_qty = 0.0;
								}
								ProjectData.ClearProjectError();
							}
							purchaseOrder.PODetail.Comments = grdDtlRecords.GetValue(27).ToString();
							purchaseOrder.PODetail.Product_Unit_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7)));
							purchaseOrder.PODetail.Purchase_Unit = grdDtlRecords.GetValue(6).ToString();
							try
							{
								purchaseOrder.PODetail.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(29)));
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								purchaseOrder.PODetail.Purchase_factor = 1.0;
								ProjectData.ClearProjectError();
							}
							purchaseOrder.PODetail.Net_Unit_Rate = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(12)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								purchaseOrder.PODetail.SaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(32)));
								purchaseOrder.PODetail.TotalSaleTax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33)));
								purchaseOrder.PODetail.SaleTaxPercent = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(8)));
							}
							else
							{
								purchaseOrder.PODetail.SaleTax = 0.0;
								purchaseOrder.PODetail.TotalSaleTax = 0.0;
								purchaseOrder.PODetail.SaleTaxPercent = 0.0;
							}
							purchaseOrder.PODetail.DiscPerc = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(9)));
							purchaseOrder.PODetail.DiscValue = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(10)));
							purchaseOrder.PODetail.DiscTotal = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(11)));
							purchaseOrder.PODetail.Product_Retail_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(17)));
							purchaseOrder.PODetail.Supplier_Article_code = grdDtlRecords.GetValue(30).ToString();
							purchaseOrder.PODetail.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							purchaseOrder.PODetail.TaxAtRetailPrice = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)));
							if (!new PurchaseOrderDAL().IsBlockedforPO(purchaseOrder.PODetail.product_item_id))
							{
								purchaseOrder.PurchaseOrderDetail.Add(purchaseOrder.PODetail);
							}
							else
							{
								BlockedProductsforPO = true;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), "", TextCompare: false) != 0)
							{
								purchaseOrder.POHoldingName = Condition.ToString();
							}
							try
							{
								purchaseOrder.PODetail.po_detail_id = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(0))));
							}
							catch (Exception ex5)
							{
								ProjectData.SetProjectError(ex5);
								Exception ex6 = ex5;
								purchaseOrder.PODetail.po_detail_id = 0;
								ProjectData.ClearProjectError();
							}
							purchaseOrder.PODetail.Sampling = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(21)));
							purchaseOrder.PODetail.Scheme = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(22)));
						}
					}
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), "", TextCompare: false) != 0)
				{
					purchaseOrder.POHoldingName = Condition.ToString();
				}
				purchaseOrder = null;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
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
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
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
							ModUtlGlobalFunctions.ShowProgressBar("Saving....");
							if (new PurchaseOrderDAL().Add(mobjModel))
							{
								ProcessReqDAL processReqDAL = new ProcessReqDAL();
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
								{
									processReqDAL.UpdatePOID(POIDs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, mobjModel.po_id);
									if (!new PurchaseOrderDAL().DeleteTempPO(POIDs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
									{
									}
								}
								try
								{
									objdall.SendSMS("SMS-PO-001;SMS-PO-004", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[19], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[20], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?SupplierName?=" + cboSupplier.Text + ";?PONo?=" + Conversions.ToString(mobjModel.po_no) + "", mobjModel.supplier_id);
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ProjectData.ClearProjectError();
								}
								bool flag;
								try
								{
									flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportPOGrid"));
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									flag = false;
									ProjectData.ClearProjectError();
								}
								try
								{
									if (flag)
									{
										ModUtlGlobalFunctions.ExportToCSV(Conversions.ToString(mobjModel.po_id) + "-" + Conversions.ToString(mobjModel.shop_id) + "-S", "POGridSave", grdDtlRecords);
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									ProjectData.ClearProjectError();
								}
								GetAllRecords();
								string text = Conversions.ToString(mobjModel.po_no);
								ModUtlVariables.whatsappmessage = "Receipt#: " + text;
								ModUtlVariables.WhatsappreceiptFileName = text;
								string supplierId = Conversions.ToString(mobjModel.supplier_id);
								SupplierDAL supplierDAL = new SupplierDAL();
								ModUtlVariables.phoneNumber = supplierDAL.GetPhoneNumber(supplierId);
								if (!datalogentery)
								{
									short num = (short)(grdAllRecords.RowCount - 1);
									short num2 = 0;
									while (true)
									{
										short num3 = num2;
										short num4 = num;
										if (num3 <= num4)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[1].Value, mobjModel.po_id, TextCompare: false))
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
										if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[1].Value, mobjModel.po_id, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[14].Value, mobjModel.UserType, TextCompare: false)) ? true : false)
										{
											grdAllRecords.Row = num6;
											break;
										}
										num6 = (short)unchecked(num6 + 1);
									}
								}
								DeleteFiles();
								chk_Munfacturer.Checked = false;
								ShowDetail();
								if (isLimitConfigured)
								{
									isBYPassBudgetLimit();
									getconfigurationForCurrentMonth();
									GetCurrentconsumedPO();
									ShowBannerValue();
								}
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
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex8.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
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
							if (new PurchaseOrderDAL().Update(mobjModel))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
								{
									ProcessReqDAL processReqDAL = new ProcessReqDAL();
									processReqDAL.UpdatePOID(POIDs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, mobjModel.po_id);
									if (!new PurchaseOrderDAL().DeleteTempPO(POIDs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
									{
									}
								}
								try
								{
									objdall.SendSMS("SMS-PO-002;SMS-PO-005", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[19], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[20], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?SupplierName?=" + cboSupplier.Text + ";?PONo?=" + Conversions.ToString(mobjModel.po_no) + "", mobjModel.supplier_id);
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ProjectData.ClearProjectError();
								}
								bool flag2;
								try
								{
									flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportPOGrid"));
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									flag2 = false;
									ProjectData.ClearProjectError();
								}
								try
								{
									if (flag2)
									{
										ModUtlGlobalFunctions.ExportToCSV(Conversions.ToString(mobjModel.po_id) + "-" + Conversions.ToString(mobjModel.shop_id) + "-U", "POGridSave", grdDtlRecords);
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									ProjectData.ClearProjectError();
								}
								isPOSession = string.Empty;
								GetAllRecords();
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
											if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[1].Value, mobjModel.po_id, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[14].Value, mobjModel.UserType, TextCompare: false)) ? true : false)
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
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[1].Value, mobjModel.po_id, TextCompare: false))
										{
											grdAllRecords.Row = num6;
											break;
										}
										num6 = (short)unchecked(num6 + 1);
									}
								}
								chk_Munfacturer.Checked = false;
								ShowDetail();
								if (isLimitConfigured)
								{
									isBYPassBudgetLimit();
									getconfigurationForCurrentMonth();
									GetCurrentconsumedPO();
									ShowBannerValue();
								}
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
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				isPOSession = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex8.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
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
				if (TabPurchaseOrder.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar("Deleting....");
						if (new PurchaseOrderDAL().Deleted(mobjModel))
						{
							try
							{
								objdall.SendSMS("SMS-PO-003;SMS-PO-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[19], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[20], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?SupplierName?=" + cboSupplier.Text + ";?PONo?=" + Conversions.ToString(mobjModel.po_no) + "", mobjModel.supplier_id);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
							int num = grdDtlRecords.Row;
							GetAllRecords();
							ShowDetail();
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
				grdDtlRecords.RootTable.Columns[8].Caption = "ST%";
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
				grdDtlRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[29].Visible = true;
				grdDtlRecords.RootTable.Columns[29].Position = 7;
				grdDtlRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[12].Visible = false;
				grdDtlRecords.RootTable.Columns[30].FormatString = "";
				grdDtlRecords.RootTable.Columns[30].Visible = false;
				grdDtlRecords.RootTable.Columns[31].Visible = false;
				grdDtlRecords.RootTable.Columns[27].Width = 150;
				grdDtlRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (Mode == 1)
				{
					grdDtlRecords.RootTable.Columns[13].Visible = false;
					grdDtlRecords.RootTable.Columns[14].Visible = false;
					grdDtlRecords.RootTable.Columns[15].Visible = false;
					grdDtlRecords.RootTable.Columns[16].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[13].Visible = true;
					grdDtlRecords.RootTable.Columns[14].Visible = true;
					grdDtlRecords.RootTable.Columns[15].Visible = true;
					grdDtlRecords.RootTable.Columns[16].Visible = true;
				}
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
				grdDtlRecords.RootTable.Columns[27].MaxLength = 150;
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
				grdDtlRecords.RootTable.Columns[29].Selectable = false;
				grdDtlRecords.RootTable.Columns[8].Selectable = true;
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[10].Selectable = true;
				grdDtlRecords.RootTable.Columns[4].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[16].Selectable = true;
				grdDtlRecords.RootTable.Columns[30].Selectable = false;
				grdDtlRecords.RootTable.Columns[20].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[27].Selectable = true;
				grdDtlRecords.RootTable.Columns[27].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
				grdDtlRecords.RootTable.Columns.Add("Delete", ColumnType.Text);
				grdDtlRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				try
				{
					grdDtlRecords.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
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
				grdDtlRecords.RootTable.Columns[28].Visible = false;
				grdDtlRecords.FilterMode = FilterMode.Automatic;
				grdDtlRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[19].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns["Delete"].FilterEditType = FilterEditType.NoEdit;
				grdDtlRecords.RootTable.Columns[20].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[27].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[13].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[15].FilterEditType = FilterEditType.TextBox;
				grdDtlRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[16].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[21].Width = 80;
				grdDtlRecords.RootTable.Columns[21].MaxLength = 8;
				grdDtlRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[22].Width = 80;
				grdDtlRecords.RootTable.Columns[22].MaxLength = 8;
				grdDtlRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].Width = 80;
				grdDtlRecords.RootTable.Columns[23].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[24].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[21].Selectable = true;
				grdDtlRecords.RootTable.Columns[22].Selectable = true;
				grdDtlRecords.RootTable.Columns[21].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[22].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[23].Visible = chkFOC.Checked;
				grdDtlRecords.RootTable.Columns[24].Visible = chkFOC.Checked;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[25].Visible = chkFOC.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[25].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[25].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[17].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[18].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[7].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[20].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				grdDtlRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[32].Selectable = true;
				grdDtlRecords.RootTable.Columns[32].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[32].Caption = "PT Amount";
				grdDtlRecords.RootTable.Columns[32].Position = 9;
				grdDtlRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[33].Selectable = true;
				grdDtlRecords.RootTable.Columns[33].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[33].Caption = "Total PT Amount";
				grdDtlRecords.RootTable.Columns[33].Position = 10;
				grdDtlRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.IsCostUser) ? true : false)
				{
					grdDtlRecords.RootTable.Columns[8].Visible = chkShowTaxDetails.Checked;
					grdDtlRecords.RootTable.Columns[32].Visible = chkShowTaxDetails.Checked;
					grdDtlRecords.RootTable.Columns[33].Visible = chkShowTaxDetails.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[8].Visible = false;
					grdDtlRecords.RootTable.Columns[32].Visible = false;
					grdDtlRecords.RootTable.Columns[33].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[32].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[32].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[33].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[32].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[33].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[34].Visible = false;
				grdDtlRecords.RootTable.Columns[20].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
				if (mobjControlList["AllowQtyEdit"] == null)
				{
					grdDtlRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
				}
				if (mobjControlList["AllowFOCDisc"] == null)
				{
					grdDtlRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[22].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[21].EditType = EditType.NoEdit;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[21].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[22].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(1).ToString())));
			txtRefNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
			cboSupplier.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
			dtpIssueDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
			dtpDeliveryDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
			txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), " ", grdAllRecords.GetValue(12).ToString()));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Max", TextCompare: false) == 0)
			{
				rdoMax.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Min", TextCompare: false) == 0)
			{
				rdoMin.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Avg Sale", TextCompare: false) == 0)
			{
				rdo_AvgSalesBase.CheckedChanged -= rdo_AvgSalesBase_CheckedChanged;
				rdo_AvgSalesBase.Checked = true;
				rdo_AvgSalesBase.CheckedChanged += rdo_AvgSalesBase_CheckedChanged;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "opt", TextCompare: false) == 0)
			{
				rdoOptimal.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "Sale", TextCompare: false) == 0)
			{
				rdo_Sale.CheckedChanged -= rdo_Sale_CheckedChanged;
				rdo_Sale.Checked = true;
				rdo_Sale.CheckedChanged += rdo_Sale_CheckedChanged;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "SpecialOrder", TextCompare: false) == 0)
			{
				rdo_Specialorder.CheckedChanged -= rdo_Specialorder_CheckedChanged;
				rdo_Specialorder.Checked = true;
				rdo_Specialorder.CheckedChanged += rdo_Specialorder_CheckedChanged;
			}
			else
			{
				rdo_None.Checked = true;
			}
			chkPOStatus.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(11).ToString(), "Open", TextCompare: false) == 0, false, true));
			txtPONo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			string userType = grdAllRecords.GetValue(14).ToString();
			DataTable dataSource = ((!chk_Munfacturer.Checked) ? new PurchaseOrderDAL().RetrieveRecord(intPkId, userType, group: false, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) : new PurchaseOrderDAL().RetrieveRecord(intPkId, userType, group: true, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			grdDtlRecords.DataSource = dataSource;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			gboxLevel.Enabled = false;
			if (grdDtlRecords.RecordCount > 0)
			{
				userType = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(userType.ToUpper(), grdAllRecords.GetRow().Cells[14].Value.ToString().ToUpper(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[14].Value.ToString(), string.Empty, TextCompare: false) != 0) ? true : false)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) == 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpIssueDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) != 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpIssueDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else
			{
				UiCtrlGridBar1.txtGridTitle.Text = "";
			}
			if (isLimitConfigured)
			{
				isBYPassBudgetLimit();
				getconfigurationForCurrentMonth();
				GetCurrentconsumedPO();
				ShowBannerValue();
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
		Hashtable hashtable = new Hashtable();
		try
		{
			switch (Report)
			{
			case 0:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
				{
					if (ChkProductRate.Checked)
					{
						hashtable.Add("ReportPath", "\\Purchase\\RptPOManufacturer.rpt");
					}
					else
					{
						hashtable.Add("ReportPath", "\\Purchase\\rptPoManufacturerwithrate.rpt");
					}
					hashtable.Add("@Flag", intFlag);
					hashtable.Add("@PoIds", grdAllRecords.GetValue(1).ToString());
					hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
					hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
					hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
					hashtable.Add("@shop_id", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				}
				else if (ChkProductRate.Checked)
				{
					hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrder.rpt");
					hashtable.Add("@Flag", intFlag);
					hashtable.Add("@PoIds", grdAllRecords.GetValue(1).ToString());
					hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
					hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
					hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
					hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
					hashtable.Add("@Shop_id", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				}
				else
				{
					hashtable.Add("ReportPath", "\\Purchase\\crptNewPurchaseOrder.rpt");
					hashtable.Add("@Flag", intFlag);
					hashtable.Add("@PoIds", grdAllRecords.GetValue(1).ToString());
					hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
					hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
					hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
					hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
					hashtable.Add("@Shop_id", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				}
				break;
			case 1:
				hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrderNew.rpt");
				hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("pos_Code", ModUtlVariables.gObjUserInfo.POSCode);
				hashtable.Add("mPos_Code", ModUtlVariables.gObjUserInfo.POSCode);
				hashtable.Add("TotalDiscount", dblTotalDiscount);
				hashtable.Add("TotalTax", dblTotalStAmount);
				if (ChkProductPicture.Checked)
				{
					hashtable.Add("IsEnablePics", true);
				}
				else
				{
					hashtable.Add("IsEnablePics", false);
				}
				hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				hashtable.Add("Shop_id", grdAllRecords.GetValue(0).ToString());
				hashtable.Add("usertype", grdAllRecords.GetValue(14).ToString());
				break;
			case 2:
				hashtable.Add("ReportPath", "\\Purchase\\rptPOReportNew.rpt");
				hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("@POID", Convert.ToInt32(grdAllRecords.GetValue(1).ToString()));
				hashtable.Add("@Shop_id", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				break;
			case 3:
				if (ChkProductRate.Checked)
				{
					hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrder3Inch.rpt");
				}
				else
				{
					hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrder3InchWithoutRate.rpt");
				}
				hashtable.Add("FlagPO", intFlag);
				hashtable.Add("PoIdsPO", grdAllRecords.GetValue(1).ToString());
				hashtable.Add("PointInPricePO", global::Utility.Utility.gintAmountRound);
				hashtable.Add("PointInQtyPO", global::Utility.Utility.gintQtyRound);
				hashtable.Add("ShopAddressPO", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("ShopIdPO", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				hashtable.Add("UserTypePO", grdAllRecords.GetValue(14).ToString());
				hashtable.Add("IsShowCurrentStock", chkCurrentStock.Checked);
				hashtable.Add("IsShowProductCode", chkItemCode.Checked);
				break;
			case 4:
				hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrderNewWitOutCost.rpt");
				hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("pos_Code", ModUtlVariables.gObjUserInfo.POSCode);
				hashtable.Add("mPos_Code", ModUtlVariables.gObjUserInfo.POSCode);
				if (ChkProductPicture.Checked)
				{
					hashtable.Add("IsEnablePics", true);
				}
				else
				{
					hashtable.Add("IsEnablePics", false);
				}
				hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				hashtable.Add("Shop_id", grdAllRecords.GetValue(0).ToString());
				hashtable.Add("usertype", grdAllRecords.GetValue(14).ToString());
				break;
			case 5:
				hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrderWithAttr.rpt");
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
				hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("IsShowRate", ChkProductRate.Checked);
				if (File.Exists(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ".JPG"))
				{
					hashtable.Add("LogoPath", ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ".jpg");
				}
				else
				{
					hashtable.Add("logoPath", ModUtlVariables.gstrReportPath + "\\Sales Reports\\Sales Invoices\\Logo.jpg");
				}
				hashtable.Add("@PoIds", grdAllRecords.GetValue(1).ToString());
				hashtable.Add("@Shop_id", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				break;
			case 6:
				hashtable.Add("ReportPath", "\\Purchase\\PODiscountReport.rpt");
				hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("@POID", Convert.ToInt32(grdAllRecords.GetValue(1).ToString()));
				hashtable.Add("@Shopid", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				hashtable.Add("@usertype", grdAllRecords.GetValue(14).ToString());
				hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				break;
			}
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
			if (Report != 3)
			{
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			}
			if (Report == 3)
			{
				if (ChkProductRate.Checked)
				{
					string text = grdAllRecords.GetValue(1).ToString();
					ModUtlVariables.whatsappmessage = "Receipt#: " + text;
					ModUtlVariables.WhatsappreceiptFileName = text;
					string supplierId = Conversions.ToString(cboSupplier.SelectedValue);
					SupplierDAL supplierDAL = new SupplierDAL();
					ModUtlVariables.phoneNumber = supplierDAL.GetPhoneNumber(supplierId);
					ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
					reportViewerFor.Print = false;
					reportViewerFor.paramlist = hashtable;
					reportViewerFor.InvoiceType = "PurchaseOrder3Inch";
					reportViewerFor.ShowDialog();
					reportViewerFor.HideDetail = false;
					reportViewerFor.Dispose();
				}
				else
				{
					string text2 = grdAllRecords.GetValue(1).ToString();
					ModUtlVariables.whatsappmessage = "Receipt#: " + text2;
					ModUtlVariables.WhatsappreceiptFileName = text2;
					string supplierId2 = Conversions.ToString(cboSupplier.SelectedValue);
					SupplierDAL supplierDAL2 = new SupplierDAL();
					ModUtlVariables.phoneNumber = supplierDAL2.GetPhoneNumber(supplierId2);
					ReportViewerFor2005 reportViewerFor2 = new ReportViewerFor2005();
					reportViewerFor2.Print = false;
					reportViewerFor2.paramlist = hashtable;
					reportViewerFor2.InvoiceType = "PurchaseOrder3InchWithoutRate";
					reportViewerFor2.ShowDialog();
					reportViewerFor2.HideDetail = false;
					reportViewerFor2.Dispose();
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

	private void proPOPrint()
	{
		DALReports dALReports = new DALReports();
		string[] array = new string[16];
		double[] array2 = new double[16];
		checked
		{
			try
			{
				string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
				string strSql = "DELETE FROM tblTempPOPic Where pos_Code ='" + pOSCode + "'";
				dALReports.ExecuteQuery(strSql);
				strSql = "Select count(*) as Design From (SELECT DISTINCT  tblDefProducts.product_Code as Design";
				strSql += " FROM tblProductItem INNER JOIN";
				strSql += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				strSql += " tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id";
				strSql = strSql + " Where (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(Conversion.Val(grdAllRecords.GetValue(1).ToString())) + ")";
				strSql = strSql + " and  (tblPurchaseOrderDetail.usertype = '" + grdAllRecords.GetValue(14).ToString() + "')";
				strSql = strSql + " and  (tblPurchaseOrderDetail.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ")";
				strSql += ") as DT";
				int num = default(int);
				using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null))
				{
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Design"]));
						}
					}
				}
				if (ChkProductPicture.Checked)
				{
					string txt = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\") : (Application.StartupPath + "Images\\products\\"));
					txt = funFilterReserveText(txt);
					strSql = "SELECT DISTINCT  tblDefProducts.Product_number,  '" + txt + "'+ tblDefProducts.Product_Thumbnail as Pic";
					strSql += " FROM tblProductItem INNER JOIN";
					strSql += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
					strSql += " tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id";
					strSql = strSql + " Where (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(Conversion.Val(grdAllRecords.GetValue(1).ToString())) + ")";
					strSql = strSql + " and  (tblPurchaseOrderDetail.usertype = '" + grdAllRecords.GetValue(14).ToString() + "')";
					using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null);
					DataTable dataTable = new DataTable();
					DataColumn column = new DataColumn("Pic", typeof(Image));
					DataColumn column2 = new DataColumn("Product");
					dataTable.Columns.Add(column);
					dataTable.Columns.Add(column2);
					if (sqlDataReader2.HasRows)
					{
						while (sqlDataReader2.Read())
						{
							DataRow dataRow = dataTable.NewRow();
							if (File.Exists(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2["Pic"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader2["Pic"])))))
							{
								dataRow["Pic"] = Image.FromFile(sqlDataReader2["Pic"].ToString());
							}
							dataRow["Product"] = RuntimeHelpers.GetObjectValue(sqlDataReader2["Product_number"]);
							dataTable.Rows.Add(dataRow);
						}
					}
					foreach (DataRow row in dataTable.Rows)
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pic"])))
						{
							SqlParameter[] array3 = new SqlParameter[3]
							{
								new SqlParameter("@Code", SqlDbType.Text),
								new SqlParameter("@Pic", SqlDbType.Image),
								new SqlParameter("@POSCode", SqlDbType.Text)
							};
							array3[0].Value = RuntimeHelpers.GetObjectValue(row["Product"]);
							array3[1].Value = BMPToBytes((Image)row["Pic"]);
							array3[2].Value = pOSCode;
							strSql = "INSERT INTO tblTempPOPic (Product_Code,Product_Pic,Pos_Code) VALUES(@Code,@Pic,@POSCode)";
							dALReports.ExecuteQuery(strSql, "", array3);
						}
						else
						{
							SqlParameter[] array4 = new SqlParameter[2]
							{
								new SqlParameter("@Code", SqlDbType.Text),
								new SqlParameter("@POSCode", SqlDbType.Text)
							};
							array4[0].Value = RuntimeHelpers.GetObjectValue(row["Product"]);
							array4[1].Value = pOSCode;
							strSql = "INSERT INTO tblTempPOPic (Product_Code,Pos_Code) VALUES(@Code,@POSCode)";
							dALReports.ExecuteQuery(strSql, "", array4);
						}
					}
				}
				strSql = "SELECT     field_name, field_code, phone1, mobile, address, Contact_Person, Supplier_NTN ";
				strSql = strSql + " FROM         tblDefSuppliers WHERE     (supplier_id = " + grdAllRecords.GetValue(5).ToString() + ")";
				string txt2 = default(string);
				string txt3 = default(string);
				string txt4 = default(string);
				string txt5 = default(string);
				string txt6 = default(string);
				string txt7 = default(string);
				using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null))
				{
					if (sqlDataReader3.HasRows)
					{
						while (sqlDataReader3.Read())
						{
							txt2 = sqlDataReader3["field_code"].ToString();
							txt3 = sqlDataReader3["field_name"].ToString();
							txt4 = sqlDataReader3["phone1"].ToString();
							txt5 = sqlDataReader3["address"].ToString();
							txt6 = sqlDataReader3["Contact_Person"].ToString();
							txt7 = sqlDataReader3["Supplier_NTN"].ToString();
						}
					}
				}
				int num2 = 0;
				int num3;
				int num4;
				do
				{
					array[num2] = "Null";
					array2[num2] = 0.0;
					num2++;
					num3 = num2;
					num4 = 14;
				}
				while (num3 <= num4);
				strSql = "SELECT DISTINCT tblDefSizes.field_Name, tblDefSizes.field_code FROM          tblPurchaseOrderDetail INNER JOIN  tblProductItem ON tblPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_ID INNER JOIN";
				strSql = strSql + "  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE     (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(Conversion.Val(grdAllRecords.GetValue(1).ToString())) + " ) ";
				strSql = strSql + " and Shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				strSql = strSql + "and (tblPurchaseOrderDetail.usertype = '" + grdAllRecords.GetValue(14).ToString() + "')";
				strSql += " ORDER BY tblDefSizes.field_Code";
				DataTable dataTable2 = dALReports.GetDataTable(strSql.ToString());
				if (dataTable2.Rows.Count != 0)
				{
					if (dataTable2.Rows.Count > 12)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSizesCntShdBeLess"));
						return;
					}
					int num5 = dataTable2.Rows.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						array[num6] = dataTable2.Rows[num6][0].ToString();
						num6++;
					}
				}
				strSql = "truncate table tblTempPO";
				dALReports.ExecuteQuery(strSql);
				int num8 = (chkProductPrice.Checked ? 1 : 0);
				double num9 = 0.0;
				bool flag = false;
				string text = "yyyy/MM/dd";
				string text2 = "";
				DataTable dataTable3 = (DataTable)grdDtlRecords.DataSource;
				dataTable3.AcceptChanges();
				DataTable dataTable4 = new DataTable();
				dataTable4 = dataTable3.Copy();
				dataTable4.Columns.Add("ProdCode", typeof(string));
				int length = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length").ToString()));
				dblTotalDiscount = 0.0;
				dblTotalStAmount = 0.0;
				int num10 = dataTable3.Rows.Count - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					dataTable4.Rows[num11]["ProdCode"] = Strings.Left(dataTable3.Rows[num11][2].ToString(), length);
					object left = dblTotalDiscount;
					Type typeFromHandle = typeof(Math);
					object[] array5 = new object[2];
					object[] array6 = array5;
					DataRow dataRow3 = dataTable3.Rows[num11];
					DataRow dataRow4 = dataRow3;
					EnumDtlGridPO columnIndex = EnumDtlGridPO.DiscTotal;
					unchecked
					{
						array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[(int)columnIndex]);
						array5[1] = global::Utility.Utility.gintAmountRound;
						object[] array7 = array5;
						object[] arguments = array7;
						bool[] array8 = new bool[2] { true, true };
						object right = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array8);
						if (array8[0])
						{
							dataRow3[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array7[0]);
						}
						if (array8[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[1]), typeof(int));
						}
						dblTotalDiscount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left, right));
						object left2 = dblTotalStAmount;
						Type typeFromHandle2 = typeof(Math);
						array7 = new object[2];
						object[] array9 = array7;
						dataRow3 = dataTable3.Rows[num11];
						DataRow dataRow5 = dataRow3;
						columnIndex = EnumDtlGridPO.Total_ST_Amt;
						array9[0] = RuntimeHelpers.GetObjectValue(dataRow5[(int)columnIndex]);
						array7[1] = global::Utility.Utility.gintAmountRound;
						array5 = array7;
						object[] arguments2 = array5;
						array8 = new bool[2] { true, true };
						object right2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array8);
						if (array8[0])
						{
							dataRow3[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array5[0]);
						}
						if (array8[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
						}
						dblTotalStAmount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left2, right2));
					}
					num11++;
				}
				DataView defaultView = dataTable4.DefaultView;
				defaultView.Sort = dataTable4.Columns["ProdCode"].ColumnName + " Asc, " + dataTable4.Columns[5].ColumnName + " Asc, " + dataTable4.Columns[4].ColumnName + " Asc";
				dataTable4 = defaultView.ToTable();
				int num13 = 0;
				string text3 = default(string);
				string text4 = default(string);
				double num14 = default(double);
				double num15 = default(double);
				foreach (DataRow row2 in dataTable4.Rows)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Supplier ID] = ", row2[31])));
					if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
					{
						text2 = filterDataFromDataTable[0]["Supplier Code"].ToString();
					}
					if (num13 == 0)
					{
						length = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length").ToString()));
						text3 = Strings.Left(row2[2].ToString(), length);
						text4 = row2[5].ToString();
					}
					num13++;
					flag = false;
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(row2[2].ToString(), length), text3, TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[5].ToString(), text4, TextCompare: false) == 0))
					{
						text3 = Strings.Left(row2[2].ToString(), length);
						text4 = row2[5].ToString();
						num14 = Conversions.ToDouble(row2[7].ToString());
						num15 = Conversions.ToDouble(Interaction.IIf(Conversion.Val(row2[17].ToString()) == 0.0, 0, row2[17].ToString()));
						int num16 = 0;
						int num17;
						do
						{
							string right3 = row2[4].ToString();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num16]), right3, TextCompare: false) == 0)
							{
								array2[num16] = Conversions.ToDouble(row2[19].ToString());
								break;
							}
							num16++;
							num17 = num16;
							num4 = 14;
						}
						while (num17 <= num4);
						num9 += Conversion.Val(row2[19].ToString());
						continue;
					}
					text3 = Strings.Left(dataTable4.Rows[dataTable4.Rows.IndexOf(row2) - 1][2].ToString(), length);
					text4 = dataTable4.Rows[dataTable4.Rows.IndexOf(row2) - 1][5].ToString();
					strSql = "INSERT INTO tblTempPO";
					strSql += " (Po_Number, PO_date, Delivery_date, Destination_address,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Design, Article_Code,";
					strSql += " Color_Name, Article_FP, Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,";
					strSql += " S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal, Payment_Terms,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,pos_Code)";
					strSql = strSql + " VALUES     (" + txtPONo.Text + ",'" + dtpIssueDate.Value.ToString("yyyy-MM-dd") + "','" + dtpDeliveryDate.Value.ToString("yyyy-MM-dd") + "' ,'" + funFilterReserveText(txtAddress.Text) + "'";
					strSql = strSql + " ,'" + funFilterReserveText(txt2) + "' , '" + funFilterReserveText(txt3) + "', '" + funFilterReserveText(txt6) + "', '" + funFilterReserveText(txt7) + "', '" + funFilterReserveText(txt5) + "','" + funFilterReserveText(txt4) + "'," + Conversions.ToString(num) + "";
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + " ,'", funFilterReserveText(text3)), "','"), funFilterReserveText(text4)), "',"), Conversions.ToString(num14)), ","), Conversions.ToString(num15)), ",'"), funFilterReserveText(array[0])), "',"), Interaction.IIf(Information.IsDBNull(array2[0]), 0, array2[0])), ",'"), funFilterReserveText(array[1])), "',"), Interaction.IIf(Information.IsDBNull(array2[1]), 0, array2[1])), ",'"), funFilterReserveText(array[2])), "'"));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strSql + " ,", Interaction.IIf(Information.IsDBNull(array2[2]), 0, array2[2])), ",'"), funFilterReserveText(array[3])), "',"), Interaction.IIf(Information.IsDBNull(array2[3]), 0, array2[3])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[4])), "',"), Interaction.IIf(Information.IsDBNull(array2[4]), 0, array2[4])), ",'"), funFilterReserveText(array[5])), "',"), Interaction.IIf(Information.IsDBNull(array2[5]), 0, array2[5])), ",'"), funFilterReserveText(array[6])), "',"), Interaction.IIf(Information.IsDBNull(array2[6]), 0, array2[6])), ",'"), funFilterReserveText(array[7])), "',"), Interaction.IIf(Information.IsDBNull(array2[7]), 0, array2[7])), ",'"), funFilterReserveText(array[8])), "',"), Interaction.IIf(Information.IsDBNull(array2[8]), 0, array2[8])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[9])), "',"), Interaction.IIf(Information.IsDBNull(array2[9]), 0, array2[9])), ",'"), funFilterReserveText(array[10])), "',"), Interaction.IIf(Information.IsDBNull(array2[10]), 0, array2[10])), ",'"), funFilterReserveText(array[11])), "',"), Interaction.IIf(Information.IsDBNull(array2[11]), 0, array2[11])), ",'"), funFilterReserveText(array[12])), "',"), Interaction.IIf(Information.IsDBNull(array2[12]), 0, array2[12])), ",'"), funFilterReserveText(array[13])), "',"), Interaction.IIf(Information.IsDBNull(array2[13]), 0, array2[13])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[14])), "',"), Interaction.IIf(Information.IsDBNull(array2[14]), 0, array2[14])), ","), num9), " ,'', '"), dataTable4.Rows[dataTable4.Rows.IndexOf(row2) - 1][30].ToString()), "',"), dataTable4.Rows[dataTable4.Rows.IndexOf(row2) - 1][17].ToString()), ","), num8), ", '"), funFilterReserveText(txtRefNo.Text)), "','"), pOSCode), "' )"));
					dALReports.ExecuteQuery(strSql);
					text3 = Strings.Left(row2[2].ToString(), length);
					text4 = row2[5].ToString();
					num14 = Conversions.ToDouble(row2[7].ToString());
					num15 = Conversions.ToDouble(Interaction.IIf(Conversion.Val(row2[17].ToString()) == 0.0, 0, row2[17].ToString()));
					num9 = 0.0;
					int num18 = 0;
					int num19;
					do
					{
						array2[num18] = 0.0;
						num18++;
						num19 = num18;
						num4 = 14;
					}
					while (num19 <= num4);
					int num20 = 0;
					int num21;
					do
					{
						string right3 = row2[4].ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num20]), right3, TextCompare: false) == 0)
						{
							array2[num20] = Conversions.ToDouble(row2[19].ToString());
							break;
						}
						num20++;
						num21 = num20;
						num4 = 14;
					}
					while (num21 <= num4);
					num9 += Conversion.Val(row2[19].ToString());
				}
				if (!flag)
				{
					strSql = "INSERT INTO tblTempPO";
					strSql += " (Po_Number, PO_date, Delivery_date, Destination_address,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Design, Article_Code,";
					strSql += " Color_Name, Article_FP, Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,";
					strSql += " S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal, Payment_Terms,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,pos_Code)";
					strSql = strSql + " VALUES     (" + txtPONo.Text + ",'" + dtpIssueDate.Value.ToString("yyyy-MM-dd") + "','" + dtpDeliveryDate.Value.ToString("yyyy-MM-dd") + "' ,'" + funFilterReserveText(txtAddress.Text) + "'";
					strSql = strSql + " ,'" + funFilterReserveText(txt2) + "' , '" + funFilterReserveText(txt3) + "', '" + funFilterReserveText(txt6) + "', '" + funFilterReserveText(txt7) + "', '" + funFilterReserveText(txt5) + "','" + funFilterReserveText(txt4) + "'," + Conversions.ToString(num) + "";
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + " ,'", funFilterReserveText(text3)), "','"), funFilterReserveText(text4)), "',"), Conversions.ToString(num14)), ","), Conversions.ToString(num15)), ",'"), funFilterReserveText(array[0])), "',"), Interaction.IIf(Information.IsDBNull(array2[0]), 0, array2[0])), ",'"), funFilterReserveText(array[1])), "',"), Interaction.IIf(Information.IsDBNull(array2[1]), 0, array2[1])), ",'"), funFilterReserveText(array[2])), "'"));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strSql + " ,", Interaction.IIf(Information.IsDBNull(array2[2]), 0, array2[2])), ",'"), funFilterReserveText(array[3])), "',"), Interaction.IIf(Information.IsDBNull(array2[3]), 0, array2[3])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[4])), "',"), Interaction.IIf(Information.IsDBNull(array2[4]), 0, array2[4])), ",'"), funFilterReserveText(array[5])), "',"), Interaction.IIf(Information.IsDBNull(array2[5]), 0, array2[5])), ",'"), funFilterReserveText(array[6])), "',"), Interaction.IIf(Information.IsDBNull(array2[6]), 0, array2[6])), ",'"), funFilterReserveText(array[7])), "',"), Interaction.IIf(Information.IsDBNull(array2[7]), 0, array2[7])), ",'"), funFilterReserveText(array[8])), "',"), Interaction.IIf(Information.IsDBNull(array2[8]), 0, array2[8])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[9])), "',"), Interaction.IIf(Information.IsDBNull(array2[9]), 0, array2[9])), ",'"), funFilterReserveText(array[10])), "',"), Interaction.IIf(Information.IsDBNull(array2[10]), 0, array2[10])), ",'"), funFilterReserveText(array[11])), "',"), Interaction.IIf(Information.IsDBNull(array2[11]), 0, array2[11])), ",'"), funFilterReserveText(array[12])), "',"), Interaction.IIf(Information.IsDBNull(array2[12]), 0, array2[12])), ",'"), funFilterReserveText(array[13])), "',"), Interaction.IIf(Information.IsDBNull(array2[13]), 0, array2[13])), ","));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " '", funFilterReserveText(array[14])), "',"), Interaction.IIf(Information.IsDBNull(array2[14]), 0, array2[14])), ","), num9), " ,'', '"), dataTable4.Rows[dataTable4.Rows.Count - 1][30].ToString()), "',"), dataTable4.Rows[dataTable4.Rows.Count - 1][17].ToString()), ","), num8), ", '"), funFilterReserveText(txtRefNo.Text)), "','"), pOSCode), "' )"));
					dALReports.ExecuteQuery(strSql);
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

	private void proPOPrint_NEW()
	{
		DALReports dALReports = new DALReports();
		try
		{
			string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
			string strSql = "DELETE FROM tblTempPOPic ";
			dALReports.ExecuteQuery(strSql);
			if (!ChkProductPicture.Checked)
			{
				return;
			}
			string txt = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\") : (Application.StartupPath + "Images\\products\\"));
			txt = funFilterReserveText(txt);
			strSql = " SELECT DISTINCT  tblDefProducts.Product_number,  '" + txt + "'+ tblDefProducts.Product_Thumbnail as Pic ";
			strSql += " FROM tblProductItem INNER JOIN ";
			strSql += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ";
			strSql += " tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id ";
			strSql = strSql + " Where (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(Conversion.Val(grdAllRecords.GetValue(1).ToString())) + ") ";
			strSql = strSql + " and  (tblPurchaseOrderDetail.usertype = '" + grdAllRecords.GetValue(14).ToString() + "')";
			strSql = strSql + " and  (tblPurchaseOrderDetail.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ")";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null);
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("Pic", typeof(Image));
			DataColumn column2 = new DataColumn("Product");
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DataRow dataRow = dataTable.NewRow();
					if (File.Exists(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])))))
					{
						dataRow["Pic"] = Image.FromFile(sqlDataReader["Pic"].ToString());
					}
					dataRow["Product"] = RuntimeHelpers.GetObjectValue(sqlDataReader["Product_number"]);
					dataTable.Rows.Add(dataRow);
				}
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pic"])))
				{
					SqlParameter[] array = new SqlParameter[3]
					{
						new SqlParameter("@Code", SqlDbType.Text),
						new SqlParameter("@Pic", SqlDbType.Image),
						new SqlParameter("@POSCode", SqlDbType.Text)
					};
					array[0].Value = RuntimeHelpers.GetObjectValue(row["Product"]);
					array[1].Value = BMPToBytes((Image)row["Pic"]);
					array[2].Value = pOSCode;
					strSql = "INSERT INTO tblTempPOPic (Product_Code,Product_Pic,Pos_Code) VALUES(@Code,@Pic,@POSCode)";
					dALReports.ExecuteQuery(strSql, "", array);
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

	public byte[] BMPToBytes(Image bmp)
	{
		checked
		{
			byte[] result = default(byte[]);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				bmp.Save(memoryStream, ImageFormat.Bmp);
				byte[] array = new byte[(int)(memoryStream.Length - 1) + 1];
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				result = array;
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
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void ApplyScreenCustomization()
	{
		try
		{
			string commandText = "SELECT    tblDefScreenCustomization.ControlName  FROM     tblDefScreenCustomization INNER JOIN tblSecurityForm ON   tblDefScreenCustomization.FormID= tblSecurityForm.Form_ID   WHERE tblSecurityForm.FORM_NAME_new='" + Name + "'  AND tblDefScreenCustomization.Hidden=1";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "btnPrintPOWithOutCost", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "POReport3Inch", TextCompare: false) != 0)))
			{
				text = "btnPrintPO";
			}
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmPurchaseOrder_FormClosed(object sender, FormClosedEventArgs e)
	{
		timerForHolding.Stop();
		timerForHolding.Enabled = false;
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmPurchaseOrder_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmDefPurchaseOrder_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefPurchaseOrder_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				chkProductPrice.Text = "Retail Price";
				ChkProductRate.Text = "Cost Price";
				ChkProductPicture.Text = "Product Pic";
				chkCurrentStock.Checked = true;
				chkItemCode.Checked = true;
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
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			UiCtrlScreenLock1.Visible = false;
			ApplyScreenCustomization();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			TempFileMaster = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileMaster.xml";
			TempFileDetail = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileDetail.xml";
			EditableRatePo = Conversions.ToBoolean(Interaction.IIf(mobjControlList["Editable Rate Of PO"] == null, false, true));
			SetButtonImages();
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
			lstShopExclude.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopExclude);
			CheckLimitConfiguration();
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				string text;
				try
				{
					text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("AvgSalesBaseInv"), "f");
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					text = "";
					ProjectData.ClearProjectError();
				}
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					if ((checked(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.Substring(text.Length - 5), systemConfigurationValue.Substring(systemConfigurationValue.Length - 5), TextCompare: false)) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.Substring(0, 1), "1", TextCompare: false) == 0) ? true : false)
					{
						rdo_AvgSalesBase.Enabled = true;
					}
					else
					{
						rdo_AvgSalesBase.Enabled = false;
					}
				}
				else
				{
					rdo_AvgSalesBase.Enabled = false;
				}
			}
			ReSetControls();
			lblCode.Font = new Font(lblCode.Font, FontStyle.Bold);
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			chkProductDetail_CheckedChanged(null, null);
			UiCtrlAddSupplier1.SupplierCombo = cboSupplier;
			GetAllRecords();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				chk_Munfacturer.Visible = true;
			}
			else
			{
				chk_Munfacturer.Visible = false;
			}
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("TimeStampForAutoSave"), out time);
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			UiCtrlGridBar2.txtGridTitle.Text = "Purchase Order";
			chkFOC.Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Is_Show_Foc"));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.IsCostUser) ? true : false)
			{
				chkShowTaxDetails.Visible = true;
				chkShowTaxDetails.Checked = false;
			}
			else
			{
				chkShowTaxDetails.Visible = false;
			}
			if (mobjControlList["LoadProductsSuppWise"] == null)
			{
				btn_Supp_Wise_Load_Products.Visible = false;
			}
			else
			{
				btn_Supp_Wise_Load_Products.Visible = true;
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefPurchaseOrder_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				((MDIParent1)MdiParent).ddlShop.Visible = true;
				((MDIParent1)MdiParent).ddlShop.Focus();
			}
			FillTempPO();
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
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowDetail();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			CurrentFile = "";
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 13)
			{
				PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.GridEX.GetRow().Cells[11].Text, "Open", TextCompare: false) == 0, 2, 1));
				purchaseOrderDAL.ChangePOStatus(Conversions.ToInteger(e.Column.GridEX.GetRow().Cells[1].Value), Conversions.ToString(objectValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, grdAllRecords.GetRow().Cells[14].Text.ToString());
				GetAllRecords();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOStatusChanged"));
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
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
			else if (e.Alt & (e.KeyCode == Keys.H))
			{
				if (btnHold.Enabled & grpHolding.Visible)
				{
					btnHold_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			else if ((e.Alt & (e.KeyCode == Keys.T)) && (btnHIRetrieve.Enabled & grpHolding.Visible))
			{
				btnHIRetrieve_Click(RuntimeHelpers.GetObjectValue(sender), e);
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
			if (new PurchaseOrderDAL().IsBlockedforPO(uiCtrlProductCode.ProductItemID))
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

	private double Calculate_GridDiscount(double Rate, double Qty, double DiscPer, double DiscVal, double FOC)
	{
		if (FOC > 0.0)
		{
			return (Rate - Rate * DiscPer / 100.0 - DiscVal) * Qty / Qty + FOC;
		}
		return Rate - Rate * DiscPer / 100.0 - DiscVal;
	}

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		grdDtlRecords.GetRow().Cells[19].Value = Conversion.Val(grdDtlRecords.GetRow().Cells[19].Text.Replace(",", ""));
		if ((e.Column.Index == 21) | (e.Column.Index == 22))
		{
			grdDtlRecords.SetValue(23, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(22), grdDtlRecords.GetValue(21)));
			grdDtlRecords.SetValue(24, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(23), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(29), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(29)))), grdDtlRecords.GetValue(19)));
		}
		else if (e.Column.Index == 19)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				DataRow vendorCostInfo = new PurchaseOrderDAL().GetVendorCostInfo(Conversions.ToInteger(grdDtlRecords.GetValue(1)), Conversions.ToDouble(grdDtlRecords.GetValue(19)));
				double num = default(double);
				if (vendorCostInfo != null && Conversion.Val(RuntimeHelpers.GetObjectValue(vendorCostInfo["PurchasQty"])) > 0.0)
				{
					num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(29)), vendorCostInfo["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(29)), vendorCostInfo["PurchasQty"]) }, null, null, null), TextCompare: false), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(19), grdDtlRecords.GetValue(29)), vendorCostInfo["PurchasQty"])), vendorCostInfo["FOC"]));
				}
				grdDtlRecords.SetValue(22, num);
				grdDtlRecords.SetValue(23, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(22), grdDtlRecords.GetValue(21)));
			}
			grdDtlRecords.SetValue(24, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(23), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(29), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(29)))), grdDtlRecords.GetValue(19)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(33)), grdDtlRecords.GetValue(11)));
			}
			else
			{
				grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(11)));
			}
		}
		else if (e.Column.Index == 33)
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(33), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(24), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(24))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(23), grdDtlRecords.GetValue(26)))));
				}
				else
				{
					grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(33), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(24), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(24)))));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), grdDtlRecords.GetValue(32)), 0, TextCompare: false), 1, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), grdDtlRecords.GetValue(32)))), 100));
				}
				else
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(7), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7)))));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(33), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(24), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(24)))));
				ProjectData.ClearProjectError();
			}
		}
		else if (e.Column.Index == 8)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(19))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
		}
		else if (e.Column.Index == 32)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), true, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), grdDtlRecords.GetValue(32)), 0, TextCompare: false))
				{
					grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), grdDtlRecords.GetValue(32))), 100));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Sales tax amount should be less than product price");
				}
			}
			else
			{
				grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), 100), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(7), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7)))));
			}
		}
		else if ((e.Column.Index == 9) | (e.Column.Index == 10))
		{
			double num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(9)), 100)));
			double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num2));
			double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num3), grdDtlRecords.GetValue(19)));
			grdDtlRecords.SetValue(11, num4);
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(33)), grdDtlRecords.GetValue(11)));
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(19), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
			double num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(9)), 100)));
			double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num2));
			double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), num3), grdDtlRecords.GetValue(19)));
			grdDtlRecords.SetValue(11, num4);
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(33)), grdDtlRecords.GetValue(11)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), true, TextCompare: false))
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(17), grdDtlRecords.GetValue(29)), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)))));
			}
			else
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(19), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(19))))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(8), 100)));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				grdDtlRecords.SetValue(33, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), grdDtlRecords.GetValue(24)));
			}
			else
			{
				grdDtlRecords.SetValue(33, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), grdDtlRecords.GetValue(19)));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			grdDtlRecords.SetValue(33, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), grdDtlRecords.GetValue(19)));
			ProjectData.ClearProjectError();
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(33)), grdDtlRecords.GetValue(11)));
		}
		else
		{
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(19)), grdDtlRecords.GetValue(11)));
		}
		grdDtlRecords.SetValue(26, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(24), grdDtlRecords.GetValue(29)));
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(26), 0, TextCompare: false))
		{
			grdDtlRecords.SetValue(25, 0);
		}
		else
		{
			grdDtlRecords.SetValue(25, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(20), grdDtlRecords.GetValue(26)));
		}
		grdDtlRecords.Refresh();
		grdDtlRecords.UpdateData();
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Mode == 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(11), "Close", TextCompare: false))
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
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)) & (e.Column.Index != 27))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			if (grdDtlRecords.GetValue(27).ToString().Length > 150)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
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

	private void btnReports_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval").ToString(), "True", TextCompare: false) == 0 && mobjControlList["ApprovedPOPrint"] == null && !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), "Pending", grdAllRecords.GetValue(16).ToString()), "Approved", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You are not allowed to print this record because this purchase order is not approved yet");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintPO.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(btnPrintPO, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintPONew.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(btnPrintPONew, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), rptPONew.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(rptPONew, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), POReport3Inch.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(POReport3Inch, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintPOWithOutCost.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(btnPrintPOWithOutCost, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintPOWithAttribute.Name, TextCompare: false) == 0)
			{
				rptPONew_Click1(btnPrintPOWithAttribute, null);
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

	private void rptPONew_Click1(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval").ToString(), "True", TextCompare: false) == 0 && mobjControlList["ApprovedPOPrint"] == null && !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), "Pending", grdAllRecords.GetValue(16).ToString()), "Approved", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You are not allowed to print this record because this purchase order is not approved yet");
				return;
			}
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintPO.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					int intFlag = ((!Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString())) ? 1 : 0);
					FunAddReportPramaters(intFlag, 0);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintPONew.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					proPOPrint();
					proPOPrint_NEW();
					FunAddReportPramaters(0, 1);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptPONew.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					proPOPrint_NEW();
					FunAddReportPramaters(2, 2);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, POReport3Inch.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					int intFlag = ((!Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString())) ? 1 : 0);
					FunAddReportPramaters(intFlag, 3);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintPOWithOutCost.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					proPOPrint();
					proPOPrint_NEW();
					FunAddReportPramaters(4, 4);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintPOWithAttribute.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					FunAddReportPramaters(2, 5);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintPODiscount.Name, TextCompare: false) == 0)
			{
				if (btnNew.Enabled)
				{
					FunAddReportPramaters(2, 6);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, POReport3Inch.Name, TextCompare: false) != 0)
			{
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = "Purchase Order Printing";
				rptViewer2.Show();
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

	private void TabPurchaseOrder_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseOrder.SelectedIndex == 1)
			{
				if (TabPurchaseOrder.SelectedIndex == 1)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				GetAllRecords();
			}
			else if (grdAllRecords.RecordCount > 0)
			{
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					ShowDetail();
				}
				else
				{
					ReSetControls();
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

	private void TabPurchaseOrder_MouseDown(object sender, MouseEventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				Mode = 0;
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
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
				if (!rdo_Specialorder.Checked)
				{
					dataTable = (DataTable)grdDtlRecords.DataSource;
					dataTable.AcceptChanges();
				}
				else if (rdo_Specialorder.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblhidden.Text, "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No data found");
						rdoMin.Checked = true;
						return;
					}
					dataTable = GetspecialOrderdetail();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0) ";
					}
					else
					{
						dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
					}
					grdDtlRecords.DataSource = null;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						dataTable = new PurchaseOrderDAL().ApplyVendorCost(dataTable);
					}
					grdDtlRecords.DataSource = dataTable;
					grdDtlRecords.RetrieveStructure();
					ApplyDetailGridSettings();
					return;
				}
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
			DataTable dataTable2;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btn_GenerateOrder.Name, TextCompare: false) == 0 && blnAllShopInv) ? true : false)
			{
				pnlShopSelection.Visible = false;
				dataTable2 = GetPoDetailForAllShops(dataTable, isLoadProductEnable);
			}
			else
			{
				dataTable2 = GetPoDetail(dataTable, isLoadProductEnable);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable2 = new PurchaseOrderDAL().ApplyVendorCost(dataTable2);
			}
			grdDtlRecords.DataSource = dataTable2;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) == 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpIssueDate.Value.ToString("dd-MM-yyyy") + " ";
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlGridBar1.txtGridTitle.Text, "", TextCompare: false) != 0 && rdo_Sale.Checked) ? true : false)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "PURCHASE ORDER FOR \" " + cboSupplier.Text + " \" ON " + dtpIssueDate.Value.ToString("dd-MM-yyyy") + " ";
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
				frmProductPurchaseHistory2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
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
				GridEXGroup gridEXGroup = new GridEXGroup(grdDtlRecords.RootTable.Columns[28]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdDtlRecords.RootTable.Groups.Add(gridEXGroup);
				grdDtlRecords.RootTable.Columns[28].HideWhenGrouped = InheritableBoolean.True;
			}
			else
			{
				grdDtlRecords.RootTable.Groups.Clear();
				grdDtlRecords.RootTable.Columns[28].Visible = false;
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

	private DataTable GetPoDetail(DataTable dt, bool isLoadProduct, bool isPOSession = false)
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new PurchaseOrderDAL().GetProductInformation(Group: true) : new PurchaseOrderDAL().GetProductInformation(Group: false));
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
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new PurchaseOrderDAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new PurchaseOrderDAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			if (rdo_AvgSalesBase.Checked)
			{
				dataTable4 = new PurchaseOrderDAL().GetAvgSalesBaseQty("tblDefProductPrice.end_date Is Null", SalesDays, todate, InventoryDays);
			}
			DataTable weightedProductPrice = new PurchaseOrderDAL().GetWeightedProductPrice(shopID);
			DataTable pOInterQty = new PurchaseOrderDAL().GetPOInterQty(shopID);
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
				else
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

	private DataTable GetPoDetailSession(DataTable dt, bool isLoadProduct, bool isPOSession = false, string sessionIds = "")
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new PurchaseOrderDAL().GetProductInformationSession(Group: true, sessionIds) : new PurchaseOrderDAL().GetProductInformationSession(Group: false, sessionIds));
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
			DataTable storeInventorySession = new PurchaseOrderDAL().GetStoreInventorySession(shopID, sessionIds);
			DataTable sTRIntQTYSession = new PurchaseOrderDAL().GetSTRIntQTYSession(shopID, sessionIds);
			DataTable inventoryLevelSession = new PurchaseOrderDAL().GetInventoryLevelSession(strLevelType, shopID, sessionIds);
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new PurchaseOrderDAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new PurchaseOrderDAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			DataTable weightedProductPriceSession = new PurchaseOrderDAL().GetWeightedProductPriceSession(shopID, sessionIds);
			DataTable pOInterQtySession = new PurchaseOrderDAL().GetPOInterQtySession(shopID, sessionIds);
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
					if (dataTable4 != null)
					{
						DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
						if (dataRow3 != null)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(row3["Shop Inv"], 0, TextCompare: false))
				{
					row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
				}
				else
				{
					row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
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

	private DataTable GetPoDetailForAllShops(DataTable dt, bool isLoadProduct, bool isPOSession = false)
	{
		try
		{
			string strLevelType = Conversions.ToString(Interaction.IIf(rdoOptimal.Checked, "opt_level", RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoMax.Checked, "max_level", "min_level"))));
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = (chk_Munfacturer.Checked ? new PurchaseOrderDAL().GetProductInformation(Group: true) : new PurchaseOrderDAL().GetProductInformation(Group: false));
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
			DataTable invforAllShops = new PurchaseOrderDAL().GetInvforAllShops(strLevelType, lstShopInfo.SelectedIDs, lstShopExclude.SelectedIDs, Conversions.ToString(Interaction.IIf(chkRounding.Checked, "D", "U")));
			DataTable sTRIntQTY = new PurchaseOrderDAL().GetSTRIntQTY(shopID);
			DataTable dataTable4 = default(DataTable);
			if (rdo_Sale.Checked)
			{
				dataTable4 = ((!isLoadProduct) ? new PurchaseOrderDAL().GetSaleQty(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Contains(" AND tblDefProductPrice.end_date Is Null"), "tblDefProductPrice.end_date Is Null", UiCtrlReportCriteria1.WhereString)), Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg) : new PurchaseOrderDAL().GetSaleQty("tblDefProductPrice.end_date Is Null", Shopids, fromdate, todate, WeekDay, AvgSale, IncAvg));
			}
			DataTable weightedProductPrice = new PurchaseOrderDAL().GetWeightedProductPrice(shopID);
			DataTable pOInterQty = new PurchaseOrderDAL().GetPOInterQty(shopID);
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
				else if (rdo_Sale.Checked)
				{
					if (dataTable4 != null)
					{
						DataRow dataRow3 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row3["Product Item ID"]));
						if (dataRow3 != null)
						{
							row3["Order Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[0], row3["Purchase Factor"]) }, null, null, null));
						}
					}
				}
				else if (rdo_None.Checked)
				{
					row3["Order Qty"] = 0;
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreaterEqual(row3["Shop Inv"], 0, TextCompare: false), blnAllShopInv)))
				{
					row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
					row3["Total Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					row3["Unit Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Unit Qty"], 0, TextCompare: false))
					{
						row3["Unit Qty"] = 0;
					}
				}
				else
				{
					row3["Order Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Order Qty"], 0, TextCompare: false))
					{
						row3["Order Qty"] = 0;
					}
					row3["Total Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Total Qty"], 0, TextCompare: false))
					{
						row3["Total Qty"] = 0;
					}
					row3["Unit Qty"] = Math.Ceiling(Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Inv Level"])) - (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Shop Inv"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["PO Intransit"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(row3["STR Intransit"]))));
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseOrder.SelectedIndex == 1)
			{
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

	public frmPurchaseOrder()
	{
		base.FormClosed += frmPurchaseOrder_FormClosed;
		base.InputLanguageChanging += frmPurchaseOrder_InputLanguageChanging;
		base.Resize += frmDefPurchaseOrder_Resize;
		base.Load += frmDefPurchaseOrder_Load;
		base.Activated += frmDefPurchaseOrder_Activated;
		base.KeyDown += frmDefPurchaseOrder_KeyDown;
		base.Shown += frmPurchaseOrder_Shown;
		base.KeyPress += frmPurchaseOrder_KeyPress;
		__ENCAddToList(this);
		Shopids = "";
		ShopidsMinus = "";
		isLoadProductEnable = false;
		WeekDay = Day.Default;
		AvgSale = false;
		IncAvg = 0.0;
		CurrentFile = "";
		FilePath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\SystemXML\\" + global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew.ToString() + "\\"));
		temp = false;
		objdall = new SMSConfigurationDAL();
		BlockedProductsforPO = false;
		isPOSession = string.Empty;
		blnAllShopInv = false;
		dblTotalDiscount = 0.0;
		dblTotalStAmount = 0.0;
		POIDs = string.Empty;
		limitReached = false;
		isByPassPOBudgetLimit = true;
		isLimitConfigured = false;
		Percentage_alert = 0;
		TotalLimit = 0m;
		CurrentConsumedPO = 0m;
		StrContainsZeroQty = false;
		objDialogBOx = new frmSelectShopDialogBox();
		BP = new BarcodePrinting();
		lstQty = new List<int>();
		strProductItemIds = "";
		InitializeComponent();
	}

	private void ChkProductRate_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnHold_Click(object sender, EventArgs e)
	{
		if (cboSupplier.SelectedIndex == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select a supplier first.");
			return;
		}
		if (grdDtlRecords.RecordCount == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please load at least one product in the grid.");
			return;
		}
		int maxNoOFHoldingRecords = new PurchaseOrderDAL().GetMaxNoOFHoldingRecords(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0)
		{
			CurrentFile = "PO-" + Conversions.ToString(maxNoOFHoldingRecords);
		}
		try
		{
			FillModel(CurrentFile);
			if (new PurchaseOrderDAL().AddHold(mobjModel))
			{
				MessageBox.Show("Your purchase order has been saved as " + CurrentFile + ". ", "Purchase Order", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, TempFileMaster, TextCompare: false) != 0 && File.Exists(FilePath + TempFileMaster))
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
			CurrentFile = "";
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Console.WriteLine(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void MakeXMLFile(string MasterFile, string DetailFile)
	{
		DataSet dataSet = new DataSet("dataset");
		DataTable dataTable = new DataTable("Datatable");
		dataTable.Columns.Add("column_name");
		dataTable.Columns.Add("column_value");
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = cboSupplier.Name;
		dataRow[1] = cboSupplier.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtRefNo.Name;
		dataRow[1] = txtRefNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpIssueDate.Name;
		dataRow[1] = dtpIssueDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpDeliveryDate.Name;
		dataRow[1] = dtpDeliveryDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtAddress.Name;
		dataRow[1] = txtAddress.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdoMin.Name;
		dataRow[1] = rdoMin.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdoOptimal.Name;
		dataRow[1] = rdoOptimal.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdoMax.Name;
		dataRow[1] = rdoMax.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdo_Sale.Name;
		dataRow[1] = rdo_Sale.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdo_None.Name;
		dataRow[1] = rdo_None.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtPONo.Name;
		dataRow[1] = txtPONo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = chkProductDetail.Name;
		dataRow[1] = chkProductDetail.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = chkPOStatus.Name;
		dataRow[1] = chkPOStatus.Checked;
		dataTable.Rows.Add(dataRow);
		dataSet.Tables.Add(dataTable);
		if (Directory.Exists(FilePath))
		{
			dataSet.WriteXml(FilePath + MasterFile);
		}
		else
		{
			Directory.CreateDirectory(FilePath);
			dataSet.WriteXml(FilePath + MasterFile);
		}
		try
		{
			DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
			if (dataTable2.Rows.Count != 0)
			{
				dataTable2.TableName = "Datatable";
				dataTable2.WriteXml(FilePath + DetailFile, XmlWriteMode.WriteSchema);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHIRetrieve_Click(object sender, EventArgs e)
	{
		try
		{
			frmSearchXMLFile frmSearchXMLFile2 = new frmSearchXMLFile();
			frmSearchXMLFile2.enumForms = global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew;
			frmSearchXMLFile2.FormText = Text;
			if (frmSearchXMLFile2.ShowDialog() == DialogResult.OK)
			{
				CurrentFile = Conversions.ToString(frmSearchXMLFile2.Tag);
				loadXMLfiles(Conversions.ToString(frmSearchXMLFile2.Tag), "");
				timerForHolding.Enabled = false;
				frmSearchXMLFile2.Close();
			}
			else
			{
				frmSearchXMLFile2.Close();
			}
			CheckFileNumberForButtonDisable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void loadXMLfiles(string MasterFile, string DetailFile)
	{
		try
		{
			DataTable holdPO;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DetailFile, "", TextCompare: false) == 0)
			{
				holdPO = new PurchaseOrderDAL().GetHoldPO(" and tblpurchaseordersHold.POHoldingName = '" + MasterFile + "' and tblpurchaseordersHold.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				txtRefNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][4].ToString()), " ", holdPO.Rows[0][4].ToString()));
				cboSupplier.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][6].ToString()), " ", holdPO.Rows[0][6].ToString()));
				dtpIssueDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][2].ToString()), " ", holdPO.Rows[0][2].ToString()));
				dtpDeliveryDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][7].ToString()), " ", holdPO.Rows[0][7].ToString()));
				txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][12].ToString()), " ", holdPO.Rows[0][12].ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][10].ToString(), "Max", TextCompare: false) == 0)
				{
					rdoMax.Checked = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][10].ToString(), "Min", TextCompare: false) == 0)
				{
					rdoMin.Checked = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][10].ToString(), "opt", TextCompare: false) == 0)
				{
					rdoOptimal.Checked = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][10].ToString(), "Sale", TextCompare: false) == 0)
				{
					rdo_Sale.CheckedChanged -= rdo_Sale_CheckedChanged;
					rdo_Sale.Checked = true;
					rdo_Sale.CheckedChanged += rdo_Sale_CheckedChanged;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][10].ToString(), "SpecialOrder", TextCompare: false) == 0)
				{
					rdo_Specialorder.CheckedChanged -= rdo_Specialorder_CheckedChanged;
					rdo_Specialorder.Checked = true;
					rdo_Specialorder.CheckedChanged += rdo_Specialorder_CheckedChanged;
				}
				else
				{
					rdo_None.Checked = true;
				}
				chkPOStatus.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(holdPO.Rows[0][11].ToString(), "Open", TextCompare: false) == 0, false, true));
				txtPONo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(holdPO.Rows[0][3].ToString()), " ", holdPO.Rows[0][3].ToString()));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				string userType = holdPO.Rows[0][14].ToString();
				DataTable dataSource = ((!chk_Munfacturer.Checked) ? new PurchaseOrderDAL().RetrieveRecordHold(MasterFile, userType, group: false, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) : new PurchaseOrderDAL().RetrieveRecordHold(MasterFile, userType, group: true, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				grdDtlRecords.DataSource = dataSource;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				return;
			}
			DataSet dataSet = new DataSet();
			CurrentFile = MasterFile;
			dataSet.ReadXml(FilePath + MasterFile);
			holdPO = dataSet.Tables[0];
			cboSupplier.Text = holdPO.Rows[0][1].ToString();
			txtRefNo.Text = holdPO.Rows[1][1].ToString();
			dtpIssueDate.Text = holdPO.Rows[2][1].ToString();
			dtpDeliveryDate.Text = holdPO.Rows[3][1].ToString();
			txtAddress.Text = holdPO.Rows[4][1].ToString();
			rdoMin.Checked = Conversions.ToBoolean(holdPO.Rows[5][1]);
			rdoOptimal.Checked = Conversions.ToBoolean(holdPO.Rows[6][1]);
			rdoMax.Checked = Conversions.ToBoolean(holdPO.Rows[7][1]);
			rdo_Sale.Checked = Conversions.ToBoolean(holdPO.Rows[8][1]);
			rdo_None.Checked = Conversions.ToBoolean(holdPO.Rows[9][1]);
			txtPONo.Text = holdPO.Rows[10][1].ToString();
			chkProductDetail.Checked = Conversions.ToBoolean(holdPO.Rows[11][1]);
			chkPOStatus.Checked = Conversions.ToBoolean(holdPO.Rows[12][1]);
			DataSet dataSet2 = new DataSet();
			if (!File.Exists(FilePath + DetailFile))
			{
				return;
			}
			dataSet2.ReadXml(FilePath + DetailFile);
			try
			{
				DataTable dataSource2 = dataSet2.Tables[0];
				grdDtlRecords.DataSource = dataSource2;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void DeleteFiles(string file1 = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(file1, "", TextCompare: false) != 0)
		{
			CurrentFile = file1;
		}
		else
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0) & !temp)
			{
				return;
			}
			if (temp & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0))
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
			else if (temp)
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0 || new PurchaseOrderDAL().DeletedHold(CurrentFile.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
		{
		}
		CurrentFile = "";
	}

	private void grdDtlRecords_RowCountChanged(object sender, EventArgs e)
	{
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0) & (time != 0)) && !timerForHolding.Enabled)
			{
				timerForHolding.Enabled = true;
				timerForHolding.Interval = checked(1000 * time);
				timerForHolding.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void timerForHolding_Disposed(object sender, EventArgs e)
	{
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Tick(object sender, EventArgs e)
	{
		if ((grdDtlRecords.RecordCount == 0) & (cboSupplier.SelectedIndex == 0))
		{
			timerForHolding.Stop();
			timerForHolding.Enabled = false;
		}
		else if ((cboSupplier.SelectedIndex != 0) & (grdDtlRecords.RowCount != 0) & (Mode == 0))
		{
			if (!Directory.Exists(FilePath))
			{
				Directory.CreateDirectory(FilePath);
			}
			MakeXMLFile(TempFileMaster, TempFileDetail);
			temp = true;
		}
	}

	private void frmPurchaseOrder_Shown(object sender, EventArgs e)
	{
		try
		{
			if (((time != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0)) && File.Exists(FilePath + TempFileMaster))
			{
				int num = (int)MessageBox.Show("There is an unsaved record. Do you want to reload it?", "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (num == 6)
				{
					loadXMLfiles(TempFileMaster, TempFileDetail);
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
				else
				{
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdo_Specialorder_CheckedChanged(object sender, EventArgs e)
	{
		if (rdo_Specialorder.Checked)
		{
			frmSpecialOrder frmSpecialOrder2 = new frmSpecialOrder();
			frmSpecialOrder2.StartPosition = FormStartPosition.CenterParent;
			frmSpecialOrder2.GetValue += GetValue;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSpecialOrder2, frmSpecialOrder2.Name);
			frmSpecialOrder2.ShowDialog();
		}
	}

	private DataTable GetspecialOrderdetail(string condition = "")
	{
		try
		{
			DataTable specialorderdetail = PurchaseOrderDAL.GetSpecialorderdetail("masterSpecialorder", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDouble(lblhidden.Text));
			dtpIssueDate.Value = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(specialorderdetail.Rows[0]["order_date"]));
			dtpDeliveryDate.Value = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(specialorderdetail.Rows[0]["delivery_date"]));
			txtRefNo.Text = lblhidden.Text;
			return PurchaseOrderDAL.GetSpecialorderdetail("detailSpecialorder", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDouble(lblhidden.Text));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void frmPurchaseOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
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
					dataTable2 = new PurchaseOrderDAL().ApplyVendorCost(dataTable2);
				}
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
			if (dtTempPO != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0))
				{
					grdDtlRecords.DataSource = null;
				}
				DataRow dataRow = dtTempPO.NewRow();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtTempPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
				cboPO.DataSource = filterDataFromDataTable;
				ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboPO.Name, cboPO);
				cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
				{
					POIDs = string.Empty;
					DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
					grdDtlRecords.DataSource = dataTable.Clone();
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

	private void btnAllShopInv_Click(object sender, EventArgs e)
	{
		if (!blnAllShopInv)
		{
			btnAllShopInv.BackColor = Color.Red;
			pnlShopSelection.Visible = true;
			blnAllShopInv = true;
		}
		else
		{
			btnAllShopInv.BackColor = btn_GenerateOrder.BackColor;
			pnlShopSelection.Visible = false;
			blnAllShopInv = false;
		}
	}

	private void btnPnlClose_Click(object sender, EventArgs e)
	{
		pnlShopSelection.Visible = false;
	}

	private void lstShopInfo_ParentChanged(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		lstShopExclude.ConfigureControl();
		ModUtlGlobalFunctions.proEnableShops(lstShopExclude);
		if (lstShopExclude.ListItem.DataSource != null)
		{
			DataTable objDataTable = ((DataTable)lstShopExclude.ListItem.DataSource).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] not in (" + lstShopInfo.SelectedIDs + ")");
			lstShopExclude.ListItem.DataSource = filterDataFromDataTable.ToTable();
			lstShopExclude.ListItem.DisplayMember = "Shop";
			lstShopExclude.ListItem.ValueMember = "Shop ID";
			lstShopExclude.DeSelect();
		}
	}

	private void FillTempPO()
	{
		try
		{
			dtTempPO = null;
			dtTempPO = new PurchaseOrderDAL().GetTempPO();
			DataRow dataRow = dtTempPO.NewRow();
			cboPO.DisplayMember = "po_no";
			cboPO.ValueMember = "poid";
			dataRow["po_id"] = 0;
			dataRow["po_no"] = ModUtlVariables.gstrComboZeroIndexString;
			dtTempPO.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtTempPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (flag)
			{
				cboPO.DropDownList.Columns["UserType"].Visible = true;
				cboPO.DropDownList.Columns["UserType"].BoundMode = ColumnBoundMode.Bound;
				cboPO.DropDownList.Columns["po_id"].Visible = false;
			}
			cboPO.DataSource = filterDataFromDataTable;
			ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboPO.Name, cboPO);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboPO_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0))
			{
				return;
			}
			if (!Versioned.IsNumeric(cboPO.Text))
			{
			}
			int num = Conversions.ToInteger(cboPO.Text);
			DataTable dataTable = new PurchaseOrderDAL().GetTempPODetail(num, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (intPkId != 0)
			{
				dataTable.Columns[19].ColumnName = "PO Qty";
				dataTable.AcceptChanges();
			}
			if (grdDtlRecords.RecordCount == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataTable = new PurchaseOrderDAL().ApplyVendorCost(dataTable);
				}
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				POIDs = Conversions.ToString(num);
			}
			else
			{
				DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
				if ((dataTable2 != null && dataTable2.Rows.Count > 0) ? true : false)
				{
					int num2 = 6;
					switch ((int)ShowMergeConfirmationMessage("There are already some products in the grid. What do you want to do?", MessageBoxDefaultButton.Button1))
					{
					case 6:
						foreach (DataRow row in dataTable.Rows)
						{
							DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item ID] = ", row[1])));
							if (array.Length > 0)
							{
								DataRow[] array2 = array;
								foreach (DataRow dataRow2 in array2)
								{
									if (dataRow2 != null)
									{
										dataRow2[19] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[19], row[19]);
										dataRow2[21] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[21], row[21]);
										dataRow2[22] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[22], row[22]);
										string columnName = dataTable2.Columns[19].ColumnName;
										dataTable2.Columns[23].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
										dataTable2.Columns[24].Expression = " (isnull(FOC,0) / isnull([Purchase Factor],1)) + isnull([" + columnName + "],0)";
										dataTable2.Columns[26].Expression = " isnull([Total Qty],0) *  isnull([Purchase Factor],1)";
										dataTable2.AcceptChanges();
									}
								}
							}
							else
							{
								dataTable2.ImportRow(row);
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
						{
							POIDs = POIDs + "," + Conversions.ToString(num);
						}
						else
						{
							POIDs = Conversions.ToString(num);
						}
						break;
					case 7:
						POIDs = Conversions.ToString(num);
						dataTable2 = dataTable;
						break;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataTable2 = new PurchaseOrderDAL().ApplyVendorCost(dataTable2);
				}
				grdDtlRecords.DataSource = dataTable2;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			cboPO.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkFOC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[21].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[22].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[23].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[24].Visible = chkFOC.Checked;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdDtlRecords.RootTable.Columns[25].Visible = chkFOC.Checked;
			}
			else
			{
				grdDtlRecords.RootTable.Columns[25].Visible = false;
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

	private void btnLoadTempPOS_Click(object sender, EventArgs e)
	{
		try
		{
			if (cboSupplier.SelectedIndex > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtTempPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
				MyProject.Forms.frmShowTempPOs.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmShowTempPOs.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmShowTempPOs.dtTempPOS = filterDataFromDataTable.ToTable();
				MyProject.Forms.frmShowTempPOs.LoadedIds = POIDs;
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmShowTempPOs, MyProject.Forms.frmShowTempPOs.Name);
				MyProject.Forms.frmShowTempPOs.ShowDialog();
				string ids = MyProject.Forms.frmShowTempPOs.Ids;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ids, string.Empty, TextCompare: false) == 0)
				{
					return;
				}
				cboPO.Text = string.Empty;
				DataTable dataTable = new PurchaseOrderDAL().GetTempPOSDetail(ids, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				if (intPkId != 0)
				{
					dataTable.Columns[19].ColumnName = "PO Qty";
					dataTable.AcceptChanges();
				}
				if (grdDtlRecords.RecordCount == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						dataTable = new PurchaseOrderDAL().ApplyVendorCost(dataTable);
					}
					grdDtlRecords.DataSource = dataTable;
					grdDtlRecords.RetrieveStructure();
					ApplyDetailGridSettings();
					POIDs = ids;
					return;
				}
				DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
				if ((dataTable2 != null && dataTable2.Rows.Count > 0) ? true : false)
				{
					int num = 6;
					switch ((int)ShowMergeConfirmationMessage("There are already some products in the grid. What do you want to do?", MessageBoxDefaultButton.Button1))
					{
					case 6:
						foreach (DataRow row in dataTable.Rows)
						{
							DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item ID] = ", row[1])));
							if (array.Length > 0)
							{
								DataRow[] array2 = array;
								foreach (DataRow dataRow2 in array2)
								{
									if (dataRow2 != null)
									{
										dataRow2[19] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[19], row[19]);
										dataRow2[21] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[21], row[21]);
										dataRow2[22] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[22], row[22]);
										string columnName = dataTable2.Columns[19].ColumnName;
										dataTable2.Columns[23].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
										dataTable2.Columns[24].Expression = " (isnull(FOC,0) / isnull([Purchase Factor],1)) + isnull([" + columnName + "],0)";
										dataTable2.Columns[26].Expression = " isnull([Total Qty],0) *  isnull([Purchase Factor],1)";
										dataTable2.AcceptChanges();
									}
								}
							}
							else
							{
								dataTable2.ImportRow(row);
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) != 0)
						{
							POIDs = POIDs + "," + ids;
						}
						else
						{
							POIDs = ids;
						}
						break;
					case 7:
						POIDs = ids;
						dataTable2 = dataTable;
						break;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					dataTable2 = new PurchaseOrderDAL().ApplyVendorCost(dataTable2);
				}
				grdDtlRecords.DataSource = dataTable2;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cboSupplier.Focus();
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

	private void cboPO_DropDown(object sender, EventArgs e)
	{
		try
		{
			object instance = new DataView(dtTempPO);
			NewLateBinding.LateSet(instance, null, "RowFilter", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("supplier_id =", cboSupplier.SelectedValue), " AND po_id NOT IN ("), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POIDs, string.Empty, TextCompare: false) == 0, 0, POIDs)), ") AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "") }, null, null);
			cboPO.DataSource = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "ToTable", new object[0], null, null, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grpHolding_Enter(object sender, EventArgs e)
	{
	}

	private void chkShowTaxDetails_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[32].Visible = chkShowTaxDetails.Checked;
			grdDtlRecords.RootTable.Columns[33].Visible = chkShowTaxDetails.Checked;
			grdDtlRecords.RootTable.Columns[8].Visible = chkShowTaxDetails.Checked;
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
			DataTable productsOfSupplier = new PurchaseOrderDAL().GetProductsOfSupplier(suppID);
			if (productsOfSupplier.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No Products found against this Supplier");
				return;
			}
			DataTable dataTable = GetPoDetail(productsOfSupplier, isLoadProduct: true);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				dataTable = new PurchaseOrderDAL().ApplyVendorCost(dataTable);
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

	private void dtpIssueDate_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (isLimitConfigured)
			{
				isBYPassBudgetLimit();
				getconfigurationForCurrentMonth();
				GetCurrentconsumedPO();
				ShowBannerValue();
				ApplySecurity(LastMode);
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

	private void isBYPassBudgetLimit()
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select isnull(IsByPassBudgetValidation,0) from tblsecurityuser where user_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "");
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], true, TextCompare: false))
				{
					isByPassPOBudgetLimit = true;
				}
				else
				{
					isByPassPOBudgetLimit = false;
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

	private void CheckLimitConfiguration()
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select Sum(limit) as limit From tblPOBudgetLimit");
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: false))
				{
					isLimitConfigured = true;
				}
				else
				{
					isLimitConfigured = false;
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

	private void getconfigurationForCurrentMonth()
	{
		try
		{
			TotalLimit = 0m;
			Percentage_alert = 0;
			int month = dtpIssueDate.Value.Month;
			int year = dtpIssueDate.Value.Year;
			DataRow dataRow = new DALReports().ReturnDataRow("select limit,Percentage_alert from tblPOBudgetLimit where ID=" + Conversions.ToString(month) + "");
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0.0, TextCompare: false))
			{
				TotalLimit = Conversions.ToDecimal(dataRow[0]);
				Percentage_alert = Conversions.ToInteger(dataRow[1]);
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

	private void GetCurrentconsumedPO()
	{
		try
		{
			CurrentConsumedPO = 0m;
			int month = dtpIssueDate.Value.Month;
			int year = dtpIssueDate.Value.Year;
			DataRow dataRow = ((intPkId <= 0) ? new DALReports().ReturnDataRow("SELECT SUM(po_qty * Product_Unit_Price) AS Amount FROM tblPurchaseOrderDetail inner join tblPurchaseOrders on tblPurchaseOrderDetail.po_id= tblPurchaseOrders.PO_id and tblPurchaseOrderDetail.shop_id= tblPurchaseOrders.shop_id WHERE MONTH(PO_date) = " + Conversions.ToString(month) + " AND YEAR(PO_date) = " + Conversions.ToString(year) + "") : new DALReports().ReturnDataRow("SELECT SUM(po_qty * Product_Unit_Price) AS Amount FROM tblPurchaseOrderDetail inner join tblPurchaseOrders on tblPurchaseOrderDetail.po_id= tblPurchaseOrders.PO_id and tblPurchaseOrderDetail.shop_id= tblPurchaseOrders.shop_id WHERE MONTH(PO_date) = " + Conversions.ToString(month) + " AND YEAR(PO_date) = " + Conversions.ToString(year) + " and Not (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(intPkId) + " AND tblPurchaseOrderDetail.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ")"));
			if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: false))
			{
				CurrentConsumedPO = Conversions.ToDecimal(dataRow[0]);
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

	private void ShowBannerValue()
	{
		try
		{
			Label1.Text = string.Empty;
			PictureBox2.Visible = false;
			if (decimal.Compare(TotalLimit, 0m) <= 0)
			{
				return;
			}
			decimal d = 0m;
			int month = dtpIssueDate.Value.Month;
			int year = dtpIssueDate.Value.Year;
			DataRow dataRow = new DALReports().ReturnDataRow("SELECT SUM(po_qty * Product_Unit_Price) AS Amount FROM tblPurchaseOrderDetail inner join tblPurchaseOrders on tblPurchaseOrderDetail.po_id= tblPurchaseOrders.PO_id and tblPurchaseOrderDetail.shop_id= tblPurchaseOrders.shop_id  AND tblPurchaseOrderDetail.UserType = tblPurchaseOrders.UserType WHERE MONTH(PO_date) = " + Conversions.ToString(month) + " AND YEAR(PO_date) = " + Conversions.ToString(year) + "");
			if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: false))
			{
				d = Conversions.ToDecimal(dataRow[0]);
			}
			if (Percentage_alert > 0)
			{
				decimal num = decimal.Multiply(decimal.Divide(d, TotalLimit), 100m);
				if (decimal.Compare(num, 100m) >= 0)
				{
					Label1.Text = ModUtlGlobalFunctions.GetMessageString("gmsgConsumedLimit") + "100" + ModUtlGlobalFunctions.GetMessageString("gmsgBudget");
					Label1.Font = new Font(Label1.Font.FontFamily, 12f);
					PictureBox2.Visible = true;
				}
				else if (decimal.Compare(num, 0m) > 0 && decimal.Compare(num, new decimal(Percentage_alert)) >= 0)
				{
					Label1.Text = ModUtlGlobalFunctions.GetMessageString("gmsgConsumedLimit") + Conversions.ToString(Math.Round(num, 2)) + ModUtlGlobalFunctions.GetMessageString("gmsgBudget");
					Label1.Font = new Font(Label1.Font.FontFamily, 12f);
					PictureBox2.Visible = true;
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

	private void btnGRN_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGRN);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGroupRights_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.FrmGroupRights);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnPOMatarix_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmPOMatrix);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSupplier_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSupplier);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSysConfig_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnUser_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSecurityUser);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateBarcode_Click(object sender, EventArgs e)
	{
		if (global::Utility.Utility.gblnMultiCurrencyON)
		{
			objDialogBOx.ShowDialog();
		}
		if (grdAllRecords.RecordCount > 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBarcodePrinting"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		ModUtlGlobalFunctions.ShowProgressBar("Generating Barcode...");
		checked
		{
			try
			{
				if (grdDtlRecords.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No Batch is selected for Barcode Labels");
					return;
				}
				DataTable dataTable = ((DataTable)grdDtlRecords.DataSource).Copy();
				dataTable.RejectChanges();
				if (rdoCustomTemp.Checked)
				{
					if (ddlbarcodes.DataSource == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						ddlbarcodes.Focus();
						return;
					}
					dtProducts = ((DataTable)grdDtlRecords.DataSource).Copy();
					dtProducts.Columns["Product Item ID"].ColumnName = "Product_Item_ID";
					strProductItemIds = string.Empty;
					lstQty.Clear();
					int num = dtProducts.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						try
						{
							string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(Barcode_Print,0) Barcode_Print FROM tbldefproducts inner join tblProductItem on tbldefproducts.product_id = tblProductItem.product_id where Product_Item_ID = ", dtProducts.Rows[num2]["Product_Item_ID"]), ""));
							DALReports dALReports = new DALReports();
							DataRow dataRow = dALReports.ReturnDataRow(strSql);
							if (dataRow != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: false))
								{
									strProductItemIds = strProductItemIds + "," + Convert.ToString(RuntimeHelpers.GetObjectValue(dtProducts.Rows[num2]["Product_Item_ID"]));
									lstQty.Add(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtProducts.Rows[num2]["Total Qty"])));
								}
								else
								{
									dtProducts.Rows[num2].Delete();
								}
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							throw ex2;
						}
						num2++;
					}
					dtProducts.AcceptChanges();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProductItemIds, string.Empty, TextCompare: false) == 0)
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundForBarcode"));
					}
					dtTemplates = null;
					dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates(Conversions.ToInteger(ddlbarcodes.SelectedValue));
					BP.count = 0;
					if (dtTemplates.Rows.Count > 0)
					{
						string text = dtTemplates.Rows[0]["bpPrinterPort"].ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Default Printer", TextCompare: false) != 0)
						{
							PrintDocumentCustomTemp.PrinterSettings.PrinterName = text;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["nd_laserPrinter"].ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
						{
							PrintDocumentCustomTemp.DefaultPageSettings.PaperSize = new PaperSize("Custom", (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaWidth"])) * 0.03937 * 100.0), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaHeight"])) * 0.03937 * 100.0));
						}
						else
						{
							PrintDocumentCustomTemp.DefaultPageSettings = null;
						}
						FillModelBarcode();
						if (chkPrintPreview.Checked)
						{
							PrintPreviewDialogCustomTemp.Document = PrintDocumentCustomTemp;
							ModUtlGlobalFunctions.EndProgressBar();
							PrintPreviewDialogCustomTemp.ShowIcon = false;
							PrintPreviewDialogCustomTemp.ShowDialog();
						}
						else
						{
							PrintDocumentCustomTemp.Print();
							ModUtlGlobalFunctions.EndProgressBar();
						}
					}
					return;
				}
				mobjModel = new PurchaseOrder();
				if (intPkId == 0)
				{
					string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
					{
						mobjModel.UserType = "HO";
					}
					else
					{
						mobjModel.UserType = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
					}
				}
				else
				{
					mobjModel.UserType = grdAllRecords.GetValue(14).ToString();
				}
				mobjModel.po_id = intPkId;
				mobjModel.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				mobjModel.UserId = ModUtlVariables.gObjUserInfo.UserID;
				DataRowView dataRowView = (DataRowView)ddlbarcodes.SelectedItem;
				int po_id = mobjModel.po_id;
				int num5 = 5;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRowView["with_size_color"])))
				{
					dataRowView["with_size_color"] = false;
				}
				PurchaseOrderDAL.GenerateGRNBarcode(MaxProCode: (!Conversions.ToBoolean(dataRowView["with_size_color"])) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) : (Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) + 8), mobjModel: mobjModel, IsBarCodeWithSizeAndColor: Conversions.ToBoolean(dataRowView["with_size_color"]), ShopBaseCurrency: objDialogBOx.ShopBaseCurrency, ShopCurrency: objDialogBOx.ShopCurrencySymbol);
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dataRowView["rpt_file_name"])))
				{
					double rightMargin = 0.0;
					if (Conversions.ToDouble(dataRowView["left_margin"]) > Conversions.ToDouble(dataRowView["default_left_margin"]))
					{
						rightMargin = Conversions.ToDouble(dataRowView["default_right_margin"]) - (Conversions.ToDouble(dataRowView["left_margin"]) - Conversions.ToDouble(dataRowView["default_left_margin"]));
					}
					else if (Conversions.ToDouble(dataRowView["left_margin"]) < Conversions.ToDouble(dataRowView["default_left_margin"]))
					{
						rightMargin = Conversions.ToDouble(dataRowView["default_right_margin"]) - (Conversions.ToDouble(dataRowView["default_left_margin"]) - Conversions.ToDouble(dataRowView["left_margin"]));
					}
					FunAddBarCodePramaters(chkPrintPreview.Checked, Conversions.ToDouble(dataRowView["left_margin"]), rightMargin, Conversions.ToDouble(dataRowView["top_margin"]), Conversions.ToString(dataRowView["rpt_file_name"]));
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				else
				{
					BarcodePrinting barcodePrinting = new BarcodePrinting();
					barcodePrinting.PrintBarcode(Conversions.ToInteger(dataRowView["rpt_file_name"]));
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
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	public void FillModelBarcode()
	{
		try
		{
			mNDBCtemplate = new BarcodeTemplateDesigner();
			int index = 0;
			mNDBCtemplate.TemplateName = dtTemplates.Rows[index][1].ToString();
			mNDBCtemplate.SheetTopMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][12]));
			mNDBCtemplate.SheetLeftMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][13]));
			mNDBCtemplate.VerticalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][8]));
			mNDBCtemplate.HorizontalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][9]));
			mNDBCtemplate.Columns = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][2]));
			mNDBCtemplate.Rows = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][3]));
			mNDBCtemplate.LabelTopGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][6]));
			mNDBCtemplate.LabelLeftGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][7]));
			mNDBCtemplate.LabelWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][4]));
			mNDBCtemplate.LabelHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][5]));
			mNDBCtemplate.BarWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][10]));
			mNDBCtemplate.BarHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][11]));
			mNDBCtemplate.Scale = dtTemplates.Rows[index][14].ToString();
			if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "", TextCompare: false) == 0, "True", Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "True", TextCompare: false) == 0)))
			{
				mNDBCtemplate.PrinterType = true;
			}
			else
			{
				mNDBCtemplate.PrinterType = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddBarCodePramaters(bool isPrintPreview, double LeftMargin, double RightMargin, double TopMargin, string rptFileName)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\" + rptFileName + "");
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
			if (!isPrintPreview)
			{
				hashtable2.Add("Print Option", "P");
			}
			hashtable2.Add("Left Margin", LeftMargin);
			hashtable2.Add("Right Margin", RightMargin);
			hashtable2.Add("Top Margin", TopMargin);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdoStandard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoCustomTemp.Checked)
			{
				dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
				if (dtTemplates.Rows.Count <= 0)
				{
					ddlbarcodes.DataSource = null;
					return;
				}
				ddlbarcodes.DataSource = dtTemplates;
				ddlbarcodes.ValueMember = "nd_id";
				ddlbarcodes.DisplayMember = "nd_templateName";
			}
			else if (rdoStandard.Checked)
			{
				ddlbarcodes.DataSource = null;
				string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode order by  is_active desc";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				ddlbarcodes.DisplayMember = "barcode_name";
				ddlbarcodes.ValueMember = "barcode_name";
				ddlbarcodes.DataSource = dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void PrintDocumentCustomTemp_PrintPage(object sender, PrintPageEventArgs e)
	{
		try
		{
			BP.PrintGenericBarcode(strProductItemIds, lstQty, mNDBCtemplate, dtTemplates, e, dtProducts, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), dtpIssueDate.Value.ToString());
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
