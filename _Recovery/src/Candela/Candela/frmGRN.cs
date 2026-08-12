using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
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
public class frmGRN : Form, IGeneral, IReportsInterface, IDisposable
{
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

	private enum EnumDtlGrid
	{
		Transaction_Date,
		Product_Item_ID,
		product_id,
		Product_Code,
		Product_Name,
		Size,
		Combination,
		Unit,
		R_Price,
		QtyPerUnit,
		RP_Unit,
		GrossRate,
		Margin,
		Margin_Perc,
		DiscPercent,
		Disc_Amt,
		Total_Disc_Amt,
		STPercent,
		ST_Amt,
		Total_ST_Amt,
		N_Rate,
		Total_OtherExpance_PU,
		Net_Cost_PU,
		Order_Qty,
		Received_Qty,
		Bal_Qty,
		Pack_Qty,
		Total_Amount,
		Sampling,
		Scheme,
		FOC,
		Total_Qty,
		Cost_Price,
		Unit_Qty,
		Product_Batch_No,
		Expiry_Date,
		BatchDetail,
		RFIDDetail,
		isRFIDProduct,
		Comments,
		Delete,
		FOC_Qty,
		Product_Cost_Type,
		Tax_At_Retail_Price,
		Count
	}

	private enum EnumAllGrid
	{
		invoice_id,
		Invoice_No,
		Invoice_Date,
		Qty,
		shop_id,
		supplier_id,
		Invoice_Amount,
		Net_Amount,
		payment_mode,
		due_date,
		bill_no,
		bill_date,
		batch_no,
		adjustment_amount,
		supp_account_id,
		po_id,
		sales_tax,
		GRN_Comment,
		PO,
		transaction_type,
		LoadingExp,
		FreightExp,
		OtherExp,
		IsAssembly,
		IsProduction,
		SupplierName,
		ShowVoucher,
		UserType,
		GRN_Insertion_Date,
		GRN_LastUpdation_Date,
		AttachmentName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("pnlMain")]
	private Panel _pnlMain;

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

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("optCredit")]
	private RadioButton _optCredit;

	[AccessedThroughProperty("optCash")]
	private RadioButton _optCash;

	[AccessedThroughProperty("txtInvNo")]
	private TextBox _txtInvNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("dtpInvTo")]
	private DateTimePicker _dtpInvTo;

	[AccessedThroughProperty("dtpInvFrom")]
	private DateTimePicker _dtpInvFrom;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("chkLastClosing")]
	private CheckBox _chkLastClosing;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkShowAll")]
	private CheckBox _chkShowAll;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("chkPrintPrice")]
	private CheckBox _chkPrintPrice;

	[AccessedThroughProperty("chkPrintPreview")]
	private CheckBox _chkPrintPreview;

	[AccessedThroughProperty("btnGenerateBarcode")]
	private Button _btnGenerateBarcode;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnRates")]
	private Button _btnRates;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("UiCtrlSessions1")]
	private uiCtrlSessions _UiCtrlSessions1;

	[AccessedThroughProperty("btnAddProduct")]
	private Button _btnAddProduct;

	[AccessedThroughProperty("cboPO")]
	private MultiColumnCombo _cboPO;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblPO")]
	private Label _lblPO;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkFOC")]
	private CheckBox _chkFOC;

	[AccessedThroughProperty("chkPOHistory")]
	private CheckBox _chkPOHistory;

	[AccessedThroughProperty("chkConversionDetail")]
	private CheckBox _chkConversionDetail;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("rdoCredit")]
	private RadioButton _rdoCredit;

	[AccessedThroughProperty("rdoCash")]
	private RadioButton _rdoCash;

	[AccessedThroughProperty("dtpDueDate")]
	private DateTimePicker _dtpDueDate;

	[AccessedThroughProperty("dtpBillDate")]
	private DateTimePicker _dtpBillDate;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label101")]
	private Label _Label101;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtTotalAmount")]
	private TextBox _txtTotalAmount;

	[AccessedThroughProperty("txtSalesTax")]
	private TextBox _txtSalesTax;

	[AccessedThroughProperty("txtFreightExpense")]
	private TextBox _txtFreightExpense;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("txtSalesTaxPercent")]
	private TextBox _txtSalesTaxPercent;

	[AccessedThroughProperty("txtLoadingExpense")]
	private TextBox _txtLoadingExpense;

	[AccessedThroughProperty("txtAdjustmentAmount")]
	private TextBox _txtAdjustmentAmount;

	[AccessedThroughProperty("txtInvoiceAmount")]
	private TextBox _txtInvoiceAmount;

	[AccessedThroughProperty("txtOtherExpense")]
	private TextBox _txtOtherExpense;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("TabGRN")]
	private TabControl _TabGRN;

	[AccessedThroughProperty("rdbBoth")]
	private RadioButton _rdbBoth;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("ddlbarcodes")]
	private ComboBox _ddlbarcodes;

	[AccessedThroughProperty("txtBatchFrom")]
	private TextBox _txtBatchFrom;

	[AccessedThroughProperty("txtBatchTo")]
	private TextBox _txtBatchTo;

	[AccessedThroughProperty("btnHelpForKeys")]
	private Button _btnHelpForKeys;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

	[AccessedThroughProperty("chkSequance")]
	private CheckBox _chkSequance;

	[AccessedThroughProperty("btnClearQty")]
	private Button _btnClearQty;

	[AccessedThroughProperty("btnApplyDiscount")]
	private Button _btnApplyDiscount;

	[AccessedThroughProperty("btnApplySalesTax")]
	private Button _btnApplySalesTax;

	[AccessedThroughProperty("Retailprice_Panel")]
	private Panel _Retailprice_Panel;

	[AccessedThroughProperty("lbl_RetailPricePrecentage")]
	private Label _lbl_RetailPricePrecentage;

	[AccessedThroughProperty("txt_Percentage")]
	private TextBox _txt_Percentage;

	[AccessedThroughProperty("lbl_CurrentPrecentage")]
	private Label _lbl_CurrentPrecentage;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("grpHolding")]
	private GroupBox _grpHolding;

	[AccessedThroughProperty("btnHIRetrieve")]
	private Button _btnHIRetrieve;

	[AccessedThroughProperty("btnHold")]
	private Button _btnHold;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnReport")]
	private ToolStripMenuItem _btnReport;

	[AccessedThroughProperty("btnNewReport")]
	private ToolStripMenuItem _btnNewReport;

	[AccessedThroughProperty("btnReportNew")]
	private ToolStripMenuItem _btnReportNew;

	[AccessedThroughProperty("btnPrevCostReport")]
	private ToolStripMenuItem _btnPrevCostReport;

	[AccessedThroughProperty("btnReport3Inch")]
	private ToolStripMenuItem _btnReport3Inch;

	[AccessedThroughProperty("timerForHolding")]
	private System.Windows.Forms.Timer _timerForHolding;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("btnReportNewWitOutCost")]
	private ToolStripMenuItem _btnReportNewWitOutCost;

	[AccessedThroughProperty("chkGRNLastPosting")]
	private CheckBox _chkGRNLastPosting;

	[AccessedThroughProperty("btnApplyDiscountFinal")]
	private Button _btnApplyDiscountFinal;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtAdjustmentAmountFinal")]
	private TextBox _txtAdjustmentAmountFinal;

	[AccessedThroughProperty("rdoStandard")]
	private RadioButton _rdoStandard;

	[AccessedThroughProperty("rdoCustomTemp")]
	private RadioButton _rdoCustomTemp;

	[AccessedThroughProperty("PrintDocumentCustomTemp")]
	private PrintDocument _PrintDocumentCustomTemp;

	[AccessedThroughProperty("PrintPreviewDialogCustomTemp")]
	private PrintPreviewDialog _PrintPreviewDialogCustomTemp;

	[AccessedThroughProperty("btnAddSerializedInventory")]
	private Button _btnAddSerializedInventory;

	[AccessedThroughProperty("chkMargin")]
	private CheckBox _chkMargin;

	[AccessedThroughProperty("chkProductionGRN")]
	private CheckBox _chkProductionGRN;

	[AccessedThroughProperty("chkMaintainGridData")]
	private CheckBox _chkMaintainGridData;

	[AccessedThroughProperty("btnLandscapeWithAttr")]
	private ToolStripMenuItem _btnLandscapeWithAttr;

	[AccessedThroughProperty("btnGRNBatchWise")]
	private ToolStripMenuItem _btnGRNBatchWise;

	[AccessedThroughProperty("btnLoadFromRFID")]
	private Button _btnLoadFromRFID;

	[AccessedThroughProperty("btnCurrentRetail")]
	private Button _btnCurrentRetail;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnRacksReport")]
	private ToolStripMenuItem _btnRacksReport;

	[AccessedThroughProperty("LocationMapping")]
	private Button _LocationMapping;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnPO")]
	private ToolStripMenuItem _btnPO;

	[AccessedThroughProperty("btnGRNMatrix")]
	private ToolStripMenuItem _btnGRNMatrix;

	[AccessedThroughProperty("btnPR")]
	private ToolStripMenuItem _btnPR;

	[AccessedThroughProperty("btnGRNPosting")]
	private ToolStripMenuItem _btnGRNPosting;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnBarcode")]
	private ToolStripMenuItem _btnBarcode;

	[AccessedThroughProperty("btnSysConfig")]
	private ToolStripMenuItem _btnSysConfig;

	[AccessedThroughProperty("btnUser")]
	private ToolStripMenuItem _btnUser;

	[AccessedThroughProperty("btnGroupRight")]
	private ToolStripMenuItem _btnGroupRight;

	[AccessedThroughProperty("txtPurchaseTax")]
	private TextBox _txtPurchaseTax;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("rdoAdTaxVal")]
	private RadioButton _rdoAdTaxVal;

	[AccessedThroughProperty("rdoAdTaxPerc")]
	private RadioButton _rdoAdTaxPerc;

	[AccessedThroughProperty("lblAdvanceTaxConversion")]
	private Label _lblAdvanceTaxConversion;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	[AccessedThroughProperty("BrowseAttachment")]
	private Button _BrowseAttachment;

	[AccessedThroughProperty("OpenFileDialogAttachment")]
	private OpenFileDialog _OpenFileDialogAttachment;

	[AccessedThroughProperty("btnGRNBatchExpiry")]
	private ToolStripMenuItem _btnGRNBatchExpiry;

	[AccessedThroughProperty("rptWithDiscountInfo")]
	private ToolStripMenuItem _rptWithDiscountInfo;

	[AccessedThroughProperty("rptWithHoldingTaxInfo")]
	private ToolStripMenuItem _rptWithHoldingTaxInfo;

	private DataTable dtCopy;

	private NameValueCollection mobjControlList;

	private SupplierInvoice mobjModel;

	private int intPkId;

	private int Mode;

	private string strDeletedIds;

	private bool blnWeightedPrice;

	private bool blnEditablePrice;

	private bool blnShowProductExpiry;

	private bool EditableRateGRN;

	private bool blnIsEnblePurchaseAtReplicatedShop;

	private DataTable dtPO;

	private double OldTransQty;

	private double OldFOC;

	private DateTime PrevInvDate;

	private double dblSessionQty;

	private bool blnShowDuplicateMsg;

	private bool blnFromPO;

	private bool IsReplicated;

	private global::Utility.Utility.EnumDataMode LastMode;

	private string strPreviousMode;

	private bool datalogentry;

	private string usertype;

	private string CurrentFile;

	private string FilePath;

	private string shop_code;

	private int time;

	private bool temp;

	private string TempFileMaster;

	private string TempFileDetail;

	private bool blnRestrictProductBatchExpiryDate;

	private bool Basic;

	private string MyVersion;

	private frmSelectShopDialogBox objDialogBOx;

	private SMSConfigurationDAL objdall;

	private NameValueCollection updatedRetailValue;

	private DataTable dtTemplates;

	private BarcodeTemplateDesigner mNDBCtemplate;

	private int count;

	private int rowPrinting;

	private string strProductItemIds;

	private List<int> lstQty;

	private BarcodePrinting BP;

	private DataTable dtProducts;

	private string LoadedPoNum;

	private string LoadedPoId;

	private DataTable dtBatchDetail;

	private int intSupplierCreditDays;

	private DataTable dtRFIDs;

	private bool byPassRFIDRight;

	private bool isRFIDShop;

	private string AttachmentName;

	private string GRNHoldName;

	internal virtual Panel pnlMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlMain = value;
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
			EventHandler value2 = Button1_Click;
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

	internal virtual RadioButton optCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCredit = value;
		}
	}

	internal virtual RadioButton optCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCash = value;
		}
	}

	internal virtual TextBox txtInvNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvNo = value;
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

	internal virtual DateTimePicker dtpInvTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpInvTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpInvTo = value;
		}
	}

	internal virtual DateTimePicker dtpInvFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpInvFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpInvFrom = value;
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

	internal virtual CheckBox chkLastClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLastClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLastClosing_CheckedChanged;
			if (_chkLastClosing != null)
			{
				_chkLastClosing.CheckedChanged -= value2;
			}
			_chkLastClosing = value;
			if (_chkLastClosing != null)
			{
				_chkLastClosing.CheckedChanged += value2;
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
			EventHandler value2 = cboSupplierRecords_SelectedIndexChanged;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged -= value2;
			}
			_cboSupplierRecords = value;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged += value2;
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

	internal virtual CheckBox chkShowAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowAll = value;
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
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			EventHandler value4 = grdAllRecords_SelectionChanged;
			EventHandler value5 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
				_grdAllRecords.SelectionChanged -= value4;
				_grdAllRecords.DoubleClick -= value5;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.ColumnButtonClick += value3;
				_grdAllRecords.SelectionChanged += value4;
				_grdAllRecords.DoubleClick += value5;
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

	internal virtual CheckBox chkPrintPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintPrice = value;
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
			KeyEventHandler value2 = grdDtlRecords_KeyDown;
			UpdatingCellEventHandler value3 = grdDtlRecords_UpdatingCell;
			CancelEventHandler value4 = grdDtlRecords_DeletingRecords;
			ColumnActionEventHandler value5 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value6 = grdDtlRecords_CellUpdated;
			EventHandler value7 = grdDtlRecords_RowCountChanged;
			EventHandler value8 = grdDtlRecords_SelectionChanged;
			RowActionEventHandler value9 = grdDtlRecords_RowDoubleClick;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.KeyDown -= value2;
				_grdDtlRecords.UpdatingCell -= value3;
				_grdDtlRecords.DeletingRecords -= value4;
				_grdDtlRecords.ColumnButtonClick -= value5;
				_grdDtlRecords.CellUpdated -= value6;
				_grdDtlRecords.RowCountChanged -= value7;
				_grdDtlRecords.SelectionChanged -= value8;
				_grdDtlRecords.RowDoubleClick -= value9;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.KeyDown += value2;
				_grdDtlRecords.UpdatingCell += value3;
				_grdDtlRecords.DeletingRecords += value4;
				_grdDtlRecords.ColumnButtonClick += value5;
				_grdDtlRecords.CellUpdated += value6;
				_grdDtlRecords.RowCountChanged += value7;
				_grdDtlRecords.SelectionChanged += value8;
				_grdDtlRecords.RowDoubleClick += value9;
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

	internal virtual Button btnRates
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRates_Click;
			if (_btnRates != null)
			{
				_btnRates.Click -= value2;
			}
			_btnRates = value;
			if (_btnRates != null)
			{
				_btnRates.Click += value2;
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

	internal virtual uiCtrlSessions UiCtrlSessions1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlSessions1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlSessions.UpdateData obj = UiCtrlSessions1_GetUpdatedData;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData -= obj;
			}
			_UiCtrlSessions1 = value;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData += obj;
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
			EventHandler value2 = cboPO_LostFocus;
			if (_cboPO != null)
			{
				_cboPO.LostFocus -= value2;
			}
			_cboPO = value;
			if (_cboPO != null)
			{
				_cboPO.LostFocus += value2;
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

	internal virtual CheckBox chkDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDiscount_CheckedChanged;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged -= value2;
			}
			_chkDiscount = value;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged += value2;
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

	internal virtual CheckBox chkPOHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPOHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPOHistory_CheckedChanged;
			if (_chkPOHistory != null)
			{
				_chkPOHistory.CheckedChanged -= value2;
			}
			_chkPOHistory = value;
			if (_chkPOHistory != null)
			{
				_chkPOHistory.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkConversionDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkConversionDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkConversionDetail_CheckedChanged;
			if (_chkConversionDetail != null)
			{
				_chkConversionDetail.CheckedChanged -= value2;
			}
			_chkConversionDetail = value;
			if (_chkConversionDetail != null)
			{
				_chkConversionDetail.CheckedChanged += value2;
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
			_GroupBox1 = value;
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
			KeyEventHandler value2 = cboSupplier_KeyDown;
			EventHandler value3 = cboSupplier_SelectedIndexChanged;
			CancelEventHandler value4 = cboSupplier_Validating;
			if (_cboSupplier != null)
			{
				_cboSupplier.KeyDown -= value2;
				_cboSupplier.SelectedIndexChanged -= value3;
				_cboSupplier.Validating -= value4;
			}
			_cboSupplier = value;
			if (_cboSupplier != null)
			{
				_cboSupplier.KeyDown += value2;
				_cboSupplier.SelectedIndexChanged += value3;
				_cboSupplier.Validating += value4;
			}
		}
	}

	internal virtual RadioButton rdoCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCredit = value;
		}
	}

	internal virtual RadioButton rdoCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCash = value;
		}
	}

	internal virtual DateTimePicker dtpDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDueDate = value;
		}
	}

	internal virtual DateTimePicker dtpBillDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpBillDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpBillDate = value;
		}
	}

	internal virtual DateTimePicker dtpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDate = value;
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

	internal virtual Label Label101
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label101;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label101 = value;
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

	internal virtual TextBox txtTotalAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalAmount = value;
		}
	}

	internal virtual TextBox txtSalesTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSalesTax_Leave;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.Leave -= value2;
			}
			_txtSalesTax = value;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtFreightExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFreightExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLoadingExpense_TextChanged;
			if (_txtFreightExpense != null)
			{
				_txtFreightExpense.LostFocus -= value2;
			}
			_txtFreightExpense = value;
			if (_txtFreightExpense != null)
			{
				_txtFreightExpense.LostFocus += value2;
			}
		}
	}

	internal virtual TextBox txtBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBillNo = value;
		}
	}

	internal virtual TextBox txtSalesTaxPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesTaxPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtAdjustmentAmount_KeyPress;
			EventHandler value3 = txtSalesTaxPercent_Leave;
			if (_txtSalesTaxPercent != null)
			{
				_txtSalesTaxPercent.KeyPress -= value2;
				_txtSalesTaxPercent.Leave -= value3;
			}
			_txtSalesTaxPercent = value;
			if (_txtSalesTaxPercent != null)
			{
				_txtSalesTaxPercent.KeyPress += value2;
				_txtSalesTaxPercent.Leave += value3;
			}
		}
	}

	internal virtual TextBox txtLoadingExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoadingExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLoadingExpense_TextChanged;
			if (_txtLoadingExpense != null)
			{
				_txtLoadingExpense.LostFocus -= value2;
			}
			_txtLoadingExpense = value;
			if (_txtLoadingExpense != null)
			{
				_txtLoadingExpense.LostFocus += value2;
			}
		}
	}

	internal virtual TextBox txtAdjustmentAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustmentAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAdjustmentAmount_KeyDown;
			KeyPressEventHandler value3 = txtAdjustmentAmount_KeyPress;
			EventHandler value4 = txtLoadingExpense_TextChanged;
			if (_txtAdjustmentAmount != null)
			{
				_txtAdjustmentAmount.KeyDown -= value2;
				_txtAdjustmentAmount.KeyPress -= value3;
				_txtAdjustmentAmount.LostFocus -= value4;
			}
			_txtAdjustmentAmount = value;
			if (_txtAdjustmentAmount != null)
			{
				_txtAdjustmentAmount.KeyDown += value2;
				_txtAdjustmentAmount.KeyPress += value3;
				_txtAdjustmentAmount.LostFocus += value4;
			}
		}
	}

	internal virtual TextBox txtInvoiceAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceAmount = value;
		}
	}

	internal virtual TextBox txtOtherExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOtherExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLoadingExpense_TextChanged;
			if (_txtOtherExpense != null)
			{
				_txtOtherExpense.LostFocus -= value2;
			}
			_txtOtherExpense = value;
			if (_txtOtherExpense != null)
			{
				_txtOtherExpense.LostFocus += value2;
			}
		}
	}

	internal virtual TextBox txtInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNo = value;
		}
	}

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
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

	internal virtual TabControl TabGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = TabGRN_MouseDown;
			EventHandler value3 = TabGRN_Click;
			if (_TabGRN != null)
			{
				_TabGRN.MouseDown -= value2;
				_TabGRN.Click -= value3;
			}
			_TabGRN = value;
			if (_TabGRN != null)
			{
				_TabGRN.MouseDown += value2;
				_TabGRN.Click += value3;
			}
		}
	}

	internal virtual RadioButton rdbBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbBoth = value;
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

	internal virtual TextBox txtBatchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtBatchFrom_Leave;
			EventHandler value3 = txtBatchFrom_GotFocus;
			KeyPressEventHandler value4 = txtBatchFrom_KeyPress;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.Leave -= value2;
				_txtBatchFrom.GotFocus -= value3;
				_txtBatchFrom.KeyPress -= value4;
			}
			_txtBatchFrom = value;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.Leave += value2;
				_txtBatchFrom.GotFocus += value3;
				_txtBatchFrom.KeyPress += value4;
			}
		}
	}

	internal virtual TextBox txtBatchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtBatchFrom_GotFocus;
			KeyPressEventHandler value3 = txtBatchFrom_KeyPress;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.GotFocus -= value2;
				_txtBatchTo.KeyPress -= value3;
			}
			_txtBatchTo = value;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.GotFocus += value2;
				_txtBatchTo.KeyPress += value3;
			}
		}
	}

	internal virtual Button btnHelpForKeys
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpForKeys;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpForKeys_Click;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click -= value2;
			}
			_btnHelpForKeys = value;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click += value2;
			}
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

	internal virtual CheckBox chkSequance
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSequance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSequance = value;
		}
	}

	internal virtual Button btnClearQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearQty_Click;
			if (_btnClearQty != null)
			{
				_btnClearQty.Click -= value2;
			}
			_btnClearQty = value;
			if (_btnClearQty != null)
			{
				_btnClearQty.Click += value2;
			}
		}
	}

	internal virtual Button btnApplyDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApplyDiscount_Click;
			if (_btnApplyDiscount != null)
			{
				_btnApplyDiscount.Click -= value2;
			}
			_btnApplyDiscount = value;
			if (_btnApplyDiscount != null)
			{
				_btnApplyDiscount.Click += value2;
			}
		}
	}

	internal virtual Button btnApplySalesTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplySalesTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApplySalesTax_Click;
			if (_btnApplySalesTax != null)
			{
				_btnApplySalesTax.Click -= value2;
			}
			_btnApplySalesTax = value;
			if (_btnApplySalesTax != null)
			{
				_btnApplySalesTax.Click += value2;
			}
		}
	}

	internal virtual Panel Retailprice_Panel
	{
		[DebuggerNonUserCode]
		get
		{
			return _Retailprice_Panel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Retailprice_Panel = value;
		}
	}

	internal virtual Label lbl_RetailPricePrecentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_RetailPricePrecentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_RetailPricePrecentage = value;
		}
	}

	internal virtual TextBox txt_Percentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Percentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txt_Percentage_KeyDown;
			KeyPressEventHandler value3 = txt_Percentage_KeyPress;
			if (_txt_Percentage != null)
			{
				_txt_Percentage.KeyDown -= value2;
				_txt_Percentage.KeyPress -= value3;
			}
			_txt_Percentage = value;
			if (_txt_Percentage != null)
			{
				_txt_Percentage.KeyDown += value2;
				_txt_Percentage.KeyPress += value3;
			}
		}
	}

	internal virtual Label lbl_CurrentPrecentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_CurrentPrecentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_CurrentPrecentage = value;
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
			_grpHolding = value;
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
			EventHandler value2 = btnReports_ButtonClick;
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

	internal virtual ToolStripMenuItem btnReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnReport != null)
			{
				_btnReport.Click -= value2;
			}
			_btnReport = value;
			if (_btnReport != null)
			{
				_btnReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnNewReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNewReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnNewReport != null)
			{
				_btnNewReport.Click -= value2;
			}
			_btnNewReport = value;
			if (_btnNewReport != null)
			{
				_btnNewReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnReportNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReportNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click -= value2;
			}
			_btnReportNew = value;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrevCostReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevCostReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnPrevCostReport != null)
			{
				_btnPrevCostReport.Click -= value2;
			}
			_btnPrevCostReport = value;
			if (_btnPrevCostReport != null)
			{
				_btnPrevCostReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnReport3Inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReport3Inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnReport3Inch != null)
			{
				_btnReport3Inch.Click -= value2;
			}
			_btnReport3Inch = value;
			if (_btnReport3Inch != null)
			{
				_btnReport3Inch.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer timerForHolding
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

	internal virtual ToolStripMenuItem btnReportNewWitOutCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReportNewWitOutCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnReportNewWitOutCost != null)
			{
				_btnReportNewWitOutCost.Click -= value2;
			}
			_btnReportNewWitOutCost = value;
			if (_btnReportNewWitOutCost != null)
			{
				_btnReportNewWitOutCost.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkGRNLastPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGRNLastPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLastClosing_CheckedChanged;
			if (_chkGRNLastPosting != null)
			{
				_chkGRNLastPosting.CheckedChanged -= value2;
			}
			_chkGRNLastPosting = value;
			if (_chkGRNLastPosting != null)
			{
				_chkGRNLastPosting.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnApplyDiscountFinal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyDiscountFinal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApplyDiscountFinal_Click;
			if (_btnApplyDiscountFinal != null)
			{
				_btnApplyDiscountFinal.Click -= value2;
			}
			_btnApplyDiscountFinal = value;
			if (_btnApplyDiscountFinal != null)
			{
				_btnApplyDiscountFinal.Click += value2;
			}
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

	internal virtual TextBox txtAdjustmentAmountFinal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustmentAmountFinal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtAdjustmentAmount_KeyPress;
			if (_txtAdjustmentAmountFinal != null)
			{
				_txtAdjustmentAmountFinal.KeyPress -= value2;
			}
			_txtAdjustmentAmountFinal = value;
			if (_txtAdjustmentAmountFinal != null)
			{
				_txtAdjustmentAmountFinal.KeyPress += value2;
			}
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

	internal virtual Button btnAddSerializedInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddSerializedInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddSerializedInventory_Click;
			if (_btnAddSerializedInventory != null)
			{
				_btnAddSerializedInventory.Click -= value2;
			}
			_btnAddSerializedInventory = value;
			if (_btnAddSerializedInventory != null)
			{
				_btnAddSerializedInventory.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkMargin
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMargin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_chkMargin != null)
			{
				_chkMargin.CheckedChanged -= value2;
			}
			_chkMargin = value;
			if (_chkMargin != null)
			{
				_chkMargin.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkProductionGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductionGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductionGRN = value;
		}
	}

	internal virtual CheckBox chkMaintainGridData
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMaintainGridData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMaintainGridData = value;
		}
	}

	internal virtual ToolStripMenuItem btnLandscapeWithAttr
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLandscapeWithAttr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnLandscapeWithAttr != null)
			{
				_btnLandscapeWithAttr.Click -= value2;
			}
			_btnLandscapeWithAttr = value;
			if (_btnLandscapeWithAttr != null)
			{
				_btnLandscapeWithAttr.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNBatchWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNBatchWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GRNBatchWiseReportToolStripMenuItem_Click;
			if (_btnGRNBatchWise != null)
			{
				_btnGRNBatchWise.Click -= value2;
			}
			_btnGRNBatchWise = value;
			if (_btnGRNBatchWise != null)
			{
				_btnGRNBatchWise.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFromRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFromRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFromRFID_Click;
			if (_btnLoadFromRFID != null)
			{
				_btnLoadFromRFID.Click -= value2;
			}
			_btnLoadFromRFID = value;
			if (_btnLoadFromRFID != null)
			{
				_btnLoadFromRFID.Click += value2;
			}
		}
	}

	internal virtual Button btnCurrentRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCurrentRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCurrentRetail_Click;
			if (_btnCurrentRetail != null)
			{
				_btnCurrentRetail.Click -= value2;
			}
			_btnCurrentRetail = value;
			if (_btnCurrentRetail != null)
			{
				_btnCurrentRetail.Click += value2;
			}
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

	internal virtual ToolStripMenuItem btnRacksReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRacksReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnRacksReport != null)
			{
				_btnRacksReport.Click -= value2;
			}
			_btnRacksReport = value;
			if (_btnRacksReport != null)
			{
				_btnRacksReport.Click += value2;
			}
		}
	}

	internal virtual Button LocationMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _LocationMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LocationMapping_Click;
			if (_LocationMapping != null)
			{
				_LocationMapping.Click -= value2;
			}
			_LocationMapping = value;
			if (_LocationMapping != null)
			{
				_LocationMapping.Click += value2;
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

	internal virtual ToolStripMenuItem btnPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPO_Click;
			if (_btnPO != null)
			{
				_btnPO.Click -= value2;
			}
			_btnPO = value;
			if (_btnPO != null)
			{
				_btnPO.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNMatrix
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNMatrix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNMatarix_Click;
			if (_btnGRNMatrix != null)
			{
				_btnGRNMatrix.Click -= value2;
			}
			_btnGRNMatrix = value;
			if (_btnGRNMatrix != null)
			{
				_btnGRNMatrix.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPr_Click;
			if (_btnPR != null)
			{
				_btnPR.Click -= value2;
			}
			_btnPR = value;
			if (_btnPR != null)
			{
				_btnPR.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNPosting_Click;
			if (_btnGRNPosting != null)
			{
				_btnGRNPosting.Click -= value2;
			}
			_btnGRNPosting = value;
			if (_btnGRNPosting != null)
			{
				_btnGRNPosting.Click += value2;
			}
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

	internal virtual ToolStripMenuItem btnBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBarcode_Click;
			if (_btnBarcode != null)
			{
				_btnBarcode.Click -= value2;
			}
			_btnBarcode = value;
			if (_btnBarcode != null)
			{
				_btnBarcode.Click += value2;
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

	internal virtual ToolStripMenuItem btnGroupRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGroupRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGroupRights_Click;
			if (_btnGroupRight != null)
			{
				_btnGroupRight.Click -= value2;
			}
			_btnGroupRight = value;
			if (_btnGroupRight != null)
			{
				_btnGroupRight.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPurchaseTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchaseTax = value;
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

	internal virtual RadioButton rdoAdTaxVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAdTaxVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAdTaxVal = value;
		}
	}

	internal virtual RadioButton rdoAdTaxPerc
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAdTaxPerc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoAdTaxPerc_CheckedChanged;
			if (_rdoAdTaxPerc != null)
			{
				_rdoAdTaxPerc.CheckedChanged -= value2;
			}
			_rdoAdTaxPerc = value;
			if (_rdoAdTaxPerc != null)
			{
				_rdoAdTaxPerc.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblAdvanceTaxConversion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdvanceTaxConversion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdvanceTaxConversion = value;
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

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BackgroundWorker1 = value;
		}
	}

	internal virtual Button BrowseAttachment
	{
		[DebuggerNonUserCode]
		get
		{
			return _BrowseAttachment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BrowseAttachment_Click;
			if (_BrowseAttachment != null)
			{
				_BrowseAttachment.Click -= value2;
			}
			_BrowseAttachment = value;
			if (_BrowseAttachment != null)
			{
				_BrowseAttachment.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialogAttachment
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialogAttachment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialogAttachment = value;
		}
	}

	internal virtual ToolStripMenuItem btnGRNBatchExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNBatchExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_btnGRNBatchExpiry != null)
			{
				_btnGRNBatchExpiry.Click -= value2;
			}
			_btnGRNBatchExpiry = value;
			if (_btnGRNBatchExpiry != null)
			{
				_btnGRNBatchExpiry.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rptWithDiscountInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rptWithDiscountInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_rptWithDiscountInfo != null)
			{
				_rptWithDiscountInfo.Click -= value2;
			}
			_rptWithDiscountInfo = value;
			if (_rptWithDiscountInfo != null)
			{
				_rptWithDiscountInfo.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rptWithHoldingTaxInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rptWithHoldingTaxInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportLinear_Click;
			if (_rptWithHoldingTaxInfo != null)
			{
				_rptWithHoldingTaxInfo.Click -= value2;
			}
			_rptWithHoldingTaxInfo = value;
			if (_rptWithHoldingTaxInfo != null)
			{
				_rptWithHoldingTaxInfo.Click += value2;
			}
		}
	}

	public frmGRN()
	{
		base.Activated += frmGRN_Activated;
		base.KeyDown += frmGRN_KeyDown;
		base.Load += frmGRN_Load;
		base.FormClosed += frmGRN_FormClosed;
		base.Shown += frmGRN_Shown;
		base.MouseCaptureChanged += frmGRN_MouseCaptureChanged;
		__ENCAddToList(this);
		strDeletedIds = "";
		dblSessionQty = 0.0;
		blnShowDuplicateMsg = true;
		blnFromPO = false;
		strPreviousMode = "";
		datalogentry = false;
		usertype = "";
		CurrentFile = "";
		FilePath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\SystemXML\\" + global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn.ToString() + "\\"));
		temp = false;
		blnRestrictProductBatchExpiryDate = false;
		Basic = false;
		MyVersion = string.Empty;
		objDialogBOx = new frmSelectShopDialogBox();
		objdall = new SMSConfigurationDAL();
		updatedRetailValue = new NameValueCollection();
		count = 0;
		rowPrinting = 0;
		strProductItemIds = "";
		lstQty = new List<int>();
		BP = new BarcodePrinting();
		LoadedPoNum = string.Empty;
		LoadedPoId = string.Empty;
		dtBatchDetail = new DataTable();
		dtRFIDs = new DataTable();
		byPassRFIDRight = false;
		isRFIDShop = false;
		AttachmentName = "";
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmGRN));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.pnlMain = new System.Windows.Forms.Panel();
		this.BrowseAttachment = new System.Windows.Forms.Button();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPO = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNMatrix = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPR = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNPosting = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnBarcode = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGroupRight = new System.Windows.Forms.ToolStripMenuItem();
		this.grpHolding = new System.Windows.Forms.GroupBox();
		this.btnHIRetrieve = new System.Windows.Forms.Button();
		this.btnHold = new System.Windows.Forms.Button();
		this.UiCtrlScreenLock1 = new Candela.uiCtrlScreenLock();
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
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkGRNLastPosting = new System.Windows.Forms.CheckBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.rdbBoth = new System.Windows.Forms.RadioButton();
		this.optCredit = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.txtInvNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtBatchFrom = new System.Windows.Forms.TextBox();
		this.txtBatchTo = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpInvTo = new System.Windows.Forms.DateTimePicker();
		this.dtpInvFrom = new System.Windows.Forms.DateTimePicker();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.chkLastClosing = new System.Windows.Forms.CheckBox();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkProductionGRN = new System.Windows.Forms.CheckBox();
		this.chkShowAll = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.LocationMapping = new System.Windows.Forms.Button();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.btnCurrentRetail = new System.Windows.Forms.Button();
		this.btnLoadFromRFID = new System.Windows.Forms.Button();
		this.btnAddSerializedInventory = new System.Windows.Forms.Button();
		this.rdoCustomTemp = new System.Windows.Forms.RadioButton();
		this.rdoStandard = new System.Windows.Forms.RadioButton();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnRacksReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnNewReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReportNew = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrevCostReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReport3Inch = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReportNewWitOutCost = new System.Windows.Forms.ToolStripMenuItem();
		this.btnLandscapeWithAttr = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNBatchWise = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNBatchExpiry = new System.Windows.Forms.ToolStripMenuItem();
		this.rptWithDiscountInfo = new System.Windows.Forms.ToolStripMenuItem();
		this.rptWithHoldingTaxInfo = new System.Windows.Forms.ToolStripMenuItem();
		this.chkSequance = new System.Windows.Forms.CheckBox();
		this.ddlbarcodes = new System.Windows.Forms.ComboBox();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.chkPrintPrice = new System.Windows.Forms.CheckBox();
		this.chkPrintPreview = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Retailprice_Panel = new System.Windows.Forms.Panel();
		this.lbl_CurrentPrecentage = new System.Windows.Forms.Label();
		this.lbl_RetailPricePrecentage = new System.Windows.Forms.Label();
		this.txt_Percentage = new System.Windows.Forms.TextBox();
		this.btnClearQty = new System.Windows.Forms.Button();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnRates = new System.Windows.Forms.Button();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.chkMaintainGridData = new System.Windows.Forms.CheckBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlSessions1 = new Candela.uiCtrlSessions();
		this.btnAddProduct = new System.Windows.Forms.Button();
		this.cboPO = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblPO = new System.Windows.Forms.Label();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkMargin = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkFOC = new System.Windows.Forms.CheckBox();
		this.chkPOHistory = new System.Windows.Forms.CheckBox();
		this.chkConversionDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.rdoAdTaxPerc = new System.Windows.Forms.RadioButton();
		this.rdoAdTaxVal = new System.Windows.Forms.RadioButton();
		this.lblAdvanceTaxConversion = new System.Windows.Forms.Label();
		this.txtPurchaseTax = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnApplyDiscountFinal = new System.Windows.Forms.Button();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtAdjustmentAmountFinal = new System.Windows.Forms.TextBox();
		this.btnApplySalesTax = new System.Windows.Forms.Button();
		this.btnApplyDiscount = new System.Windows.Forms.Button();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.rdoCredit = new System.Windows.Forms.RadioButton();
		this.rdoCash = new System.Windows.Forms.RadioButton();
		this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
		this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label101 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtTotalAmount = new System.Windows.Forms.TextBox();
		this.txtSalesTax = new System.Windows.Forms.TextBox();
		this.txtFreightExpense = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtSalesTaxPercent = new System.Windows.Forms.TextBox();
		this.txtLoadingExpense = new System.Windows.Forms.TextBox();
		this.txtAdjustmentAmount = new System.Windows.Forms.TextBox();
		this.txtInvoiceAmount = new System.Windows.Forms.TextBox();
		this.txtOtherExpense = new System.Windows.Forms.TextBox();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.btnHelpForKeys = new System.Windows.Forms.Button();
		this.TabGRN = new System.Windows.Forms.TabControl();
		this.timerForHolding = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.PrintDocumentCustomTemp = new System.Drawing.Printing.PrintDocument();
		this.PrintPreviewDialogCustomTemp = new System.Windows.Forms.PrintPreviewDialog();
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.OpenFileDialogAttachment = new System.Windows.Forms.OpenFileDialog();
		this.pnlMain.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.grpHolding.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Retailprice_Panel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPO).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.TabGRN.SuspendLayout();
		this.SuspendLayout();
		this.pnlMain.Controls.Add(this.BrowseAttachment);
		this.pnlMain.Controls.Add(this.ToolStrip2);
		this.pnlMain.Controls.Add(this.grpHolding);
		this.pnlMain.Controls.Add(this.UiCtrlScreenLock1);
		this.pnlMain.Controls.Add(this.btnExit);
		this.pnlMain.Controls.Add(this.btnFirst);
		this.pnlMain.Controls.Add(this.btnCancel);
		this.pnlMain.Controls.Add(this.btnPrevious);
		this.pnlMain.Controls.Add(this.btnDelete);
		this.pnlMain.Controls.Add(this.btnNext);
		this.pnlMain.Controls.Add(this.btnUpdate);
		this.pnlMain.Controls.Add(this.btnLast);
		this.pnlMain.Controls.Add(this.btnSave);
		this.pnlMain.Controls.Add(this.btnNew);
		this.pnlMain.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.pnlMain;
		System.Drawing.Point location = new System.Drawing.Point(0, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.pnlMain;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.pnlMain.Name = "pnlMain";
		System.Windows.Forms.Panel panel3 = this.pnlMain;
		System.Drawing.Size size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.pnlMain.TabIndex = 11;
		System.Windows.Forms.Button browseAttachment = this.BrowseAttachment;
		location = new System.Drawing.Point(812, -1);
		browseAttachment.Location = location;
		this.BrowseAttachment.Name = "BrowseAttachment";
		System.Windows.Forms.Button browseAttachment2 = this.BrowseAttachment;
		size = new System.Drawing.Size(48, 48);
		browseAttachment2.Size = size;
		this.BrowseAttachment.TabIndex = 61;
		this.BrowseAttachment.Tag = "HideText";
		this.BrowseAttachment.Text = " ";
		this.BrowseAttachment.UseVisualStyleBackColor = true;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(748, 8);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 60;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.btnSupplier, this.btnPO, this.btnGRNMatrix, this.btnPR, this.btnGRNPosting, this.btnDefProducts, this.btnBarcode, this.btnSysConfig, this.btnUser, this.btnGroupRight });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnSupplier.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSupplier.Name = "btnSupplier";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSupplier;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem.Size = size;
		this.btnSupplier.Text = "Supplier";
		this.btnPO.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPO.Name = "btnPO";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPO;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem2.Size = size;
		this.btnPO.Text = "PO";
		this.btnGRNMatrix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNMatrix.Name = "btnGRNMatrix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnGRNMatrix;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem3.Size = size;
		this.btnGRNMatrix.Text = "GRN Matrix";
		this.btnPR.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPR.Name = "btnPR";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnPR;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem4.Size = size;
		this.btnPR.Text = "Purchase Return";
		this.btnGRNPosting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNPosting.Name = "btnGRNPosting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnGRNPosting;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem5.Size = size;
		this.btnGRNPosting.Text = "Goods Receipts Posting";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnDefProducts;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem6.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnBarcode.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnBarcode.Name = "btnBarcode";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnBarcode;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem7.Size = size;
		this.btnBarcode.Text = "Item BarCode Printing";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnSysConfig;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem8.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.btnUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUser.Name = "btnUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnUser;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem9.Size = size;
		this.btnUser.Text = "Security Users";
		this.btnGroupRight.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGroupRight.Name = "btnGroupRight";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.btnGroupRight;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem10.Size = size;
		this.btnGroupRight.Text = "Group Rights";
		this.grpHolding.Controls.Add(this.btnHIRetrieve);
		this.grpHolding.Controls.Add(this.btnHold);
		this.grpHolding.Enabled = false;
		this.grpHolding.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpHolding;
		location = new System.Drawing.Point(621, 1);
		groupBox.Location = location;
		this.grpHolding.Name = "grpHolding";
		System.Windows.Forms.GroupBox groupBox2 = this.grpHolding;
		size = new System.Drawing.Size(130, 48);
		groupBox2.Size = size;
		this.grpHolding.TabIndex = 46;
		this.grpHolding.TabStop = false;
		this.grpHolding.Text = "GRN Hold";
		System.Windows.Forms.Button button = this.btnHIRetrieve;
		location = new System.Drawing.Point(64, 15);
		button.Location = location;
		this.btnHIRetrieve.Name = "btnHIRetrieve";
		System.Windows.Forms.Button button2 = this.btnHIRetrieve;
		size = new System.Drawing.Size(60, 29);
		button2.Size = size;
		this.btnHIRetrieve.TabIndex = 25;
		this.btnHIRetrieve.Tag = "";
		this.btnHIRetrieve.Text = "Retrieve";
		this.ToolTip1.SetToolTip(this.btnHIRetrieve, "Retrieve GRN");
		this.btnHIRetrieve.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnHold;
		location = new System.Drawing.Point(6, 15);
		button3.Location = location;
		this.btnHold.Name = "btnHold";
		System.Windows.Forms.Button button4 = this.btnHold;
		size = new System.Drawing.Size(58, 29);
		button4.Size = size;
		this.btnHold.TabIndex = 20;
		this.btnHold.Tag = "";
		this.btnHold.Text = "H&old";
		this.ToolTip1.SetToolTip(this.btnHold, "Hold GRN");
		this.btnHold.UseVisualStyleBackColor = true;
		this.UiCtrlScreenLock1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(904, 3);
		uiCtrlScreenLock2.Location = location;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(54, 44);
		uiCtrlScreenLock3.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 42;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(957, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1012, 528);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.chkGRNLastPosting);
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.txtInvNo);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.GroupBox4);
		this.GroupBox6.Controls.Add(this.GroupBox3);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.chkLastClosing);
		this.GroupBox6.Controls.Add(this.cboSupplierRecords);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(998, 79);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		this.chkGRNLastPosting.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGRNLastPosting;
		location = new System.Drawing.Point(54, 58);
		checkBox.Location = location;
		this.chkGRNLastPosting.Name = "chkGRNLastPosting";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGRNLastPosting;
		size = new System.Drawing.Size(189, 17);
		checkBox2.Size = size;
		this.chkGRNLastPosting.TabIndex = 37;
		this.chkGRNLastPosting.Text = "Display Records After Last Posting";
		this.chkGRNLastPosting.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSearch;
		location = new System.Drawing.Point(909, 19);
		button25.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button26 = this.btnSearch;
		size = new System.Drawing.Size(81, 44);
		button26.Size = size;
		this.btnSearch.TabIndex = 9;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.rdbBoth);
		this.GroupBox8.Controls.Add(this.optCredit);
		this.GroupBox8.Controls.Add(this.optCash);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox8;
		location = new System.Drawing.Point(730, 13);
		groupBox5.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox8;
		size = new System.Drawing.Size(173, 50);
		groupBox6.Size = size;
		this.GroupBox8.TabIndex = 36;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Mode of Payment";
		this.rdbBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbBoth;
		location = new System.Drawing.Point(119, 21);
		radioButton.Location = location;
		this.rdbBoth.Name = "rdbBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.rdbBoth.TabIndex = 39;
		this.rdbBoth.Text = "Both";
		this.rdbBoth.UseVisualStyleBackColor = true;
		this.optCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCredit;
		location = new System.Drawing.Point(61, 21);
		radioButton3.Location = location;
		this.optCredit.Name = "optCredit";
		System.Windows.Forms.RadioButton radioButton4 = this.optCredit;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.optCredit.TabIndex = 38;
		this.optCredit.Text = "Credit";
		this.optCredit.UseVisualStyleBackColor = true;
		this.optCash.AutoSize = true;
		this.optCash.Checked = true;
		this.optCash.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.RadioButton radioButton5 = this.optCash;
		location = new System.Drawing.Point(6, 21);
		radioButton5.Location = location;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton6 = this.optCash;
		size = new System.Drawing.Size(49, 17);
		radioButton6.Size = size;
		this.optCash.TabIndex = 37;
		this.optCash.TabStop = true;
		this.optCash.Text = "Cash";
		this.optCash.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtInvNo;
		location = new System.Drawing.Point(646, 33);
		textBox.Location = location;
		this.txtInvNo.Name = "txtInvNo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvNo;
		size = new System.Drawing.Size(78, 20);
		textBox2.Size = size;
		this.txtInvNo.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(645, 13);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label2.Size = size;
		this.Label1.TabIndex = 36;
		this.Label1.Text = "Invoice No";
		this.GroupBox4.Controls.Add(this.txtBatchFrom);
		this.GroupBox4.Controls.Add(this.txtBatchTo);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(482, 13);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(154, 50);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 35;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox3 = this.txtBatchFrom;
		location = new System.Drawing.Point(6, 20);
		textBox3.Location = location;
		this.txtBatchFrom.MaxLength = 0;
		this.txtBatchFrom.Name = "txtBatchFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtBatchFrom;
		size = new System.Drawing.Size(65, 20);
		textBox4.Size = size;
		this.txtBatchFrom.TabIndex = 37;
		this.txtBatchFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtBatchTo;
		location = new System.Drawing.Point(80, 20);
		textBox5.Location = location;
		this.txtBatchTo.MaxLength = 0;
		this.txtBatchTo.Name = "txtBatchTo";
		System.Windows.Forms.TextBox textBox6 = this.txtBatchTo;
		size = new System.Drawing.Size(65, 20);
		textBox6.Size = size;
		this.txtBatchTo.TabIndex = 38;
		this.txtBatchTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox3.Controls.Add(this.dtpInvTo);
		this.GroupBox3.Controls.Add(this.dtpInvFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(248, 13);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(228, 50);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 34;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Date Range";
		this.dtpInvTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpInvTo;
		location = new System.Drawing.Point(118, 20);
		dateTimePicker.Location = location;
		this.dtpInvTo.Name = "dtpInvTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpInvTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpInvTo.TabIndex = 34;
		this.dtpInvFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpInvFrom;
		location = new System.Drawing.Point(6, 20);
		dateTimePicker3.Location = location;
		this.dtpInvFrom.Name = "dtpInvFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpInvFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker4.Size = size;
		this.dtpInvFrom.TabIndex = 33;
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSupplierRecords;
		location = new System.Drawing.Point(3, 16);
		label3.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label4 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		this.chkLastClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkLastClosing;
		location = new System.Drawing.Point(54, 40);
		checkBox3.Location = location;
		this.chkLastClosing.Name = "chkLastClosing";
		System.Windows.Forms.CheckBox checkBox4 = this.chkLastClosing;
		size = new System.Drawing.Size(188, 17);
		checkBox4.Size = size;
		this.chkLastClosing.TabIndex = 3;
		this.chkLastClosing.Text = "Display Records After Last Closing";
		this.chkLastClosing.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplierRecords;
		location = new System.Drawing.Point(54, 13);
		comboBox.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplierRecords;
		size = new System.Drawing.Size(188, 21);
		comboBox2.Size = size;
		this.cboSupplierRecords.TabIndex = 0;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.chkProductionGRN);
		this.GroupBox7.Controls.Add(this.chkShowAll);
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(8, 91);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(998, 418);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.chkProductionGRN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkProductionGRN.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductionGRN;
		location = new System.Drawing.Point(724, 16);
		checkBox5.Location = location;
		this.chkProductionGRN.Name = "chkProductionGRN";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductionGRN;
		size = new System.Drawing.Size(133, 17);
		checkBox6.Size = size;
		this.chkProductionGRN.TabIndex = 38;
		this.chkProductionGRN.Text = "Only Production GRNs";
		this.chkProductionGRN.UseVisualStyleBackColor = true;
		this.chkProductionGRN.Visible = false;
		this.chkShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkShowAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkShowAll;
		location = new System.Drawing.Point(858, 17);
		checkBox7.Location = location;
		this.chkShowAll.Name = "chkShowAll";
		System.Windows.Forms.CheckBox checkBox8 = this.chkShowAll;
		size = new System.Drawing.Size(127, 17);
		checkBox8.Size = size;
		this.chkShowAll.TabIndex = 8;
		this.chkShowAll.Text = "Show Assembly GRN";
		this.chkShowAll.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(978, 372);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(718, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabPgPurchaseOrder.AccessibleDescription = "tag";
		this.TabPgPurchaseOrder.Controls.Add(this.LocationMapping);
		this.TabPgPurchaseOrder.Controls.Add(this.grpSearchLoader);
		this.TabPgPurchaseOrder.Controls.Add(this.btnCurrentRetail);
		this.TabPgPurchaseOrder.Controls.Add(this.btnLoadFromRFID);
		this.TabPgPurchaseOrder.Controls.Add(this.btnAddSerializedInventory);
		this.TabPgPurchaseOrder.Controls.Add(this.rdoCustomTemp);
		this.TabPgPurchaseOrder.Controls.Add(this.rdoStandard);
		this.TabPgPurchaseOrder.Controls.Add(this.ToolStrip1);
		this.TabPgPurchaseOrder.Controls.Add(this.chkSequance);
		this.TabPgPurchaseOrder.Controls.Add(this.ddlbarcodes);
		this.TabPgPurchaseOrder.Controls.Add(this.btnGenerateBarcode);
		this.TabPgPurchaseOrder.Controls.Add(this.chkPrintPrice);
		this.TabPgPurchaseOrder.Controls.Add(this.chkPrintPreview);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseOrder.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox5);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = margin;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1012, 528);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "GRN";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.LocationMapping.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button locationMapping = this.LocationMapping;
		location = new System.Drawing.Point(218, 261);
		locationMapping.Location = location;
		this.LocationMapping.Name = "LocationMapping";
		System.Windows.Forms.Button locationMapping2 = this.LocationMapping;
		size = new System.Drawing.Size(90, 25);
		locationMapping2.Size = size;
		this.LocationMapping.TabIndex = 59;
		this.LocationMapping.Text = "Loc Mapping";
		this.ToolTip1.SetToolTip(this.LocationMapping, "Location Mapping");
		this.LocationMapping.UseVisualStyleBackColor = true;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox13 = this.grpSearchLoader;
		location = new System.Drawing.Point(224, 297);
		groupBox13.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox14 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 349);
		groupBox14.Size = size;
		this.grpSearchLoader.TabIndex = 22;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button27 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button27.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button28 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button29.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button30 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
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
		size = new System.Drawing.Size(753, 330);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.btnCurrentRetail.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button31 = this.btnCurrentRetail;
		location = new System.Drawing.Point(394, 261);
		button31.Location = location;
		this.btnCurrentRetail.Name = "btnCurrentRetail";
		System.Windows.Forms.Button button32 = this.btnCurrentRetail;
		size = new System.Drawing.Size(135, 25);
		button32.Size = size;
		this.btnCurrentRetail.TabIndex = 58;
		this.btnCurrentRetail.Text = "Apply Current Retail Price";
		this.btnCurrentRetail.UseVisualStyleBackColor = true;
		this.btnLoadFromRFID.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button33 = this.btnLoadFromRFID;
		location = new System.Drawing.Point(218, 261);
		button33.Location = location;
		this.btnLoadFromRFID.Name = "btnLoadFromRFID";
		System.Windows.Forms.Button button34 = this.btnLoadFromRFID;
		size = new System.Drawing.Size(90, 25);
		button34.Size = size;
		this.btnLoadFromRFID.TabIndex = 57;
		this.btnLoadFromRFID.Text = "RFID Loader";
		this.btnLoadFromRFID.UseVisualStyleBackColor = true;
		this.btnAddSerializedInventory.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button35 = this.btnAddSerializedInventory;
		location = new System.Drawing.Point(310, 261);
		button35.Location = location;
		this.btnAddSerializedInventory.Name = "btnAddSerializedInventory";
		System.Windows.Forms.Button button36 = this.btnAddSerializedInventory;
		size = new System.Drawing.Size(79, 25);
		button36.Size = size;
		this.btnAddSerializedInventory.TabIndex = 56;
		this.btnAddSerializedInventory.Text = "Serialized Inv";
		this.btnAddSerializedInventory.UseVisualStyleBackColor = true;
		this.rdoCustomTemp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoCustomTemp;
		location = new System.Drawing.Point(738, 251);
		radioButton7.Location = location;
		this.rdoCustomTemp.Name = "rdoCustomTemp";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoCustomTemp;
		size = new System.Drawing.Size(112, 17);
		radioButton8.Size = size;
		this.rdoCustomTemp.TabIndex = 55;
		this.rdoCustomTemp.Text = "Custom Templates";
		this.rdoCustomTemp.UseVisualStyleBackColor = true;
		this.rdoStandard.AutoSize = true;
		this.rdoStandard.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoStandard;
		location = new System.Drawing.Point(671, 251);
		radioButton9.Location = location;
		this.rdoStandard.Name = "rdoStandard";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoStandard;
		size = new System.Drawing.Size(68, 17);
		radioButton10.Size = size;
		this.rdoStandard.TabIndex = 54;
		this.rdoStandard.TabStop = true;
		this.rdoStandard.Text = "Standard";
		this.rdoStandard.UseVisualStyleBackColor = true;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip3 = this.ToolStrip1;
		location = new System.Drawing.Point(15, 252);
		toolStrip3.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip4 = this.ToolStrip1;
		size = new System.Drawing.Size(92, 39);
		toolStrip4.Size = size;
		this.ToolStrip1.TabIndex = 53;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.btnRacksReport, this.btnReport, this.btnNewReport, this.btnReportNew, this.btnPrevCostReport, this.btnReport3Inch, this.btnReportNewWitOutCost, this.btnLandscapeWithAttr, this.btnGRNBatchWise, this.btnGRNBatchExpiry,
			this.rptWithDiscountInfo, this.rptWithHoldingTaxInfo
		});
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2 = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton2.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnRacksReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnRacksReport.Name = "btnRacksReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11 = this.btnRacksReport;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem11.Size = size;
		this.btnRacksReport.Text = "Linear Reports With Locations";
		this.btnReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12 = this.btnReport;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem12.Size = size;
		this.btnReport.Text = "Linear Reports";
		this.btnNewReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnNewReport.Name = "btnNewReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13 = this.btnNewReport;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem13.Size = size;
		this.btnNewReport.Text = "Matrix Report";
		this.btnReportNew.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem14 = this.btnReportNew;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem14.Size = size;
		this.btnReportNew.Text = "Landscape Report";
		this.btnPrevCostReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrevCostReport.Name = "btnPrevCostReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem15 = this.btnPrevCostReport;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem15.Size = size;
		this.btnPrevCostReport.Text = "Previous Cost Report";
		this.btnReport3Inch.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReport3Inch.Name = "btnReport3Inch";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem16 = this.btnReport3Inch;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem16.Size = size;
		this.btnReport3Inch.Text = "3 Inch Report";
		this.btnReportNewWitOutCost.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReportNewWitOutCost.Name = "btnReportNewWitOutCost";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem17 = this.btnReportNewWitOutCost;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem17.Size = size;
		this.btnReportNewWitOutCost.Text = "Matrix Report With Out Cost";
		this.btnLandscapeWithAttr.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnLandscapeWithAttr.Name = "btnLandscapeWithAttr";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem18 = this.btnLandscapeWithAttr;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem18.Size = size;
		this.btnLandscapeWithAttr.Text = "Landscape Report With Item Detail";
		this.btnGRNBatchWise.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnGRNBatchWise.Name = "btnGRNBatchWise";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem19 = this.btnGRNBatchWise;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem19.Size = size;
		this.btnGRNBatchWise.Text = "GRN Batch Wise Report";
		this.btnGRNBatchExpiry.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnGRNBatchExpiry.Name = "btnGRNBatchExpiry";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem20 = this.btnGRNBatchExpiry;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem20.Size = size;
		this.btnGRNBatchExpiry.Text = "Batch and Expiry";
		this.rptWithDiscountInfo.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rptWithDiscountInfo.Name = "rptWithDiscountInfo";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem21 = this.rptWithDiscountInfo;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem21.Size = size;
		this.rptWithDiscountInfo.Text = "GRN Report With Discount Info";
		this.rptWithHoldingTaxInfo.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rptWithHoldingTaxInfo.Name = "rptWithHoldingTaxInfo";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem22 = this.rptWithHoldingTaxInfo;
		size = new System.Drawing.Size(256, 22);
		toolStripMenuItem22.Size = size;
		this.rptWithHoldingTaxInfo.Text = "Withholding Tax Report";
		System.Windows.Forms.CheckBox checkBox9 = this.chkSequance;
		location = new System.Drawing.Point(553, 269);
		checkBox9.Location = location;
		this.chkSequance.Name = "chkSequance";
		System.Windows.Forms.CheckBox checkBox10 = this.chkSequance;
		size = new System.Drawing.Size(110, 17);
		checkBox10.Size = size;
		this.chkSequance.TabIndex = 42;
		this.chkSequance.Text = "Print in Sequence ";
		this.chkSequance.UseVisualStyleBackColor = true;
		this.ddlbarcodes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlbarcodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlbarcodes;
		location = new System.Drawing.Point(668, 271);
		comboBox3.Location = location;
		this.ddlbarcodes.Name = "ddlbarcodes";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlbarcodes;
		size = new System.Drawing.Size(192, 21);
		comboBox4.Size = size;
		this.ddlbarcodes.TabIndex = 40;
		this.btnGenerateBarcode.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button37 = this.btnGenerateBarcode;
		location = new System.Drawing.Point(861, 270);
		button37.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button38 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(119, 21);
		button38.Size = size;
		this.btnGenerateBarcode.TabIndex = 1;
		this.btnGenerateBarcode.Text = "Generate Barcode";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkPrintPrice;
		location = new System.Drawing.Point(89, 266);
		checkBox11.Location = location;
		this.chkPrintPrice.Name = "chkPrintPrice";
		System.Windows.Forms.CheckBox checkBox12 = this.chkPrintPrice;
		size = new System.Drawing.Size(146, 20);
		checkBox12.Size = size;
		this.chkPrintPrice.TabIndex = 4;
		this.chkPrintPrice.Text = "Print Retail Price";
		this.chkPrintPrice.UseVisualStyleBackColor = true;
		this.chkPrintPreview.Checked = true;
		this.chkPrintPreview.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkPrintPreview;
		location = new System.Drawing.Point(858, 251);
		checkBox13.Location = location;
		this.chkPrintPreview.Name = "chkPrintPreview";
		System.Windows.Forms.CheckBox checkBox14 = this.chkPrintPreview;
		size = new System.Drawing.Size(107, 17);
		checkBox14.Size = size;
		this.chkPrintPreview.TabIndex = 1;
		this.chkPrintPreview.Text = "Print Preview";
		this.chkPrintPreview.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.Retailprice_Panel);
		this.GroupBox2.Controls.Add(this.btnClearQty);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.btnRates);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox2;
		location = new System.Drawing.Point(8, 292);
		groupBox15.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox2;
		size = new System.Drawing.Size(975, 227);
		groupBox16.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.Retailprice_Panel.Controls.Add(this.lbl_CurrentPrecentage);
		this.Retailprice_Panel.Controls.Add(this.lbl_RetailPricePrecentage);
		this.Retailprice_Panel.Controls.Add(this.txt_Percentage);
		System.Windows.Forms.Panel retailprice_Panel = this.Retailprice_Panel;
		location = new System.Drawing.Point(363, 93);
		retailprice_Panel.Location = location;
		this.Retailprice_Panel.Name = "Retailprice_Panel";
		System.Windows.Forms.Panel retailprice_Panel2 = this.Retailprice_Panel;
		size = new System.Drawing.Size(270, 66);
		retailprice_Panel2.Size = size;
		this.Retailprice_Panel.TabIndex = 12;
		this.Retailprice_Panel.Visible = false;
		this.lbl_CurrentPrecentage.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lbl_CurrentPrecentage;
		location = new System.Drawing.Point(3, 9);
		label5.Location = location;
		this.lbl_CurrentPrecentage.Name = "lbl_CurrentPrecentage";
		System.Windows.Forms.Label label6 = this.lbl_CurrentPrecentage;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.lbl_CurrentPrecentage.TabIndex = 2;
		this.lbl_CurrentPrecentage.Text = "Label15";
		this.lbl_RetailPricePrecentage.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lbl_RetailPricePrecentage;
		location = new System.Drawing.Point(3, 35);
		label7.Location = location;
		this.lbl_RetailPricePrecentage.Name = "lbl_RetailPricePrecentage";
		System.Windows.Forms.Label label8 = this.lbl_RetailPricePrecentage;
		size = new System.Drawing.Size(90, 13);
		label8.Size = size;
		this.lbl_RetailPricePrecentage.TabIndex = 1;
		this.lbl_RetailPricePrecentage.Text = "Enter Percentage";
		System.Windows.Forms.TextBox textBox7 = this.txt_Percentage;
		location = new System.Drawing.Point(99, 32);
		textBox7.Location = location;
		this.txt_Percentage.Name = "txt_Percentage";
		System.Windows.Forms.TextBox textBox8 = this.txt_Percentage;
		size = new System.Drawing.Size(100, 20);
		textBox8.Size = size;
		this.txt_Percentage.TabIndex = 0;
		this.txt_Percentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btnClearQty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnClearQty.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button39 = this.btnClearQty;
		location = new System.Drawing.Point(911, 19);
		button39.Location = location;
		this.btnClearQty.Name = "btnClearQty";
		System.Windows.Forms.Button button40 = this.btnClearQty;
		size = new System.Drawing.Size(60, 25);
		button40.Size = size;
		this.btnClearQty.TabIndex = 11;
		this.btnClearQty.Text = "Clear Qty";
		this.btnClearQty.UseVisualStyleBackColor = true;
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdDtlRecords.DesignTimeLayout = gridEXLayout;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.FrozenColumns = 7;
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecords;
		location = new System.Drawing.Point(6, 50);
		gridEX3.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.ShowErrors = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecords;
		size = new System.Drawing.Size(963, 171);
		gridEX4.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(826, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.btnRates.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnRates.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button41 = this.btnRates;
		location = new System.Drawing.Point(838, 19);
		button41.Location = location;
		this.btnRates.Name = "btnRates";
		System.Windows.Forms.Button button42 = this.btnRates;
		size = new System.Drawing.Size(70, 25);
		button42.Size = size;
		this.btnRates.TabIndex = 10;
		this.btnRates.Text = "Clear Rates";
		this.btnRates.UseVisualStyleBackColor = true;
		this.gboxProduct.Controls.Add(this.chkMaintainGridData);
		this.gboxProduct.Controls.Add(this.btnCriteriaLoader);
		this.gboxProduct.Controls.Add(this.Panel2);
		this.gboxProduct.Controls.Add(this.btnAddProduct);
		this.gboxProduct.Controls.Add(this.cboPO);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblPO);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.gboxProduct;
		location = new System.Drawing.Point(8, 164);
		groupBox17.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox18 = this.gboxProduct;
		size = new System.Drawing.Size(547, 84);
		groupBox18.Size = size;
		this.gboxProduct.TabIndex = 0;
		this.gboxProduct.TabStop = false;
		System.Windows.Forms.CheckBox checkBox15 = this.chkMaintainGridData;
		location = new System.Drawing.Point(108, 66);
		checkBox15.Location = location;
		this.chkMaintainGridData.Name = "chkMaintainGridData";
		System.Windows.Forms.CheckBox checkBox16 = this.chkMaintainGridData;
		size = new System.Drawing.Size(192, 17);
		checkBox16.Size = size;
		this.chkMaintainGridData.TabIndex = 21;
		this.chkMaintainGridData.Text = "Maintain grid sequence on PO load";
		this.chkMaintainGridData.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button43 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(499, 41);
		button43.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button44 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button44.Size = size;
		this.btnCriteriaLoader.TabIndex = 20;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.UiCtrlSessions1);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(333, 38);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(160, 35);
		panel5.Size = size;
		this.Panel2.TabIndex = 10;
		this.UiCtrlSessions1.Action = null;
		this.UiCtrlSessions1.DispatchProducts = null;
		Candela.uiCtrlSessions uiCtrlSessions2 = this.UiCtrlSessions1;
		location = new System.Drawing.Point(3, 2);
		uiCtrlSessions2.Location = location;
		this.UiCtrlSessions1.Name = "UiCtrlSessions1";
		this.UiCtrlSessions1.PhysicalInvChecks = null;
		this.UiCtrlSessions1.ResetPhysical = false;
		Candela.uiCtrlSessions uiCtrlSessions3 = this.UiCtrlSessions1;
		size = new System.Drawing.Size(147, 29);
		uiCtrlSessions3.Size = size;
		this.UiCtrlSessions1.STRAction = null;
		this.UiCtrlSessions1.SupplierInvoice = null;
		this.UiCtrlSessions1.TabIndex = 12;
		this.UiCtrlSessions1.TblUpdates = null;
		this.UiCtrlSessions1.UseFor = "GRN";
		this.btnAddProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddProduct.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProduct.BackgroundImage");
		this.btnAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProduct.ImageKey = "Help.ico";
		System.Windows.Forms.Button button45 = this.btnAddProduct;
		location = new System.Drawing.Point(307, 16);
		button45.Location = location;
		this.btnAddProduct.Name = "btnAddProduct";
		System.Windows.Forms.Button button46 = this.btnAddProduct;
		size = new System.Drawing.Size(20, 20);
		button46.Size = size;
		this.btnAddProduct.TabIndex = 11;
		this.btnAddProduct.TabStop = false;
		this.btnAddProduct.Tag = "HideText";
		this.btnAddProduct.Text = " F";
		this.btnAddProduct.UseVisualStyleBackColor = true;
		gridEXLayout2.LayoutString = resources.GetString("cboPO_DesignTimeLayout.LayoutString");
		this.cboPO.DesignTimeLayout = gridEXLayout2;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboPO;
		location = new System.Drawing.Point(108, 42);
		multiColumnCombo.Location = location;
		this.cboPO.Name = "cboPO";
		this.cboPO.SelectedIndex = -1;
		this.cboPO.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboPO;
		size = new System.Drawing.Size(196, 20);
		multiColumnCombo2.Size = size;
		this.cboPO.TabIndex = 3;
		this.cboPO.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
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
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(108, 16);
		obj.Location = location;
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
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(196, 20);
		obj2.Size = size;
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
		System.Windows.Forms.CheckBox checkBox17 = this.chkKeepFocus;
		location = new System.Drawing.Point(452, 18);
		checkBox17.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox18 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox18.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkHoldProduct;
		location = new System.Drawing.Point(333, 18);
		checkBox19.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox20 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox20.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.lblPO;
		location = new System.Drawing.Point(5, 49);
		label9.Location = location;
		this.lblPO.Name = "lblPO";
		System.Windows.Forms.Label label10 = this.lblPO;
		size = new System.Drawing.Size(97, 13);
		label10.Size = size;
		this.lblPO.TabIndex = 10;
		this.lblPO.Text = "Purchase Order";
		System.Windows.Forms.Label label11 = this.lblProduct;
		location = new System.Drawing.Point(5, 16);
		label11.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label12 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.chkMargin);
		this.GroupBox5.Controls.Add(this.chkProductDetail);
		this.GroupBox5.Controls.Add(this.chkDiscount);
		this.GroupBox5.Controls.Add(this.chkFOC);
		this.GroupBox5.Controls.Add(this.chkPOHistory);
		this.GroupBox5.Controls.Add(this.chkConversionDetail);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox5;
		location = new System.Drawing.Point(561, 164);
		groupBox19.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox5;
		size = new System.Drawing.Size(440, 84);
		groupBox20.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.CheckBox checkBox21 = this.chkMargin;
		location = new System.Drawing.Point(216, 60);
		checkBox21.Location = location;
		this.chkMargin.Name = "chkMargin";
		System.Windows.Forms.CheckBox checkBox22 = this.chkMargin;
		size = new System.Drawing.Size(203, 18);
		checkBox22.Size = size;
		this.chkMargin.TabIndex = 5;
		this.chkMargin.Text = "Show Margin Column";
		this.chkMargin.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkProductDetail;
		location = new System.Drawing.Point(10, 14);
		checkBox23.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox24 = this.chkProductDetail;
		size = new System.Drawing.Size(187, 18);
		checkBox24.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkDiscount;
		location = new System.Drawing.Point(216, 14);
		checkBox25.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox26 = this.chkDiscount;
		size = new System.Drawing.Size(226, 17);
		checkBox26.Size = size;
		this.chkDiscount.TabIndex = 3;
		this.chkDiscount.Text = "Show Discount and Sales Tax Detail";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkFOC;
		location = new System.Drawing.Point(10, 61);
		checkBox27.Location = location;
		this.chkFOC.Name = "chkFOC";
		System.Windows.Forms.CheckBox checkBox28 = this.chkFOC;
		size = new System.Drawing.Size(176, 17);
		checkBox28.Size = size;
		this.chkFOC.TabIndex = 2;
		this.chkFOC.Text = "Show FOC Column";
		this.chkFOC.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chkPOHistory;
		location = new System.Drawing.Point(10, 37);
		checkBox29.Location = location;
		this.chkPOHistory.Name = "chkPOHistory";
		System.Windows.Forms.CheckBox checkBox30 = this.chkPOHistory;
		size = new System.Drawing.Size(186, 18);
		checkBox30.Size = size;
		this.chkPOHistory.TabIndex = 1;
		this.chkPOHistory.Text = "Show PO History";
		this.chkPOHistory.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chkConversionDetail;
		location = new System.Drawing.Point(216, 37);
		checkBox31.Location = location;
		this.chkConversionDetail.Name = "chkConversionDetail";
		System.Windows.Forms.CheckBox checkBox32 = this.chkConversionDetail;
		size = new System.Drawing.Size(226, 17);
		checkBox32.Size = size;
		this.chkConversionDetail.TabIndex = 4;
		this.chkConversionDetail.Text = "Show Conversion Detail";
		this.chkConversionDetail.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.GroupBox9);
		this.GroupBox1.Controls.Add(this.lblAdvanceTaxConversion);
		this.GroupBox1.Controls.Add(this.txtPurchaseTax);
		this.GroupBox1.Controls.Add(this.Label16);
		this.GroupBox1.Controls.Add(this.btnApplyDiscountFinal);
		this.GroupBox1.Controls.Add(this.Label15);
		this.GroupBox1.Controls.Add(this.txtAdjustmentAmountFinal);
		this.GroupBox1.Controls.Add(this.btnApplySalesTax);
		this.GroupBox1.Controls.Add(this.btnApplyDiscount);
		this.GroupBox1.Controls.Add(this.UiCtrlAddSupplier1);
		this.GroupBox1.Controls.Add(this.rdoCredit);
		this.GroupBox1.Controls.Add(this.rdoCash);
		this.GroupBox1.Controls.Add(this.dtpDueDate);
		this.GroupBox1.Controls.Add(this.dtpBillDate);
		this.GroupBox1.Controls.Add(this.dtpDate);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label11);
		this.GroupBox1.Controls.Add(this.Label101);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.Label14);
		this.GroupBox1.Controls.Add(this.Label13);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.lblAddress);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtTotalAmount);
		this.GroupBox1.Controls.Add(this.txtSalesTax);
		this.GroupBox1.Controls.Add(this.txtFreightExpense);
		this.GroupBox1.Controls.Add(this.txtBillNo);
		this.GroupBox1.Controls.Add(this.txtSalesTaxPercent);
		this.GroupBox1.Controls.Add(this.txtLoadingExpense);
		this.GroupBox1.Controls.Add(this.txtAdjustmentAmount);
		this.GroupBox1.Controls.Add(this.txtInvoiceAmount);
		this.GroupBox1.Controls.Add(this.txtOtherExpense);
		this.GroupBox1.Controls.Add(this.txtInvoiceNo);
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.lblIssueDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox21.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox1;
		size = new System.Drawing.Size(993, 155);
		groupBox22.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox9.Controls.Add(this.rdoAdTaxPerc);
		this.GroupBox9.Controls.Add(this.rdoAdTaxVal);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox9;
		location = new System.Drawing.Point(815, 66);
		groupBox23.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox9;
		size = new System.Drawing.Size(172, 28);
		groupBox24.Size = size;
		this.GroupBox9.TabIndex = 29;
		this.GroupBox9.TabStop = false;
		this.rdoAdTaxPerc.AutoSize = true;
		this.rdoAdTaxPerc.Checked = true;
		this.rdoAdTaxPerc.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoAdTaxPerc;
		location = new System.Drawing.Point(6, 7);
		radioButton11.Location = location;
		this.rdoAdTaxPerc.Name = "rdoAdTaxPerc";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoAdTaxPerc;
		size = new System.Drawing.Size(80, 17);
		radioButton12.Size = size;
		this.rdoAdTaxPerc.TabIndex = 27;
		this.rdoAdTaxPerc.TabStop = true;
		this.rdoAdTaxPerc.Text = "Percentage";
		this.rdoAdTaxPerc.UseVisualStyleBackColor = true;
		this.rdoAdTaxVal.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoAdTaxVal;
		location = new System.Drawing.Point(110, 8);
		radioButton13.Location = location;
		this.rdoAdTaxVal.Name = "rdoAdTaxVal";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoAdTaxVal;
		size = new System.Drawing.Size(52, 17);
		radioButton14.Size = size;
		this.rdoAdTaxVal.TabIndex = 28;
		this.rdoAdTaxVal.Text = "Value";
		this.rdoAdTaxVal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.lblAdvanceTaxConversion;
		location = new System.Drawing.Point(708, 77);
		label13.Location = location;
		this.lblAdvanceTaxConversion.Name = "lblAdvanceTaxConversion";
		System.Windows.Forms.Label label14 = this.lblAdvanceTaxConversion;
		size = new System.Drawing.Size(98, 16);
		label14.Size = size;
		this.lblAdvanceTaxConversion.TabIndex = 26;
		this.lblAdvanceTaxConversion.Text = "Advance Tax";
		System.Windows.Forms.TextBox textBox9 = this.txtPurchaseTax;
		location = new System.Drawing.Point(815, 20);
		textBox9.Location = location;
		this.txtPurchaseTax.MaxLength = 50;
		this.txtPurchaseTax.Name = "txtPurchaseTax";
		System.Windows.Forms.TextBox textBox10 = this.txtPurchaseTax;
		size = new System.Drawing.Size(99, 20);
		textBox10.Size = size;
		this.txtPurchaseTax.TabIndex = 16;
		this.txtPurchaseTax.Tag = "";
		this.txtPurchaseTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label15 = this.Label16;
		location = new System.Drawing.Point(889, 101);
		label15.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label16 = this.Label16;
		size = new System.Drawing.Size(25, 14);
		label16.Size = size;
		this.Label16.TabIndex = 25;
		this.Label16.Text = "Val";
		this.btnApplyDiscountFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this.btnApplyDiscountFinal;
		location = new System.Drawing.Point(921, 45);
		button47.Location = location;
		this.btnApplyDiscountFinal.Name = "btnApplyDiscountFinal";
		System.Windows.Forms.Button button48 = this.btnApplyDiscountFinal;
		size = new System.Drawing.Size(65, 22);
		button48.Size = size;
		this.btnApplyDiscountFinal.TabIndex = 19;
		this.btnApplyDiscountFinal.Text = "Apply Disc";
		this.btnApplyDiscountFinal.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnApplyDiscountFinal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label17 = this.Label15;
		location = new System.Drawing.Point(708, 51);
		label17.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label18 = this.Label15;
		size = new System.Drawing.Size(89, 13);
		label18.Size = size;
		this.Label15.TabIndex = 24;
		this.Label15.Text = "Adj Amount Final";
		System.Windows.Forms.TextBox textBox11 = this.txtAdjustmentAmountFinal;
		location = new System.Drawing.Point(815, 45);
		textBox11.Location = location;
		this.txtAdjustmentAmountFinal.MaxLength = 50;
		this.txtAdjustmentAmountFinal.Name = "txtAdjustmentAmountFinal";
		System.Windows.Forms.TextBox textBox12 = this.txtAdjustmentAmountFinal;
		size = new System.Drawing.Size(99, 20);
		textBox12.Size = size;
		this.txtAdjustmentAmountFinal.TabIndex = 18;
		this.txtAdjustmentAmountFinal.Tag = "";
		this.txtAdjustmentAmountFinal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button49 = this.btnApplySalesTax;
		location = new System.Drawing.Point(921, 16);
		button49.Location = location;
		this.btnApplySalesTax.Name = "btnApplySalesTax";
		System.Windows.Forms.Button button50 = this.btnApplySalesTax;
		size = new System.Drawing.Size(65, 22);
		button50.Size = size;
		this.btnApplySalesTax.TabIndex = 17;
		this.btnApplySalesTax.Text = "Apply ST";
		this.btnApplySalesTax.UseVisualStyleBackColor = true;
		this.btnApplyDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this.btnApplyDiscount;
		location = new System.Drawing.Point(637, 123);
		button51.Location = location;
		this.btnApplyDiscount.Name = "btnApplyDiscount";
		System.Windows.Forms.Button button52 = this.btnApplyDiscount;
		size = new System.Drawing.Size(65, 22);
		button52.Size = size;
		this.btnApplyDiscount.TabIndex = 15;
		this.btnApplyDiscount.Text = "Apply Disc";
		this.btnApplyDiscount.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnApplyDiscount.UseVisualStyleBackColor = true;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(302, 21);
		uiCtrlAddSupplier2.Location = location;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(19, 21);
		uiCtrlAddSupplier3.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = this.cboSupplier;
		this.UiCtrlAddSupplier1.TabIndex = 21;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplier;
		location = new System.Drawing.Point(66, 20);
		comboBox5.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplier;
		size = new System.Drawing.Size(234, 21);
		comboBox6.Size = size;
		this.cboSupplier.TabIndex = 0;
		this.rdoCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoCredit;
		location = new System.Drawing.Point(404, 73);
		radioButton15.Location = location;
		this.rdoCredit.Name = "rdoCredit";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoCredit;
		size = new System.Drawing.Size(52, 17);
		radioButton16.Size = size;
		this.rdoCredit.TabIndex = 7;
		this.rdoCredit.Text = "Credit";
		this.rdoCredit.UseVisualStyleBackColor = true;
		this.rdoCash.AutoSize = true;
		this.rdoCash.Checked = true;
		this.rdoCash.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.RadioButton radioButton17 = this.rdoCash;
		location = new System.Drawing.Point(337, 73);
		radioButton17.Location = location;
		this.rdoCash.Name = "rdoCash";
		System.Windows.Forms.RadioButton radioButton18 = this.rdoCash;
		size = new System.Drawing.Size(49, 17);
		radioButton18.Size = size;
		this.rdoCash.TabIndex = 6;
		this.rdoCash.TabStop = true;
		this.rdoCash.Text = "Cash";
		this.rdoCash.UseVisualStyleBackColor = true;
		this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDueDate;
		location = new System.Drawing.Point(333, 45);
		dateTimePicker5.Location = location;
		this.dtpDueDate.Name = "dtpDueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDueDate;
		size = new System.Drawing.Size(145, 20);
		dateTimePicker6.Size = size;
		this.dtpDueDate.TabIndex = 5;
		this.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpBillDate;
		location = new System.Drawing.Point(66, 122);
		dateTimePicker7.Location = location;
		this.dtpBillDate.Name = "dtpBillDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpBillDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker8.Size = size;
		this.dtpBillDate.TabIndex = 4;
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpDate;
		location = new System.Drawing.Point(66, 71);
		dateTimePicker9.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker10.Size = size;
		this.dtpDate.TabIndex = 2;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(485, 80);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(88, 13);
		label20.Size = size;
		this.Label6.TabIndex = 19;
		this.Label6.Text = "Freight Expense";
		System.Windows.Forms.Label label21 = this.Label5;
		location = new System.Drawing.Point(484, 51);
		label21.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label22 = this.Label5;
		size = new System.Drawing.Size(89, 13);
		label22.Size = size;
		this.Label5.TabIndex = 19;
		this.Label5.Text = "Loading Expense";
		System.Windows.Forms.Label label23 = this.Label4;
		location = new System.Drawing.Point(484, 23);
		label23.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label24 = this.Label4;
		size = new System.Drawing.Size(89, 13);
		label24.Size = size;
		this.Label4.TabIndex = 19;
		this.Label4.Text = "Invoice Amount";
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(708, 126);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(89, 20);
		label26.Size = size;
		this.Label11.TabIndex = 19;
		this.Label11.Text = "Total Amount";
		System.Windows.Forms.Label label27 = this.Label101;
		location = new System.Drawing.Point(708, 102);
		label27.Location = location;
		this.Label101.Name = "Label101";
		System.Windows.Forms.Label label28 = this.Label101;
		size = new System.Drawing.Size(84, 14);
		label28.Size = size;
		this.Label101.TabIndex = 19;
		this.Label101.Text = "Advance Tax %";
		System.Windows.Forms.Label label29 = this.Label9;
		location = new System.Drawing.Point(708, 23);
		label29.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label30 = this.Label9;
		size = new System.Drawing.Size(73, 13);
		label30.Size = size;
		this.Label9.TabIndex = 19;
		this.Label9.Text = "Sales Tax(%)";
		System.Windows.Forms.Label label31 = this.Label8;
		location = new System.Drawing.Point(484, 126);
		label31.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label32 = this.Label8;
		size = new System.Drawing.Size(87, 13);
		label32.Size = size;
		this.Label8.TabIndex = 19;
		this.Label8.Text = "Adj Amount";
		System.Windows.Forms.Label label33 = this.Label7;
		location = new System.Drawing.Point(484, 102);
		label33.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label34 = this.Label7;
		size = new System.Drawing.Size(89, 13);
		label34.Size = size;
		this.Label7.TabIndex = 19;
		this.Label7.Text = "Other Expense";
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(330, 23);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(63, 13);
		label36.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Invoice No";
		System.Windows.Forms.Label label37 = this.lblSupplier;
		location = new System.Drawing.Point(5, 21);
		label37.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label38 = this.lblSupplier;
		size = new System.Drawing.Size(51, 13);
		label38.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.Label label39 = this.Label14;
		location = new System.Drawing.Point(5, 125);
		label39.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label40 = this.Label14;
		size = new System.Drawing.Size(64, 13);
		label40.Size = size;
		this.Label14.TabIndex = 18;
		this.Label14.Text = "Bill Date";
		System.Windows.Forms.Label label41 = this.Label13;
		location = new System.Drawing.Point(249, 47);
		label41.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label42 = this.Label13;
		size = new System.Drawing.Size(80, 13);
		label42.Size = size;
		this.Label13.TabIndex = 18;
		this.Label13.Text = "Due Date";
		System.Windows.Forms.Label label43 = this.Label12;
		location = new System.Drawing.Point(5, 99);
		label43.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label44 = this.Label12;
		size = new System.Drawing.Size(57, 13);
		label44.Size = size;
		this.Label12.TabIndex = 18;
		this.Label12.Text = "Bill No";
		System.Windows.Forms.Label label45 = this.lblAddress;
		location = new System.Drawing.Point(249, 105);
		label45.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label46 = this.lblAddress;
		size = new System.Drawing.Size(80, 16);
		label46.Size = size;
		this.lblAddress.TabIndex = 18;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.TextBox textBox13 = this.txtComments;
		location = new System.Drawing.Point(333, 102);
		textBox13.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox14 = this.txtComments;
		size = new System.Drawing.Size(146, 40);
		textBox14.Size = size;
		this.txtComments.TabIndex = 8;
		System.Windows.Forms.TextBox textBox15 = this.txtTotalAmount;
		location = new System.Drawing.Point(815, 125);
		textBox15.Location = location;
		this.txtTotalAmount.MaxLength = 50;
		this.txtTotalAmount.Name = "txtTotalAmount";
		System.Windows.Forms.TextBox textBox16 = this.txtTotalAmount;
		size = new System.Drawing.Size(171, 20);
		textBox16.Size = size;
		this.txtTotalAmount.TabIndex = 17;
		this.txtTotalAmount.Tag = "ReadOnly";
		this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtSalesTax;
		location = new System.Drawing.Point(921, 98);
		textBox17.Location = location;
		this.txtSalesTax.MaxLength = 50;
		this.txtSalesTax.Name = "txtSalesTax";
		System.Windows.Forms.TextBox textBox18 = this.txtSalesTax;
		size = new System.Drawing.Size(65, 20);
		textBox18.Size = size;
		this.txtSalesTax.TabIndex = 18;
		this.txtSalesTax.Tag = "";
		this.txtSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtFreightExpense;
		location = new System.Drawing.Point(575, 71);
		textBox19.Location = location;
		this.txtFreightExpense.MaxLength = 50;
		this.txtFreightExpense.Name = "txtFreightExpense";
		System.Windows.Forms.TextBox textBox20 = this.txtFreightExpense;
		size = new System.Drawing.Size(127, 20);
		textBox20.Size = size;
		this.txtFreightExpense.TabIndex = 12;
		this.txtFreightExpense.Tag = "";
		this.txtFreightExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox21 = this.txtBillNo;
		location = new System.Drawing.Point(66, 96);
		textBox21.Location = location;
		this.txtBillNo.MaxLength = 25;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox22 = this.txtBillNo;
		size = new System.Drawing.Size(156, 20);
		textBox22.Size = size;
		this.txtBillNo.TabIndex = 3;
		this.txtBillNo.Tag = "";
		System.Windows.Forms.TextBox textBox23 = this.txtSalesTaxPercent;
		location = new System.Drawing.Point(815, 99);
		textBox23.Location = location;
		this.txtSalesTaxPercent.MaxLength = 50;
		this.txtSalesTaxPercent.Name = "txtSalesTaxPercent";
		System.Windows.Forms.TextBox textBox24 = this.txtSalesTaxPercent;
		size = new System.Drawing.Size(65, 20);
		textBox24.Size = size;
		this.txtSalesTaxPercent.TabIndex = 20;
		this.txtSalesTaxPercent.Tag = "";
		this.txtSalesTaxPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox25 = this.txtLoadingExpense;
		location = new System.Drawing.Point(575, 45);
		textBox25.Location = location;
		this.txtLoadingExpense.MaxLength = 50;
		this.txtLoadingExpense.Name = "txtLoadingExpense";
		System.Windows.Forms.TextBox textBox26 = this.txtLoadingExpense;
		size = new System.Drawing.Size(127, 20);
		textBox26.Size = size;
		this.txtLoadingExpense.TabIndex = 11;
		this.txtLoadingExpense.Tag = "";
		this.txtLoadingExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox27 = this.txtAdjustmentAmount;
		location = new System.Drawing.Point(575, 125);
		textBox27.Location = location;
		this.txtAdjustmentAmount.MaxLength = 50;
		this.txtAdjustmentAmount.Name = "txtAdjustmentAmount";
		System.Windows.Forms.TextBox textBox28 = this.txtAdjustmentAmount;
		size = new System.Drawing.Size(56, 20);
		textBox28.Size = size;
		this.txtAdjustmentAmount.TabIndex = 14;
		this.txtAdjustmentAmount.Tag = "";
		this.txtAdjustmentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox29 = this.txtInvoiceAmount;
		location = new System.Drawing.Point(575, 20);
		textBox29.Location = location;
		this.txtInvoiceAmount.MaxLength = 50;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		System.Windows.Forms.TextBox textBox30 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(127, 20);
		textBox30.Size = size;
		this.txtInvoiceAmount.TabIndex = 10;
		this.txtInvoiceAmount.Tag = "ReadOnly";
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox31 = this.txtOtherExpense;
		location = new System.Drawing.Point(575, 98);
		textBox31.Location = location;
		this.txtOtherExpense.MaxLength = 50;
		this.txtOtherExpense.Name = "txtOtherExpense";
		System.Windows.Forms.TextBox textBox32 = this.txtOtherExpense;
		size = new System.Drawing.Size(127, 20);
		textBox32.Size = size;
		this.txtOtherExpense.TabIndex = 13;
		this.txtOtherExpense.Tag = "";
		this.txtOtherExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox33 = this.txtInvoiceNo;
		location = new System.Drawing.Point(404, 20);
		textBox33.Location = location;
		this.txtInvoiceNo.MaxLength = 25;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		System.Windows.Forms.TextBox textBox34 = this.txtInvoiceNo;
		size = new System.Drawing.Size(74, 20);
		textBox34.Size = size;
		this.txtInvoiceNo.TabIndex = 9;
		this.txtInvoiceNo.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox35 = this.txtBatchNo;
		location = new System.Drawing.Point(66, 45);
		textBox35.Location = location;
		this.txtBatchNo.MaxLength = 50;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox36 = this.txtBatchNo;
		size = new System.Drawing.Size(156, 20);
		textBox36.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label47 = this.Label2;
		location = new System.Drawing.Point(249, 77);
		label47.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label48 = this.Label2;
		size = new System.Drawing.Size(80, 16);
		label48.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Payment Mode";
		System.Windows.Forms.Label label49 = this.lblIssueDate;
		location = new System.Drawing.Point(5, 73);
		label49.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label50 = this.lblIssueDate;
		size = new System.Drawing.Size(61, 13);
		label50.Size = size;
		this.lblIssueDate.TabIndex = 10;
		this.lblIssueDate.Text = "Date";
		System.Windows.Forms.Label label51 = this.lblRefNo;
		location = new System.Drawing.Point(5, 48);
		label51.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label52 = this.lblRefNo;
		size = new System.Drawing.Size(65, 13);
		label52.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Batch No";
		this.btnHelpForKeys.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelpForKeys.Image = (System.Drawing.Image)resources.GetObject("btnHelpForKeys.Image");
		System.Windows.Forms.Button button53 = this.btnHelpForKeys;
		location = new System.Drawing.Point(919, 0);
		button53.Location = location;
		this.btnHelpForKeys.Name = "btnHelpForKeys";
		this.btnHelpForKeys.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.Button button54 = this.btnHelpForKeys;
		size = new System.Drawing.Size(21, 22);
		button54.Size = size;
		this.btnHelpForKeys.TabIndex = 52;
		this.btnHelpForKeys.UseVisualStyleBackColor = true;
		this.TabGRN.Controls.Add(this.TabPgPurchaseOrder);
		this.TabGRN.Controls.Add(this.TabpgRecords);
		this.TabGRN.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabGRN = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN.Location = location;
		System.Windows.Forms.TabControl tabGRN2 = this.TabGRN;
		margin = new System.Windows.Forms.Padding(0);
		tabGRN2.Margin = margin;
		this.TabGRN.Name = "TabGRN";
		System.Windows.Forms.TabControl tabGRN3 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN3.Padding = location;
		this.TabGRN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRN4 = this.TabGRN;
		size = new System.Drawing.Size(1020, 554);
		tabGRN4.Size = size;
		this.TabGRN.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.TabGRN.TabIndex = 1;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 604);
		this.ClientSize = size;
		this.Controls.Add(this.btnHelpForKeys);
		this.Controls.Add(this.TabGRN);
		this.Controls.Add(this.pnlMain);
		this.KeyPreview = true;
		this.Name = "frmGRN";
		this.Text = "Goods Receipt Note";
		this.pnlMain.ResumeLayout(false);
		this.pnlMain.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.grpHolding.ResumeLayout(false);
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.PerformLayout();
		this.grpSearchLoader.ResumeLayout(false);
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.Retailprice_Panel.ResumeLayout(false);
		this.Retailprice_Panel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.cboPO).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.TabGRN.ResumeLayout(false);
		this.ResumeLayout(false);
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
			if (chkSequance.Checked)
			{
				hashtable2.Add("Sort Option", "Pk_id");
			}
			else
			{
				hashtable2.Add("Sort Option", "prod_code");
			}
			hashtable2.Add("Left Margin", LeftMargin);
			hashtable2.Add("Right Margin", RightMargin);
			hashtable2.Add("Top Margin", TopMargin);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportNewPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("mPos_Code", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.POSCode == null, "", ModUtlVariables.gObjUserInfo.POSCode)));
			hashtable.Add("strAdjment", mobjModel.adjustment_amount);
			hashtable.Add("strsaletax", mobjModel.sales_tax);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseNew.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddWitOutCostReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("mPos_Code", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.POSCode == null, "", ModUtlVariables.gObjUserInfo.POSCode)));
			hashtable.Add("strAdjment", mobjModel.adjustment_amount);
			hashtable.Add("strsaletax", mobjModel.sales_tax);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseNewWithOutCost.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchase.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void FunAddRacksAsReportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseWithRacks.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAdd3InchReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchase3Inch.rpt");
			hashtable.Add("Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("PoIds", mobjModel.invoice_id);
			hashtable.Add("ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			reportViewerFor.InvoiceType = "Purchase3InchGRN";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddNewReportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptNewPurchase.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("BypassFOCTax", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)));
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FunAddReportParameters_GRNDiscount()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptGRNWithDiscount.rpt");
			hashtable.Add("@GRNID", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("@GRNDate", Strings.Format(dtpDate.Value, "yyyy/MM/dd"));
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddNewReportParameters_BatchExpiry()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptNewPurchaseBatchExpiry.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("BypassFOCTax", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)));
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddNewReportParameters_WithholdingTax()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptNewPurchaseWithholdingTax.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("BypassFOCTax", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)));
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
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

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].FormatString = "";
					grdAllRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[1].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[26].Visible = false;
				int num5 = grdAllRecords.RootTable.Columns.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num6].Width = 100;
					num6++;
				}
				grdAllRecords.RootTable.Columns[25].Visible = true;
				grdAllRecords.RootTable.Columns[25].Caption = "Supplier Name";
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[6].Visible = true;
					grdAllRecords.RootTable.Columns[7].Visible = true;
				}
				grdAllRecords.RootTable.Columns[28].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[29].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[28].Caption = "Creation Date";
				grdAllRecords.RootTable.Columns[29].Caption = "Last Modified Date";
				grdAllRecords.RootTable.Columns[28].Visible = true;
				grdAllRecords.RootTable.Columns[29].Visible = true;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
			LastMode = Mode;
			rdoCash.Enabled = true;
			rdoCredit.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				cboPO.Enabled = true;
				LocationMapping.Visible = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				LocationMapping.Visible = false;
				btnAddSerializedInventory.Visible = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCost"] == null))
					{
						btnCriteriaLoader.Enabled = false;
					}
					else
					{
						btnCriteriaLoader.Enabled = true;
					}
				}
				else
				{
					btnCriteriaLoader.Enabled = true;
				}
				cboSupplier.Enabled = true;
				UiCtrlAddSupplier1.Visible = true;
				btnHold.Enabled = true;
				btnHIRetrieve.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCost"] == null))
					{
						cboPO.Enabled = false;
					}
					else
					{
						cboPO.Enabled = true;
					}
				}
				else
				{
					cboPO.Enabled = true;
				}
				CheckFileNumberForButtonDisable();
				btnGenerateBarcode.Enabled = false;
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = true;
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
				btnReports.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					uiCtrlProductCode.Enabled = false;
					UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
					UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
					btnCriteriaLoader.Enabled = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnAddSerializedInventory.Visible = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Serialized_Inventory").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					btnAddSerializedInventory.Visible = true;
				}
				else
				{
					btnAddSerializedInventory.Visible = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					if (mobjControlList["productEntryOnPO"] != null)
					{
						uiCtrlProductCode.Enabled = true;
						UiCtrlSessions1.btnOpenMergedSessions.Enabled = true;
						UiCtrlSessions1.btnMergeAllSessions.Enabled = true;
					}
					else
					{
						uiCtrlProductCode.Enabled = false;
						UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
						UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
						btnCriteriaLoader.Enabled = false;
					}
				}
				btnCriteriaLoader.Enabled = false;
				cboPO.Enabled = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
					btnSave.Enabled = false;
					btnNew.Enabled = true;
				}
				else
				{
					if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
					{
						btnSave.Enabled = false;
						btnUpdate.Enabled = false;
						btnCancel.Enabled = false;
						btnDelete.Enabled = false;
					}
					else
					{
						btnNew.Enabled = true;
						btnSave.Enabled = false;
						btnUpdate.Enabled = true;
						btnCancel.Enabled = false;
					}
					if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
					{
						btnUpdate.Enabled = false;
					}
				}
				btnGenerateBarcode.Enabled = true;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
					{
						btnDelete.Enabled = false;
					}
					else
					{
						btnDelete.Enabled = true;
					}
					if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
					{
						btnDelete.Enabled = false;
					}
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReports.Enabled = false;
					UiCtrlGridBar2.btnPrint.Enabled = false;
					UiCtrlGridBar1.btnPrint.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
					UiCtrlGridBar2.btnPrint.Enabled = true;
					UiCtrlGridBar1.btnPrint.Enabled = true;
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
					UiCtrlGridBar1.btnCSV.Enabled = true;
					UiCtrlGridBar2.btnCSV.Enabled = true;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0))
				{
					LocationMapping.Visible = true;
				}
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				LocationMapping.Visible = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				cboPO.Enabled = true;
				grdAllRecords.Focus();
				btnGenerateBarcode.Enabled = true;
				if (mobjControlList["btnPrint"] != null)
				{
					btnReports.Enabled = true;
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				btnReports.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
			}
			if (mobjControlList["grpHolding"] == null)
			{
				grpHolding.Enabled = false;
			}
			else
			{
				grpHolding.Enabled = true;
			}
			if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = false;
				btnAddProduct.Enabled = false;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = true;
			}
			if (mobjControlList["Disable Date"] != null)
			{
				dtpDate.Enabled = false;
			}
			else
			{
				dtpDate.Enabled = true;
			}
			if (mobjControlList["EditableST"] == null)
			{
				btnApplySalesTax.Enabled = false;
			}
			else
			{
				btnApplySalesTax.Enabled = true;
			}
			if (mobjControlList["AllowFOCDisc"] == null)
			{
				btnApplyDiscount.Enabled = false;
				btnApplyDiscountFinal.Enabled = false;
			}
			else
			{
				btnApplyDiscount.Enabled = true;
				btnApplyDiscountFinal.Enabled = true;
			}
			if ((mobjControlList["RestrictCreditEntry"] != null || mobjControlList["RestrictCashEntry"] != null) && 0 == 0)
			{
				if ((mobjControlList["RestrictCreditEntry"] != null && mobjControlList["RestrictCashEntry"] != null) ? true : false)
				{
					btnSave.Enabled = false;
					rdoCash.Checked = false;
					rdoCredit.Checked = false;
					rdoCash.Enabled = false;
					rdoCredit.Enabled = false;
					btnHold.Enabled = false;
					btnHIRetrieve.Enabled = false;
				}
				else if (mobjControlList["RestrictCashEntry"] != null)
				{
					rdoCash.Enabled = false;
					rdoCash.Checked = false;
					rdoCredit.Checked = true;
				}
				else if (mobjControlList["RestrictCreditEntry"] != null)
				{
					rdoCredit.Enabled = false;
					rdoCredit.Checked = false;
					rdoCash.Checked = true;
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
		checked
		{
			try
			{
				Mode = 1;
				if (TabGRN.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0 && new GRNDAL().IsPosting_Exists(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), ForSave: false, DateTime.MinValue))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("You can not delete GRN when Posting exists");
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new GRNDAL().Deleted(mobjModel))
					{
						try
						{
							string text = Application.StartupPath + "\\GRNAttachments";
							if (File.Exists(text + "\\" + AttachmentName))
							{
								File.Delete(text + "\\" + AttachmentName);
							}
							objdall.SendSMS("SMS-GRN-003;SMS-GRN-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[31], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?BatchNo?=" + mobjModel.batch_no + ";?SupplierName?=" + cboSupplier.Text + "", mobjModel.supplier_id);
						}
						catch (Exception ex2)
						{
							ProjectData.SetProjectError(ex2);
							Exception ex3 = ex2;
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
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
				ProjectData.ClearProjectError();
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
			DataTable all2 = new SupplierDAL().GetAll();
			DataRow dataRow3 = all2.NewRow();
			dataRow3["Supplier ID"] = 0;
			dataRow3["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow3, 0);
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = all2;
			FillPO();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	private void FillPO()
	{
		try
		{
			dtPO = null;
			dtPO = new GRNDAL().GetPO();
			DataRow dataRow = dtPO.NewRow();
			cboPO.DisplayMember = "po_no";
			cboPO.ValueMember = "poid";
			dataRow["po_id"] = 0;
			dataRow["po_no"] = ModUtlVariables.gstrComboZeroIndexString;
			dtPO.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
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
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type"), "1", TextCompare: false) == 0)
			{
				DateTime dateTime = Conversions.ToDate(Conversions.ToString(dtpDate.Value.Date) + " " + CBOCollectionDAL.GetServerDateTime().ToShortTimeString());
			}
			mobjModel = new SupplierInvoice();
			SupplierInvoice supplierInvoice = mobjModel;
			if (Mode == 0)
			{
				supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			DateTime dateTime2;
			if (DateTime.Compare(dtpDate.Value.Date, PrevInvDate.Date) != 0)
			{
				dateTime2 = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				dateTime2 = PrevInvDate;
				if (Mode == 0)
				{
					dateTime2 = CBOCollectionDAL.GetServerDateTime();
				}
				supplierInvoice.transaction_time = Conversions.ToDate(Strings.Format(dateTime2, "hh:mm:ss tt"));
			}
			SupplierInvoice supplierInvoice2 = supplierInvoice;
			int year = dtpDate.Value.Year;
			int month = dtpDate.Value.Month;
			int day = dtpDate.Value.Day;
			DateTime dateTime3 = supplierInvoice.transaction_time;
			DateTime transaction_time = new DateTime(year, month, day, dateTime3.Hour, supplierInvoice.transaction_time.Minute, supplierInvoice.transaction_time.Second);
			supplierInvoice2.transaction_time = transaction_time;
			supplierInvoice.invoice_id = Conversions.ToInteger(Interaction.IIf(Mode == 0, CommonDAL.GetInvoiceID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), intPkId));
			supplierInvoice.Supp_Account_id = Conversions.ToInteger(txtInvoiceNo.Tag);
			supplierInvoice.batch_no = Conversions.ToInteger(Interaction.IIf(Mode == 0, CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase), Strings.Trim(txtBatchNo.Text)));
			supplierInvoice.invoice_no = Strings.Trim(txtInvoiceNo.Text);
			dateTime3 = (supplierInvoice.invoice_date = new DateTime(dtpDate.Value.Year, dtpDate.Value.Month, dtpDate.Value.Day, dateTime2.Hour, dateTime2.Minute, dateTime2.Second));
			supplierInvoice.prev_invoice_date = Conversions.ToDate(Interaction.IIf(Mode == 0, supplierInvoice.invoice_date, PrevInvDate));
			supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			supplierInvoice.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
			supplierInvoice.invoice_amount = Math.Round(Conversion.Val(txtInvoiceAmount.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.total_amount = Math.Round(Conversion.Val(txtTotalAmount.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.payment_mode = Conversions.ToString(Interaction.IIf(rdoCash.Checked, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), global::Utility.Utility.EnumSaleTransactionType.Credit.ToString()));
			supplierInvoice.due_date = dtpDueDate.Value.Date;
			supplierInvoice.bill_no = Strings.Trim(txtBillNo.Text);
			supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
			supplierInvoice.bill_date = dtpBillDate.Value.Date;
			supplierInvoice.adjustment_amount = Conversion.Val(txtAdjustmentAmount.Text);
			supplierInvoice.GRNHoldingName = CurrentFile.ToString();
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				supplierInvoice.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			supplierInvoice.po_id = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0, 0, Conversion.Val(Strings.Trim(Conversions.ToString(cboPO.Value)))));
			supplierInvoice.sales_tax = Math.Round(Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.GRN_Comment = txtComments.Text;
			supplierInvoice.LoadingExp = Math.Round(Conversion.Val(txtLoadingExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.FreightExp = Math.Round(Conversion.Val(txtFreightExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.OtherExp = Math.Round(Conversion.Val(txtOtherExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
			supplierInvoice.UserType = usertype;
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				supplierInvoice.DeletedIDs = strDeletedIds.Remove(0, 1);
			}
			dataTable = (DataTable)grdDtlRecords.DataSource;
			if (Mode == 0)
			{
				dataTable.AcceptChanges();
				FillDetail(ref mobjModel, dataTable, "New");
			}
			else
			{
				dataTable2 = dataTable.GetChanges(DataRowState.Modified);
				dataTable3 = dataTable.GetChanges(DataRowState.Added);
				if ((dataTable2 != null && dataTable2.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref mobjModel, dataTable2, "Modified");
				}
				if ((dataTable3 != null && dataTable3.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref mobjModel, dataTable3, "Added");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "dtCopy", TextCompare: false) == 0)
				{
					FillDetail(ref mobjModel, dtCopy, "New");
				}
				else if ((dataTable2 == null && mobjModel.lstProInventory.Count == 0) ? true : false)
				{
					dataTable.AcceptChanges();
					FillDetail(ref mobjModel, dataTable, "Modified");
				}
			}
			supplierInvoice.UpdateR_Price = updatedRetailValue;
			supplierInvoice.User = ModUtlVariables.gObjUserInfo;
			supplierInvoice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			supplierInvoice.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
			supplierInvoice.ActivityLog.LogGroup = "Purchase";
			supplierInvoice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			supplierInvoice.ActivityLog.Source = "GRN";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (dtBatchDetail.Columns.Count == 0)
					{
						DataColumn column = new DataColumn("BatchNo", typeof(string));
						dtBatchDetail.Columns.Add(column);
						DataColumn column2 = new DataColumn("ExpiryDate", typeof(DateTime));
						dtBatchDetail.Columns.Add(column2);
						DataColumn column3 = new DataColumn("Quantity", typeof(double));
						dtBatchDetail.Columns.Add(column3);
						DataColumn column4 = new DataColumn("ProductItemID", typeof(int));
						dtBatchDetail.Columns.Add(column4);
					}
					if (row.RowState == DataRowState.Deleted)
					{
						continue;
					}
					DataRow[] array = dtBatchDetail.Select("ProductItemID=" + row[1].ToString());
					if (array.Length != 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[34].ToString(), string.Empty, TextCompare: false) == 0)
					{
						continue;
					}
					if (Mode == 1)
					{
						string empty = string.Empty;
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select  count(BatchNo) from tblBatchDetail where ShopID = " + Conversions.ToString(supplierInvoice.shop_id), " and TransactionRefNo = '"), Conversions.ToString(supplierInvoice.batch_no)), "' and TransactionType = 'GRN' and BatchNo='"), row[34].ToString().Replace("'", "''")), "' and ProductItemID="), row[1]), ""));
						count = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						if (count > 0)
						{
							continue;
						}
					}
					DataRow dataRow2 = dtBatchDetail.NewRow();
					dataRow2["BatchNo"] = row[34].ToString();
					dataRow2["ExpiryDate"] = RuntimeHelpers.GetObjectValue(row[35]);
					dataRow2["Quantity"] = RuntimeHelpers.GetObjectValue(row[33]);
					dataRow2["ProductItemID"] = RuntimeHelpers.GetObjectValue(row[1]);
					dtBatchDetail.Rows.Add(dataRow2);
				}
				supplierInvoice.dtBatchDetails = dtBatchDetail;
			}
			if (!dtpDate.Enabled)
			{
				supplierInvoice.DisableDate = true;
			}
			else
			{
				supplierInvoice.DisableDate = false;
			}
			supplierInvoice.dtRFIDs = dtRFIDs;
			supplierInvoice = null;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
		finally
		{
			Cursor.Current = Cursors.Default;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetail(ref SupplierInvoice mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = mObjModel.invoice_date;
					supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Item_ID"]));
					supplierInvoice.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Unit Qty"])), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.quantity_perunit = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Qty/Unit"])), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.comments = dtSet.Rows[num2]["Comments"].ToString();
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Rate"])), 6);
					string obj = dtSet.Rows[num2]["Cost Price"].ToString();
					ProductionInventory proInv = supplierInvoice.ProInv;
					double result = proInv.Product_Unit_Price;
					double.TryParse(obj, out result);
					proInv.Product_Unit_Price = result;
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(supplierInvoice.ProInv.Product_Unit_Price, 6);
					supplierInvoice.ProInv.Product_Discount_amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Disc Amt"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Disc Amt"]))),
						6
					}, null, null, null));
					ProductionInventory proInv2 = supplierInvoice.ProInv;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					DataRow dataRow = dtSet.Rows[num2];
					string columnName = "ST Amt";
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow[columnName]);
					array[1] = 6;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, false };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					proInv2.Sale_Tax_Amount = Conversions.ToDouble(value);
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						supplierInvoice.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
					}
					supplierInvoice.ProInv.product_ref_no = dtSet.Rows[num2]["FOC"].ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtSet.Rows[num2]["Expiry Date"].ToString(), "", TextCompare: false) != 0)
					{
						supplierInvoice.ProInv.expiry_date = Conversions.ToDate(dtSet.Rows[num2]["Expiry Date"]);
					}
					supplierInvoice.ProInv.Product_distcount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Disc%"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Disc%"]))),
						6
					}, null, null, null));
					supplierInvoice.ProInv.Product_Sampling = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sampling"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sampling"]))));
					supplierInvoice.ProInv.Product_scheme = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Scheme"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Scheme"]))));
					supplierInvoice.ProInv.product_batch_no = dtSet.Rows[num2]["Product Batch No"].ToString();
					supplierInvoice.ProInv.Purchase_qty = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Pack Qty"])), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.Purchase_Unit = dtSet.Rows[num2]["Unit"].ToString();
					supplierInvoice.ProInv.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Qty/Unit"]));
					supplierInvoice.ProInv.Sale_Tax = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["ST%"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["ST%"]))),
						6
					}, null, null, null));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Tax At Retail Price"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Tax At Retail Price"])) == 0.0)
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					}
					else
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
					}
					supplierInvoice.ProInv.price = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["R Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["R Price"]))),
						6
					}, null, null, null));
					supplierInvoice.ProInv.N_Rate = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["N Rate"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["N Rate"]))),
						6
					}, null, null, null));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(44))))
					{
						supplierInvoice.ProInv.pro_Weight = 0;
					}
					else
					{
						supplierInvoice.ProInv.pro_Weight = (int)Math.Round(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(44))), global::Utility.Utility.gintQtyRound));
					}
					supplierInvoice.ProInv.RowState = RowState;
					supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(Conversions.ToInteger(dtSet.Rows[num2]["Product_ID"])));
					supplierInvoice.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Total Amt"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Total Amt"]))),
						6
					}, null, null, null));
					supplierInvoice.GRNHoldingName = CurrentFile.ToString();
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num2++;
				}
				supplierInvoice = null;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				throw ex3;
			}
		}
	}

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		DataRow dataRow = null;
		DataRow dataRow2 = null;
		try
		{
			try
			{
				datalogentry = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
			text = " Where (tblSupplierInvoice.shop_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "') AND NOT (tblSupplierInvoice.GRN_Comment = 'Adjustment' AND tblSupplierInvoice.invoice_no LIKE 'inv-%')  And (tblSupplierInvoice.invoice_no <> 'ClosingInv')  ";
			if (cboSupplierRecords.SelectedIndex > 0)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " AND (tblSupplierInvoice.supplier_id = '", cboSupplierRecords.SelectedValue), "') "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplierRecords.SelectedValue, 0, TextCompare: false) && chkLastClosing.Checked)
			{
				dataRow = CommonDAL.GetLastPurClosingDate(Conversions.ToInteger(cboSupplierRecords.SelectedValue));
				if (dataRow != null)
				{
					text = text + " AND (tblSupplierInvoice.invoice_date > CONVERT(DATETIME, '" + Conversions.ToDate(dataRow["LastClosing"]).ToString("yyyy/MM/dd hh:m:ss tt") + "', 102))";
				}
			}
			if (chkGRNLastPosting.Checked)
			{
				dataRow2 = CommonDAL.GetLastGRNPostingDate();
				if (dataRow2 != null)
				{
					text = text + " AND (tblSupplierInvoice.invoice_date > CONVERT(DATETIME, '" + Conversions.ToDate(dataRow2["Posting Date"]).ToString("yyyy/MM/dd hh:m:ss tt") + "', 102))";
				}
			}
			if (!chkShowAll.Checked)
			{
				text = text + " AND tblSupplierInvoice.IsAssembly = " + Conversions.ToString(Convert.ToByte(chkShowAll.Checked));
			}
			if (chkProductionGRN.Checked)
			{
				text = text + " AND tblSupplierInvoice.IsProduction = " + Conversions.ToString(Convert.ToByte(chkProductionGRN.Checked));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSupplierInvoice.batch_No  >= " + txtBatchFrom.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSupplierInvoice.batch_No  <= " + txtBatchTo.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSupplierInvoice.invoice_no  = '" + txtInvNo.Text.Trim() + "'";
			}
			if (!rdbBoth.Checked)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND tblSupplierInvoice.payment_mode = '", Interaction.IIf(optCash.Checked, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), global::Utility.Utility.EnumSaleTransactionType.Credit.ToString())), "'")));
			}
			if ((dataRow == null && dataRow2 == null) ? true : false)
			{
				text = text + " AND  convert(datetime, convert(varchar , left(tblSupplierInvoice.invoice_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			DataTable all = new GRNDAL().GetAll(text);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RowCount == 0)
			{
				Mode = 0;
			}
			else
			{
				Mode = 1;
			}
			strDeletedIds = "";
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			grdAllRecords_SelectionChanged(null, null);
			grdAllRecords.Enabled = true;
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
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
		checked
		{
			bool result = default(bool);
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").Trim().ToUpper(), "PHARMACY", TextCompare: false) == 0)
				{
					grdDtlRecords.RetrieveStructure();
					ApplyDetailGridSettings();
				}
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
						foreach (Form openForm in Application.OpenForms)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
							{
								MDIParent1 mDIParent = (MDIParent1)openForm;
								mDIParent.ddlShop.Focus();
							}
						}
						result = false;
						return result;
					}
					if (cboSupplier.SelectedIndex <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
						cboSupplier.Focus();
						result = false;
						return result;
					}
					if (Conversion.Val(txtBatchNo.Text) == 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchCntZero"));
						txtBatchNo.Focus();
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtInvoiceNo.Text), "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidInvNo"));
						txtInvoiceNo.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && grdDtlRecords.RecordCount == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
						uiCtrlProductCode.Focus();
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnablePOBasedGRNValidation"));
							result = false;
							return result;
						}
					}
					else
					{
						if ((grdDtlRecords.RecordCount > 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[26], AggregateFunction.Sum), 0, TextCompare: false)) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterPackQty"));
							SendKeys.Send("{F9}");
							result = false;
							return result;
						}
						if (Conversion.Val(txtAdjustmentAmount.Text) > Conversion.Val(txtInvoiceAmount.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAdjAmtValidation"));
							txtAdjustmentAmount.Focus();
							result = false;
							return result;
						}
						if (DateTime.Compare(dtpDate.Value.Date, dtpDueDate.Value.Date) > 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDueDtMustGrtThnInvDt"));
							dtpDueDate.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoadingExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtLoadingExpense.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtLoadingExpense.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFreightExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtFreightExpense.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtFreightExpense.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOtherExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtOtherExpense.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtOtherExpense.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdjustmentAmount.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtAdjustmentAmount.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtAdjustmentAmount.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSalesTaxPercent.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtSalesTaxPercent.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtSalesTaxPercent.Focus();
							result = false;
							return result;
						}
					}
					string text = "";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0)
					{
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting")))
						{
							if (ModUtlVariables.gObjUserInfo.IsCostUser)
							{
								switch (CheckZeros("Qty+Rate"))
								{
								case "ZeroQty":
									if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
									{
										result = false;
										return result;
									}
									break;
								case "ZeroRate":
									if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
									{
										result = false;
										return result;
									}
									break;
								case "ZeroQty+ZeroRate":
									if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
									{
										result = false;
										return result;
									}
									if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
									{
										result = false;
										return result;
									}
									break;
								}
							}
							else
							{
								text = CheckZeros("Qty");
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "ZeroQty", TextCompare: false) == 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
								{
									result = false;
									return result;
								}
							}
						}
						else
						{
							switch (CheckZeros("Qty+Rate"))
							{
							case "ZeroQty":
								if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
								{
									result = false;
									return result;
								}
								break;
							case "ZeroRate":
								if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
								{
									result = false;
									return result;
								}
								break;
							case "ZeroQty+ZeroRate":
								if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
								{
									result = false;
									return result;
								}
								if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
								{
									result = false;
									return result;
								}
								break;
							}
						}
					}
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)) && !new GRNDAL().IsGRNEditingAllow(IsGRN: true, Conversions.ToInteger(Strings.Trim(txtBatchNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgOldGRNNotAllowed"));
					result = false;
					return result;
				}
				if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Batch_Expiry").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restrict_Product_Batch_ExpiryDate").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) != 0) ? true : false)
					{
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
							if (dataTable.Rows[num2].RowState != DataRowState.Deleted)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][34].ToString(), string.Empty, TextCompare: false) == 0)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdBatchNoReq"));
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 34;
									result = false;
									return result;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][35].ToString(), string.Empty, TextCompare: false) == 0)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdExpryDateReq"));
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 35;
									result = false;
									return result;
								}
							}
							num2++;
						}
					}
					DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
					int num5 = dataTable2.Rows.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (dataTable2.Rows[num6].RowState != DataRowState.Deleted && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num6][35].ToString(), string.Empty, TextCompare: false) != 0 && ((Information.IsDate(dataTable2.Rows[num6][35].ToString()) && DateAndTime.Year(Conversions.ToDate(dataTable2.Rows[num6][35])) < DateAndTime.Year(DateAndTime.DateAdd(DateInterval.Year, -20.0, DateTime.Now))) ? true : false))
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Please enter correct expiry date");
							grdDtlRecords.Row = num6;
							grdDtlRecords.Col = 35;
							result = false;
							return result;
						}
						num6++;
					}
				}
				if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					DataTable dataTable3 = (DataTable)grdDtlRecords.DataSource;
					int num8 = dataTable3.Rows.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						if (dataTable3.Rows[num9].RowState != DataRowState.Deleted)
						{
							DataRow dataRow = new DALReports().ReturnDataRow("Select Product_code from tbldefproducts inner join tblProductItem on  tbldefproducts.product_id = tblProductItem.product_id where product_life_type in (Select product_life_type_id from cboProductLifeType where field_name in ('Narcotics','Drug')) AND product_item_id=" + dataTable3.Rows[num9][1].ToString());
							if (dataRow != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][34].ToString(), string.Empty, TextCompare: false) == 0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
									{
										text2 = dataTable3.Rows[num9][4].ToString();
									}
									else if (!text2.Contains(dataTable3.Rows[num9][4].ToString()))
									{
										text2 = text2 + "\r\n" + dataTable3.Rows[num9][4].ToString();
									}
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 34;
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][35].ToString(), string.Empty, TextCompare: false) == 0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
									{
										text3 = dataTable3.Rows[num9][4].ToString();
									}
									else if (!text3.Contains(dataTable3.Rows[num9][4].ToString()))
									{
										text3 = text3 + "\r\n" + dataTable3.Rows[num9][4].ToString();
									}
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 35;
								}
							}
							else
							{
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][34].ToString(), string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][35].ToString(), string.Empty, TextCompare: false) == 0) ? true : false)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdExpryDateReq"));
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 35;
									result = false;
									return result;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][35].ToString(), string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num9][34].ToString(), string.Empty, TextCompare: false) == 0) ? true : false)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdBatchNoReq"));
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 34;
									result = false;
									return result;
								}
							}
							if ((MyProject.Forms.frmAddBatchDetail.dtBatchDetails == null && Mode == global::Utility.Utility.EnumDataMode.Edit) ? true : false)
							{
								MyProject.Forms.frmAddBatchDetail.RefNO = intPkId;
								MyProject.Forms.frmAddBatchDetail.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								MyProject.Forms.frmAddBatchDetail.ProductItemID = 0;
								MyProject.Forms.frmAddBatchDetail.Mode = 1;
								MyProject.Forms.frmAddBatchDetail.GetAllRecords();
							}
							if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails != null)
							{
								DataRow[] array = MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Select("ProductItemID=" + dataTable3.Rows[num9][1].ToString() + "");
								if (array.Length > 0)
								{
									double num11 = Conversions.ToDouble(MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Compute("Sum([Total Unit Qty])", "ProductItemID=" + dataTable3.Rows[num9][1].ToString() + ""));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num11, dataTable3.Rows[num9][33], TextCompare: false))
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, string.Empty, TextCompare: false) == 0)
										{
											text4 = dataTable3.Rows[num9][4].ToString();
										}
										else if (!text4.Contains(dataTable3.Rows[num9][4].ToString()))
										{
											text4 = text4 + "\r\n" + dataTable3.Rows[num9][4].ToString();
										}
										grdDtlRecords.MoveLast();
										grdDtlRecords.Focus();
										grdDtlRecords.Col = 36;
									}
								}
							}
						}
						num9++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoReqOnDrugItems") + "\r\n" + text2);
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgExpiryDateReqOnItems") + "\r\n" + text3);
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchQtyMismatch") + "\r\n" + text4);
						result = false;
						return result;
					}
				}
				FillModel();
				if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierGrn"));
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
				{
					result = new GRNDAL().IsValidateForDelete(mobjModel, strPreviousMode);
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0)
				{
					result = new GRNDAL().isValidateForUpdate(mobjModel, strPreviousMode);
					return result;
				}
				result = new GRNDAL().IsValidateForSave(ref mobjModel);
				return result;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, "Invoice No. can not be duplicated against supplier", TextCompare: false) == 0)
				{
					txtInvoiceNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				}
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnCurrentRetail.Visible = false;
			optCash.Checked = false;
			rdbBoth.Checked = true;
			Mode = 0;
			chkPOHistory.Enabled = true;
			strDeletedIds = "";
			grdDtlRecords.DataSource = null;
			cboSupplier.SelectedIndex = 0;
			if (cboSupplier.Items.Count == 2)
			{
				cboSupplier.SelectedIndex = 1;
			}
			LoadedPoId = string.Empty;
			CheckFileNumberForButtonDisable();
			intPkId = 0;
			txtInvoiceNo.Tag = 0;
			txtAdjustmentAmount.Text = string.Empty;
			txtBillNo.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtFreightExpense.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtLoadingExpense.Text = string.Empty;
			txtOtherExpense.Text = string.Empty;
			txtSalesTax.Text = string.Empty;
			txtSalesTaxPercent.Text = string.Empty;
			txtSalesTaxPercent.Text = string.Empty;
			txtPurchaseTax.Text = string.Empty;
			txtTotalAmount.Text = string.Empty;
			Retailprice_Panel.Visible = false;
			txt_Percentage.Text = "";
			cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
			cboPO.Enabled = true;
			usertype = string.Empty;
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpBillDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpDueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			try
			{
				switch (global::Utility.Utility.GetSystemConfigurationValue("PaymentMode"))
				{
				case "Cash":
					rdoCash.Checked = true;
					break;
				default:
					rdoCredit.Checked = true;
					break;
				case null:
				case "":
					rdoCash.Checked = true;
					break;
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				rdoCash.Checked = true;
				ProjectData.ClearProjectError();
			}
			rdoCredit.Enabled = true;
			rdoCash.Enabled = true;
			uiCtrlProductCode.Text = string.Empty;
			cboSupplier.Focus();
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			txtBatchNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase));
			btnRates.Visible = EditableRateGRN;
			txtInvoiceNo.Text = txtBatchNo.Text;
			gboxProduct.Enabled = true;
			TabGRN.TabIndex = 0;
			cboSupplier.Focus();
			PrevInvDate = dtpDate.Value.Date;
			GetDetailRecords();
			FillPO();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			TabGRN.SelectTab(0);
			btnClearQty.Enabled = false;
			btnRates.Enabled = false;
			dtBatchDetail = new DataTable();
			MyProject.Forms.frmAddBatchDetail.dtBatchDetails = null;
			dtRFIDs = new DataTable();
			if ((mobjControlList["RestrictCreditEntry"] != null || mobjControlList["RestrictCashEntry"] != null) && 0 == 0)
			{
				if ((mobjControlList["RestrictCreditEntry"] != null && mobjControlList["RestrictCashEntry"] != null) ? true : false)
				{
					rdoCash.Checked = false;
					rdoCash.Enabled = false;
					rdoCredit.Checked = false;
					rdoCash.Enabled = false;
					btnSave.Enabled = false;
					btnHold.Enabled = false;
					btnHIRetrieve.Enabled = false;
				}
				else if (mobjControlList["RestrictCashEntry"] != null)
				{
					rdoCash.Enabled = false;
					rdoCash.Checked = false;
					rdoCredit.Enabled = true;
					rdoCredit.Checked = true;
				}
				else if (mobjControlList["RestrictCreditEntry"] != null)
				{
					rdoCredit.Enabled = false;
					rdoCredit.Checked = false;
					rdoCash.Enabled = true;
					rdoCash.Checked = true;
				}
				OpenFileDialogAttachment.FileName = string.Empty;
				AttachmentName = "";
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0 && new GRNDAL().IsPosting_Exists(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), ForSave: true, dtpDate.Value))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("You can not save GRN when Posting exists");
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						GRNDAL gRNDAL = new GRNDAL();
						SupplierDAL supplierDAL = new SupplierDAL();
						shop_code = gRNDAL.GetShopCode(mobjModel.shop_id);
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(OpenFileDialogAttachment.FileName, "", TextCompare: false) != 0)
							{
								string text = Application.StartupPath + "\\GRNAttachments";
								string extension = Path.GetExtension(OpenFileDialogAttachment.FileName);
								string attachmentName = Conversions.ToString(mobjModel.batch_no) + " _ " + shop_code + " _ " + Convert.ToDateTime(mobjModel.invoice_date).ToString("dd-MM-yyy") + extension;
								mobjModel.AttachmentName = attachmentName;
							}
						}
						catch (Exception ex2)
						{
							ProjectData.SetProjectError(ex2);
							Exception ex3 = ex2;
							ProjectData.ClearProjectError();
						}
						mobjModel.GRNHoldingName = GRNHoldName;
						if (new GRNDAL().Add(mobjModel))
						{
							try
							{
								objdall.SendSMS("SMS-GRN-001;SMS-GRN-004", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[31], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?BatchNo?=" + mobjModel.batch_no + ";?SupplierName?=" + cboSupplier.Text + "", mobjModel.supplier_id);
							}
							catch (Exception ex4)
							{
								ProjectData.SetProjectError(ex4);
								Exception ex5 = ex4;
								ProjectData.ClearProjectError();
							}
							try
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(OpenFileDialogAttachment.FileName, "", TextCompare: false) != 0)
								{
									string text2 = Application.StartupPath + "\\GRNAttachments";
									string extension2 = Path.GetExtension(OpenFileDialogAttachment.FileName);
									string text3 = Conversions.ToString(mobjModel.batch_no) + " _ " + shop_code + " _ " + Convert.ToDateTime(mobjModel.invoice_date).ToString("dd-MM-yyy") + extension2;
									File.Copy(OpenFileDialogAttachment.FileName, text2 + "\\" + text3);
									OpenFileDialogAttachment.FileName = string.Empty;
									gRNDAL.UpdateAttachmentName(text3, mobjModel.invoice_id, mobjModel.shop_id);
								}
							}
							catch (Exception ex6)
							{
								ProjectData.SetProjectError(ex6);
								Exception ex7 = ex6;
								ProjectData.ClearProjectError();
							}
							string text4 = Conversions.ToString(mobjModel.invoice_id);
							ModUtlVariables.whatsappmessage = "Receipt#: " + text4;
							ModUtlVariables.WhatsappreceiptFileName = text4;
							string supplierId = Conversions.ToString(cboSupplier.SelectedValue);
							ModUtlVariables.phoneNumber = supplierDAL.GetPhoneNumber(supplierId);
							GetAllRecords();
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.invoice_id, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							ShowDetail();
							DeleteFiles();
							ReSetControls(Conversions.ToString(0));
						}
					}
				}
			}
			catch (Exception ex8)
			{
				ProjectData.SetProjectError(ex8);
				Exception ex9 = ex8;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex9.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex9.Message);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex9.Message);
				}
				ProjectData.ClearProjectError();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabGRN.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) != 0)
				{
					goto IL_00d9;
				}
				if (new GRNDAL().IsPosting_Exists(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), ForSave: false, DateTime.MinValue))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("You can not update GRN when Posting exists");
				}
				else
				{
					if (!new GRNDAL().IsPosting_Exists(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), ForSave: true, dtpDate.Value))
					{
						goto IL_00d9;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("You can not update GRN when Posting exists");
				}
				goto end_IL_0002;
				IL_00d9:
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						GRNDAL gRNDAL = new GRNDAL();
						shop_code = gRNDAL.GetShopCode(mobjModel.shop_id);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(OpenFileDialogAttachment.FileName, "", TextCompare: false) != 0)
						{
							string text = Application.StartupPath + "\\GRNAttachments";
							string extension = Path.GetExtension(OpenFileDialogAttachment.FileName);
							string attachmentName = Conversions.ToString(mobjModel.batch_no) + " _ " + shop_code + " _ " + Convert.ToDateTime(mobjModel.invoice_date).ToString("dd-MM-yyy") + extension;
							mobjModel.AttachmentName = attachmentName;
						}
						else
						{
							mobjModel.AttachmentName = AttachmentName;
						}
						if (new GRNDAL().Update(mobjModel, strPreviousMode))
						{
							updatedRetailValue.Clear();
							try
							{
								objdall.SendSMS("SMS-GRN-002;SMS-GRN-005", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[31], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum)))) + ";?PurchaseOrder?=" + mobjModel.po_id + ";?BatchNo?=" + mobjModel.batch_no + ";?SupplierName?=" + cboSupplier.Text + "", mobjModel.supplier_id);
							}
							catch (Exception ex2)
							{
								ProjectData.SetProjectError(ex2);
								Exception ex3 = ex2;
								ProjectData.ClearProjectError();
							}
							try
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(OpenFileDialogAttachment.FileName, "", TextCompare: false) != 0)
								{
									string text2 = Application.StartupPath + "\\GRNAttachments";
									string extension2 = Path.GetExtension(OpenFileDialogAttachment.FileName);
									string text3 = Conversions.ToString(mobjModel.batch_no) + " _ " + shop_code + " _ " + Convert.ToDateTime(mobjModel.invoice_date).ToString("dd-MM-yyy") + extension2;
									if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(AttachmentName, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(AttachmentName, null, TextCompare: false) != 0)) && File.Exists(text2 + "\\" + AttachmentName))
									{
										File.Delete(text2 + "\\" + AttachmentName);
									}
									File.Copy(OpenFileDialogAttachment.FileName, text2 + "\\" + text3);
									OpenFileDialogAttachment.FileName = string.Empty;
									gRNDAL.UpdateAttachmentName(text3, mobjModel.invoice_id, mobjModel.shop_id);
								}
							}
							catch (Exception ex4)
							{
								ProjectData.SetProjectError(ex4);
								Exception ex5 = ex4;
								ProjectData.ClearProjectError();
							}
							GetAllRecords();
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.invoice_id, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							ShowDetail();
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
						}
					}
				}
				end_IL_0002:;
			}
			catch (Exception ex6)
			{
				ProjectData.SetProjectError(ex6);
				Exception ex7 = ex6;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex7.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex7.Message);
					txtInvoiceNo.Focus();
				}
				else
				{
					txtInvoiceNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex7.Message);
				}
				ProjectData.ClearProjectError();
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

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnReport.Name, TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnNewReport.Name, TextCompare: false) == 0)
			{
				FunAddNewReportParameters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnReportNew.Name, TextCompare: false) == 0)
			{
				GRNDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
				FunAddReportNewPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrevCostReport.Name, TextCompare: false) == 0)
			{
				FunAddPrevCostParameters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnReport3Inch.Name, TextCompare: false) == 0)
			{
				FunAdd3InchReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnReportNewWitOutCost.Name, TextCompare: false) == 0)
			{
				GRNDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
				FunAddWitOutCostReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnLandscapeWithAttr.Name, TextCompare: false) == 0)
			{
				FunAddReportPramatersWithAttr();
			}
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReportLinear_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			FillModel();
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			string text = Conversions.ToString(mobjModel.invoice_id);
			ModUtlVariables.whatsappmessage = "Receipt#: " + text;
			ModUtlVariables.WhatsappreceiptFileName = text;
			string supplierId = Conversions.ToString(cboSupplier.SelectedValue);
			SupplierDAL supplierDAL = new SupplierDAL();
			ModUtlVariables.phoneNumber = supplierDAL.GetPhoneNumber(supplierId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnReport.Name, TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnNewReport.Name, TextCompare: false) == 0)
			{
				FunAddNewReportParameters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnReportNew.Name, TextCompare: false) == 0)
			{
				GRNDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
				FunAddReportNewPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrevCostReport.Name, TextCompare: false) == 0)
			{
				FunAddPrevCostParameters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnReport3Inch.Name, TextCompare: false) == 0)
			{
				FunAdd3InchReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnReportNewWitOutCost.Name, TextCompare: false) == 0)
			{
				GRNDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
				FunAddWitOutCostReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnLandscapeWithAttr.Name, TextCompare: false) == 0)
			{
				FunAddReportPramatersWithAttr();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnRacksReport.Name, TextCompare: false) == 0)
			{
				FunAddRacksAsReportParameters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnGRNBatchExpiry.Name, TextCompare: false) == 0)
			{
				FunAddNewReportParameters_BatchExpiry();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptWithDiscountInfo.Name, TextCompare: false) == 0)
			{
				FunAddReportParameters_GRNDiscount();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptWithHoldingTaxInfo.Name, TextCompare: false) != 0)
				{
					return;
				}
				FunAddNewReportParameters_WithholdingTax();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnReport3Inch.Name, TextCompare: false) != 0)
			{
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmGRN_Activated(object sender, EventArgs e)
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
			FillPO();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmGRN_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.PerformClick();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					btnDelete.PerformClick();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ShowDetail();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "GRN");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (e.KeyCode == Keys.F9)
			{
				grdDtlRecords.Focus();
				grdDtlRecords.Col = 26;
				grdDtlRecords.MoveLast();
			}
			else if ((e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F2))
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F6)
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdDtlRecords, null);
				}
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
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmGRN_Load(object sender, EventArgs e)
	{
		try
		{
			if (rdoAdTaxPerc.Checked)
			{
				txtSalesTax.Enabled = false;
				txtSalesTaxPercent.Enabled = true;
			}
			else
			{
				txtSalesTaxPercent.Enabled = false;
				txtSalesTax.Enabled = true;
			}
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				ModUtlGlobalFunctions.ApplyRTL(this);
			}
			MyVersion = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out Basic);
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
			UiCtrlScreenLock1.Visible = false;
			ApplyScreenCustomization();
			TempFileMaster = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileMaster.xml";
			TempFileDetail = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileDetail.xml";
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			EditableRateGRN = Conversions.ToBoolean(Interaction.IIf(mobjControlList["Editable Rate Of GRN"] == null, false, true));
			blnEditablePrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"), "True", TextCompare: false) == 0, true, false));
			blnShowProductExpiry = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Batch_Expiry"), "True", TextCompare: false) == 0, true, false));
			blnRestrictProductBatchExpiryDate = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restrict_Product_Batch_ExpiryDate"), "True", TextCompare: false) == 0, true, false));
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ReSetControls();
			blnIsEnblePurchaseAtReplicatedShop = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnblePurchaseAtReplicatedShop"), "True", TextCompare: false) == 0, true, false));
			chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "True", TextCompare: false) == 0, true, false));
			chkFOC.Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Show_Foc"), "True", TextCompare: false) == 0, true, false));
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpInvTo.Value = CBOCollectionDAL.GetServerDateTime();
			DateTimePicker dateTimePicker = dtpInvFrom;
			DateTime value = new DateTime(dtpInvTo.Value.AddDays(-7.0).Year, dtpInvTo.Value.AddDays(-7.0).Month, dtpInvTo.Value.AddDays(-7.0).Day);
			dateTimePicker.Value = value;
			bool visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Production_Module").ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
			chkProductionGRN.Visible = visible;
			try
			{
				chkMargin.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Margin_Columns_On_GRN"), "True", TextCompare: false) == 0, true, false));
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				chkMargin.Checked = false;
				ProjectData.ClearProjectError();
			}
			GetAllRecords();
			chkPrintPreview.Checked = true;
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("TimeStampForAutoSave"), out time);
			chkShowAll.CheckedChanged += chkShowAll_CheckedChanged;
			ReSetControls();
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex6)
			{
				ProjectData.SetProjectError(ex6);
				Exception ex7 = ex6;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			UiCtrlGridBar2.txtGridTitle.Text = "Goods Receipt Notes";
			UiCtrlGridBar1.txtGridTitle.Text = "Goods Receipt Notes";
			try
			{
				ValidateSubscriptionExpiry();
			}
			catch (Exception ex8)
			{
				ProjectData.SetProjectError(ex8);
				Exception ex9 = ex8;
				ProjectData.ClearProjectError();
			}
			if ((mobjControlList["RestrictCreditEntry"] != null && mobjControlList["RestrictCashEntry"] != null) ? true : false)
			{
				throw new Exception("You do not have rights to save GRN on any MOP.");
			}
			if (mobjControlList["MaintainGridSeqForPO"] != null)
			{
				chkMaintainGridData.Visible = true;
				chkMaintainGridData.Checked = true;
			}
			else
			{
				chkMaintainGridData.Checked = false;
				chkMaintainGridData.Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				txtTotalAmount.PasswordChar = '*';
				txtInvoiceAmount.PasswordChar = '*';
				txtSalesTax.PasswordChar = '*';
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				btnGRNBatchWise.Visible = true;
			}
			else
			{
				btnGRNBatchWise.Visible = false;
			}
			isRFIDShop = new GRNDAL().IsRFIDShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				btnLoadFromRFID.Visible = true;
				IsByPassRFIDRestriction();
			}
			else
			{
				btnLoadFromRFID.Visible = false;
			}
			uiCtrlProductCode.RFIDScanned = false;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0))
			{
				btnRacksReport.Visible = true;
			}
			else
			{
				btnRacksReport.Visible = false;
			}
			LocationMapping.Visible = false;
		}
		catch (Exception ex10)
		{
			ProjectData.SetProjectError(ex10);
			Exception ex11 = ex10;
			ModUtlGlobalFunctions.ShowErrorMessage(ex11.Message);
			ProjectData.ClearProjectError();
		}
		try
		{
			BrowseAttachment.Image = Image.FromFile(Application.StartupPath + "\\Images\\Attachment.png");
		}
		catch (Exception ex12)
		{
			ProjectData.SetProjectError(ex12);
			Exception ex13 = ex12;
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0)
			{
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if ((e.Column.Index == 8) | (e.Column.Index == 11) | (e.Column.Index == 14) | (e.Column.Index == 17) | (e.Column.Index == 9))
			{
				grdDtlRecords.SetValue(15, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(14), 100), grdDtlRecords.GetValue(11)));
				grdDtlRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(8), grdDtlRecords.GetValue(9)));
				double num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)))));
				}
				else
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)));
				}
			}
			else if ((e.Column.Index == 15) | (e.Column.Index == 16) | (e.Column.Index == 9))
			{
				if (e.Column.Index == 16)
				{
					grdDtlRecords.SetValue(15, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(16), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(26), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(26)))));
				}
				double num2 = Conversions.ToDouble(grdDtlRecords.GetValue(11));
				if (num2 != 0.0)
				{
					grdDtlRecords.SetValue(14, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(15), 100), Math.Abs(num2)));
				}
				double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)))));
				}
				else
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num3, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)));
				}
			}
			else if ((e.Column.Index == 18) | (e.Column.Index == 19) | (e.Column.Index == 9))
			{
				if (e.Column.Index == 19)
				{
					try
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(19), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(31), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(31))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(30), grdDtlRecords.GetValue(9)))));
						}
						else
						{
							grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(19), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(31), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(31)))));
						}
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(19), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(31), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(31)))));
						ProjectData.ClearProjectError();
					}
				}
				double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
				if (num4 != 0.0)
				{
					string[] array = grdDtlRecords.GetValue(3).ToString().Split('-');
					if (new GRNDAL().GetTaxType(array[0]))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), grdDtlRecords.GetValue(18)), 0, TextCompare: false))
						{
							grdDtlRecords.SetValue(17, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(10), 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), grdDtlRecords.GetValue(18))), 100));
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Sales tax amount should be less than product price");
						}
					}
					else
					{
						grdDtlRecords.SetValue(17, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(18), 100), Math.Abs(num4)));
					}
				}
			}
			else if ((e.Column.Index == 17) | (e.Column.Index == 9))
			{
				double num5 = Conversions.ToDouble(grdDtlRecords.GetValue(17));
				txtSalesTaxPercent.Text = Conversions.ToString(num5);
			}
			else if (e.Column.Index == 9)
			{
				grdDtlRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(8), grdDtlRecords.GetValue(9)));
			}
			else if ((e.Column.Index == 28) | (e.Column.Index == 29) | (e.Column.Index == 9))
			{
				double num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)))));
				}
				else
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)));
				}
			}
			else if ((e.Column.Index == 10) | (e.Column.Index == 9))
			{
				grdDtlRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(10), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(9), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(9)))));
			}
			grdDtlRecords.SetValue(16, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(15), grdDtlRecords.GetValue(26)));
			grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)), grdDtlRecords.GetValue(18)));
			grdDtlRecords.SetValue(22, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(20), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", grdDtlRecords.GetValue(21)))));
			grdDtlRecords.SetValue(30, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(29), grdDtlRecords.GetValue(28)));
			grdDtlRecords.SetValue(31, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(30), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(9), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(9)))), grdDtlRecords.GetValue(26)));
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.SetValue(19, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(18), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(31), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(30), grdDtlRecords.GetValue(9)))));
				}
				else
				{
					grdDtlRecords.SetValue(19, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(18), grdDtlRecords.GetValue(31)));
				}
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				grdDtlRecords.SetValue(19, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(18), grdDtlRecords.GetValue(31)));
				ProjectData.ClearProjectError();
			}
			double num7 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
			grdDtlRecords.SetValue(27, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(19), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num7, grdDtlRecords.GetValue(26))));
			grdDtlRecords.SetValue(33, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(31), grdDtlRecords.GetValue(9)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(33), 0, TextCompare: false))
			{
				grdDtlRecords.SetValue(32, 0);
			}
			else
			{
				grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(27), grdDtlRecords.GetValue(33)));
			}
			grdDtlRecords.SetValue(12, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(32), grdDtlRecords.GetValue(9))));
			grdDtlRecords.SetValue(13, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(12), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(10), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(10)))), 100));
			grdDtlRecords.Refresh();
			grdDtlRecords.UpdateData();
			CalcInvAmt();
		}
		catch (Exception ex6)
		{
			ProjectData.SetProjectError(ex6);
			Exception ex7 = ex6;
			ModUtlGlobalFunctions.ShowErrorMessage(ex7.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e != null)
			{
				if ((e.Column.Index == 36 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
				{
					MyProject.Forms.frmAddBatchDetail.ReSetControls();
					MyProject.Forms.frmAddBatchDetail.StartPosition = FormStartPosition.CenterParent;
					MyProject.Forms.frmAddBatchDetail.WindowState = FormWindowState.Normal;
					MyProject.Forms.frmAddBatchDetail.ProductCode = Conversions.ToString(grdDtlRecords.GetRow().Cells[3].Value);
					MyProject.Forms.frmAddBatchDetail.ProductName = Conversions.ToString(grdDtlRecords.GetRow().Cells[4].Value);
					MyProject.Forms.frmAddBatchDetail.TotalUnitQty = Conversions.ToDecimal(grdDtlRecords.GetRow().Cells[33].Value);
					MyProject.Forms.frmAddBatchDetail.ConvFactor = Conversions.ToDouble(grdDtlRecords.GetRow().Cells[9].Value);
					MyProject.Forms.frmAddBatchDetail.BatchNo = grdDtlRecords.GetRow().Cells[34].Value.ToString();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetRow().Cells[35].Value)))
					{
						MyProject.Forms.frmAddBatchDetail.ExpiryDate = Conversions.ToDate(grdDtlRecords.GetRow().Cells[35].Value);
					}
					else
					{
						MyProject.Forms.frmAddBatchDetail.ExpiryDate = DateTime.MinValue;
					}
					MyProject.Forms.frmAddBatchDetail.ProductItemID = Conversions.ToInteger(grdDtlRecords.GetRow().Cells[1].Value);
					MyProject.Forms.frmAddBatchDetail.Mode = Mode;
					if (Mode == 1)
					{
						MyProject.Forms.frmAddBatchDetail.RefNO = intPkId;
						MyProject.Forms.frmAddBatchDetail.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmAddBatchDetail, MyProject.Forms.frmAddBatchDetail.Name);
					MyProject.Forms.frmAddBatchDetail.ShowDialog();
					grdDtlRecords.GetRow().Cells[34].Value = MyProject.Forms.frmAddBatchDetail.BatchNo;
					if (DateTime.Compare(MyProject.Forms.frmAddBatchDetail.ExpiryDate, DateTime.MinValue) != 0)
					{
						grdDtlRecords.GetRow().Cells[35].Value = MyProject.Forms.frmAddBatchDetail.ExpiryDate;
					}
					if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails != null)
					{
						AddBatchdetail();
					}
					return;
				}
				if (e.Column.Index == 37)
				{
					frmRFIDControl frmRFIDControl2 = new frmRFIDControl();
					ModUtlGlobalFunctions.ApplyStyleSheet(frmRFIDControl2, frmRFIDControl2.Name);
					frmRFIDControl2.FilterTags = " And isnull(ShopId,0) = 0 ";
					if (frmRFIDControl2.ShowDialog() == DialogResult.OK)
					{
						dtRFIDs.PrimaryKey = new DataColumn[1] { dtRFIDs.Columns["RFID"] };
						if (dtRFIDs == null)
						{
							dtRFIDs = (DataTable)frmRFIDControl2.Tag;
							return;
						}
						DataRow[] source = ((DataTable)frmRFIDControl2.Tag).Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", grdDtlRecords.GetValue(1))));
						dtRFIDs.Merge(source.CopyToDataTable(), preserveChanges: true);
						int num = Conversions.ToInteger(dtRFIDs.Compute("count(RFID)", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID = ", grdDtlRecords.GetValue(1)))));
						grdDtlRecords.SetValue(26, num);
						grdDtlRecords_CellUpdated(RuntimeHelpers.GetObjectValue(sender), e);
					}
					return;
				}
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				uiCtrlProductCode.ProductID = 0;
				uiCtrlProductCode.SizeID = 0;
				uiCtrlProductCode.CombinitionID = 0;
				uiCtrlProductCode.ProductItemID = 0;
				if (Mode == 1)
				{
					strDeletedIds = strDeletedIds + "," + grdDtlRecords.GetValue(1).ToString();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && dtRFIDs.Rows.Count > 0)
				{
					DataRow[] array = dtRFIDs.Select("ProductItemID=" + grdDtlRecords.GetValue(1).ToString() + "");
					if (array.Length > 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							if (intPkId > 0)
							{
								dataRow["Status"] = "Delete";
							}
							else
							{
								dataRow.Delete();
							}
						}
						dtRFIDs.AcceptChanges();
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (dtBatchDetail.Rows.Count > 0)
					{
						DataRow[] array3 = dtBatchDetail.Select("ProductItemID=" + grdDtlRecords.GetValue(1).ToString() + "");
						if (array3.Length > 0)
						{
							DataRow[] array4 = array3;
							foreach (DataRow dataRow2 in array4)
							{
								dataRow2.Delete();
							}
							dtBatchDetail.AcceptChanges();
						}
					}
					if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails != null && MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Rows.Count > 0)
					{
						DataRow[] array5 = MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Select("ProductItemID=" + grdDtlRecords.GetValue(1).ToString() + "");
						if (array5.Length > 0)
						{
							DataRow[] array6 = array5;
							foreach (DataRow dataRow3 in array6)
							{
								dataRow3.Delete();
							}
							MyProject.Forms.frmAddBatchDetail.dtBatchDetails.AcceptChanges();
						}
					}
				}
				grdDtlRecords.AllowDelete = InheritableBoolean.True;
				if (grdDtlRecords.RecordCount == 1)
				{
					grdDtlRecords.DataSource = null;
					cboPO.Value = 0;
					cboPO.Text = "";
					GetDetailRecords(0, 0, "", "yes");
					txtInvoiceAmount.Text = string.Empty;
					if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] == null) ? true : false) && !btnUpdate.Enabled)
					{
						uiCtrlProductCode.Enabled = false;
						UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
						UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
						btnCriteriaLoader.Enabled = false;
					}
				}
				else
				{
					grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
					grdDtlRecords.Delete();
					grdDtlRecords.Update();
					grdDtlRecords.Refetch();
					grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
				}
				CalcInvAmt();
				if (grdDtlRecords.RecordCount > 0)
				{
					btnClearQty.Enabled = true;
					btnRates.Enabled = true;
				}
				else
				{
					btnClearQty.Enabled = false;
					btnRates.Enabled = false;
				}
				return;
			}
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			if (Mode == 1)
			{
				strDeletedIds = strDeletedIds + "," + grdDtlRecords.GetValue(1).ToString();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (dtBatchDetail.Rows.Count > 0)
				{
					DataRow[] array7 = dtBatchDetail.Select("ProductItemID=" + grdDtlRecords.GetValue(1).ToString() + "");
					if (array7.Length > 0)
					{
						DataRow[] array8 = array7;
						foreach (DataRow dataRow4 in array8)
						{
							dataRow4.Delete();
						}
					}
				}
				if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails != null && MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Rows.Count > 0)
				{
					DataRow[] array9 = MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Select("ProductItemID=" + grdDtlRecords.GetValue(1).ToString() + "");
					if (array9.Length > 0)
					{
						DataRow[] array10 = array9;
						foreach (DataRow dataRow5 in array10)
						{
							dataRow5.Delete();
						}
						MyProject.Forms.frmAddBatchDetail.dtBatchDetails.AcceptChanges();
					}
				}
			}
			grdDtlRecords.AllowDelete = InheritableBoolean.True;
			if (grdDtlRecords.RecordCount == 1)
			{
				grdDtlRecords.DataSource = null;
				cboPO.Value = 0;
				cboPO.Text = "";
				GetDetailRecords(0, 0, "", "yes");
				txtInvoiceAmount.Text = string.Empty;
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] == null) ? true : false) && !btnUpdate.Enabled)
				{
					uiCtrlProductCode.Enabled = false;
					UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
					UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
					btnCriteriaLoader.Enabled = false;
				}
			}
			else
			{
				grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
				grdDtlRecords.Delete();
				grdDtlRecords.Update();
				grdDtlRecords.Refetch();
				grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
			}
			CalcInvAmt();
			if (grdDtlRecords.RecordCount > 0)
			{
				btnClearQty.Enabled = true;
				btnRates.Enabled = true;
			}
			else
			{
				btnClearQty.Enabled = false;
				btnRates.Enabled = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			int num = 0;
			string text = cboPO.Text;
			cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
			num = grdDtlRecords.RowCount;
			GetDetailRecords();
			if (num == grdDtlRecords.RecordCount)
			{
				cboPO.Text = text;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0) ? true : false)
			{
				cboPO.Text = LoadedPoNum;
			}
			if (chkKeepFocus.Checked)
			{
				uiCtrlProductCode.Focus();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				btnClearQty.Enabled = true;
				btnRates.Enabled = true;
			}
			else
			{
				btnClearQty.Enabled = false;
				btnRates.Enabled = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkFOC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					if (mobjControlList["QtyToCost"] != null)
					{
						if (mobjControlList["AllowFOCDisc"] == null)
						{
							grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
							grdDtlRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
							grdDtlRecords.RootTable.Columns[30].EditType = EditType.NoEdit;
						}
						else
						{
							grdDtlRecords.RootTable.Columns[28].EditType = EditType.TextBox;
							grdDtlRecords.RootTable.Columns[29].EditType = EditType.TextBox;
							grdDtlRecords.RootTable.Columns[30].EditType = EditType.TextBox;
						}
						grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[31].EditType = EditType.TextBox;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[30].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[31].EditType = EditType.NoEdit;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[32].Visible = false;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
			}
			grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[30].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkConversionDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					if (mobjControlList["QtyToCost"] != null)
					{
						grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
						grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
						grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
						grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
					grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
					grdDtlRecords.RootTable.Columns[10].Visible = false;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
				grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
				grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
			}
			grdDtlRecords.RootTable.Columns[9].Selectable = chkConversionDetail.Checked;
			grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[14].Visible = false;
					grdDtlRecords.RootTable.Columns[15].Visible = false;
					grdDtlRecords.RootTable.Columns[16].Visible = false;
					grdDtlRecords.RootTable.Columns[17].Visible = false;
					grdDtlRecords.RootTable.Columns[18].Visible = false;
					grdDtlRecords.RootTable.Columns[20].Visible = false;
					grdDtlRecords.RootTable.Columns[19].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[19].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[19].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkPOHistory_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[23].Visible = chkPOHistory.Checked;
			grdDtlRecords.RootTable.Columns[24].Visible = chkPOHistory.Checked;
			grdDtlRecords.RootTable.Columns[25].Visible = chkPOHistory.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtLoadingExpense_TextChanged(object sender, EventArgs e)
	{
		CalcInvAmt1();
	}

	private void btnRates_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Clearing Rates");
				grdDtlRecords.MoveFirst();
				int num = grdDtlRecords.RecordCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.SetValue(11, 0);
					grdDtlRecords.SetValue(27, 0);
					grdDtlRecords.Refresh();
					grdDtlRecords.MoveNext();
					num2++;
				}
				grdDtlRecords.UpdateData();
				CalcInvAmt();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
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
				Retailprice_Panel.Visible = false;
				Save();
				txt_Percentage.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Retailprice_Panel.Visible = false;
				Update();
				txt_Percentage.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (TabGRN.SelectedIndex == 0)
				{
					DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
					try
					{
						dataTable.RejectChanges();
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						ProjectData.ClearProjectError();
					}
					if (dataTable.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgLoadOriginalInvc"));
						return;
					}
				}
				Retailprice_Panel.Visible = false;
				Delete();
				txt_Percentage.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowDetail();
				Retailprice_Panel.Visible = false;
				txt_Percentage.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			CurrentFile = "";
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			string value = Conversions.ToString(grdAllRecords.CurrentRow.Cells["invoice no"].Value);
			int num = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells["shop_Id"].Value);
			string batch_no = " and shop_id=" + Conversions.ToString(num);
			string voucherCode = new GRNDAL().GetVoucherCode(Conversions.ToInteger(value), batch_no);
			if ((voucherCode != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(voucherCode, "''", TextCompare: false) != 0) ? true : false)
			{
				ModUtlGlobalFunctions.ApplyStyleSheet(frmShowVoucherHelp2, frmShowVoucherHelp2.Name);
				DataTable voucherDetail = new GRNDAL().GetVoucherDetail(voucherCode);
				if (voucherDetail.Rows.Count > 0)
				{
					frmShowVoucherHelp2.objDT = voucherDetail;
					frmShowVoucherHelp2.ShowDialog();
					return;
				}
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoVoucherFound"));
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabGRN.SelectedIndex = 0;
				ShowDetail();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabGRN_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
			{
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				Mode = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(23), false, TextCompare: false), global::Utility.Utility.EnumDataMode.Edit, global::Utility.Utility.EnumDataMode.ReadOnly));
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				if (cboSupplierRecords.Items.Count != 0)
				{
					return;
				}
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
			else
			{
				ShowDetail();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkLastClosing_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtBatchNo.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No Batch is selected for Barcode Labels");
					return;
				}
				dtCopy = ((DataTable)grdDtlRecords.DataSource).Copy();
				dtCopy.RejectChanges();
				if (rdoCustomTemp.Checked)
				{
					if (ddlbarcodes.DataSource == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						ddlbarcodes.Focus();
						return;
					}
					dtProducts = ((DataTable)grdDtlRecords.DataSource).Copy();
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
						catch (Exception ex2)
						{
							ProjectData.SetProjectError(ex2);
							Exception ex3 = ex2;
							throw ex3;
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
				FillModel("dtCopy");
				DataRowView dataRowView = (DataRowView)ddlbarcodes.SelectedItem;
				int num5 = 12;
				int num6 = 5;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRowView["with_size_color"])))
				{
					dataRowView["with_size_color"] = false;
				}
				GRNDAL.GenerateGRNBarcode(MaxProCode: (!Conversions.ToBoolean(dataRowView["with_size_color"])) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) : (Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) + 8), mobjModel: mobjModel, IsBarCodeWithSizeAndColor: Conversions.ToBoolean(dataRowView["with_size_color"]), ShopBaseCurrency: objDialogBOx.ShopBaseCurrency, ShopCurrency: objDialogBOx.ShopCurrencySymbol);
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
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkKeepFocus_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.KeepFocus = chkKeepFocus.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void grdDtlRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount != 0 && grdDtlRecords.GetRow() != null && grdDtlRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdDtlRecords.MoveLast();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlAddSupplier1_SupplierAdded(object sender, EventArgs e)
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
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
			if (cboSupplierRecords.Items.Count > 0)
			{
				cboSupplierRecords.SelectedIndex = 0;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlSessions1_GetUpdatedData(uiCtrlSessions sender)
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = sender.TblUpdates;
				if (dataTable == null)
				{
					return;
				}
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				DataTable dataTable2 = new DataTable();
				dataTable2 = dataTable.Clone();
				DataTable dataTable3 = new DataTable();
				dataTable2.Constraints.Add("PKey", dataTable2.Columns["ProductCode"], primaryKey: true);
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode='", row["ProductCode"]), "'")));
					decimal num = 0m;
					DataRow[] array2 = array;
					foreach (DataRow dataRow2 in array2)
					{
						num = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataRow2["Quantity"]));
					}
					if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) != 0 || mobjControlList["productEntryOnPO"] == null || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoId, string.Empty, TextCompare: false) == 0) && 0 == 0) || new GRNDAL().IsPrdExistInPo_ForSession(Conversions.ToInteger(LoadedPoId), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, usertype, Conversions.ToInteger(row["Product_Item_ID"]))) && dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["ProductCode"])) == null)
					{
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3["ProductCode"] = RuntimeHelpers.GetObjectValue(row["ProductCode"]);
						dataRow3["ProductName"] = RuntimeHelpers.GetObjectValue(row["ProductName"]);
						dataRow3["Quantity"] = num;
						dataRow3["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]);
						dataTable2.Rows.Add(dataRow3);
					}
				}
				grdDtlRecords.DataSource = null;
				dataTable2.PrimaryKey = null;
				dataTable2.Columns.Remove("ProductCode");
				dataTable2.Columns.Remove("ProductName");
				dataTable3 = null;
				int num3 = dataTable2.Columns.Count - 1;
				int num4 = dataTable2.Columns["Product_Item_ID"].Ordinal + 1;
				int num5 = num3;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 < num7)
					{
						break;
					}
					dataTable2.Columns.RemoveAt(num5);
					num5 += -1;
				}
				dataTable3 = new GRNDAL().GetResultRowBySession(dataTable2, dtpDate.Value, sender._SessionIds, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "GRN", (int)Math.Round(Conversion.Val(LoadedPoId + "")));
				grdDtlRecords.DataSource = dataTable3;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "";
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
			btnCurrentRetail.Visible = true;
			if ((TabGRN.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			}
			if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				txtInvoiceNo.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(14).ToString()))));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), "", grdAllRecords.GetValue(5).ToString()));
				txtBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), "", grdAllRecords.GetValue(12).ToString()));
				txtBillNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), "", grdAllRecords.GetValue(10).ToString()));
				dtpDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				PrevInvDate = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				dtpBillDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", grdAllRecords.GetValue(11).ToString()));
				dtpDueDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), "", grdAllRecords.GetValue(9).ToString()));
				rdoCash.Enabled = true;
				rdoCredit.Enabled = true;
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(17).ToString()), "", grdAllRecords.GetValue(17).ToString()));
				txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()))), 2));
				txtLoadingExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(20).ToString()), "", grdAllRecords.GetValue(20).ToString()))), 2));
				txtFreightExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(21).ToString()), "", grdAllRecords.GetValue(21).ToString()))), 2));
				txtOtherExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(22).ToString()), "", grdAllRecords.GetValue(22).ToString()))), 2));
				txtAdjustmentAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), "", grdAllRecords.GetValue(13).ToString()))), 2));
				double num = Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text);
				txtSalesTaxPercent.Text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					RuntimeHelpers.GetObjectValue(Interaction.IIf(num == 0.0, 0, Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), "", grdAllRecords.GetValue(16).ToString()))), 2) * (100.0 / num))),
					2
				}, null, null, null));
				txtSalesTax.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), "", grdAllRecords.GetValue(16).ToString()))), 2));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				cboPO.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(18).ToString()));
				LoadedPoId = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), "", grdAllRecords.GetValue(15).ToString()));
				LoadedPoNum = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), "", grdAllRecords.GetValue(18).ToString()));
				cboPO.Enabled = false;
				usertype = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(27).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(27).ToString()));
				DataTable dataSource = new GRNDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtBatchNo.Text));
				dtRFIDs = new GRNDAL().GetGRNRFIDs(intPkId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				grdDtlRecords.DataSource = dataSource;
				grdDtlRecords.RetrieveStructure();
				Mode = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(23), false, TextCompare: false), global::Utility.Utility.EnumDataMode.Edit, global::Utility.Utility.EnumDataMode.ReadOnly));
				chkPOHistory.Checked = false;
				chkPOHistory.Enabled = false;
				ApplyDetailGridSettings();
				if (grdDtlRecords.RecordCount > 0)
				{
					ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				}
				UiCtrlSessions1.SupplierInvoice = new SupplierInvoice();
				UiCtrlSessions1.SupplierInvoice.invoice_id = intPkId;
				UiCtrlSessions1.SupplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				if (grdDtlRecords.RecordCount > 0)
				{
					btnClearQty.Enabled = true;
					btnRates.Enabled = true;
				}
				else
				{
					btnClearQty.Enabled = false;
					btnRates.Enabled = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(grdAllRecords.GetValue(8).ToString()), global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: false) == 0)
				{
					rdoCash.Checked = true;
					strPreviousMode = "Cash";
				}
				else
				{
					rdoCredit.Checked = true;
					strPreviousMode = "Credit";
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(cboPO.Value)) > 0.0)
				{
					cboSupplier.Enabled = false;
				}
				else
				{
					cboSupplier.Enabled = true;
				}
				AttachmentName = grdAllRecords.GetValue(30).ToString();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(11))) == 0.0)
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void CalcInvAmt()
	{
		try
		{
			if (grdDtlRecords.RowCount > 0)
			{
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound));
			}
			else
			{
				txtInvoiceAmount.Text = "";
			}
			double num = Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text);
			txtSalesTax.Text = Conversions.ToString(Math.Round(num * (Conversion.Val(txtSalesTaxPercent.Text) / 100.0), global::Utility.Utility.gintAmountRound));
			num += Conversion.Val(txtSalesTax.Text);
			txtTotalAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text) + Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound));
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecords(int PONo = 0, int SKU = 0, string Condition = "", string IsLastItem = "")
	{
		int num = 6;
		int num2 = 0;
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0 && uiCtrlProductCode.txtProductCode.Text.Length > 0) ? true : false) && !new GRNDAL().IsPrdExistInPo(uiCtrlProductCode.ProductItemID, Conversions.ToInteger(LoadedPoNum), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductGRN"));
				return;
			}
			DataRowView dataRowView = default(DataRowView);
			if (((DataView)cboPO.DataSource).Count > 0)
			{
				dataRowView = (DataRowView)cboPO.SelectedItem;
			}
			if (dataRowView != null)
			{
				usertype = Conversions.ToString(dataRowView["User Type"]);
				num2 = Conversions.ToInteger(dataRowView["po_id"]);
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Validity").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						string strSql = " select po_date from tblpurchaseorders where po_id=" + Conversions.ToString(num2) + " and shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and UserType='" + usertype + "'";
						DALReports dALReports = new DALReports();
						DataRow dataRow = dALReports.ReturnDataRow(strSql);
						int num3 = 0;
						DateTime dateTime = default(DateTime);
						if (dataRow != null)
						{
							dateTime = Conversions.ToDate(dataRow[0]);
						}
						DateTime dateTime2 = dateTime;
						strSql = "SELECT config_value from tblShopConfiguration where config_name='Shop_PO_Validity_Days' and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
						dataRow = dALReports.ReturnDataRow(strSql);
						if (dataRow != null)
						{
							num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
						}
						if (DateTime.Compare(dateTime2.AddDays(num3).Date, CBOCollectionDAL.GetServerDateTime().Date) < 0)
						{
							if (mobjControlList["AllowExpiredPOs"] == null)
							{
								strSql = "update tblpurchaseorders set status='2' where po_id=" + Conversions.ToString(num2) + " and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
								ModUtlGlobalFunctions.ShowInformationMessage("PO validity days has been exceeded.\nPO Date                    :  " + Conversions.ToString(dateTime) + "\nShop Validity Days  :  " + Conversions.ToString(num3));
								grdDtlRecords.DataSource = null;
								FillPO();
								cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
								ActivityLog activityLog = new ActivityLog();
								activityLog.SQLType = "UPDATE";
								activityLog.TableName = "tblpurchaseorders";
								activityLog.SQL = strSql;
								activityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								sqlTransaction.Commit();
								return;
							}
							DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("PO validity days has been exceeded.\nDo you want to continue?", MessageBoxDefaultButton.Button1);
							if (dialogResult != DialogResult.Yes)
							{
								strSql = "update tblpurchaseorders set status='2' where po_id=" + Conversions.ToString(num2) + " and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
								grdDtlRecords.DataSource = null;
								FillPO();
								cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
								ActivityLog activityLog2 = new ActivityLog();
								activityLog2.SQLType = "UPDATE";
								activityLog2.TableName = "tblpurchaseorders";
								activityLog2.SQL = strSql;
								activityLog2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								UtilityDAL.BuildSQLLog(activityLog2, sqlTransaction);
								sqlTransaction.Commit();
								return;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					sqlTransaction.Rollback();
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
				}
			}
			int num4 = (((num2 == 0) | (Mode == 1)) ? 1 : new GRNDAL().GetNoOfSKUs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), (num2 == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoId, string.Empty, TextCompare: false) != 0) ? Conversions.ToInteger(LoadedPoId) : num2, usertype));
			if (num4 <= 0)
			{
				if (num2 != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("PO is either closed or does not exist.");
				}
				cboPO.Text = "";
				grdDtlRecords.DataSource = null;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				grdDtlRecords.ClearStructure();
			}
			DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
			if (dataTable != null)
			{
				DataRow[] array = dataTable.Select("Product_Item_ID = " + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
				if (array.Length != 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow2 in array2)
					{
						if (dataRow2 == null)
						{
							continue;
						}
						if (blnShowDuplicateMsg && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
						{
							num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("This product is already entered. Current Qty is ", dataRow2[26]), ", Do you want to add more quantity?")), "Confirmation", MessageBoxButtons.YesNo);
						}
						if (num != 6)
						{
							return;
						}
						if (uiCtrlProductCode.SessionQty != 0.0)
						{
							dataRow2[26] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[26], uiCtrlProductCode.SessionQty);
						}
						else if (!uiCtrlProductCode.UsingForSessions)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["excessQtyGRN"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0) ? true : false)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[26], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1)), dataRow2[24]), new GRNDAL().POPrdQty(uiCtrlProductCode.ProductItemID, Conversions.ToInteger(LoadedPoId), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), TextCompare: false))
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgexcessQtyGRN"));
									return;
								}
								dataRow2[26] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[26], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
							}
							else
							{
								dataRow2[26] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[26], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
							}
						}
						dataRow2[20] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2[11], dataRow2[15]), dataRow2[18]);
						dataRow2[22] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2[20], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataRow2[21])));
						dataRow2[30] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[29], dataRow2[28]);
						dataRow2[31] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[30], dataRow2[9]), dataRow2[26]);
						dataRow2[33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[31], dataRow2[9]);
						dataRow2[16] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[15], dataRow2[26]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							dataRow2[19] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[18], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2[31], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[30], dataRow2[9])));
						}
						else
						{
							dataRow2[19] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[18], dataRow2[31]);
						}
						dataRow2[27] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[19], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2[11], dataRow2[15]), dataRow2[26]));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow2[31], 0, TextCompare: false))
						{
							dataRow2[32] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[27], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[31], dataRow2[9]));
						}
						else
						{
							dataRow2[32] = RuntimeHelpers.GetObjectValue(dataRow2[32]);
						}
						grdDtlRecords.DataSource = dataTable;
						int row = dataTable.Rows.IndexOf(dataRow2);
						try
						{
							grdDtlRecords.Row = row;
						}
						catch (Exception ex4)
						{
							ProjectData.SetProjectError(ex4);
							Exception ex5 = ex4;
							ProjectData.ClearProjectError();
						}
						CalcInvAmt();
						return;
					}
				}
			}
			DataTable dataTable2 = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) != 0 || mobjControlList["productEntryOnPO"] == null) && 0 == 0) ? new GRNDAL().GetDetail(uiCtrlProductCode.ProductItemID, dtpDate.Value, num4, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2, "", usertype) : new GRNDAL().GetDetail(uiCtrlProductCode.ProductItemID, dtpDate.Value, num4, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, (num2 == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoId, string.Empty, TextCompare: false) != 0) ? Conversions.ToInteger(LoadedPoId) : num2, "", usertype, poBasedGrn: true, ((chkMaintainGridData.Checked | (Mode == 1) | (num4 == 1)) && ((uiCtrlProductCode.ProductItemID != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IsLastItem, "", TextCompare: false) != 0))) ? true : false));
			string text = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				DataRow[] array3 = dataTable2.Select("isRFIDProduct=True");
				if (array3.Length > 0)
				{
					DataRow[] array4 = array3;
					foreach (DataRow dataRow3 in array4)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow3[3]);
						}
						else if (!text.Contains(Conversions.ToString(dataRow3[3])))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "\r\n", dataRow3[3]));
						}
						dataRow3.Delete();
					}
					dataTable2.AcceptChanges();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowedOtherways") + "\r\n" + text);
				}
				dataTable2.AcceptChanges();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && dataTable2.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row2 in dataTable2.Rows)
				{
					row2["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
					Application.DoEvents();
				}
			}
			if ((dataTable2.Rows.Count > 0) & !blnFromPO)
			{
				dataTable2.Rows[0][26] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
				dataTable2.Rows[0][33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1), dataTable2.Rows[0][9]);
				dataTable2.Rows[0][27] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[0][20], dataTable2.Rows[0][26]);
				dataTable2.Rows[0][31] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][26]);
			}
			DataTable dataTable3 = new DataTable();
			if (((uint)((grdDtlRecords.RowCount == 0 && Mode != 1) ? 1 : 0) | ((grdDtlRecords.DataSource == null) ? 1u : 0u)) != 0)
			{
				grdDtlRecords.DataSource = dataTable2;
			}
			else
			{
				if (dataTable2.Rows.Count == 0)
				{
					return;
				}
				dataTable3 = (DataTable)grdDtlRecords.DataSource;
				dataTable3.ImportRow(dataTable2.Rows[0]);
				grdDtlRecords.DataSource = dataTable3;
			}
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecords.RecordCount > 1)
			{
				grdDtlRecords.MoveLast();
			}
			grdDtlRecords.Focus();
			grdDtlRecords.Col = 26;
			if (blnShowDuplicateMsg)
			{
				return;
			}
			if (uiCtrlProductCode.SessionQty <= 0.0)
			{
				grdDtlRecords.Delete();
				return;
			}
			grdDtlRecords.GetRow().BeginEdit();
			grdDtlRecords.GetRow().Cells[26].Value = uiCtrlProductCode.SessionQty;
			grdDtlRecords.GetRow().Cells[20].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetRow().Cells[11].Value, grdDtlRecords.GetRow().Cells[15].Value), grdDtlRecords.GetRow().Cells[18].Value);
			grdDtlRecords.GetRow().Cells[27].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetRow().Cells[20].Value, grdDtlRecords.GetRow().Cells[26].Value);
			grdDtlRecords.GetRow().Cells[22].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetRow().Cells[20].Value, Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", grdDtlRecords.GetRow().Cells[21].Value)));
			grdDtlRecords.GetRow().Cells[30].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetRow().Cells[29].Value, grdDtlRecords.GetRow().Cells[28].Value);
			grdDtlRecords.GetRow().Cells[31].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetRow().Cells[30].Value, grdDtlRecords.GetRow().Cells[9].Value), grdDtlRecords.GetRow().Cells[26].Value);
			grdDtlRecords.GetRow().Cells[33].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetRow().Cells[31].Value, grdDtlRecords.GetRow().Cells[9].Value);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDtlRecords.GetRow().Cells[31].Value, 0, TextCompare: false))
			{
				grdDtlRecords.GetRow().Cells[32].Value = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetRow().Cells[27].Value, grdDtlRecords.GetRow().Cells[31].Value);
			}
			else
			{
				grdDtlRecords.GetRow().Cells[32].Value = 0;
			}
			grdDtlRecords.GetRow().EndEdit();
			grdDtlRecords.Refresh();
			CalcInvAmt();
		}
		catch (Exception ex6)
		{
			ProjectData.SetProjectError(ex6);
			Exception ex7 = ex6;
			ModUtlGlobalFunctions.ShowErrorMessage(ex7.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyDetailGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				int num = grdDtlRecords.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].FormatString = "";
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[3].Visible = true;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0)
				{
					grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
					grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
				}
				unchecked
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
					{
						if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCost"] == null))
						{
							grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
							grdDtlRecords.RootTable.Columns[11].Visible = true;
							grdDtlRecords.RootTable.Columns[26].Visible = true;
							grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
							grdDtlRecords.RootTable.Columns[27].Visible = true;
							grdDtlRecords.RootTable.Columns[8].Visible = true;
							grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
							grdDtlRecords.RootTable.Columns[40].Visible = false;
							grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[19].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
							uiCtrlProductCode.Enabled = false;
							UiCtrlSessions1.Enabled = false;
							cboPO.Enabled = false;
							btnCriteriaLoader.Enabled = false;
							if (intPkId > 0 && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
							{
								grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
								grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
							}
						}
						else if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCost"] != null))
						{
							grdDtlRecords.RootTable.Columns[26].Visible = true;
							grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
							grdDtlRecords.RootTable.Columns[11].Visible = true;
							grdDtlRecords.RootTable.Columns[26].EditType = EditType.TextBox;
							grdDtlRecords.RootTable.Columns[27].Visible = true;
							grdDtlRecords.RootTable.Columns[8].Visible = true;
							grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
							grdDtlRecords.RootTable.Columns[40].Visible = true;
							grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[19].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
							grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
							uiCtrlProductCode.Enabled = true;
							UiCtrlSessions1.Enabled = true;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
							{
								if (mobjControlList["productEntryOnPO"] != null)
								{
									uiCtrlProductCode.Enabled = true;
									UiCtrlSessions1.Enabled = true;
									UiCtrlSessions1.btnOpenMergedSessions.Enabled = true;
									UiCtrlSessions1.btnMergeAllSessions.Enabled = true;
								}
								else
								{
									uiCtrlProductCode.Enabled = false;
									UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
									UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
									btnCriteriaLoader.Enabled = false;
								}
							}
							if (intPkId > 0 && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
							{
								grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
								grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
							}
						}
						else
						{
							grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
							grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
							grdDtlRecords.RootTable.Columns[11].Visible = false;
							grdDtlRecords.RootTable.Columns[26].Visible = true;
							grdDtlRecords.RootTable.Columns[26].EditType = EditType.TextBox;
							grdDtlRecords.RootTable.Columns[27].Visible = false;
							grdDtlRecords.RootTable.Columns[8].Visible = false;
							grdDtlRecords.RootTable.Columns[40].Visible = true;
							grdDtlRecords.RootTable.Columns[14].Visible = false;
							grdDtlRecords.RootTable.Columns[15].Visible = false;
							grdDtlRecords.RootTable.Columns[16].Visible = false;
							grdDtlRecords.RootTable.Columns[17].Visible = false;
							grdDtlRecords.RootTable.Columns[18].Visible = false;
							grdDtlRecords.RootTable.Columns[19].Visible = false;
							grdDtlRecords.RootTable.Columns[20].Visible = false;
							grdDtlRecords.RootTable.Columns[10].Visible = false;
							uiCtrlProductCode.Enabled = true;
							UiCtrlSessions1.Enabled = true;
							btnCriteriaLoader.Enabled = true;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
							{
								if (mobjControlList["productEntryOnPO"] != null)
								{
									uiCtrlProductCode.Enabled = true;
									UiCtrlSessions1.Enabled = true;
									UiCtrlSessions1.btnOpenMergedSessions.Enabled = true;
									UiCtrlSessions1.btnMergeAllSessions.Enabled = true;
									btnCriteriaLoader.Enabled = true;
								}
								else
								{
									uiCtrlProductCode.Enabled = false;
									UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
									UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
									btnCriteriaLoader.Enabled = false;
								}
							}
							if (intPkId > 0 && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
							{
								grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
								grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
							}
						}
					}
					else
					{
						grdDtlRecords.RootTable.Columns[26].Visible = true;
						grdDtlRecords.RootTable.Columns[9].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
						grdDtlRecords.RootTable.Columns[11].Visible = true;
						grdDtlRecords.RootTable.Columns[26].EditType = EditType.TextBox;
						grdDtlRecords.RootTable.Columns[27].Visible = true;
						grdDtlRecords.RootTable.Columns[8].Visible = true;
						grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
						grdDtlRecords.RootTable.Columns[40].Visible = true;
						grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[19].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
						grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
						uiCtrlProductCode.Enabled = true;
						UiCtrlSessions1.Enabled = true;
						btnCriteriaLoader.Enabled = true;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
						{
							if (mobjControlList["productEntryOnPO"] != null)
							{
								uiCtrlProductCode.Enabled = true;
								UiCtrlSessions1.Enabled = true;
								UiCtrlSessions1.btnOpenMergedSessions.Enabled = true;
								UiCtrlSessions1.btnMergeAllSessions.Enabled = true;
								btnCriteriaLoader.Enabled = true;
							}
							else
							{
								uiCtrlProductCode.Enabled = false;
								UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
								UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
								btnCriteriaLoader.Enabled = false;
							}
						}
						if (intPkId > 0 && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), false, true)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(24), true, TextCompare: false))
						{
							grdDtlRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
							grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
					{
						grdDtlRecords.RootTable.Columns[23].Visible = chkPOHistory.Checked;
						grdDtlRecords.RootTable.Columns[24].Visible = chkPOHistory.Checked;
						grdDtlRecords.RootTable.Columns[25].Visible = chkPOHistory.Checked;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[23].Visible = false;
						grdDtlRecords.RootTable.Columns[24].Visible = false;
						grdDtlRecords.RootTable.Columns[25].Visible = false;
					}
					grdDtlRecords.RootTable.Columns[7].Visible = true;
					grdDtlRecords.RootTable.Columns[33].Visible = true;
					grdDtlRecords.RootTable.Columns[39].Visible = true;
					grdDtlRecords.RootTable.Columns[3].Width = 130;
					grdDtlRecords.RootTable.Columns[4].Width = 220;
					grdDtlRecords.RootTable.Columns[5].Width = 60;
					grdDtlRecords.RootTable.Columns[6].Width = 75;
					grdDtlRecords.RootTable.Columns[7].Width = 50;
					grdDtlRecords.RootTable.Columns[8].Width = 50;
					grdDtlRecords.RootTable.Columns[9].Width = 50;
					grdDtlRecords.RootTable.Columns[10].Width = 50;
					grdDtlRecords.RootTable.Columns[11].Width = 50;
					grdDtlRecords.RootTable.Columns[14].Width = 50;
					grdDtlRecords.RootTable.Columns[15].Width = 50;
					grdDtlRecords.RootTable.Columns[16].Width = 50;
					grdDtlRecords.RootTable.Columns[20].Width = 50;
					grdDtlRecords.RootTable.Columns[23].Width = 50;
					grdDtlRecords.RootTable.Columns[24].Width = 50;
					grdDtlRecords.RootTable.Columns[25].Width = 50;
					grdDtlRecords.RootTable.Columns[26].Width = 50;
					grdDtlRecords.RootTable.Columns[27].Width = 80;
					grdDtlRecords.RootTable.Columns[28].Width = 50;
					grdDtlRecords.RootTable.Columns[29].Width = 50;
					grdDtlRecords.RootTable.Columns[30].Width = 50;
					grdDtlRecords.RootTable.Columns[31].Width = 50;
					grdDtlRecords.RootTable.Columns[32].Width = 80;
					grdDtlRecords.RootTable.Columns[33].Width = 50;
					grdDtlRecords.RootTable.Columns[39].Width = 150;
					grdDtlRecords.RootTable.Columns[40].Width = 75;
					grdDtlRecords.RootTable.Columns[18].Width = 50;
					grdDtlRecords.RootTable.Columns[19].Width = 50;
					grdDtlRecords.RootTable.Columns[17].Width = 50;
				}
				int num5 = grdDtlRecords.RootTable.Columns.Count - 1;
				num2 = 0;
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].Selectable = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[26].Selectable = true;
				grdDtlRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[39].Selectable = true;
				grdDtlRecords.RootTable.Columns[39].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[15].Selectable = true;
				grdDtlRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[16].Selectable = true;
				grdDtlRecords.RootTable.Columns[16].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[17].Selectable = true;
				grdDtlRecords.RootTable.Columns[17].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[18].Selectable = true;
				grdDtlRecords.RootTable.Columns[18].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[19].Selectable = true;
				grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[28].Selectable = true;
				grdDtlRecords.RootTable.Columns[28].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[29].Selectable = true;
				grdDtlRecords.RootTable.Columns[29].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[18].Caption = "PT Amount";
				grdDtlRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[19].Caption = "Total PT Amount";
				grdDtlRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[31].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[31].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdDtlRecords.RootTable.Columns[32].Visible = false;
					}
					else if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCost"] != null))
					{
						grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[30].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[30].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
						grdDtlRecords.RootTable.Columns[31].EditType = EditType.NoEdit;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
					grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
					grdDtlRecords.RootTable.Columns[30].Visible = chkFOC.Checked;
					grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
					grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
				}
				if (mobjControlList["Editable Rate Of GRN"] != null)
				{
					grdDtlRecords.RootTable.Columns[11].Selectable = true;
					grdDtlRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[11].Selectable = false;
					grdDtlRecords.RootTable.Columns[11].CellStyle.BackColor = Color.Transparent;
				}
				if (((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: false) == 0)) && blnEditablePrice)
				{
					grdDtlRecords.RootTable.Columns[8].Selectable = true;
					grdDtlRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[10].Selectable = true;
					grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				if (blnShowProductExpiry)
				{
					grdDtlRecords.RootTable.Columns[35].Visible = true;
					grdDtlRecords.RootTable.Columns[35].Selectable = true;
					grdDtlRecords.RootTable.Columns[35].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[35].EditType = EditType.CalendarCombo;
					grdDtlRecords.RootTable.Columns[35].FormatString = "dd/MM/yyyy";
					grdDtlRecords.RootTable.Columns[34].Visible = true;
					grdDtlRecords.RootTable.Columns[34].Selectable = true;
					grdDtlRecords.RootTable.Columns[34].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				grdDtlRecords.RootTable.Columns[40].Selectable = true;
				grdDtlRecords.RootTable.Columns[40].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.GetValue(1);
				grdDtlRecords.RootTable.Columns[27].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[33].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[31].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				CalcInvAmt1();
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[9].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[26].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
				grdDtlRecords.RootTable.Columns[11].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[8].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[10].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDtlRecords.RootTable.Columns[12].Visible = chkMargin.Checked;
					grdDtlRecords.RootTable.Columns[13].Visible = chkMargin.Checked;
					grdDtlRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdDtlRecords.RootTable.Columns[12].Visible = false;
					grdDtlRecords.RootTable.Columns[13].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
				grdDtlRecords.RootTable.Columns[35].FormatString = "dd/MM/yyyy";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").Trim().ToUpper(), "PHARMACY", TextCompare: false) == 0)
				{
					grdDtlRecords.FilterMode = FilterMode.Automatic;
					grdDtlRecords.RootTable.Columns[3].Selectable = true;
					grdDtlRecords.RootTable.Columns[4].Selectable = true;
					grdDtlRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns["Delete"].FilterEditType = FilterEditType.NoEdit;
				}
				else
				{
					grdDtlRecords.FilterMode = FilterMode.None;
				}
				if (mobjControlList["EditableST"] == null)
				{
					grdDtlRecords.RootTable.Columns[17].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[18].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[17].CellStyle.BackColor = Control.DefaultBackColor;
					grdDtlRecords.RootTable.Columns[18].CellStyle.BackColor = Control.DefaultBackColor;
					grdDtlRecords.RootTable.Columns[19].CellStyle.BackColor = Control.DefaultBackColor;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[17].EditType = EditType.TextBox;
					grdDtlRecords.RootTable.Columns[18].EditType = EditType.TextBox;
					grdDtlRecords.RootTable.Columns[19].EditType = EditType.TextBox;
				}
				grdDtlRecords.RootTable.Columns[36].ButtonStyle = ButtonStyle.ButtonCell;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[36].Visible = true;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[36].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[38].Visible = false;
				grdDtlRecords.RootTable.Columns[37].ButtonStyle = ButtonStyle.ButtonCell;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
				{
					grdDtlRecords.RootTable.Columns[37].Visible = true;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[37].Visible = false;
				}
				if (mobjControlList["AllowFOCDisc"] == null)
				{
					grdDtlRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[16].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[30].EditType = EditType.NoEdit;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[16].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[28].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[29].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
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
				dtBatchDetail = new DataTable();
				MyProject.Forms.frmAddBatchDetail.dtBatchDetails = null;
				ShowDetail();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void cboSupplier_KeyDown(object sender, KeyEventArgs e)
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

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (btnSave.Enabled)
			{
				GetSupplierLastPaymentMode();
				if (mobjControlList["RestrictCashEntry"] != null)
				{
					rdoCash.Enabled = false;
				}
				else
				{
					rdoCash.Enabled = true;
				}
				if (mobjControlList["RestrictCreditEntry"] != null)
				{
					rdoCredit.Enabled = false;
				}
				else
				{
					rdoCredit.Enabled = true;
				}
			}
			else
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPreviousMode, "Cash", TextCompare: false) == 0) & rdoCredit.Checked)
				{
					rdoCredit.Checked = false;
					rdoCash.Checked = true;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPreviousMode, "Credit", TextCompare: false) == 0) & rdoCash.Checked)
				{
					rdoCash.Checked = false;
					rdoCredit.Checked = true;
				}
				rdoCash.Enabled = false;
				rdoCredit.Enabled = false;
			}
			if (dtPO != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0))
				{
					grdDtlRecords.DataSource = null;
					txtInvoiceAmount.Text = string.Empty;
					txtTotalAmount.Text = string.Empty;
					txtSalesTax.Text = string.Empty;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					uiCtrlProductCode.Enabled = false;
					UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
					UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
					btnCriteriaLoader.Enabled = false;
				}
				DataRow dataRow = dtPO.NewRow();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
				cboPO.DataSource = filterDataFromDataTable;
				ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboPO.Name, cboPO);
				cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
				intSupplierCreditDays = Conversions.ToInteger(CommonDAL.GetSupplierCreditDays(Conversions.ToInteger(cboSupplier.SelectedValue)));
				if (intSupplierCreditDays > 0)
				{
					dtpDueDate.Value = dtpDueDate.Value.AddDays(intSupplierCreditDays);
				}
				else
				{
					dtpDueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboPO_LostFocus(object sender, EventArgs e)
	{
		try
		{
			LoadedPoNum = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0))
			{
				return;
			}
			if (!Versioned.IsNumeric(cboPO.Text))
			{
			}
			uiCtrlProductCode.Text = "";
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			blnFromPO = true;
			if (chkMaintainGridData.Checked)
			{
				GetDetailRecordsForPO();
			}
			else
			{
				grdDtlRecords.DataSource = null;
				dtRFIDs = new DataTable();
				GetDetailRecords();
			}
			blnFromPO = false;
			if (((cboSupplier.SelectedIndex > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text.ToString(), "---Select---", TextCompare: false) != 0)) && Conversions.ToDouble(cboPO.Text) > 0.0)
			{
				if (!new GRNDAL().IsValidPo(checked((int)Math.Round(Conversion.Val(NewLateBinding.LateIndexGet(cboPO.SelectedItem, new object[1] { 0 }, null).ToString()))), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), usertype))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCompletePoReceived"));
					cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					if (mobjControlList["productEntryOnPO"] != null)
					{
						uiCtrlProductCode.Enabled = true;
						UiCtrlSessions1.Enabled = true;
						UiCtrlSessions1.btnOpenMergedSessions.Enabled = true;
						UiCtrlSessions1.btnMergeAllSessions.Enabled = true;
						btnCriteriaLoader.Enabled = true;
					}
					else
					{
						uiCtrlProductCode.Enabled = false;
						UiCtrlSessions1.btnOpenMergedSessions.Enabled = false;
						UiCtrlSessions1.btnMergeAllSessions.Enabled = false;
						btnCriteriaLoader.Enabled = false;
					}
				}
			}
			btnClearQty.Enabled = true;
			btnRates.Enabled = true;
			LoadedPoNum = cboPO.Text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, "---Select---", TextCompare: false) != 0)
			{
				GRNDAL gRNDAL = new GRNDAL();
				LoadedPoId = Conversions.ToString(gRNDAL.GetPOIdAgainstPONo(Conversions.ToInteger(LoadedPoNum), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		checked
		{
			try
			{
				if (((e.Column.Index == 9) | (e.Column.Index == 8) | (e.Column.Index == 11) | (e.Column.Index == 15) | (e.Column.Index == 17) | (e.Column.Index == 14) | (e.Column.Index == 18) | (e.Column.Index == 26) | (e.Column.Index == 28) | (e.Column.Index == 29)) && !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && e.Column.Index == 26) ? true : false) && ((mobjControlList["excessQtyGRN"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetValue(26), grdDtlRecords.GetValue(24)), new GRNDAL().POPrdQty(Conversions.ToInteger(grdDtlRecords.GetValue(1)), Conversions.ToInteger(LoadedPoId), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgexcessQtyGRN"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				if ((((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: false) == 0)) & Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"))) && (btnUpdate.Enabled & (e.Column.Index == 8)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(e.InitialValue, e.Value, TextCompare: false))
				{
					string name = grdDtlRecords.GetValue(1).ToString();
					if (updatedRetailValue[name] != null)
					{
						updatedRetailValue.Set(name, Conversions.ToString(e.Value));
					}
					else
					{
						updatedRetailValue.Add(name, Conversions.ToString(e.Value));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(26), 0, TextCompare: false))
				{
					e.Value = 0;
				}
				string text = e.Value.ToString();
				short num = 0;
				short num2 = (short)text.Length;
				short num3 = 1;
				while (true)
				{
					short num4 = num3;
					short num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(text, num3, 1).ToString(), ".", TextCompare: false) == 0)
					{
						num++;
					}
					num3 = (short)unchecked(num3 + 1);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), ".", TextCompare: false) == 0)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				if (num > 1)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				switch (e.Column.Index)
				{
				case 8:
				case 10:
				case 11:
				case 15:
				case 18:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 9:
				case 26:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
					if (e.Column.Index == 9 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(e.Value, 0.0001, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgConverstionFactor"));
						e.Value = 1;
					}
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintQtyRound);
					break;
				case 28:
				case 29:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintQtyRound);
					break;
				case 14:
				case 17:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 2);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				}
				if (e.Column.Index == 26 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && byPassRFIDRight && dtRFIDs.Rows.Count > 0)
				{
					double num6 = Conversions.ToDouble(dtRFIDs.Compute("count(RFID)", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID = ", grdDtlRecords.GetValue(1)))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(26), num6, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLessRFIDQty"));
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					}
				}
				if (e.Column.Index == 11)
				{
					DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + Strings.Replace(grdDtlRecords.GetValue(4).ToString(), "'", "''") + "'");
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(10), e.Value, TextCompare: false) && ModUtlGlobalFunctions.ShowConfirmationMessage("Cost Price is greater than Retail Price. Do you want to proceed?", MessageBoxDefaultButton.Button2) == DialogResult.No)
					{
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
						e.Cancel = true;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && ((e.Column.Index == 34) | (e.Column.Index == 35)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), e.InitialValue.ToString(), TextCompare: false) != 0)
				{
					if ((MyProject.Forms.frmAddBatchDetail.dtBatchDetails == null && Mode == 1) ? true : false)
					{
						MyProject.Forms.frmAddBatchDetail.RefNO = intPkId;
						MyProject.Forms.frmAddBatchDetail.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						MyProject.Forms.frmAddBatchDetail.ProductItemID = 0;
						MyProject.Forms.frmAddBatchDetail.Mode = 1;
						MyProject.Forms.frmAddBatchDetail.GetAllRecords();
					}
					if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails != null)
					{
						DataRow[] array = MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", grdDtlRecords.CurrentRow.Cells[1].Value), "")));
						if (array.Length > 1)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Multiple batches against {" + grdDtlRecords.CurrentRow.Cells[4].Value.ToString() + "} exist, so kindly click the 'Batch Detail' button of this product in the grid and make changes at 'Batch Details' popup");
							e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
						}
						else
						{
							DataRow[] array2 = array;
							foreach (DataRow dataRow in array2)
							{
								dataRow.Delete();
							}
							MyProject.Forms.frmAddBatchDetail.dtBatchDetails.AcceptChanges();
							if (dtBatchDetail != null && dtBatchDetail.Rows.Count > 0)
							{
								DataRow[] array3 = dtBatchDetail.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", grdDtlRecords.CurrentRow.Cells[1].Value), "")));
								if (array3.Length > 0)
								{
									DataRow[] array4 = array3;
									foreach (DataRow dataRow2 in array4)
									{
										dataRow2.Delete();
									}
									dtBatchDetail.AcceptChanges();
								}
							}
						}
					}
				}
				if (e.Column.Index == 9)
				{
					grdDtlRecords.SetValue(11, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(11), e.InitialValue), e.Value));
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabGRN.SelectedIndex = 0;
				ShowDetail();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabGRN_MouseDown(object sender, MouseEventArgs e)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkShowAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void cboSupplier_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cboSupplier.FindStringExact(cboSupplier.Text) < 0)
			{
				cboSupplier.SelectedIndex = 0;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyScreenCustomization()
	{
		try
		{
			string commandText = "SELECT    tblDefScreenCustomization.ControlName  FROM     tblDefScreenCustomization INNER JOIN tblSecurityForm ON   tblDefScreenCustomization.FormID= tblSecurityForm.Form_ID   WHERE tblSecurityForm.FORM_NAME_new='" + Name + "'  AND tblDefScreenCustomization.Hidden=1";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = "btnReport";
			}
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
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
				btnGroupRight.Visible = false;
			}
			if (!mDIParent.mnuConfiguration.Visible)
			{
				btnDefProducts.Visible = false;
				btnSysConfig.Visible = false;
				btnSupplier.Visible = false;
				btnGRNPosting.Visible = false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
			{
				btnGRNMatrix.Visible = false;
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ProjectData.ClearProjectError();
		}
	}

	private void FunAddPrevCostParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseWithPreviousCost.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("@Date", dtpDate.Value);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
			{
				GetAllRecords();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboSupplierRecords_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
			{
				GetAllRecords();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(23), true, TextCompare: false))
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSupplierLastPaymentMode()
	{
		try
		{
			if (cboSupplier.SelectedIndex <= 0)
			{
				return;
			}
			if ((mobjControlList["RestrictCreditEntry"] == null && mobjControlList["RestrictCashEntry"] == null) ? true : false)
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select  Payment_mode   from tblsupplierINvoice where  invoice_id = (select max(invoice_id) from tblsupplierINvoice where    supplier_id = ", cboSupplier.SelectedValue), " and shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") and shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ""));
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
				if (dataRow == null)
				{
					try
					{
						switch (global::Utility.Utility.GetSystemConfigurationValue("PaymentMode"))
						{
						case "Cash":
							rdoCash.Checked = true;
							break;
						default:
							rdoCredit.Checked = true;
							break;
						case null:
						case "":
							rdoCash.Checked = true;
							break;
						}
						return;
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						rdoCash.Checked = true;
						ProjectData.ClearProjectError();
						return;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow[0].ToString().Trim(), "Cash", TextCompare: false) == 0)
				{
					rdoCash.Checked = true;
				}
				else
				{
					rdoCredit.Checked = true;
				}
			}
			else if ((mobjControlList["RestrictCreditEntry"] != null && mobjControlList["RestrictCashEntry"] != null) ? true : false)
			{
				btnSave.Enabled = false;
			}
			else if (mobjControlList["RestrictCashEntry"] != null)
			{
				rdoCash.Enabled = false;
				rdoCredit.Checked = true;
			}
			else if (mobjControlList["RestrictCreditEntry"] != null)
			{
				rdoCredit.Enabled = false;
				rdoCash.Checked = true;
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			throw ex5;
		}
	}

	private void grdDtlRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (grdDtlRecords.Col == -1)
			{
				return;
			}
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Sale and Purchase history.");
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_GotFocus(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			textBox.SelectAll();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_Leave(object sender, EventArgs e)
	{
		try
		{
			txtBatchTo.Text = txtBatchFrom.Text;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelpForKeys_Click(object sender, EventArgs e)
	{
		try
		{
			frmGRNHelpKeys frmGRNHelpKeys2 = new frmGRNHelpKeys();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmGRNHelpKeys2, frmGRNHelpKeys2.Name);
			frmGRNHelpKeys2.ShowDialog();
			frmGRNHelpKeys2 = null;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void UiCtrlScreenLock1_GetLogIn()
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		ApplySecurity(LastMode);
		ApplyDetailGridSettings();
		ApplyGridSettings();
	}

	private void grdDtlRecords_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			grdDtlRecords_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
			e.Cancel = true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  CheckExpiryAndBatch   change by farooq ul hassan cr# 3300
	///  </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	private bool CheckExpiryAndBatch()
	{
		checked
		{
			bool result2 = default(bool);
			try
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords.MoveFirst();
				}
				if (!btnNew.Enabled)
				{
					int num = grdDtlRecords.RecordCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(grdDtlRecords.GetValue(34), "", TextCompare: false), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))) != 0.0)))
						{
							if (!DateTime.TryParse(grdDtlRecords.GetValue(35).ToString(), out var _))
							{
								result2 = true;
								return result2;
							}
							grdDtlRecords.MoveNext();
							num2++;
							continue;
						}
						result2 = false;
						return result2;
					}
					result2 = true;
					return result2;
				}
				if (btnNew.Enabled)
				{
					int num5 = grdDtlRecords.RecordCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(grdDtlRecords.GetValue(34), "", TextCompare: false), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))) != 0.0)))
						{
							if (!DateTime.TryParse(grdDtlRecords.GetValue(35).ToString(), out var _))
							{
								result2 = true;
								return result2;
							}
							grdDtlRecords.MoveNext();
							num6++;
							continue;
						}
						result2 = false;
						return result2;
					}
					result2 = true;
					return result2;
				}
				result2 = false;
				return result2;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
			return result2;
		}
	}

	private bool CheckZeroQty()
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords.MoveFirst();
				}
				if (!btnNew.Enabled)
				{
					int recordCount = grdDtlRecords.RecordCount;
					int num = 0;
					while (true)
					{
						int num2 = num;
						int num3 = recordCount;
						if (num2 <= num3)
						{
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(26))) <= 0.0)
							{
								result = true;
								return result;
							}
							grdDtlRecords.MoveNext();
							num++;
							continue;
						}
						break;
					}
				}
				else if (btnNew.Enabled)
				{
					int recordCount2 = grdDtlRecords.RecordCount;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num3 = recordCount2;
						if (num5 > num3)
						{
							break;
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(26))) <= 0.0)
						{
							result = true;
							return result;
						}
						grdDtlRecords.MoveNext();
						num4++;
					}
				}
				result = false;
				return result;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void btnClearQty_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Clearing Quantity");
				grdDtlRecords.MoveFirst();
				int num = grdDtlRecords.RecordCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.SetValue(26, 0);
					grdDtlRecords.SetValue(33, 0);
					grdDtlRecords.SetValue(27, 0);
					grdDtlRecords.UpdateData();
					grdDtlRecords.MoveNext();
					num2++;
				}
				CalcInvAmt();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	public new void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}

	private bool CheckNegitiveQty()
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(26))) == -1.0)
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void txtAdjustmentAmount_KeyPress(object sender, KeyPressEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & textBox.Text.Contains("."))
		{
			e.Handled = true;
			return;
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Text, "", TextCompare: false) == 0))
		{
			textBox.Text = "0.";
			textBox.Select(textBox.Text.Length, 0);
			e.Handled = true;
			return;
		}
		string[] array = txtAdjustmentAmount.Text.Split('-');
		if ((array.Length == 1) & (txtAdjustmentAmount.Text.IndexOf("-") == 0))
		{
			e.Handled = true;
			return;
		}
		if ((array.Length > 1) & (e.KeyChar == '-'))
		{
			e.Handled = true;
			return;
		}
		if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-'))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void btnApplyDiscount_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdjustmentAmount.Text, "", TextCompare: false) == 0)
				{
					return;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[15], AggregateFunction.Sum), 0, TextCompare: false))
				{
					dialogResult = MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgApplyDiscountConfirm"), "Apply Discount", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				double num = Conversions.ToDouble(txtAdjustmentAmount.Text);
				txtAdjustmentAmount.Text = "";
				CalcInvAmt1();
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable.Rows[num3].RowState != DataRowState.Deleted && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[num3]["Total Amt"], 0, TextCompare: false))
					{
						double num6 = 0.0;
						num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["Total Amt"], txtTotalAmount.Text));
						num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num6 * num, dataTable.Rows[num3]["Pack Qty"]));
						dataTable.Rows[num3]["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, dataTable.Rows[num3]["Pack Qty"]);
						dataTable.Rows[num3]["Disc Amt"] = num6;
						dataTable.Rows[num3]["Disc%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, dataTable.Rows[num3]["Pack Qty"]), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["Pack Qty"], dataTable.Rows[num3]["Rate"])), 100);
						double num7 = 0.0;
						double num8 = 0.0;
						double num9 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], dataTable.Rows[num3]["Disc Amt"]));
						num7 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Tax At Retail Price"])), false, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Tax At Retail Price"])), true, TextCompare: false)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num9, dataTable.Rows[num3]["ST%"]), 100)) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["RP Unit"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["RP Unit"], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["ST%"], 100))))));
						dataTable.Rows[num3]["ST Amt"] = num7;
						num8 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], num6), num7));
						dataTable.Rows[num3]["N Rate"] = num8;
						double num10 = 0.0;
						double num11 = 0.0;
						double num12 = 0.0;
						double num13 = 0.0;
						dataTable.Rows[num3]["Net Cost PU"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num8, dataTable.Rows[num3]["Other Cost"]);
						num11 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Scheme"], dataTable.Rows[num3]["Sampling"]));
						dataTable.Rows[num3]["FOC"] = num11;
						num12 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num11, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["Qty/Unit"], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Qty/Unit"]))), dataTable.Rows[num3]["Pack Qty"]));
						dataTable.Rows[num3]["Total Qty"] = num12;
						num13 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num12, dataTable.Rows[num3]["Qty/Unit"]));
						dataTable.Rows[num3]["Unit Qty"] = num13;
						dataTable.Rows[num3]["Margin"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["RP Unit"], dataTable.Rows[num3]["N Rate"]);
						dataTable.Rows[num3]["Margin%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["Margin"], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["RP Unit"], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["RP Unit"]))), 100);
						dataTable.Rows[num3]["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["Disc Amt"], dataTable.Rows[num3]["Pack Qty"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Pack Qty"]);
						}
						else
						{
							dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Total Qty"]);
						}
						num10 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Total ST Amt"], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num9, dataTable.Rows[num3]["Pack Qty"])));
						if (num13 == 0.0)
						{
							dataTable.Rows[num3]["Cost Price"] = 0;
						}
						else
						{
							dataTable.Rows[num3]["Cost Price"] = num10 / num13;
						}
						dataTable.Rows[num3]["Total Amt"] = Math.Round(num10, global::Utility.Utility.gintAmountRound);
					}
					num3++;
				}
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnApplySalesTax_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseTax.Text, "", TextCompare: false) == 0)
				{
					return;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[18], AggregateFunction.Sum), 0, TextCompare: false))
				{
					dialogResult = MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgApplySalesTaxConfirm"), "Apply Sales Tax", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				double num = Conversions.ToDouble(txtPurchaseTax.Text);
				txtPurchaseTax.Text = "";
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable.Rows[num3].RowState != DataRowState.Deleted && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[num3]["Total Amt"], 0, TextCompare: false))
					{
						dataTable.Rows[num3]["ST%"] = num;
						double num6 = 0.0;
						double num7 = 0.0;
						double num8 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], dataTable.Rows[num3]["Disc Amt"]));
						num6 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Tax At Retail Price"])), false, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Tax At Retail Price"])), true, TextCompare: false)) ? (num8 * num / 100.0) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["RP Unit"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["RP Unit"], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["ST%"], 100))))));
						dataTable.Rows[num3]["ST Amt"] = num6;
						num7 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], dataTable.Rows[num3]["Disc Amt"]), num6));
						dataTable.Rows[num3]["N Rate"] = num7;
						double num9 = 0.0;
						double num10 = 0.0;
						double num11 = 0.0;
						double num12 = 0.0;
						dataTable.Rows[num3]["Net Cost PU"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num7, dataTable.Rows[num3]["Other Cost"]);
						num10 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Scheme"], dataTable.Rows[num3]["Sampling"]));
						dataTable.Rows[num3]["FOC"] = num10;
						num11 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num10, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["Qty/Unit"], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Qty/Unit"]))), dataTable.Rows[num3]["Pack Qty"]));
						dataTable.Rows[num3]["Total Qty"] = num11;
						num12 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num11, dataTable.Rows[num3]["Qty/Unit"]));
						dataTable.Rows[num3]["Unit Qty"] = num12;
						dataTable.Rows[num3]["Margin"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["RP Unit"], dataTable.Rows[num3]["N Rate"]);
						dataTable.Rows[num3]["Margin%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["Margin"], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["RP Unit"], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["RP Unit"]))), 100);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							try
							{
								dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Total Qty"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num10, dataTable.Rows[num3]["Qty/Unit"])));
							}
							catch (Exception ex2)
							{
								ProjectData.SetProjectError(ex2);
								Exception ex3 = ex2;
								dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Total Qty"]);
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Total Qty"]);
						}
						dataTable.Rows[num3]["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["Disc Amt"], dataTable.Rows[num3]["Pack Qty"]);
						num9 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Total ST Amt"], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num8, dataTable.Rows[num3]["Pack Qty"])));
						if (num12 == 0.0)
						{
							dataTable.Rows[num3]["Cost Price"] = 0;
						}
						else
						{
							dataTable.Rows[num3]["Cost Price"] = num9 / num12;
						}
						dataTable.Rows[num3]["Total Amt"] = Math.Round(num9, global::Utility.Utility.gintAmountRound);
					}
					num3++;
				}
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdDtlRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.F3 && grdDtlRecords.Col == 8) ? true : false)
			{
				Retailprice_Panel.Visible = true;
				txt_Percentage.Focus();
				double num = Convert.ToDouble(grdDtlRecords.GetValue(8).ToString()) / (Convert.ToDouble(grdDtlRecords.GetValue(11).ToString()) / Convert.ToDouble(grdDtlRecords.GetValue(9).ToString())) * 100.0;
				if ((Convert.ToDouble(grdDtlRecords.GetValue(11).ToString()) == 0.0) | (num == 0.0))
				{
					lbl_CurrentPrecentage.Text = "Retail Price as % of Cost Price = " + Conversions.ToString(0.0);
				}
				else
				{
					lbl_CurrentPrecentage.Text = "Retail Price as % of Cost Price = Cost Price + " + (num - 100.0).ToString("0.00") + "%";
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txt_Percentage_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (txt_Percentage.Text.IndexOf(".") == -1))
			{
				e.Handled = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void txt_Percentage_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Return && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txt_Percentage.Text, "", TextCompare: false) != 0) ? true : false)
			{
				string name = grdDtlRecords.GetValue(1).ToString();
				Retailprice_Panel.Visible = false;
				double num = Convert.ToDouble(grdDtlRecords.GetValue(11).ToString()) * Convert.ToDouble(txt_Percentage.Text) / 100.0;
				double num2 = (Convert.ToDouble(grdDtlRecords.GetValue(11).ToString()) + num) / Convert.ToDouble(grdDtlRecords.GetValue(9).ToString());
				grdDtlRecords.SetValue(8, num2);
				if (updatedRetailValue[name] != null)
				{
					updatedRetailValue.Set(name, Conversions.ToString(num2));
				}
				else
				{
					updatedRetailValue.Add(name, Conversions.ToString(num2));
				}
				grdDtlRecords.Refresh();
				grdDtlRecords.Update();
				grdDtlRecords.UpdateData();
				grdDtlRecords.SetValue(15, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(14), 100), grdDtlRecords.GetValue(11)));
				grdDtlRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(8), grdDtlRecords.GetValue(9)));
				double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(43))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(10), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)))));
				}
				else
				{
					grdDtlRecords.SetValue(18, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num3, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(17), 100)));
				}
				grdDtlRecords.SetValue(12, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(10), grdDtlRecords.GetValue(20)));
				grdDtlRecords.SetValue(13, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(12), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetValue(10), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(10)))), 100));
				grdDtlRecords.SetValue(19, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(18), grdDtlRecords.GetValue(26)));
				grdDtlRecords.SetValue(16, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(15), grdDtlRecords.GetValue(26)));
				grdDtlRecords.SetValue(20, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(11), grdDtlRecords.GetValue(15)), grdDtlRecords.GetValue(18)));
				grdDtlRecords.SetValue(27, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(20), grdDtlRecords.GetValue(26)));
				grdDtlRecords.Refresh();
				grdDtlRecords.Update();
				grdDtlRecords.UpdateData();
				txt_Percentage.Text = "";
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Retailprice_Panel.Visible = false;
				txt_Percentage.Text = "";
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			string strSql = "SELECT     tblDefProductPrice.product_item_id   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoId, string.Empty, TextCompare: false) != 0) ? true : false)
			{
				DataTable pOItemID = new GRNDAL().GetPOItemID(Conversions.ToInteger(LoadedPoId), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, usertype);
				if (pOItemID.Rows.Count > dataTable.Rows.Count)
				{
					if (pOItemID.Constraints.Count < 1)
					{
						UniqueConstraint constraint = new UniqueConstraint("ProditemIDPO", pOItemID.Columns["Product_Item_Id"], isPrimaryKey: true);
						pOItemID.Constraints.Add(constraint);
					}
					foreach (DataRow row in dataTable.Rows)
					{
						DataRow dataRow2 = pOItemID.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_Id"]));
						if (dataRow2 == null)
						{
							row.Delete();
						}
					}
					dataTable.AcceptChanges();
				}
				else
				{
					if (dataTable.Constraints.Count < 1)
					{
						UniqueConstraint constraint2 = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_Id"], isPrimaryKey: true);
						dataTable.Constraints.Add(constraint2);
					}
					foreach (DataRow row2 in pOItemID.Rows)
					{
						DataRow dataRow4 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row2["Product_Item_Id"]));
						if (dataRow4 == null)
						{
							row2.Delete();
						}
					}
					pOItemID.AcceptChanges();
					dataTable = null;
					dataTable = pOItemID;
				}
			}
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No data found");
				return;
			}
			grdDtlRecords.DataSource = null;
			DataTable resultRow = new GRNDAL().GetResultRow(dataTable, dtpDate.Value, "GRN", checked((int)Math.Round(Conversion.Val(LoadedPoId + ""))), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			string text = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				DataRow[] array = resultRow.Select("isRFIDProduct=True");
				if (array.Length > 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow5 in array2)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow5[3]);
						}
						else if (!text.Contains(Conversions.ToString(dataRow5[3])))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "\r\n", dataRow5[3]));
						}
						dataRow5.Delete();
					}
					resultRow.AcceptChanges();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowedOtherways") + "\r\n" + text);
				}
				resultRow.AcceptChanges();
				dtRFIDs = new DataTable();
			}
			grdDtlRecords.DataSource = resultRow;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			UiCtrlGridBar1.txtGridTitle.Text = "";
			waitCursor = Cursors.Arrow;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
		dataRow[0] = txtBatchNo.Name;
		dataRow[1] = txtBatchNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpDueDate.Name;
		dataRow[1] = dtpDueDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpDate.Name;
		dataRow[1] = dtpDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtBillNo.Name;
		dataRow[1] = txtBillNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpBillDate.Name;
		dataRow[1] = dtpBillDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdoCash.Name;
		dataRow[1] = rdoCash.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = rdoCredit.Name;
		dataRow[1] = rdoCredit.Checked;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtComments.Name;
		dataRow[1] = txtComments.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtInvoiceNo.Name;
		dataRow[1] = txtInvoiceNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtInvoiceAmount.Name;
		dataRow[1] = txtInvoiceAmount.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtLoadingExpense.Name;
		dataRow[1] = txtLoadingExpense.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtFreightExpense.Name;
		dataRow[1] = txtFreightExpense.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtOtherExpense.Name;
		dataRow[1] = txtOtherExpense.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtAdjustmentAmount.Name;
		dataRow[1] = txtAdjustmentAmount.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtSalesTaxPercent.Name;
		dataRow[1] = txtSalesTaxPercent.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtSalesTax.Name;
		dataRow[1] = txtSalesTax.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtTotalAmount.Name;
		dataRow[1] = txtTotalAmount.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = cboPO.Name;
		dataRow[1] = cboPO.Text;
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			Console.WriteLine(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHold_Click(object sender, EventArgs e)
	{
		if (TabGRN.SelectedIndex == 1)
		{
			return;
		}
		if (cboSupplier.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select a supplier first.");
			return;
		}
		if (grdDtlRecords.RecordCount == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please load at least one product in the grid.");
			return;
		}
		if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false) && dtRFIDs != null && dtRFIDs.Rows.Count > 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAllowedHoldRFID"));
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnablePOBasedGRNValidation"));
			return;
		}
		DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
		checked
		{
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
				if (dataTable.Rows[num2].RowState != DataRowState.Deleted && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][35].ToString(), string.Empty, TextCompare: false) != 0 && ((Information.IsDate(dataTable.Rows[num2][35].ToString()) && DateAndTime.Year(Conversions.ToDate(dataTable.Rows[num2][35])) < DateAndTime.Year(DateAndTime.DateAdd(DateInterval.Year, -20.0, DateTime.Now))) ? true : false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter correct expiry date");
					grdDtlRecords.Row = num2;
					grdDtlRecords.Col = 35;
					return;
				}
				num2++;
			}
			int maxNoOFHoldingRecords = new GRNDAL().GetMaxNoOFHoldingRecords(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0)
			{
				CurrentFile = "GRN-" + Conversions.ToString(maxNoOFHoldingRecords);
			}
			try
			{
				FillModel();
				if (new GRNDAL().AddHold(mobjModel))
				{
					MessageBox.Show("Your GRN has been saved as " + CurrentFile + ". ", "GRN", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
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
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				Console.WriteLine(ex5.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnHIRetrieve_Click(object sender, EventArgs e)
	{
		try
		{
			frmSearchXMLFile frmSearchXMLFile2 = new frmSearchXMLFile();
			frmSearchXMLFile2.enumForms = global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn;
			frmSearchXMLFile2.FormText = Text;
			if (frmSearchXMLFile2.ShowDialog() == DialogResult.OK)
			{
				CurrentFile = Conversions.ToString(frmSearchXMLFile2.Tag);
				loadXMLfiles(Conversions.ToString(frmSearchXMLFile2.Tag), "");
				chkPOHistory.Checked = false;
				chkPOHistory.Enabled = false;
				timerForHolding.Enabled = false;
				frmSearchXMLFile2.Close();
				cboPO.Enabled = true;
			}
			else
			{
				frmSearchXMLFile2.Close();
			}
			CheckFileNumberForButtonDisable();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	public void loadXMLfiles(string MasterFile, string DetailFile)
	{
		try
		{
			TabGRN.SelectedTab = TabPgPurchaseOrder;
			GRNHoldName = MasterFile;
			DataTable allHold;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DetailFile, "", TextCompare: false) == 0)
			{
				allHold = new GRNDAL().GetAllHold(" where  tblSupplierInvoiceHold.GRNHoldingName = '" + MasterFile + "' and tblSupplierInvoiceHold.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				txtInvoiceNo.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][14].ToString()), 0, Convert.ToInt32(Conversion.Val(allHold.Rows[0][14].ToString()))));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][5].ToString()), "", allHold.Rows[0][5].ToString()));
				txtBatchNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase));
				txtBillNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][10].ToString()), "", allHold.Rows[0][10].ToString()));
				dtpDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][2].ToString()), "", allHold.Rows[0][2].ToString()));
				PrevInvDate = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][2].ToString()), "", allHold.Rows[0][2].ToString()));
				dtpBillDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][11].ToString()), "", allHold.Rows[0][11].ToString()));
				dtpDueDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][9].ToString()), "", allHold.Rows[0][9].ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(allHold.Rows[0][8].ToString()), global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: false) == 0)
				{
					rdoCash.Checked = true;
					strPreviousMode = "Cash";
				}
				else
				{
					rdoCredit.Checked = true;
					strPreviousMode = "Credit";
				}
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][17].ToString()), "", allHold.Rows[0][17].ToString()));
				txtInvoiceNo.Text = txtBatchNo.Text;
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][6].ToString()), "", allHold.Rows[0][6].ToString()))), 2));
				txtLoadingExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][20].ToString()), "", allHold.Rows[0][20].ToString()))), 2));
				txtFreightExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][21].ToString()), "", allHold.Rows[0][21].ToString()))), 2));
				txtOtherExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][22].ToString()), "", allHold.Rows[0][22].ToString()))), 2));
				txtAdjustmentAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][13].ToString()), "", allHold.Rows[0][13].ToString()))), 2));
				double num = Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text);
				txtSalesTaxPercent.Text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					RuntimeHelpers.GetObjectValue(Interaction.IIf(num == 0.0, 0, Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][16].ToString()), "", allHold.Rows[0][16].ToString()))), 2) * (100.0 / num))),
					2
				}, null, null, null));
				txtSalesTax.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][16].ToString()), "", allHold.Rows[0][16].ToString()))), 2));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				cboPO.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(allHold.Rows[0][18].ToString()), ModUtlVariables.gstrComboZeroIndexString, allHold.Rows[0][18].ToString()));
				cboPO.Enabled = false;
				usertype = Conversions.ToString(allHold.Rows[0][27]);
				allHold = new GRNDAL().RetrieveRecordHold(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, MasterFile);
				grdDtlRecords.DataSource = allHold;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
				return;
			}
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(FilePath + MasterFile);
			allHold = dataSet.Tables[0];
			cboSupplier.Text = allHold.Rows[0][1].ToString();
			txtBatchNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase));
			dtpDueDate.Text = allHold.Rows[2][1].ToString();
			dtpDate.Text = allHold.Rows[3][1].ToString();
			txtBillNo.Text = allHold.Rows[4][1].ToString();
			dtpBillDate.Text = allHold.Rows[5][1].ToString();
			rdoCash.Checked = Conversions.ToBoolean(allHold.Rows[6][1].ToString());
			rdoCredit.Checked = Conversions.ToBoolean(allHold.Rows[7][1].ToString());
			txtComments.Text = Conversions.ToString(allHold.Rows[8][1]);
			txtInvoiceNo.Text = txtBatchNo.Text;
			txtInvoiceAmount.Text = Conversions.ToString(allHold.Rows[10][1]);
			txtLoadingExpense.Text = Conversions.ToString(allHold.Rows[11][1]);
			txtFreightExpense.Text = Conversions.ToString(allHold.Rows[12][1]);
			txtOtherExpense.Text = allHold.Rows[13][1].ToString();
			txtAdjustmentAmount.Text = Conversions.ToString(allHold.Rows[14][1]);
			txtSalesTaxPercent.Text = Conversions.ToString(allHold.Rows[15][1]);
			txtSalesTax.Text = Conversions.ToString(allHold.Rows[16][1]);
			txtTotalAmount.Text = allHold.Rows[17][1].ToString();
			cboPO.Text = Conversions.ToString(allHold.Rows[18][1]);
			DataSet dataSet2 = new DataSet();
			if (!File.Exists(FilePath + DetailFile))
			{
				return;
			}
			dataSet2.ReadXml(FilePath + DetailFile);
			try
			{
				DataTable dataSource = dataSet2.Tables[0];
				grdDtlRecords.DataSource = dataSource;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ProjectData.ClearProjectError();
		}
	}

	public void DeleteFiles(string file1 = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(file1, "", TextCompare: false) != 0)
		{
			CurrentFile = file1;
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0) & !temp)
		{
			CurrentFile = GRNHoldName;
		}
		else if (temp & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0))
		{
			File.Delete(FilePath + TempFileMaster);
			File.Delete(FilePath + TempFileDetail);
		}
		else if (temp)
		{
			File.Delete(FilePath + TempFileMaster);
			File.Delete(FilePath + TempFileDetail);
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0 || new GRNDAL().DeletedHold(CurrentFile.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
		{
		}
		CurrentFile = "";
	}

	private void frmGRN_FormClosed(object sender, FormClosedEventArgs e)
	{
		timerForHolding.Stop();
		timerForHolding.Enabled = false;
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmGRN_Shown(object sender, EventArgs e)
	{
		try
		{
			checked
			{
				if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
				{
					ModUtlGlobalFunctions.ApplyRTL(this);
					ToolStrip1.Left = ToolStrip1.Parent.Size.Width - (ToolStrip1.Left + ToolStrip1.Width);
					btnHelpForKeys.Left = btnHelpForKeys.Parent.Size.Width - (btnHelpForKeys.Left + btnHelpForKeys.Width);
				}
			}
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			Console.WriteLine(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void timerForHolding_Disposed(object sender, EventArgs e)
	{
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Tick(object sender, EventArgs e)
	{
		if ((grdDtlRecords.RecordCount == 0) & (cboSupplier.SelectedIndex <= 0))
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

	private void CheckFileNumberForButtonDisable()
	{
		int countNoOFHoldingRecords = new GRNDAL().GetCountNoOFHoldingRecords(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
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

	private void grdDtlRecords_RowCountChanged(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0) & (time != 0))
			{
				if (timerForHolding.Enabled)
				{
					return;
				}
				timerForHolding.Enabled = true;
				timerForHolding.Interval = checked(1000 * time);
				timerForHolding.Start();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				btnRates.Enabled = true;
				btnClearQty.Enabled = true;
			}
			else
			{
				btnRates.Enabled = false;
				btnClearQty.Enabled = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			Console.WriteLine(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmGRN_MouseCaptureChanged(object sender, EventArgs e)
	{
	}

	public string CheckZeros(string strZeroType)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			string result = default(string);
			try
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				bool flag = false;
				bool flag2 = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strZeroType, "Qty", TextCompare: false) == 0)
				{
					frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", dataTable.Rows.Count, "Checking Zero Quantity...");
					Application.DoEvents();
					Thread.Sleep(50);
					int num = 0;
					foreach (DataRow row3 in dataTable.Rows)
					{
						if (row3.RowState != DataRowState.Deleted)
						{
							frmProgressBar_Dynamic2.PB.Value++;
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Pack Qty"])) <= 0.0)
							{
								grdDtlRecords.Row = num;
								result = "ZeroQty";
								return result;
							}
							num++;
						}
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strZeroType, "Qty+Rate", TextCompare: false) == 0)
				{
					frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", dataTable.Rows.Count, "Checking Zero Quantity and Rate...");
					int num2 = 0;
					int row = 0;
					int row2 = 0;
					foreach (DataRow row4 in dataTable.Rows)
					{
						if (row4.RowState != DataRowState.Deleted)
						{
							frmProgressBar_Dynamic2.PB.Value++;
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(row4["Pack Qty"])) <= 0.0)
							{
								flag = true;
								row = num2;
							}
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(row4["Rate"])) <= 0.0)
							{
								flag2 = true;
								row2 = num2;
							}
							if (flag & flag2)
							{
								grdDtlRecords.Row = num2;
								result = "ZeroQty+ZeroRate";
								return result;
							}
							num2++;
						}
					}
					if (flag & !flag2)
					{
						grdDtlRecords.Row = row;
						result = "ZeroQty";
						return result;
					}
					if (!flag & flag2)
					{
						grdDtlRecords.Row = row2;
						result = "ZeroRate";
						return result;
					}
				}
				result = "";
				return result;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Thread.Sleep(50);
				frmProgressBar_Dynamic2.Dispose();
			}
			return result;
		}
	}

	private void btnApplyDiscountFinal_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdjustmentAmountFinal.Text, "", TextCompare: false) == 0)
				{
					return;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[15], AggregateFunction.Sum), 0, TextCompare: false))
				{
					dialogResult = MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgApplyDiscountConfirm"), "Apply Discount", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				double num = Conversions.ToDouble(txtAdjustmentAmountFinal.Text);
				txtAdjustmentAmountFinal.Text = "";
				CalcInvAmt1();
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable.Rows[num3].RowState != DataRowState.Deleted && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[num3]["Total Amt"], 0, TextCompare: false))
					{
						double num6 = 0.0;
						num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num3]["Total Amt"], txtTotalAmount.Text));
						num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num6 * num, dataTable.Rows[num3]["Pack Qty"]));
						dataTable.Rows[num3]["Disc Amt"] = num6;
						dataTable.Rows[num3]["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, dataTable.Rows[num3]["Pack Qty"]);
						dataTable.Rows[num3]["Disc%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, dataTable.Rows[num3]["Pack Qty"]), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["Pack Qty"], dataTable.Rows[num3]["Rate"])), 100);
						double num7 = 0.0;
						double num8 = 0.0;
						double num9 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], dataTable.Rows[num3]["Disc Amt"]));
						num7 = Conversions.ToDouble(dataTable.Rows[num3]["ST Amt"]);
						num8 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Rate"], num6), num7));
						dataTable.Rows[num3]["N Rate"] = num8;
						double num10 = 0.0;
						double num11 = 0.0;
						double num12 = 0.0;
						double num13 = 0.0;
						dataTable.Rows[num3]["Net Cost PU"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num8, dataTable.Rows[num3]["Other Cost"]);
						num11 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Scheme"], dataTable.Rows[num3]["Sampling"]));
						dataTable.Rows[num3]["FOC"] = num11;
						num12 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num11, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["Qty/Unit"], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Qty/Unit"]))), dataTable.Rows[num3]["Pack Qty"]));
						dataTable.Rows[num3]["Total Qty"] = num12;
						num13 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num12, dataTable.Rows[num3]["Qty/Unit"]));
						dataTable.Rows[num3]["Unit Qty"] = num13;
						dataTable.Rows[num3]["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["Disc Amt"], dataTable.Rows[num3]["Pack Qty"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Pack Qty"]);
						}
						else
						{
							dataTable.Rows[num3]["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num3]["ST Amt"], dataTable.Rows[num3]["Total Qty"]);
						}
						num10 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num3]["Total ST Amt"], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num9, dataTable.Rows[num3]["Pack Qty"])));
						if (num13 == 0.0)
						{
							dataTable.Rows[num3]["Cost Price"] = 0;
						}
						else
						{
							dataTable.Rows[num3]["Cost Price"] = num10 / num13;
						}
						dataTable.Rows[num3]["Total Amt"] = Math.Round(num10, global::Utility.Utility.gintAmountRound);
					}
					num3++;
				}
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks>added against 6326</remarks>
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks>added against 6326</remarks>
	private void PrintDocumentCustomTemp_PrintPage(object sender, PrintPageEventArgs e)
	{
		try
		{
			BP.PrintGenericBarcode(strProductItemIds, lstQty, mNDBCtemplate, dtTemplates, e, dtProducts, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), dtpDate.Value.ToString());
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public double getPageSize()
	{
		return mNDBCtemplate.SheetLeftMargin * 2.0 + mNDBCtemplate.Columns * mNDBCtemplate.LabelWidth + (mNDBCtemplate.Columns - 1.0) * mNDBCtemplate.HorizontalGap;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks>added against 6326</remarks>
	public int getSumQtyWithRows()
	{
		int num = 0;
		int num2 = rowPrinting;
		int num3 = 0;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num = (int)Math.Round((double)num + Conversion.Val(dtCopy.Rows[num3]["Pack Qty"].ToString()));
				num3++;
			}
			return num;
		}
	}

	private void btnAddSerializedInventory_Click(object sender, EventArgs e)
	{
		try
		{
			if ((grdDtlRecords.Row < 0) | (grdDtlRecords.RecordCount == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Select any product to proceed");
				return;
			}
			frmSerializedInventory frmSerializedInventory2 = new frmSerializedInventory(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), Conversions.ToInteger(grdDtlRecords.GetRow().Cells[1].Value), Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(grdDtlRecords.GetRow().Cells[4].Value, " - "), grdDtlRecords.GetRow().Cells[3].Value)));
			frmSerializedInventory2.GRNQty = Conversions.ToInteger(grdDtlRecords.GetRow().Cells[33].Value);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSerializedInventory2, frmSerializedInventory2.Name);
			DialogResult dialogResult = frmSerializedInventory2.ShowDialog();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  This method will be used to set maximum sale date equal to subscription expiry date
	///  </summary>
	/// <remarks>CR 6495</remarks>
	private void ValidateSubscriptionExpiry()
	{
		checked
		{
			try
			{
				string[] array = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("License_Model"), "f").Split('|');
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0].ToString(), "Subscription", TextCompare: false) != 0)
				{
					return;
				}
				string[] array2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: false) != 0)
				{
					DateTime dateTime = default(DateTime);
					string[] array3 = array2[0].Split('-');
					int month;
					int day;
					int year;
					if (array3.Length != 3)
					{
						array3 = array2[0].Split('/');
						month = (int)Math.Round(Conversion.Val(array3[0]));
						day = (int)Math.Round(Conversion.Val(array3[1]));
						year = (int)Math.Round(Conversion.Val(array3[2]));
					}
					else
					{
						year = (int)Math.Round(Conversion.Val(array3[0]));
						month = (int)Math.Round(Conversion.Val(array3[1]));
						day = (int)Math.Round(Conversion.Val(array3[2]));
					}
					dateTime = new DateTime(year, month, day);
					dtpDate.MaxDate = Conversions.ToDate(dateTime.ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				throw ex3;
			}
		}
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdDtlRecords.RootTable.Columns[12].Visible = false;
			grdDtlRecords.RootTable.Columns[13].Visible = false;
		}
		else
		{
			grdDtlRecords.RootTable.Columns[12].Visible = chkMargin.Checked;
			grdDtlRecords.RootTable.Columns[13].Visible = chkMargin.Checked;
		}
	}

	private void txtAdjustmentAmount_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				frmAdjustmentPercentageGRN frmAdjustmentPercentageGRN2 = new frmAdjustmentPercentageGRN();
				frmAdjustmentPercentageGRN2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAdjustmentPercentageGRN2, frmAdjustmentPercentageGRN2.Name);
				frmAdjustmentPercentageGRN2.dblNetGrossTotal = Conversion.Val(txtInvoiceAmount.Text);
				frmAdjustmentPercentageGRN2.ShowDialog();
				double num = Math.Abs(frmAdjustmentPercentageGRN2.AdjustmentAmount);
				txtAdjustmentAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(num), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero));
				frmAdjustmentPercentageGRN2 = null;
				txtAdjustmentAmount.Focus();
				txtAdjustmentAmount.SelectAll();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecordsForPO(int PONo = 0, int SKU = 0, string Condition = "")
	{
		int num = 6;
		int num2 = 0;
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0 && uiCtrlProductCode.txtProductCode.Text.Length > 0) ? true : false) && !new GRNDAL().IsPrdExistInPo(uiCtrlProductCode.ProductItemID, Conversions.ToInteger(LoadedPoNum), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductGRN"));
				return;
			}
			DataRowView dataRowView = default(DataRowView);
			if (((DataView)cboPO.DataSource).Count > 0)
			{
				dataRowView = (DataRowView)cboPO.SelectedItem;
			}
			if (dataRowView != null)
			{
				usertype = Conversions.ToString(dataRowView["User Type"]);
				num2 = Conversions.ToInteger(dataRowView["po_id"]);
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Validity").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						string strSql = " select po_date from tblpurchaseorders where po_id=" + Conversions.ToString(num2) + " and shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and UserType='" + usertype + "'";
						DALReports dALReports = new DALReports();
						DataRow dataRow = dALReports.ReturnDataRow(strSql);
						int num3 = 0;
						DateTime dateTime = default(DateTime);
						if (dataRow != null)
						{
							dateTime = Conversions.ToDate(dataRow[0]);
						}
						DateTime dateTime2 = dateTime;
						strSql = "SELECT config_value from tblShopConfiguration where config_name='Shop_PO_Validity_Days' and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
						dataRow = dALReports.ReturnDataRow(strSql);
						if (dataRow != null)
						{
							num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
						}
						if (DateTime.Compare(dateTime2.AddDays(num3).Date, CBOCollectionDAL.GetServerDateTime().Date) < 0)
						{
							if (mobjControlList["AllowExpiredPOs"] == null)
							{
								strSql = "update tblpurchaseorders set status='2' where po_id=" + Conversions.ToString(num2) + " and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
								ModUtlGlobalFunctions.ShowInformationMessage("PO validity days has been exceeded.\nPO Date                    :  " + Conversions.ToString(dateTime) + "\nShop Validity Days  :  " + Conversions.ToString(num3));
								grdDtlRecords.DataSource = null;
								FillPO();
								cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
								ActivityLog activityLog = new ActivityLog();
								activityLog.SQLType = "UPDATE";
								activityLog.TableName = "tblpurchaseorders";
								activityLog.SQL = strSql;
								activityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								sqlTransaction.Commit();
								return;
							}
							DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("PO validity days has been exceeded.\nDo you want to continue?", MessageBoxDefaultButton.Button1);
							if (dialogResult != DialogResult.Yes)
							{
								strSql = "update tblpurchaseorders set status='2' where po_id=" + Conversions.ToString(num2) + " and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
								grdDtlRecords.DataSource = null;
								FillPO();
								cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
								ActivityLog activityLog2 = new ActivityLog();
								activityLog2.SQLType = "UPDATE";
								activityLog2.TableName = "tblpurchaseorders";
								activityLog2.SQL = strSql;
								activityLog2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								UtilityDAL.BuildSQLLog(activityLog2, sqlTransaction);
								sqlTransaction.Commit();
								return;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					sqlTransaction.Rollback();
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
				}
			}
			int num4 = ((num2 == 0) ? 1 : new GRNDAL().GetNoOfSKUs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), num2, usertype));
			if (num4 <= 0)
			{
				if (num2 != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("PO is either closed or does not exist.");
				}
				cboPO.Text = "";
				grdDtlRecords.DataSource = null;
				return;
			}
			DataTable dataTable = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) != 0 || mobjControlList["productEntryOnPO"] == null) && 0 == 0) ? new GRNDAL().GetDetail(uiCtrlProductCode.ProductItemID, dtpDate.Value, num4, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2, "", usertype) : new GRNDAL().GetDetail(uiCtrlProductCode.ProductItemID, dtpDate.Value, num4, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, (num2 == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoId, string.Empty, TextCompare: false) != 0) ? Conversions.ToInteger(LoadedPoId) : num2, "", usertype, poBasedGrn: true, ((chkMaintainGridData.Checked | (Mode == 1) | (num4 == 1)) && uiCtrlProductCode.ProductItemID != 0) ? true : false));
			DataTable dataTable2 = dataTable.Clone();
			DataTable dataTable3 = (DataTable)grdDtlRecords.DataSource;
			dataTable3.AcceptChanges();
			if (dataTable3 != null)
			{
				int num5 = 0;
				foreach (DataRow row in dataTable3.Rows)
				{
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID = ", row["Product_item_id"]), "")));
					if (array.Length != 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow3 in array2)
						{
							if (dataRow3 != null)
							{
								row["Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Order Qty"]);
								row["Received Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Received Qty"]);
								row["Balance Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["Balance Qty"]);
								dataTable2.ImportRow(row);
							}
							else
							{
								dataTable2.ImportRow(row);
							}
						}
					}
					else
					{
						row["Order Qty"] = 0;
						row["Balance Qty"] = 0;
						dataTable2.ImportRow(row);
					}
					num5 = checked(num5 + 1);
				}
				grdAllRecords.DataSource = null;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && dataTable2.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row2 in dataTable2.Rows)
				{
					row2["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
					Application.DoEvents();
				}
			}
			if ((dataTable2.Rows.Count > 0) & !blnFromPO)
			{
				dataTable2.Rows[0][26] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
				dataTable2.Rows[0][33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1), dataTable2.Rows[0][9]);
				dataTable2.Rows[0][27] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[0][20], dataTable2.Rows[0][26]);
			}
			DataTable dataTable4 = new DataTable();
			grdDtlRecords.DataSource = dataTable2;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecords.RecordCount > 1)
			{
				grdDtlRecords.MoveLast();
			}
			grdDtlRecords.Focus();
			grdDtlRecords.Col = 26;
			if (blnShowDuplicateMsg)
			{
				return;
			}
			if (uiCtrlProductCode.SessionQty <= 0.0)
			{
				grdDtlRecords.Delete();
				return;
			}
			grdDtlRecords.GetRow().BeginEdit();
			grdDtlRecords.GetRow().Cells[26].Value = uiCtrlProductCode.SessionQty;
			grdDtlRecords.GetRow().Cells[20].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetRow().Cells[11].Value, grdDtlRecords.GetRow().Cells[15].Value), grdDtlRecords.GetRow().Cells[18].Value);
			grdDtlRecords.GetRow().Cells[27].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetRow().Cells[20].Value, grdDtlRecords.GetRow().Cells[26].Value);
			grdDtlRecords.GetRow().Cells[22].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetRow().Cells[20].Value, Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", grdDtlRecords.GetRow().Cells[21].Value)));
			grdDtlRecords.GetRow().Cells[30].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDtlRecords.GetRow().Cells[29].Value, grdDtlRecords.GetRow().Cells[28].Value);
			grdDtlRecords.GetRow().Cells[31].Value = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetRow().Cells[30].Value, grdDtlRecords.GetRow().Cells[9].Value), grdDtlRecords.GetRow().Cells[26].Value);
			grdDtlRecords.GetRow().Cells[33].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetRow().Cells[31].Value, grdDtlRecords.GetRow().Cells[9].Value);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDtlRecords.GetRow().Cells[31].Value, 0, TextCompare: false))
			{
				grdDtlRecords.GetRow().Cells[32].Value = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetRow().Cells[27].Value, grdDtlRecords.GetRow().Cells[31].Value);
			}
			else
			{
				grdDtlRecords.GetRow().Cells[32].Value = 0;
			}
			grdDtlRecords.GetRow().EndEdit();
			grdDtlRecords.Refresh();
			CalcInvAmt();
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private object AddBatchdetail()
	{
		try
		{
			if (MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Rows.Count > 0)
			{
				if (dtBatchDetail.Rows.Count > 0)
				{
					DataRow[] array = dtBatchDetail.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", grdDtlRecords.CurrentRow.Cells[1].Value), "")));
					if (array.Length > 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							dataRow.Delete();
						}
					}
				}
				else if (dtBatchDetail.Columns.Count == 0)
				{
					DataColumn column = new DataColumn("BatchNo", typeof(string));
					dtBatchDetail.Columns.Add(column);
					DataColumn column2 = new DataColumn("ExpiryDate", typeof(DateTime));
					dtBatchDetail.Columns.Add(column2);
					DataColumn column3 = new DataColumn("Quantity", typeof(double));
					dtBatchDetail.Columns.Add(column3);
					DataColumn column4 = new DataColumn("ProductItemID", typeof(int));
					dtBatchDetail.Columns.Add(column4);
				}
				DataRow[] array3 = MyProject.Forms.frmAddBatchDetail.dtBatchDetails.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", grdDtlRecords.CurrentRow.Cells[1].Value), "")));
				DataRow[] array4 = array3;
				foreach (DataRow dataRow2 in array4)
				{
					DataRow dataRow3 = dtBatchDetail.NewRow();
					dataRow3["BatchNo"] = RuntimeHelpers.GetObjectValue(dataRow2["Batch No"]);
					dataRow3["ExpiryDate"] = RuntimeHelpers.GetObjectValue(dataRow2["Expiry Date"]);
					dataRow3["Quantity"] = RuntimeHelpers.GetObjectValue(dataRow2["Total Unit Qty"]);
					dataRow3["ProductItemID"] = RuntimeHelpers.GetObjectValue(dataRow2["ProductItemID"]);
					dtBatchDetail.Rows.Add(dataRow3);
				}
				dtBatchDetail.AcceptChanges();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
		object result = default(object);
		return result;
	}

	private void TabPgPurchaseOrder_Click(object sender, EventArgs e)
	{
	}

	public void FunAddReportPramatersWithAttr()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseWithAttr.rpt");
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			if (File.Exists(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ".JPG"))
			{
				hashtable.Add("LogoPath", ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ".jpg");
			}
			else
			{
				hashtable.Add("logoPath", ModUtlVariables.gstrReportPath + "/../Logo.png");
			}
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GRNBatchWiseReportToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			FillModel();
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseBatchWise.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadFromRFID_Click(object sender, EventArgs e)
	{
		try
		{
			frmRFIDControl frmRFIDControl2 = new frmRFIDControl();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmRFIDControl2, frmRFIDControl2.Name);
			frmRFIDControl2.FilterTags = " And isnull(ShopId,0) = 0 ";
			if (frmRFIDControl2.ShowDialog() == DialogResult.OK)
			{
				dtRFIDs.PrimaryKey = new DataColumn[1] { dtRFIDs.Columns["RFID"] };
				if (dtRFIDs == null)
				{
					dtRFIDs = (DataTable)frmRFIDControl2.Tag;
				}
				else
				{
					dtRFIDs.Merge((DataTable)frmRFIDControl2.Tag, preserveChanges: true);
				}
			}
			if (dtRFIDs.Rows.Count <= 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = GetRFIDWithQty(dtRFIDs);
			DataTable resultRow = new GRNDAL().GetResultRow(dataTable, dtpDate.Value);
			DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
			dataTable2.AcceptChanges();
			foreach (DataRow row in dataTable2.Rows)
			{
				DataRow[] array = resultRow.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product_Item_Id]=", row[1])));
				if (array.Length == 0)
				{
					resultRow.Rows.Add(row.ItemArray);
				}
			}
			resultRow.AcceptChanges();
			grdDtlRecords.DataSource = resultRow;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			UiCtrlGridBar1.txtGridTitle.Text = "";
			Cursor = Cursors.Arrow;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable ListToDataTable<T>(IList<T> data)
	{
		try
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
			DataTable dataTable = new DataTable();
			foreach (PropertyDescriptor item in properties)
			{
				DataColumnCollection columns = dataTable.Columns;
				string name = item.Name;
				Type underlyingType = Nullable.GetUnderlyingType(item.PropertyType);
				columns.Add(name, ((object)underlyingType != null) ? underlyingType : item.PropertyType);
			}
			foreach (T datum in data)
			{
				DataRow dataRow = dataTable.NewRow();
				foreach (PropertyDescriptor item2 in properties)
				{
					string name2 = item2.Name;
					object value = item2.GetValue(datum);
					dataRow[name2] = RuntimeHelpers.GetObjectValue((value != null) ? value : DBNull.Value);
				}
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private DataTable GetRFIDWithQty(DataTable dtRFIDs)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dataTable.Columns.Contains("Product_Item_ID"))
			{
				dataColumn.ColumnName = "Product_Item_ID";
				dataTable.Columns.Add(dataColumn);
			}
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			if (!dataTable.Columns.Contains("Quantity"))
			{
				dataColumn2.ColumnName = "Quantity";
				dataTable.Columns.Add(dataColumn2);
			}
			DataTable dataTable2 = dtRFIDs.DefaultView.ToTable(true, "ProductItemID");
			foreach (DataRow row in dataTable2.Rows)
			{
				DataRow dataRow2 = dataTable.NewRow();
				int num = Conversions.ToInteger(dtRFIDs.Compute("count(RFID)", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID = ", row["ProductItemID"]), " and status<>'Delete'"))));
				if (num > 0)
				{
					dataRow2["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(row["ProductItemID"]);
					dataRow2["Quantity"] = num;
					dataTable.Rows.Add(dataRow2);
				}
			}
			return dataTable;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private bool IsByPassRFIDRestriction()
	{
		try
		{
			string strSql = "Select isnull(ByPassRFIDRestriction,0) ByPassRFIDRestriction from tblsecurityuser where User_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				byPassRFIDRight = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["ByPassRFIDRestriction"]));
			}
			return true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void btnCurrentRetail_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Apply current retail price");
				string strSql = "Select product_item_id, product_price from tbldefproductprice where end_date is null ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Constraints.Count < 1)
				{
					UniqueConstraint constraint = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_Id"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
				}
				DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
				if (dataTable2 == null)
				{
					return;
				}
				int num = dataTable2.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2]["Product_Item_Id"]));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow["product_price"], dataTable2.Rows[num2]["R Price"], TextCompare: false))
					{
						dataTable2.Rows[num2]["R Price"] = RuntimeHelpers.GetObjectValue(dataRow["product_price"]);
						dataTable2.Rows[num2][15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][14], 100), dataTable2.Rows[num2][11]);
						dataTable2.Rows[num2][10] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][8], dataTable2.Rows[num2][9]);
						double num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][11], dataTable2.Rows[num2][15]));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][43])), false, RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][43])), true, TextCompare: false))
						{
							dataTable2.Rows[num2][18] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][10], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][10], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][17], 100))));
						}
						else
						{
							dataTable2.Rows[num2][18] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num5, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][17], 100));
						}
						dataTable2.Rows[num2][16] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][15], dataTable2.Rows[num2][26]);
						dataTable2.Rows[num2][20] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][11], dataTable2.Rows[num2][15]), dataTable2.Rows[num2][18]);
						dataTable2.Rows[num2][22] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][20], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable2.Rows[num2][21])));
						dataTable2.Rows[num2][30] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable2.Rows[num2][29], dataTable2.Rows[num2][28]);
						dataTable2.Rows[num2][31] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][30], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[num2][9], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][9]))), dataTable2.Rows[num2][26]);
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								dataTable2.Rows[num2][19] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][18], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][31], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][30], dataTable2.Rows[num2][9])));
							}
							else
							{
								dataTable2.Rows[num2][19] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][18], dataTable2.Rows[num2][31]);
							}
						}
						catch (Exception ex2)
						{
							ProjectData.SetProjectError(ex2);
							Exception ex3 = ex2;
							dataTable2.Rows[num2][19] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][18], dataTable2.Rows[num2][31]);
							ProjectData.ClearProjectError();
						}
						double num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][11], dataTable2.Rows[num2][15]));
						dataTable2.Rows[num2][27] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable2.Rows[num2][19], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num6, dataTable2.Rows[num2][26]));
						dataTable2.Rows[num2][33] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][31], dataTable2.Rows[num2][9]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[num2][33], 0, TextCompare: false))
						{
							dataTable2.Rows[num2][32] = 0;
						}
						else
						{
							dataTable2.Rows[num2][32] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][27], dataTable2.Rows[num2][33]);
						}
						dataTable2.Rows[num2][12] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable2.Rows[num2][10], dataTable2.Rows[num2][20]);
						dataTable2.Rows[num2][13] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[num2][12], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[num2][10], 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][10]))), 100);
					}
					num2++;
				}
				dataTable2.AcceptChanges();
				CalcInvAmt();
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.ShowInformationMessage("Applying current retail price exception " + ex5.Message.ToString());
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void LocationMapping_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmLocationMapping, MyProject.Forms.frmLocationMapping.Name);
		MyProject.Forms.frmLocationMapping.ControlBox = true;
		MyProject.Forms.frmLocationMapping.FormBorderStyle = FormBorderStyle.Sizable;
		MyProject.Forms.frmLocationMapping.MaximizeBox = true;
		MyProject.Forms.frmLocationMapping.WindowState = FormWindowState.Maximized;
		DataTable table = (DataTable)grdDtlRecords.DataSource;
		object instance = new DataView(table);
		DataTable dataTable = (DataTable)NewLateBinding.LateGet(instance, null, "ToTable", new object[2] { false, "Product_Item_ID" }, null, null, null);
		string text = "";
		checked
		{
			if (dataTable != null)
			{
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
					if (num2 == dataTable.Rows.Count - 1)
					{
						text += dataTable.Rows[num2]["Product_Item_ID"].ToString();
					}
					else
					{
						text += dataTable.Rows[num2]["Product_Item_ID"].ToString();
						text += ",";
					}
					num2++;
				}
				text = "tblproductitem.product_item_id in (" + text + ")";
			}
			DataTable getDataTable = new LocationMappingDal().CriteriaBasedData(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), text);
			MyProject.Forms.frmLocationMapping.GetDataTable = getDataTable;
			MyProject.Forms.frmLocationMapping.GRNFlag = 1;
			MyProject.Forms.frmLocationMapping.GRNNumber = txtInvoiceNo.Text;
			MyProject.Forms.frmLocationMapping.Shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			MyProject.Forms.frmLocationMapping.GRNDate = dtpDate.Value.Date.ToString("MMM/dd/yyyy");
			MyProject.Forms.frmLocationMapping.Show();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnPr_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmPurchaseReturn);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRNMatarix_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGRNMatrix);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnPO_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmPurchaseOrder);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnBarcode_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmProductBarcodes);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRNPosting_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGRNPosting);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void CalcInvAmt1()
	{
		try
		{
			if (grdDtlRecords.RowCount > 0)
			{
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound));
			}
			else
			{
				txtInvoiceAmount.Text = "";
			}
			txtTotalAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text) + Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound));
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdoAdTaxPerc_CheckedChanged(object sender, EventArgs e)
	{
		txtSalesTax.Text = "";
		txtSalesTaxPercent.Text = "";
		CalcInvAmt1();
		if (rdoAdTaxPerc.Checked)
		{
			txtSalesTax.Enabled = false;
			txtSalesTaxPercent.Enabled = true;
		}
		else
		{
			txtSalesTaxPercent.Enabled = false;
			txtSalesTax.Enabled = true;
		}
	}

	private void txtSalesTaxPercent_Leave(object sender, EventArgs e)
	{
		try
		{
			CalcInvAmt();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtSalesTax_Leave(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount > 0)
			{
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[27], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound));
			}
			else
			{
				txtInvoiceAmount.Text = "";
			}
			double num = Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text);
			txtSalesTaxPercent.Text = Conversions.ToString(Math.Round(100.0 * (Conversion.Val(txtSalesTax.Text) / num), global::Utility.Utility.gintAmountRound));
			num += Conversion.Val(txtSalesTax.Text);
			txtTotalAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text) + Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound));
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BrowseAttachment_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialogAttachment.ShowDialog();
			ModUtlGlobalFunctions.ShowProgressBar("Uploading File ...", this);
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "InvoicePrescriptionPath");
			string path = Application.StartupPath + "/GRNAttachments";
			ModUtlGlobalFunctions.EndProgressBar(this);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}
}
