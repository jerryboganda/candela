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
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Oracle.ManagedDataAccess.Client;
using Sap.Data.Hana;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSAPIntegration : Form, IGeneral
{
	public enum EnumGrdSizes
	{
		LineItem,
		SizeName,
		SizeCode
	}

	public enum EnumGrdColors
	{
		LineItem,
		ColorName,
		ColorCode
	}

	public enum EnumGrdLineItems
	{
		LineItemName,
		LineItemCode,
		AssortmentEnabled
	}

	public enum EnumGrdProducts
	{
		LineItemCode,
		ProductCode,
		SizeCode,
		ColorCode,
		ItemName
	}

	public enum EnumGrdSales
	{
		ShopName,
		ShopId,
		ShopCode,
		CashSales,
		CreditSales,
		SaleDate
	}

	public enum EnumGrdSalesDetail
	{
		Shop,
		ShopId,
		ProductCode,
		Quantity,
		RetailPrice,
		Discounts,
		GrossSale,
		Tax,
		SaleDate
	}

	public enum EnumGrdCreditCards
	{
		ShopId,
		ShopName,
		ShopCode,
		SaleDate
	}

	public enum EnumGrdCreditCardsDetail
	{
		ShopId,
		Card,
		Amount
	}

	public enum EnumMasterData
	{
		LineItemCode,
		LineItemDescription,
		ProductCode,
		ItemName,
		CostPrice,
		RetailPrice
	}

	public enum EnumGR
	{
		GRNDate,
		ReferenceNo,
		ProductCode,
		Quantity,
		Rate
	}

	public enum EnumSales
	{
		DocType,
		InvoiceNumber,
		DetailID,
		ShopCode,
		CustomerNo,
		Productcode,
		QTY,
		PricePerUnit,
		ProductDiscountPerUnit,
		CustomerDiscountPerUnit,
		MarketingDiscountPerUnit,
		AdjustmentDiscountPerUnit,
		CoupondiscountPerUnit,
		LoyaltydiscountPerUnit,
		SalesTaxPerUnit,
		DocDate,
		DocTime,
		SyncDate,
		IsCreditSale
	}

	public enum EnumPayments
	{
		InvoiceNumber,
		ShopCode,
		CustomerNo,
		Cash,
		CardAmount,
		ChequeAmount,
		CreditNote,
		MobilePayment,
		DocDate,
		DocTime
	}

	public enum EnumPoints
	{
		InvoiceNumber,
		ShopCode,
		PointsEarned,
		DocDate,
		DocTime
	}

	public enum EnumAvances
	{
		InvoiceNumber,
		ShopCode,
		AdvanceReceived,
		DocDate,
		DocTime
	}

	public enum EnumAudits
	{
		AuditNumber,
		DetailID,
		Shop,
		ProductCode,
		DifferenceQty,
		Date,
		Time,
		SyncDate
	}

	public enum EnumSTR
	{
		STRNumber,
		DetailID,
		ProductCode,
		FromLocation,
		ToLocation,
		DispatchQty,
		ReceiveQty,
		DispatchDate,
		DispatchTime,
		ReceiveDate,
		ReceiveTime,
		SyncDate
	}

	public enum EnumReceipts
	{
		ShopCode,
		InvoiceNumber,
		CustomerNo,
		Cash,
		CardAmount,
		BankTransfer,
		TType,
		TransactionType,
		DocDate,
		DocTime,
		SyncDate
	}

	public enum EnumGiftCardSales
	{
		ShopCode,
		InvoiceNumber,
		DocDate,
		DocTime,
		Amount,
		CardNo,
		SyncDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSAPIntegeration")]
	private TabControl _TabSAPIntegeration;

	[AccessedThroughProperty("TabPgConfiguration")]
	private TabPage _TabPgConfiguration;

	[AccessedThroughProperty("TabPgExport")]
	private TabPage _TabPgExport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("txtIpAddress")]
	private TextBox _txtIpAddress;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("lblUserName")]
	private Label _lblUserName;

	[AccessedThroughProperty("lblIP")]
	private Label _lblIP;

	[AccessedThroughProperty("grpLineitems")]
	private GroupBox _grpLineitems;

	[AccessedThroughProperty("grpColor")]
	private GroupBox _grpColor;

	[AccessedThroughProperty("grpSize")]
	private GroupBox _grpSize;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdLineitems")]
	private GridEX _grdLineitems;

	[AccessedThroughProperty("grdColors")]
	private GridEX _grdColors;

	[AccessedThroughProperty("grdSizes")]
	private GridEX _grdSizes;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpSales")]
	private GroupBox _grpSales;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("grdSalesData")]
	private GridEX _grdSalesData;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdCreditCardSales")]
	private GridEX _grdCreditCardSales;

	[AccessedThroughProperty("UiCtrlGridBar6")]
	private uiCtrlGridBar _UiCtrlGridBar6;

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

	[AccessedThroughProperty("btnExport")]
	private Button _btnExport;

	[AccessedThroughProperty("btnSaveConfig")]
	private Button _btnSaveConfig;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("dtpDateTo")]
	private DateTimePicker _dtpDateTo;

	[AccessedThroughProperty("dtpDateFrom")]
	private DateTimePicker _dtpDateFrom;

	[AccessedThroughProperty("btnSaleLoad")]
	private Button _btnSaleLoad;

	[AccessedThroughProperty("TabPgImport")]
	private TabPage _TabPgImport;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("grpProducts")]
	private GroupBox _grpProducts;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdProducts")]
	private GridEX _grdProducts;

	[AccessedThroughProperty("btnImportFromFile")]
	private Button _btnImportFromFile;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("rdbGrr")]
	private RadioButton _rdbGrr;

	[AccessedThroughProperty("rdbGrn")]
	private RadioButton _rdbGrn;

	[AccessedThroughProperty("rdbProduct")]
	private RadioButton _rdbProduct;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnLoadData")]
	private Button _btnLoadData;

	[AccessedThroughProperty("cmbFileName")]
	private ComboBox _cmbFileName;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnImport")]
	private Button _btnImport;

	[AccessedThroughProperty("btnConnect")]
	private Button _btnConnect;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnUpdateTextFileConfig")]
	private Button _btnUpdateTextFileConfig;

	[AccessedThroughProperty("txtNetworkUserName")]
	private TextBox _txtNetworkUserName;

	[AccessedThroughProperty("txtFilePath")]
	private TextBox _txtFilePath;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtPass")]
	private TextBox _txtPass;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cboshop")]
	private ComboBox _cboshop;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("RdbConfigdb")]
	private RadioButton _RdbConfigdb;

	[AccessedThroughProperty("btnBrowseFilePath")]
	private Button _btnBrowseFilePath;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("btnViewExported")]
	private Button _btnViewExported;

	[AccessedThroughProperty("cmbViewFileName")]
	private ComboBox _cmbViewFileName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("optSTRs")]
	private RadioButton _optSTRs;

	[AccessedThroughProperty("optAudits")]
	private RadioButton _optAudits;

	[AccessedThroughProperty("optAdvance")]
	private RadioButton _optAdvance;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optViewSTRs")]
	private RadioButton _optViewSTRs;

	[AccessedThroughProperty("optViewAudits")]
	private RadioButton _optViewAudits;

	[AccessedThroughProperty("optViewAdvance")]
	private RadioButton _optViewAdvance;

	[AccessedThroughProperty("optViewSales")]
	private RadioButton _optViewSales;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optViewDP")]
	private RadioButton _optViewDP;

	[AccessedThroughProperty("optViewPR")]
	private RadioButton _optViewPR;

	[AccessedThroughProperty("optViewSR")]
	private RadioButton _optViewSR;

	[AccessedThroughProperty("OptViewSO")]
	private RadioButton _OptViewSO;

	[AccessedThroughProperty("optViewLP")]
	private RadioButton _optViewLP;

	[AccessedThroughProperty("TabPgTransferHistory")]
	private TabPage _TabPgTransferHistory;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("btnHistory")]
	private Button _btnHistory;

	[AccessedThroughProperty("UiCtrlGridBar7")]
	private uiCtrlGridBar _UiCtrlGridBar7;

	[AccessedThroughProperty("grdImportHistory")]
	private GridEX _grdImportHistory;

	[AccessedThroughProperty("TabPgResolveError")]
	private TabPage _TabPgResolveError;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("optOut")]
	private RadioButton _optOut;

	[AccessedThroughProperty("optIn")]
	private RadioButton _optIn;

	[AccessedThroughProperty("btnViewError")]
	private Button _btnViewError;

	[AccessedThroughProperty("btnResolveError")]
	private Button _btnResolveError;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("dtpError")]
	private DateTimePicker _dtpError;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtFileName")]
	private TextBox _txtFileName;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("optPayment")]
	private RadioButton _optPayment;

	[AccessedThroughProperty("optViewPayment")]
	private RadioButton _optViewPayment;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label165")]
	private Label _Label165;

	[AccessedThroughProperty("txtSAPEmailReceiver")]
	private TextBox _txtSAPEmailReceiver;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtEmailCC")]
	private TextBox _txtEmailCC;

	[AccessedThroughProperty("txtDBName")]
	private TextBox _txtDBName;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtAutoTime")]
	private NumericUpDown _txtAutoTime;

	[AccessedThroughProperty("rdbconfigOracle")]
	private RadioButton _rdbconfigOracle;

	[AccessedThroughProperty("grpOracle")]
	private GroupBox _grpOracle;

	[AccessedThroughProperty("cboSupplierOracle")]
	private ComboBox _cboSupplierOracle;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("btnUpdateOracle")]
	private Button _btnUpdateOracle;

	[AccessedThroughProperty("txtHost")]
	private TextBox _txtHost;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtPort")]
	private TextBox _txtPort;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtService")]
	private TextBox _txtService;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtUser")]
	private TextBox _txtUser;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtpas")]
	private TextBox _txtpas;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("btnTestConnection")]
	private Button _btnTestConnection;

	[AccessedThroughProperty("rdbGiftCard")]
	private RadioButton _rdbGiftCard;

	[AccessedThroughProperty("optViewGiftCardSale")]
	private RadioButton _optViewGiftCardSale;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("FlowLayoutPanel2")]
	private FlowLayoutPanel _FlowLayoutPanel2;

	[AccessedThroughProperty("txtOracleDBName")]
	private TextBox _txtOracleDBName;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("RdbConfigFile")]
	private RadioButton _RdbConfigFile;

	[AccessedThroughProperty("grpStatus")]
	private GroupBox _grpStatus;

	[AccessedThroughProperty("ProgressBar")]
	private ProgressBar _ProgressBar;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("cboSupplier1")]
	private ComboBox _cboSupplier1;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("cboShop1")]
	private ComboBox _cboShop1;

	[AccessedThroughProperty("btnShopMapping")]
	private Button _btnShopMapping;

	private SAPIntegrationDAL SAPDal;

	private SAPIntegration objModel;

	private List<ARInvoice> objModelExport;

	private List<ARMOPDetails> objModelCards;

	private string conStringHANA;

	private HanaConnection conHANA;

	public string CalledFrom;

	public NameValueCollection mobjControlList;

	private int Userid;

	internal virtual TabControl TabSAPIntegeration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSAPIntegeration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabSAPIntegeration_SelectedIndexChanged;
			if (_TabSAPIntegeration != null)
			{
				_TabSAPIntegeration.SelectedIndexChanged -= value2;
			}
			_TabSAPIntegeration = value;
			if (_TabSAPIntegeration != null)
			{
				_TabSAPIntegeration.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgConfiguration = value;
		}
	}

	internal virtual TabPage TabPgExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgExport = value;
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

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserName = value;
		}
	}

	internal virtual TextBox txtIpAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIpAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIpAddress = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual Label lblUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserName = value;
		}
	}

	internal virtual Label lblIP
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIP = value;
		}
	}

	internal virtual GroupBox grpLineitems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLineitems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLineitems = value;
		}
	}

	internal virtual GroupBox grpColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpColor = value;
		}
	}

	internal virtual GroupBox grpSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSize = value;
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

	internal virtual GridEX grdLineitems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLineitems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdLineitems = value;
		}
	}

	internal virtual GridEX grdColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdColors = value;
		}
	}

	internal virtual GridEX grdSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSizes = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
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

	internal virtual GroupBox grpSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSales = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual GridEX grdSalesData
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSalesData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSalesData = value;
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

	internal virtual GridEX grdCreditCardSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCreditCardSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCreditCardSales = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar6 = value;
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

	internal virtual Button btnExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExport_Click;
			if (_btnExport != null)
			{
				_btnExport.Click -= value2;
			}
			_btnExport = value;
			if (_btnExport != null)
			{
				_btnExport.Click += value2;
			}
		}
	}

	internal virtual Button btnSaveConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveConfig_Click;
			if (_btnSaveConfig != null)
			{
				_btnSaveConfig.Click -= value2;
			}
			_btnSaveConfig = value;
			if (_btnSaveConfig != null)
			{
				_btnSaveConfig.Click += value2;
			}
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

	internal virtual DateTimePicker dtpDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDateTo = value;
		}
	}

	internal virtual DateTimePicker dtpDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDateFrom = value;
		}
	}

	internal virtual Button btnSaleLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaleLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaleLoad_Click;
			if (_btnSaleLoad != null)
			{
				_btnSaleLoad.Click -= value2;
			}
			_btnSaleLoad = value;
			if (_btnSaleLoad != null)
			{
				_btnSaleLoad.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgImport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgImport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgImport = value;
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
			_grdProducts = value;
		}
	}

	internal virtual Button btnImportFromFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImportFromFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnImportFromFile != null)
			{
				_btnImportFromFile.Click -= value2;
			}
			_btnImportFromFile = value;
			if (_btnImportFromFile != null)
			{
				_btnImportFromFile.Click += value2;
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

	internal virtual RadioButton rdbGrr
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbGrr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbProduct_CheckedChanged;
			if (_rdbGrr != null)
			{
				_rdbGrr.CheckedChanged -= value2;
			}
			_rdbGrr = value;
			if (_rdbGrr != null)
			{
				_rdbGrr.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbGrn
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbGrn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbProduct_CheckedChanged;
			if (_rdbGrn != null)
			{
				_rdbGrn.CheckedChanged -= value2;
			}
			_rdbGrn = value;
			if (_rdbGrn != null)
			{
				_rdbGrn.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbProduct_CheckedChanged;
			if (_rdbProduct != null)
			{
				_rdbProduct.CheckedChanged -= value2;
			}
			_rdbProduct = value;
			if (_rdbProduct != null)
			{
				_rdbProduct.CheckedChanged += value2;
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

	internal virtual Button btnLoadData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click -= value2;
			}
			_btnLoadData = value;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbFileName_Enter;
			if (_cmbFileName != null)
			{
				_cmbFileName.Enter -= value2;
			}
			_cmbFileName = value;
			if (_cmbFileName != null)
			{
				_cmbFileName.Enter += value2;
			}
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

	internal virtual Button btnImport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImport_Click;
			if (_btnImport != null)
			{
				_btnImport.Click -= value2;
			}
			_btnImport = value;
			if (_btnImport != null)
			{
				_btnImport.Click += value2;
			}
		}
	}

	internal virtual Button btnConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConnect_Click;
			if (_btnConnect != null)
			{
				_btnConnect.Click -= value2;
			}
			_btnConnect = value;
			if (_btnConnect != null)
			{
				_btnConnect.Click += value2;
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

	internal virtual Button btnUpdateTextFileConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateTextFileConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button5_Click;
			if (_btnUpdateTextFileConfig != null)
			{
				_btnUpdateTextFileConfig.Click -= value2;
			}
			_btnUpdateTextFileConfig = value;
			if (_btnUpdateTextFileConfig != null)
			{
				_btnUpdateTextFileConfig.Click += value2;
			}
		}
	}

	internal virtual TextBox txtNetworkUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetworkUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetworkUserName = value;
		}
	}

	internal virtual TextBox txtFilePath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFilePath = value;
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

	internal virtual TextBox txtPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPass = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual ComboBox cboshop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboshop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboshop = value;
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
			_cboSupplier = value;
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

	internal virtual RadioButton RdbConfigdb
	{
		[DebuggerNonUserCode]
		get
		{
			return _RdbConfigdb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RdbConfigdb_CheckedChanged;
			if (_RdbConfigdb != null)
			{
				_RdbConfigdb.CheckedChanged -= value2;
			}
			_RdbConfigdb = value;
			if (_RdbConfigdb != null)
			{
				_RdbConfigdb.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnBrowseFilePath
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowseFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_btnBrowseFilePath != null)
			{
				_btnBrowseFilePath.Click -= value2;
			}
			_btnBrowseFilePath = value;
			if (_btnBrowseFilePath != null)
			{
				_btnBrowseFilePath.Click += value2;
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

	internal virtual Button btnViewExported
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnViewExported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnViewExported_Click;
			if (_btnViewExported != null)
			{
				_btnViewExported.Click -= value2;
			}
			_btnViewExported = value;
			if (_btnViewExported != null)
			{
				_btnViewExported.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbViewFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbViewFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbViewFileName_Enter;
			if (_cmbViewFileName != null)
			{
				_cmbViewFileName.Enter -= value2;
			}
			_cmbViewFileName = value;
			if (_cmbViewFileName != null)
			{
				_cmbViewFileName.Enter += value2;
			}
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

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual RadioButton optSTRs
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSTRs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSTRs = value;
		}
	}

	internal virtual RadioButton optAudits
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAudits;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAudits = value;
		}
	}

	internal virtual RadioButton optAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAdvance = value;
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

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog1 = value;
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

	internal virtual RadioButton optViewSTRs
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewSTRs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optViewSales_CheckedChanged;
			if (_optViewSTRs != null)
			{
				_optViewSTRs.CheckedChanged -= value2;
			}
			_optViewSTRs = value;
			if (_optViewSTRs != null)
			{
				_optViewSTRs.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewAudits
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewAudits;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optViewSales_CheckedChanged;
			if (_optViewAudits != null)
			{
				_optViewAudits.CheckedChanged -= value2;
			}
			_optViewAudits = value;
			if (_optViewAudits != null)
			{
				_optViewAudits.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optViewSales_CheckedChanged;
			if (_optViewAdvance != null)
			{
				_optViewAdvance.CheckedChanged -= value2;
			}
			_optViewAdvance = value;
			if (_optViewAdvance != null)
			{
				_optViewAdvance.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optViewSales_CheckedChanged;
			if (_optViewSales != null)
			{
				_optViewSales.CheckedChanged -= value2;
			}
			_optViewSales = value;
			if (_optViewSales != null)
			{
				_optViewSales.CheckedChanged += value2;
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

	internal virtual RadioButton optViewDP
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewDP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptViewSO_CheckedChanged;
			if (_optViewDP != null)
			{
				_optViewDP.CheckedChanged -= value2;
			}
			_optViewDP = value;
			if (_optViewDP != null)
			{
				_optViewDP.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewPR
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewPR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptViewSO_CheckedChanged;
			if (_optViewPR != null)
			{
				_optViewPR.CheckedChanged -= value2;
			}
			_optViewPR = value;
			if (_optViewPR != null)
			{
				_optViewPR.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewSR
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewSR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptViewSO_CheckedChanged;
			if (_optViewSR != null)
			{
				_optViewSR.CheckedChanged -= value2;
			}
			_optViewSR = value;
			if (_optViewSR != null)
			{
				_optViewSR.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton OptViewSO
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptViewSO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptViewSO_CheckedChanged;
			if (_OptViewSO != null)
			{
				_OptViewSO.CheckedChanged -= value2;
			}
			_OptViewSO = value;
			if (_OptViewSO != null)
			{
				_OptViewSO.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optViewLP
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewLP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptViewSO_CheckedChanged;
			if (_optViewLP != null)
			{
				_optViewLP.CheckedChanged -= value2;
			}
			_optViewLP = value;
			if (_optViewLP != null)
			{
				_optViewLP.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgTransferHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTransferHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTransferHistory = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual Button btnHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHistory_Click;
			if (_btnHistory != null)
			{
				_btnHistory.Click -= value2;
			}
			_btnHistory = value;
			if (_btnHistory != null)
			{
				_btnHistory.Click += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar7
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar7 = value;
		}
	}

	internal virtual GridEX grdImportHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdImportHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdImportHistory = value;
		}
	}

	internal virtual TabPage TabPgResolveError
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResolveError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResolveError = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual RadioButton optOut
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOut = value;
		}
	}

	internal virtual RadioButton optIn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optIn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optIn = value;
		}
	}

	internal virtual Button btnViewError
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnViewError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnViewError_Click;
			if (_btnViewError != null)
			{
				_btnViewError.Click -= value2;
			}
			_btnViewError = value;
			if (_btnViewError != null)
			{
				_btnViewError.Click += value2;
			}
		}
	}

	internal virtual Button btnResolveError
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResolveError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResolveError_Click;
			if (_btnResolveError != null)
			{
				_btnResolveError.Click -= value2;
			}
			_btnResolveError = value;
			if (_btnResolveError != null)
			{
				_btnResolveError.Click += value2;
			}
		}
	}

	internal virtual TextBox txtDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescription = value;
		}
	}

	internal virtual DateTimePicker dtpError
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpError = value;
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

	internal virtual TextBox txtFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFileName = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual RadioButton optPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optPayment = value;
		}
	}

	internal virtual RadioButton optViewPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optViewPayment = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label165
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label165;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label165 = value;
		}
	}

	internal virtual TextBox txtSAPEmailReceiver
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSAPEmailReceiver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSAPEmailReceiver = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox txtEmailCC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailCC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmailCC = value;
		}
	}

	internal virtual TextBox txtDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDBName = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual NumericUpDown txtAutoTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAutoTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAutoTime = value;
		}
	}

	internal virtual RadioButton rdbconfigOracle
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbconfigOracle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RdbConfigdb_CheckedChanged;
			if (_rdbconfigOracle != null)
			{
				_rdbconfigOracle.CheckedChanged -= value2;
			}
			_rdbconfigOracle = value;
			if (_rdbconfigOracle != null)
			{
				_rdbconfigOracle.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpOracle
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOracle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOracle = value;
		}
	}

	internal virtual ComboBox cboSupplierOracle
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierOracle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplierOracle = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Button btnUpdateOracle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateOracle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateOracle_Click;
			if (_btnUpdateOracle != null)
			{
				_btnUpdateOracle.Click -= value2;
			}
			_btnUpdateOracle = value;
			if (_btnUpdateOracle != null)
			{
				_btnUpdateOracle.Click += value2;
			}
		}
	}

	internal virtual TextBox txtHost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHost = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual TextBox txtPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPort = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox txtService
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtService = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual TextBox txtUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUser = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual TextBox txtpas
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtpas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtpas = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Button btnTestConnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTestConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTestConnection_Click;
			if (_btnTestConnection != null)
			{
				_btnTestConnection.Click -= value2;
			}
			_btnTestConnection = value;
			if (_btnTestConnection != null)
			{
				_btnTestConnection.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdbGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbGiftCard = value;
		}
	}

	internal virtual RadioButton optViewGiftCardSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _optViewGiftCardSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optViewSales_CheckedChanged;
			if (_optViewGiftCardSale != null)
			{
				_optViewGiftCardSale.CheckedChanged -= value2;
			}
			_optViewGiftCardSale = value;
			if (_optViewGiftCardSale != null)
			{
				_optViewGiftCardSale.CheckedChanged += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel2 = value;
		}
	}

	internal virtual TextBox txtOracleDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOracleDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOracleDBName = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual RadioButton RdbConfigFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _RdbConfigFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RdbConfigdb_CheckedChanged;
			if (_RdbConfigFile != null)
			{
				_RdbConfigFile.CheckedChanged -= value2;
			}
			_RdbConfigFile = value;
			if (_RdbConfigFile != null)
			{
				_RdbConfigFile.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStatus = value;
		}
	}

	internal virtual ProgressBar ProgressBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ProgressBar_Click;
			if (_ProgressBar != null)
			{
				_ProgressBar.Click -= value2;
			}
			_ProgressBar = value;
			if (_ProgressBar != null)
			{
				_ProgressBar.Click += value2;
			}
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual ComboBox cboSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier1 = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual ComboBox cboShop1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop1 = value;
		}
	}

	internal virtual Button btnShopMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShopMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShopMapping_Click;
			if (_btnShopMapping != null)
			{
				_btnShopMapping.Click -= value2;
			}
			_btnShopMapping = value;
			if (_btnShopMapping != null)
			{
				_btnShopMapping.Click += value2;
			}
		}
	}

	public bool SetfileConfig
	{
		set
		{
			RdbConfigFile.Checked = value;
		}
	}

	public frmSAPIntegration()
	{
		base.Load += frmSAPIntegeration_Load;
		base.KeyDown += frmSAPIntegration_KeyDown;
		__ENCAddToList(this);
		SAPDal = new SAPIntegrationDAL();
		conStringHANA = string.Empty;
		conHANA = null;
		CalledFrom = "Auto";
		Userid = 0;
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
		this.TabSAPIntegeration = new System.Windows.Forms.TabControl();
		this.TabPgConfiguration = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpOracle = new System.Windows.Forms.GroupBox();
		this.txtOracleDBName = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.btnTestConnection = new System.Windows.Forms.Button();
		this.txtUser = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtService = new System.Windows.Forms.TextBox();
		this.txtpas = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.txtPort = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.cboSupplierOracle = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnUpdateOracle = new System.Windows.Forms.Button();
		this.txtHost = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.rdbconfigOracle = new System.Windows.Forms.RadioButton();
		this.RdbConfigFile = new System.Windows.Forms.RadioButton();
		this.RdbConfigdb = new System.Windows.Forms.RadioButton();
		this.cboshop = new System.Windows.Forms.ComboBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtAutoTime = new System.Windows.Forms.NumericUpDown();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtEmailCC = new System.Windows.Forms.TextBox();
		this.Label165 = new System.Windows.Forms.Label();
		this.txtSAPEmailReceiver = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnBrowseFilePath = new System.Windows.Forms.Button();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnUpdateTextFileConfig = new System.Windows.Forms.Button();
		this.txtFilePath = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpSize = new System.Windows.Forms.GroupBox();
		this.grpLineitems = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.grdLineitems = new Janus.Windows.GridEX.GridEX();
		this.grpColor = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdColors = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdSizes = new Janus.Windows.GridEX.GridEX();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnShopMapping = new System.Windows.Forms.Button();
		this.cboShop1 = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.cboSupplier1 = new System.Windows.Forms.ComboBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtDBName = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.btnSaveConfig = new System.Windows.Forms.Button();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.txtIpAddress = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblUserName = new System.Windows.Forms.Label();
		this.lblIP = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtNetworkUserName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtPass = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TabPgImport = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnImport = new System.Windows.Forms.Button();
		this.btnConnect = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grpStatus = new System.Windows.Forms.GroupBox();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.btnLoadData = new System.Windows.Forms.Button();
		this.cmbFileName = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.rdbGrr = new System.Windows.Forms.RadioButton();
		this.rdbGrn = new System.Windows.Forms.RadioButton();
		this.rdbProduct = new System.Windows.Forms.RadioButton();
		this.btnImportFromFile = new System.Windows.Forms.Button();
		this.grpProducts = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdProducts = new Janus.Windows.GridEX.GridEX();
		this.TabPgExport = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.optAdvance = new System.Windows.Forms.RadioButton();
		this.optAudits = new System.Windows.Forms.RadioButton();
		this.optSTRs = new System.Windows.Forms.RadioButton();
		this.optPayment = new System.Windows.Forms.RadioButton();
		this.rdbGiftCard = new System.Windows.Forms.RadioButton();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
		this.optViewSales = new System.Windows.Forms.RadioButton();
		this.optViewAdvance = new System.Windows.Forms.RadioButton();
		this.optViewAudits = new System.Windows.Forms.RadioButton();
		this.optViewSTRs = new System.Windows.Forms.RadioButton();
		this.optViewPayment = new System.Windows.Forms.RadioButton();
		this.optViewGiftCardSale = new System.Windows.Forms.RadioButton();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optViewLP = new System.Windows.Forms.RadioButton();
		this.optViewDP = new System.Windows.Forms.RadioButton();
		this.optViewPR = new System.Windows.Forms.RadioButton();
		this.optViewSR = new System.Windows.Forms.RadioButton();
		this.OptViewSO = new System.Windows.Forms.RadioButton();
		this.btnViewExported = new System.Windows.Forms.Button();
		this.cmbViewFileName = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnSaleLoad = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
		this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdCreditCardSales = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar6 = new Candela.uiCtrlGridBar();
		this.grpSales = new System.Windows.Forms.GroupBox();
		this.grdSalesData = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.TabPgTransferHistory = new System.Windows.Forms.TabPage();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.grdImportHistory = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar7 = new Candela.uiCtrlGridBar();
		this.btnHistory = new System.Windows.Forms.Button();
		this.TabPgResolveError = new System.Windows.Forms.TabPage();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.optOut = new System.Windows.Forms.RadioButton();
		this.optIn = new System.Windows.Forms.RadioButton();
		this.btnViewError = new System.Windows.Forms.Button();
		this.btnResolveError = new System.Windows.Forms.Button();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.dtpError = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtFileName = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnExport = new System.Windows.Forms.Button();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.TabSAPIntegeration.SuspendLayout();
		this.TabPgConfiguration.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpOracle.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtAutoTime).BeginInit();
		this.grpSize.SuspendLayout();
		this.grpLineitems.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLineitems).BeginInit();
		this.grpColor.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdColors).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdSizes).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.TabPgImport.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpStatus.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.grpProducts.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProducts).BeginInit();
		this.TabPgExport.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.FlowLayoutPanel2.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCreditCardSales).BeginInit();
		this.grpSales.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSalesData).BeginInit();
		this.TabPgTransferHistory.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdImportHistory).BeginInit();
		this.TabPgResolveError.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSAPIntegeration.Controls.Add(this.TabPgConfiguration);
		this.TabSAPIntegeration.Controls.Add(this.TabPgImport);
		this.TabSAPIntegeration.Controls.Add(this.TabPgExport);
		this.TabSAPIntegeration.Controls.Add(this.TabPgTransferHistory);
		this.TabSAPIntegeration.Controls.Add(this.TabPgResolveError);
		System.Windows.Forms.TabControl tabSAPIntegeration = this.TabSAPIntegeration;
		System.Drawing.Point location = new System.Drawing.Point(1, 0);
		tabSAPIntegeration.Location = location;
		System.Windows.Forms.TabControl tabSAPIntegeration2 = this.TabSAPIntegeration;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSAPIntegeration2.Margin = margin;
		this.TabSAPIntegeration.Name = "TabSAPIntegeration";
		System.Windows.Forms.TabControl tabSAPIntegeration3 = this.TabSAPIntegeration;
		location = new System.Drawing.Point(0, 0);
		tabSAPIntegeration3.Padding = location;
		this.TabSAPIntegeration.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSAPIntegeration4 = this.TabSAPIntegeration;
		System.Drawing.Size size = new System.Drawing.Size(1028, 549);
		tabSAPIntegeration4.Size = size;
		this.TabSAPIntegeration.TabIndex = 12;
		this.TabPgConfiguration.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgConfiguration = this.TabPgConfiguration;
		location = new System.Drawing.Point(4, 22);
		tabPgConfiguration.Location = location;
		System.Windows.Forms.TabPage tabPgConfiguration2 = this.TabPgConfiguration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgConfiguration2.Margin = margin;
		this.TabPgConfiguration.Name = "TabPgConfiguration";
		System.Windows.Forms.TabPage tabPgConfiguration3 = this.TabPgConfiguration;
		size = new System.Drawing.Size(1020, 523);
		tabPgConfiguration3.Size = size;
		this.TabPgConfiguration.TabIndex = 0;
		this.TabPgConfiguration.Text = "Configuration";
		this.TabPgConfiguration.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpOracle);
		this.GroupBox1.Controls.Add(this.GroupBox9);
		this.GroupBox1.Controls.Add(this.cboshop);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.grpSize);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtNetworkUserName);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.txtPass);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1020, 523);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpOracle.Controls.Add(this.txtOracleDBName);
		this.grpOracle.Controls.Add(this.Label19);
		this.grpOracle.Controls.Add(this.btnTestConnection);
		this.grpOracle.Controls.Add(this.txtUser);
		this.grpOracle.Controls.Add(this.Label15);
		this.grpOracle.Controls.Add(this.txtService);
		this.grpOracle.Controls.Add(this.txtpas);
		this.grpOracle.Controls.Add(this.Label14);
		this.grpOracle.Controls.Add(this.Label18);
		this.grpOracle.Controls.Add(this.txtPort);
		this.grpOracle.Controls.Add(this.Label13);
		this.grpOracle.Controls.Add(this.cboSupplierOracle);
		this.grpOracle.Controls.Add(this.Label16);
		this.grpOracle.Controls.Add(this.btnUpdateOracle);
		this.grpOracle.Controls.Add(this.txtHost);
		this.grpOracle.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox3 = this.grpOracle;
		location = new System.Drawing.Point(679, 70);
		groupBox3.Location = location;
		this.grpOracle.Name = "grpOracle";
		System.Windows.Forms.GroupBox groupBox4 = this.grpOracle;
		size = new System.Drawing.Size(303, 250);
		groupBox4.Size = size;
		this.grpOracle.TabIndex = 49;
		this.grpOracle.TabStop = false;
		this.grpOracle.Text = "Configuration";
		System.Windows.Forms.TextBox textBox = this.txtOracleDBName;
		location = new System.Drawing.Point(121, 96);
		textBox.Location = location;
		this.txtOracleDBName.Name = "txtOracleDBName";
		System.Windows.Forms.TextBox textBox2 = this.txtOracleDBName;
		size = new System.Drawing.Size(170, 20);
		textBox2.Size = size;
		this.txtOracleDBName.TabIndex = 3;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label = this.Label19;
		location = new System.Drawing.Point(8, 101);
		label.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label2 = this.Label19;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label19.TabIndex = 21;
		this.Label19.Text = "DB Name";
		System.Windows.Forms.Button button = this.btnTestConnection;
		location = new System.Drawing.Point(187, 217);
		button.Location = location;
		this.btnTestConnection.Name = "btnTestConnection";
		System.Windows.Forms.Button button2 = this.btnTestConnection;
		size = new System.Drawing.Size(104, 27);
		button2.Size = size;
		this.btnTestConnection.TabIndex = 8;
		this.btnTestConnection.Text = "Test Connection";
		this.btnTestConnection.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtUser;
		location = new System.Drawing.Point(121, 122);
		textBox3.Location = location;
		this.txtUser.Name = "txtUser";
		System.Windows.Forms.TextBox textBox4 = this.txtUser;
		size = new System.Drawing.Size(170, 20);
		textBox4.Size = size;
		this.txtUser.TabIndex = 4;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label15;
		location = new System.Drawing.Point(8, 152);
		label3.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label4 = this.Label15;
		size = new System.Drawing.Size(56, 13);
		label4.Size = size;
		this.Label15.TabIndex = 18;
		this.Label15.Text = "Password:";
		System.Windows.Forms.TextBox textBox5 = this.txtService;
		location = new System.Drawing.Point(121, 70);
		textBox5.Location = location;
		this.txtService.Name = "txtService";
		System.Windows.Forms.TextBox textBox6 = this.txtService;
		size = new System.Drawing.Size(170, 20);
		textBox6.Size = size;
		this.txtService.TabIndex = 2;
		System.Windows.Forms.TextBox textBox7 = this.txtpas;
		location = new System.Drawing.Point(121, 148);
		textBox7.Location = location;
		this.txtpas.Name = "txtpas";
		System.Windows.Forms.TextBox textBox8 = this.txtpas;
		size = new System.Drawing.Size(170, 20);
		textBox8.Size = size;
		this.txtpas.TabIndex = 5;
		this.txtpas.UseSystemPasswordChar = true;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label14;
		location = new System.Drawing.Point(8, 75);
		label5.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label6 = this.Label14;
		size = new System.Drawing.Size(77, 13);
		label6.Size = size;
		this.Label14.TabIndex = 18;
		this.Label14.Text = "Service Name:";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label18;
		location = new System.Drawing.Point(8, 126);
		label7.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label8 = this.Label18;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.Label18.TabIndex = 17;
		this.Label18.Text = "User ID: ";
		System.Windows.Forms.TextBox textBox9 = this.txtPort;
		location = new System.Drawing.Point(121, 44);
		textBox9.Location = location;
		this.txtPort.Name = "txtPort";
		System.Windows.Forms.TextBox textBox10 = this.txtPort;
		size = new System.Drawing.Size(170, 20);
		textBox10.Size = size;
		this.txtPort.TabIndex = 1;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(8, 50);
		label9.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label10 = this.Label13;
		size = new System.Drawing.Size(29, 13);
		label10.Size = size;
		this.Label13.TabIndex = 16;
		this.Label13.Text = "Port:";
		this.cboSupplierOracle.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplierOracle;
		location = new System.Drawing.Point(121, 174);
		comboBox.Location = location;
		this.cboSupplierOracle.Name = "cboSupplierOracle";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplierOracle;
		size = new System.Drawing.Size(170, 21);
		comboBox2.Size = size;
		this.cboSupplierOracle.TabIndex = 6;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label16;
		location = new System.Drawing.Point(8, 180);
		label11.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label12 = this.Label16;
		size = new System.Drawing.Size(82, 13);
		label12.Size = size;
		this.Label16.TabIndex = 14;
		this.Label16.Text = "Default Supplier";
		System.Windows.Forms.Button button3 = this.btnUpdateOracle;
		location = new System.Drawing.Point(11, 217);
		button3.Location = location;
		this.btnUpdateOracle.Name = "btnUpdateOracle";
		System.Windows.Forms.Button button4 = this.btnUpdateOracle;
		size = new System.Drawing.Size(170, 27);
		button4.Size = size;
		this.btnUpdateOracle.TabIndex = 7;
		this.btnUpdateOracle.Text = "Save";
		this.btnUpdateOracle.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtHost;
		location = new System.Drawing.Point(121, 18);
		textBox11.Location = location;
		this.txtHost.Name = "txtHost";
		System.Windows.Forms.TextBox textBox12 = this.txtHost;
		size = new System.Drawing.Size(170, 20);
		textBox12.Size = size;
		this.txtHost.TabIndex = 0;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label17;
		location = new System.Drawing.Point(8, 23);
		label13.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label14 = this.Label17;
		size = new System.Drawing.Size(32, 13);
		label14.Size = size;
		this.Label17.TabIndex = 5;
		this.Label17.Text = "Host:";
		this.GroupBox9.Controls.Add(this.rdbconfigOracle);
		this.GroupBox9.Controls.Add(this.RdbConfigFile);
		this.GroupBox9.Controls.Add(this.RdbConfigdb);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox9;
		location = new System.Drawing.Point(8, 17);
		groupBox5.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox9;
		size = new System.Drawing.Size(646, 47);
		groupBox6.Size = size;
		this.GroupBox9.TabIndex = 1;
		this.GroupBox9.TabStop = false;
		this.rdbconfigOracle.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbconfigOracle;
		location = new System.Drawing.Point(395, 19);
		radioButton.Location = location;
		this.rdbconfigOracle.Name = "rdbconfigOracle";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbconfigOracle;
		size = new System.Drawing.Size(131, 17);
		radioButton2.Size = size;
		this.rdbconfigOracle.TabIndex = 2;
		this.rdbconfigOracle.Text = "Integration with Oracle";
		this.rdbconfigOracle.UseVisualStyleBackColor = true;
		this.RdbConfigFile.AutoSize = true;
		System.Windows.Forms.RadioButton rdbConfigFile = this.RdbConfigFile;
		location = new System.Drawing.Point(193, 19);
		rdbConfigFile.Location = location;
		this.RdbConfigFile.Name = "RdbConfigFile";
		System.Windows.Forms.RadioButton rdbConfigFile2 = this.RdbConfigFile;
		size = new System.Drawing.Size(181, 17);
		rdbConfigFile2.Size = size;
		this.RdbConfigFile.TabIndex = 1;
		this.RdbConfigFile.Text = "Integration with SAP via Text File";
		this.RdbConfigFile.UseVisualStyleBackColor = true;
		this.RdbConfigdb.AutoSize = true;
		this.RdbConfigdb.Checked = true;
		System.Windows.Forms.RadioButton rdbConfigdb = this.RdbConfigdb;
		location = new System.Drawing.Point(7, 19);
		rdbConfigdb.Location = location;
		this.RdbConfigdb.Name = "RdbConfigdb";
		System.Windows.Forms.RadioButton rdbConfigdb2 = this.RdbConfigdb;
		size = new System.Drawing.Size(156, 17);
		rdbConfigdb2.Size = size;
		this.RdbConfigdb.TabIndex = 0;
		this.RdbConfigdb.TabStop = true;
		this.RdbConfigdb.Text = "Integration with SAP via DB";
		this.RdbConfigdb.UseVisualStyleBackColor = true;
		this.cboshop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboshop;
		location = new System.Drawing.Point(432, 396);
		comboBox3.Location = location;
		this.cboshop.Name = "cboshop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboshop;
		size = new System.Drawing.Size(170, 21);
		comboBox4.Size = size;
		this.cboshop.TabIndex = 2;
		this.cboshop.Visible = false;
		this.GroupBox5.Controls.Add(this.txtAutoTime);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.txtEmailCC);
		this.GroupBox5.Controls.Add(this.Label165);
		this.GroupBox5.Controls.Add(this.txtSAPEmailReceiver);
		this.GroupBox5.Controls.Add(this.Label10);
		this.GroupBox5.Controls.Add(this.btnBrowseFilePath);
		this.GroupBox5.Controls.Add(this.cboSupplier);
		this.GroupBox5.Controls.Add(this.Label6);
		this.GroupBox5.Controls.Add(this.btnUpdateTextFileConfig);
		this.GroupBox5.Controls.Add(this.txtFilePath);
		this.GroupBox5.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(319, 70);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(335, 226);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 13;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Configuration";
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtAutoTime;
		location = new System.Drawing.Point(121, 97);
		numericUpDown.Location = location;
		this.txtAutoTime.Name = "txtAutoTime";
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtAutoTime;
		size = new System.Drawing.Size(170, 20);
		numericUpDown2.Size = size;
		this.txtAutoTime.TabIndex = 2;
		this.txtAutoTime.Tag = "";
		this.txtAutoTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(9, 163);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(106, 19);
		label16.Size = size;
		this.Label11.TabIndex = 48;
		this.Label11.Text = "SAP Email CC ";
		System.Windows.Forms.TextBox textBox13 = this.txtEmailCC;
		location = new System.Drawing.Point(121, 158);
		textBox13.Location = location;
		this.txtEmailCC.MaxLength = 250;
		this.txtEmailCC.Name = "txtEmailCC";
		System.Windows.Forms.TextBox textBox14 = this.txtEmailCC;
		size = new System.Drawing.Size(170, 20);
		textBox14.Size = size;
		this.txtEmailCC.TabIndex = 4;
		this.txtEmailCC.Tag = "";
		System.Windows.Forms.Label label17 = this.Label165;
		location = new System.Drawing.Point(9, 133);
		label17.Location = location;
		this.Label165.Name = "Label165";
		System.Windows.Forms.Label label18 = this.Label165;
		size = new System.Drawing.Size(106, 19);
		label18.Size = size;
		this.Label165.TabIndex = 46;
		this.Label165.Text = "SAP Email Receiver";
		System.Windows.Forms.TextBox textBox15 = this.txtSAPEmailReceiver;
		location = new System.Drawing.Point(121, 128);
		textBox15.Location = location;
		this.txtSAPEmailReceiver.MaxLength = 50;
		this.txtSAPEmailReceiver.Name = "txtSAPEmailReceiver";
		System.Windows.Forms.TextBox textBox16 = this.txtSAPEmailReceiver;
		size = new System.Drawing.Size(170, 20);
		textBox16.Size = size;
		this.txtSAPEmailReceiver.TabIndex = 3;
		this.txtSAPEmailReceiver.Tag = "";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(8, 103);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(107, 13);
		label20.Size = size;
		this.Label10.TabIndex = 15;
		this.Label10.Text = "Auto Sync After (Min)";
		System.Windows.Forms.Button button5 = this.btnBrowseFilePath;
		location = new System.Drawing.Point(300, 37);
		button5.Location = location;
		this.btnBrowseFilePath.Name = "btnBrowseFilePath";
		System.Windows.Forms.Button button6 = this.btnBrowseFilePath;
		size = new System.Drawing.Size(24, 20);
		button6.Size = size;
		this.btnBrowseFilePath.TabIndex = 1;
		this.btnBrowseFilePath.Text = "...";
		this.btnBrowseFilePath.UseVisualStyleBackColor = true;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplier;
		location = new System.Drawing.Point(121, 67);
		comboBox5.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplier;
		size = new System.Drawing.Size(170, 21);
		comboBox6.Size = size;
		this.cboSupplier.TabIndex = 1;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(8, 75);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(82, 13);
		label22.Size = size;
		this.Label6.TabIndex = 14;
		this.Label6.Text = "Default Supplier";
		System.Windows.Forms.Button button7 = this.btnUpdateTextFileConfig;
		location = new System.Drawing.Point(121, 186);
		button7.Location = location;
		this.btnUpdateTextFileConfig.Name = "btnUpdateTextFileConfig";
		System.Windows.Forms.Button button8 = this.btnUpdateTextFileConfig;
		size = new System.Drawing.Size(170, 27);
		button8.Size = size;
		this.btnUpdateTextFileConfig.TabIndex = 5;
		this.btnUpdateTextFileConfig.Text = "Save";
		this.btnUpdateTextFileConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox17 = this.txtFilePath;
		location = new System.Drawing.Point(121, 38);
		textBox17.Location = location;
		this.txtFilePath.Name = "txtFilePath";
		System.Windows.Forms.TextBox textBox18 = this.txtFilePath;
		size = new System.Drawing.Size(170, 20);
		textBox18.Size = size;
		this.txtFilePath.TabIndex = 0;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label4;
		location = new System.Drawing.Point(8, 45);
		label23.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label24 = this.Label4;
		size = new System.Drawing.Size(51, 13);
		label24.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "File Path:";
		this.grpSize.Controls.Add(this.grpLineitems);
		this.grpSize.Controls.Add(this.UiCtrlGridBar2);
		this.grpSize.Controls.Add(this.grdSizes);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSize;
		location = new System.Drawing.Point(17, 332);
		groupBox9.Location = location;
		this.grpSize.Name = "grpSize";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSize;
		size = new System.Drawing.Size(227, 180);
		groupBox10.Size = size;
		this.grpSize.TabIndex = 10;
		this.grpSize.TabStop = false;
		this.grpSize.Text = "Sizes";
		this.grpSize.Visible = false;
		this.grpLineitems.Controls.Add(this.UiCtrlGridBar4);
		this.grpLineitems.Controls.Add(this.grpColor);
		this.grpLineitems.Controls.Add(this.grdLineitems);
		System.Windows.Forms.GroupBox groupBox11 = this.grpLineitems;
		location = new System.Drawing.Point(20, 45);
		groupBox11.Location = location;
		this.grpLineitems.Name = "grpLineitems";
		System.Windows.Forms.GroupBox groupBox12 = this.grpLineitems;
		size = new System.Drawing.Size(174, 137);
		groupBox12.Size = size;
		this.grpLineitems.TabIndex = 12;
		this.grpLineitems.TabStop = false;
		this.grpLineitems.Tag = "";
		this.grpLineitems.Text = "Line Items";
		this.grpLineitems.Visible = false;
		this.UiCtrlGridBar4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdLineitems;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(165, 26);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar4.TabIndex = 8;
		this.UiCtrlGridBar4.TabStop = false;
		this.grdLineitems.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdLineitems.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdLineitems.ColumnAutoResize = true;
		this.grdLineitems.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdLineitems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdLineitems.GroupByBoxVisible = false;
		this.grdLineitems.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdLineitems;
		location = new System.Drawing.Point(5, 48);
		gridEX.Location = location;
		this.grdLineitems.Name = "grdLineitems";
		this.grdLineitems.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdLineitems;
		size = new System.Drawing.Size(163, 83);
		gridEX2.Size = size;
		this.grdLineitems.TabIndex = 7;
		this.grdLineitems.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdLineitems.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpColor.Controls.Add(this.UiCtrlGridBar1);
		this.grpColor.Controls.Add(this.grdColors);
		System.Windows.Forms.GroupBox groupBox13 = this.grpColor;
		location = new System.Drawing.Point(61, 52);
		groupBox13.Location = location;
		this.grpColor.Name = "grpColor";
		System.Windows.Forms.GroupBox groupBox14 = this.grpColor;
		size = new System.Drawing.Size(146, 174);
		groupBox14.Size = size;
		this.grpColor.TabIndex = 11;
		this.grpColor.TabStop = false;
		this.grpColor.Text = "Colors";
		this.grpColor.Visible = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 12);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdColors;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(137, 26);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdColors.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdColors.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdColors.ColumnAutoResize = true;
		this.grdColors.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdColors.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdColors.GroupByBoxVisible = false;
		this.grdColors.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdColors;
		location = new System.Drawing.Point(5, 20);
		gridEX3.Location = location;
		this.grdColors.Name = "grdColors";
		this.grdColors.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdColors;
		size = new System.Drawing.Size(62, 57);
		gridEX4.Size = size;
		this.grdColors.TabIndex = 6;
		this.grdColors.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdColors.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 12);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSizes;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(217, 26);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar2.TabIndex = 7;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdSizes.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSizes.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSizes.ColumnAutoResize = true;
		this.grdSizes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSizes.GroupByBoxVisible = false;
		this.grdSizes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdSizes;
		location = new System.Drawing.Point(6, 45);
		gridEX5.Location = location;
		this.grdSizes.Name = "grdSizes";
		this.grdSizes.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdSizes;
		size = new System.Drawing.Size(215, 129);
		gridEX6.Size = size;
		this.grdSizes.TabIndex = 5;
		this.grdSizes.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSizes.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox3.Controls.Add(this.btnShopMapping);
		this.GroupBox3.Controls.Add(this.cboShop1);
		this.GroupBox3.Controls.Add(this.Label21);
		this.GroupBox3.Controls.Add(this.cboSupplier1);
		this.GroupBox3.Controls.Add(this.Label20);
		this.GroupBox3.Controls.Add(this.txtDBName);
		this.GroupBox3.Controls.Add(this.Label12);
		this.GroupBox3.Controls.Add(this.btnSaveConfig);
		this.GroupBox3.Controls.Add(this.txtUserName);
		this.GroupBox3.Controls.Add(this.txtIpAddress);
		this.GroupBox3.Controls.Add(this.lblPassword);
		this.GroupBox3.Controls.Add(this.txtPassword);
		this.GroupBox3.Controls.Add(this.lblUserName);
		this.GroupBox3.Controls.Add(this.lblIP);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(7, 70);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(306, 256);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Configuration";
		System.Windows.Forms.Button button9 = this.btnShopMapping;
		location = new System.Drawing.Point(4, 224);
		button9.Location = location;
		this.btnShopMapping.Name = "btnShopMapping";
		System.Windows.Forms.Button button10 = this.btnShopMapping;
		size = new System.Drawing.Size(116, 27);
		button10.Size = size;
		this.btnShopMapping.TabIndex = 51;
		this.btnShopMapping.Text = "Shop Mapping";
		this.btnShopMapping.UseVisualStyleBackColor = true;
		this.cboShop1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboShop1;
		location = new System.Drawing.Point(123, 154);
		comboBox7.Location = location;
		this.cboShop1.Name = "cboShop1";
		System.Windows.Forms.ComboBox comboBox8 = this.cboShop1;
		size = new System.Drawing.Size(170, 21);
		comboBox8.Size = size;
		this.cboShop1.TabIndex = 50;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label21;
		location = new System.Drawing.Point(6, 159);
		label25.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label26 = this.Label21;
		size = new System.Drawing.Size(114, 13);
		label26.Size = size;
		this.Label21.TabIndex = 18;
		this.Label21.Text = "Default Shop for GRN:";
		this.cboSupplier1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboSupplier1;
		location = new System.Drawing.Point(123, 126);
		comboBox9.Location = location;
		this.cboSupplier1.Name = "cboSupplier1";
		System.Windows.Forms.ComboBox comboBox10 = this.cboSupplier1;
		size = new System.Drawing.Size(170, 21);
		comboBox10.Size = size;
		this.cboSupplier1.TabIndex = 16;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label20;
		location = new System.Drawing.Point(5, 131);
		label27.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label28 = this.Label20;
		size = new System.Drawing.Size(85, 13);
		label28.Size = size;
		this.Label20.TabIndex = 15;
		this.Label20.Text = "Default Supplier:";
		System.Windows.Forms.TextBox textBox19 = this.txtDBName;
		location = new System.Drawing.Point(123, 51);
		textBox19.Location = location;
		this.txtDBName.Name = "txtDBName";
		System.Windows.Forms.TextBox textBox20 = this.txtDBName;
		size = new System.Drawing.Size(170, 20);
		textBox20.Size = size;
		this.txtDBName.TabIndex = 1;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label12;
		location = new System.Drawing.Point(7, 53);
		label29.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label30 = this.Label12;
		size = new System.Drawing.Size(56, 13);
		label30.Size = size;
		this.Label12.TabIndex = 14;
		this.Label12.Text = "DB Name:";
		System.Windows.Forms.Button button11 = this.btnSaveConfig;
		location = new System.Drawing.Point(123, 185);
		button11.Location = location;
		this.btnSaveConfig.Name = "btnSaveConfig";
		System.Windows.Forms.Button button12 = this.btnSaveConfig;
		size = new System.Drawing.Size(170, 27);
		button12.Size = size;
		this.btnSaveConfig.TabIndex = 4;
		this.btnSaveConfig.Text = "Update Credentials";
		this.btnSaveConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox21 = this.txtUserName;
		location = new System.Drawing.Point(123, 77);
		textBox21.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox22 = this.txtUserName;
		size = new System.Drawing.Size(170, 20);
		textBox22.Size = size;
		this.txtUserName.TabIndex = 2;
		System.Windows.Forms.TextBox textBox23 = this.txtIpAddress;
		location = new System.Drawing.Point(123, 25);
		textBox23.Location = location;
		this.txtIpAddress.Name = "txtIpAddress";
		System.Windows.Forms.TextBox textBox24 = this.txtIpAddress;
		size = new System.Drawing.Size(170, 20);
		textBox24.Size = size;
		this.txtIpAddress.TabIndex = 0;
		this.lblPassword.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblPassword;
		location = new System.Drawing.Point(7, 103);
		label31.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label32 = this.lblPassword;
		size = new System.Drawing.Size(56, 13);
		label32.Size = size;
		this.lblPassword.TabIndex = 7;
		this.lblPassword.Text = "Password:";
		System.Windows.Forms.TextBox textBox25 = this.txtPassword;
		location = new System.Drawing.Point(123, 101);
		textBox25.Location = location;
		this.txtPassword.Name = "txtPassword";
		System.Windows.Forms.TextBox textBox26 = this.txtPassword;
		size = new System.Drawing.Size(170, 20);
		textBox26.Size = size;
		this.txtPassword.TabIndex = 3;
		this.txtPassword.UseSystemPasswordChar = true;
		this.lblUserName.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblUserName;
		location = new System.Drawing.Point(7, 81);
		label33.Location = location;
		this.lblUserName.Name = "lblUserName";
		System.Windows.Forms.Label label34 = this.lblUserName;
		size = new System.Drawing.Size(63, 13);
		label34.Size = size;
		this.lblUserName.TabIndex = 6;
		this.lblUserName.Text = "User Name:";
		this.lblIP.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblIP;
		location = new System.Drawing.Point(8, 26);
		label35.Location = location;
		this.lblIP.Name = "lblIP";
		System.Windows.Forms.Label label36 = this.lblIP;
		size = new System.Drawing.Size(61, 13);
		label36.Size = size;
		this.lblIP.TabIndex = 5;
		this.lblIP.Text = "IP Address:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label5;
		location = new System.Drawing.Point(316, 404);
		label37.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label38 = this.Label5;
		size = new System.Drawing.Size(32, 13);
		label38.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "Shop";
		this.Label5.Visible = false;
		System.Windows.Forms.TextBox textBox27 = this.txtNetworkUserName;
		location = new System.Drawing.Point(432, 340);
		textBox27.Location = location;
		this.txtNetworkUserName.Name = "txtNetworkUserName";
		System.Windows.Forms.TextBox textBox28 = this.txtNetworkUserName;
		size = new System.Drawing.Size(170, 20);
		textBox28.Size = size;
		this.txtNetworkUserName.TabIndex = 0;
		this.txtNetworkUserName.Visible = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label3;
		location = new System.Drawing.Point(315, 347);
		label39.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label40 = this.Label3;
		size = new System.Drawing.Size(106, 13);
		label40.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "Network User Name:";
		this.Label3.Visible = false;
		System.Windows.Forms.TextBox textBox29 = this.txtPass;
		location = new System.Drawing.Point(432, 366);
		textBox29.Location = location;
		this.txtPass.Name = "txtPass";
		System.Windows.Forms.TextBox textBox30 = this.txtPass;
		size = new System.Drawing.Size(170, 20);
		textBox30.Size = size;
		this.txtPass.TabIndex = 1;
		this.txtPass.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label2;
		location = new System.Drawing.Point(315, 373);
		label41.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label42 = this.Label2;
		size = new System.Drawing.Size(56, 13);
		label42.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Password:";
		this.Label2.Visible = false;
		this.TabPgImport.Controls.Add(this.GroupBox4);
		this.TabPgImport.Controls.Add(this.GroupBox6);
		this.TabPgImport.Controls.Add(this.grpProducts);
		System.Windows.Forms.TabPage tabPgImport = this.TabPgImport;
		location = new System.Drawing.Point(4, 22);
		tabPgImport.Location = location;
		this.TabPgImport.Name = "TabPgImport";
		System.Windows.Forms.TabPage tabPgImport2 = this.TabPgImport;
		margin = new System.Windows.Forms.Padding(3);
		tabPgImport2.Padding = margin;
		System.Windows.Forms.TabPage tabPgImport3 = this.TabPgImport;
		size = new System.Drawing.Size(1020, 523);
		tabPgImport3.Size = size;
		this.TabPgImport.TabIndex = 3;
		this.TabPgImport.Text = "Import Data";
		this.TabPgImport.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.btnImport);
		this.GroupBox4.Controls.Add(this.btnConnect);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox4;
		location = new System.Drawing.Point(7, 347);
		groupBox17.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox4;
		size = new System.Drawing.Size(286, 111);
		groupBox18.Size = size;
		this.GroupBox4.TabIndex = 14;
		this.GroupBox4.TabStop = false;
		this.btnImport.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnImport;
		location = new System.Drawing.Point(6, 60);
		button13.Location = location;
		this.btnImport.Name = "btnImport";
		System.Windows.Forms.Button button14 = this.btnImport;
		size = new System.Drawing.Size(268, 38);
		button14.Size = size;
		this.btnImport.TabIndex = 3;
		this.btnImport.Text = "Import Product";
		this.btnImport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnConnect;
		location = new System.Drawing.Point(6, 16);
		button15.Location = location;
		this.btnConnect.Name = "btnConnect";
		System.Windows.Forms.Button button16 = this.btnConnect;
		size = new System.Drawing.Size(268, 38);
		button16.Size = size;
		this.btnConnect.TabIndex = 0;
		this.btnConnect.Text = "Load Product";
		this.btnConnect.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.grpStatus);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.btnImportFromFile);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(8, 5);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(286, 341);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 13;
		this.GroupBox6.TabStop = false;
		this.grpStatus.Controls.Add(this.ProgressBar);
		System.Windows.Forms.GroupBox groupBox21 = this.grpStatus;
		location = new System.Drawing.Point(0, 63);
		groupBox21.Location = location;
		this.grpStatus.Name = "grpStatus";
		System.Windows.Forms.GroupBox groupBox22 = this.grpStatus;
		size = new System.Drawing.Size(286, 63);
		groupBox22.Size = size;
		this.grpStatus.TabIndex = 9;
		this.grpStatus.TabStop = false;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar;
		location = new System.Drawing.Point(6, 19);
		progressBar.Location = location;
		this.ProgressBar.Name = "ProgressBar";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar;
		size = new System.Drawing.Size(268, 35);
		progressBar2.Size = size;
		this.ProgressBar.TabIndex = 2;
		this.GroupBox8.Controls.Add(this.btnLoadData);
		this.GroupBox8.Controls.Add(this.cmbFileName);
		this.GroupBox8.Controls.Add(this.Label1);
		this.GroupBox8.Controls.Add(this.rdbGrr);
		this.GroupBox8.Controls.Add(this.rdbGrn);
		this.GroupBox8.Controls.Add(this.rdbProduct);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		location = new System.Drawing.Point(0, 129);
		groupBox23.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(280, 197);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 2;
		this.GroupBox8.TabStop = false;
		System.Windows.Forms.Button button17 = this.btnLoadData;
		location = new System.Drawing.Point(6, 146);
		button17.Location = location;
		this.btnLoadData.Name = "btnLoadData";
		System.Windows.Forms.Button button18 = this.btnLoadData;
		size = new System.Drawing.Size(268, 38);
		button18.Size = size;
		this.btnLoadData.TabIndex = 5;
		this.btnLoadData.Text = "Load Data";
		this.btnLoadData.UseVisualStyleBackColor = true;
		this.cmbFileName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbFileName;
		location = new System.Drawing.Point(88, 111);
		comboBox11.Location = location;
		this.cmbFileName.Name = "cmbFileName";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbFileName;
		size = new System.Drawing.Size(186, 21);
		comboBox12.Size = size;
		this.cmbFileName.TabIndex = 4;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label1;
		location = new System.Drawing.Point(7, 114);
		label43.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label44 = this.Label1;
		size = new System.Drawing.Size(75, 13);
		label44.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Session Name";
		this.rdbGrr.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbGrr;
		location = new System.Drawing.Point(10, 85);
		radioButton3.Location = location;
		this.rdbGrr.Name = "rdbGrr";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbGrr;
		size = new System.Drawing.Size(75, 17);
		radioButton4.Size = size;
		this.rdbGrr.TabIndex = 2;
		this.rdbGrr.TabStop = true;
		this.rdbGrr.Text = "View GRR";
		this.rdbGrr.UseVisualStyleBackColor = true;
		this.rdbGrn.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdbGrn;
		location = new System.Drawing.Point(10, 51);
		radioButton5.Location = location;
		this.rdbGrn.Name = "rdbGrn";
		System.Windows.Forms.RadioButton radioButton6 = this.rdbGrn;
		size = new System.Drawing.Size(75, 17);
		radioButton6.Size = size;
		this.rdbGrn.TabIndex = 1;
		this.rdbGrn.TabStop = true;
		this.rdbGrn.Text = "View GRN";
		this.rdbGrn.UseVisualStyleBackColor = true;
		this.rdbProduct.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdbProduct;
		location = new System.Drawing.Point(10, 19);
		radioButton7.Location = location;
		this.rdbProduct.Name = "rdbProduct";
		System.Windows.Forms.RadioButton radioButton8 = this.rdbProduct;
		size = new System.Drawing.Size(88, 17);
		radioButton8.Size = size;
		this.rdbProduct.TabIndex = 0;
		this.rdbProduct.TabStop = true;
		this.rdbProduct.Text = "View Product";
		this.rdbProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnImportFromFile;
		location = new System.Drawing.Point(6, 19);
		button19.Location = location;
		this.btnImportFromFile.Name = "btnImportFromFile";
		System.Windows.Forms.Button button20 = this.btnImportFromFile;
		size = new System.Drawing.Size(268, 38);
		button20.Size = size;
		this.btnImportFromFile.TabIndex = 0;
		this.btnImportFromFile.Text = "Import Data";
		this.btnImportFromFile.UseVisualStyleBackColor = true;
		this.grpProducts.Controls.Add(this.UiCtrlGridBar3);
		this.grpProducts.Controls.Add(this.grdProducts);
		System.Windows.Forms.GroupBox groupBox25 = this.grpProducts;
		location = new System.Drawing.Point(300, 5);
		groupBox25.Location = location;
		this.grpProducts.Name = "grpProducts";
		System.Windows.Forms.GroupBox groupBox26 = this.grpProducts;
		size = new System.Drawing.Size(717, 515);
		groupBox26.Size = size;
		this.grpProducts.TabIndex = 12;
		this.grpProducts.TabStop = false;
		this.grpProducts.Text = "Products";
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(-1, 11);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdProducts;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(712, 26);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar3.TabIndex = 8;
		this.UiCtrlGridBar3.TabStop = false;
		this.grdProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProducts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdProducts.ColumnAutoResize = true;
		this.grdProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProducts.GroupByBoxVisible = false;
		this.grdProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdProducts;
		location = new System.Drawing.Point(0, 43);
		gridEX7.Location = location;
		this.grdProducts.Name = "grdProducts";
		this.grdProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdProducts;
		size = new System.Drawing.Size(711, 466);
		gridEX8.Size = size;
		this.grdProducts.TabIndex = 6;
		this.grdProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgExport.Controls.Add(this.GroupBox11);
		this.TabPgExport.Controls.Add(this.GroupBox10);
		this.TabPgExport.Controls.Add(this.btnSaleLoad);
		this.TabPgExport.Controls.Add(this.GroupBox7);
		this.TabPgExport.Controls.Add(this.GroupBox2);
		this.TabPgExport.Controls.Add(this.grpSales);
		System.Windows.Forms.TabPage tabPgExport = this.TabPgExport;
		location = new System.Drawing.Point(4, 22);
		tabPgExport.Location = location;
		this.TabPgExport.Name = "TabPgExport";
		System.Windows.Forms.TabPage tabPgExport2 = this.TabPgExport;
		margin = new System.Windows.Forms.Padding(3);
		tabPgExport2.Padding = margin;
		System.Windows.Forms.TabPage tabPgExport3 = this.TabPgExport;
		size = new System.Drawing.Size(1020, 523);
		tabPgExport3.Size = size;
		this.TabPgExport.TabIndex = 2;
		this.TabPgExport.Text = "Export Data";
		this.TabPgExport.UseVisualStyleBackColor = true;
		this.GroupBox11.Controls.Add(this.FlowLayoutPanel1);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox11;
		location = new System.Drawing.Point(15, 49);
		groupBox27.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox11;
		size = new System.Drawing.Size(490, 72);
		groupBox28.Size = size;
		this.GroupBox11.TabIndex = 16;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Select";
		this.FlowLayoutPanel1.Controls.Add(this.optSales);
		this.FlowLayoutPanel1.Controls.Add(this.optAdvance);
		this.FlowLayoutPanel1.Controls.Add(this.optAudits);
		this.FlowLayoutPanel1.Controls.Add(this.optSTRs);
		this.FlowLayoutPanel1.Controls.Add(this.optPayment);
		this.FlowLayoutPanel1.Controls.Add(this.rdbGiftCard);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(7, 15);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(476, 51);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 10;
		this.optSales.AutoSize = true;
		this.optSales.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optSales;
		location = new System.Drawing.Point(3, 3);
		radioButton9.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton10 = this.optSales;
		size = new System.Drawing.Size(46, 17);
		radioButton10.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.TabStop = true;
		this.optSales.Text = "Sale";
		this.optSales.UseVisualStyleBackColor = true;
		this.optAdvance.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optAdvance;
		location = new System.Drawing.Point(55, 3);
		radioButton11.Location = location;
		this.optAdvance.Name = "optAdvance";
		System.Windows.Forms.RadioButton radioButton12 = this.optAdvance;
		size = new System.Drawing.Size(98, 17);
		radioButton12.Size = size;
		this.optAdvance.TabIndex = 2;
		this.optAdvance.Text = "Customer Order";
		this.optAdvance.UseVisualStyleBackColor = true;
		this.optAudits.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optAudits;
		location = new System.Drawing.Point(159, 3);
		radioButton13.Location = location;
		this.optAudits.Name = "optAudits";
		System.Windows.Forms.RadioButton radioButton14 = this.optAudits;
		size = new System.Drawing.Size(80, 17);
		radioButton14.Size = size;
		this.optAudits.TabIndex = 3;
		this.optAudits.Text = "Stock Audit";
		this.optAudits.UseVisualStyleBackColor = true;
		this.optSTRs.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optSTRs;
		location = new System.Drawing.Point(245, 3);
		radioButton15.Location = location;
		this.optSTRs.Name = "optSTRs";
		System.Windows.Forms.RadioButton radioButton16 = this.optSTRs;
		size = new System.Drawing.Size(47, 17);
		radioButton16.Size = size;
		this.optSTRs.TabIndex = 4;
		this.optSTRs.Text = "STR";
		this.optSTRs.UseVisualStyleBackColor = true;
		this.optPayment.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optPayment;
		location = new System.Drawing.Point(298, 3);
		radioButton17.Location = location;
		this.optPayment.Name = "optPayment";
		System.Windows.Forms.RadioButton radioButton18 = this.optPayment;
		size = new System.Drawing.Size(155, 17);
		radioButton18.Size = size;
		this.optPayment.TabIndex = 5;
		this.optPayment.Text = "Customer Receipt/Payment";
		this.optPayment.UseVisualStyleBackColor = true;
		this.rdbGiftCard.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.rdbGiftCard;
		location = new System.Drawing.Point(3, 26);
		radioButton19.Location = location;
		this.rdbGiftCard.Name = "rdbGiftCard";
		System.Windows.Forms.RadioButton radioButton20 = this.rdbGiftCard;
		size = new System.Drawing.Size(90, 17);
		radioButton20.Size = size;
		this.rdbGiftCard.TabIndex = 6;
		this.rdbGiftCard.Text = "Gift Card Sale";
		this.rdbGiftCard.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.GroupBox12);
		this.GroupBox10.Controls.Add(this.btnViewExported);
		this.GroupBox10.Controls.Add(this.cmbViewFileName);
		this.GroupBox10.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox10;
		location = new System.Drawing.Point(523, 6);
		groupBox29.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox10;
		size = new System.Drawing.Size(492, 115);
		groupBox30.Size = size;
		this.GroupBox10.TabIndex = 15;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "View";
		this.GroupBox12.Controls.Add(this.FlowLayoutPanel2);
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox12;
		location = new System.Drawing.Point(6, 34);
		groupBox31.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox12;
		size = new System.Drawing.Size(480, 78);
		groupBox32.Size = size;
		this.GroupBox12.TabIndex = 17;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Select";
		this.FlowLayoutPanel2.Controls.Add(this.optViewSales);
		this.FlowLayoutPanel2.Controls.Add(this.optViewAdvance);
		this.FlowLayoutPanel2.Controls.Add(this.optViewAudits);
		this.FlowLayoutPanel2.Controls.Add(this.optViewSTRs);
		this.FlowLayoutPanel2.Controls.Add(this.optViewPayment);
		this.FlowLayoutPanel2.Controls.Add(this.optViewGiftCardSale);
		this.FlowLayoutPanel2.Controls.Add(this.GroupBox13);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel2;
		location = new System.Drawing.Point(4, 12);
		flowLayoutPanel3.Location = location;
		this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4 = this.FlowLayoutPanel2;
		size = new System.Drawing.Size(473, 62);
		flowLayoutPanel4.Size = size;
		this.FlowLayoutPanel2.TabIndex = 10;
		this.optViewSales.AutoSize = true;
		this.optViewSales.Checked = true;
		System.Windows.Forms.RadioButton radioButton21 = this.optViewSales;
		location = new System.Drawing.Point(3, 3);
		radioButton21.Location = location;
		this.optViewSales.Name = "optViewSales";
		System.Windows.Forms.RadioButton radioButton22 = this.optViewSales;
		size = new System.Drawing.Size(46, 17);
		radioButton22.Size = size;
		this.optViewSales.TabIndex = 1;
		this.optViewSales.TabStop = true;
		this.optViewSales.Text = "Sale";
		this.optViewSales.UseVisualStyleBackColor = true;
		this.optViewAdvance.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.optViewAdvance;
		location = new System.Drawing.Point(55, 3);
		radioButton23.Location = location;
		this.optViewAdvance.Name = "optViewAdvance";
		System.Windows.Forms.RadioButton radioButton24 = this.optViewAdvance;
		size = new System.Drawing.Size(98, 17);
		radioButton24.Size = size;
		this.optViewAdvance.TabIndex = 2;
		this.optViewAdvance.Text = "Customer Order";
		this.optViewAdvance.UseVisualStyleBackColor = true;
		this.optViewAudits.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.optViewAudits;
		location = new System.Drawing.Point(159, 3);
		radioButton25.Location = location;
		this.optViewAudits.Name = "optViewAudits";
		System.Windows.Forms.RadioButton radioButton26 = this.optViewAudits;
		size = new System.Drawing.Size(80, 17);
		radioButton26.Size = size;
		this.optViewAudits.TabIndex = 3;
		this.optViewAudits.Text = "Stock Audit";
		this.optViewAudits.UseVisualStyleBackColor = true;
		this.optViewSTRs.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton27 = this.optViewSTRs;
		location = new System.Drawing.Point(245, 3);
		radioButton27.Location = location;
		this.optViewSTRs.Name = "optViewSTRs";
		System.Windows.Forms.RadioButton radioButton28 = this.optViewSTRs;
		size = new System.Drawing.Size(47, 17);
		radioButton28.Size = size;
		this.optViewSTRs.TabIndex = 4;
		this.optViewSTRs.Text = "STR";
		this.optViewSTRs.UseVisualStyleBackColor = true;
		this.optViewPayment.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton29 = this.optViewPayment;
		location = new System.Drawing.Point(298, 3);
		radioButton29.Location = location;
		this.optViewPayment.Name = "optViewPayment";
		System.Windows.Forms.RadioButton radioButton30 = this.optViewPayment;
		size = new System.Drawing.Size(155, 17);
		radioButton30.Size = size;
		this.optViewPayment.TabIndex = 18;
		this.optViewPayment.Text = "Customer Receipt/Payment";
		this.optViewPayment.UseVisualStyleBackColor = true;
		this.optViewGiftCardSale.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton31 = this.optViewGiftCardSale;
		location = new System.Drawing.Point(3, 26);
		radioButton31.Location = location;
		this.optViewGiftCardSale.Name = "optViewGiftCardSale";
		System.Windows.Forms.RadioButton radioButton32 = this.optViewGiftCardSale;
		size = new System.Drawing.Size(90, 17);
		radioButton32.Size = size;
		this.optViewGiftCardSale.TabIndex = 7;
		this.optViewGiftCardSale.Text = "Gift Card Sale";
		this.optViewGiftCardSale.UseVisualStyleBackColor = true;
		this.GroupBox13.Controls.Add(this.optViewLP);
		this.GroupBox13.Controls.Add(this.optViewDP);
		this.GroupBox13.Controls.Add(this.optViewPR);
		this.GroupBox13.Controls.Add(this.optViewSR);
		this.GroupBox13.Controls.Add(this.OptViewSO);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox13;
		location = new System.Drawing.Point(99, 26);
		groupBox33.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox13;
		size = new System.Drawing.Size(343, 33);
		groupBox34.Size = size;
		this.GroupBox13.TabIndex = 17;
		this.GroupBox13.TabStop = false;
		this.optViewLP.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton33 = this.optViewLP;
		location = new System.Drawing.Point(297, 13);
		radioButton33.Location = location;
		this.optViewLP.Name = "optViewLP";
		System.Windows.Forms.RadioButton radioButton34 = this.optViewLP;
		size = new System.Drawing.Size(38, 17);
		radioButton34.Size = size;
		this.optViewLP.TabIndex = 5;
		this.optViewLP.TabStop = true;
		this.optViewLP.Text = "LP";
		this.optViewLP.UseVisualStyleBackColor = true;
		this.optViewDP.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton35 = this.optViewDP;
		location = new System.Drawing.Point(227, 12);
		radioButton35.Location = location;
		this.optViewDP.Name = "optViewDP";
		System.Windows.Forms.RadioButton radioButton36 = this.optViewDP;
		size = new System.Drawing.Size(40, 17);
		radioButton36.Size = size;
		this.optViewDP.TabIndex = 4;
		this.optViewDP.TabStop = true;
		this.optViewDP.Text = "DP";
		this.optViewDP.UseVisualStyleBackColor = true;
		this.optViewPR.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton37 = this.optViewPR;
		location = new System.Drawing.Point(157, 13);
		radioButton37.Location = location;
		this.optViewPR.Name = "optViewPR";
		System.Windows.Forms.RadioButton radioButton38 = this.optViewPR;
		size = new System.Drawing.Size(40, 17);
		radioButton38.Size = size;
		this.optViewPR.TabIndex = 3;
		this.optViewPR.TabStop = true;
		this.optViewPR.Text = "PR";
		this.optViewPR.UseVisualStyleBackColor = true;
		this.optViewSR.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton39 = this.optViewSR;
		location = new System.Drawing.Point(84, 12);
		radioButton39.Location = location;
		this.optViewSR.Name = "optViewSR";
		System.Windows.Forms.RadioButton radioButton40 = this.optViewSR;
		size = new System.Drawing.Size(40, 17);
		radioButton40.Size = size;
		this.optViewSR.TabIndex = 2;
		this.optViewSR.TabStop = true;
		this.optViewSR.Text = "SR";
		this.optViewSR.UseVisualStyleBackColor = true;
		this.OptViewSO.AutoSize = true;
		System.Windows.Forms.RadioButton optViewSO = this.OptViewSO;
		location = new System.Drawing.Point(11, 12);
		optViewSO.Location = location;
		this.OptViewSO.Name = "OptViewSO";
		System.Windows.Forms.RadioButton optViewSO2 = this.OptViewSO;
		size = new System.Drawing.Size(40, 17);
		optViewSO2.Size = size;
		this.OptViewSO.TabIndex = 1;
		this.OptViewSO.TabStop = true;
		this.OptViewSO.Text = "SO";
		this.OptViewSO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnViewExported;
		location = new System.Drawing.Point(301, 9);
		button21.Location = location;
		this.btnViewExported.Name = "btnViewExported";
		System.Windows.Forms.Button button22 = this.btnViewExported;
		size = new System.Drawing.Size(139, 26);
		button22.Size = size;
		this.btnViewExported.TabIndex = 16;
		this.btnViewExported.Text = "View Exported";
		this.btnViewExported.UseVisualStyleBackColor = true;
		this.cmbViewFileName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbViewFileName;
		location = new System.Drawing.Point(86, 11);
		comboBox13.Location = location;
		this.cmbViewFileName.Name = "cmbViewFileName";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbViewFileName;
		size = new System.Drawing.Size(200, 21);
		comboBox14.Size = size;
		this.cmbViewFileName.TabIndex = 6;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label7;
		location = new System.Drawing.Point(9, 17);
		label45.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label46 = this.Label7;
		size = new System.Drawing.Size(54, 13);
		label46.Size = size;
		this.Label7.TabIndex = 5;
		this.Label7.Text = "File Name";
		System.Windows.Forms.Button button23 = this.btnSaleLoad;
		location = new System.Drawing.Point(336, 19);
		button23.Location = location;
		this.btnSaleLoad.Name = "btnSaleLoad";
		System.Windows.Forms.Button button24 = this.btnSaleLoad;
		size = new System.Drawing.Size(170, 27);
		button24.Size = size;
		this.btnSaleLoad.TabIndex = 11;
		this.btnSaleLoad.Text = "Load Sales";
		this.btnSaleLoad.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.dtpDateTo);
		this.GroupBox7.Controls.Add(this.dtpDateFrom);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox7;
		location = new System.Drawing.Point(14, 6);
		groupBox35.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox7;
		size = new System.Drawing.Size(316, 43);
		groupBox36.Size = size;
		this.GroupBox7.TabIndex = 10;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "From / To Date";
		this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDateTo;
		location = new System.Drawing.Point(158, 17);
		dateTimePicker.Location = location;
		this.dtpDateTo.Name = "dtpDateTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDateTo;
		size = new System.Drawing.Size(147, 20);
		dateTimePicker2.Size = size;
		this.dtpDateTo.TabIndex = 1;
		this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpDateFrom;
		location = new System.Drawing.Point(7, 17);
		dateTimePicker3.Location = location;
		this.dtpDateFrom.Name = "dtpDateFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpDateFrom;
		size = new System.Drawing.Size(147, 20);
		dateTimePicker4.Size = size;
		this.dtpDateFrom.TabIndex = 0;
		this.GroupBox2.Controls.Add(this.grdCreditCardSales);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar6);
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox2;
		location = new System.Drawing.Point(571, 127);
		groupBox37.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox2;
		size = new System.Drawing.Size(443, 386);
		groupBox38.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Credit Card Sales";
		this.grdCreditCardSales.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdCreditCardSales.EmptyRows = true;
		this.grdCreditCardSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdCreditCardSales.GroupByBoxVisible = false;
		this.grdCreditCardSales.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdCreditCardSales;
		location = new System.Drawing.Point(6, 52);
		gridEX9.Location = location;
		this.grdCreditCardSales.Name = "grdCreditCardSales";
		this.grdCreditCardSales.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdCreditCardSales;
		size = new System.Drawing.Size(431, 328);
		gridEX10.Size = size;
		this.grdCreditCardSales.TabIndex = 9;
		this.grdCreditCardSales.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCreditCardSales.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar6;
		location = new System.Drawing.Point(-1, 19);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar6.MyGrid = this.grdCreditCardSales;
		this.UiCtrlGridBar6.Name = "UiCtrlGridBar6";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar6;
		size = new System.Drawing.Size(438, 26);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar6.TabIndex = 8;
		this.UiCtrlGridBar6.TabStop = false;
		this.grpSales.Controls.Add(this.grdSalesData);
		this.grpSales.Controls.Add(this.UiCtrlGridBar5);
		System.Windows.Forms.GroupBox groupBox39 = this.grpSales;
		location = new System.Drawing.Point(3, 127);
		groupBox39.Location = location;
		this.grpSales.Name = "grpSales";
		System.Windows.Forms.GroupBox groupBox40 = this.grpSales;
		size = new System.Drawing.Size(562, 386);
		groupBox40.Size = size;
		this.grpSales.TabIndex = 12;
		this.grpSales.TabStop = false;
		this.grdSalesData.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSalesData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSalesData.EmptyRows = true;
		this.grdSalesData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSalesData.GroupByBoxVisible = false;
		this.grdSalesData.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdSalesData;
		location = new System.Drawing.Point(16, 52);
		gridEX11.Location = location;
		this.grdSalesData.Name = "grdSalesData";
		this.grdSalesData.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdSalesData;
		size = new System.Drawing.Size(540, 328);
		gridEX12.Size = size;
		this.grdSalesData.TabIndex = 9;
		this.grdSalesData.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSalesData.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(-1, 19);
		uiCtrlGridBar12.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdSalesData;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar13 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(557, 26);
		uiCtrlGridBar13.Size = size;
		this.UiCtrlGridBar5.TabIndex = 8;
		this.UiCtrlGridBar5.TabStop = false;
		this.TabPgTransferHistory.Controls.Add(this.GroupBox14);
		System.Windows.Forms.TabPage tabPgTransferHistory = this.TabPgTransferHistory;
		location = new System.Drawing.Point(4, 22);
		tabPgTransferHistory.Location = location;
		this.TabPgTransferHistory.Name = "TabPgTransferHistory";
		System.Windows.Forms.TabPage tabPgTransferHistory2 = this.TabPgTransferHistory;
		margin = new System.Windows.Forms.Padding(3);
		tabPgTransferHistory2.Padding = margin;
		System.Windows.Forms.TabPage tabPgTransferHistory3 = this.TabPgTransferHistory;
		size = new System.Drawing.Size(1020, 523);
		tabPgTransferHistory3.Size = size;
		this.TabPgTransferHistory.TabIndex = 4;
		this.TabPgTransferHistory.Text = "Import/Export History";
		this.TabPgTransferHistory.UseVisualStyleBackColor = true;
		this.GroupBox14.Controls.Add(this.grdImportHistory);
		this.GroupBox14.Controls.Add(this.UiCtrlGridBar7);
		this.GroupBox14.Controls.Add(this.btnHistory);
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox14;
		location = new System.Drawing.Point(3, 6);
		groupBox41.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox14;
		size = new System.Drawing.Size(1011, 511);
		groupBox42.Size = size;
		this.GroupBox14.TabIndex = 16;
		this.GroupBox14.TabStop = false;
		this.grdImportHistory.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdImportHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdImportHistory.EmptyRows = true;
		this.grdImportHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdImportHistory.GroupByBoxVisible = false;
		this.grdImportHistory.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX13 = this.grdImportHistory;
		location = new System.Drawing.Point(3, 44);
		gridEX13.Location = location;
		this.grdImportHistory.Name = "grdImportHistory";
		this.grdImportHistory.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX14 = this.grdImportHistory;
		size = new System.Drawing.Size(1005, 415);
		gridEX14.Size = size;
		this.grdImportHistory.TabIndex = 17;
		this.grdImportHistory.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdImportHistory.TableHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdImportHistory.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar14 = this.UiCtrlGridBar7;
		location = new System.Drawing.Point(3, 12);
		uiCtrlGridBar14.Location = location;
		this.UiCtrlGridBar7.MyGrid = this.grdImportHistory;
		this.UiCtrlGridBar7.Name = "UiCtrlGridBar7";
		Candela.uiCtrlGridBar uiCtrlGridBar15 = this.UiCtrlGridBar7;
		size = new System.Drawing.Size(1005, 26);
		uiCtrlGridBar15.Size = size;
		this.UiCtrlGridBar7.TabIndex = 16;
		this.UiCtrlGridBar7.TabStop = false;
		System.Windows.Forms.Button button25 = this.btnHistory;
		location = new System.Drawing.Point(758, 465);
		button25.Location = location;
		this.btnHistory.Name = "btnHistory";
		System.Windows.Forms.Button button26 = this.btnHistory;
		size = new System.Drawing.Size(250, 40);
		button26.Size = size;
		this.btnHistory.TabIndex = 15;
		this.btnHistory.Text = "View History";
		this.btnHistory.UseVisualStyleBackColor = true;
		this.TabPgResolveError.Controls.Add(this.GroupBox16);
		this.TabPgResolveError.Controls.Add(this.btnResolveError);
		this.TabPgResolveError.Controls.Add(this.txtDescription);
		this.TabPgResolveError.Controls.Add(this.dtpError);
		this.TabPgResolveError.Controls.Add(this.Label8);
		this.TabPgResolveError.Controls.Add(this.txtFileName);
		this.TabPgResolveError.Controls.Add(this.Label9);
		System.Windows.Forms.TabPage tabPgResolveError = this.TabPgResolveError;
		location = new System.Drawing.Point(4, 22);
		tabPgResolveError.Location = location;
		this.TabPgResolveError.Name = "TabPgResolveError";
		System.Windows.Forms.TabPage tabPgResolveError2 = this.TabPgResolveError;
		margin = new System.Windows.Forms.Padding(3);
		tabPgResolveError2.Padding = margin;
		System.Windows.Forms.TabPage tabPgResolveError3 = this.TabPgResolveError;
		size = new System.Drawing.Size(1020, 523);
		tabPgResolveError3.Size = size;
		this.TabPgResolveError.TabIndex = 5;
		this.TabPgResolveError.Text = "Resolve Error";
		this.TabPgResolveError.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.GroupBox15);
		this.GroupBox16.Controls.Add(this.btnViewError);
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox16;
		location = new System.Drawing.Point(12, 10);
		groupBox43.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox16;
		size = new System.Drawing.Size(295, 147);
		groupBox44.Size = size;
		this.GroupBox16.TabIndex = 0;
		this.GroupBox16.TabStop = false;
		this.GroupBox15.Controls.Add(this.optOut);
		this.GroupBox15.Controls.Add(this.optIn);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox15;
		location = new System.Drawing.Point(6, 19);
		groupBox45.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox15;
		size = new System.Drawing.Size(283, 48);
		groupBox46.Size = size;
		this.GroupBox15.TabIndex = 1;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "Direction";
		this.optOut.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton41 = this.optOut;
		location = new System.Drawing.Point(162, 20);
		radioButton41.Location = location;
		this.optOut.Name = "optOut";
		System.Windows.Forms.RadioButton radioButton42 = this.optOut;
		size = new System.Drawing.Size(42, 17);
		radioButton42.Size = size;
		this.optOut.TabIndex = 1;
		this.optOut.Text = "Out";
		this.optOut.UseVisualStyleBackColor = true;
		this.optIn.AutoSize = true;
		this.optIn.Checked = true;
		System.Windows.Forms.RadioButton radioButton43 = this.optIn;
		location = new System.Drawing.Point(73, 19);
		radioButton43.Location = location;
		this.optIn.Name = "optIn";
		System.Windows.Forms.RadioButton radioButton44 = this.optIn;
		size = new System.Drawing.Size(34, 17);
		radioButton44.Size = size;
		this.optIn.TabIndex = 0;
		this.optIn.TabStop = true;
		this.optIn.Text = "In";
		this.optIn.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnViewError;
		location = new System.Drawing.Point(6, 83);
		button27.Location = location;
		this.btnViewError.Name = "btnViewError";
		System.Windows.Forms.Button button28 = this.btnViewError;
		size = new System.Drawing.Size(283, 40);
		button28.Size = size;
		this.btnViewError.TabIndex = 2;
		this.btnViewError.Text = "View Error";
		this.btnViewError.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnResolveError;
		location = new System.Drawing.Point(80, 378);
		button29.Location = location;
		this.btnResolveError.Name = "btnResolveError";
		System.Windows.Forms.Button button30 = this.btnResolveError;
		size = new System.Drawing.Size(227, 40);
		button30.Size = size;
		this.btnResolveError.TabIndex = 30;
		this.btnResolveError.Text = "Resolve";
		this.btnResolveError.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox31 = this.txtDescription;
		location = new System.Drawing.Point(80, 230);
		textBox31.Location = location;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		this.txtDescription.ReadOnly = true;
		System.Windows.Forms.TextBox textBox32 = this.txtDescription;
		size = new System.Drawing.Size(227, 129);
		textBox32.Size = size;
		this.txtDescription.TabIndex = 29;
		this.dtpError.CustomFormat = "";
		this.dtpError.Enabled = false;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpError;
		location = new System.Drawing.Point(80, 204);
		dateTimePicker5.Location = location;
		this.dtpError.Name = "dtpError";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpError;
		size = new System.Drawing.Size(227, 20);
		dateTimePicker6.Size = size;
		this.dtpError.TabIndex = 28;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label8;
		location = new System.Drawing.Point(9, 210);
		label47.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label48 = this.Label8;
		size = new System.Drawing.Size(68, 13);
		label48.Size = size;
		this.Label8.TabIndex = 27;
		this.Label8.Text = "Occurred On";
		System.Windows.Forms.TextBox textBox33 = this.txtFileName;
		location = new System.Drawing.Point(80, 178);
		textBox33.Location = location;
		this.txtFileName.Name = "txtFileName";
		this.txtFileName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox34 = this.txtFileName;
		size = new System.Drawing.Size(227, 20);
		textBox34.Size = size;
		this.txtFileName.TabIndex = 24;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label9;
		location = new System.Drawing.Point(9, 181);
		label49.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label50 = this.Label9;
		size = new System.Drawing.Size(54, 13);
		label50.Size = size;
		this.Label9.TabIndex = 23;
		this.Label9.Text = "File Name";
		System.Windows.Forms.Button button31 = this.btnExport;
		location = new System.Drawing.Point(619, 0);
		button31.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button32 = this.btnExport;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnExport.TabIndex = 31;
		this.btnExport.Text = "Export";
		this.btnExport.UseVisualStyleBackColor = true;
		this.btnExport.Visible = false;
		this.Panel1.Controls.Add(this.btnExport);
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
		location = new System.Drawing.Point(5, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		System.Windows.Forms.Button button33 = this.btnExit;
		location = new System.Drawing.Point(966, 0);
		button33.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button34 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnExit.TabIndex = 32;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button35 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button35.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button36 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button37 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button37.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button38 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button39 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button39.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button40 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button41 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button41.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button42 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button43 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button43.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button44 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button45 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button45.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button46 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button47 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button47.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button48 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button48.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button49 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button49.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button50 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button50.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSAPIntegeration);
		this.KeyPreview = true;
		this.Name = "frmSAPIntegration";
		this.TabSAPIntegeration.ResumeLayout(false);
		this.TabPgConfiguration.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpOracle.ResumeLayout(false);
		this.grpOracle.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtAutoTime).EndInit();
		this.grpSize.ResumeLayout(false);
		this.grpLineitems.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdLineitems).EndInit();
		this.grpColor.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdColors).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdSizes).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgImport.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.grpStatus.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.grpProducts.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProducts).EndInit();
		this.TabPgExport.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox12.ResumeLayout(false);
		this.FlowLayoutPanel2.ResumeLayout(false);
		this.FlowLayoutPanel2.PerformLayout();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCreditCardSales).EndInit();
		this.grpSales.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSalesData).EndInit();
		this.TabPgTransferHistory.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdImportHistory).EndInit();
		this.TabPgResolveError.ResumeLayout(false);
		this.TabPgResolveError.PerformLayout();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			switch (Condition)
			{
			case "grdColors":
				break;
			case "grdLineItems":
				break;
			case "grdProducts":
				break;
			case "grdSalesData":
				grdSalesData.RootTable.AllowEdit = InheritableBoolean.False;
				grdSalesData.RootTable.Columns[1].Visible = false;
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (grdSalesData.RootTable.ChildTables.Count > 0)
				{
					grdSalesData.RootTable.ChildTables[0].AllowEdit = InheritableBoolean.False;
					grdSalesData.RootTable.ChildTables[0].Columns[1].Visible = false;
					grdSalesData.RootTable.ChildTables[0].Columns[0].Visible = false;
					grdSalesData.RootTable.ChildTables[0].Columns[2].FormatString = "";
					grdSalesData.RootTable.ChildTables[0].Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[3].AggregateFunction = AggregateFunction.Sum;
					grdSalesData.RootTable.ChildTables[0].Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdSalesData.RootTable.ChildTables[0].Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdSalesData.RootTable.ChildTables[0].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSalesData.RootTable.ChildTables[0].Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdSalesData.RootTable.ChildTables[0].Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				grdCreditCardSales.RootTable.AllowEdit = InheritableBoolean.False;
				grdCreditCardSales.RootTable.Columns[0].Visible = false;
				grdCreditCardSales.RootTable.Columns[1].FormatString = "";
				if (grdCreditCardSales.RootTable.ChildTables.Count > 0)
				{
					grdCreditCardSales.RootTable.ChildTables[0].AllowEdit = InheritableBoolean.False;
					grdCreditCardSales.RootTable.ChildTables[0].Columns[0].Visible = false;
					grdCreditCardSales.RootTable.ChildTables[0].Columns[1].FormatString = "";
					grdCreditCardSales.RootTable.ChildTables[0].Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdCreditCardSales.RootTable.ChildTables[0].Columns[2].AggregateFunction = AggregateFunction.Sum;
					grdCreditCardSales.RootTable.ChildTables[0].Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				break;
			case "MasterData":
				grdProducts.RootTable.Columns[0].Caption = "Line Item Code";
				grdProducts.RootTable.Columns[1].Caption = "Line Item Description";
				grdProducts.RootTable.Columns[2].Caption = "Product Code";
				grdProducts.RootTable.Columns[3].Caption = "Item Name";
				grdProducts.RootTable.Columns[4].Caption = "Cost Price";
				grdProducts.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[5].Caption = "Retail Price";
				grdProducts.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				break;
			case "GR":
				grdProducts.RootTable.Columns[0].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				grdProducts.RootTable.Columns[1].FormatString = "";
				grdProducts.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdProducts.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdProducts.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdProducts.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				break;
			case "EnumSales":
				grdSalesData.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].FormatString = "";
				grdSalesData.RootTable.Columns[15].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[16].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				try
				{
					grdSalesData.RootTable.Columns[17].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
					grdSalesData.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
					grdSalesData.RootTable.Columns[18].Visible = false;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].FormatString = "";
				grdSalesData.RootTable.Columns[13].Caption = "Loyalty Discount Per Unit";
				grdSalesData.RootTable.Columns[12].Caption = "Coupon Discount Per Unit";
				grdSalesData.RootTable.Columns[15].Caption = "Sale Date";
				grdSalesData.RootTable.Columns[16].Caption = "Sale Time";
				grdSalesData.RootTable.Columns[1].Caption = "Receipt #";
				grdSalesData.RootTable.Columns[10].Caption = "Marketing Discount Per Unit";
				grdSalesData.RootTable.Columns[5].Caption = "Product Code";
				grdSalesData.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				break;
			case "EnumAudits":
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[5].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				try
				{
					grdSalesData.RootTable.Columns[7].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
					grdSalesData.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					ProjectData.ClearProjectError();
				}
				grdSalesData.RootTable.Columns[6].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].Caption = "Difference Qty";
				break;
			case "EnumSTR":
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[7].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[9].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[8].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[10].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				try
				{
					grdSalesData.RootTable.Columns[11].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
					grdSalesData.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				grdSalesData.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSalesData.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].Caption = "STR No.";
				grdSalesData.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				break;
			case "EnumPayments":
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[0].Caption = "Receipt #";
				grdSalesData.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[2].FormatString = "";
				grdSalesData.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[8].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[8].Caption = "Transaction Date";
				grdSalesData.RootTable.Columns[9].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[9].Caption = "Transaction Time";
				break;
			case "EnumAdvances":
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[3].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].Caption = "Receipt #";
				break;
			case "EnumPoints":
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[0].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[3].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[2].Caption = "Earned Points Value";
				grdSalesData.RootTable.Columns[0].Caption = "Receipt #";
				break;
			case "EnumReceipts":
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[0].FormatString = "";
				grdSalesData.RootTable.Columns[2].FormatString = "";
				grdSalesData.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[8].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[9].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].Caption = "Receipt #";
				grdSalesData.RootTable.Columns[8].Caption = "Transaction Date";
				grdSalesData.RootTable.Columns[9].Caption = "Transaction Time";
				grdSalesData.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				try
				{
					grdSalesData.RootTable.Columns[10].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
					grdSalesData.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				grdSalesData.RootTable.Columns[6].Visible = false;
				grdSalesData.RootTable.Columns[7].FormatString = "";
				break;
			case "EnumGiftCardSales":
				grdSalesData.RootTable.Columns[1].FormatString = "";
				grdSalesData.RootTable.Columns[1].TextAlignment = TextAlignment.Near;
				grdSalesData.RootTable.Columns[1].HeaderAlignment = TextAlignment.Near;
				grdSalesData.RootTable.Columns[2].FormatString = "dd-MMM-yyyy";
				grdSalesData.RootTable.Columns[3].FormatString = "HH:mm:ss";
				grdSalesData.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				try
				{
					grdSalesData.RootTable.Columns[6].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
					grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
					grdSalesData.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				grdSalesData.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdSalesData.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSalesData.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdSalesData.RootTable.Columns[5].FormatString = "";
				grdSalesData.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
				grdSalesData.RootTable.Columns[5].HeaderAlignment = TextAlignment.Near;
				break;
			}
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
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
			if (mobjControlList["btnImport"] == null)
			{
				btnImportFromFile.Enabled = false;
			}
			else
			{
				btnImportFromFile.Enabled = true;
			}
			if (mobjControlList["btnExportData"] == null)
			{
				btnExport.Enabled = false;
			}
			else
			{
				btnExport.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar5.btnExport.Enabled = false;
				UiCtrlGridBar5.btnCSV.Enabled = false;
				UiCtrlGridBar6.btnExport.Enabled = false;
				UiCtrlGridBar6.btnCSV.Enabled = false;
				UiCtrlGridBar7.btnExport.Enabled = false;
				UiCtrlGridBar7.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar3.btnExport.Enabled = true;
				UiCtrlGridBar3.btnCSV.Enabled = true;
				UiCtrlGridBar5.btnExport.Enabled = true;
				UiCtrlGridBar5.btnCSV.Enabled = true;
				UiCtrlGridBar6.btnExport.Enabled = true;
				UiCtrlGridBar6.btnCSV.Enabled = true;
				UiCtrlGridBar7.btnExport.Enabled = true;
				UiCtrlGridBar7.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar3.btnPrint.Enabled = false;
				UiCtrlGridBar5.btnPrint.Enabled = false;
				UiCtrlGridBar6.btnPrint.Enabled = false;
				UiCtrlGridBar7.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar3.btnPrint.Enabled = true;
				UiCtrlGridBar5.btnPrint.Enabled = true;
				UiCtrlGridBar6.btnPrint.Enabled = true;
				UiCtrlGridBar7.btnPrint.Enabled = true;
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
			object obj = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
			DateTime dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null)));
			if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
			{
				dateTime = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
			}
			dtpDateFrom.Value = dateTime;
			DataTable all = new SupplierDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier1.DisplayMember = "Supplier Name";
			cboSupplier1.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all;
			cboSupplier1.DataSource = all;
			cboSupplierOracle.DisplayMember = "Supplier Name";
			cboSupplierOracle.ValueMember = "Supplier ID";
			cboSupplierOracle.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
			cboSupplier1.AutoCompleteCustomSource = autoCompleteStringCollection;
			cboSupplierOracle.AutoCompleteCustomSource = autoCompleteStringCollection;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[isreplecatedshop]=False OR [Shop Id]=0");
			cboshop.DisplayMember = "Shop";
			cboshop.ValueMember = "Shop ID";
			cboshop.DataSource = filterDataFromDataTable;
			cboShop1.DisplayMember = "Shop";
			cboShop1.ValueMember = "Shop ID";
			cboShop1.DataSource = filterDataFromDataTable;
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

	private void loadSizeGrid()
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

	private void loadColorGrid()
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

	private void loadLineItemsGrid()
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

	private void loadProductsGrid()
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

	private void LoadSalesData()
	{
		try
		{
			DataTable salesData = SAPDal.GetSalesData(dtpDateFrom.Value, dtpDateTo.Value);
			grdSalesData.DataSource = salesData;
			grdSalesData.RetrieveStructure(retrieveChildTables: true);
			DataTable creditCardSales = SAPDal.GetCreditCardSales(dtpDateFrom.Value, dtpDateTo.Value);
			grdCreditCardSales.DataSource = creditCardSales;
			grdCreditCardSales.RetrieveStructure(retrieveChildTables: true);
			ApplyGridSettings("grdSalesData");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelImport()
	{
		try
		{
			objModel = new SAPIntegration();
			objModel.userId = ModUtlVariables.gObjUserInfo.UserID;
			DataTable dataTable = ((DataTable)grdProducts.DataSource).Copy();
			dataTable.Columns["Line Item Code"].ColumnName = "lineitemcode";
			dataTable.Columns["Product Code"].ColumnName = "productcode";
			dataTable.Columns["Size Code"].ColumnName = "sizeCode";
			dataTable.Columns["Color Code"].ColumnName = "ColorCode";
			dataTable.Columns["Item Name"].ColumnName = "itemName";
			objModel.dtProducts = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelExport()
	{
		objModelExport = new List<ARInvoice>();
		objModelCards = new List<ARMOPDetails>();
		try
		{
			GridEXRow[] rows = grdSalesData.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				ARInvoice aRInvoice = new ARInvoice();
				aRInvoice.DocDate = Conversions.ToDate(gridEXRow.Cells[5].Value);
				aRInvoice.CardCode = Conversions.ToString(gridEXRow.Cells[2].Value);
				aRInvoice.CashSales = Conversions.ToDouble(gridEXRow.Cells[3].Value);
				aRInvoice.CreditSales = Conversions.ToDouble(gridEXRow.Cells[4].Value);
				GridEXRow[] childRows = gridEXRow.GetChildRows();
				foreach (GridEXRow gridEXRow2 in childRows)
				{
					if (gridEXRow2.RowType != RowType.TotalRow)
					{
						ARInvoiceItems aRInvoiceItems = new ARInvoiceItems();
						aRInvoiceItems.ItemCode = Conversions.ToString(gridEXRow2.Cells[2].Value);
						aRInvoiceItems.Quantity = Conversions.ToDouble(gridEXRow2.Cells[3].Value);
						aRInvoiceItems.Total = Conversions.ToDouble(gridEXRow2.Cells[6].Value);
						aRInvoiceItems.Price = Conversions.ToDouble(gridEXRow2.Cells[4].Value);
						aRInvoiceItems.Discounts = Conversions.ToDouble(gridEXRow2.Cells[5].Value);
						aRInvoiceItems.Tax = Conversions.ToDouble(gridEXRow2.Cells[7].Value);
						aRInvoice.lstItems.Add(aRInvoiceItems);
					}
				}
				objModelExport.Add(aRInvoice);
			}
			GridEXRow[] rows2 = grdCreditCardSales.GetRows();
			foreach (GridEXRow gridEXRow3 in rows2)
			{
				GridEXRow[] childRows2 = gridEXRow3.GetChildRows();
				foreach (GridEXRow gridEXRow4 in childRows2)
				{
					if (gridEXRow4.RowType != RowType.TotalRow)
					{
						ARMOPDetails aRMOPDetails = new ARMOPDetails();
						aRMOPDetails.SaleDate = Conversions.ToDate(gridEXRow3.Cells[3].Value);
						aRMOPDetails.ShopCode = Conversions.ToString(gridEXRow3.Cells[2].Value);
						aRMOPDetails.BankCode = Conversions.ToString(gridEXRow4.Cells[1].Value);
						aRMOPDetails.Amount = Conversions.ToDouble(gridEXRow4.Cells[2].Value);
						objModelCards.Add(aRMOPDetails);
					}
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

	private void GetGRNFromSAP()
	{
		try
		{
			if (txtIpAddress.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB IP address.");
				return;
			}
			if (txtUserName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB user name.");
				return;
			}
			if (txtPassword.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB password.");
				return;
			}
			if (txtDBName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB Name.");
				return;
			}
			string text = SAPDal.GetLastSyncDate("GR").ToString("yyyy/MM/dd hh:mm tt");
			conStringHANA = "Server=" + txtIpAddress.Text.Trim() + ";UserId=" + txtUserName.Text.Trim() + ";Password= " + txtPassword.Text.Trim() + "  ";
			conHANA = new HanaConnection(conStringHANA);
			conHANA.Open();
			HanaDataAdapter hanaDataAdapter = new HanaDataAdapter("select DOCENTRY, DATE, PRODUCTCODE, QUANTITY, RATE, IMPORTDATE, FILEID, FILENAME, TRANSACTIONTIME,SHOPCODE from \"" + txtDBName.Text + "\".\"tblSAPGRN\" where transactiontime >  '" + text + "' ", conHANA);
			DataTable dataTable = new DataTable();
			hanaDataAdapter.Fill(dataTable);
			conHANA.Close();
			dataTable.Columns["DOCENTRY"].ColumnName = "ReferenceNumber";
			dataTable.AcceptChanges();
			SAPDal.InsertGRNsInMediumTable(dataTable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			try
			{
				conHANA.Close();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ProcessGRNfromDB()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			GetGRNFromSAP();
			string strSql = "SELECT Date,ReferenceNumber,ProductCode,Quantity,Rate,ImportDate,FileID,FileName,DocType,Shop_code, Quantity * Rate as [NetRate], isExecuted  FROM tblSAPGRN where isExecuted = 0 and DocType = 'GR'";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, sqlTransaction);
			if (dataTable.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No GRNs Found to import.");
				return;
			}
			DataView dataView = new DataView(dataTable);
			DataTable dataTable2 = dataView.ToTable(true, "ReferenceNumber", "Shop_code");
			DataTable dataTable3 = null;
			int num = 0;
			foreach (DataRow row in dataTable2.Rows)
			{
				dataTable3 = null;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select shop_id from tbldefshops where shop_code = '", row["Shop_code"]), "' and IsReplecatedShop = 0 "));
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null)));
				if (num > 0)
				{
					dataTable3 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ReferenceNumber= '", row["ReferenceNumber"]), "' ")), "").CopyToDataTable();
					InsertGRN(dataTable3, sqlTransaction, num);
					continue;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop code not defined OR Shop is replicated. Shop Code: ", row["Shop_code"])));
				sqlTransaction.Rollback();
				return;
			}
			strSql = " update tblSAPGRN set isExecuted = 1 where isExecuted = 0 and DocType = 'GR'";
			string commandText = strSql;
			long RecrodAffected = 0L;
			int num2 = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected) ? 1 : 0);
			sqlTransaction.Commit();
			ModUtlGlobalFunctions.ShowInformationMessage("GRNs imported successfully.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void frmSAPIntegeration_Load(object sender, EventArgs e)
	{
		try
		{
			txtIpAddress.Text = global::Utility.Utility.GetSystemConfigurationValue("B1IPAddressPort");
			txtUserName.Text = global::Utility.Utility.GetSystemConfigurationValue("B1UserName");
			txtPassword.Text = global::Utility.Utility.GetSystemConfigurationValue("B1Password");
			txtDBName.Text = global::Utility.Utility.GetSystemConfigurationValue("B1DBName");
			loadColorGrid();
			loadSizeGrid();
			loadLineItemsGrid();
			loadProductsGrid();
			FillCombos();
			txtFilePath.Text = global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath");
			txtNetworkUserName.Text = global::Utility.Utility.GetSystemConfigurationValue("SAPNetworkUserName");
			txtPass.Text = global::Utility.Utility.GetSystemConfigurationValue("SAPPassword");
			cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"), "", TextCompare: false) == 0, 0, Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"))));
			cboSupplier1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"), "", TextCompare: false) == 0, 0, Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"))));
			cboshop.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPShop"), "", TextCompare: false) == 0, 0, Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("SAPShop"))));
			cboShop1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultShop"), "", TextCompare: false) == 0, 0, Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultShop"))));
			CalledFrom = "Manual";
			txtAutoTime.Text = global::Utility.Utility.GetSystemConfigurationValue("SAP_Data_Sync_Timer");
			txtSAPEmailReceiver.Text = global::Utility.Utility.GetSystemConfigurationValue("SAPEmailReceiver");
			txtEmailCC.Text = global::Utility.Utility.GetSystemConfigurationValue("SAPEmailCC");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPIntegrationConfig"), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPIntegrationConfig"), RdbConfigdb.Name, TextCompare: false) == 0))
			{
				RdbConfigdb.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPIntegrationConfig"), RdbConfigFile.Name, TextCompare: false) == 0)
			{
				RdbConfigFile.Checked = true;
				grpSales.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPIntegrationConfig"), rdbconfigOracle.Name, TextCompare: false) == 0)
			{
				rdbconfigOracle.Checked = true;
				txtHost.Text = global::Utility.Utility.GetSystemConfigurationValue("Host");
				txtPort.Text = global::Utility.Utility.GetSystemConfigurationValue("PORT");
				txtService.Text = global::Utility.Utility.GetSystemConfigurationValue("SERVICE_NAME");
				txtUser.Text = global::Utility.Utility.GetSystemConfigurationValue("UserId");
				txtpas.Text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Password"), "f");
				cboSupplierOracle.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"), "", TextCompare: false) == 0, 0, Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"))));
				grpSales.Text = "";
			}
			grdSalesData.DataSource = null;
			grdProducts.DataSource = null;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			dtpDateFrom.CustomFormat = "dd MMM yyyy hh:mm tt";
			dtpDateTo.CustomFormat = "dd MMM yyyy hh:mm tt";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnImport_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			FillModelImport();
			if (SAPDal.Import(objModel))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
				loadColorGrid();
				loadSizeGrid();
				loadLineItemsGrid();
				loadProductsGrid();
				btnConnect.PerformClick();
			}
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			Cursor = Cursors.Default;
			ProjectData.ClearProjectError();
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

	private void frmSAPIntegration_KeyDown(object sender, KeyEventArgs e)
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

	private void TabSAPIntegeration_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabSAPIntegeration.SelectedIndex == 2)
			{
				btnExport.Visible = true;
			}
			else
			{
				btnExport.Visible = false;
			}
			if ((TabSAPIntegeration.SelectedTab == TabPgExport && rdbconfigOracle.Checked) ? true : false)
			{
				optAdvance.Visible = false;
				optPayment.Visible = false;
				optSTRs.Visible = false;
				optViewAdvance.Visible = false;
				optViewSTRs.Visible = false;
				optViewPayment.Visible = false;
				optViewDP.Visible = false;
				optViewLP.Visible = false;
				rdbGiftCard.Visible = true;
				optViewGiftCardSale.Visible = true;
			}
			else
			{
				optAdvance.Visible = true;
				optPayment.Visible = true;
				optSTRs.Visible = true;
				optViewAdvance.Visible = true;
				optViewSTRs.Visible = true;
				optViewPayment.Visible = true;
				optViewDP.Visible = true;
				optViewLP.Visible = true;
				rdbGiftCard.Visible = false;
				optViewGiftCardSale.Visible = false;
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

	private void btnExport_Click(object sender, EventArgs e)
	{
		try
		{
			if (RdbConfigdb.Checked)
			{
				if (optSales.Checked)
				{
					Cursor = Cursors.WaitCursor;
					FillModelExport();
					if (DateTime.Compare(dtpDateTo.Value, dtpDateFrom.Value) < 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("\"To date\" must be greater than \"From date\" ");
						Cursor = Cursors.Default;
						return;
					}
					if (SAPDal.ExportSalesData(objModelExport, objModelCards, dtpDateTo.Value, dtpDateFrom.Value))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
						object obj = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
						DateTime value = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null)));
						dtpDateFrom.Value = value;
						dtpDateTo.Value = DateAndTime.Now;
						LoadSalesData();
					}
					Cursor = Cursors.Default;
				}
				else if (optAudits.Checked)
				{
					ExportAudits();
				}
				return;
			}
			try
			{
				if ((grdSalesData.DataSource == null) | (grdSalesData.RecordCount == 0))
				{
					return;
				}
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) == 0)
				{
					throw new Exception("Network path is provided.");
				}
				systemConfigurationValue += "\\Candela to SAP";
				if (optSales.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "SO", TextCompare: false) != 0)
					{
						throw new Exception("Please Load Sales first and try to export again.");
					}
					ExportSales(systemConfigurationValue);
				}
				else if (optAdvance.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "AS", TextCompare: false) != 0)
					{
						throw new Exception("Please Load Advance Oders first and try to export again.");
					}
					ExportAdvanceOrders(systemConfigurationValue);
				}
				else if (optAudits.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "PI", TextCompare: false) != 0)
					{
						throw new Exception("Please Load Audits first and try to export again.");
					}
					ExportAudits(systemConfigurationValue);
				}
				else if (optSTRs.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "TP", TextCompare: false) != 0)
					{
						throw new Exception("Please Load STRs first and try to export again.");
					}
					ExportSTRs(systemConfigurationValue);
				}
				else if (optPayment.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "PR", TextCompare: false) != 0)
					{
						throw new Exception("Please Load Payments first and try to export again.");
					}
					ExportPayments(systemConfigurationValue);
				}
				else if (rdbGiftCard.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((DataTable)grdSalesData.DataSource).TableName, "GiftCardSales", TextCompare: false) != 0)
					{
						throw new Exception("Please Load Gift Card sales first and try to export again.");
					}
					ExportGiftCardSales(systemConfigurationValue);
				}
				systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath");
				systemConfigurationValue += "\\SAP to Candela";
				new SAPIntegrationDAL().CleanData(15, systemConfigurationValue);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			Cursor = Cursors.Default;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSaveConfig_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtIpAddress.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB IP address.");
				return;
			}
			if (txtUserName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB user name.");
				return;
			}
			if (txtPassword.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB password.");
				return;
			}
			if (txtDBName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB Name.");
				return;
			}
			if (cboSupplier1.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a supplier.");
				cboSupplier1.Focus();
				return;
			}
			if (cboShop1.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a shop.");
				cboShop1.Focus();
				return;
			}
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			systemConfigurationDAL.UpdateRCMSKey("B1IPAddressPort", txtIpAddress.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("B1UserName", txtUserName.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("B1Password", txtPassword.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("B1DBName", txtDBName.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPIntegrationConfig", RdbConfigdb.Name);
			systemConfigurationDAL.UpdateRCMSKey("SAPDefaultSupplier", Conversions.ToString(cboSupplier1.SelectedValue));
			systemConfigurationDAL.UpdateRCMSKey("SAPDefaultShop", Conversions.ToString(cboShop1.SelectedValue));
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtIpAddress.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB IP address.");
				return;
			}
			if (txtUserName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB user name.");
				return;
			}
			if (txtPassword.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB password.");
				return;
			}
			if (txtDBName.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter HANA DB Name.");
				return;
			}
			string text = SAPDal.GetLastSyncDate("B1Product").ToString("yyyy/MM/dd hh:mm tt");
			conStringHANA = "Server=" + txtIpAddress.Text.Trim() + ";UserId=" + txtUserName.Text.Trim() + ";Password= " + txtPassword.Text.Trim() + "  ";
			conHANA = new HanaConnection(conStringHANA);
			conHANA.Open();
			HanaDataAdapter hanaDataAdapter = new HanaDataAdapter("select \"LineItemCode\" as \"Line Item Code\",\"ProductCode\" as \"Product Code\",\"SizeCode\" as \"Size Code\",\"ColorCode\" as \"Color Code\",\"ItemName\" as \"Item Name\" from \"" + txtDBName.Text + "\".\"B1Product\" where \"InsertedTimeStamp\" > '" + text + "' ", conHANA);
			DataTable dataTable = new DataTable();
			hanaDataAdapter.Fill(dataTable);
			conHANA.Close();
			grdProducts.DataSource = dataTable;
			grdProducts.RetrieveStructure();
			ApplyGridSettings("grdProducts");
			btnImport.Enabled = true;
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
			try
			{
				conHANA.Close();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnSaleLoad_Click(object sender, EventArgs e)
	{
		try
		{
			if (RdbConfigdb.Checked)
			{
				if (optSales.Checked)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Loading Sales.");
					object obj = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
					DateTime value = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null)));
					dtpDateFrom.Value = value;
					if (DateTime.Compare(dtpDateTo.Value, dtpDateFrom.Value) < 0)
					{
						ModUtlGlobalFunctions.EndProgressBar();
						ModUtlGlobalFunctions.ShowErrorMessage("\"To date\" must be greater than \"From date\" ");
					}
					else
					{
						LoadSalesData();
						ModUtlGlobalFunctions.EndProgressBar();
					}
				}
				else if (optAudits.Checked)
				{
					string commandText = "select  SyncTime from B1SyncConfiguration where TableName = 'Audits'";
					DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
					{
						dateTime = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
					}
					dtpDateFrom.Value = dateTime;
					SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
					sqlCommand.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
					sqlCommand.Parameters.AddWithValue("@Type", "PI");
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					DataTable dataTable = new DataTable();
					sqlDataAdapter.Fill(dataTable);
					if ((dataTable != null && dataTable.Rows.Count != 0) ? true : false)
					{
						dtpDateTo.Value = Conversions.ToDate(dataTable.Compute("MAX(SyncDate)", ""));
						dataTable.TableName = "PI";
						grdSalesData.DataSource = dataTable;
						grdSalesData.RetrieveStructure();
						ApplyGridSettings("EnumAudits");
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					}
					else
					{
						grdSalesData.DataSource = null;
						ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
					}
				}
				return;
			}
			object obj2 = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'Out'";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(Conversions.ToString(obj2));
			if (dataRow != null)
			{
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
			}
			if (optSales.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
				DateTime value2 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null)));
				dtpDateFrom.Value = value2;
				SqlCommand sqlCommand2 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand2.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand2.Parameters.AddWithValue("@Type", "SO");
				SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(sqlCommand2);
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter2.Fill(dataTable2);
				if ((dataTable2 != null && dataTable2.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable2.Compute("MAX(SyncDate)", ""));
					dataTable2.TableName = "SO";
					grdSalesData.DataSource = dataTable2;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumSales");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
			else if (optAdvance.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'AdvanceOrders'";
				DateTime value3 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null));
				dtpDateFrom.Value = value3;
				SqlCommand sqlCommand3 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand3.CommandType = CommandType.StoredProcedure;
				sqlCommand3.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand3.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand3.Parameters.AddWithValue("@Type", "AS");
				SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter(sqlCommand3);
				DataTable dataTable3 = new DataTable();
				sqlDataAdapter3.Fill(dataTable3);
				if ((dataTable3 != null && dataTable3.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable3.Compute("MAX(SyncDate)", ""));
					dataTable3.TableName = "AS";
					grdSalesData.DataSource = dataTable3;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumSales");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
			else if (optAudits.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'Audits'";
				DateTime value4 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null));
				dtpDateFrom.Value = value4;
				SqlCommand sqlCommand4 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand4.CommandType = CommandType.StoredProcedure;
				sqlCommand4.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand4.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand4.Parameters.AddWithValue("@Type", "PI");
				SqlDataAdapter sqlDataAdapter4 = new SqlDataAdapter(sqlCommand4);
				DataTable dataTable4 = new DataTable();
				sqlDataAdapter4.Fill(dataTable4);
				if ((dataTable4 != null && dataTable4.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable4.Compute("MAX(SyncDate)", ""));
					dataTable4.TableName = "PI";
					grdSalesData.DataSource = dataTable4;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumAudits");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
			else if (optSTRs.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'STRs'";
				DateTime value5 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null));
				dtpDateFrom.Value = value5;
				SqlCommand sqlCommand5 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand5.CommandType = CommandType.StoredProcedure;
				sqlCommand5.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand5.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand5.Parameters.AddWithValue("@Type", "TP");
				SqlDataAdapter sqlDataAdapter5 = new SqlDataAdapter(sqlCommand5);
				DataTable dataTable5 = new DataTable();
				sqlDataAdapter5.Fill(dataTable5);
				if ((dataTable5 != null && dataTable5.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable5.Compute("MAX(SyncDate)", ""));
					dataTable5.TableName = "TP";
					grdSalesData.DataSource = dataTable5;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumSTR");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
			else if (optPayment.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'Payments'";
				DateTime value6 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null));
				dtpDateFrom.Value = value6;
				SqlCommand sqlCommand6 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand6.CommandType = CommandType.StoredProcedure;
				sqlCommand6.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand6.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand6.Parameters.AddWithValue("@Type", "Receipt");
				SqlDataAdapter sqlDataAdapter6 = new SqlDataAdapter(sqlCommand6);
				DataTable dataTable6 = new DataTable();
				sqlDataAdapter6.Fill(dataTable6);
				if ((dataTable6 != null && dataTable6.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable6.Compute("MAX(SyncDate)", ""));
					dataTable6.TableName = "PR";
					grdSalesData.DataSource = dataTable6;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumReceipts");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
			else if (rdbGiftCard.Checked)
			{
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'GiftCardSales'";
				DateTime value7 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null)));
				dtpDateFrom.Value = value7;
				SqlCommand sqlCommand7 = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand7.CommandType = CommandType.StoredProcedure;
				sqlCommand7.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
				sqlCommand7.Parameters.AddWithValue("@ToDate", DateAndTime.Now);
				sqlCommand7.Parameters.AddWithValue("@Type", "GiftCardSales");
				SqlDataAdapter sqlDataAdapter7 = new SqlDataAdapter(sqlCommand7);
				DataTable dataTable7 = new DataTable();
				sqlDataAdapter7.Fill(dataTable7);
				if ((dataTable7 != null && dataTable7.Rows.Count != 0) ? true : false)
				{
					dtpDateTo.Value = Conversions.ToDate(dataTable7.Compute("MAX(SyncDate)", ""));
					dataTable7.TableName = "GiftCardSales";
					grdSalesData.DataSource = dataTable7;
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumGiftCardSales");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					grdSalesData.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No Data Found.");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ModUtlGlobalFunctions.EndProgressBar();
			ProjectData.ClearProjectError();
		}
	}

	private void RdbConfigdb_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), RdbConfigdb.Text, TextCompare: false))
			{
				GroupBox3.Visible = true;
				GroupBox5.Visible = false;
				GroupBox4.Visible = true;
				GroupBox10.Visible = false;
				btnSaleLoad.Text = "Load Sales";
				GroupBox2.Visible = true;
				dtpDateFrom.Enabled = false;
				dtpDateTo.Enabled = true;
				GroupBox groupBox = grpSales;
				Point point = new Point(562, 386);
				groupBox.Size = (System.Drawing.Size)point;
				uiCtrlGridBar uiCtrlGridBar2 = UiCtrlGridBar5;
				point = new Point(557, 26);
				uiCtrlGridBar2.Size = (System.Drawing.Size)point;
				GridEX gridEX = grdSalesData;
				point = new Point(540, 328);
				gridEX.Size = (System.Drawing.Size)point;
				GroupBox8.Visible = false;
				grpOracle.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), RdbConfigFile.Text, TextCompare: false))
			{
				GroupBox3.Visible = false;
				GroupBox5.Visible = true;
				GroupBox5.Location = GroupBox3.Location;
				GroupBox4.Visible = false;
				GroupBox10.Visible = true;
				GroupBox11.Visible = true;
				btnSaleLoad.Text = "Load Data";
				GroupBox2.Visible = false;
				dtpDateFrom.Enabled = false;
				dtpDateTo.Enabled = false;
				GroupBox groupBox2 = grpSales;
				Point point = new Point(1011, 386);
				groupBox2.Size = (System.Drawing.Size)point;
				uiCtrlGridBar uiCtrlGridBar3 = UiCtrlGridBar5;
				point = new Point(1006, 26);
				uiCtrlGridBar3.Size = (System.Drawing.Size)point;
				GridEX gridEX2 = grdSalesData;
				point = new Point(989, 328);
				gridEX2.Size = (System.Drawing.Size)point;
				GroupBox8.Visible = true;
				grpOracle.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), rdbconfigOracle.Text, TextCompare: false))
			{
				GroupBox3.Visible = false;
				GroupBox5.Visible = false;
				grpOracle.Visible = true;
				grpOracle.Location = GroupBox3.Location;
				GroupBox4.Visible = false;
				GroupBox10.Visible = false;
				GroupBox11.Visible = true;
				btnSaleLoad.Text = "Load Data";
				GroupBox2.Visible = false;
				dtpDateFrom.Enabled = false;
				dtpDateTo.Enabled = false;
				GroupBox groupBox3 = grpSales;
				Point point = new Point(1011, 386);
				groupBox3.Size = (System.Drawing.Size)point;
				uiCtrlGridBar uiCtrlGridBar4 = UiCtrlGridBar5;
				point = new Point(1006, 26);
				uiCtrlGridBar4.Size = (System.Drawing.Size)point;
				GridEX gridEX3 = grdSalesData;
				point = new Point(989, 328);
				gridEX3.Size = (System.Drawing.Size)point;
				GroupBox8.Visible = true;
			}
			grdSalesData.DataSource = null;
			grdProducts.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			if (txtFilePath.Text.Trim().Length < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a file path.");
				txtFilePath.Focus();
				return;
			}
			if (cboSupplier.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a supplier.");
				cboSupplier.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAutoTime.Text, string.Empty, TextCompare: false) != 0)
			{
				num = checked((int)Convert.ToInt64(txtAutoTime.Text.Replace("'", "''").Trim()));
			}
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			systemConfigurationDAL.UpdateRCMSKey("SAPFilePath", txtFilePath.Text.Replace("'", "''").Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPNetworkUserName", txtNetworkUserName.Text.Replace("'", "''").Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPPassword", txtPass.Text.Replace("'", "''").Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPDefaultSupplier", Conversions.ToString(cboSupplier.SelectedValue));
			systemConfigurationDAL.UpdateRCMSKey("SAPShop", Conversions.ToString(cboshop.SelectedValue));
			systemConfigurationDAL.UpdateRCMSKey("SAP_Data_Sync_Timer", Conversions.ToString(num));
			systemConfigurationDAL.UpdateRCMSKey("SAPEmailReceiver", txtSAPEmailReceiver.Text.Replace("'", "''").Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPEmailCC", txtEmailCC.Text.Replace("'", "''").Trim());
			systemConfigurationDAL.UpdateRCMSKey("SAPIntegrationConfig", RdbConfigFile.Name);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		try
		{
			if (FolderBrowserDialog1.ShowDialog() == DialogResult.OK)
			{
				txtFilePath.Text = FolderBrowserDialog1.SelectedPath;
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (RdbConfigdb.Checked)
			{
				ProcessGRNfromDB();
			}
			else if (RdbConfigFile.Checked)
			{
				ImportFromFiles();
			}
			else
			{
				if (!rdbconfigOracle.Checked)
				{
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtHost.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter Host");
					MaintainImportExportSession(CreateSession: false, CalledFrom);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPort.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter Port");
					MaintainImportExportSession(CreateSession: false, CalledFrom);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtService.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter Service Name");
					MaintainImportExportSession(CreateSession: false, CalledFrom);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtUser.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter User");
					MaintainImportExportSession(CreateSession: false, CalledFrom);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtpas.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter Password");
					MaintainImportExportSession(CreateSession: false, CalledFrom);
					return;
				}
				if (cboSupplierOracle.SelectedIndex != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
							return;
						}
					}
					ProgressBar.Maximum = 100;
					try
					{
						ImportProductsFromOracle("Products");
						ImportCostPriceChangesFromOracle("CP");
						ImportRetailPriceChangesFromOracle("RP");
						ImportChangesofAttributes("Attributes");
						ImportGRNFromOracle("GR");
						ImportGRNFromOracle("RV");
						grpStatus.Text = "";
						ModUtlGlobalFunctions.ShowInformationMessage("Data imported successfully.");
						Cursor = Cursors.Default;
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
					finally
					{
						MaintainImportExportSession(CreateSession: false, CalledFrom);
						Cursor = Cursors.Default;
						ProgressBar.Value = 0;
						grpStatus.Text = "";
					}
				}
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a supplier");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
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

	public static DataTable ReadProductTextFile(string FileName)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FileName, "", TextCompare: false) == 0) | FileName.Contains("*"))
		{
			throw new Exception("Incorrect File Name");
		}
		StreamReader streamReader = new StreamReader(FileName);
		try
		{
			bool flag = false;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("LineItemCode", typeof(string));
			dataTable.Columns.Add("LineItemDescription", typeof(string));
			dataTable.Columns.Add("ProductCode", typeof(string));
			dataTable.Columns.Add("ItemName", typeof(string));
			dataTable.Columns.Add("CostPrice", typeof(double));
			dataTable.Columns.Add("RetailPrice", typeof(double));
			string text = streamReader.ReadToEnd();
			string[] array = text.Split('\r');
			int num = 1;
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (text2.Trim().Length > 0)
				{
					num = checked(num + 1);
					string[] array3 = text2.Trim().Split('\t');
					if (array3.Length != 1 && array3.Length != dataTable.Columns.Count)
					{
						throw new Exception("Number of Data Columns are not equal to the number of Header Columns\r\nLine Number: " + num);
					}
					dataTable.Rows.Add(array3);
				}
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			streamReader.Close();
		}
	}

	public static DataTable ReadGRNTextFile(string FileName)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FileName, "", TextCompare: false) == 0) | FileName.Contains("*"))
		{
			throw new Exception("Incorrect File Name");
		}
		StreamReader streamReader = new StreamReader(FileName);
		try
		{
			bool flag = false;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("ReferenceNumber", typeof(string));
			dataTable.Columns.Add("SrNo", typeof(string));
			dataTable.Columns.Add("Location", typeof(string));
			dataTable.Columns.Add("ProductCode", typeof(string));
			dataTable.Columns.Add("Quantity", typeof(double));
			dataTable.Columns.Add("Rate", typeof(double));
			dataTable.Columns.Add("Date", typeof(string));
			dataTable.Columns.Add("Time", typeof(string));
			string text = streamReader.ReadToEnd();
			string[] array = text.Split('\r');
			int num = 1;
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (text2.Trim().Length > 0)
				{
					num = checked(num + 1);
					string[] array3 = text2.Trim().Split('\t');
					if (array3.Length != 1 && array3.Length != dataTable.Columns.Count)
					{
						throw new Exception("Number of Data Columns are not equal to the number of Header Columns\r\nLine Number: " + num);
					}
					dataTable.Rows.Add(array3);
				}
			}
			dataTable.Columns.Add("DateTime", typeof(DateTime));
			foreach (DataRow row in dataTable.Rows)
			{
				row["DateTime"] = row["Date"].ToString().Substring(0, 4) + "-" + row["Date"].ToString().Substring(4, 2) + "-" + row["Date"].ToString().Substring(6, 2) + " " + row["Time"].ToString().Substring(0, 2) + ":" + row["Time"].ToString().Substring(2, 2) + ":" + row["Time"].ToString().Substring(4, 2);
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			streamReader.Close();
		}
	}

	private void rdbProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdbProduct.Checked)
			{
				rdbGrn.Checked = false;
				rdbGrr.Checked = false;
			}
			else if (rdbGrn.Checked)
			{
				rdbProduct.Checked = false;
				rdbGrr.Checked = false;
			}
			else
			{
				rdbProduct.Checked = false;
				rdbGrn.Checked = false;
			}
			cmbFileName.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbFileName_Enter(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = GetFiles("");
			if (rdbProduct.Checked)
			{
				dataTable = GetFiles("Products");
			}
			else if (rdbGrn.Checked)
			{
				dataTable = GetFiles("GR");
			}
			else if (rdbGrr.Checked)
			{
				dataTable = GetFiles("RV");
			}
			cmbFileName.DisplayMember = "Name";
			cmbFileName.ValueMember = "Name";
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[1] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbFileName.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable GetFiles(string FileTYpe)
	{
		try
		{
			string empty = string.Empty;
			empty = " Select name,ID from tblFile where FileType='" + FileTYpe + "' Order by CreationDate Desc ";
			return new DAL.DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbFileName.SelectedIndex > 0)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath");
				if (rdbProduct.Checked)
				{
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select LineitemCode,LineItemDescription,ProductCode,ItemName,CostPrice,RetailPrice from tblSAPProducts Where FileName='", cmbFileName.SelectedValue), "'"));
					DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
					grdProducts.DataSource = dataTable;
					grdProducts.RetrieveStructure();
					ApplyGridSettings("MasterData");
				}
				else if (rdbGrn.Checked)
				{
					string strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select Date [Date],ReferenceNumber [Reference No.],ProductCode [Product Code],Quantity,Rate from tblSAPGRN Where FileName='", cmbFileName.SelectedValue), "' AND DocType='GR'"));
					DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
					grdProducts.DataSource = dataTable2;
					grdProducts.RetrieveStructure();
					ApplyGridSettings("GR");
				}
				else if (rdbGrr.Checked)
				{
					string strSql3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select Date [Date],ReferenceNumber [Reference No.],ProductCode [Product Code],Quantity,Rate from tblSAPGRN Where FileName='", cmbFileName.SelectedValue), "' AND DocType='RV'"));
					DataTable dataTable3 = new DAL.DALReports().GetDataTable(strSql3);
					grdProducts.DataSource = dataTable3;
					grdProducts.RetrieveStructure();
					ApplyGridSettings("GR");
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

	private void ProgressBar_Click(object sender, EventArgs e)
	{
	}

	public void ExportSales(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
		OracleTransaction oracleTransaction = default(OracleTransaction);
		if (rdbconfigOracle.Checked)
		{
			oracleConnection.Open();
			oracleTransaction = oracleConnection.BeginTransaction();
		}
		string text = string.Empty;
		int num = 0;
		string text2 = string.Empty;
		int num2 = 0;
		int num3 = 0;
		string text3 = string.Empty;
		int num4 = 0;
		string text4 = string.Empty;
		int num5 = 0;
		string text5 = string.Empty;
		try
		{
			DateTime now = DateAndTime.Now;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DataTable dataTable = new DataTable();
			DateTime dateTime;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
				object obj = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
				dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null)));
			}
			else
			{
				object obj2 = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'Out'";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(Conversions.ToString(obj2));
				if (dataRow != null)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				obj2 = "select  SyncTime from B1SyncConfiguration where TableName = 'Sales'";
				dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null)));
				SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FromDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ToDate", now);
				sqlCommand.Parameters.AddWithValue("@Type", "SO");
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			text = "SO" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text, "SO", "Out");
			text2 = "SR" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num2 = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text2, "SR", "Out");
			dataTable.Columns.Add("FileID", typeof(int), "iif(DocType = 'SO' , " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")");
			dataTable.Columns.Add("FileName", typeof(string), "iif(DocType = 'SO' , '" + text + "', '" + text2 + "')");
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
			StringBuilder stringBuilder = new StringBuilder();
			sqlBulkCopy.DestinationTableName = "ARInvoice";
			sqlBulkCopy.ColumnMappings.Add("DocType", "Doctype");
			sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
			sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
			sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
			sqlBulkCopy.ColumnMappings.Add("ShopCode", "CardCode");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("Qty", "Qty");
			sqlBulkCopy.ColumnMappings.Add("PricePerUnit", "PriceperUnit");
			sqlBulkCopy.ColumnMappings.Add("ProductDiscountPerUnit", "ProductDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CustomerDiscountPerUnit", "CustomerDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("MarketingDiscountPerUnit", "MarketingDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("AdjustmentDiscountPerUnit", "AdjustmentDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CoupondiscountPerUnit", "CouponDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("LoyaltydiscountPerUnit", "LoyaltydiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("SalesTaxPerUnit", "SalesTaxPerUnit");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
			sqlBulkCopy.ColumnMappings.Add("IsCreditSale", "IsCreditSale");
			if (RdbConfigFile.Checked)
			{
				sqlBulkCopy.WriteToServer(dataTable);
			}
			DataTable dataTable2 = new DataTable();
			SqlCommand sqlCommand2 = new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction);
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.AddWithValue("@FromDate", dateTime);
			sqlCommand2.Parameters.AddWithValue("@ToDate", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0, now, dtpDateTo.Value)));
			sqlCommand2.Parameters.AddWithValue("@Type", "Assembly");
			SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(sqlCommand2);
			sqlDataAdapter2.Fill(dataTable2);
			dataTable2.Columns.Add("FileID", typeof(int), "iif(DocType = 'SO' , " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")");
			dataTable2.Columns.Add("FileName", typeof(string), "iif(DocType = 'SO' , '" + text + "', '" + text2 + "')");
			sqlBulkCopy.DestinationTableName = "ARInvoiceAssembly";
			sqlBulkCopy.ColumnMappings.Clear();
			sqlBulkCopy.ColumnMappings.Add("DocType", "Doctype");
			sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
			sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
			sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
			sqlBulkCopy.ColumnMappings.Add("ShopCode", "CardCode");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("Qty", "Qty");
			sqlBulkCopy.ColumnMappings.Add("PricePerUnit", "PriceperUnit");
			sqlBulkCopy.ColumnMappings.Add("ProductDiscountPerUnit", "ProductDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CustomerDiscountPerUnit", "CustomerDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("MarketingDiscountPerUnit", "MarketingDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("AdjustmentDiscountPerUnit", "AdjustmentDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CoupondiscountPerUnit", "CouponDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("LoyaltydiscountPerUnit", "LoyaltydiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("SalesTaxPerUnit", "SalesTaxPerUnit");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
			sqlBulkCopy.ColumnMappings.Add("IsCreditSale", "IsCreditSale");
			sqlBulkCopy.ColumnMappings.Add("MasterID", "MasterID");
			sqlBulkCopy.ColumnMappings.Add("ChildID", "ChildID");
			sqlBulkCopy.ColumnMappings.Add("ChildCode", "ChildCode");
			if (RdbConfigFile.Checked)
			{
				sqlBulkCopy.WriteToServer(dataTable2);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.RowFilter = "DocType = 'SO'";
			if (defaultView.Count == 0)
			{
				string commandText = " Delete from tblfile where Name='" + text + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
			foreach (DataRow row in defaultView.ToTable().Rows)
			{
				DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DocType = 'SO' AND InvoiceNumber=", row["InvoiceNumber"]), " AND ShopCode='"), row["ShopCode"]), "'"), " AND DetailID="), row["DetailID"]), " ")));
				if ((array != null) & (array.Length != 0))
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow3 in array2)
					{
						if (RdbConfigFile.Checked)
						{
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow3["InvoiceNumber"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow3["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(dataRow3["CustomerNo"]))));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow3["ShopCode"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow3["ChildCode"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["Qty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow3["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow3["DocDate"])).ToString("yyyyMMdd"));
							stringBuilder.Append("\t");
							stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow3["DocTime"])).ToString("HHmmss"));
						}
						else if (rdbconfigOracle.Checked)
						{
							string cmdText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into ARInvoice (Doctype , DocDate , DocTime , InvoiceNumber , CardCode , DetailID , ProductCode , Qty , PriceperUnit, ProductDiscountPerUnit , CustomerDiscountPerUnit, MarketingDiscountPerUnit, AdjustmentDiscountPerUnit, CouponDiscountPerUnit, LoyaltydiscountPerUnit, SalesTaxPerUnit  , FileID, FileName , CustomerNo, IsCreditSale)  Values (   'SO',  to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow3["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow3["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "' , '"), dataRow3["InvoiceNumber"]), "' "), ", '"), dataRow3["ShopCode"]), "', "), row["DetailID"]), ", '"), dataRow3["ChildCode"]), "', "), dataRow3["Qty"]), ", "), dataRow3["PricePerUnit"]), ", "), dataRow3["ProductDiscountPerUnit"]), " , "), dataRow3["CustomerDiscountPerUnit"]), " , "), dataRow3["MarketingDiscountPerUnit"]), " ,"), dataRow3["AdjustmentDiscountPerUnit"]), " , "), dataRow3["CoupondiscountPerUnit"]), " , "), dataRow3["LoyaltydiscountPerUnit"]), " , "), dataRow3["SalesTaxPerUnit"]), " ,"), dataRow3["FileID"]), " , '"), dataRow3["FileName"]), "' ,'"), dataRow3["CustomerNo"]), "' , "), Convert.ToByte(RuntimeHelpers.GetObjectValue(row["IsCreditSale"]))), ")"));
							OracleCommand oracleCommand = new OracleCommand(cmdText, oracleConnection);
							oracleCommand.Transaction = oracleTransaction;
							oracleCommand.ExecuteNonQuery();
						}
					}
				}
				else if (RdbConfigFile.Checked)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["InvoiceNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(row["CustomerNo"]))));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["Qty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocTime"])).ToString("HHmmss"));
				}
				else if (rdbconfigOracle.Checked)
				{
					string cmdText2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into ARInvoice (Doctype , DocDate, DocTime , InvoiceNumber , CardCode , DetailID , ProductCode , Qty , PriceperUnit, ProductDiscountPerUnit , CustomerDiscountPerUnit, MarketingDiscountPerUnit, AdjustmentDiscountPerUnit, CouponDiscountPerUnit, LoyaltydiscountPerUnit, SalesTaxPerUnit  , FileID, FileName , CustomerNo, IsCreditSale)  Values (   'SO', to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "' , 'dd-mon-yyyy hh24:mi:ss') ,  '"), row["InvoiceNumber"]), "' "), ", '"), row["ShopCode"]), "', "), row["DetailID"]), ", '"), row["ProductCode"]), "', "), row["Qty"]), ", "), row["PricePerUnit"]), ", "), row["ProductDiscountPerUnit"]), " , "), row["CustomerDiscountPerUnit"]), " , "), row["MarketingDiscountPerUnit"]), " ,"), row["AdjustmentDiscountPerUnit"]), " , "), row["CoupondiscountPerUnit"]), " , "), row["LoyaltydiscountPerUnit"]), " , "), row["SalesTaxPerUnit"]), " ,"), row["FileID"]), " , '"), row["FileName"]), "' ,'"), row["CustomerNo"]), "' , "), Convert.ToByte(RuntimeHelpers.GetObjectValue(row["IsCreditSale"]))), ")"));
					OracleCommand oracleCommand2 = new OracleCommand(cmdText2, oracleConnection);
					oracleCommand2.Transaction = oracleTransaction;
					oracleCommand2.ExecuteNonQuery();
				}
			}
			if ((defaultView.Count != 0 && RdbConfigFile.Checked) ? true : false)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\SO"))
					{
						Directory.CreateDirectory(filePath + "\\SO");
					}
					StreamWriter streamWriter = new StreamWriter(new FileStream(filePath + "\\SO\\" + text + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					new SAPIntegrationDAL().InsertFileReadError(text, "SO", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing sales data in file. See Details " + ex2.Message);
				}
			}
			DataView defaultView2 = dataTable.DefaultView;
			defaultView2.RowFilter = "DocType = 'SR'";
			if (defaultView2.Count == 0)
			{
				string commandText2 = " Delete from tblfile where Name='" + text2 + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null);
			}
			stringBuilder.Clear();
			foreach (DataRow row2 in defaultView2.ToTable().Rows)
			{
				DataRow[] array3 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DocType = 'SR' AND InvoiceNumber=", row2["InvoiceNumber"]), " AND ShopCode='"), row2["ShopCode"]), "'"), " AND DetailID="), row2["DetailID"]), "")));
				if ((array3 != null) & (array3.Length != 0))
				{
					DataRow[] array4 = array3;
					foreach (DataRow dataRow5 in array4)
					{
						if (RdbConfigFile.Checked)
						{
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow5["InvoiceNumber"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow5["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(dataRow5["CustomerNo"]))));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow5["ShopCode"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow5["ChildCode"]));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow5["Qty"], -1)), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow5["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
							stringBuilder.Append("\t");
							stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow5["DocDate"])).ToString("yyyyMMdd"));
							stringBuilder.Append("\t");
							stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow5["DocTime"])).ToString("HHmmss"));
						}
						else if (rdbconfigOracle.Checked)
						{
							string cmdText3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into ARInvoice (Doctype , DocDate , DocTime , InvoiceNumber , CardCode , DetailID , ProductCode , Qty , PriceperUnit, ProductDiscountPerUnit , CustomerDiscountPerUnit, MarketingDiscountPerUnit, AdjustmentDiscountPerUnit, CouponDiscountPerUnit, LoyaltydiscountPerUnit, SalesTaxPerUnit  , FileID, FileName , CustomerNo, IsCreditSale)  Values (   'SR', to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow5["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow5["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "', 'dd-mon-yyyy hh24:mi:ss') , '"), dataRow5["InvoiceNumber"]), "' "), ", '"), dataRow5["ShopCode"]), "', "), row2["DetailID"]), ", '"), dataRow5["ChildCode"]), "', "), dataRow5["Qty"]), ", "), dataRow5["PricePerUnit"]), ", "), dataRow5["ProductDiscountPerUnit"]), " , "), dataRow5["CustomerDiscountPerUnit"]), " , "), dataRow5["MarketingDiscountPerUnit"]), " ,"), dataRow5["AdjustmentDiscountPerUnit"]), " , "), dataRow5["CoupondiscountPerUnit"]), " , "), dataRow5["LoyaltydiscountPerUnit"]), " , "), dataRow5["SalesTaxPerUnit"]), " ,"), dataRow5["FileID"]), " , '"), dataRow5["FileName"]), "' ,'"), dataRow5["CustomerNo"]), "' , "), Convert.ToByte(RuntimeHelpers.GetObjectValue(dataRow5["IsCreditSale"]))), ")"));
							OracleCommand oracleCommand3 = new OracleCommand(cmdText3, oracleConnection);
							oracleCommand3.Transaction = oracleTransaction;
							oracleCommand3.ExecuteNonQuery();
						}
					}
				}
				else if (RdbConfigFile.Checked)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2["InvoiceNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(row2["CustomerNo"]))));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2["ProductCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["Qty"], -1)), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row2["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row2["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row2["DocTime"])).ToString("HHmmss"));
				}
				else if (rdbconfigOracle.Checked)
				{
					string cmdText4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into ARInvoice (Doctype , DocDate , DocTime , InvoiceNumber , CardCode , DetailID , ProductCode , Qty , PriceperUnit, ProductDiscountPerUnit , CustomerDiscountPerUnit, MarketingDiscountPerUnit, AdjustmentDiscountPerUnit, CouponDiscountPerUnit, LoyaltydiscountPerUnit, SalesTaxPerUnit  , FileID, FileName , CustomerNo, IsCreditSale)  Values (   'SR', to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row2["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row2["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "', 'dd-mon-yyyy hh24:mi:ss') , '"), row2["InvoiceNumber"]), "' "), ", '"), row2["ShopCode"]), "', "), row2["DetailID"]), ", '"), row2["ProductCode"]), "', "), row2["Qty"]), ", "), row2["PricePerUnit"]), ", "), row2["ProductDiscountPerUnit"]), " , "), row2["CustomerDiscountPerUnit"]), " , "), row2["MarketingDiscountPerUnit"]), " ,"), row2["AdjustmentDiscountPerUnit"]), " , "), row2["CoupondiscountPerUnit"]), " , "), row2["LoyaltydiscountPerUnit"]), " , "), row2["SalesTaxPerUnit"]), " ,"), row2["FileID"]), " , '"), row2["FileName"]), "' ,'"), row2["CustomerNo"]), "' , "), Convert.ToByte(RuntimeHelpers.GetObjectValue(row2["IsCreditSale"]))), ")"));
					OracleCommand oracleCommand4 = new OracleCommand(cmdText4, oracleConnection);
					oracleCommand4.Transaction = oracleTransaction;
					oracleCommand4.ExecuteNonQuery();
				}
			}
			if ((defaultView2.Count != 0 && RdbConfigFile.Checked) ? true : false)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\SR"))
					{
						Directory.CreateDirectory(filePath + "\\SR");
					}
					StreamWriter streamWriter2 = new StreamWriter(new FileStream(filePath + "\\SR\\" + text2 + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter2.Write(stringBuilder.ToString());
					streamWriter2.Flush();
					streamWriter2.Close();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					new SAPIntegrationDAL().InsertFileReadError(text2, "SR", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing returns data in file. See Details " + ex4.Message);
				}
			}
			SqlCommand sqlCommand3 = new SqlCommand();
			sqlCommand3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0) ? new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction) : new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR)));
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", dtpDateTo.Value);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
			}
			else
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", now);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dateTime);
			}
			sqlCommand3.Parameters.AddWithValue("@Type", "PR");
			SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter(sqlCommand3);
			DataTable dataTable3 = new DataTable();
			sqlDataAdapter3.Fill(dataTable3);
			DataView defaultView3 = dataTable3.DefaultView;
			defaultView3.RowFilter = "Cash <> 0 OR CardAmount <> 0 OR ChequeAmount <> 0 OR CreditNote <> 0 OR MobilePayment <> 0 OR GiftCardAmount <> 0";
			text3 = "PR" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num3 = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text3, "PR", "Out");
			dataTable3.Columns.Add("FileID", typeof(int), Conversions.ToString(num3));
			dataTable3.Columns.Add("FileName", typeof(string), "'" + text3 + "'");
			dataTable3.Columns.Add("DocType", typeof(string), "'SO'");
			dataTable3.Columns.Add("BankTransfer", typeof(decimal), Conversions.ToString(0.0));
			sqlBulkCopy.DestinationTableName = "tblSAPExportedPayments";
			sqlBulkCopy.ColumnMappings.Clear();
			sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
			sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
			sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
			sqlBulkCopy.ColumnMappings.Add("ShopCode", "ShopCode");
			sqlBulkCopy.ColumnMappings.Add("Cash", "Cash");
			sqlBulkCopy.ColumnMappings.Add("CardAmount", "Card");
			sqlBulkCopy.ColumnMappings.Add("ChequeAmount", "Cheque");
			sqlBulkCopy.ColumnMappings.Add("CreditNote", "CreditNote");
			sqlBulkCopy.ColumnMappings.Add("MobilePayment", "MobilePayment");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
			sqlBulkCopy.ColumnMappings.Add("DocType", "DocType");
			sqlBulkCopy.ColumnMappings.Add("BankTransfer", "BankTransfer");
			sqlBulkCopy.ColumnMappings.Add("IsCreditSale", "IsCreditSale");
			sqlBulkCopy.ColumnMappings.Add("GiftCardAmount", "GiftCardPayment");
			if ((defaultView3.ToTable().Rows.Count > 0 && RdbConfigFile.Checked) ? true : false)
			{
				sqlBulkCopy.WriteToServer(defaultView3.ToTable());
			}
			stringBuilder.Clear();
			foreach (DataRow row3 in defaultView3.ToTable().Rows)
			{
				if (RdbConfigFile.Checked)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row3["InvoiceNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(row3["CustomerNo"]))));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row3["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row3["Cash"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row3["CardAmount"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(0m, global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row3["ChequeAmount"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row3["CreditNote"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row3["MobilePayment"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3["DocTime"])).ToString("HHmmss"));
				}
				else if (rdbconfigOracle.Checked)
				{
					string cmdText5 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into tblSAPExportedPayments ( DocDate , DocTime , InvoiceNumber , ShopCode, Cash , Card , Cheque, CreditNote , MobilePayment,   FileID , FileName, CustomerNo, DocType , BankTransfer, IsCreditSale , GiftCardPayment ) Values (to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "', 'dd-mon-yyyy hh24:mi:ss'), "), row3["InvoiceNumber"]), ", '"), row3["ShopCode"]), "'"), " , "), row3["Cash"]), " , "), row3["CardAmount"]), ", "), row3["ChequeAmount"]), ", "), row3["CreditNote"]), ", "), row3["MobilePayment"]), ", "), row3["FileID"]), "  "), " ,  '"), row3["FileName"]), "' , '"), row3["CustomerNo"]), "' , 'PR' , "), row3["BankTransfer"]), ", "), Convert.ToByte(RuntimeHelpers.GetObjectValue(row3["IsCreditSale"]))), " , "), row3["GiftCardAmount"]), " ) "));
					OracleCommand oracleCommand5 = new OracleCommand(cmdText5, oracleConnection);
					oracleCommand5.Transaction = oracleTransaction;
					oracleCommand5.ExecuteNonQuery();
				}
			}
			if (RdbConfigFile.Checked)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\PR"))
					{
						Directory.CreateDirectory(filePath + "\\PR");
					}
					StreamWriter streamWriter3 = new StreamWriter(new FileStream(filePath + "\\PR\\" + text3 + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter3.Write(stringBuilder.ToString());
					streamWriter3.Flush();
					streamWriter3.Close();
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					new SAPIntegrationDAL().InsertFileReadError(text3, "PR", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing Payment Request data in file. See Details " + ex6.Message);
				}
			}
			sqlCommand3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0) ? new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction) : new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR)));
			sqlDataAdapter3 = new SqlDataAdapter(sqlCommand3);
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", dtpDateTo.Value);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
			}
			else
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", now);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dateTime);
			}
			sqlCommand3.Parameters.AddWithValue("@Type", "LP");
			DataTable dataTable4 = new DataTable();
			sqlDataAdapter3.Fill(dataTable4);
			if (dataTable4.Rows.Count > 0 && RdbConfigFile.Checked)
			{
				text4 = "LP" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				num4 = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text4, "LP", "Out");
				dataTable4.Columns.Add("FileID", typeof(int), Conversions.ToString(num4));
				dataTable4.Columns.Add("FileName", typeof(string), "'" + text4 + "'");
				sqlBulkCopy.DestinationTableName = "tblSAPExportedEarnedPoints";
				sqlBulkCopy.ColumnMappings.Clear();
				sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
				sqlBulkCopy.ColumnMappings.Add("ShopCode", "Shop");
				sqlBulkCopy.ColumnMappings.Add("DocDate", "Date");
				sqlBulkCopy.ColumnMappings.Add("DocTime", "Time");
				sqlBulkCopy.ColumnMappings.Add("PointsEarned", "PointsEarned");
				sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
				sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
				sqlBulkCopy.WriteToServer(dataTable4);
				stringBuilder.Clear();
				foreach (DataRow row4 in dataTable4.Rows)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row4["InvoiceNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row4["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row4["PointsEarned"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row4["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row4["DocTime"])).ToString("HHmmss"));
				}
				try
				{
					if (!Directory.Exists(filePath + "\\LP"))
					{
						Directory.CreateDirectory(filePath + "\\LP");
					}
					StreamWriter streamWriter4 = new StreamWriter(new FileStream(filePath + "\\LP\\" + text4 + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter4.Write(stringBuilder.ToString());
					streamWriter4.Flush();
					streamWriter4.Close();
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					new SAPIntegrationDAL().InsertFileReadError(text4, "LP", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing Loyalty Points data in file. See Details " + ex8.Message);
				}
			}
			sqlCommand3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0) ? new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction) : new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR)));
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", dtpDateTo.Value);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dtpDateFrom.Value);
			}
			else
			{
				sqlCommand3.Parameters.AddWithValue("@ToDate", now);
				sqlCommand3.Parameters.AddWithValue("@FromDate", dateTime);
			}
			sqlCommand3.Parameters.AddWithValue("@Type", "DP");
			sqlDataAdapter3 = new SqlDataAdapter(sqlCommand3);
			DataTable dataTable5 = new DataTable();
			sqlDataAdapter3.Fill(dataTable5);
			if (dataTable5.Rows.Count > 0 && RdbConfigFile.Checked)
			{
				text5 = "DP" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				num5 = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text5, "DP", "Out");
				dataTable5.Columns.Add("FileID", typeof(int), Conversions.ToString(num5));
				dataTable5.Columns.Add("FileName", typeof(string), "'" + text5 + "'");
				sqlBulkCopy.DestinationTableName = "tblSAPExportedAdvanceReceived";
				sqlBulkCopy.ColumnMappings.Clear();
				sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
				sqlBulkCopy.ColumnMappings.Add("ShopCode", "Shop");
				sqlBulkCopy.ColumnMappings.Add("DocDate", "Date");
				sqlBulkCopy.ColumnMappings.Add("DocTime", "Time");
				sqlBulkCopy.ColumnMappings.Add("AdvanceReceived", "AdvanceReceived");
				sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
				sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
				sqlBulkCopy.ColumnMappings.Add("RefNo", "RefNo");
				sqlBulkCopy.WriteToServer(dataTable5);
				stringBuilder.Clear();
				foreach (DataRow row5 in dataTable5.Rows)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row5["RefNo"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row5["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row5["AdvanceReceived"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row5["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row5["DocTime"])).ToString("HHmmss"));
				}
				try
				{
					if (!Directory.Exists(filePath + "\\DP"))
					{
						Directory.CreateDirectory(filePath + "\\DP");
					}
					StreamWriter streamWriter5 = new StreamWriter(new FileStream(filePath + "\\DP\\" + text5 + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter5.Write(stringBuilder.ToString());
					streamWriter5.Flush();
					streamWriter5.Close();
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					new SAPIntegrationDAL().InsertFileReadError(text5, "DP", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing Loyalty Points data in file. See Details " + ex10.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime("Sales", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
				}
			}
			else if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("Sales", sqlTransaction, UseCurrentDate: false, now);
			}
			sqlTransaction.Commit();
			if (rdbconfigOracle.Checked)
			{
				oracleTransaction.Commit();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			sqlTransaction.Rollback();
			if (rdbconfigOracle.Checked)
			{
				oracleTransaction.Rollback();
			}
			if (RdbConfigFile.Checked)
			{
				try
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\SO\\" + text + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\SO\\" + text + ".dat");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\SR\\" + text2 + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\SR\\" + text2 + ".dat");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\PR\\" + text3 + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\PR\\" + text3 + ".dat");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\LP\\" + text4 + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\LP\\" + text4 + ".dat");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\DP\\" + text5 + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\DP\\" + text5 + ".dat");
					}
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					throw new Exception("error occured while deleting the files. See detail: " + ex14.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex12;
		}
		finally
		{
			sqlConnection.Close();
			if (rdbconfigOracle.Checked)
			{
				oracleConnection.Close();
			}
		}
	}

	public void ExportAdvanceOrders(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = string.Empty;
		int num = 0;
		try
		{
			DateTime now = DateAndTime.Now;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DataTable dataTable = new DataTable();
			DateTime dateTime;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
				object obj = "select  SyncTime from B1SyncConfiguration where TableName = 'AdvanceOrders'";
				dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null)));
			}
			else
			{
				string empty = string.Empty;
				empty = "select  SyncTime from B1SyncConfiguration where TableName = 'AdvanceOrders'";
				dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
				SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FromDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ToDate", now);
				sqlCommand.Parameters.AddWithValue("@Type", "AS");
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			DataTable dataTable2 = new DataTable();
			SqlCommand sqlCommand2 = new SqlCommand("SPExportSAPTransactions", sqlConnection, sqlTransaction);
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.AddWithValue("@FromDate", dateTime);
			sqlCommand2.Parameters.AddWithValue("@ToDate", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0, now, dtpDateTo.Value)));
			sqlCommand2.Parameters.AddWithValue("@Type", "AS_Assembly");
			SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(sqlCommand2);
			sqlDataAdapter2.Fill(dataTable2);
			text = "AS" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text, "AS", "Out");
			dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
			dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
			sqlBulkCopy.DestinationTableName = "ARInvoice";
			sqlBulkCopy.ColumnMappings.Add("DocType", "Doctype");
			sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
			sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
			sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
			sqlBulkCopy.ColumnMappings.Add("ShopCode", "CardCode");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("Qty", "Qty");
			sqlBulkCopy.ColumnMappings.Add("PricePerUnit", "PriceperUnit");
			sqlBulkCopy.ColumnMappings.Add("ProductDiscountPerUnit", "ProductDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CustomerDiscountPerUnit", "CustomerDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("MarketingDiscountPerUnit", "MarketingDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("AdjustmentDiscountPerUnit", "AdjustmentDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CoupondiscountPerUnit", "CouponDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("LoyaltydiscountPerUnit", "LoyaltydiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("SalesTaxPerUnit", "SalesTaxPerUnit");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
			sqlBulkCopy.ColumnMappings.Add("RefNo", "RefNo");
			sqlBulkCopy.WriteToServer(dataTable);
			dataTable2.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
			dataTable2.Columns.Add("FileName", typeof(string), "'" + text + "'");
			sqlBulkCopy.DestinationTableName = "ARInvoiceAssembly";
			sqlBulkCopy.ColumnMappings.Clear();
			sqlBulkCopy.ColumnMappings.Add("DocType", "Doctype");
			sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
			sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
			sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
			sqlBulkCopy.ColumnMappings.Add("ShopCode", "CardCode");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("Qty", "Qty");
			sqlBulkCopy.ColumnMappings.Add("PricePerUnit", "PriceperUnit");
			sqlBulkCopy.ColumnMappings.Add("ProductDiscountPerUnit", "ProductDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CustomerDiscountPerUnit", "CustomerDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("MarketingDiscountPerUnit", "MarketingDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("AdjustmentDiscountPerUnit", "AdjustmentDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("CoupondiscountPerUnit", "CouponDiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("LoyaltydiscountPerUnit", "LoyaltydiscountPerUnit");
			sqlBulkCopy.ColumnMappings.Add("SalesTaxPerUnit", "SalesTaxPerUnit");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
			sqlBulkCopy.ColumnMappings.Add("MasterID", "MasterID");
			sqlBulkCopy.ColumnMappings.Add("ChildID", "ChildID");
			sqlBulkCopy.ColumnMappings.Add("ChildCode", "ChildCode");
			sqlBulkCopy.ColumnMappings.Add("RefNo", "RefNo");
			sqlBulkCopy.WriteToServer(dataTable2);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DocType = 'AS' AND InvoiceNumber=", row["InvoiceNumber"]), " AND ShopCode='"), row["ShopCode"]), "'"), " AND DetailID="), row["DetailID"]), " ")));
				if ((array != null) & (array.Length != 0))
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow2 in array2)
					{
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow2["RefNo"]));
						stringBuilder.Append("\t");
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow2["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(dataRow2["CustomerNo"]))));
						stringBuilder.Append("\t");
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow2["ShopCode"]));
						stringBuilder.Append("\t");
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(dataRow2["ChildCode"]));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["Qty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(decimal.Round(Conversions.ToDecimal(dataRow2["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
						stringBuilder.Append("\t");
						stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow2["DocDate"])).ToString("yyyyMMdd"));
						stringBuilder.Append("\t");
						stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow2["DocTime"])).ToString("HHmmss"));
					}
				}
				else
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["RefNo"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsCreditSale"], 0, TextCompare: false), " ", RuntimeHelpers.GetObjectValue(row["CustomerNo"]))));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["Qty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["PricePerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["ProductDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["CustomerDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["MarketingDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["AdjustmentDiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["CoupondiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["LoyaltydiscountPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["SalesTaxPerUnit"]), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocTime"])).ToString("HHmmss"));
				}
			}
			if (dataTable.Rows.Count != 0)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\AS"))
					{
						Directory.CreateDirectory(filePath + "\\AS");
					}
					StreamWriter streamWriter = new StreamWriter(new FileStream(filePath + "\\AS\\" + text + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Error occured while writing Advance Orders data in file. See Details " + ex2.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime("AdvanceOrders", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
				}
			}
			else if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("AdvanceOrders", sqlTransaction, UseCurrentDate: false, now);
			}
			sqlTransaction.Commit();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\AS\\" + text + ".dat")) ? true : false)
				{
					File.Delete(filePath + "\\AS\\" + text + ".dat");
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw new Exception("error occured while deleting the files. See detail: " + ex6.Message);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void ExportAudits(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
		OracleTransaction oracleTransaction = default(OracleTransaction);
		if (rdbconfigOracle.Checked)
		{
			oracleConnection.Open();
			oracleTransaction = oracleConnection.BeginTransaction();
		}
		string text = string.Empty;
		int num = 0;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DateTime now = DateAndTime.Now;
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
			}
			else
			{
				string commandText = "select  SyncTime from B1SyncConfiguration where TableName = 'Audits'";
				DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FromDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ToDate", now);
				sqlCommand.Parameters.AddWithValue("@Type", "PI");
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			text = "PI" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text, "PI", "Out");
			dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
			dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
			sqlBulkCopy.DestinationTableName = "tblSAPExportedAudits";
			sqlBulkCopy.ColumnMappings.Add("Date", "Date");
			sqlBulkCopy.ColumnMappings.Add("Time", "Time");
			sqlBulkCopy.ColumnMappings.Add("AuditNumber", "AuditNumber");
			sqlBulkCopy.ColumnMappings.Add("Shop", "Shop");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("DifferenceQty", "DifferenceQty");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			if (RdbConfigFile.Checked)
			{
				sqlBulkCopy.WriteToServer(dataTable);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in dataTable.Rows)
			{
				if (RdbConfigFile.Checked)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["AuditNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["DetailID"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["Shop"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["DifferenceQty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Date"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Time"])).ToString("HHmmss"));
				}
				else if (rdbconfigOracle.Checked)
				{
					string cmdText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into tblSAPExportedAudits (AuditDate , AuditTime, AuditNumber, Shop, DetailID, ProductCode, DifferenceQty, FileID, FileName  )Values (to_date('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Date"])).ToString("dd-MMM-yyyy HH:mm:ss"), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Time"])).ToString("dd-MMM-yyyy HH:mm:ss")), "', 'dd-mon-yyyy hh24:mi:ss'), "), row["AuditNumber"]), ", '"), row["Shop"]), "', "), row["DetailID"]), ",'"), row["ProductCode"]), "',"), row["DifferenceQty"]), ","), row["FileID"]), ", '"), row["FileName"]), "')"));
					OracleCommand oracleCommand = new OracleCommand(cmdText, oracleConnection);
					oracleCommand.Transaction = oracleTransaction;
					oracleCommand.ExecuteNonQuery();
				}
			}
			if ((dataTable.Rows.Count != 0 && RdbConfigFile.Checked) ? true : false)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\PI"))
					{
						Directory.CreateDirectory(filePath + "\\PI");
					}
					StreamWriter streamWriter = new StreamWriter(new FileStream(filePath + "\\PI\\" + text + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Error occured while writing Physical Inventory data in file. See Details " + ex2.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime("Audits", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
				}
			}
			else if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("Audits", sqlTransaction, UseCurrentDate: false, now);
			}
			sqlTransaction.Commit();
			if (rdbconfigOracle.Checked)
			{
				oracleTransaction.Commit();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			if (rdbconfigOracle.Checked)
			{
				oracleTransaction.Rollback();
			}
			if (RdbConfigFile.Checked)
			{
				try
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\PI\\" + text + ".dat")) ? true : false)
					{
						File.Delete(filePath + "\\PI\\" + text + ".dat");
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					throw new Exception("error occured while deleting the files. See detail: " + ex6.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
			if (rdbconfigOracle.Checked)
			{
				oracleConnection.Close();
			}
		}
	}

	public void ExportAudits()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)grdSalesData.DataSource).Copy();
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
			sqlBulkCopy.DestinationTableName = "tblSAPExportedAudits";
			sqlBulkCopy.ColumnMappings.Add("Date", "Date");
			sqlBulkCopy.ColumnMappings.Add("Time", "Time");
			sqlBulkCopy.ColumnMappings.Add("AuditNumber", "AuditNumber");
			sqlBulkCopy.ColumnMappings.Add("Shop", "Shop");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("DifferenceQty", "DifferenceQty");
			sqlBulkCopy.WriteToServer(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("Audits", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
			}
			sqlTransaction.Commit();
			grdSalesData.DataSource = null;
			ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
			MaintainImportExportSession(CreateSession: false, CalledFrom);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			MaintainImportExportSession(CreateSession: false, CalledFrom);
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void ExportSTRs(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = string.Empty;
		int num = 0;
		try
		{
			DateTime now = DateAndTime.Now;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
			}
			else
			{
				string commandText = "select  SyncTime from B1SyncConfiguration where TableName = 'STRs'";
				DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FromDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ToDate", now);
				sqlCommand.Parameters.AddWithValue("@Type", "TP");
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			text = "TP" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text, "TP", "Out");
			dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
			dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
			sqlBulkCopy.DestinationTableName = "tblSAPExportedSTRs";
			sqlBulkCopy.ColumnMappings.Add("STRNumber", "STRNumber");
			sqlBulkCopy.ColumnMappings.Add("DispatchDate", "DispatchDate");
			sqlBulkCopy.ColumnMappings.Add("DispatchTime", "DispatchTime");
			sqlBulkCopy.ColumnMappings.Add("ReceiveDate", "ReceiveDate");
			sqlBulkCopy.ColumnMappings.Add("ReceiveTime", "ReceiveTime");
			sqlBulkCopy.ColumnMappings.Add("DetailID", "DetailID");
			sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
			sqlBulkCopy.ColumnMappings.Add("DispatchQty", "DispatchQty");
			sqlBulkCopy.ColumnMappings.Add("ReceiveQty", "ReceiveQty");
			sqlBulkCopy.ColumnMappings.Add("FromLocation", "FromLocation");
			sqlBulkCopy.ColumnMappings.Add("ToLocation", "ToLocation");
			sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
			sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
			sqlBulkCopy.WriteToServer(dataTable);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in dataTable.Rows)
			{
				stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["STRNumber"]));
				stringBuilder.Append("\t");
				stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["DetailID"]));
				stringBuilder.Append("\t");
				stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
				stringBuilder.Append("\t");
				stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["FromLocation"]));
				stringBuilder.Append("\t");
				stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ToLocation"]));
				stringBuilder.Append("\t");
				stringBuilder.Append(decimal.Round(Conversions.ToDecimal(row["ReceiveQty"]), global::Utility.Utility.gintQtyRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintQtyRound)).Replace(",", ""));
				stringBuilder.Append("\t");
				stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["ReceiveDate"])).ToString("yyyyMMdd"));
				stringBuilder.Append("\t");
				stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["ReceiveTime"])).ToString("HHmmss"));
			}
			if (dataTable.Rows.Count != 0)
			{
				try
				{
					if (!Directory.Exists(filePath + "\\TP"))
					{
						Directory.CreateDirectory(filePath + "\\TP");
					}
					StreamWriter streamWriter = new StreamWriter(new FileStream(filePath + "\\TP\\" + text + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Error occured while writing STRs data in file. See Details " + ex2.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime("STRs", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
				}
			}
			else if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("STRs", sqlTransaction, UseCurrentDate: false, now);
			}
			sqlTransaction.Commit();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\TP\\" + text + ".dat")) ? true : false)
				{
					File.Delete(filePath + "\\TP\\" + text + ".dat");
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw new Exception("error occured while deleting the files. See detail: " + ex6.Message);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void ExportPayments(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		string text = string.Empty;
		try
		{
			DateTime now = DateAndTime.Now;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
			}
			else
			{
				string commandText = "select  SyncTime from B1SyncConfiguration where TableName = 'Payments'";
				DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				SqlCommand sqlCommand = new SqlCommand("SPExportSAPTransactions", new SqlConnection(SQLHelper.CON_STR));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FromDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ToDate", now);
				sqlCommand.Parameters.AddWithValue("@Type", "Receipt");
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			if (dataTable.Rows.Count > 0)
			{
				text = "DP" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, text, "Payments", "Out");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
				dataTable.Columns.Add("ChequeAmount", typeof(double), Conversions.ToString(0.0));
				dataTable.Columns.Add("CreditNote", typeof(double), Conversions.ToString(0.0));
				dataTable.Columns.Add("MobilePayment", typeof(double), Conversions.ToString(0.0));
				SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction);
				sqlBulkCopy.DestinationTableName = "tblSAPExportedPayments";
				sqlBulkCopy.ColumnMappings.Clear();
				sqlBulkCopy.ColumnMappings.Add("DocDate", "DocDate");
				sqlBulkCopy.ColumnMappings.Add("DocTime", "DocTime");
				sqlBulkCopy.ColumnMappings.Add("InvoiceNumber", "InvoiceNumber");
				sqlBulkCopy.ColumnMappings.Add("ShopCode", "ShopCode");
				sqlBulkCopy.ColumnMappings.Add("CashAmount", "Cash");
				sqlBulkCopy.ColumnMappings.Add("CardAmount", "Card");
				sqlBulkCopy.ColumnMappings.Add("ChequeAmount", "Cheque");
				sqlBulkCopy.ColumnMappings.Add("CreditNote", "CreditNote");
				sqlBulkCopy.ColumnMappings.Add("MobilePayment", "MobilePayment");
				sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
				sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
				sqlBulkCopy.ColumnMappings.Add("CustomerNo", "CustomerNo");
				sqlBulkCopy.ColumnMappings.Add("Transaction_Type", "DocType");
				sqlBulkCopy.ColumnMappings.Add("BankTransfer", "BankTransfer");
				sqlBulkCopy.WriteToServer(dataTable);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Clear();
				foreach (DataRow row in dataTable.Rows)
				{
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["InvoiceNumber"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(RuntimeHelpers.GetObjectValue(row["ShopCode"]));
					stringBuilder.Append("\t");
					stringBuilder.Append(decimal.Round(Conversions.ToDecimal(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Transaction_Type"], "CustPayment", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["CashAmount"], row["CardAmount"]), row["BankTransfer"]), -1), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["CashAmount"], row["CardAmount"]), row["BankTransfer"]))), global::Utility.Utility.gintAmountRound).ToString("N" + Conversions.ToString(global::Utility.Utility.gintAmountRound)).Replace(",", ""));
					stringBuilder.Append("\t");
					stringBuilder.Append(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocDate"])).ToString("yyyyMMdd"));
					stringBuilder.Append("\t");
					stringBuilder.AppendLine(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocTime"])).ToString("HHmmss"));
				}
				try
				{
					if (!Directory.Exists(filePath + "\\DP"))
					{
						Directory.CreateDirectory(filePath + "\\DP");
					}
					StreamWriter streamWriter = new StreamWriter(new FileStream(filePath + "\\DP\\" + text + ".dat", FileMode.Create, FileAccess.ReadWrite));
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					new SAPIntegrationDAL().InsertFileReadError(text, "Payments", "", "Error", "error occured while writing data into the file", "Out");
					throw new Exception("Error occured while writing Payment Request data in file. See Details " + ex2.Message);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime("Payments", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
				}
			}
			else if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("Payments", sqlTransaction, UseCurrentDate: false, now);
			}
			sqlTransaction.Commit();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && File.Exists(filePath + "\\DP\\" + text + ".dat")) ? true : false)
				{
					File.Delete(filePath + "\\DP\\" + text + ".dat");
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw new Exception("error occured while deleting the files. See detail: " + ex6.Message);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void ExportGiftCardSales(string filePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
		oracleConnection.Open();
		OracleTransaction oracleTransaction = oracleConnection.BeginTransaction();
		int num = 0;
		string empty = string.Empty;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				string left = MaintainImportExportSession(CreateSession: true, CalledFrom);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Busy", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
					grdSalesData.DataSource = null;
					return;
				}
			}
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				dataTable = ((DataTable)grdSalesData.DataSource).Copy();
			}
			if (dataTable.Rows.Count > 0)
			{
				empty = "GCS" + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				num = new SAPIntegrationDAL().InsertFileReference(sqlTransaction, empty, "GCS", "Out");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + empty + "'");
				foreach (DataRow row in dataTable.Rows)
				{
					string cmdText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblSAPExportedGiftCardSales (FileID , FileName , DocDate , DocTime, InvoiceNumber,ShopCode,TopUpAmount, CardNo)Values (", row["FileID"]), " , '"), row["FileName"]), "' ,to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocDate"])).ToString("dd-MMM-yyyy HH:mm:ss")), "' , 'dd-mon-yyyy hh24:mi:ss'), to_date('"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DocTime"])).ToString("dd-MMM-yyyy HH:mm:ss")), "', 'dd-mon-yyyy hh24:mi:ss') , "), row["InvoiceNumber"]), " , '"), row["ShopCode"]), "' , "), row["GiftCardAmount"]), " , '"), row["CardNo"]), "')"));
					OracleCommand oracleCommand = new OracleCommand(cmdText, oracleConnection);
					oracleCommand.Transaction = oracleTransaction;
					oracleCommand.ExecuteNonQuery();
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0 && dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime("GiftCardSales", sqlTransaction, UseCurrentDate: false, dtpDateTo.Value);
			}
			sqlTransaction.Commit();
			oracleTransaction.Commit();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				grdSalesData.DataSource = null;
				MaintainImportExportSession(CreateSession: false, CalledFrom);
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been exported successfully.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			oracleTransaction.Rollback();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				MaintainImportExportSession(CreateSession: false, CalledFrom);
			}
			throw ex2;
		}
		finally
		{
			oracleConnection.Close();
			sqlConnection.Close();
		}
	}

	private void btnViewExported_Click(object sender, EventArgs e)
	{
		try
		{
			if (optViewSales.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
			}
			else if (optViewAdvance.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
			}
			else if (optViewAudits.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
			}
			else if (optViewSTRs.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
			}
			else if (optViewPayment.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
			}
			else if (optViewGiftCardSale.Checked)
			{
				ViewRecords(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmbViewFileName.SelectedValue)));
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

	private void ViewRecords(int FileID)
	{
		try
		{
			string empty = string.Empty;
			if (optViewSales.Checked)
			{
				if (OptViewSO.Checked)
				{
					empty = "select   DocType [Doc Type] , InvoiceNumber [Invoice Number], DetailID [Line Item Number], cardcode [Shop Code], CustomerNo [Customer No.],ProductCode [Product code], Qty , PricePerUnit [Price Per Unit] , ProductDiscountPerUnit [Product Discount Per Unit], CustomerDiscountPerUnit [Customer Discount Per Unit],  MarketingDiscountPerUnit [Marketing Discount Per Unit], AdjustmentDiscountPerUnit [Adjustment Discount Per Unit],  CoupondiscountPerUnit [Coupon Discount Per Unit] , LoyaltydiscountPerUnit [Loyalty Discount Per Unit] ,  SalesTaxPerUnit [Sales Tax Per Unit], DocDate [Doc Date] , DocTime [Doc Time]  from arInvoice where DocType = 'SO' and  fileID = " + Conversions.ToString(FileID);
					grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumSales");
				}
				else if (optViewSR.Checked)
				{
					empty = "select   DocType [Doc Type] , InvoiceNumber [Invoice Number], DetailID [Line Item Number], cardcode [Shop Code], CustomerNo [Customer No.], ProductCode [Product code], Qty , PricePerUnit [Price Per Unit] , ProductDiscountPerUnit [Product Discount Per Unit], CustomerDiscountPerUnit [Customer Discount Per Unit],  MarketingDiscountPerUnit [Marketing Discount Per Unit], AdjustmentDiscountPerUnit [Adjustment Discount Per Unit],  CoupondiscountPerUnit [Coupon Discount Per Unit] , LoyaltydiscountPerUnit [Loyalty Discount Per Unit] ,  SalesTaxPerUnit [Sales Tax Per Unit], DocDate [Doc Date] , DocTime [Doc Time]   from arInvoice where DocType = 'SR' and  fileID = " + Conversions.ToString(FileID);
					grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumSales");
				}
				else if (optViewPR.Checked)
				{
					empty = " select [InvoiceNumber] [Invoice Number], [ShopCode] [Shop Code], [CustomerNo] [Customer No.],[Cash],[Card],[Cheque],[CreditNote] [Credit Note] , [MobilePayment] [Mobile Payment],  [DocDate] [Doc Date], [DocTime] [Doc time] from [dbo].[tblSAPExportedPayments] where fileID = " + Conversions.ToString(FileID);
					grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumPayments");
				}
				else if (optViewDP.Checked)
				{
					empty = " select [InvoiceNumber] [Invoice Number] , [Shop] [Shop Code] , [AdvanceReceived] [Advance Received] , [Date], [Time]  from [dbo].[tblSAPExportedAdvanceReceived] where fileID = " + Conversions.ToString(FileID);
					grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumAdvances");
				}
				else if (optViewLP.Checked)
				{
					empty = " select [InvoiceNumber] [Invoice Number] , [Shop] [Shop Code] , [PointsEarned] [Points Earned] , [Date], [Time] from  [dbo].[tblSAPExportedEarnedPoints] where fileID = " + Conversions.ToString(FileID);
					grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
					grdSalesData.RetrieveStructure();
					ApplyGridSettings("EnumPoints");
				}
			}
			else if (optViewAdvance.Checked)
			{
				empty = "select   DocType [Doc Type] , InvoiceNumber [Invoice Number], DetailID [Line Item Number], cardcode [Shop Code], CustomerNo [Customer No.],  ProductCode [Product code], Qty , PricePerUnit [Price Per Unit] , ProductDiscountPerUnit [Product Discount Per Unit], CustomerDiscountPerUnit [Customer Discount Per Unit],  MarketingDiscountPerUnit [Marketing Discount Per Unit], AdjustmentDiscountPerUnit [Adjustment Discount Per Unit],  CoupondiscountPerUnit [Coupon Discount Per Unit] , LoyaltydiscountPerUnit [Loyalty Discount Per Unit] ,  SalesTaxPerUnit [Sales Tax Per Unit], DocDate [Doc Date] , DocTime [Doc Time]   from arInvoice where DocType = 'AS' and fileID = " + Conversions.ToString(FileID);
				grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
				grdSalesData.RetrieveStructure();
				ApplyGridSettings("EnumSales");
			}
			else if (optViewAudits.Checked)
			{
				empty = " select [AuditNumber] [Audit Number] ,[DetailID] [Line Item Number] ,  [Shop]  , [ProductCode] [Product Code] , [DifferenceQty] [Difference QTy], [Date], [Time] from [tblSAPExportedAudits] where fileid = " + Conversions.ToString(FileID);
				grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
				grdSalesData.RetrieveStructure();
				ApplyGridSettings("EnumAudits");
			}
			else if (optViewSTRs.Checked)
			{
				empty = " select strnumber [STR Number] , DetailID [Line Item Number], ProductCode [Product code] , fromLocation [Source Shop],  toLocation [Destination Shop], DispatchQty [Dispatch Qty], ReceiveQty [Receive Qty] , DispatchDate [Dispatch Date], Dispatchtime [Dispatch Time],  ReceiveDate [Receive Date] , ReceiveTime [Receive Time]  from [tblSAPExportedSTRs] where fileid = " + Conversions.ToString(FileID);
				grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
				grdSalesData.RetrieveStructure();
				ApplyGridSettings("EnumSTR");
			}
			else if (optViewPayment.Checked)
			{
				empty = " select  [ShopCode] [Shop Code], [InvoiceNumber] [Receipt #], [CustomerNo] [Customer No.],[Cash] [Cash Amount],[Card] [Card Amount], [BankTransfer] [Bank Transfer],[DocType] [TType], Case when DocType='CustReceipt' then 'Receipt' else 'Payment' end [Transaction Type],  [DocDate] [Transaction Date], [DocTime] [Transaction Time] from [dbo].[tblSAPExportedPayments] where fileID = " + Conversions.ToString(FileID);
				grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
				grdSalesData.RetrieveStructure();
				ApplyGridSettings("EnumReceipts");
			}
			else if (optViewGiftCardSale.Checked)
			{
				empty = " select  [ShopCode] [Shop Code], [InvoiceNumber] [Receipt #],   [DocDate] [Transaction Date], [DocTime] [Transaction Time] ,  TopUpAmount as [Top Up Amount],  [CardNo] [Card No.] from [dbo].[tblSAPExportedGiftCardSales] where fileID = " + Conversions.ToString(FileID);
				grdSalesData.DataSource = new DAL.DALReports().GetDataTable(empty);
				grdSalesData.RetrieveStructure();
				ApplyGridSettings("EnumGiftCardSales");
			}
			btnExport.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbViewFileName_Enter(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = GetFiles("");
			if (optViewSales.Checked)
			{
				if (OptViewSO.Checked)
				{
					dataTable = GetFiles("SO");
				}
				else if (optViewSR.Checked)
				{
					dataTable = GetFiles("SR");
				}
				else if (optViewPR.Checked)
				{
					dataTable = GetFiles("PR");
				}
				else if (optViewDP.Checked)
				{
					dataTable = GetFiles("DP");
				}
				else if (optViewLP.Checked)
				{
					dataTable = GetFiles("LP");
				}
			}
			else if (optViewAdvance.Checked)
			{
				dataTable = GetFiles("AS");
			}
			else if (optViewAudits.Checked)
			{
				dataTable = GetFiles("PI");
			}
			else if (optViewSTRs.Checked)
			{
				dataTable = GetFiles("TP");
			}
			else if (optViewPayment.Checked)
			{
				dataTable = GetFiles("Payments");
			}
			else if (optViewGiftCardSale.Checked)
			{
				dataTable = GetFiles("GCS");
			}
			cmbViewFileName.DisplayMember = "Name";
			cmbViewFileName.ValueMember = "ID";
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[1] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbViewFileName.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optViewSales_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optViewSales.Checked)
			{
				OptViewSO.Checked = true;
				GroupBox13.Visible = true;
			}
			else
			{
				GroupBox13.Visible = false;
			}
			cmbViewFileName.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void OptViewSO_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			cmbViewFileName.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHistory_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = "select  TableName as [Transaction Type],  Synctime [Synced up to] from B1SyncConfiguration ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			grdImportHistory.DataSource = dataTable;
			grdImportHistory.RetrieveStructure();
			grdImportHistory.RootTable.Columns["Synced up to"].FormatString = "dd-MMM-yyyy HH:mm:ss.fff";
			grdImportHistory.AutoSizeColumns();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnViewError_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select FileName , Date , Error_Description from tblsaperrorlog where error_status = 'Error' and Direction = ", Interaction.IIf(optIn.Checked, "'IN'", "'Out'"));
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(Conversions.ToString(obj));
			if (dataRow == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No Error Found.");
				return;
			}
			txtFileName.Text = Conversions.ToString(dataRow["FileName"]);
			txtFileName.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(optIn.Checked, "IN", "Out"));
			dtpError.Value = Conversions.ToDate(dataRow["Date"]);
			txtDescription.Text = Conversions.ToString(dataRow["Error_Description"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnResolveError_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFileName.Text, string.Empty, TextCompare: false) != 0)
			{
				object obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblsaperrorlog set Error_status = null where FileName = '" + txtFileName.Text, "' and Direction = '"), txtFileName.Tag), "' and error_status = 'Error'");
				new DAL.DALReports().ExecuteQuery(Conversions.ToString(obj));
				txtFileName.Text = string.Empty;
				txtFileName.Tag = null;
				txtDescription.Text = string.Empty;
				dtpError.Value = DateAndTime.Now;
				ModUtlGlobalFunctions.ShowInformationMessage("Error status has been changed.");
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

	public void InsertProducts(DataTable dtProduct, SqlTransaction trans)
	{
		try
		{
			foreach (DataRow row in dtProduct.Rows)
			{
				List<Model.Size> list = new List<Model.Size>();
				List<Combinations> list2 = new List<Combinations>();
				if (row["lineitemcode"].ToString().Length > 2)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Line item code length should be 2 characters for Product [", row["ProductCode"]), "].")));
				}
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Product_Code from tbldefproducts where PRoduct_Code = '", row["ProductCode"]), "'"));
				string left = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, string.Empty, TextCompare: false) != 0)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[", row["ProductCode"]), "] Product code already exists")));
				}
				LineItem lineItem = new SAPIntegrationDAL().AddLineItems(Conversions.ToString(row["lineitemcode"]), Conversions.ToString(row["LineItemDescription"]), assortmentEnable: false, "Products", trans, Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0, false, true)));
				Product product = new Product();
				product.LineItemID = lineItem.LineItemID;
				product.ItemName = Conversions.ToString(row["itemName"]);
				product.ProductCode = Conversions.ToString(row["productcode"]);
				product.ProductNumber = Conversions.ToString(row["productcode"]);
				product.OtherCode = "";
				product.ProductThumbnail = "";
				product.ProductPic = "";
				product.CategoryID = 0;
				product.SubCategoryID = 0;
				product.ProductGroupID = 0;
				product.AgeGroupsID = 0;
				product.PackagingCodeId = 0;
				product.ProductLifeType = 0;
				product.Gender = 0;
				product.SupplierID = 0;
				product.AcquireType = 0;
				product.PurchaseType = 0;
				product.ManufactureType = 0;
				product.PurConUnit = 0;
				product.SaleTaxCodeID = 0;
				product.VAT = 0.0;
				product.NumberOfPieces = 0.0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), "2", TextCompare: false) == 0)
					{
						product.BasicDesigned = checked((int)Math.Round(Conversion.Val(row["Basic_designed"].ToString().Trim())));
					}
					else
					{
						product.BasicDesigned = 1;
					}
				}
				else
				{
					product.BasicDesigned = 1;
				}
				product.PurConFactor = 0.0;
				product.SaleTax = 0.0;
				product.TaxAtRetailPrice = true;
				product.VATType = Conversions.ToString(1);
				product.AverageCost = Conversions.ToDouble(row["CostPrice"]);
				product.Price = Conversions.ToDouble(row["RetailPrice"]);
				product.CostType = 1;
				product.OpeningDate = DateTime.Now;
				product.Status = 1;
				product.CreationDate = DateTime.Now;
				product.TechnicalDetails = "";
				product.IsDefault = 0;
				product.IsUserDefine = false;
				product.BarcodePrint = false;
				product.DeleteSizeIDs = string.Empty;
				product.DeleteSizeIDs = string.Empty;
				product.FloatingPrice = false;
				product.CurrencyID = 0;
				product.InternalComments = "SAP";
				product.ActivityLog.ShopID = -1;
				product.ActivityLog.ScreenTitle = "SAP Integration";
				product.ActivityLog.LogGroup = "Configuration";
				product.ActivityLog.Source = "SAP Integration";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					Userid = ModUtlVariables.gObjUserInfo.UserID;
				}
				else
				{
					product.AutoInsert = true;
				}
				product.ActivityLog.UserID = Userid;
				product.EnteredBy = Userid;
				product.EnteredDate = CBOCollectionDAL.GetServerDateTime();
				product.EditedBy = Userid;
				product.EditedDate = CBOCollectionDAL.GetServerDateTime();
				product.AllowBelowCost = false;
				product.AllowPriceChange = false;
				string strSql = " select size_id,field_name,field_Code,sort_order,Comments,readonly from tblDefsizes Where line_item_id=" + Conversions.ToString(product.LineItemID) + "";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
				foreach (DataRow row2 in dataTable.Rows)
				{
					Model.Size size = new Model.Size();
					size.SizeID = Conversions.ToInteger(row2["size_id"]);
					size.SizeCode = Conversions.ToString(row2["field_Code"]);
					size.SizeName = Conversions.ToString(row2["field_name"]);
					size.IsReadOnly = true;
					size.Comments = Conversions.ToString(row2["Comments"]);
					size.SortOrder = Conversions.ToInteger(row2["sort_order"]);
					list.Add(size);
				}
				string strSql2 = " select combinition_id,field_name,field_Code,sort_order,Comments,readonly from tblDefCombinitions Where line_item_id=" + Conversions.ToString(product.LineItemID) + "";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, trans);
				foreach (DataRow row3 in dataTable2.Rows)
				{
					Combinations combinations = new Combinations();
					combinations.CombinationID = Conversions.ToInteger(row3["combinition_id"]);
					combinations.CombinationCode = Conversions.ToString(row3["field_Code"]);
					combinations.CombinationName = Conversions.ToString(row3["field_name"]);
					combinations.IsReadOnly = true;
					combinations.Comments = Conversions.ToString(row3["Comments"]);
					combinations.SortOrder = Conversions.ToInteger(row3["sort_order"]);
					list2.Add(combinations);
				}
				if ((dataTable.Rows.Count == 0 && dataTable2.Rows.Count == 0) ? true : false)
				{
					string empty = string.Empty;
					empty = "INSERT INTO tblDefCombinitions(line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(product.LineItemID) + ", 'Default', '999', '999', '', 'READONLY') Select Ident_Current('tblDefCombinitions')";
					int combinationID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
					empty = "INSERT INTO tblDefSizes(line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(product.LineItemID) + ", 'Default', '999', '999', '', 'READONLY') Select Ident_Current('tblDefSizes')";
					int sizeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
					Model.Size size = new Model.Size();
					size.SizeID = sizeID;
					size.SizeCode = "999";
					size.SizeName = "Default";
					size.IsReadOnly = Conversions.ToBoolean("READONLY");
					size.Comments = "";
					size.SortOrder = Conversions.ToInteger("999");
					list.Add(size);
					Combinations combinations = new Combinations();
					combinations.CombinationID = combinationID;
					combinations.CombinationCode = "999";
					combinations.CombinationName = "Default";
					combinations.IsReadOnly = Conversions.ToBoolean("READONLY");
					combinations.Comments = "";
					combinations.SortOrder = Conversions.ToInteger("999");
					list2.Add(combinations);
				}
				product.Sizes = list;
				product.Combinations = list2;
				if (new ProductDAL().Add(product, trans))
				{
					new SAPIntegrationDAL().UpdateSyncTime("Products", trans, UseCurrentDate: true, DateTime.MinValue);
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

	public void InsertGRN(DataTable dtGrn, SqlTransaction trans, int Shopid = 0)
	{
		try
		{
			string empty = string.Empty;
			SupplierInvoice supplierInvoice = new SupplierInvoice();
			SupplierInvoice supplierInvoice2 = supplierInvoice;
			supplierInvoice2.shop_id = Shopid;
			supplierInvoice2.invoice_amount = Conversions.ToDouble(dtGrn.Compute("SUM(NetRate)", "1=1"));
			supplierInvoice2.total_amount = supplierInvoice2.invoice_amount;
			int num = 0;
			num = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier", BackEnd: true)) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier")));
			supplierInvoice2.supplier_id = num;
			supplierInvoice2.transaction_time = Conversions.ToDate(dtGrn.Rows[0]["Date"]);
			supplierInvoice2.invoice_id = 0;
			supplierInvoice2.invoice_no = Conversions.ToString(dtGrn.Rows[0]["ReferenceNumber"]);
			supplierInvoice2.batch_no = supplierInvoice2.invoice_id;
			supplierInvoice2.invoice_date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dtGrn.Rows[0]["Date"]), "yyyy-MM-dd hh:mm:ss tt"));
			supplierInvoice2.prev_invoice_date = supplierInvoice2.invoice_date;
			supplierInvoice2.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Cash.ToString();
			supplierInvoice2.due_date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dtGrn.Rows[0]["Date"]), "yyyy-MM-dd hh:mm:ss tt"));
			supplierInvoice2.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
			supplierInvoice2.bill_date = supplierInvoice2.due_date;
			supplierInvoice2.bill_no = "";
			supplierInvoice2.adjustment_amount = 0.0;
			supplierInvoice2.GRNHoldingName = "";
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				supplierInvoice2.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			supplierInvoice2.po_id = 0;
			supplierInvoice2.sales_tax = 0.0;
			try
			{
				supplierInvoice2.GRN_Comment = Conversions.ToString(NewLateBinding.LateGet(dtGrn.Rows[0]["Comments"], null, "Replace", new object[2] { "'", "''" }, null, null, null));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				supplierInvoice2.GRN_Comment = "";
				ProjectData.ClearProjectError();
			}
			supplierInvoice2.LoadingExp = 0.0;
			supplierInvoice2.FreightExp = 0.0;
			supplierInvoice2.OtherExp = 0.0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				supplierInvoice2.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
			}
			else
			{
				string commandText = "Select POS_code from tblcomputerlist where computer_name='" + Environment.MachineName + "'";
				supplierInvoice2.pos_code = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				supplierInvoice2.AutoInsert = true;
			}
			supplierInvoice2.UserType = "";
			if (CommonDAL.DuplicateInvNo(supplierInvoice2.invoice_id, supplierInvoice2.invoice_no, supplierInvoice2.supplier_id, trans))
			{
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Invoice No. can not be duplicated against supplier. GRN Invoice #: ", dtGrn.Rows[0]["ReferenceNumber"]), "")));
			}
			foreach (DataRow row in dtGrn.Rows)
			{
				if (row["ProductCode"].ToString().Contains("-"))
				{
					string[] array = row["ProductCode"].ToString().Split('-');
					string text = array[0];
					string text2 = array[1];
					string text3 = array[2];
					empty = " Select tblProductItem.Product_Item_ID,tblProductItem.product_id,product_price from tblProductItem inner join   tblDefProducts on tblProductItem.Product_ID= tblDefProducts.product_id inner join tbldefproductprice on   tbldefproductprice.product_item_id = tblproductitem.product_item_id inner join tblDefCombinitions c on  C.combinition_id = tblProductItem.combinition_id and c.line_item_id = tblDefProducts.line_item_id inner join   tbldefSizes S on S.size_Id= tblProductItem.size_id and s.line_item_id = tblDefProducts.line_item_id   where Product_code ='" + text + "' AND end_date is null and s.field_code = '" + text2 + "' and c.field_code = '" + text3 + "' ";
				}
				else
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select tblProductItem.Product_Item_ID,tblProductItem.product_id,product_price from tblProductItem inner join tblDefProducts on tblProductItem.Product_ID= tblDefProducts.product_id inner join tbldefproductprice on tbldefproductprice.product_item_id = tblproductitem.product_item_id where Product_code ='", row["ProductCode"]), "' AND end_date is null"));
				}
				DataTable dataTable = new DAL.DALReports().GetDataTable(empty, trans);
				if (dataTable.Rows.Count == 0)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product [", row["ProductCode"]), "] is not defined against GRN Invoice #: "), dtGrn.Rows[0]["ReferenceNumber"]), "")));
				}
				DataRow[] array2 = dtGrn.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode='", row["ProductCode"]), "'")));
				if (array2.Length > 1)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Cannot insert product [", row["ProductCode"]), "] multiple times in one GRN. GRN Invoice #: "), dtGrn.Rows[0]["ReferenceNumber"]), "")));
				}
				supplierInvoice2.ProInv = new ProductionInventory();
				supplierInvoice2.ProInv.transaction_date = supplierInvoice.invoice_date;
				supplierInvoice2.ProInv.shop_id = Shopid;
				supplierInvoice2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0]));
				supplierInvoice2.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])), global::Utility.Utility.gintQtyRound);
				supplierInvoice2.ProInv.quantity_perunit = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])), global::Utility.Utility.gintQtyRound);
				supplierInvoice2.ProInv.comments = "";
				supplierInvoice2.ProInv.Batch_No = supplierInvoice2.batch_no;
				supplierInvoice2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice2.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Rate"])), 6);
				supplierInvoice2.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Rate"])), 6);
				supplierInvoice2.ProInv.Product_Discount_amount = Convert.ToDouble(Math.Round(0m, 6));
				supplierInvoice2.ProInv.Sale_Tax_Amount = Convert.ToDouble(Math.Round(0m, 6));
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					supplierInvoice2.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				supplierInvoice2.ProInv.product_ref_no = "";
				supplierInvoice2.ProInv.Product_distcount = Convert.ToDouble(Math.Round(0m, 6));
				supplierInvoice2.ProInv.Product_Sampling = 0.0;
				supplierInvoice2.ProInv.Product_scheme = 0.0;
				supplierInvoice2.ProInv.product_batch_no = "";
				supplierInvoice2.ProInv.Purchase_qty = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])), global::Utility.Utility.gintQtyRound);
				supplierInvoice2.ProInv.Purchase_Unit = "Pcs";
				supplierInvoice2.ProInv.Purchase_factor = 1.0;
				supplierInvoice2.ProInv.Sale_Tax = Convert.ToDouble(Math.Round(0m, 6));
				supplierInvoice2.ProInv.Tax_At_Retail_Price = 0.0;
				ProductionInventory proInv = supplierInvoice2.ProInv;
				Type typeFromHandle = typeof(Math);
				object[] array3 = new object[2];
				object[] array4 = array3;
				DataRow dataRow2 = dataTable.Rows[0];
				DataRow dataRow3 = dataRow2;
				int columnIndex = 2;
				array4[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnIndex]);
				array3[1] = 6;
				object[] array5 = array3;
				object[] arguments = array5;
				bool[] array6 = new bool[2] { true, false };
				object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array6);
				if (array6[0])
				{
					dataRow2[columnIndex] = RuntimeHelpers.GetObjectValue(array5[0]);
				}
				proInv.price = Conversions.ToDouble(value);
				ProductionInventory proInv2 = supplierInvoice2.ProInv;
				Type typeFromHandle2 = typeof(Math);
				array5 = new object[2];
				object[] array7 = array5;
				dataRow2 = row;
				DataRow dataRow4 = dataRow2;
				string columnName = "NetRate";
				array7[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
				array5[1] = 6;
				array3 = array5;
				object[] arguments2 = array3;
				array6 = new bool[2] { true, false };
				object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array6);
				if (array6[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				proInv2.N_Rate = Conversions.ToDouble(value2);
				supplierInvoice2.ProInv.pro_Weight = 0;
				supplierInvoice2.ProInv.RowState = "New";
				supplierInvoice2.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(Conversions.ToInteger(dataTable.Rows[0][1]), trans));
				ProductionInventory proInv3 = supplierInvoice2.ProInv;
				Type typeFromHandle3 = typeof(Math);
				array5 = new object[2];
				object[] array8 = array5;
				dataRow2 = row;
				DataRow dataRow5 = dataRow2;
				columnName = "NetRate";
				array8[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
				array5[1] = 6;
				array3 = array5;
				object[] arguments3 = array3;
				array6 = new bool[2] { true, false };
				object value3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array6);
				if (array6[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				proInv3.Total_Amount = Conversions.ToDouble(value3);
				supplierInvoice2.GRNHoldingName = "";
				supplierInvoice2.lstProInventory.Add(supplierInvoice2.ProInv);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				supplierInvoice2.User = ModUtlVariables.gObjUserInfo;
			}
			supplierInvoice2.ActivityLog.ShopID = Shopid;
			supplierInvoice2.ActivityLog.ScreenTitle = "SAP Integration";
			supplierInvoice2.ActivityLog.LogGroup = "Purchase";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				Userid = ModUtlVariables.gObjUserInfo.UserID;
			}
			supplierInvoice2.ActivityLog.UserID = Userid;
			supplierInvoice2.ActivityLog.Source = "GRN";
			supplierInvoice2 = null;
			if (new GRNDAL(supplierInvoice.AutoInsert).Add(supplierInvoice, trans) && RdbConfigFile.Checked)
			{
				new SAPIntegrationDAL().UpdateSyncTime("GR", trans, UseCurrentDate: true, DateTime.MinValue);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void InsertGRR(DataTable dtGrr, SqlTransaction trans, int Shopid = 0)
	{
		try
		{
			string empty = string.Empty;
			SuppPurchaseReturn suppPurchaseReturn = new SuppPurchaseReturn();
			SuppPurchaseReturn suppPurchaseReturn2 = suppPurchaseReturn;
			suppPurchaseReturn2.shop_id = Shopid;
			suppPurchaseReturn2.return_id = 0;
			suppPurchaseReturn2.invoice_id = Conversions.ToString(0);
			suppPurchaseReturn2.return_batchno = checked((int)Math.Round(CommonDAL.GetNextBatchNo(Shopid, global::Utility.Utility.EnumTransactionType.Return, trans)));
			suppPurchaseReturn2.return_no = Conversions.ToString(dtGrr.Rows[0]["ReferenceNumber"]);
			suppPurchaseReturn2.return_date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dtGrr.Rows[0]["Date"]), "yyyy-MM-dd hh:mm:ss tt"));
			suppPurchaseReturn2.prev_return_date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dtGrr.Rows[0]["Date"]), "yyyy-MM-dd hh:mm:ss tt"));
			suppPurchaseReturn2.return_amount = Conversions.ToDouble(dtGrr.Compute("SUM(NetRate)", "1=1"));
			suppPurchaseReturn2.return_amount *= -1.0;
			int num = 0;
			bool flag = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier"));
				flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR"));
			}
			else
			{
				num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SAPDefaultSupplier", BackEnd: true));
				flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR", BackEnd: true));
			}
			suppPurchaseReturn2.supplier_id = num;
			suppPurchaseReturn2.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
			try
			{
				suppPurchaseReturn2.comments = Conversions.ToString(NewLateBinding.LateGet(dtGrr.Rows[0]["Comments"], null, "Replace", new object[2] { "'", "''" }, null, null, null));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				suppPurchaseReturn2.comments = "";
				ProjectData.ClearProjectError();
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				suppPurchaseReturn2.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			string commandText = "SELECT return_id from tblSuppPurchaseReturn Where (return_id <> '" + Conversions.ToString(suppPurchaseReturn2.return_id) + "') And (return_no=N'" + suppPurchaseReturn2.return_no + "') And (Supplier_id=" + Conversions.ToString(suppPurchaseReturn2.supplier_id) + ")";
			long num2 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			if (num2 > 0)
			{
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Return No. can not be duplicated against supplier. Purchase Return Invoice #: ", dtGrr.Rows[0]["ReferenceNumber"]), " ")));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0)
			{
				suppPurchaseReturn2.AutoInsert = true;
			}
			else
			{
				Userid = ModUtlVariables.gObjUserInfo.UserID;
			}
			suppPurchaseReturn2.ActivityLog.ShopID = Shopid;
			suppPurchaseReturn2.ActivityLog.ScreenTitle = "SAP Integration";
			suppPurchaseReturn2.ActivityLog.LogGroup = "Purchase";
			suppPurchaseReturn2.ActivityLog.UserID = Userid;
			suppPurchaseReturn2.ActivityLog.Source = "Purchase Return";
			DateTime? expiry_date = default(DateTime?);
			foreach (DataRow row in dtGrr.Rows)
			{
				if (row["ProductCode"].ToString().Contains("-"))
				{
					string[] array = row["ProductCode"].ToString().Split('-');
					string text = array[0];
					string text2 = array[1];
					string text3 = array[2];
					empty = " Select tblProductItem.Product_Item_ID,tblProductItem.product_id,product_price from tblProductItem inner join   tblDefProducts on tblProductItem.Product_ID= tblDefProducts.product_id inner join tbldefproductprice on   tbldefproductprice.product_item_id = tblproductitem.product_item_id inner join tblDefCombinitions c on  C.combinition_id = tblProductItem.combinition_id and c.line_item_id = tblDefProducts.line_item_id inner join   tbldefSizes S on S.size_Id= tblProductItem.size_id and s.line_item_id = tblDefProducts.line_item_id   where Product_code ='" + text + "' AND end_date is null and s.field_code = '" + text2 + "' and c.field_code = '" + text3 + "' ";
				}
				else
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select tblProductItem.Product_Item_ID,tblProductItem.product_id,product_price from tblProductItem inner join tblDefProducts on tblProductItem.Product_ID= tblDefProducts.product_id inner join tbldefproductprice on tbldefproductprice.product_item_id = tblproductitem.product_item_id where Product_code ='", row["ProductCode"]), "' AND end_date is null"));
				}
				DataTable dataTable = new DAL.DALReports().GetDataTable(empty, trans);
				if (dataTable.Rows.Count == 0)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product [", row["ProductCode"]), "] is not defined against Purchase Return Invoice #: "), dtGrr.Rows[0]["ReferenceNumber"]), "")));
				}
				DataRow[] array2 = dtGrr.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode='", row["ProductCode"]), "'")));
				if (array2.Length > 1)
				{
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Cannot insert product [", row["ProductCode"]), "] multiple times in one GRR. Purchase Return Invoice #: "), dtGrr.Rows[0]["ReferenceNumber"]), "")));
				}
				if (flag)
				{
					double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(Shopid, Conversions.ToLong(dataTable.Rows[0]["Product_Item_ID"]), trans);
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(currentSKUStock, row["Quantity"], TextCompare: false))
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Purchase return of Product [", row["ProductCode"]), "] is not allowed because its stock is negative. Purchase Return Invoice #: "), dtGrr.Rows[0]["ReferenceNumber"]), "")));
					}
				}
				suppPurchaseReturn2.ProInv = new ProductionInventory();
				suppPurchaseReturn2.ProInv.transaction_date = suppPurchaseReturn.return_date;
				suppPurchaseReturn2.ProInv.shop_id = Shopid;
				suppPurchaseReturn2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Product_Item_ID"]));
				suppPurchaseReturn2.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) * 1.0, global::Utility.Utility.gintQtyRound) * -1.0;
				suppPurchaseReturn2.ProInv.comments = "";
				suppPurchaseReturn2.ProInv.Batch_No = suppPurchaseReturn2.return_batchno;
				suppPurchaseReturn2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
				suppPurchaseReturn2.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Rate"])), 6);
				suppPurchaseReturn2.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Rate"])), 6);
				suppPurchaseReturn2.ProInv.Product_distcount = 0.0;
				suppPurchaseReturn2.ProInv.Product_Discount_amount = Convert.ToDouble(Math.Round(0m, 6));
				suppPurchaseReturn2.ProInv.Sale_Tax = Convert.ToDouble(Math.Round(0m, 6));
				suppPurchaseReturn2.ProInv.Sale_Tax_Amount = Convert.ToDouble(Math.Round(0m, 6));
				suppPurchaseReturn2.ProInv.product_ref_no = "";
				suppPurchaseReturn2.ProInv.expiry_date = expiry_date;
				suppPurchaseReturn2.ProInv.Purchase_factor = 1.0;
				suppPurchaseReturn2.ProInv.Purchase_qty = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"]));
				suppPurchaseReturn2.ProInv.Purchase_Unit = Conversions.ToString(1);
				suppPurchaseReturn2.ProInv.Tax_At_Retail_Price = 0.0;
				ProductionInventory proInv = suppPurchaseReturn2.ProInv;
				Type typeFromHandle = typeof(Math);
				object[] array3 = new object[2];
				object[] array4 = array3;
				DataRow dataRow2 = dataTable.Rows[0];
				DataRow dataRow3 = dataRow2;
				string columnName = "product_price";
				array4[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
				array3[1] = global::Utility.Utility.gintAmountRound;
				object[] array5 = array3;
				object[] arguments = array5;
				bool[] array6 = new bool[2] { true, true };
				object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array6);
				if (array6[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array5[0]);
				}
				if (array6[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
				}
				proInv.price = Conversions.ToDouble(value);
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					suppPurchaseReturn2.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				suppPurchaseReturn2.ProInv.pro_Weight = 0;
				ProductionInventory proInv2 = suppPurchaseReturn2.ProInv;
				Type typeFromHandle2 = typeof(Math);
				array5 = new object[2];
				object[] array7 = array5;
				dataRow2 = row;
				DataRow dataRow4 = dataRow2;
				columnName = "NetRate";
				array7[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
				array5[1] = 6;
				array3 = array5;
				object[] arguments2 = array3;
				array6 = new bool[2] { true, false };
				object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array6);
				if (array6[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				proInv2.Total_Amount = Conversions.ToDouble(value2);
				suppPurchaseReturn2.ProInv.RowState = "New";
				suppPurchaseReturn2.lstProInventory.Add(suppPurchaseReturn2.ProInv);
			}
			suppPurchaseReturn2 = null;
			if (new PurchaseReturnDAL(suppPurchaseReturn.AutoInsert).Add(suppPurchaseReturn, trans) && RdbConfigFile.Checked)
			{
				new SAPIntegrationDAL().UpdateSyncTime("RV", trans, UseCurrentDate: true, DateTime.MinValue);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void ImportFromFiles()
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					empty = MaintainImportExportSession(CreateSession: true, CalledFrom);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "Busy", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Import/Export process is already In Process.");
						return;
					}
				}
				string empty2 = string.Empty;
				empty2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) != 0) ? global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath", BackEnd: true) : global::Utility.Utility.GetSystemConfigurationValue("SAPFilePath"));
				string commandText = "Select Top 1 user_id from TblSecurityUser where (Shop_id is null OR Shop_id=0) AND end_date is null";
				Userid = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				empty2 += "\\SAP to Candela";
				DirectoryInfo directoryInfo = new DirectoryInfo(empty2 + "\\MM");
				FileInfo[] files = default(FileInfo[]);
				if (directoryInfo.Exists)
				{
					files = directoryInfo.GetFiles("*.Dat");
					Array.Sort(files, new clsCompareFileInfo());
					num = files.Length;
				}
				DirectoryInfo directoryInfo2 = new DirectoryInfo(empty2 + "\\GR");
				FileInfo[] files2 = default(FileInfo[]);
				if (directoryInfo2.Exists)
				{
					files2 = directoryInfo2.GetFiles("*.Dat");
					Array.Sort(files2, new clsCompareFileInfo());
					num2 = files2.Length;
				}
				DirectoryInfo directoryInfo3 = new DirectoryInfo(empty2 + "\\RV");
				FileInfo[] files3 = default(FileInfo[]);
				if (directoryInfo3.Exists)
				{
					files3 = directoryInfo3.GetFiles("*.Dat");
					Array.Sort(files3, new clsCompareFileInfo());
					num3 = files3.Length;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					ProgressBar.Minimum = 0;
					ProgressBar.Maximum = num + num2 + num3;
					ProgressBar.Value = 0;
				}
				try
				{
					if (files != null)
					{
						FileInfo[] array = files;
						foreach (FileInfo fileInfo in array)
						{
							if (sqlTransaction == null)
							{
								sqlTransaction = sqlConnection.BeginTransaction();
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
							{
								ProgressBar.Value += 1;
							}
							text = fileInfo.Name;
							fileType = "Products";
							action = "Read";
							status = "Error";
							direction = "In";
							string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'In'";
							DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
							if (dataRow != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"]), " )")));
									Cursor = Cursors.Default;
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"]), " )")));
							}
							strSql = "select Name from tblFile where Name= '" + fileInfo.Name + "' and FileType = 'Products' ";
							string empty3 = string.Empty;
							empty3 = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty3, string.Empty, TextCompare: false) != 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									ModUtlGlobalFunctions.ShowErrorMessage("File is already executed.");
									Cursor = Cursors.Default;
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception("File is already executed.");
							}
							int num4 = SAPDal.InsertFileReference(sqlTransaction, fileInfo.Name, "Products", "In");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
							{
								Cursor = Cursors.WaitCursor;
							}
							DataTable dataTable = ReadProductTextFile(empty2 + "\\MM\\" + fileInfo.Name);
							dataTable.Columns.Add("ImportDate", typeof(DateTime));
							dataTable.Columns.Add("FileName", typeof(string));
							dataTable.Columns.Add("FileID", typeof(int));
							dataTable.Columns["ImportDate"].Expression = "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
							dataTable.Columns["FileName"].Expression = "'" + fileInfo.Name + "'";
							dataTable.Columns["FileID"].Expression = "'" + Conversions.ToString(num4) + "'";
							using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
							{
								sqlBulkCopy.DestinationTableName = "dbo.tblSAPProducts";
								sqlBulkCopy.ColumnMappings.Add("LineItemCode", "LineItemCode");
								sqlBulkCopy.ColumnMappings.Add("LineItemDescription", "LineItemDescription");
								sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
								sqlBulkCopy.ColumnMappings.Add("ItemName", "ItemName");
								sqlBulkCopy.ColumnMappings.Add("CostPrice", "CostPrice");
								sqlBulkCopy.ColumnMappings.Add("RetailPrice", "RetailPrice");
								sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
								sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
								sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
								sqlBulkCopy.WriteToServer(dataTable);
							}
							string strSql2 = " select * from tblSAPProducts Where FileName='" + fileInfo.Name + "'";
							DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, sqlTransaction);
							if (dataTable2 != null && dataTable2.Rows.Count > 0)
							{
								InsertProducts(dataTable2, sqlTransaction);
							}
							if (!Directory.Exists(empty2 + "\\MM\\Processed"))
							{
								Directory.CreateDirectory(empty2 + "\\MM\\Processed");
							}
							File.Move(empty2 + "\\MM\\" + fileInfo.Name, Path.Combine(empty2 + "\\MM\\Processed") + "\\" + fileInfo.Name);
							sqlTransaction.Commit();
							sqlTransaction = null;
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					sqlTransaction.Rollback();
					SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						MaintainImportExportSession(CreateSession: false, CalledFrom);
					}
					throw new Exception("Error while importing products of file '" + text + "'. See Details " + ex2.Message);
				}
				try
				{
					if (sqlTransaction == null)
					{
						sqlTransaction = sqlConnection.BeginTransaction();
					}
					if (files2 != null)
					{
						FileInfo[] array2 = files2;
						foreach (FileInfo fileInfo2 in array2)
						{
							if (sqlTransaction == null)
							{
								sqlTransaction = sqlConnection.BeginTransaction();
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
							{
								ProgressBar.Value += 1;
							}
							text = fileInfo2.Name;
							fileType = "GR";
							action = "Read";
							status = "Error";
							direction = "In";
							string strSql3 = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'In'";
							DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(strSql3, sqlTransaction);
							if (dataRow2 != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									Cursor = Cursors.Default;
									ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow2["FileName"]), ") ; (File Type : "), dataRow2["FileType"]), ") ; (Error Detail : "), dataRow2["Error_Description"].ToString().Trim()), " )")));
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow2["FileName"]), ") ; (File Type : "), dataRow2["FileType"]), ") ; (Error Detail : "), dataRow2["Error_Description"].ToString().Trim()), " )")));
							}
							strSql3 = "select Name from tblFile where Name= '" + fileInfo2.Name + "' and FileType = 'GR' ";
							string empty4 = string.Empty;
							empty4 = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql3, null)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty4, string.Empty, TextCompare: false) != 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									ModUtlGlobalFunctions.ShowErrorMessage("File [" + empty4 + "] is already executed.");
									Cursor = Cursors.Default;
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception("File [" + empty4 + "] is already executed.");
							}
							int num5 = SAPDal.InsertFileReference(sqlTransaction, fileInfo2.Name, "GR", "In");
							Cursor = Cursors.WaitCursor;
							DataTable dataTable3 = ReadGRNTextFile(empty2 + "\\GR\\" + fileInfo2.Name);
							dataTable3.Columns.Add("FileName", typeof(string));
							dataTable3.Columns.Add("FileID", typeof(int));
							dataTable3.Columns.Add("DocType", typeof(string));
							dataTable3.Columns["FileName"].Expression = "'" + fileInfo2.Name + "'";
							dataTable3.Columns["FileID"].Expression = "'" + Conversions.ToString(num5) + "'";
							dataTable3.Columns["DocType"].Expression = "'GR'";
							if (dataTable3.Rows[0]["ReferenceNumber"].ToString().Trim().Length > 25)
							{
								throw new Exception("Invoice No. length should be less than or equal to 25 characters.");
							}
							using (SqlBulkCopy sqlBulkCopy2 = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
							{
								sqlBulkCopy2.DestinationTableName = "dbo.tblSAPGRN";
								sqlBulkCopy2.ColumnMappings.Add("ReferenceNumber", "ReferenceNumber");
								sqlBulkCopy2.ColumnMappings.Add("ProductCode", "ProductCode");
								sqlBulkCopy2.ColumnMappings.Add("Quantity", "Quantity");
								sqlBulkCopy2.ColumnMappings.Add("Rate", "Rate");
								sqlBulkCopy2.ColumnMappings.Add("DateTime", "Date");
								sqlBulkCopy2.ColumnMappings.Add("FileName", "FileName");
								sqlBulkCopy2.ColumnMappings.Add("FileID", "FileID");
								sqlBulkCopy2.ColumnMappings.Add("DocType", "DocType");
								sqlBulkCopy2.ColumnMappings.Add("Location", "Shop_code");
								sqlBulkCopy2.WriteToServer(dataTable3);
							}
							string strSql4 = " select * from tblSAPGRN Where FileName='" + fileInfo2.Name + "' AND DocType='GR'";
							DataTable dataTable4 = new DAL.DALReports().GetDataTable(strSql4, sqlTransaction);
							dataTable4.Columns.Add("NetRate", typeof(double));
							dataTable4.Columns["NetRate"].Expression = "Quantity * Rate";
							strSql4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select shop_id from tblDefShops where shop_code='", dataTable4.Rows[0]["Shop_code"]), "'"));
							if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql4, null))) == 0)
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop ", dataTable4.Rows[0]["shop_code"]), " is not defined.")));
							}
							strSql4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select shop_id from tblDefShops where shop_code='", dataTable4.Rows[0]["Shop_code"]), "' and IsReplecatedShop=0 "));
							int num6 = 0;
							num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql4, null)));
							if (num6 == 0)
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop ", dataTable4.Rows[0]["shop_code"]), " is not a non replicated shop.")));
							}
							InsertGRN(dataTable4, sqlTransaction, num6);
							if (!Directory.Exists(empty2 + "\\GR\\Processed"))
							{
								Directory.CreateDirectory(empty2 + "\\GR\\Processed");
							}
							File.Move(empty2 + "\\GR\\" + fileInfo2.Name, Path.Combine(empty2 + "\\GR\\Processed") + "\\" + fileInfo2.Name);
							sqlTransaction.Commit();
							sqlTransaction = null;
						}
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					sqlTransaction.Rollback();
					SAPDal.InsertFileReadError(text, fileType, action, status, ex4.Message, direction);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						MaintainImportExportSession(CreateSession: false, CalledFrom);
					}
					throw new Exception("Error while importing GRN of file '" + text + "'. See Details " + ex4.Message);
				}
				try
				{
					if (sqlTransaction == null)
					{
						sqlTransaction = sqlConnection.BeginTransaction();
					}
					if (files3 != null)
					{
						FileInfo[] array3 = files3;
						foreach (FileInfo fileInfo3 in array3)
						{
							if (sqlTransaction == null)
							{
								sqlTransaction = sqlConnection.BeginTransaction();
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
							{
								ProgressBar.Value += 1;
							}
							text = fileInfo3.Name;
							fileType = "RV";
							action = "Read";
							status = "Error";
							direction = "In";
							string strSql5 = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'In'";
							DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(strSql5, sqlTransaction);
							if (dataRow3 != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow3["FileName"]), ") ; (File Type : "), dataRow3["FileType"]), ") ; (Error Detail : "), dataRow3["Error_Description"].ToString().Trim()), " )")));
									Cursor = Cursors.Default;
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow3["FileName"]), ") ; (File Type : "), dataRow3["FileType"]), ") ; (Error Detail : "), dataRow3["Error_Description"].ToString().Trim()), ")")));
							}
							strSql5 = "select Name from tblFile where Name= '" + fileInfo3.Name + "' and FileType = 'RV' ";
							string empty5 = string.Empty;
							empty5 = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql5, null)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty5, string.Empty, TextCompare: false) != 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
								{
									sqlTransaction.Rollback();
									ModUtlGlobalFunctions.ShowErrorMessage("File [" + empty5 + "] is already executed.");
									Cursor = Cursors.Default;
									MaintainImportExportSession(CreateSession: false, CalledFrom);
									return;
								}
								throw new Exception("File [" + empty5 + "] is already executed.");
							}
							int num7 = SAPDal.InsertFileReference(sqlTransaction, fileInfo3.Name, "RV", "In");
							Cursor = Cursors.WaitCursor;
							DataTable dataTable5 = ReadGRNTextFile(empty2 + "\\RV\\" + fileInfo3.Name);
							dataTable5.Columns.Add("FileName", typeof(string));
							dataTable5.Columns.Add("FileID", typeof(int));
							dataTable5.Columns.Add("DocType", typeof(string));
							dataTable5.Columns["FileName"].Expression = "'" + fileInfo3.Name + "'";
							dataTable5.Columns["FileID"].Expression = "'" + Conversions.ToString(num7) + "'";
							dataTable5.Columns["DocType"].Expression = "'RV'";
							if (dataTable5.Rows[0]["ReferenceNumber"].ToString().Trim().Length > 10)
							{
								throw new Exception("Return No. length should be less than or equal to 10 characters.");
							}
							using (SqlBulkCopy sqlBulkCopy3 = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
							{
								sqlBulkCopy3.DestinationTableName = "dbo.tblSAPGRN";
								sqlBulkCopy3.ColumnMappings.Add("ReferenceNumber", "ReferenceNumber");
								sqlBulkCopy3.ColumnMappings.Add("ProductCode", "ProductCode");
								sqlBulkCopy3.ColumnMappings.Add("Quantity", "Quantity");
								sqlBulkCopy3.ColumnMappings.Add("Rate", "Rate");
								sqlBulkCopy3.ColumnMappings.Add("DateTime", "Date");
								sqlBulkCopy3.ColumnMappings.Add("FileName", "FileName");
								sqlBulkCopy3.ColumnMappings.Add("FileID", "FileID");
								sqlBulkCopy3.ColumnMappings.Add("DocType", "DocType");
								sqlBulkCopy3.ColumnMappings.Add("Location", "Shop_code");
								sqlBulkCopy3.WriteToServer(dataTable5);
							}
							string strSql6 = " select * from tblSAPGRN Where FileName='" + fileInfo3.Name + "' AND DocType='RV'";
							DataTable dataTable6 = new DAL.DALReports().GetDataTable(strSql6, sqlTransaction);
							dataTable6.Columns.Add("NetRate", typeof(double));
							dataTable6.Columns["NetRate"].Expression = "Quantity * Rate";
							strSql6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select shop_id from tblDefShops where shop_code='", dataTable6.Rows[0]["Shop_code"]), "'"));
							if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql6, null))) == 0)
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop ", dataTable6.Rows[0]["shop_code"]), " is not defined.")));
							}
							strSql6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select shop_id from tblDefShops where shop_code='", dataTable6.Rows[0]["Shop_code"]), "' and IsReplecatedShop=0 "));
							int num8 = 0;
							num8 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql6, null)));
							if (num8 == 0)
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop ", dataTable6.Rows[0]["shop_code"]), " is not a non replicated shop.")));
							}
							InsertGRR(dataTable6, sqlTransaction, num8);
							if (!Directory.Exists(empty2 + "\\RV\\Processed"))
							{
								Directory.CreateDirectory(empty2 + "\\RV\\Processed");
							}
							File.Move(empty2 + "\\RV\\" + fileInfo3.Name, Path.Combine(empty2 + "\\RV\\Processed") + "\\" + fileInfo3.Name);
							sqlTransaction.Commit();
							sqlTransaction = null;
						}
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					sqlTransaction.Rollback();
					SAPDal.InsertFileReadError(text, fileType, action, status, ex6.Message, direction);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						MaintainImportExportSession(CreateSession: false, CalledFrom);
					}
					throw new Exception("Error while importing GRR of file '" + text + "'. See Details " + ex6.Message);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					if ((num != 0) | (num2 != 0) | (num3 != 0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Data imported successfully.");
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No files found to import.");
					}
					Cursor = Cursors.Default;
					MaintainImportExportSession(CreateSession: false, CalledFrom);
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public static void BuildEventLog(string LogEventName, string MessageEventString, string ConnectionString)
	{
		SqlConnection sqlConnection = new SqlConnection();
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "INSERT INTO tblSAPEventLog([LogEventName],[LogMessage] ,[LogDate]) VALUES('" + LogEventName.ToString().Trim().Replace("'", "''") + "' , '" + MessageEventString.ToString().Trim().Replace("'", "''") + "', getdate() )";
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			try
			{
				sqlCommand.CommandText = "insert  into tblssb_errorlog ( ErrMsg , TimeStamp , ErrDescription ) values ( 'Error Due To Event log Entry in Table tblSAPEventLog'  , getdate() , '" + ex2.Message.ToString().Trim().Replace("'", "''") + "' )";
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public string MaintainImportExportSession(bool CreateSession, string StartedBy)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string result;
		try
		{
			empty2 = Conversions.ToString(SQLHelper.ExecuteScaler(commandText: (!CreateSession) ? ("EXEC usp_MaintainImportExportSession 'Del','" + StartedBy + "'") : ("EXEC usp_MaintainImportExportSession 'Ins','" + StartedBy + "'"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
			result = empty2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = ex2.Message.ToString();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Issue # 841
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void btnUpdateOracle_Click(object sender, EventArgs e)
	{
		try
		{
			if (cboSupplierOracle.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a supplier.");
				cboSupplierOracle.Focus();
				return;
			}
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			systemConfigurationDAL.UpdateRCMSKey("Host", txtHost.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("PORT", txtPort.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("SERVICE_NAME", txtService.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("UserId", txtUser.Text.Trim());
			systemConfigurationDAL.UpdateRCMSKey("Password", global::Utility.Utility.SymmetricEncryption.Encrypt(txtpas.Text.Trim(), "f"));
			systemConfigurationDAL.UpdateRCMSKey("SAPDefaultSupplier", Conversions.ToString(cboSupplier.SelectedValue));
			systemConfigurationDAL.UpdateRCMSKey("SAPIntegrationConfig", rdbconfigOracle.Name);
			systemConfigurationDAL.UpdateRCMSKey("SAPFilePath", "C:\\");
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTestConnection_Click(object sender, EventArgs e)
	{
		string empty = string.Empty;
		try
		{
			empty = GetOracleConSTR();
			OracleConnection oracleConnection = new OracleConnection(empty);
			oracleConnection.Open();
			if (oracleConnection.State == ConnectionState.Open)
			{
				MessageBox.Show("Connection opened");
			}
			else
			{
				MessageBox.Show("Connection Not opened" + empty);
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

	private string GetOracleConSTR()
	{
		return "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=" + txtHost.Text.ToString() + ")(PORT=" + txtPort.Text.ToString() + ")))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME= " + txtService.Text.ToString() + ")));User Id=" + txtUser.Text.ToString() + " ;Password=" + txtpas.Text.ToString() + "";
	}

	private void rdbGiftCard_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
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
	}

	public bool ValidateBarcode(string SKUCode, SqlTransaction trans, string SizeName = "Default", string ColorName = "Default", int ProductID = 0)
	{
		string empty = string.Empty;
		DataRow dataRow = null;
		checked
		{
			bool result = default(bool);
			try
			{
				if (ProductID == 0)
				{
					empty = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_code = '" + SKUCode + "') AND (tblDefSizes.field_name = '" + SizeName + "' and tbldefcombinitions.field_name = '" + ColorName + "')";
					dataRow = ReturnDataRow(empty, trans);
					if (dataRow != null)
					{
						result = true;
						return result;
					}
					int num = 0;
					num = 1;
					int num2;
					int num3;
					do
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblproductitem where customerSKUCode", Interaction.IIf(num == 1, "", num.ToString())), " = '"), SKUCode), "'  "));
						dataRow = ReturnDataRow(empty, trans);
						if (dataRow != null)
						{
							result = true;
							return result;
						}
						num++;
						num2 = num;
						num3 = 5;
					}
					while (num2 <= num3);
				}
				else
				{
					int num4 = 0;
					empty = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID,tblProductItem.Product_Item_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_id = " + Conversions.ToString(ProductID) + ") AND (tblDefSizes.field_name = '" + SizeName + "' and tbldefcombinitions.field_name = '" + ColorName + "')";
					dataRow = ReturnDataRow(empty, trans);
					if (dataRow != null)
					{
						num4 = Conversions.ToInteger(dataRow["Product_Item_ID"]);
						int num5 = 0;
						num5 = 1;
						int num6;
						int num3;
						do
						{
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblproductitem where customerSKUCode", Interaction.IIf(num5 == 1, "", num5.ToString())), " = '"), SKUCode), "'  and Product_item_id <> "), num4), " "));
							dataRow = ReturnDataRow(empty, trans);
							if (dataRow != null)
							{
								result = true;
								return result;
							}
							num5++;
							num6 = num5;
							num3 = 5;
						}
						while (num6 <= num3);
					}
					else
					{
						int num7 = 0;
						num7 = 1;
						int num8;
						int num3;
						do
						{
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblproductitem where customerSKUCode", Interaction.IIf(num7 == 1, "", num7.ToString())), " = '"), SKUCode), "' "));
							dataRow = ReturnDataRow(empty, trans);
							if (dataRow != null)
							{
								result = true;
								return result;
							}
							num7++;
							num8 = num7;
							num3 = 5;
						}
						while (num8 <= num3);
					}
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
	}

	public bool funIsSpecialcharacter(string strProduct)
	{
		int num = Strings.Len(strProduct);
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string left = Strings.Mid(strProduct, num2, 1);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "!", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "@", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "#", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "$", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "+", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "-", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "%", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "^", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "&", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "(", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ";", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ",", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "`", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "{", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "}", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ")", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "_", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "=", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "[", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "~", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "]", TextCompare: false) == 0))
			{
				return true;
			}
			num2 = checked(num2 + 1);
		}
		bool result = default(bool);
		return result;
	}

	public bool IsValidate(DataTable dt, string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		try
		{
			switch (Condition)
			{
			case null:
			case "":
			{
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
				foreach (DataRow row in dt.Rows)
				{
					mdiProgressBar.PerformStep();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						throw new Exception("Product code field can't be empty");
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ItemName"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						throw new Exception("Product name field can't be empty");
					}
					if (funIsSpecialcharacter(Strings.Trim(row["ProductCode"].ToString().Trim())))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + "[  " + row["ProductCode"].ToString().Trim() + " ]");
					}
					if (Strings.Len(RuntimeHelpers.GetObjectValue(row["ProductCode"])) != num && !flag)
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCodeLength") + " [  " + row["ProductCode"].ToString().Trim() + " ]");
					}
					if (row["ProductCode"].ToString().Contains(" "))
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgValidateProductCode") + "[ ", row["ProductCode"]), " ]")));
					}
					if (row["AlterNateBarcode1"].ToString().Trim().Contains(" "))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode1") + "[ " + row["AlterNateBarcode1"].ToString().Trim() + " ]");
					}
					if (row["AlterNateBarcode2"].ToString().Trim().Contains(" "))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode2") + "[ " + row["AlterNateBarcode2"].ToString().Trim() + " ]");
					}
					if (row["AlterNateBarcode3"].ToString().Trim().Contains(" "))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode3") + "[ " + row["AlterNateBarcode"].ToString().Trim() + " ]");
					}
					if (row["AlterNateBarcode4"].ToString().Trim().Contains(" "))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode4") + "[ " + row["AlterNateBarcode4"].ToString().Trim() + " ]");
					}
					if (row["AlterNateBarcode5"].ToString().Trim().Contains(" "))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode5") + "[ " + row["AlterNateBarcode5"].ToString().Trim() + " ]");
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["lineitemcode"])))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["lineitemcode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Line item code is not mentioned against product code [ " + row["ProductCode"].ToString().Trim() + " ]");
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["LineItemDescription"])))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["LineItemDescription"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
							{
								throw new Exception("Line item description is not mentioned against product code [ " + row["ProductCode"].ToString().Trim() + " ]");
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["IsAssortment"])))
							{
								throw new Exception("IsAssortment field can't be empty against line item[ " + row["lineitemcode"].ToString().Trim() + " ]");
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsAssortment"], true, TextCompare: false))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SizeName"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
								{
									throw new Exception("SizeName field can't be empty against line item[ " + row["lineitemcode"].ToString().Trim() + " ]");
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SizeCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
								{
									throw new Exception("SizeCode field can't be empty against line item[ " + row["lineitemcode"].ToString().Trim() + " ]");
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ColorName"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
								{
									throw new Exception("ColorName field can't be empty against line item[ " + row["lineitemcode"].ToString().Trim() + " ]");
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ColorCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
								{
									throw new Exception("ColorCode field can't be empty against line item[ " + row["lineitemcode"].ToString().Trim() + " ]");
								}
							}
							continue;
						}
						throw new Exception("Line item description is not mentioned against product code [ " + row["ProductCode"].ToString().Trim() + " ]");
					}
					throw new Exception("Line item code is not mentioned against product code [ " + row["ProductCode"].ToString().Trim() + " ]");
				}
				break;
			}
			case "Attributes":
				foreach (DataRow row2 in dt.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["AttributeName"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						throw new Exception("Attribute name field can't be empty");
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["ExistingValue"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						throw new Exception("Existing Value field can't be empty");
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["NewValue"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						throw new Exception("New Value field can't be empty");
					}
				}
				break;
			}
			mdiProgressBar.Value = 0;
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
			mdiProgressBar.Value = 0;
		}
	}

	public void ImportProductsFromOracle(string DocType)
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					ProgressBar.Value += 2;
					Application.DoEvents();
					grpStatus.Text = "Importing New\\Updated Products";
					ProgressBar.Value += 2;
					Application.DoEvents();
					Application.DoEvents();
				}
				text = "";
				fileType = DocType;
				action = "Read";
				status = "Error";
				direction = "In";
				string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'IN'";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
					}
					sqlTransaction.Rollback();
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				string text2 = SAPDal.GetLastSyncDate(DocType).ToString("dd-MMM-yyyy HH:mm:ss");
				OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
				oracleConnection.Open();
				OracleDataAdapter oracleDataAdapter = new OracleDataAdapter("select  * from tblImportProducts  where LAST_UPDATE > to_date('" + text2 + "' , 'dd-mon-yyyy hh24:mi:ss')", oracleConnection);
				DataTable dataTable = new DataTable();
				oracleDataAdapter.Fill(dataTable);
				oracleConnection.Close();
				if (dataTable.Rows.Count == 0)
				{
					sqlTransaction.Commit();
					ProgressBar.Value = 20;
					Application.DoEvents();
					Application.DoEvents();
					return;
				}
				if (!dataTable.Columns.Contains("isWebItem"))
				{
					dataTable.Columns.Add(new DataColumn("isWebItem", typeof(bool)));
				}
				text = DocType + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				int num = SAPDal.InsertFileReference(sqlTransaction, text, DocType, "In");
				dataTable.Columns.Add("ImportDate", typeof(DateTime), "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
				dataTable.Columns.Add("DocType", typeof(string), "'" + DocType + "'");
				Cursor = Cursors.WaitCursor;
				using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
				{
					sqlBulkCopy.DestinationTableName = "dbo.tblSAPProducts";
					sqlBulkCopy.ColumnMappings.Add("Line_Item", "LineItemCode");
					sqlBulkCopy.ColumnMappings.Add("Line_Item_Desc", "LineItemDescription");
					sqlBulkCopy.ColumnMappings.Add("Product_Code", "ProductCode");
					sqlBulkCopy.ColumnMappings.Add("ProductName", "ItemName");
					sqlBulkCopy.ColumnMappings.Add("Category", "Category");
					sqlBulkCopy.ColumnMappings.Add("SubCategory", "SubCategory");
					sqlBulkCopy.ColumnMappings.Add("ProductGroup", "ProductGroup");
					sqlBulkCopy.ColumnMappings.Add("ProductVariable1", "ProductVariable1");
					sqlBulkCopy.ColumnMappings.Add("ProductVariable2", "ProductVariable2");
					sqlBulkCopy.ColumnMappings.Add("ProductVariable3", "ProductVariable3");
					sqlBulkCopy.ColumnMappings.Add("ProductVariable4", "ProductVariable4");
					sqlBulkCopy.ColumnMappings.Add("ProductVariable5", "ProductVariable5");
					sqlBulkCopy.ColumnMappings.Add("CalSeason", "CalSeason");
					sqlBulkCopy.ColumnMappings.Add("AcquireType", "AcquireType");
					sqlBulkCopy.ColumnMappings.Add("PurchaseType", "PurchaseType");
					sqlBulkCopy.ColumnMappings.Add("Supplier", "Supplier");
					sqlBulkCopy.ColumnMappings.Add("SupplierOpening", "SupplierOpening");
					sqlBulkCopy.ColumnMappings.Add("Comments", "Comments");
					sqlBulkCopy.ColumnMappings.Add("RetailPrice", "RetailPrice");
					sqlBulkCopy.ColumnMappings.Add("CostPrice", "CostPrice");
					sqlBulkCopy.ColumnMappings.Add("AlterNateBarcode1", "AlterNateBarcode1");
					sqlBulkCopy.ColumnMappings.Add("AlterNateBarcode2", "AlterNateBarcode2");
					sqlBulkCopy.ColumnMappings.Add("AlterNateBarcode3", "AlterNateBarcode3");
					sqlBulkCopy.ColumnMappings.Add("AlterNateBarcode4", "AlterNateBarcode4");
					sqlBulkCopy.ColumnMappings.Add("AlterNateBarcode5", "AlterNateBarcode5");
					sqlBulkCopy.ColumnMappings.Add("PurchaseConversionFactor", "PurchaseConversionFactor");
					sqlBulkCopy.ColumnMappings.Add("ITEMCREATIONDATE", "CreationDate");
					sqlBulkCopy.ColumnMappings.Add("Pieces", "Pieces");
					sqlBulkCopy.ColumnMappings.Add("ManufactureType", "ManufactureType");
					sqlBulkCopy.ColumnMappings.Add("VendorCode", "VendorCode");
					sqlBulkCopy.ColumnMappings.Add("SizeName", "SizeName");
					sqlBulkCopy.ColumnMappings.Add("SizeCode", "SizeCode");
					sqlBulkCopy.ColumnMappings.Add("ColorName", "ColorName");
					sqlBulkCopy.ColumnMappings.Add("ColorCode", "ColorCode");
					sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
					sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
					sqlBulkCopy.ColumnMappings.Add("IsAssortment", "IsAssortment");
					sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
					sqlBulkCopy.ColumnMappings.Add("HS_Code", "HSCode");
					sqlBulkCopy.ColumnMappings.Add("Tax_Value", "vat");
					sqlBulkCopy.ColumnMappings.Add("Tax_Type", "vat_type");
					sqlBulkCopy.ColumnMappings.Add("isWebItem", "isWebItem");
					sqlBulkCopy.WriteToServer(dataTable);
				}
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime(DocType, sqlTransaction, UseCurrentDate: false, Conversions.ToDate(dataTable.Compute("MAX(LAST_UPDATE)", "")));
				}
				string strSql2 = " select * from tblSAPProducts Where FileName='" + text + "'";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, sqlTransaction);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					ProgressBar.Value += 5;
					ImportProducts(dataTable2, sqlTransaction);
				}
				ProgressBar.Value = 18;
				Application.DoEvents();
				Application.DoEvents();
				sqlTransaction.Commit();
				sqlTransaction = null;
				ModUtlGlobalFunctions.AddSupplierListToHashTable();
				ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
				ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
				ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
				ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
				ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
				ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
				ModUtlGlobalFunctions.AddCategoryListToHashTable();
				ModUtlGlobalFunctions.AddProductGroupListToHashTable();
				ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
				ModUtlGlobalFunctions.AddProductListToHashTable();
				ModUtlGlobalFunctions.AddSKUListToHashTable();
				ModUtlGlobalFunctions.AddSizeListToHashTable();
				ModUtlGlobalFunctions.AddCombinitionListToHashTable();
				ProgressBar.Value = 20;
				Application.DoEvents();
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
				}
				throw new Exception("Error while importing Products '" + text + "'. See Details " + ex2.Message);
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	private int funDefineDefaultPrice(int itemID, double dblPrice, SqlTransaction trans)
	{
		try
		{
			string commandText = "Insert into tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate()) Select Ident_Current('tblDefProductPrice')";
			long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "Insert into tblDefProductPrice (product_price_id, Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate())";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblDefProductPrice";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = commandText;
			activityLog.Source = "SAP Integration";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			commandText = "insert into tbldefproductprice (product_price_id, product_item_id, product_price, start_date, readonly,candela_client_id) values (" + Conversions.ToString(num) + "," + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','READONLY'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
			activityLog = new ActivityLog();
			activityLog.TableName = "tblDefProductPrice";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = commandText;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			return checked((int)num);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void proDefineDefaultSizeColor(int id, SqlTransaction trans, double Price, string BarCode, string BarCode2, string BarCode3, string BarCode4, string BarCode5, int LineItemId)
	{
		try
		{
			long num = id;
			string strSql = "SELECT combinition_id, readonly, field_name, line_item_id From tblDefCombinitions WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = " + Conversions.ToString(LineItemId) + ")";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num2 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num2 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = "SELECT size_id, readonly, field_name From tblDefSizes WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = " + Conversions.ToString(LineItemId) + ")";
			dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num3 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num3 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = "SELECT Product_Item_Id  FROM tblProductItem Where Product_id = " + Conversions.ToString(num) + " and Size_ID = " + Conversions.ToString(num3) + " and Combinition_id  = " + Conversions.ToString(num2) + " ";
			long num4 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
			if (num4 == 0)
			{
				strSql = "SELECT isnull(Average_cost,0) as CostPrice  FROM tblDefProducts Where Product_id = " + Conversions.ToString(num) + "";
				dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
				double num5 = default(double);
				if (dataTable.Rows.Count != 0)
				{
					num5 = Conversion.Val(dataTable.Rows[0][0].ToString());
				}
				strSql = "INSERT INTO tblProductItem (product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4 , CustomerSKUCode5 ) VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num5) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') select ident_current('tblProductItem')";
				long num6 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				strSql = "INSERT INTO tblProductItem (Product_Item_ID, product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5 )  VALUES (" + Conversions.ToString(num6) + ",  " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num5) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "')";
				ActivityLog activityLog = new ActivityLog();
				activityLog.TableName = "tblProductItem";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				activityLog.Source = "SAP Integration";
				UtilityDAL.BuildSQLLog(activityLog, trans);
				strSql = "insert into tblproductitem (product_item_id, product_id, size_id, combinition_id,avg_cost_price, customerskucode, customerskucode2, customerskucode3, customerskucode4,customerskucode5,candela_client_id )  values (" + Conversions.ToString(num6) + ",  " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num5) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
				activityLog = new ActivityLog();
				activityLog.TableName = "tblProductItem";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
				int num7 = funDefineDefaultPrice(checked((int)num6), Price, trans);
				strSql = " if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductCombinitions'))  begin  ALTER TABLE tblConflictPrevention    DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductCombinitions  End  if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductSizes'))   begin  ALTER TABLE tblConflictPrevention   DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductSizes  End ";
				string commandText = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				strSql = "INSERT INTO [tblConflictPrevention]  ([product_size_id],[Product_combinition_id] ,[product_price_id] ,[product_item_id])  VALUES (" + Conversions.ToString(num3) + "," + Conversions.ToString(num2) + "," + Conversions.ToString(num7) + "," + Conversions.ToString(num6) + ") ";
				string commandText2 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					strSql = "INSERT INTO tblDefProductInvLevelNBlock(shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num6) + ") select ident_current('tblDefProductInvLevelNBlock')";
					long num8 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
					strSql = "INSERT INTO tblDefProductInvLevelNBlock(product_inventory_id, shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(num8) + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num6) + ") ";
					activityLog.TableName = "tblDefProductInvLevelNBlock";
					activityLog.SQLType = "INSERT";
					activityLog.ShopID = 0;
					activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					activityLog.SQL = strSql;
					UtilityDAL.BuildSQLLog(activityLog, trans);
					strSql = "insert into tbldefproductinvlevelnblock(product_inventory_id, shop_id, min_level, opt_level, max_level, product_Item_id,candela_client_id)   values(" + Conversions.ToString(num8) + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num6) + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
					activityLog.TableName = "tblDefProductInvLevelNBlock";
					activityLog.SQLType = "INSERT";
					activityLog.ShopID = 0;
					activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					activityLog.SQL = strSql;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
				}
			}
			else
			{
				strSql = "UPDATE tblProductItem SET  customerskucode = N'" + BarCode + "'  ,customerskucode2 = N'" + BarCode2 + "'  ,customerskucode3 = N'" + BarCode3 + "'  ,customerskucode4 = N'" + BarCode4 + "'  ,customerskucode5 = N'" + BarCode5 + "'  WHERE Product_Item_ID = " + Conversions.ToString(num4);
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				ActivityLog activityLog2 = new ActivityLog();
				activityLog2.TableName = "tblProductItem";
				activityLog2.SQLType = "UPDATE";
				activityLog2.ShopID = 0;
				activityLog2.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog2.SQL = strSql;
				activityLog2.Source = "SAP Integration";
				UtilityDAL.BuildSQLLog(activityLog2, trans);
				strSql = "update tblproductitem set  customerskucode = N'" + BarCode + "'  ,customerskucode2 = N'" + BarCode2 + "'  ,customerskucode3 = N'" + BarCode3 + "'  ,customerskucode4 = N'" + BarCode4 + "'  ,customerskucode5 = N'" + BarCode5 + "'  where product_item_id = " + Conversions.ToString(num4) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				activityLog2 = new ActivityLog();
				activityLog2.TableName = "tblProductItem";
				activityLog2.SQLType = "UPDATE";
				activityLog2.ShopID = 0;
				activityLog2.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog2.SQL = strSql;
				UtilityDAL.BuildSQLLogForWebstore(activityLog2, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void proDefineDefaultSizeColor(int id, SqlTransaction trans, double Price, string BarCode, int SizeID, int ColorID, string BarCode2, string BarCode3, string BarCode4, string BarCode5, double CostPrice, int LineItemId)
	{
		try
		{
			long num = SizeID;
			long num2 = id;
			long num3 = ColorID;
			double num4 = default(double);
			string strSql;
			if (CostPrice == 0.0)
			{
				strSql = "SELECT isnull(Average_cost,0) as CostPrice  FROM tblDefProducts Where Product_id = " + Conversions.ToString(num2) + "";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
				if (dataTable.Rows.Count != 0)
				{
					num4 = Conversion.Val(dataTable.Rows[0][0].ToString());
				}
			}
			else
			{
				num4 = CostPrice;
			}
			DataRow dataRow = ReturnDataRow("Select line_item_id from tbldefsizes where size_id=" + Conversions.ToString(num) + "", trans);
			DataRow dataRow2 = ReturnDataRow("select line_item_id from tbldefcombinitions where combinition_id=" + Conversions.ToString(num3) + "", trans);
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow[0], LineItemId, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow2[0], LineItemId, TextCompare: false))))
			{
				throw new Exception("Please refresh the screen and try again later.");
			}
			strSql = "SELECT Product_Item_Id  FROM tblProductItem Where Product_id = " + Conversions.ToString(num2) + " and Size_ID = " + Conversions.ToString(SizeID) + " and Combinition_id  = " + Conversions.ToString(ColorID) + " ";
			long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
			if (num5 == 0)
			{
				strSql = "INSERT INTO tblProductItem (product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5) VALUES (" + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "'  , '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') select ident_current('tblProductItem')";
				long num6 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				strSql = "INSERT INTO tblProductItem (Product_Item_ID, product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5)  VALUES (" + Conversions.ToString(num6) + ",  " + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') ";
				ActivityLog activityLog = new ActivityLog();
				activityLog.TableName = "tblProductItem";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				activityLog.Source = "SAP Integration";
				UtilityDAL.BuildSQLLog(activityLog, trans);
				strSql = "insert into tblproductitem (product_item_id, product_id, size_id, combinition_id,avg_cost_price, customerskucode, customerskucode2, customerskucode3, customerskucode4,customerskucode5,candela_client_id)  values (" + Conversions.ToString(num6) + ",  " + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
				activityLog = new ActivityLog();
				activityLog.TableName = "tblProductItem";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
				int num7 = funDefineDefaultPrice(checked((int)num6), Price, trans);
				strSql = " if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductCombinitions'))  begin  ALTER TABLE tblConflictPrevention    DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductCombinitions  End  if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductSizes'))   begin  ALTER TABLE tblConflictPrevention   DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductSizes  End ";
				string commandText = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				strSql = "INSERT INTO [tblConflictPrevention]  ([product_size_id],[product_combinition_id] ,[product_price_id] ,[product_item_id])  VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(num3) + "," + Conversions.ToString(num7) + "," + Conversions.ToString(num6) + ") ";
				string commandText2 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			else
			{
				strSql = "UPDATE tblProductItem SET  customerskucode = N'" + BarCode + "'  ,customerskucode2 = N'" + BarCode2 + "'  ,customerskucode3 = N'" + BarCode3 + "'  ,customerskucode4 = N'" + BarCode4 + "'  ,customerskucode5 = N'" + BarCode5 + "'  WHERE Product_Item_ID = " + Conversions.ToString(num5);
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				ActivityLog activityLog2 = new ActivityLog();
				activityLog2.TableName = "tblProductItem";
				activityLog2.SQLType = "UPDATE";
				activityLog2.ShopID = 0;
				activityLog2.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog2.SQL = strSql;
				activityLog2.Source = "SAP Integration";
				UtilityDAL.BuildSQLLog(activityLog2, trans);
				strSql = "update tblproductitem set  customerskucode = N'" + BarCode + "'  ,customerskucode2 = N'" + BarCode2 + "'  ,customerskucode3 = N'" + BarCode3 + "'  ,customerskucode4 = N'" + BarCode4 + "'  ,customerskucode5 = N'" + BarCode5 + "'  where product_item_id = " + Conversions.ToString(num5) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				activityLog2 = new ActivityLog();
				activityLog2.TableName = "tblProductItem";
				activityLog2.SQLType = "UPDATE";
				activityLog2.ShopID = 0;
				activityLog2.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog2.SQL = strSql;
				UtilityDAL.BuildSQLLogForWebstore(activityLog2, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ImportProducts(DataTable dtProduct, SqlTransaction trans)
	{
		checked
		{
			try
			{
				DataRow dataRow = null;
				ActivityLog activityLog = new ActivityLog();
				bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName"));
				bool flag2 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueOtherCode"));
				if (!IsValidate(dtProduct))
				{
					return;
				}
				ProgressBar.Value += 10;
				foreach (DataRow row in dtProduct.Rows)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					List<Model.Size> list = new List<Model.Size>();
					List<Combinations> list2 = new List<Combinations>();
					StringBuilder stringBuilder = new StringBuilder();
					if (row["lineitemcode"].ToString().Length > 50)
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Line item code length should be less than 50 characters for Product [", row["ProductCode"]), "]")));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						stringBuilder.Append("\t");
						stringBuilder.Append("\t");
						stringBuilder.Append(row["ProductCode"].ToString() + "   Product code field can't be empty");
						stringBuilder.AppendLine();
						throw new Exception(stringBuilder.ToString());
					}
					string strSql = " select line_item_id as [LineItemID], field_name as [LineItemName], field_code as [LineItemCode], IsAssortmentEnabled, product_code, comments from tblDefLineItems where product_code = '" + row["lineitemcode"].ToString().Replace("'", "''") + "' ";
					DataRow dataRow3 = ReturnDataRow(strSql, trans);
					if (dataRow3 != null)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["LineItemDescription"], dataRow3["LineItemName"], TextCompare: false))
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Line item [ ", row["lineitemcode"]), " ] already exists with different description. Error occur while processing product ["), row["ProductCode"]), "]")));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["IsAssortment"], dataRow3["IsAssortmentEnabled"], TextCompare: false))
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Line item [ ", row["lineitemcode"]), " ] already exists with different assortment. Error occur while processing product ["), row["ProductCode"]), "]")));
						}
					}
					else
					{
						strSql = " select line_item_id as [LineItemID], field_name as [LineItemName], field_code as [LineItemCode], IsAssortmentEnabled, product_code, comments from tblDefLineItems where field_code = '" + row["LineItemDescription"].ToString().Replace("'", "''") + "' ";
						DataRow dataRow4 = ReturnDataRow(strSql, trans);
						if (dataRow4 != null)
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Line item  description [ ", row["LineItemDescription"]), " ] already exists against line item [ "), dataRow4["product_code"]), " ] . Error occur while processing product ["), row["ProductCode"]), "]")));
						}
					}
					LineItem lineItem = new SAPIntegrationDAL().InsertLineItems(Conversions.ToString(row["lineitemcode"]), Conversions.ToString(row["LineItemDescription"]), Conversions.ToBoolean(row["IsAssortment"]), "Products", trans, Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0, false, true)));
					strSql = "Select Product_id,Product_Code,line_item_id From tblDefProducts Where Product_Code ='" + row["ProductCode"].ToString() + "'";
					dataRow = ReturnDataRow(strSql, trans);
					if (dataRow != null)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(lineItem.LineItemID, dataRow["line_item_id"], TextCompare: false))
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Product code '" + row["ProductCode"].ToString(), "' is already defined against another line item. Error occur while processing product ["), row["ProductCode"]), "]")));
						}
						num3 = Conversions.ToInteger(dataRow["product_id"]);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ItemName"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
					{
						stringBuilder.Append("\t");
						stringBuilder.Append("\t");
						stringBuilder.Append(row["ProductCode"].ToString() + "   Product code field can't be empty");
						stringBuilder.AppendLine();
						throw new Exception(stringBuilder.ToString());
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode1"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode1"].ToString().ToUpper(), row["AlterNateBarcode2"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode1"].ToString().ToUpper(), row["AlterNateBarcode3"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode1"].ToString().ToUpper(), row["AlterNateBarcode4"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode1"].ToString().ToUpper(), row["AlterNateBarcode5"].ToString().ToUpper(), TextCompare: false) == 0))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product alternate barcode should not be equal to the other alternate barcode's.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						bool flag3 = false;
						if (ValidateBarcode(row["AlterNateBarcode1"].ToString(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product Alternate barcode already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode2"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode2"].ToString().ToUpper(), row["AlterNateBarcode3"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode2"].ToString().ToUpper(), row["AlterNateBarcode4"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode2"].ToString().ToUpper(), row["AlterNateBarcode5"].ToString().ToUpper(), TextCompare: false) == 0))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product alternate barcode should not be equal to the other alternate barcode's.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						bool flag4 = false;
						if (ValidateBarcode(row["AlterNateBarcode2"].ToString(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product Alternate barcode already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode3"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode3"].ToString().ToUpper(), row["AlterNateBarcode4"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode3"].ToString().ToUpper(), row["AlterNateBarcode5"].ToString().ToUpper(), TextCompare: false) == 0))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product alternate barcode should not be equal to the other alternate barcode's.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						bool flag5 = false;
						if (ValidateBarcode(row["AlterNateBarcode3"].ToString(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product Alternate barcode already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode4"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode4"].ToString().ToUpper(), row["AlterNateBarcode5"].ToString().ToUpper(), TextCompare: false) == 0)
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product alternate barcode should not be equal to the other alternate barcode's.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						bool flag6 = false;
						if (ValidateBarcode(row["AlterNateBarcode4"].ToString(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product Alternate barcode already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AlterNateBarcode5"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
					{
						bool flag7 = false;
						if (ValidateBarcode(row["AlterNateBarcode5"].ToString(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product Alternate barcode already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsAssortment"], true, TextCompare: false))
					{
						strSql = " select * from tblDefSizes where field_name = N'" + row["SizeName"].ToString().Trim() + "' and line_item_id = " + Conversions.ToString(lineItem.LineItemID);
						DataRow dataRow5 = ReturnDataRow(strSql, trans);
						strSql = " select * from tblDefSizes where field_code = N'" + row["SizeCode"].ToString().Trim().PadLeft(3, '0') + "' and line_item_id = " + Conversions.ToString(lineItem.LineItemID);
						DataRow dataRow6 = ReturnDataRow(strSql, trans);
						if ((dataRow5 != null && dataRow6 == null) ? true : false)
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append("Size name is not defined with given size code");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						if ((dataRow5 == null && dataRow6 != null) ? true : false)
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append("Size code is not defined with give size name");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						if ((dataRow5 != null && dataRow6 != null) ? true : false)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow5[0], dataRow6[0], TextCompare: false))
							{
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append("Size name and code in different tupples");
								stringBuilder.AppendLine();
								throw new Exception(stringBuilder.ToString());
							}
							num = Conversions.ToInteger(dataRow5[0]);
						}
						else if ((dataRow5 == null && dataRow6 == null) ? true : false)
						{
							num = 0;
						}
						strSql = " select * from tblDefCombinitions where field_name = N'" + row["ColorName"].ToString().Trim() + "'and line_item_id = " + Conversions.ToString(lineItem.LineItemID);
						DataRow dataRow7 = ReturnDataRow(strSql, trans);
						strSql = " select * from tblDefCombinitions where field_code = N'" + row["ColorCode"].ToString().Trim().PadLeft(3, '0') + "'and line_item_id = " + Conversions.ToString(lineItem.LineItemID);
						DataRow dataRow8 = ReturnDataRow(strSql, trans);
						if ((dataRow7 != null && dataRow8 == null) ? true : false)
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append("Color name is not defined with give color code");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						if ((dataRow7 == null && dataRow8 != null) ? true : false)
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append("Color code is not defined with given color name");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
						if ((dataRow7 != null && dataRow8 != null) ? true : false)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow7[0], dataRow8[0], TextCompare: false))
							{
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append("Color name and code in different tupples");
								stringBuilder.AppendLine();
								throw new Exception(stringBuilder.ToString());
							}
							num2 = Conversions.ToInteger(dataRow7[0]);
						}
						else if ((dataRow7 == null && dataRow8 == null) ? true : false)
						{
							num2 = 0;
						}
						if (num3 == 0)
						{
							strSql = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_code = '" + row["ProductCode"].ToString().Trim() + "') AND (tblDefSizes.field_name = '" + row["SizeName"].ToString() + "' and tbldefcombinitions.field_name = '" + row["ColorName"].ToString() + "')";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append(row["ProductCode"].ToString().Trim());
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append("Product code already exist");
								stringBuilder.AppendLine();
								throw new Exception(stringBuilder.ToString());
							}
							if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow["line_item_id"], lineItem.LineItemID, TextCompare: false))
							{
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim() + "   Product code already exists.");
								stringBuilder.AppendLine();
								throw new Exception(stringBuilder.ToString());
							}
							strSql = "Select Product_ID,line_item_id From tblDefProducts Where Product_Code ='" + row["ProductCode"].ToString().Trim() + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								if ((num != 0 && num2 != 0) ? true : false)
								{
									strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select * from tblproductitem where(Product_ID = ", dataRow[0]), " And Size_id = "), num), " And Combinition_ID = "), num2), ")"));
									DataRow dataRow9 = ReturnDataRow(strSql, trans);
									if (dataRow9 != null)
									{
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(row["ProductCode"].ToString().Trim() + "-" + row["SizeCode"].ToString().Trim() + "-" + row["ColorCode"].ToString().Trim());
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append("SKU already defined");
										stringBuilder.AppendLine();
										throw new Exception(stringBuilder.ToString());
									}
								}
								num3 = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								num3 = 0;
							}
						}
					}
					else if (num3 == 0)
					{
						strSql = "Select Product_Code From tblDefProducts Where Product_Code ='" + row["ProductCode"].ToString() + "'";
						dataRow = ReturnDataRow(strSql, trans);
						if (dataRow != null)
						{
							throw new Exception("Product Code already exist");
						}
						if (dataRow == null)
						{
							if (flag)
							{
								strSql = "SELECT Product_Code,item_name FROM tblDefProducts  WHERE item_name = N'" + row["ItemName"].ToString().Replace("'", "''") + "'";
								dataRow = ReturnDataRow(strSql, trans);
								if (dataRow != null)
								{
									throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product name '", dataRow["item_name"]), "' already exists against product code '"), dataRow["Product_Code"]), "'")));
								}
							}
							if (dataRow == null && flag2 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["VendorCode"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
							{
								strSql = "SELECT other_Code FROM tblDefProducts  WHERE other_code = '" + row["VendorCode"].ToString().Replace("'", "''") + "'";
								dataRow = ReturnDataRow(strSql, trans);
								if (dataRow != null)
								{
									throw new Exception("Vendor Code already exist");
								}
							}
						}
					}
					else
					{
						strSql = "Select Product_Code From tblDefProducts Where Product_Code ='" + row["ProductCode"].ToString() + "'";
						dataRow = ReturnDataRow(strSql, trans);
						if (dataRow != null)
						{
							if (flag)
							{
								strSql = "SELECT Product_Code,item_name FROM tblDefProducts  WHERE item_name = N'" + row["ItemName"].ToString().Replace("'", "''") + "' and product_id <> " + Conversions.ToString(num3) + " ";
								dataRow = ReturnDataRow(strSql, trans);
								if (dataRow != null)
								{
									throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product name '", dataRow["item_name"]), "' already exists against product code '"), dataRow["Product_Code"]), "'")));
								}
							}
							if (flag2 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["VendorCode"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
							{
								strSql = "SELECT other_Code FROM tblDefProducts  WHERE other_code = '" + row["VendorCode"].ToString().Replace("'", "''") + "' and product_id <> " + Conversions.ToString(num3) + " ";
								dataRow = ReturnDataRow(strSql, trans);
								if (dataRow != null)
								{
									throw new Exception("Vendor Code already exist");
								}
							}
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString(), string.Empty, TextCompare: false) != 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().ToUpper(), row["AlterNateBarcode1"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().ToUpper(), row["AlterNateBarcode2"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().ToUpper(), row["AlterNateBarcode3"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().ToUpper(), row["AlterNateBarcode4"].ToString().ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString().ToUpper(), row["AlterNateBarcode5"].ToString().ToUpper(), TextCompare: false) == 0)))
					{
						stringBuilder.Append("\t");
						stringBuilder.Append("\t");
						stringBuilder.Append(row["ProductCode"].ToString() + "   Product code should not be equal to the alternate barcode(s).");
						stringBuilder.AppendLine();
						throw new Exception(stringBuilder.ToString());
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductCode"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						bool flag8 = false;
						if (ValidateBarcode(row["ProductCode"].ToString().Trim(), trans, Conversions.ToString(row["SizeName"]), Conversions.ToString(row["ColorName"]), num3))
						{
							stringBuilder.Append("\t");
							stringBuilder.Append("\t");
							stringBuilder.Append(row["ProductCode"].ToString() + "   Product code already exists.");
							stringBuilder.AppendLine();
							throw new Exception(stringBuilder.ToString());
						}
					}
					Product product;
					if (num3 == 0)
					{
						product = new Product();
						product.LineItemID = lineItem.LineItemID;
						product.ItemName = Conversions.ToString(row["itemName"]);
						product.ProductCode = Conversions.ToString(row["productcode"]);
						product.ProductNumber = Conversions.ToString(row["productcode"]);
						product.ProductThumbnail = "";
						product.ProductPic = "";
						product.CalendarSeasonID = 0;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Category"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select category_id From tblDefCategory Where field_name = N'" + row["Category"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.CategoryID = Conversions.ToInteger(dataRow[0]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SubCategory"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									strSql = "Select [defect_id] From [tblDefDefects] Where field_name =N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(product.CategoryID) + "";
									dataRow = ReturnDataRow(strSql, trans);
									if (dataRow == null)
									{
										strSql = "insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0) Select Ident_Current('tblDefDefects')";
										product.SubCategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
										strSql = "insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0)";
										activityLog.TableName = "tbldefdefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', 0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
										activityLog.TableName = "tblDefDefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
									else
									{
										product.SubCategoryID = Conversions.ToInteger(dataRow[0]);
									}
								}
								else
								{
									product.SubCategoryID = 0;
								}
							}
							else
							{
								strSql = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
								product.CategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.CategoryID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' ) ";
								activityLog.TableName = "tblDefCategory";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.CategoryID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "\\'") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ";
								activityLog.TableName = "tblDefCategory";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SubCategory"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									strSql = "Select [defect_id] From [tblDefDefects] Where field_name =N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(product.CategoryID) + "";
									dataRow = ReturnDataRow(strSql, trans);
									if (dataRow == null)
									{
										strSql = "insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0) Select Ident_Current('tblDefDefects')";
										product.SubCategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
										strSql = "insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0)";
										activityLog.TableName = "tbldefdefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', 0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
										activityLog.TableName = "tblDefDefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
									else
									{
										product.SubCategoryID = Conversions.ToInteger(dataRow[0]);
									}
								}
								else
								{
									product.SubCategoryID = 0;
								}
							}
						}
						else
						{
							product.CategoryID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductGroup"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ProductGroupID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
								product.ProductGroupID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (" + Conversions.ToString(product.ProductGroupID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefProductGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (" + Conversions.ToString(product.ProductGroupID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefProductGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ProductGroupID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable1"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.AgeGroupsID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
								product.AgeGroupsID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.AgeGroupsID) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "TblDefAgeGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.AgeGroupsID) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "TblDefAgeGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.AgeGroupsID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable4"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.Gender = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
								product.Gender = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.Gender) + ", N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboProductGender";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.Gender) + ", N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
								activityLog.TableName = "cboProductGender";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.Gender = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable2"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.PackagingCodeId = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
								product.PackagingCodeId = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.PackagingCodeId) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefPackagingCodes";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.PackagingCodeId) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefPackagingCodes";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.PackagingCodeId = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable3"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ProductLifeType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
								product.ProductLifeType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.ProductLifeType) + ",  N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "cboProductLifeType";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.ProductLifeType) + ",  N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "cboProductLifeType";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ProductLifeType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable5"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ValueAdditionByID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
								product.ValueAdditionByID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.ValueAdditionByID) + ",  N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefProductValueAdditionBy";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.ValueAdditionByID) + ",  N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefProductValueAdditionBy";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ValueAdditionByID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["CalSeason"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.CalendarSeasonID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
								product.CalendarSeasonID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (" + Conversions.ToString(product.CalendarSeasonID) + ", N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefCalendarSeasons";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefcalendarseasons (calendar_season_id,  field_name,field_code ,candela_client_id) values (" + Conversions.ToString(product.CalendarSeasonID) + ", N'" + row["CalSeason"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefCalendarSeasons";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.CalendarSeasonID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AcquireType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.AcquireType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'CboProductAcquireType'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',@cboid, N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "') Select @cboid";
								product.AcquireType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType'," + Conversions.ToString(product.AcquireType) + ", N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.AcquireType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["PurchaseType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.PurchaseType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductPurchaseType'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',@cboid, N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "') Select @cboid ";
								product.PurchaseType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType'," + Conversions.ToString(product.PurchaseType) + ", N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.PurchaseType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Supplier"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + row["Supplier"].ToString().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.SupplierID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
								product.SupplierID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (" + Conversions.ToString(product.SupplierID) + ", N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefSuppliers";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = " insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (" + Conversions.ToString(product.SupplierID) + ", N'" + row["Supplier"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefSuppliers";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SupplierOpening"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									double num4 = 0.0;
									try
									{
										num4 = double.Parse(row["SupplierOpening"].ToString().Trim());
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										num4 = 0.0;
										ProjectData.ClearProjectError();
									}
									strSql = "insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id ) values ('" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "'," + Conversions.ToString(num4) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "')  Select Ident_current('tblSupplierClosingBalance')";
									long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
									strSql = "insert into tblSupplierClosingBalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(num5) + " , '" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "'," + Conversions.ToString(num4) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "') ";
									activityLog.TableName = "tblSupplierClosingBalance";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = strSql;
									activityLog.Source = "SAP Integration";
									UtilityDAL.BuildSQLLog(activityLog, trans);
									strSql = "insert into tblsupplierclosingbalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ,candela_client_id) values (" + Conversions.ToString(num5) + " , '" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "'," + Conversions.ToString(num4) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
									activityLog.TableName = "tblSupplierClosingBalance";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = strSql;
									UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									strSql = "SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(product.SupplierID) + "')";
									if (new DAL.DALReports().GetDataTable(strSql, trans).Rows.Count == 1)
									{
										strSql = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID);
										dataRow = new DAL.DALReports().ReturnDataRow(strSql, trans);
										int num6 = 0;
										num6 = ((dataRow == null) ? 1 : ((int)Math.Round(Conversion.Val(dataRow[0].ToString()) + 1.0)));
										long num7 = new DAL.DALReports().GetMaxID("tblSupplierInvoice", "invoice_id", global::Utility.Utility.gintFirstWareHouseShopID, trans);
										strSql = "insert into tblSupplierInvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values (" + Conversions.ToString(num7) + ",'ClosingInv','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "','" + Conversions.ToString(product.SupplierID) + "'," + Conversions.ToString(num4) + ",'Credit','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','DummBill','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','" + Conversions.ToString(num6) + "','0') ";
										string commandText = strSql;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
										activityLog.TableName = "tblSupplierInvoice";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tblsupplierinvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,candela_client_id)  values (" + Conversions.ToString(num7) + ",'ClosingInv','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "','" + Conversions.ToString(product.SupplierID) + "'," + Conversions.ToString(num4) + ",'Credit','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','DummBill','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','" + Conversions.ToString(num6) + "','0'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
										activityLog.TableName = "tblSupplierInvoice";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
								}
							}
						}
						else
						{
							product.SupplierID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Comments"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.TechnicalDetails = row["Comments"].ToString().Trim();
						}
						else
						{
							product.TechnicalDetails = "";
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["CostPrice"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.AverageCost = Conversion.Val(row["CostPrice"].ToString().Trim());
						}
						else
						{
							product.AverageCost = 0.0;
						}
						try
						{
							product.PurConFactor = Conversion.Val(row["PurchaseConversionFactor"].ToString().Trim());
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							product.PurConFactor = 0.0;
							ProjectData.ClearProjectError();
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["CreationDate"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.CreationDate = Conversions.ToDate(Strings.Format(Convert.ToDateTime(row["CreationDate"].ToString()), "yyyy-MM-dd hh:mm:ss"));
						}
						else
						{
							product.CreationDate = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd"));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ManufactureType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ManufactureType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductManufacturedBy'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',@cboid, N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "') Select @cboid ";
								product.ManufactureType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy'," + Conversions.ToString(product.ManufactureType) + ", N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.ManufactureType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["VendorCode"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.OtherCode = row["VendorCode"].ToString().Trim();
						}
						else
						{
							product.OtherCode = "";
						}
						product.PurConUnit = 0;
						product.SaleTaxCodeID = 0;
						product.NumberOfPieces = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pieces"])), 0, RuntimeHelpers.GetObjectValue(row["Pieces"])));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), "2", TextCompare: false) == 0)
							{
								product.BasicDesigned = (int)Math.Round(Conversion.Val(row["Basic_designed"].ToString().Trim()));
							}
							else
							{
								product.BasicDesigned = 1;
							}
						}
						else
						{
							product.BasicDesigned = 1;
						}
						product.SaleTax = 0.0;
						product.TaxAtRetailPrice = true;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim().ToUpper(), "PERCENTAGE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim().ToUpper(), "VALUE", TextCompare: false) == 0)))
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Vat type is invalid against product code [", row["ProductCode"]), "]")));
							}
							product.VAT = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["vat"])), 0, RuntimeHelpers.GetObjectValue(row["vat"])));
							product.VATType = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["vat_type"])), "Null", RuntimeHelpers.GetObjectValue(row["vat_type"])));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat"].ToString().Trim(), string.Empty, TextCompare: false) != 0 && Conversions.ToDouble(row["vat"].ToString().Trim()) > 0.0)
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Vat Type is not defined against vat. product code [", row["ProductCode"]), "]")));
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["HSCode"])))
						{
							product.HSCode = Conversions.ToString(row["HSCode"]);
						}
						product.Price = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["RetailPrice"])), 0, RuntimeHelpers.GetObjectValue(row["RetailPrice"])));
						product.CostType = 1;
						product.OpeningDate = DateTime.Now;
						product.Status = 1;
						product.IsDefault = 0;
						product.IsUserDefine = false;
						product.BarcodePrint = false;
						product.DeleteSizeIDs = string.Empty;
						product.DeleteSizeIDs = string.Empty;
						product.FloatingPrice = false;
						product.CurrencyID = 0;
						product.InternalComments = "ERP";
						product.ActivityLog.ShopID = -1;
						product.ActivityLog.ScreenTitle = "SAP Integration";
						product.ActivityLog.LogGroup = "Configuration";
						product.ActivityLog.Source = "SAP Integration";
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
						{
							Userid = ModUtlVariables.gObjUserInfo.UserID;
						}
						else
						{
							product.AutoInsert = true;
						}
						product.ActivityLog.UserID = Userid;
						product.EnteredBy = Userid;
						product.EnteredDate = CBOCollectionDAL.GetServerDateTime();
						product.EditedBy = Userid;
						product.EditedDate = CBOCollectionDAL.GetServerDateTime();
						product.AllowBelowCost = false;
						product.AllowPriceChange = false;
						product.PurConUnit = 0;
						product.isWebItem = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["isWebItem"])), 0, RuntimeHelpers.GetObjectValue(row["isWebItem"])));
						string commandText2 = " INSERT INTO tblDefProducts (line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor,number_of_pieces,Manufacture_type, other_code, vat, vat_type,InternalComments,HSCode,Pur_Con_Unit,EnteredBy, EnteredDate,iswebitem) VALUES     ('" + Conversions.ToString(product.LineItemID) + "','" + product.ProductNumber + "', '" + product.ProductCode + "', '" + product.ItemName.Replace("'", "''") + "', '" + Conversions.ToString(product.CategoryID) + "','" + Conversions.ToString(product.ProductGroupID) + "','" + Conversions.ToString(product.AgeGroupsID) + "', '" + Conversions.ToString(product.Gender) + "', '" + Conversions.ToString(product.PackagingCodeId) + "', '" + Conversions.ToString(product.ProductLifeType) + "', '" + Conversions.ToString(product.ValueAdditionByID) + "', '" + Conversions.ToString(product.CalendarSeasonID) + "', '" + Conversions.ToString(product.AcquireType) + "', '" + Conversions.ToString(product.PurchaseType) + "', '" + Conversions.ToString(product.SupplierID) + "', '" + product.TechnicalDetails.Replace("'", "''") + "', '" + Conversions.ToString(product.CostType) + "', '" + Conversions.ToString(product.BasicDesigned) + "' , '" + Conversions.ToString(product.CreationDate) + "', '" + Conversions.ToString(product.Status) + "' , '" + Conversions.ToString(product.AverageCost) + "', '" + Conversions.ToString(product.SubCategoryID) + "', 0 , '" + Conversions.ToString(product.PurConFactor) + "','" + Conversions.ToString(product.NumberOfPieces) + "','" + Conversions.ToString(product.ManufactureType) + "', '" + product.OtherCode + "', " + Conversions.ToString(product.VAT) + ", '" + product.VATType + "',N'" + product.InternalComments.Replace("'", "''") + "','" + product.HSCode + "'," + Conversions.ToString(product.PurConUnit) + ", '" + Conversions.ToString(product.EnteredBy) + "', '" + Conversions.ToString(product.EnteredDate) + "','" + Conversions.ToString(product.isWebItem) + "') select ident_current('tblDefProducts')";
						num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText2, null));
						string sQL = " INSERT INTO tblDefProducts (Product_id,line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor,number_of_pieces,Manufacture_type, other_code,vat, vat_type,InternalComments,HSCode,Pur_Con_Unit, EnteredBy, EnteredDate,iswebitem) VALUES     ('" + Conversions.ToString(num3) + "','" + Conversions.ToString(product.LineItemID) + "','" + product.ProductNumber + "', '" + product.ProductCode + "', '" + product.ItemName.Replace("'", "''") + "', '" + Conversions.ToString(product.CategoryID) + "','" + Conversions.ToString(product.ProductGroupID) + "','" + Conversions.ToString(product.AgeGroupsID) + "', '" + Conversions.ToString(product.Gender) + "', '" + Conversions.ToString(product.PackagingCodeId) + "', '" + Conversions.ToString(product.ProductLifeType) + "', '" + Conversions.ToString(product.ValueAdditionByID) + "', '" + Conversions.ToString(product.CalendarSeasonID) + "', '" + Conversions.ToString(product.AcquireType) + "', '" + Conversions.ToString(product.PurchaseType) + "', '" + Conversions.ToString(product.SupplierID) + "', '" + product.TechnicalDetails.Replace("'", "''") + "', '" + Conversions.ToString(product.CostType) + "', '" + Conversions.ToString(product.BasicDesigned) + "' , '" + Conversions.ToString(product.CreationDate) + "', '" + Conversions.ToString(product.Status) + "' , '" + Conversions.ToString(product.AverageCost) + "', '" + Conversions.ToString(product.SubCategoryID) + "', 0 , '" + Conversions.ToString(product.PurConFactor) + "','" + Conversions.ToString(product.NumberOfPieces) + "','" + Conversions.ToString(product.ManufactureType) + "', '" + product.OtherCode + "', " + Conversions.ToString(product.VAT) + ", '" + product.VATType + "',N'" + product.InternalComments.Replace("'", "''") + "','" + product.HSCode + "'," + Conversions.ToString(product.PurConUnit) + ", '" + Conversions.ToString(product.EnteredBy) + "', '" + Conversions.ToString(product.EnteredDate) + "','" + Conversions.ToString(product.isWebItem) + "') ";
						activityLog.TableName = "tblDefProducts";
						activityLog.SQLType = "INSERT";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = sQL;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tbldefproducts (product_id, line_item_id, product_number, product_code, item_name, category_id, product_group_id, age_groups_id, gender, packaging_code_id, product_life_type, value_addition_by_id, calendar_season_id, acquire_type, purchase_type, supplier_id, technical_details, cost_type, basic_designed,creation_date,status,average_cost, subcategory_id, sort_order, pur_con_factor,number_of_pieces,manufacture_type, other_code,vat, vat_type,HSCode, EnteredBy, EnteredDate,iswebitem ,candela_client_id ) values     (" + Conversions.ToString(num3), " ,"), Conversions.ToString(lineItem.LineItemID)), " ,'"), row["ProductCode"]), "','"), row["ProductCode"]), "',"), " N'"), row["ItemName"].ToString().Replace("'", "\\'")), "',"), Interaction.IIf(product.CategoryID == 0, "NULL", product.CategoryID)), ","), Interaction.IIf(product.ProductGroupID == 0, "NULL", product.ProductGroupID)), ","), Interaction.IIf(product.AgeGroupsID == 0, "NULL", product.AgeGroupsID)), " , "), " '"), product.Gender), "' ,"), product.PackagingCodeId), ","), product.ProductLifeType), ", "), product.ValueAdditionByID), " ,"), product.CalendarSeasonID), " ,"), product.AcquireType), ", "), product.PurchaseType), " ,"), product.SupplierID), ","), " N'"), product.TechnicalDetails.Replace("'", "''")), "'"), ", "), " "), product.CostType), ", "), product.BasicDesigned), " ,'"), product.CreationDate), "' , 1 ,"), product.AverageCost), ","), product.SubCategoryID), " , "), " 0 , "), product.PurConFactor), ","), product.NumberOfPieces), ","), product.ManufactureType), ",'"), product.OtherCode), "',"), product.VAT), ", '"), product.VATType), "','"), product.HSCode), "',"), product.EnteredBy), ", '"), product.EnteredDate), "','"), product.isWebItem), "',"), global::Utility.Utility.gintWebStoreID), ")"));
						activityLog.TableName = "tblDefProducts";
						activityLog.SQLType = "INSERT";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = sQL;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsAssortment"], false, TextCompare: false))
						{
							proDefineDefaultSizeColor(num3, trans, Conversion.Val(product.Price), row["AlterNateBarcode1"].ToString().Trim(), row["AlterNateBarcode2"].ToString().Trim(), row["AlterNateBarcode3"].ToString().Trim(), row["AlterNateBarcode4"].ToString().Trim(), row["AlterNateBarcode5"].ToString().Trim(), lineItem.LineItemID);
						}
					}
					else
					{
						product = new Product();
						product.LineItemID = lineItem.LineItemID;
						product.ItemName = Conversions.ToString(row["itemName"]);
						product.ProductCode = Conversions.ToString(row["productcode"]);
						product.ProductNumber = Conversions.ToString(row["productcode"]);
						product.ProductThumbnail = "";
						product.ProductPic = "";
						product.CalendarSeasonID = 0;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Category"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select category_id From tblDefCategory Where field_name = N'" + row["Category"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.CategoryID = Conversions.ToInteger(dataRow[0]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SubCategory"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									strSql = "Select [defect_id] From [tblDefDefects] Where field_name =N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(product.CategoryID) + "";
									dataRow = ReturnDataRow(strSql, trans);
									if (dataRow == null)
									{
										strSql = "insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0) Select Ident_Current('tblDefDefects')";
										product.SubCategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
										strSql = "insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0)";
										activityLog.TableName = "tbldefdefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', 0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
										activityLog.TableName = "tblDefDefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
									else
									{
										product.SubCategoryID = Conversions.ToInteger(dataRow[0]);
									}
								}
								else
								{
									product.SubCategoryID = 0;
								}
							}
							else
							{
								strSql = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
								product.CategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.CategoryID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "''") + "' ) ";
								activityLog.TableName = "tblDefCategory";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.CategoryID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["Category"].ToString().Trim().Replace("'", "\\'") + "' , N'" + row["Category"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ";
								activityLog.TableName = "tblDefCategory";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SubCategory"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									strSql = "Select [defect_id] From [tblDefDefects] Where field_name =N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(product.CategoryID) + "";
									dataRow = ReturnDataRow(strSql, trans);
									if (dataRow == null)
									{
										strSql = "insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0) Select Ident_Current('tblDefDefects')";
										product.SubCategoryID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
										strSql = "insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "''") + "', 0)";
										activityLog.TableName = "tbldefdefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (" + Conversions.ToString(product.SubCategoryID) + ",  " + Conversions.ToString(product.CategoryID) + ",  N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["SubCategory"].ToString().Trim().Replace("'", "\\'") + "', 0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
										activityLog.TableName = "tblDefDefects";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
									else
									{
										product.SubCategoryID = Conversions.ToInteger(dataRow[0]);
									}
								}
								else
								{
									product.SubCategoryID = 0;
								}
							}
						}
						else
						{
							product.CategoryID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductGroup"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ProductGroupID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
								product.ProductGroupID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (" + Conversions.ToString(product.ProductGroupID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefProductGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (" + Conversions.ToString(product.ProductGroupID) + ",  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductGroup"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductGroup"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefProductGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ProductGroupID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable1"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.AgeGroupsID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
								product.AgeGroupsID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.AgeGroupsID) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "TblDefAgeGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.AgeGroupsID) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable1"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "TblDefAgeGroups";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.AgeGroupsID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable4"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.Gender = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
								product.Gender = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.Gender) + ", N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboProductGender";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.Gender) + ", N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable4"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
								activityLog.TableName = "cboProductGender";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.Gender = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable2"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(lineItem.LineItemID) + "";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.PackagingCodeId = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
								product.PackagingCodeId = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.PackagingCodeId) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefPackagingCodes";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.PackagingCodeId) + ", " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable2"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefPackagingCodes";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.PackagingCodeId = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable3"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ProductLifeType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
								product.ProductLifeType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.ProductLifeType) + ",  N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "cboProductLifeType";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.ProductLifeType) + ",  N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable3"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "cboProductLifeType";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ProductLifeType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ProductVariable5"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ValueAdditionByID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
								product.ValueAdditionByID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (" + Conversions.ToString(product.ValueAdditionByID) + ",  N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefProductValueAdditionBy";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (" + Conversions.ToString(product.ValueAdditionByID) + ",  N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ProductVariable5"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefProductValueAdditionBy";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.ValueAdditionByID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["CalSeason"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.CalendarSeasonID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
								product.CalendarSeasonID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = "INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (" + Conversions.ToString(product.CalendarSeasonID) + ", N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefCalendarSeasons";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "insert into tbldefcalendarseasons (calendar_season_id,  field_name,field_code ,candela_client_id) values (" + Conversions.ToString(product.CalendarSeasonID) + ", N'" + row["CalSeason"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["CalSeason"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefCalendarSeasons";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
							}
						}
						else
						{
							product.CalendarSeasonID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AcquireType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.AcquireType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'CboProductAcquireType'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',@cboid, N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "') Select @cboid";
								product.AcquireType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType'," + Conversions.ToString(product.AcquireType) + ", N'" + row["AcquireType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.AcquireType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["PurchaseType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.PurchaseType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductPurchaseType'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',@cboid, N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "') Select @cboid ";
								product.PurchaseType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType'," + Conversions.ToString(product.PurchaseType) + ", N'" + row["PurchaseType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.PurchaseType = 0;
						}
						long RecrodAffected;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Supplier"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + row["Supplier"].ToString().Replace("'", "''") + "' ";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.SupplierID = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
								product.SupplierID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (" + Conversions.ToString(product.SupplierID) + ", N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "''") + "') ";
								activityLog.TableName = "tblDefSuppliers";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = " insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (" + Conversions.ToString(product.SupplierID) + ", N'" + row["Supplier"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["Supplier"].ToString().Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
								activityLog.TableName = "tblDefSuppliers";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SupplierOpening"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
								{
									double num8 = 0.0;
									try
									{
										num8 = double.Parse(row["SupplierOpening"].ToString().Trim());
									}
									catch (Exception ex5)
									{
										ProjectData.SetProjectError(ex5);
										Exception ex6 = ex5;
										num8 = 0.0;
										ProjectData.ClearProjectError();
									}
									strSql = "insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id ) values ('" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "'," + Conversions.ToString(num8) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "')  Select Ident_current('tblSupplierClosingBalance')";
									long num9 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
									strSql = "insert into tblSupplierClosingBalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(num9) + " , '" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "'," + Conversions.ToString(num8) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "') ";
									activityLog.TableName = "tblSupplierClosingBalance";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = strSql;
									activityLog.Source = "SAP Integration";
									UtilityDAL.BuildSQLLog(activityLog, trans);
									strSql = "insert into tblsupplierclosingbalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ,candela_client_id) values (" + Conversions.ToString(num9) + " , '" + Conversions.ToString(product.SupplierID) + "','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "'," + Conversions.ToString(num8) + ",N'' ,'" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
									activityLog.TableName = "tblSupplierClosingBalance";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = strSql;
									UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									strSql = "SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(product.SupplierID) + "')";
									if (new DAL.DALReports().GetDataTable(strSql, trans).Rows.Count == 1)
									{
										strSql = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID);
										dataRow = new DAL.DALReports().ReturnDataRow(strSql, trans);
										int num10 = 0;
										num10 = ((dataRow == null) ? 1 : ((int)Math.Round(Conversion.Val(dataRow[0].ToString()) + 1.0)));
										long num11 = new DAL.DALReports().GetMaxID("tblSupplierInvoice", "invoice_id", global::Utility.Utility.gintFirstWareHouseShopID, trans);
										strSql = "insert into tblSupplierInvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values (" + Conversions.ToString(num11) + ",'ClosingInv','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "','" + Conversions.ToString(product.SupplierID) + "'," + Conversions.ToString(num8) + ",'Credit','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','DummBill','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd") + "','" + Conversions.ToString(num10) + "','0') ";
										string commandText3 = strSql;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
										activityLog.TableName = "tblSupplierInvoice";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										activityLog.Source = "SAP Integration";
										UtilityDAL.BuildSQLLog(activityLog, trans);
										strSql = "insert into tblsupplierinvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,candela_client_id)  values (" + Conversions.ToString(num11) + ",'ClosingInv','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "','" + Conversions.ToString(product.SupplierID) + "'," + Conversions.ToString(num8) + ",'Credit','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','DummBill','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss") + "','" + Conversions.ToString(num10) + "','0'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
										activityLog.TableName = "tblSupplierInvoice";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = strSql;
										UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
									}
								}
							}
						}
						else
						{
							product.SupplierID = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Comments"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.TechnicalDetails = row["Comments"].ToString().Trim();
						}
						else
						{
							product.TechnicalDetails = "";
						}
						try
						{
							product.PurConFactor = Conversion.Val(row["PurchaseConversionFactor"].ToString().Trim());
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							product.PurConFactor = 0.0;
							ProjectData.ClearProjectError();
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["CreationDate"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.CreationDate = Conversions.ToDate(Strings.Format(Convert.ToDateTime(row["CreationDate"].ToString()), "yyyy-MM-dd hh:mm:ss"));
						}
						else
						{
							product.CreationDate = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd"));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ManufactureType"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSql = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "'";
							dataRow = ReturnDataRow(strSql, trans);
							if (dataRow != null)
							{
								product.ManufactureType = Conversions.ToInteger(dataRow[0]);
							}
							else
							{
								strSql = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductManufacturedBy'";
								strSql = strSql + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',@cboid, N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "') Select @cboid ";
								product.ManufactureType = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
								strSql = " INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy'," + Conversions.ToString(product.ManufactureType) + ", N'" + row["ManufactureType"].ToString().Trim().Replace("'", "''") + "')";
								activityLog.TableName = "cboTableCollection";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = strSql;
								activityLog.Source = "SAP Integration";
								UtilityDAL.BuildSQLLog(activityLog, trans);
							}
						}
						else
						{
							product.ManufactureType = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["VendorCode"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							product.OtherCode = row["VendorCode"].ToString().Trim();
						}
						else
						{
							product.OtherCode = "";
						}
						product.NumberOfPieces = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pieces"])), 0, RuntimeHelpers.GetObjectValue(row["Pieces"])));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Basic_designed"].ToString().Trim(), "2", TextCompare: false) == 0)
							{
								product.BasicDesigned = (int)Math.Round(Conversion.Val(row["Basic_designed"].ToString().Trim()));
							}
							else
							{
								product.BasicDesigned = 1;
							}
						}
						else
						{
							product.BasicDesigned = 1;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim(), string.Empty, TextCompare: false) != 0)
						{
							if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim().ToUpper(), "PERCENTAGE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat_type"].ToString().Trim().ToUpper(), "VALUE", TextCompare: false) == 0)))
							{
								throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Vat type is invalid against product code [", row["ProductCode"]), "]")));
							}
							product.VAT = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["vat"])), 0, RuntimeHelpers.GetObjectValue(row["vat"])));
							product.VATType = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["vat_type"])), "Null", RuntimeHelpers.GetObjectValue(row["vat_type"])));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["vat"].ToString().Trim(), string.Empty, TextCompare: false) != 0 && Conversions.ToDouble(row["vat"].ToString().Trim()) > 0.0)
						{
							throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Vat Type is not defined against vat. product code [", row["ProductCode"]), "]")));
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["HSCode"])))
						{
							product.HSCode = Conversions.ToString(row["HSCode"]);
						}
						product.Price = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["RetailPrice"])), 0, RuntimeHelpers.GetObjectValue(row["RetailPrice"])));
						product.InternalComments = "ERP";
						product.ActivityLog.ShopID = -1;
						product.ActivityLog.ScreenTitle = "SAP Integration";
						product.ActivityLog.LogGroup = "Configuration";
						product.ActivityLog.Source = "SAP Integration";
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
						{
							Userid = ModUtlVariables.gObjUserInfo.UserID;
						}
						else
						{
							product.AutoInsert = true;
						}
						product.ActivityLog.UserID = Userid;
						product.EnteredBy = Userid;
						product.EnteredDate = CBOCollectionDAL.GetServerDateTime();
						product.EditedBy = Userid;
						product.EditedDate = CBOCollectionDAL.GetServerDateTime();
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("UPDATE tblDefProducts SET  item_name = N'" + product.ItemName.Replace("'", "''"), "', "), " category_id = "), Interaction.IIf(product.CategoryID == 0, "NULL", product.CategoryID)), ", "), " Gender = "), product.Gender), ", "), " product_life_type = "), product.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(product.CalendarSeasonID == 0, "NULL", product.CalendarSeasonID)), ", "), " Technical_details = N'"), product.TechnicalDetails.Replace("'", "''")), "', "), " supplier_id = "), Interaction.IIf(product.SupplierID == 0, "NULL", product.SupplierID)), ", "), " Basic_designed = "), product.BasicDesigned), ", "), " Value_addition_by_ID = "), Interaction.IIf(product.ValueAdditionByID == 0, "NULL", product.ValueAdditionByID)), ", "), " Product_group_id = "), Interaction.IIf(product.ProductGroupID == 0, "NULL", product.ProductGroupID)), ", "), " Acquire_type = "), Interaction.IIf(product.AcquireType == 0, "NULL", product.AcquireType)), ", "), " Manufacture_type = "), Interaction.IIf(product.ManufactureType == 0, "NULL", product.ManufactureType)), ", "), " Purchase_type = "), product.PurchaseType), ", "), " Packaging_code_id = "), Interaction.IIf(product.PackagingCodeId == 0, "NULL", product.PackagingCodeId)), ", "), " Age_groups_id = "), Interaction.IIf(product.AgeGroupsID == 0, "NULL", product.AgeGroupsID)), ", "), " number_of_pieces = "), product.NumberOfPieces), ", "), " Creation_Date = '"), Strings.Format(product.CreationDate, "yyyy-MM-dd")), "', "), " subcategory_id = "), Interaction.IIf(product.SubCategoryID == 0, "NULL", product.SubCategoryID)), ", "), " Other_Code = '"), product.OtherCode), "', "), " Pur_Con_factor = "), product.PurConFactor), ", "), " EditedBy = "), product.EditedBy), ","), " EditedDate  = '"), product.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' ,"), " InternalComments = N'"), product.InternalComments.Replace("'", "''")), "' "), " ,vat = "), product.VAT), ", "), " vat_type = '"), product.VATType), "',"), "  HSCode = '"), product.HSCode), "' "), " ,iswebitem = '"), product.isWebItem), "' "), " WHERE product_id = "), num3));
						string commandText4 = strSql;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected));
						product.ActivityLog.SQLType = "UPDATE";
						product.ActivityLog.TableName = "tblDefProducts";
						product.ActivityLog.SQL = strSql;
						product.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(product.ActivityLog, trans);
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("update tbldefproducts set  item_name = '" + product.ItemName.Replace("'", "\\'"), "', "), " category_id = "), Interaction.IIf(product.CategoryID == 0, "null", product.CategoryID)), ", "), " gender = "), product.Gender), ", "), " product_life_type = "), product.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(product.CalendarSeasonID == 0, "null", product.CalendarSeasonID)), ", "), " technical_details = '"), product.TechnicalDetails.Replace("'", "\\'")), "', "), " supplier_id = "), Interaction.IIf(product.SupplierID == 0, "null", product.SupplierID)), ", "), " basic_designed = "), product.BasicDesigned), ", "), " value_addition_by_id = "), Interaction.IIf(product.ValueAdditionByID == 0, "null", product.ValueAdditionByID)), ", "), " product_group_id = "), Interaction.IIf(product.ProductGroupID == 0, "null", product.ProductGroupID)), ", "), " acquire_type = "), Interaction.IIf(product.AcquireType == 0, "null", product.AcquireType)), ", "), " manufacture_type = "), Interaction.IIf(product.ManufactureType == 0, "null", product.ManufactureType)), ", "), " purchase_type = "), product.PurchaseType), ", "), " packaging_code_id = "), Interaction.IIf(product.PackagingCodeId == 0, "null", product.PackagingCodeId)), ", "), " age_groups_id = "), Interaction.IIf(product.AgeGroupsID == 0, "null", product.AgeGroupsID)), ", "), " status = "), product.Status), ", "), " number_of_pieces = "), product.NumberOfPieces), ", "), " creation_date = '"), Strings.Format(product.CreationDate, "yyyy-mm-dd hh:mm:ss")), "', "), " subcategory_id = "), Interaction.IIf(product.SubCategoryID == 0, "null", product.SubCategoryID)), ", "), " pur_con_factor = "), product.PurConFactor), ", "), " vat = "), product.VAT), ", "), " vat_type = '"), product.VATType), "',"), " editedby = "), product.EditedBy), ","), " editeddate  = '"), product.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "' "), " ,iswebitem = '"), product.isWebItem), "' "), " where product_id  = "), num3), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
						product.ActivityLog.SQLType = "UPDATE";
						product.ActivityLog.TableName = "tblDefProducts";
						product.ActivityLog.SQL = strSql;
						product.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(product.ActivityLog, trans);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsAssortment"], true, TextCompare: false))
					{
						if (num == 0)
						{
							strSql = " INSERT INTO [tblDefSizes] ([line_item_id],[field_name],[field_code]) VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["SizeName"].ToString().Trim().Replace("'", "''") + "', N'" + row["SizeCode"].ToString().Trim().Replace("'", "''")
								.PadLeft(3, '0') + "')  Select Ident_Current('tblDefSizes')";
							num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
							strSql = " INSERT INTO [tblDefSizes] (size_id, [line_item_id],[field_name],[field_code]) VALUES (" + Conversions.ToString(num) + " ,  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["SizeName"].ToString().Trim().Replace("'", "''") + "', N'" + row["SizeCode"].ToString().Trim().Replace("'", "''")
								.PadLeft(3, '0') + "') ";
							activityLog.TableName = "tblDefSizes";
							activityLog.SQLType = "INSERT";
							activityLog.ShopID = 0;
							activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							activityLog.SQL = strSql;
							activityLog.Source = "SAP Integration";
							UtilityDAL.BuildSQLLog(activityLog, trans);
							strSql = " insert into tbldefsizes (size_id, line_item_id,field_name,field_code,candela_client_id) values (" + Conversions.ToString(num) + " ,  " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["SizeName"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["SizeCode"].ToString().Trim().Replace("'", "\\'")
								.PadLeft(3, '0') + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
							activityLog.TableName = "tblDefSizes";
							activityLog.SQLType = "INSERT";
							activityLog.ShopID = 0;
							activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							activityLog.SQL = strSql;
							activityLog.Source = "SAP Integration";
							UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
						}
						if (num2 == 0)
						{
							strSql = " INSERT INTO [tblDefCombinitions] ([line_item_id],[field_name],[field_code]) VALUES ( " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ColorName"].ToString().Trim().Replace("'", "''") + "', N'" + row["ColorCode"].ToString().Trim().Replace("'", "''")
								.PadLeft(3, '0') + "')  Select Ident_Current('[tblDefCombinitions]')";
							num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
							strSql = " INSERT INTO [tblDefCombinitions] (combinition_ID, [line_item_id],[field_name],[field_code]) VALUES (" + Conversions.ToString(num2) + " , " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ColorName"].ToString().Trim().Replace("'", "''") + "', N'" + row["ColorCode"].ToString().Trim().Replace("'", "''")
								.PadLeft(3, '0') + "') ";
							activityLog.TableName = "tblDefCombinitions";
							activityLog.SQLType = "INSERT";
							activityLog.ShopID = 0;
							activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							activityLog.SQL = strSql;
							activityLog.Source = "SAP Integration";
							UtilityDAL.BuildSQLLog(activityLog, trans);
							strSql = " insert into tbldefcombinitions (combinition_id, line_item_id,field_name,field_code,candela_client_id) values (" + Conversions.ToString(num2) + " , " + Conversions.ToString(lineItem.LineItemID) + ", N'" + row["ColorName"].ToString().Trim().Replace("'", "\\'") + "', N'" + row["ColorCode"].ToString().Trim().Replace("'", "\\'")
								.PadLeft(3, '0') + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
							activityLog.TableName = "tblDefCombinitions";
							activityLog.SQLType = "INSERT";
							activityLog.ShopID = 0;
							activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							activityLog.SQL = strSql;
							UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
						}
						proDefineDefaultSizeColor(num3, trans, Conversion.Val(product.Price), row["AlterNateBarcode1"].ToString().Trim(), num, num2, row["AlterNateBarcode2"].ToString().Trim(), row["AlterNateBarcode3"].ToString().Trim(), row["AlterNateBarcode4"].ToString().Trim(), row["AlterNateBarcode5"].ToString().Trim(), Conversion.Val(product.AverageCost), lineItem.LineItemID);
					}
				}
				new SAPIntegrationDAL().UpdateSyncTime("Products", trans, UseCurrentDate: true, DateTime.MinValue);
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				throw ex10;
			}
		}
	}

	public bool ChangeProductCostPrice(DataTable dt, SqlTransaction trans)
	{
		try
		{
			int num = 0;
			string text = "";
			foreach (DataRow row in dt.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("([Product ID] <> 0 AND [Product Code] = '", row["SKUCode"]), "')")));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				if (dataTable.Rows.Count > 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblProductItem SET Avg_Cost_Price = ", row["CostPrice"]), " WHERE Product_Item_ID = "), dataTable.Rows[0]["Product Item Id"]));
					string commandText = text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblProductItem";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(activityLog, trans);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblproductitem set avg_cost_price = ", row["CostPrice"]), " where product_item_id = "), dataTable.Rows[0]["Product Item Id"]), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblProductItem";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					continue;
				}
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SKU Code [ ", row["SKUCode"]), " ] does not exist")));
			}
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public bool ChangeProductRetailPrice(DataTable dt, SqlTransaction trans)
	{
		try
		{
			int num = 0;
			string text = "";
			foreach (DataRow row in dt.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("([Product ID] <> 0 AND [Product Code] = '", row["SKUCode"]), "')")));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				if (dataTable.Rows.Count > 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefProductPrice set product_price = ", row["RetailPrice"]), ",syncdate=getdate() where product_item_id = "), dataTable.Rows[0]["Product Item Id"]), " and end_date is NULL"));
					string commandText = text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblDefProductPrice";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(activityLog, trans);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefProductPrice set product_price = ", row["RetailPrice"]), " where product_item_id = "), dataTable.Rows[0]["Product Item Id"]), " and end_date is NULL and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblDefProductPrice";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					continue;
				}
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SKU Code [ ", row["SKUCode"]), " ] does not exist")));
			}
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public void ImportCostPriceChangesFromOracle(string DocType)
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					grpStatus.Text = "Importing Cost Price Changes";
					ProgressBar.Value += 2;
					Application.DoEvents();
				}
				text = "";
				fileType = DocType;
				action = "Read";
				status = "Error";
				direction = "In";
				string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'IN'";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
					}
					sqlTransaction.Rollback();
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				string text2 = SAPDal.GetLastSyncDate(DocType).ToString("dd-MMM-yyyy HH:mm:ss");
				OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
				oracleConnection.Open();
				OracleDataAdapter oracleDataAdapter = new OracleDataAdapter("select  SKUCODE,ROUND(COSTPRICE,3) As COSTPRICE,MODIFYDATE,INVENTORY_ITEM_ID from tblImportProd_Cost  where MODIFYDATE > to_date('" + text2 + "' , 'dd-mon-yyyy hh24:mi:ss')", oracleConnection);
				DataTable dataTable = new DataTable();
				oracleDataAdapter.Fill(dataTable);
				oracleConnection.Close();
				if (dataTable.Rows.Count == 0)
				{
					sqlTransaction.Commit();
					ProgressBar.Value = 36;
					Application.DoEvents();
					return;
				}
				text = DocType + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				int num = SAPDal.InsertFileReference(sqlTransaction, text, DocType, "In");
				dataTable.Columns.Add("ImportDate", typeof(DateTime), "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
				dataTable.Columns.Add("DocType", typeof(string), "'" + DocType + "'");
				Cursor = Cursors.WaitCursor;
				using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
				{
					sqlBulkCopy.DestinationTableName = "dbo.tblSAPCostPrice";
					sqlBulkCopy.ColumnMappings.Add("SKUCODE", "SKUCode");
					sqlBulkCopy.ColumnMappings.Add("CostPrice", "CostPrice");
					sqlBulkCopy.ColumnMappings.Add("MODIFYDATE", "ModifyDate");
					sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
					sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
					sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
					sqlBulkCopy.WriteToServer(dataTable);
				}
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime(DocType, sqlTransaction, UseCurrentDate: false, Conversions.ToDate(dataTable.Compute("MAX(ModifyDate)", "")));
				}
				string strSql2 = " select * from tblSAPCostPrice Where FileName='" + text + "'";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, sqlTransaction);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					ProgressBar.Value += 5;
					ChangeProductCostPrice(dataTable2, sqlTransaction);
				}
				ProgressBar.Value = 36;
				Application.DoEvents();
				sqlTransaction.Commit();
				sqlTransaction = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
				}
				throw new Exception("Error while importing Cost Price Changes '" + text + "'. See Details " + ex2.Message);
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public void ImportRetailPriceChangesFromOracle(string DocType)
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					grpStatus.Text = "Importing Retail Price Changes";
					ProgressBar.Value += 2;
					Application.DoEvents();
				}
				text = "";
				fileType = DocType;
				action = "Read";
				status = "Error";
				direction = "In";
				string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'IN'";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
					}
					sqlTransaction.Rollback();
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				string text2 = SAPDal.GetLastSyncDate(DocType).ToString("dd-MMM-yyyy HH:mm:ss");
				OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
				oracleConnection.Open();
				OracleDataAdapter oracleDataAdapter = new OracleDataAdapter("select  * from tblImportProd_Retail  where MODIFYDATE > to_date('" + text2 + "' , 'dd-mon-yyyy hh24:mi:ss')", oracleConnection);
				DataTable dataTable = new DataTable();
				oracleDataAdapter.Fill(dataTable);
				oracleConnection.Close();
				if (dataTable.Rows.Count == 0)
				{
					sqlTransaction.Commit();
					ProgressBar.Value = 52;
					Application.DoEvents();
					Application.DoEvents();
					return;
				}
				text = DocType + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				int num = SAPDal.InsertFileReference(sqlTransaction, text, DocType, "In");
				dataTable.Columns.Add("ImportDate", typeof(DateTime), "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
				dataTable.Columns.Add("DocType", typeof(string), "'" + DocType + "'");
				Cursor = Cursors.WaitCursor;
				using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
				{
					sqlBulkCopy.DestinationTableName = "dbo.tblSAPRetailPrice";
					sqlBulkCopy.ColumnMappings.Add("SKUCODE", "SKUCode");
					sqlBulkCopy.ColumnMappings.Add("RETAILPRICE", "RetailPrice");
					sqlBulkCopy.ColumnMappings.Add("MODIFYDATE", "ModifyDate");
					sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
					sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
					sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
					sqlBulkCopy.WriteToServer(dataTable);
				}
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime(DocType, sqlTransaction, UseCurrentDate: false, Conversions.ToDate(dataTable.Compute("MAX(MODIFYDATE)", "")));
				}
				string strSql2 = " select * from tblSAPRetailPrice Where FileName='" + text + "'";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, sqlTransaction);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					ProgressBar.Value += 5;
					ChangeProductRetailPrice(dataTable2, sqlTransaction);
				}
				ProgressBar.Value = 52;
				Application.DoEvents();
				Application.DoEvents();
				sqlTransaction.Commit();
				sqlTransaction = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
				}
				throw new Exception("Error while importing Retail Price Changes '" + text + "'. See Details " + ex2.Message);
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public void ImportChangesofAttributes(string DocType)
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					grpStatus.Text = "Importing Changes of Attributes";
					ProgressBar.Value += 2;
					Application.DoEvents();
					Application.DoEvents();
				}
				text = "";
				fileType = DocType;
				action = "Read";
				status = "Error";
				direction = "In";
				string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'IN'";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
					{
						Cursor = Cursors.Default;
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
					}
					sqlTransaction.Rollback();
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				string text2 = SAPDal.GetLastSyncDate(DocType).ToString("dd-MMM-yyyy HH:mm:ss");
				OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
				oracleConnection.Open();
				OracleDataAdapter oracleDataAdapter = new OracleDataAdapter("select  * from TBLBULKUPDATE  where LAST_MODIFIED_DATE > to_date('" + text2 + "' , 'dd-mon-yyyy hh24:mi:ss')", oracleConnection);
				DataTable dataTable = new DataTable();
				oracleDataAdapter.Fill(dataTable);
				oracleConnection.Close();
				if (dataTable.Rows.Count == 0)
				{
					sqlTransaction.Commit();
					ProgressBar.Value = 68;
					Application.DoEvents();
					Application.DoEvents();
					return;
				}
				text = DocType + DateAndTime.Now.ToString("yyyyMMddHHmmss");
				int num = SAPDal.InsertFileReference(sqlTransaction, text, DocType, "In");
				dataTable.Columns.Add("ImportDate", typeof(DateTime), "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
				dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
				dataTable.Columns.Add("DocType", typeof(string), "'" + DocType + "'");
				Cursor = Cursors.WaitCursor;
				using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
				{
					sqlBulkCopy.DestinationTableName = "dbo.tblSAPAttributesChanges";
					sqlBulkCopy.ColumnMappings.Add("PARENT_CODE", "ParentCode");
					sqlBulkCopy.ColumnMappings.Add("DB_TABLE_COLUMN_NAME", "AttributeName");
					sqlBulkCopy.ColumnMappings.Add("EXISTING_VALUE", "ExistingValue");
					sqlBulkCopy.ColumnMappings.Add("NEW_VALUE", "NewValue");
					sqlBulkCopy.ColumnMappings.Add("LAST_MODIFIED_DATE", "ModifyDate");
					sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
					sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
					sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
					sqlBulkCopy.WriteToServer(dataTable);
				}
				if (dataTable.Rows.Count > 0)
				{
					new SAPIntegrationDAL().UpdateSyncTime(DocType, sqlTransaction, UseCurrentDate: false, Conversions.ToDate(dataTable.Compute("MAX(LAST_MODIFIED_DATE)", "")));
				}
				string strSql2 = " select * from tblSAPAttributesChanges Where FileName='" + text + "'";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2, sqlTransaction);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					ProgressBar.Value += 5;
					ChangeAttributes(dataTable2, sqlTransaction);
				}
				ProgressBar.Value = 68;
				Application.DoEvents();
				sqlTransaction.Commit();
				sqlTransaction = null;
				ModUtlGlobalFunctions.AddLineItemListToHashTable();
				ModUtlGlobalFunctions.AddProductGroupListToHashTable();
				ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
				ModUtlGlobalFunctions.AddCategoryListToHashTable();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
				}
				throw new Exception("Error while importing Attributes Changes '" + text + "'. See Details " + ex2.Message);
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool ChangeAttributes(DataTable dt, SqlTransaction trans)
	{
		try
		{
			int num = 0;
			string text = "";
			if (IsValidate(dt, "Attributes"))
			{
				DataTable dataTable = new DataTable();
				ActivityLog activityLog = new ActivityLog();
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
				foreach (DataRow row in dt.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "CATEGORY", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute category");
						}
						DataRow[] array = dataTable.Select("[product Code] = '" + row["ParentCode"].ToString().Trim() + "' ");
						if (array.Length == 0)
						{
							throw new Exception(" Line Item [ " + row["ParentCode"].ToString().Trim() + " ] does not exist against attribute [ " + row["AttributeName"].ToString().Trim() + " ]");
						}
						DataRow[] array2 = dataTable2.Select("[Category Name] = '" + row["ExistingValue"].ToString().Trim() + "' and [Line Item ID] = " + array[0]["Line Item ID"].ToString().Trim());
						if (array2.Length == 0)
						{
							throw new Exception("Category [ " + row["ExistingValue"].ToString().Trim() + " ] does not exist against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						DataRow[] array3 = dataTable2.Select("[Category Name] = '" + row["NewValue"].ToString().Trim() + "' and [Line Item ID] = " + array[0]["Line Item ID"].ToString().Trim());
						if (array3.Length != 0)
						{
							throw new Exception("Category [ " + row["NewValue"].ToString().Trim() + " ] already exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefCategory set field_name = '" + row["NewValue"].ToString().Trim().Replace("'", "''"), "', field_code = '"), row["NewValue"].ToString().Trim().Replace("'", "''")), "',EditedBy= "), Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID)), ", EditedDate= GetDate() where category_id = "), array2[0]["category id"]));
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						activityLog.TableName = "tblDefCategory";
						activityLog.SQLType = "Update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("update tbldefcategory set field_name = '" + row["NewValue"].ToString().Trim().Replace("'", "\\'"), "', field_code = '"), row["NewValue"].ToString().Trim().Replace("'", "\\'")), "' where category_id = "), array2[0]["category id"]), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
						activityLog.TableName = "tbldefcategory";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "SUBCATEGORY", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute subcategory");
						}
						string[] array4 = (string[])NewLateBinding.LateGet(row["ParentCode"], null, "Split", new object[1] { "-" }, null, null, null);
						if (array4.Length < 2)
						{
							throw new Exception(" Parent Code field does not have valid data against subcategory [ " + row["ExistingValue"].ToString().Trim() + " ]");
						}
						DataRow[] array5 = dataTable.Select("[product Code] = '" + array4[0].ToString().Trim() + "' ");
						if (array5.Length == 0)
						{
							throw new Exception("Line Item [ " + array4[0].ToString().Trim() + " ] does not exist against attribute [ " + row["AttributeName"].ToString().Trim() + " ]");
						}
						DataRow[] array6 = dataTable2.Select("[Category Name] = '" + array4[1].ToString().Trim() + "' and [Line Item ID] = " + array5[0]["Line Item ID"].ToString().Trim());
						if (array6.Length == 0)
						{
							throw new Exception("Category [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists against Line Item [ " + array4[0].ToString().Trim() + " ], error occur while processing attribute subcategory [ " + row["ExistingValue"].ToString().Trim() + " ]");
						}
						DataTable dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()]).Copy();
						DataRow[] array7 = dataTable3.Select("[SubCategory Name] = '" + row["ExistingValue"].ToString().Trim() + "' and [Category ID] = " + array6[0]["Category ID"].ToString().Trim());
						if (array7.Length == 0)
						{
							throw new Exception("Sub Category [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists against Category [ " + array4[1].ToString().Trim() + " ]");
						}
						DataRow[] array8 = dataTable3.Select("[SubCategory Name] = '" + row["NewValue"].ToString().Trim() + "' and [Category ID] = " + array6[0]["Category ID"].ToString().Trim());
						if (array8.Length != 0)
						{
							throw new Exception("Sub Category [ " + row["NewValue"].ToString().Trim() + " ] already exists against Category [ " + array4[1].ToString().Trim() + " ]");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefDefects set field_name = '" + row["NewValue"].ToString().Trim().Replace("'", "''"), "' , field_code = '"), row["NewValue"].ToString().Trim().Replace("'", "''")), "',EditedBy= "), Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID)), ", EditedDate= GetDate() where  defect_id = "), array7[0]["SubCategory ID"]));
						string commandText2 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
						activityLog.TableName = "tbldefdefects";
						activityLog.SQLType = "Update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("update tblDefDefects set field_name = '" + row["NewValue"].ToString().Trim().Replace("'", "\\'"), "' , field_code = '"), row["NewValue"].ToString().Trim().Replace("'", "\\'")), "' where  defect_id = "), array7[0]["SubCategory ID"]), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
						activityLog.TableName = "tblDefDefects";
						activityLog.SQLType = "Update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "LINE_ITEM_DESC", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute Line item");
						}
						DataRow[] array9 = dataTable.Select("[product Code] = '" + row["ParentCode"].ToString().Trim() + "' ");
						if (array9.Length == 0)
						{
							throw new Exception(" Line Item [ " + row["ParentCode"].ToString().Trim() + " ] does not exist against attribute [ " + row["AttributeName"].ToString().Trim() + " ]");
						}
						DataRow[] array10 = dataTable.Select("[Line Item Name] = '" + row["NewValue"].ToString().Trim() + "' ");
						if (array10.Length != 0)
						{
							throw new Exception(" Line Item description [ " + row["NewValue"].ToString().Trim() + " ] already exists");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblDefLineItems SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE line_item_id = "), array9[0]["Line Item ID"].ToString().Trim()));
						string commandText3 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
						activityLog.TableName = "tblDefLineItems";
						activityLog.SQLType = "Update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldeflineitems set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where line_item_id = "), array9[0]["Line Item ID"].ToString().Trim()), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
						activityLog.TableName = "tblDefLineItems";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTGROUP", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute product group");
						}
						DataRow[] array11 = dataTable.Select("[product Code] = '" + row["ParentCode"].ToString().Trim() + "' ");
						if (array11.Length == 0)
						{
							throw new Exception(" Line Item [ " + row["ParentCode"].ToString().Trim() + " ] does not exist");
						}
						DataTable dataTable4 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
						DataRow[] array12 = dataTable4.Select("[Product Group Name] = '" + row["ExistingValue"].ToString().Trim() + "' and [Line Item ID] = " + array11[0]["Line Item ID"].ToString().Trim());
						if (array12.Length == 0)
						{
							throw new Exception("Product Group [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						DataRow[] array13 = dataTable4.Select("[Product Group Name] = '" + row["NewValue"].ToString().Trim() + "' and [Line Item ID] = " + array11[0]["Line Item ID"].ToString().Trim());
						if (array13.Length != 0)
						{
							throw new Exception("Product Group [ " + row["NewValue"].ToString().Trim() + " ] already exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblDefProductGroups SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE product_group_id = "), array12[0]["Product Group ID"]));
						string commandText4 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
						activityLog.TableName = "tblDefProductGroups";
						activityLog.SQLType = "Update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefproductgroups set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " editedby= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " editeddate= now() "), " where product_group_id = "), array12[0]["Product Group ID"]), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
						activityLog.TableName = "tbldefproductgroups";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTVARIABLE1", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute ProductVariable1");
						}
						DataRow[] array14 = dataTable.Select("[product Code] = '" + row["ParentCode"].ToString().Trim() + "' ");
						if (array14.Length == 0)
						{
							throw new Exception("Line Item [ " + row["ParentCode"].ToString().Trim() + " ] does not exist against attribute [ " + row["AttributeName"].ToString().Trim() + " ]");
						}
						text = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + array14[0]["Line Item ID"].ToString().Trim() + "";
						DataRow dataRow2 = ReturnDataRow(text, trans);
						if (dataRow2 == null)
						{
							throw new Exception("ProductVariable1 [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + array14[0]["Line Item ID"].ToString().Trim() + "";
						DataRow dataRow3 = ReturnDataRow(text, trans);
						if (dataRow3 != null)
						{
							throw new Exception("ProductVariable1 [ " + row["NewValue"].ToString().Trim() + " ] already exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE TblDefAgeGroups SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE Age_Group_Id = "), dataRow2["age_group_id"]));
						string commandText5 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "TblDefAgeGroups";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefagegroups set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and age_group_id = "), dataRow2["age_group_id"]));
						activityLog.TableName = "tbldefagegroups";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTVARIABLE2", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["ParentCode"].ToString().Trim(), string.Empty, TextCompare: false) == 0)
						{
							throw new Exception("Parent Code field can't be empty against attribute ProductVariable1");
						}
						DataRow[] array15 = dataTable.Select("[product Code] = '" + row["ParentCode"].ToString().Trim() + "' ");
						if (array15.Length == 0)
						{
							throw new Exception("Line Item [ " + row["ParentCode"].ToString().Trim() + " ] does not exist against attribute [ " + row["AttributeName"].ToString().Trim() + " ]");
						}
						text = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + array15[0]["Line Item ID"].ToString().Trim() + "";
						DataRow dataRow4 = ReturnDataRow(text, trans);
						if (dataRow4 == null)
						{
							throw new Exception("ProductVariable2 [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "'  and line_item_id =" + array15[0]["Line Item ID"].ToString().Trim() + "";
						DataRow dataRow5 = ReturnDataRow(text, trans);
						if (dataRow5 != null)
						{
							throw new Exception("ProductVariable2 [ " + row["NewValue"].ToString().Trim() + " ] already exists against Line Item [ " + row["ParentCode"].ToString().Trim() + " ]");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblDefPackagingCodes SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE packaging_code_id = "), dataRow4["packaging_code_id"]));
						string commandText6 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText6, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "tbldefpackagingcodes";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefpackagingcodes set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and packaging_code_id = "), dataRow4["packaging_code_id"]));
						activityLog.TableName = "tbldefpackagingcodes";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTVARIABLE3", TextCompare: false) == 0)
					{
						text = "Select  Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow6 = ReturnDataRow(text, trans);
						if (dataRow6 == null)
						{
							throw new Exception("ProductVariable3 [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select  Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow7 = ReturnDataRow(text, trans);
						if (dataRow7 != null)
						{
							throw new Exception("ProductVariable3 [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboProductLifeType SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE Product_Life_Type_ID = "), dataRow6["Product_Life_Type_ID"]));
						string commandText7 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText7, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "cboProductLifeType";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update cboProductLifeType set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and product_life_type_id = "), dataRow6["Product_Life_Type_ID"]));
						activityLog.TableName = "cboProductLifeType";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTVARIABLE4", TextCompare: false) == 0)
					{
						text = "Select  Product_Gender_ID  From cboProductGender Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow8 = ReturnDataRow(text, trans);
						if (dataRow8 == null)
						{
							throw new Exception("ProductVariable4 [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select  Product_Gender_ID  From cboProductGender Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow9 = ReturnDataRow(text, trans);
						if (dataRow9 != null)
						{
							throw new Exception("ProductVariable4 [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboProductGender SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE Product_Gender_ID = "), dataRow8["Product_Gender_ID"]));
						string commandText8 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText8, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "cboProductGender";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update cboProductGender set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and product_gender_id = "), dataRow8["Product_Gender_ID"]));
						activityLog.TableName = "cboProductGender";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PRODUCTVARIABLE5", TextCompare: false) == 0)
					{
						text = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow10 = ReturnDataRow(text, trans);
						if (dataRow10 == null)
						{
							throw new Exception("ProductVaraible5 [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow11 = ReturnDataRow(text, trans);
						if (dataRow11 != null)
						{
							throw new Exception("ProductVaraible5 [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblDefProductValueAdditionBy SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE Value_Addition_By_ID = "), dataRow10["Value_Addition_By_ID"]));
						string commandText9 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText9, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "tblDefProductValueAdditionBy";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefProductValueAdditionBy set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and value_addition_by_id = "), dataRow10["Value_Addition_By_ID"]));
						activityLog.TableName = "tblDefProductValueAdditionBy";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "CALSEASON", TextCompare: false) == 0)
					{
						text = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow12 = ReturnDataRow(text, trans);
						if (dataRow12 == null)
						{
							throw new Exception("Calendar season [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow13 = ReturnDataRow(text, trans);
						if (dataRow13 != null)
						{
							throw new Exception("Calendar season [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblDefCalendarSeasons SET  field_name = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " field_code = N'"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE calendar_season_id = "), dataRow12["calendar_season_id"]));
						string commandText10 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText10, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "tblDefCalendarSeasons";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefCalendarSeasons set  field_name = '", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " field_code = '"), NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "\\'" }, null, null, null)), "', "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and calendar_season_id = "), dataRow12["calendar_season_id"]));
						activityLog.TableName = "tblDefCalendarSeasons";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "ACQUIRETYPE", TextCompare: false) == 0)
					{
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow14 = ReturnDataRow(text, trans);
						if (dataRow14 == null)
						{
							throw new Exception("Acquire Type [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow15 = ReturnDataRow(text, trans);
						if (dataRow15 != null)
						{
							throw new Exception("Acquire Type [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  ENGL_US = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), dataRow14["cboID"]), " AND "), " CboTableName = '"), "cboProductAcquireType".Replace("'", "''")), "'"));
						string commandText11 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText11, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "cboTableCollection";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  engl_us = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " editedby= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " editeddate= GetDate() "), " WHERE cboid = "), dataRow14["cboID"]), " AND "), " cbotablename = '"), "cboProductAcquireType".Replace("'", "''")), "' and candela_client_id = "), global::Utility.Utility.gintWebStoreID), " "));
						activityLog.TableName = "cboTableCollection";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "PURCHASETYPE", TextCompare: false) == 0)
					{
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow16 = ReturnDataRow(text, trans);
						if (dataRow16 == null)
						{
							throw new Exception("Purchase Type [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow17 = ReturnDataRow(text, trans);
						if (dataRow17 != null)
						{
							throw new Exception("Purchase Type [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  ENGL_US = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), dataRow16["cboID"]), " AND "), " CboTableName = 'cboProductPurchaseType'"));
						string commandText12 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText12, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "cboTableCollection";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  engl_us = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " editedby= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " editeddate= GetDate() "), " WHERE cboid = "), dataRow16["cboID"]), " AND "), " CboTableName = 'cboProductPurchaseType' and candela_client_id = "), global::Utility.Utility.gintWebStoreID), "  "));
						activityLog.TableName = "cboTableCollection";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
					else
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["AttributeName"].ToString().Trim().ToUpper(), "MANUFACTURETYPE", TextCompare: false) != 0)
						{
							throw new Exception("Attribute name is not invalid");
						}
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["ExistingValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow18 = ReturnDataRow(text, trans);
						if (dataRow18 == null)
						{
							throw new Exception("Manufactured Type [ " + row["ExistingValue"].ToString().Trim() + " ] does not exists ");
						}
						text = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " =N'" + row["NewValue"].ToString().Trim().Replace("'", "''") + "' ";
						DataRow dataRow19 = ReturnDataRow(text, trans);
						if (dataRow19 != null)
						{
							throw new Exception("Manufactured Type [ " + row["NewValue"].ToString().Trim() + " ] already exists ");
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  ENGL_US = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " EditedBy= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), dataRow18["cboID"]), " AND "), " CboTableName = 'cboProductManufacturedBy' "));
						string commandText13 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText13, null, ref RecrodAffected));
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "cboTableCollection";
						activityLog.SQL = text;
						activityLog.ShopID = -1;
						activityLog.Source = "SAP Integration";
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE cboTableCollection SET  engl_us = N'", NewLateBinding.LateGet(NewLateBinding.LateGet(row["NewValue"], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " editedby= "), ModUtlVariables.gObjUserInfo.UserID), ", "), " editeddate= GetDate() "), " where cboid = "), dataRow18["cboID"]), " AND "), " cbotablename = 'cboProductManufacturedBy' and candela_client_id = "), global::Utility.Utility.gintWebStoreID), " "));
						activityLog.TableName = "cboTableCollection";
						activityLog.SQLType = "update";
						activityLog.ShopID = 0;
						activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
					}
				}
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
		}
		bool result = default(bool);
		return result;
	}

	public void ImportGRNFromOracle(string DocType)
	{
		string text = string.Empty;
		string fileType = string.Empty;
		string action = string.Empty;
		string status = string.Empty;
		string direction = string.Empty;
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "GR", TextCompare: false) == 0)
				{
					grpStatus.Text = "Importing GRN";
				}
				else
				{
					grpStatus.Text = "Importing GRR";
				}
				ProgressBar.Value = checked(ProgressBar.Value + 1);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
			}
			text = "";
			fileType = DocType;
			action = "Read";
			status = "Error";
			direction = "In";
			string strSql = " select FileName , FileType , Action , Error_Description  from  tblSAPErrorLog where isnull(Error_Status,'') = 'Error' and direction = 'IN'";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql, sqlTransaction);
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CalledFrom, "Manual", TextCompare: false) == 0)
				{
					Cursor = Cursors.Default;
					throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
				}
				sqlTransaction.Rollback();
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("There are some pending errors in the integration process. Please resolve them first to proceed further. See further Detail : (File Name: ", dataRow["FileName"]), ") ; (File Type : "), dataRow["FileType"]), ") ; (Error Detail : "), dataRow["Error_Description"].ToString().Trim()), " )")));
			}
			string text2 = SAPDal.GetLastSyncDate(DocType).ToString("dd-MMM-yyyy HH:mm:ss");
			OracleConnection oracleConnection = new OracleConnection(GetOracleConSTR());
			oracleConnection.Open();
			OracleDataAdapter oracleDataAdapter = new OracleDataAdapter("select  Inv.* from XX_CANDELA_GRN_INT Inv where Inv.Creation_Date >  to_date('" + text2 + "' , 'dd-mon-yyyy hh24:mi:ss') and Inv.DocType = '" + DocType + "'  ", oracleConnection);
			DataTable dataTable = new DataTable();
			oracleDataAdapter.Fill(dataTable);
			oracleConnection.Close();
			if (dataTable.Rows.Count == 0)
			{
				sqlTransaction.Commit();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "GR", TextCompare: false) == 0)
				{
					ProgressBar.Value = 84;
				}
				else
				{
					ProgressBar.Value = 100;
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				return;
			}
			text = DocType + DateAndTime.Now.ToString("yyyyMMddHHmmss");
			int num = SAPDal.InsertFileReference(sqlTransaction, text, DocType, "In");
			dataTable.Columns.Add("ImportDate", typeof(DateTime), "'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
			dataTable.Columns.Add("FileID", typeof(int), Conversions.ToString(num));
			dataTable.Columns.Add("FileName", typeof(string), "'" + text + "'");
			dataTable.Columns.Add("DocType", typeof(string), "'" + DocType + "'");
			dataTable.Columns.Add("isExecuted", typeof(int), Conversions.ToString(0));
			Cursor = Cursors.WaitCursor;
			if (dataTable.Rows[0]["ReferenceNumber"].ToString().Trim().Length > 25)
			{
				throw new Exception("Invoice No. length should be less than or equal to 25 characters.");
			}
			using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.TableLock, sqlTransaction))
			{
				sqlBulkCopy.DestinationTableName = "dbo.tblSAPGRN";
				sqlBulkCopy.ColumnMappings.Add("ReferenceNumber", "ReferenceNumber");
				sqlBulkCopy.ColumnMappings.Add("ProductCode", "ProductCode");
				sqlBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
				sqlBulkCopy.ColumnMappings.Add("Rate", "Rate");
				sqlBulkCopy.ColumnMappings.Add("TransactionTime", "Date");
				sqlBulkCopy.ColumnMappings.Add("FileName", "FileName");
				sqlBulkCopy.ColumnMappings.Add("FileID", "FileID");
				sqlBulkCopy.ColumnMappings.Add("DocType", "DocType");
				sqlBulkCopy.ColumnMappings.Add("ShopCode", "Shop_code");
				sqlBulkCopy.ColumnMappings.Add("isExecuted", "isExecuted");
				sqlBulkCopy.ColumnMappings.Add("ImportDate", "ImportDate");
				sqlBulkCopy.ColumnMappings.Add("Comments", "Comments");
				sqlBulkCopy.WriteToServer(dataTable);
			}
			if (dataTable.Rows.Count > 0)
			{
				new SAPIntegrationDAL().UpdateSyncTime(DocType, sqlTransaction, UseCurrentDate: false, Conversions.ToDate(dataTable.Compute("MAX(Creation_Date)", "")));
			}
			strSql = "SELECT Date,ReferenceNumber,ProductCode,Quantity,Rate,ImportDate,FileID,FileName,DocType,Shop_code, Quantity * Rate as [NetRate], isExecuted,Comments  FROM tblSAPGRN where isExecuted = 0 and DocType = '" + DocType + "'";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql, sqlTransaction);
			DataView dataView = new DataView(dataTable2);
			DataTable dataTable3 = dataView.ToTable(true, "ReferenceNumber", "Shop_code");
			DataTable dataTable4 = null;
			int num2 = 0;
			foreach (DataRow row in dataTable3.Rows)
			{
				dataTable4 = null;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select shop_id from tbldefshops where shop_code = '", row["Shop_code"]), "' and IsReplecatedShop = 0 "));
				num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null)));
				if (num2 > 0)
				{
					dataTable4 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ReferenceNumber= '", row["ReferenceNumber"]), "' ")), "").CopyToDataTable();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "GR", TextCompare: false) == 0)
					{
						InsertGRN(dataTable4, sqlTransaction, num2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "RV", TextCompare: false) == 0)
					{
						InsertGRR(dataTable4, sqlTransaction, num2);
					}
					continue;
				}
				sqlTransaction.Rollback();
				throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop ", row["Shop_code"]), " is not defined or its a replicated shop.")));
			}
			strSql = " update tblSAPGRN set isExecuted = 1 where isExecuted = 0 and DocType = '" + DocType + "'";
			SqlTransaction trans = sqlTransaction;
			string commandText = strSql;
			long RecrodAffected = 0L;
			int num3 = 0 - (SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected) ? 1 : 0);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "GR", TextCompare: false) == 0)
			{
				ProgressBar.Value = 84;
			}
			else
			{
				ProgressBar.Value = 100;
			}
			Application.DoEvents();
			Application.DoEvents();
			sqlTransaction.Commit();
			sqlTransaction = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			try
			{
				sqlTransaction.Rollback();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				SAPDal.InsertFileReadError(text, fileType, action, status, ex2.Message, direction);
			}
			Cursor = Cursors.Default;
			throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Error while importing ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DocType, "GR", TextCompare: false) == 0, "GRN", "GRR")), "'"), text), "'. See Details "), ex2.Message)));
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void btnShopMapping_Click(object sender, EventArgs e)
	{
		frmShopMapping frmShopMapping2 = new frmShopMapping();
		frmShopMapping2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmShopMapping2, frmShopMapping2.Name);
		frmShopMapping2.ShowDialog();
	}
}
