using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class frmGRNMatrix : Form, IGeneral, IReportsInterface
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
		Rate,
		Margin,
		Margin_Perc,
		DiscPercent,
		Disc_Amt,
		Total_Disc_Amt,
		STPercent,
		ST_Amt,
		Total_ST_Amt,
		N_Rate,
		OtherCost,
		NetCostPU,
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
		IsRFID,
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
		NetAmount,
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
		IssAssmbley,
		IsProduction,
		Supplier_Name,
		ShowVoucher
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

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

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtOtherExpense")]
	private TextBox _txtOtherExpense;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("chkLastClosing")]
	private CheckBox _chkLastClosing;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("btnReport")]
	private Button _btnReport;

	[AccessedThroughProperty("chkPrintPrice")]
	private CheckBox _chkPrintPrice;

	[AccessedThroughProperty("chkPrintPreview")]
	private CheckBox _chkPrintPreview;

	[AccessedThroughProperty("rdoCredit")]
	private RadioButton _rdoCredit;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("btnReportNew")]
	private Button _btnReportNew;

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

	[AccessedThroughProperty("rdoCash")]
	private RadioButton _rdoCash;

	[AccessedThroughProperty("dtpDueDate")]
	private DateTimePicker _dtpDueDate;

	[AccessedThroughProperty("dtpBillDate")]
	private DateTimePicker _dtpBillDate;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TabGRN")]
	private TabControl _TabGRN;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("cboLineItem")]
	private ComboBox _cboLineItem;

	[AccessedThroughProperty("cboPO")]
	private MultiColumnCombo _cboPO;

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

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("rdbBoth")]
	private RadioButton _rdbBoth;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

	[AccessedThroughProperty("ddlbarcodes")]
	private ComboBox _ddlbarcodes;

	[AccessedThroughProperty("chkSequance")]
	private CheckBox _chkSequance;

	[AccessedThroughProperty("grpHolding")]
	private GroupBox _grpHolding;

	[AccessedThroughProperty("btnHIRetrieve")]
	private Button _btnHIRetrieve;

	[AccessedThroughProperty("btnHold")]
	private Button _btnHold;

	[AccessedThroughProperty("timerForHolding")]
	private Timer _timerForHolding;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("txtBatchNofrom")]
	private TextBox _txtBatchNofrom;

	[AccessedThroughProperty("txtBatchNoTo")]
	private TextBox _txtBatchNoTo;

	[AccessedThroughProperty("rdoCustomTemp")]
	private RadioButton _rdoCustomTemp;

	[AccessedThroughProperty("rdoStandard")]
	private RadioButton _rdoStandard;

	[AccessedThroughProperty("PrintDocumentCustomTemp")]
	private PrintDocument _PrintDocumentCustomTemp;

	[AccessedThroughProperty("PrintPreviewDialogCustomTemp")]
	private PrintPreviewDialog _PrintPreviewDialogCustomTemp;

	[AccessedThroughProperty("btnCheckSizes")]
	private Button _btnCheckSizes;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnPOMatrix")]
	private ToolStripMenuItem _btnPOMatrix;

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

	private NameValueCollection mobjControlList;

	private SupplierInvoice mobjModel;

	private int intPkId;

	private int Mode;

	private string strDeletedIds;

	private bool blnWeightedPrice;

	private bool blnEditablePrice;

	private bool blnIsEnblePurchaseAtReplicatedShop;

	private bool EditableRateGRNM;

	private DataTable dtPO;

	private DateTime PrevInvDate;

	private bool blnFromPO;

	private bool IsReplicated;

	private global::Utility.Utility.EnumDataMode LastMode;

	private string usertype;

	private string CurrentFile;

	private string FilePath;

	private int time;

	private bool temp;

	private string TempFileMaster;

	private string TempFileDetail;

	private bool var;

	private bool Basic;

	private string MyVersion;

	private string strPreviousMode;

	private SMSConfigurationDAL objdall;

	private DataTable dtCopy;

	private DataTable dtTemplates;

	private BarcodeTemplateDesigner mNDBCtemplate;

	private int count;

	private int rowPrinting;

	private string strProductItemIds;

	private List<int> lstQty;

	private BarcodePrinting BP;

	private DataTable dtProducts;

	private DataTable dtProductsNew;

	private string LoadedPoNum;

	private string LoadedPOValue;

	private string LoadedPoId;

	private int intSupplierCreditDays;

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
			EventHandler value2 = txtLoadingExpense_TextChanged;
			EventHandler value3 = txtLoadingExpense_TextChanged;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.LostFocus -= value2;
				_txtSalesTax.LostFocus -= value3;
			}
			_txtSalesTax = value;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.LostFocus += value2;
				_txtSalesTax.LostFocus += value3;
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
			EventHandler value2 = txtLoadingExpense_TextChanged;
			EventHandler value3 = txtLoadingExpense_TextChanged;
			if (_txtSalesTaxPercent != null)
			{
				_txtSalesTaxPercent.LostFocus -= value2;
				_txtSalesTaxPercent.LostFocus -= value3;
			}
			_txtSalesTaxPercent = value;
			if (_txtSalesTaxPercent != null)
			{
				_txtSalesTaxPercent.LostFocus += value2;
				_txtSalesTaxPercent.LostFocus += value3;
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
			EventHandler value2 = txtLoadingExpense_TextChanged;
			if (_txtAdjustmentAmount != null)
			{
				_txtAdjustmentAmount.LostFocus -= value2;
			}
			_txtAdjustmentAmount = value;
			if (_txtAdjustmentAmount != null)
			{
				_txtAdjustmentAmount.LostFocus += value2;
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
			EventHandler value2 = txtOtherExpense_TextChanged;
			EventHandler value3 = txtLoadingExpense_TextChanged;
			if (_txtOtherExpense != null)
			{
				_txtOtherExpense.TextChanged -= value2;
				_txtOtherExpense.LostFocus -= value3;
			}
			_txtOtherExpense = value;
			if (_txtOtherExpense != null)
			{
				_txtOtherExpense.TextChanged += value2;
				_txtOtherExpense.LostFocus += value3;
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
			EventHandler value4 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
				_grdAllRecords.DoubleClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.ColumnButtonClick += value3;
				_grdAllRecords.DoubleClick += value4;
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

	internal virtual Button btnReport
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
			EventHandler value2 = btnReport_Click;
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

	internal virtual Button btnReportNew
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
			EventHandler value2 = btnReportNew_Click;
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
			EventHandler value2 = GroupBox2_Enter;
			if (_GroupBox2 != null)
			{
				_GroupBox2.Enter -= value2;
			}
			_GroupBox2 = value;
			if (_GroupBox2 != null)
			{
				_GroupBox2.Enter += value2;
			}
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
			EventHandler value3 = grdDtlRecords_RowCountChanged;
			UpdatingCellEventHandler value4 = grdDtlRecords_UpdatingCell;
			CancelEventHandler value5 = grdDtlRecords_DeletingRecords;
			ColumnActionEventHandler value6 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value7 = grdDtlRecords_CellUpdated;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick -= value2;
				_grdDtlRecords.RowCountChanged -= value3;
				_grdDtlRecords.UpdatingCell -= value4;
				_grdDtlRecords.DeletingRecords -= value5;
				_grdDtlRecords.ColumnButtonClick -= value6;
				_grdDtlRecords.CellUpdated -= value7;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick += value2;
				_grdDtlRecords.RowCountChanged += value3;
				_grdDtlRecords.UpdatingCell += value4;
				_grdDtlRecords.DeletingRecords += value5;
				_grdDtlRecords.ColumnButtonClick += value6;
				_grdDtlRecords.CellUpdated += value7;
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
			EventHandler value2 = Label8_Click;
			if (_Label8 != null)
			{
				_Label8.Click -= value2;
			}
			_Label8 = value;
			if (_Label8 != null)
			{
				_Label8.Click += value2;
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

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual ComboBox cboLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboLineItem_SelectedIndexChanged;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged -= value2;
			}
			_cboLineItem = value;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged += value2;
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
			EventHandler value2 = ddlbarcodes_SelectedIndexChanged;
			if (_ddlbarcodes != null)
			{
				_ddlbarcodes.SelectedIndexChanged -= value2;
			}
			_ddlbarcodes = value;
			if (_ddlbarcodes != null)
			{
				_ddlbarcodes.SelectedIndexChanged += value2;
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

	internal virtual TextBox txtBatchNofrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNofrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNofrom_KeyPress;
			if (_txtBatchNofrom != null)
			{
				_txtBatchNofrom.KeyPress -= value2;
			}
			_txtBatchNofrom = value;
			if (_txtBatchNofrom != null)
			{
				_txtBatchNofrom.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtBatchNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNoTo_KeyPress;
			if (_txtBatchNoTo != null)
			{
				_txtBatchNoTo.KeyPress -= value2;
			}
			_txtBatchNoTo = value;
			if (_txtBatchNoTo != null)
			{
				_txtBatchNoTo.KeyPress += value2;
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
			EventHandler value2 = rdoCustomTemp_CheckedChanged;
			if (_rdoCustomTemp != null)
			{
				_rdoCustomTemp.CheckedChanged -= value2;
			}
			_rdoCustomTemp = value;
			if (_rdoCustomTemp != null)
			{
				_rdoCustomTemp.CheckedChanged += value2;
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

	internal virtual Button btnCheckSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckSizes_Click;
			if (_btnCheckSizes != null)
			{
				_btnCheckSizes.Click -= value2;
			}
			_btnCheckSizes = value;
			if (_btnCheckSizes != null)
			{
				_btnCheckSizes.Click += value2;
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

	internal virtual ToolStripMenuItem btnPOMatrix
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOMatrix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnpoMatarix_Click;
			if (_btnPOMatrix != null)
			{
				_btnPOMatrix.Click -= value2;
			}
			_btnPOMatrix = value;
			if (_btnPOMatrix != null)
			{
				_btnPOMatrix.Click += value2;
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

	public frmGRNMatrix()
	{
		base.Activated += frmGRNMatrix_Activated;
		base.KeyDown += frmGRNMatrix_KeyDown;
		base.Load += frmGRNMatrix_Load;
		base.FormClosing += frmGRNMatrix_FormClosing;
		base.Shown += frmGRNMatrix_Shown;
		__ENCAddToList(this);
		strDeletedIds = "";
		blnFromPO = false;
		IsReplicated = false;
		usertype = "";
		CurrentFile = "";
		FilePath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\SystemXML\\" + global::Utility.Utility.EnumProjectForms.frmSuppPurchaseSpreadSheet.ToString() + "\\"));
		temp = false;
		Basic = false;
		MyVersion = string.Empty;
		strPreviousMode = "";
		objdall = new SMSConfigurationDAL();
		count = 0;
		rowPrinting = 0;
		strProductItemIds = "";
		lstQty = new List<int>();
		BP = new BarcodePrinting();
		LoadedPoNum = string.Empty;
		LoadedPOValue = string.Empty;
		LoadedPoId = string.Empty;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmGRNMatrix));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.txtTotalAmount = new System.Windows.Forms.TextBox();
		this.txtSalesTax = new System.Windows.Forms.TextBox();
		this.txtFreightExpense = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtSalesTaxPercent = new System.Windows.Forms.TextBox();
		this.txtLoadingExpense = new System.Windows.Forms.TextBox();
		this.txtAdjustmentAmount = new System.Windows.Forms.TextBox();
		this.txtInvoiceAmount = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.lblAddress = new System.Windows.Forms.Label();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtOtherExpense = new System.Windows.Forms.TextBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.chkLastClosing = new System.Windows.Forms.CheckBox();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPOMatrix = new System.Windows.Forms.ToolStripMenuItem();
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
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.rdbBoth = new System.Windows.Forms.RadioButton();
		this.optCredit = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.txtInvNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtBatchNoTo = new System.Windows.Forms.TextBox();
		this.txtBatchNofrom = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpInvTo = new System.Windows.Forms.DateTimePicker();
		this.dtpInvFrom = new System.Windows.Forms.DateTimePicker();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.chkPrintPrice = new System.Windows.Forms.CheckBox();
		this.chkPrintPreview = new System.Windows.Forms.CheckBox();
		this.rdoCredit = new System.Windows.Forms.RadioButton();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnCheckSizes = new System.Windows.Forms.Button();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnRates = new System.Windows.Forms.Button();
		this.chkSequance = new System.Windows.Forms.CheckBox();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.cboPO = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.cboLineItem = new System.Windows.Forms.ComboBox();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblPO = new System.Windows.Forms.Label();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.lblProduct = new System.Windows.Forms.Label();
		this.ddlbarcodes = new System.Windows.Forms.ComboBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkFOC = new System.Windows.Forms.CheckBox();
		this.chkPOHistory = new System.Windows.Forms.CheckBox();
		this.chkConversionDetail = new System.Windows.Forms.CheckBox();
		this.rdoCustomTemp = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.rdoCash = new System.Windows.Forms.RadioButton();
		this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
		this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnReportNew = new System.Windows.Forms.Button();
		this.rdoStandard = new System.Windows.Forms.RadioButton();
		this.btnReport = new System.Windows.Forms.Button();
		this.TabGRN = new System.Windows.Forms.TabControl();
		this.timerForHolding = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.PrintDocumentCustomTemp = new System.Drawing.Printing.PrintDocument();
		this.PrintPreviewDialogCustomTemp = new System.Windows.Forms.PrintPreviewDialog();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.grpHolding.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPO).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabGRN.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(1139, 7);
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
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(464, 21);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(59, 13);
		label2.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Invoice No";
		this.lblSupplier.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSupplier;
		location = new System.Drawing.Point(8, 21);
		label3.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label4 = this.lblSupplier;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label14;
		location = new System.Drawing.Point(8, 125);
		label5.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label6 = this.Label14;
		size = new System.Drawing.Size(46, 13);
		label6.Size = size;
		this.Label14.TabIndex = 18;
		this.Label14.Text = "Bill Date";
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
		System.Windows.Forms.TextBox textBox = this.txtTotalAmount;
		location = new System.Drawing.Point(806, 101);
		textBox.Location = location;
		this.txtTotalAmount.MaxLength = 50;
		this.txtTotalAmount.Name = "txtTotalAmount";
		System.Windows.Forms.TextBox textBox2 = this.txtTotalAmount;
		size = new System.Drawing.Size(146, 20);
		textBox2.Size = size;
		this.txtTotalAmount.TabIndex = 17;
		this.txtTotalAmount.Tag = "ReadOnly";
		this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtSalesTax;
		location = new System.Drawing.Point(806, 72);
		textBox3.Location = location;
		this.txtSalesTax.MaxLength = 50;
		this.txtSalesTax.Name = "txtSalesTax";
		System.Windows.Forms.TextBox textBox4 = this.txtSalesTax;
		size = new System.Drawing.Size(146, 20);
		textBox4.Size = size;
		this.txtSalesTax.TabIndex = 16;
		this.txtSalesTax.Tag = "ReadOnly";
		this.txtSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtFreightExpense;
		location = new System.Drawing.Point(559, 96);
		textBox5.Location = location;
		this.txtFreightExpense.MaxLength = 50;
		this.txtFreightExpense.Name = "txtFreightExpense";
		System.Windows.Forms.TextBox textBox6 = this.txtFreightExpense;
		size = new System.Drawing.Size(146, 20);
		textBox6.Size = size;
		this.txtFreightExpense.TabIndex = 12;
		this.txtFreightExpense.Tag = "";
		this.txtFreightExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox7 = this.txtBillNo;
		location = new System.Drawing.Point(59, 96);
		textBox7.Location = location;
		this.txtBillNo.MaxLength = 50;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox8 = this.txtBillNo;
		size = new System.Drawing.Size(146, 20);
		textBox8.Size = size;
		this.txtBillNo.TabIndex = 3;
		this.txtBillNo.Tag = "";
		System.Windows.Forms.TextBox textBox9 = this.txtSalesTaxPercent;
		location = new System.Drawing.Point(806, 41);
		textBox9.Location = location;
		this.txtSalesTaxPercent.MaxLength = 50;
		this.txtSalesTaxPercent.Name = "txtSalesTaxPercent";
		System.Windows.Forms.TextBox textBox10 = this.txtSalesTaxPercent;
		size = new System.Drawing.Size(146, 20);
		textBox10.Size = size;
		this.txtSalesTaxPercent.TabIndex = 15;
		this.txtSalesTaxPercent.Tag = "";
		this.txtSalesTaxPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtLoadingExpense;
		location = new System.Drawing.Point(559, 70);
		textBox11.Location = location;
		this.txtLoadingExpense.MaxLength = 50;
		this.txtLoadingExpense.Name = "txtLoadingExpense";
		System.Windows.Forms.TextBox textBox12 = this.txtLoadingExpense;
		size = new System.Drawing.Size(146, 20);
		textBox12.Size = size;
		this.txtLoadingExpense.TabIndex = 11;
		this.txtLoadingExpense.Tag = "";
		this.txtLoadingExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox13 = this.txtAdjustmentAmount;
		location = new System.Drawing.Point(806, 14);
		textBox13.Location = location;
		this.txtAdjustmentAmount.MaxLength = 50;
		this.txtAdjustmentAmount.Name = "txtAdjustmentAmount";
		System.Windows.Forms.TextBox textBox14 = this.txtAdjustmentAmount;
		size = new System.Drawing.Size(146, 20);
		textBox14.Size = size;
		this.txtAdjustmentAmount.TabIndex = 14;
		this.txtAdjustmentAmount.Tag = "";
		this.txtAdjustmentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox15 = this.txtInvoiceAmount;
		location = new System.Drawing.Point(559, 43);
		textBox15.Location = location;
		this.txtInvoiceAmount.MaxLength = 50;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		System.Windows.Forms.TextBox textBox16 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(146, 20);
		textBox16.Size = size;
		this.txtInvoiceAmount.TabIndex = 10;
		this.txtInvoiceAmount.Tag = "ReadOnly";
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtComments;
		location = new System.Drawing.Point(307, 72);
		textBox17.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox18 = this.txtComments;
		size = new System.Drawing.Size(146, 70);
		textBox18.Size = size;
		this.txtComments.TabIndex = 8;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label13;
		location = new System.Drawing.Point(232, 22);
		label7.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label8 = this.Label13;
		size = new System.Drawing.Size(53, 13);
		label8.Size = size;
		this.Label13.TabIndex = 18;
		this.Label13.Text = "Due Date";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label12;
		location = new System.Drawing.Point(8, 101);
		label9.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label10 = this.Label12;
		size = new System.Drawing.Size(37, 13);
		label10.Size = size;
		this.Label12.TabIndex = 18;
		this.Label12.Text = "Bill No";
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
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 8;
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
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.lblAddress.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblAddress;
		location = new System.Drawing.Point(232, 75);
		label11.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label12 = this.lblAddress;
		size = new System.Drawing.Size(56, 13);
		label12.Size = size;
		this.lblAddress.TabIndex = 18;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 9;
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
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox19 = this.txtOtherExpense;
		location = new System.Drawing.Point(559, 122);
		textBox19.Location = location;
		this.txtOtherExpense.MaxLength = 50;
		this.txtOtherExpense.Name = "txtOtherExpense";
		System.Windows.Forms.TextBox textBox20 = this.txtOtherExpense;
		size = new System.Drawing.Size(146, 20);
		textBox20.Size = size;
		this.txtOtherExpense.TabIndex = 13;
		this.txtOtherExpense.Tag = "";
		this.txtOtherExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(8, 91);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(1180, 438);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1170, 382);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1170, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.chkLastClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkLastClosing;
		location = new System.Drawing.Point(51, 44);
		checkBox.Location = location;
		this.chkLastClosing.Name = "chkLastClosing";
		System.Windows.Forms.CheckBox checkBox2 = this.chkLastClosing;
		size = new System.Drawing.Size(188, 17);
		checkBox2.Size = size;
		this.chkLastClosing.TabIndex = 3;
		this.chkLastClosing.Text = "Display Records After Last Closing";
		this.chkLastClosing.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplierRecords;
		location = new System.Drawing.Point(51, 17);
		comboBox.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplierRecords;
		size = new System.Drawing.Size(188, 21);
		comboBox2.Size = size;
		this.cboSupplierRecords.TabIndex = 0;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.grpHolding);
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 565);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1202, 57);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(780, 8);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 61;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.btnSupplier, this.btnPOMatrix, this.btnPR, this.btnGRNPosting, this.btnDefProducts, this.btnBarcode, this.btnSysConfig, this.btnUser, this.btnGroupRight });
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
		this.btnPOMatrix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPOMatrix.Name = "btnPOMatrix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPOMatrix;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem2.Size = size;
		this.btnPOMatrix.Text = "PO Matrix";
		this.btnPR.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPR.Name = "btnPR";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnPR;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem3.Size = size;
		this.btnPR.Text = "Purchase Return Matrix";
		this.btnGRNPosting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNPosting.Name = "btnGRNPosting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnGRNPosting;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem4.Size = size;
		this.btnGRNPosting.Text = "Goods Receipts Posting";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnDefProducts;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem5.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnBarcode.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnBarcode.Name = "btnBarcode";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnBarcode;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem6.Size = size;
		this.btnBarcode.Text = "Item BarCode Printing";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnSysConfig;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem7.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.btnUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUser.Name = "btnUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnUser;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem8.Size = size;
		this.btnUser.Text = "Security Users";
		this.btnGroupRight.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGroupRight.Name = "btnGroupRight";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnGroupRight;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem9.Size = size;
		this.btnGroupRight.Text = "Group Rights";
		this.grpHolding.Controls.Add(this.btnHIRetrieve);
		this.grpHolding.Controls.Add(this.btnHold);
		this.grpHolding.Enabled = false;
		this.grpHolding.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpHolding;
		location = new System.Drawing.Point(621, 3);
		groupBox3.Location = location;
		this.grpHolding.Name = "grpHolding";
		System.Windows.Forms.GroupBox groupBox4 = this.grpHolding;
		size = new System.Drawing.Size(130, 46);
		groupBox4.Size = size;
		this.grpHolding.TabIndex = 44;
		this.grpHolding.TabStop = false;
		this.grpHolding.Text = "GRN Matrix Hold";
		System.Windows.Forms.Button button21 = this.btnHIRetrieve;
		location = new System.Drawing.Point(64, 15);
		button21.Location = location;
		this.btnHIRetrieve.Name = "btnHIRetrieve";
		System.Windows.Forms.Button button22 = this.btnHIRetrieve;
		size = new System.Drawing.Size(60, 29);
		button22.Size = size;
		this.btnHIRetrieve.TabIndex = 25;
		this.btnHIRetrieve.Tag = "";
		this.btnHIRetrieve.Text = "Retrieve";
		this.ToolTip1.SetToolTip(this.btnHIRetrieve, "GRN Matrix Retrieve");
		this.btnHIRetrieve.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnHold;
		location = new System.Drawing.Point(6, 15);
		button23.Location = location;
		this.btnHold.Name = "btnHold";
		System.Windows.Forms.Button button24 = this.btnHold;
		size = new System.Drawing.Size(58, 29);
		button24.Size = size;
		this.btnHold.TabIndex = 20;
		this.btnHold.Tag = "";
		this.btnHold.Text = "Hold";
		this.ToolTip1.SetToolTip(this.btnHold, "GRN Matrix Hold");
		this.btnHold.UseVisualStyleBackColor = true;
		this.UiCtrlScreenLock1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(1079, 8);
		uiCtrlScreenLock2.Location = location;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(54, 44);
		uiCtrlScreenLock3.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 43;
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblSupplierRecords;
		location = new System.Drawing.Point(0, 20);
		label13.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label14 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label14.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		System.Windows.Forms.TextBox textBox21 = this.txtInvoiceNo;
		location = new System.Drawing.Point(559, 15);
		textBox21.Location = location;
		this.txtInvoiceNo.MaxLength = 10;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		System.Windows.Forms.TextBox textBox22 = this.txtInvoiceNo;
		size = new System.Drawing.Size(146, 20);
		textBox22.Size = size;
		this.txtInvoiceNo.TabIndex = 9;
		this.txtInvoiceNo.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox23 = this.txtBatchNo;
		location = new System.Drawing.Point(59, 45);
		textBox23.Location = location;
		this.txtBatchNo.MaxLength = 50;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox24 = this.txtBatchNo;
		size = new System.Drawing.Size(146, 20);
		textBox24.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.Tag = "ReadOnly";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(218, 48);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(78, 13);
		label16.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Payment Mode";
		this.lblIssueDate.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblIssueDate;
		location = new System.Drawing.Point(8, 73);
		label17.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label18 = this.lblIssueDate;
		size = new System.Drawing.Size(30, 13);
		label18.Size = size;
		this.lblIssueDate.TabIndex = 10;
		this.lblIssueDate.Text = "Date";
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(1180, 79);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.Button button25 = this.btnSearch;
		location = new System.Drawing.Point(925, 17);
		button25.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button26 = this.btnSearch;
		size = new System.Drawing.Size(67, 44);
		button26.Size = size;
		this.btnSearch.TabIndex = 38;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.rdbBoth);
		this.GroupBox8.Controls.Add(this.optCredit);
		this.GroupBox8.Controls.Add(this.optCash);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox8;
		location = new System.Drawing.Point(750, 13);
		groupBox7.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox8;
		size = new System.Drawing.Size(169, 48);
		groupBox8.Size = size;
		this.GroupBox8.TabIndex = 41;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Mode of Payment";
		this.rdbBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbBoth;
		location = new System.Drawing.Point(119, 20);
		radioButton.Location = location;
		this.rdbBoth.Name = "rdbBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.rdbBoth.TabIndex = 40;
		this.rdbBoth.Text = "Both";
		this.rdbBoth.UseVisualStyleBackColor = true;
		this.optCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCredit;
		location = new System.Drawing.Point(61, 20);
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
		location = new System.Drawing.Point(6, 20);
		radioButton5.Location = location;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton6 = this.optCash;
		size = new System.Drawing.Size(49, 17);
		radioButton6.Size = size;
		this.optCash.TabIndex = 37;
		this.optCash.TabStop = true;
		this.optCash.Text = "Cash";
		this.optCash.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox25 = this.txtInvNo;
		location = new System.Drawing.Point(666, 32);
		textBox25.Location = location;
		this.txtInvNo.Name = "txtInvNo";
		System.Windows.Forms.TextBox textBox26 = this.txtInvNo;
		size = new System.Drawing.Size(78, 20);
		textBox26.Size = size;
		this.txtInvNo.TabIndex = 37;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(667, 13);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label20.Size = size;
		this.Label1.TabIndex = 42;
		this.Label1.Text = "Invoice No";
		this.GroupBox4.Controls.Add(this.txtBatchNoTo);
		this.GroupBox4.Controls.Add(this.txtBatchNofrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(483, 13);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(172, 48);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 40;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox27 = this.txtBatchNoTo;
		location = new System.Drawing.Point(90, 19);
		textBox27.Location = location;
		this.txtBatchNoTo.Name = "txtBatchNoTo";
		System.Windows.Forms.TextBox textBox28 = this.txtBatchNoTo;
		size = new System.Drawing.Size(75, 20);
		textBox28.Size = size;
		this.txtBatchNoTo.TabIndex = 39;
		System.Windows.Forms.TextBox textBox29 = this.txtBatchNofrom;
		location = new System.Drawing.Point(6, 19);
		textBox29.Location = location;
		this.txtBatchNofrom.Name = "txtBatchNofrom";
		System.Windows.Forms.TextBox textBox30 = this.txtBatchNofrom;
		size = new System.Drawing.Size(75, 20);
		textBox30.Size = size;
		this.txtBatchNofrom.TabIndex = 38;
		this.GroupBox3.Controls.Add(this.dtpInvTo);
		this.GroupBox3.Controls.Add(this.dtpInvFrom);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(245, 13);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(228, 48);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 39;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Date Range";
		this.dtpInvTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpInvTo;
		location = new System.Drawing.Point(118, 19);
		dateTimePicker.Location = location;
		this.dtpInvTo.Name = "dtpInvTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpInvTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpInvTo.TabIndex = 34;
		this.dtpInvFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpInvFrom;
		location = new System.Drawing.Point(6, 19);
		dateTimePicker3.Location = location;
		this.dtpInvFrom.Name = "dtpInvFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpInvFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker4.Size = size;
		this.dtpInvFrom.TabIndex = 33;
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
		size = new System.Drawing.Size(1194, 524);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.lblRefNo.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblRefNo;
		location = new System.Drawing.Point(8, 48);
		label21.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label22 = this.lblRefNo;
		size = new System.Drawing.Size(52, 13);
		label22.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Batch No";
		this.chkPrintPrice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPrintPrice;
		location = new System.Drawing.Point(109, 268);
		checkBox3.Location = location;
		this.chkPrintPrice.Name = "chkPrintPrice";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPrintPrice;
		size = new System.Drawing.Size(104, 17);
		checkBox4.Size = size;
		this.chkPrintPrice.TabIndex = 2;
		this.chkPrintPrice.Text = "Print Retail Price";
		this.chkPrintPrice.UseVisualStyleBackColor = true;
		this.chkPrintPreview.AutoSize = true;
		this.chkPrintPreview.Checked = true;
		this.chkPrintPreview.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPrintPreview;
		location = new System.Drawing.Point(776, 251);
		checkBox5.Location = location;
		this.chkPrintPreview.Name = "chkPrintPreview";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPrintPreview;
		size = new System.Drawing.Size(88, 17);
		checkBox6.Size = size;
		this.chkPrintPreview.TabIndex = 2;
		this.chkPrintPreview.Text = "Print Preview";
		this.chkPrintPreview.UseVisualStyleBackColor = true;
		this.rdoCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoCredit;
		location = new System.Drawing.Point(377, 47);
		radioButton7.Location = location;
		this.rdoCredit.Name = "rdoCredit";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoCredit;
		size = new System.Drawing.Size(52, 17);
		radioButton8.Size = size;
		this.rdoCredit.TabIndex = 7;
		this.rdoCredit.Text = "Credit";
		this.rdoCredit.UseVisualStyleBackColor = true;
		this.TabPgPurchaseOrder.Controls.Add(this.btnGenerateBarcode);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseOrder.Controls.Add(this.chkSequance);
		this.TabPgPurchaseOrder.Controls.Add(this.chkPrintPreview);
		this.TabPgPurchaseOrder.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseOrder.Controls.Add(this.ddlbarcodes);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox5);
		this.TabPgPurchaseOrder.Controls.Add(this.rdoCustomTemp);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		this.TabPgPurchaseOrder.Controls.Add(this.btnReportNew);
		this.TabPgPurchaseOrder.Controls.Add(this.rdoStandard);
		this.TabPgPurchaseOrder.Controls.Add(this.chkPrintPrice);
		this.TabPgPurchaseOrder.Controls.Add(this.btnReport);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = margin;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1194, 524);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "GRN Matrix";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.btnGenerateBarcode.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button27 = this.btnGenerateBarcode;
		location = new System.Drawing.Point(764, 272);
		button27.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button28 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(116, 21);
		button28.Size = size;
		this.btnGenerateBarcode.TabIndex = 10;
		this.btnGenerateBarcode.Text = "Generate Barcode";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.btnCheckSizes);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.btnRates);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		location = new System.Drawing.Point(8, 299);
		groupBox13.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(1179, 218);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.btnCheckSizes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnCheckSizes.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button29 = this.btnCheckSizes;
		location = new System.Drawing.Point(969, 19);
		button29.Location = location;
		this.btnCheckSizes.Name = "btnCheckSizes";
		System.Windows.Forms.Button button30 = this.btnCheckSizes;
		size = new System.Drawing.Size(124, 25);
		button30.Size = size;
		this.btnCheckSizes.TabIndex = 58;
		this.btnCheckSizes.Text = "Check Available Sizes";
		this.btnCheckSizes.UseVisualStyleBackColor = true;
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdDtlRecords.DesignTimeLayout = gridEXLayout;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecords;
		location = new System.Drawing.Point(6, 50);
		gridEX3.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.ShowErrors = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecords;
		size = new System.Drawing.Size(1167, 159);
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
		size = new System.Drawing.Size(916, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.btnRates.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnRates.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button31 = this.btnRates;
		location = new System.Drawing.Point(1099, 19);
		button31.Location = location;
		this.btnRates.Name = "btnRates";
		System.Windows.Forms.Button button32 = this.btnRates;
		size = new System.Drawing.Size(74, 25);
		button32.Size = size;
		this.btnRates.TabIndex = 10;
		this.btnRates.Text = "Clear Rates";
		this.btnRates.UseVisualStyleBackColor = true;
		this.chkSequance.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSequance;
		location = new System.Drawing.Point(408, 268);
		checkBox7.Location = location;
		this.chkSequance.Name = "chkSequance";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSequance;
		size = new System.Drawing.Size(110, 17);
		checkBox8.Size = size;
		this.chkSequance.TabIndex = 44;
		this.chkSequance.Text = "Print in Sequnace";
		this.chkSequance.UseVisualStyleBackColor = true;
		this.gboxProduct.Controls.Add(this.cboPO);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.cboLineItem);
		this.gboxProduct.Controls.Add(this.lblPO);
		this.gboxProduct.Controls.Add(this.lblLineItem);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.gboxProduct;
		location = new System.Drawing.Point(8, 164);
		groupBox15.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox16 = this.gboxProduct;
		size = new System.Drawing.Size(523, 84);
		groupBox16.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		gridEXLayout2.LayoutString = resources.GetString("cboPO_DesignTimeLayout.LayoutString");
		this.cboPO.DesignTimeLayout = gridEXLayout2;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboPO;
		location = new System.Drawing.Point(360, 15);
		multiColumnCombo.Location = location;
		this.cboPO.Name = "cboPO";
		this.cboPO.SelectedIndex = -1;
		this.cboPO.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboPO;
		size = new System.Drawing.Size(150, 20);
		multiColumnCombo2.Size = size;
		this.cboPO.TabIndex = 2;
		this.cboPO.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = true;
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
		this.uiCtrlProductCode.FilterByLineItemCombo = this.cboLineItem;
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
		location = new System.Drawing.Point(91, 52);
		obj.Location = location;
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
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(170, 20);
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
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cboLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboLineItem;
		location = new System.Drawing.Point(91, 19);
		comboBox3.Location = location;
		this.cboLineItem.Name = "cboLineItem";
		System.Windows.Forms.ComboBox comboBox4 = this.cboLineItem;
		size = new System.Drawing.Size(170, 21);
		comboBox4.Size = size;
		this.cboLineItem.TabIndex = 0;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkKeepFocus;
		location = new System.Drawing.Point(426, 52);
		checkBox9.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox10 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox10.Size = size;
		this.chkKeepFocus.TabIndex = 4;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkHoldProduct;
		location = new System.Drawing.Point(316, 52);
		checkBox11.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox12 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox12.Size = size;
		this.chkHoldProduct.TabIndex = 3;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.lblPO.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblPO;
		location = new System.Drawing.Point(273, 19);
		label23.Location = location;
		this.lblPO.Name = "lblPO";
		System.Windows.Forms.Label label24 = this.lblPO;
		size = new System.Drawing.Size(81, 13);
		label24.Size = size;
		this.lblPO.TabIndex = 10;
		this.lblPO.Text = "Purchase Order";
		System.Windows.Forms.Label label25 = this.lblLineItem;
		location = new System.Drawing.Point(8, 19);
		label25.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label26 = this.lblLineItem;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblLineItem.TabIndex = 10;
		this.lblLineItem.Text = "Line Item";
		System.Windows.Forms.Label label27 = this.lblProduct;
		location = new System.Drawing.Point(8, 52);
		label27.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label28 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.ddlbarcodes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlbarcodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlbarcodes;
		location = new System.Drawing.Point(537, 273);
		comboBox5.Location = location;
		this.ddlbarcodes.Name = "ddlbarcodes";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlbarcodes;
		size = new System.Drawing.Size(204, 21);
		comboBox6.Size = size;
		this.ddlbarcodes.TabIndex = 42;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.chkProductDetail);
		this.GroupBox5.Controls.Add(this.chkDiscount);
		this.GroupBox5.Controls.Add(this.chkFOC);
		this.GroupBox5.Controls.Add(this.chkPOHistory);
		this.GroupBox5.Controls.Add(this.chkConversionDetail);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(537, 164);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(646, 84);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.chkProductDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 15);
		checkBox13.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox14 = this.chkProductDetail;
		size = new System.Drawing.Size(123, 17);
		checkBox14.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.chkDiscount.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkDiscount;
		location = new System.Drawing.Point(144, 14);
		checkBox15.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox16 = this.chkDiscount;
		size = new System.Drawing.Size(199, 17);
		checkBox16.Size = size;
		this.chkDiscount.TabIndex = 3;
		this.chkDiscount.Text = "Show Discount and Sales Tax Detail";
		this.chkDiscount.UseVisualStyleBackColor = true;
		this.chkDiscount.Visible = false;
		this.chkFOC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkFOC;
		location = new System.Drawing.Point(144, 61);
		checkBox17.Location = location;
		this.chkFOC.Name = "chkFOC";
		System.Windows.Forms.CheckBox checkBox18 = this.chkFOC;
		size = new System.Drawing.Size(115, 17);
		checkBox18.Size = size;
		this.chkFOC.TabIndex = 2;
		this.chkFOC.Text = "Show FOC Column";
		this.chkFOC.UseVisualStyleBackColor = true;
		this.chkFOC.Visible = false;
		this.chkPOHistory.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkPOHistory;
		location = new System.Drawing.Point(6, 38);
		checkBox19.Location = location;
		this.chkPOHistory.Name = "chkPOHistory";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPOHistory;
		size = new System.Drawing.Size(106, 17);
		checkBox20.Size = size;
		this.chkPOHistory.TabIndex = 1;
		this.chkPOHistory.Text = "Show PO History";
		this.chkPOHistory.UseVisualStyleBackColor = true;
		this.chkConversionDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkConversionDetail;
		location = new System.Drawing.Point(144, 38);
		checkBox21.Location = location;
		this.chkConversionDetail.Name = "chkConversionDetail";
		System.Windows.Forms.CheckBox checkBox22 = this.chkConversionDetail;
		size = new System.Drawing.Size(139, 17);
		checkBox22.Size = size;
		this.chkConversionDetail.TabIndex = 4;
		this.chkConversionDetail.Text = "Show Conversion Detail";
		this.chkConversionDetail.UseVisualStyleBackColor = true;
		this.chkConversionDetail.Visible = false;
		this.rdoCustomTemp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoCustomTemp;
		location = new System.Drawing.Point(629, 250);
		radioButton9.Location = location;
		this.rdoCustomTemp.Name = "rdoCustomTemp";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoCustomTemp;
		size = new System.Drawing.Size(112, 17);
		radioButton10.Size = size;
		this.rdoCustomTemp.TabIndex = 57;
		this.rdoCustomTemp.Text = "Custom Templates";
		this.rdoCustomTemp.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this.GroupBox1.Controls.Add(this.Label10);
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
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox19.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox1;
		size = new System.Drawing.Size(1175, 155);
		groupBox20.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(206, 19);
		uiCtrlAddSupplier2.Location = location;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlAddSupplier3.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = this.cboSupplier;
		this.UiCtrlAddSupplier1.TabIndex = 22;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboSupplier;
		location = new System.Drawing.Point(59, 18);
		comboBox7.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox8 = this.cboSupplier;
		size = new System.Drawing.Size(146, 21);
		comboBox8.Size = size;
		this.cboSupplier.TabIndex = 0;
		this.rdoCash.AutoSize = true;
		this.rdoCash.Checked = true;
		this.rdoCash.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoCash;
		location = new System.Drawing.Point(307, 47);
		radioButton11.Location = location;
		this.rdoCash.Name = "rdoCash";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoCash;
		size = new System.Drawing.Size(49, 17);
		radioButton12.Size = size;
		this.rdoCash.TabIndex = 6;
		this.rdoCash.TabStop = true;
		this.rdoCash.Text = "Cash";
		this.rdoCash.UseVisualStyleBackColor = true;
		this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDueDate;
		location = new System.Drawing.Point(307, 17);
		dateTimePicker5.Location = location;
		this.dtpDueDate.Name = "dtpDueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDueDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker6.Size = size;
		this.dtpDueDate.TabIndex = 5;
		this.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpBillDate;
		location = new System.Drawing.Point(59, 122);
		dateTimePicker7.Location = location;
		this.dtpBillDate.Name = "dtpBillDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpBillDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker8.Size = size;
		this.dtpBillDate.TabIndex = 4;
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpDate;
		location = new System.Drawing.Point(59, 71);
		dateTimePicker9.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker10.Size = size;
		this.dtpDate.TabIndex = 2;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label6;
		location = new System.Drawing.Point(464, 96);
		label29.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label30 = this.Label6;
		size = new System.Drawing.Size(83, 13);
		label30.Size = size;
		this.Label6.TabIndex = 19;
		this.Label6.Text = "Freight Expense";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label5;
		location = new System.Drawing.Point(464, 71);
		label31.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label32 = this.Label5;
		size = new System.Drawing.Size(89, 13);
		label32.Size = size;
		this.Label5.TabIndex = 19;
		this.Label5.Text = "Loading Expense";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label4;
		location = new System.Drawing.Point(464, 46);
		label33.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label34 = this.Label4;
		size = new System.Drawing.Size(81, 13);
		label34.Size = size;
		this.Label4.TabIndex = 19;
		this.Label4.Text = "Invoice Amount";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label11;
		location = new System.Drawing.Point(711, 104);
		label35.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label36 = this.Label11;
		size = new System.Drawing.Size(70, 13);
		label36.Size = size;
		this.Label11.TabIndex = 19;
		this.Label11.Text = "Total Amount";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label10;
		location = new System.Drawing.Point(711, 77);
		label37.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label38 = this.Label10;
		size = new System.Drawing.Size(54, 13);
		label38.Size = size;
		this.Label10.TabIndex = 19;
		this.Label10.Text = "Sales Tax";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label9;
		location = new System.Drawing.Point(711, 46);
		label39.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label40 = this.Label9;
		size = new System.Drawing.Size(68, 13);
		label40.Size = size;
		this.Label9.TabIndex = 19;
		this.Label9.Text = "Sales Tax(%)";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label8;
		location = new System.Drawing.Point(711, 21);
		label41.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label42 = this.Label8;
		size = new System.Drawing.Size(61, 13);
		label42.Size = size;
		this.Label8.TabIndex = 19;
		this.Label8.Text = "Adj Amount";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label7;
		location = new System.Drawing.Point(464, 122);
		label43.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label44 = this.Label7;
		size = new System.Drawing.Size(77, 13);
		label44.Size = size;
		this.Label7.TabIndex = 19;
		this.Label7.Text = "Other Expense";
		this.btnReportNew.Image = (System.Drawing.Image)resources.GetObject("btnReportNew.Image");
		System.Windows.Forms.Button button33 = this.btnReportNew;
		location = new System.Drawing.Point(58, 257);
		button33.Location = location;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.Button button34 = this.btnReportNew;
		size = new System.Drawing.Size(38, 36);
		button34.Size = size;
		this.btnReportNew.TabIndex = 11;
		this.btnReportNew.Tag = "HideText";
		this.btnReportNew.UseVisualStyleBackColor = true;
		this.rdoStandard.AutoSize = true;
		this.rdoStandard.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoStandard;
		location = new System.Drawing.Point(543, 250);
		radioButton13.Location = location;
		this.rdoStandard.Name = "rdoStandard";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoStandard;
		size = new System.Drawing.Size(68, 17);
		radioButton14.Size = size;
		this.rdoStandard.TabIndex = 56;
		this.rdoStandard.TabStop = true;
		this.rdoStandard.Text = "Standard";
		this.rdoStandard.UseVisualStyleBackColor = true;
		this.btnReport.Image = (System.Drawing.Image)resources.GetObject("btnReport.Image");
		System.Windows.Forms.Button button35 = this.btnReport;
		location = new System.Drawing.Point(14, 257);
		button35.Location = location;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.Button button36 = this.btnReport;
		size = new System.Drawing.Size(38, 36);
		button36.Size = size;
		this.btnReport.TabIndex = 11;
		this.btnReport.Tag = "HideText";
		this.btnReport.UseVisualStyleBackColor = true;
		this.TabGRN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabGRN.Controls.Add(this.TabPgPurchaseOrder);
		this.TabGRN.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabGRN = this.TabGRN;
		size = new System.Drawing.Size(42, 18);
		tabGRN.ItemSize = size;
		System.Windows.Forms.TabControl tabGRN2 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN2.Location = location;
		System.Windows.Forms.TabControl tabGRN3 = this.TabGRN;
		margin = new System.Windows.Forms.Padding(0);
		tabGRN3.Margin = margin;
		this.TabGRN.Name = "TabGRN";
		System.Windows.Forms.TabControl tabGRN4 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN4.Padding = location;
		this.TabGRN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRN5 = this.TabGRN;
		size = new System.Drawing.Size(1202, 550);
		tabGRN5.Size = size;
		this.TabGRN.TabIndex = 0;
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
		this.PrintPreviewDialogCustomTemp.Name = "PrintPreviewDialogCustomTemp";
		this.PrintPreviewDialogCustomTemp.Visible = false;
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1202, 622);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGRN);
		this.KeyPreview = true;
		this.Name = "frmGRNMatrix";
		this.Text = "Good Receipt Notes Matrix";
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.grpHolding.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.TabpgRecords.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPO).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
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
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("@ShopID", mobjModel.shop_id);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchase.rpt");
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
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
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "", "########0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[1].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[25].Visible = true;
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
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
				grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.TotalRow = InheritableBoolean.False;
				grdAllRecords.AutoSizeColumns();
				grdAllRecords.RootTable.Columns[24].Visible = false;
				grdAllRecords.RootTable.Columns[26].Visible = false;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				cboSupplier.Enabled = true;
				UiCtrlAddSupplier1.Visible = true;
				btnHold.Enabled = true;
				btnHIRetrieve.Enabled = true;
				btnNew.Enabled = false;
				CheckFileNumberForButtonDisable();
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnCancel.Enabled = false;
					btnSave.Enabled = false;
					btnDelete.Enabled = false;
					btnUpdate.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
					btnCancel.Enabled = true;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
				chkPOHistory.Enabled = true;
				btnReport.Enabled = false;
				btnReportNew.Enabled = false;
				btnGenerateBarcode.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					uiCtrlProductCode.Enabled = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
				{
					if (mobjControlList["productEntryOnPO"] != null)
					{
						uiCtrlProductCode.Enabled = true;
					}
					else
					{
						uiCtrlProductCode.Enabled = false;
					}
				}
				cboSupplier.Enabled = false;
				UiCtrlAddSupplier1.Visible = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				chkPOHistory.Checked = false;
				chkPOHistory.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
					btnSave.Enabled = false;
					btnNew.Enabled = true;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnCancel.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnNew.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
					btnNew.Enabled = true;
					btnDelete.Enabled = true;
					btnSave.Enabled = false;
					btnCancel.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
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
					btnReport.Enabled = false;
					btnReportNew.Enabled = false;
					btnGenerateBarcode.Enabled = false;
					UiCtrlGridBar1.btnPrint.Enabled = false;
					UiCtrlGridBar2.btnPrint.Enabled = false;
				}
				else
				{
					btnReport.Enabled = true;
					btnReportNew.Enabled = true;
					btnGenerateBarcode.Enabled = true;
					UiCtrlGridBar1.btnPrint.Enabled = true;
					UiCtrlGridBar2.btnPrint.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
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
			}
			if (mobjControlList["grpHolding"] == null)
			{
				grpHolding.Enabled = false;
			}
			else
			{
				grpHolding.Enabled = true;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = true;
			}
			if (mobjControlList["Disable Date"] != null)
			{
				dtpDate.Enabled = false;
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
					ModUtlGlobalFunctions.ShowErrorMessage("You can not delete GRN Matrix when Posting exists");
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new GRNDAL().Deleted(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-GRNM-003;SMS-GRNM-006", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModel.po_id.ToString()), ";?BatchNo?="), mobjModel.batch_no.ToString()), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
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
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
		DataTable all3 = new LineItemDAL().GetAll();
		DataRow dataRow4 = all3.NewRow();
		cboLineItem.DisplayMember = "Line Item Name";
		cboLineItem.ValueMember = "Line Item ID";
		cboLineItem.DataSource = all3;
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
			string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode where barcode_name <> 'Barcode with Encrypted Price(3*2)' and barcode_name <> 'Barcode with Encrypted Price(1.9*0.9)' order by  is_active desc";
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

	private void FillPO()
	{
		try
		{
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
			string empty = string.Empty;
			empty = (flag ? "select  convert(varchar, po_id) +' '+ UserType as poid,po_id, convert(varchar(10), po_no)+' '+ UserType as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, UserType as [User Type]  from tblPurchaseOrders Where status = 1 and po_type = 'PurchaseSS'" : "select  po_id  as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id,'' as [User Type]   from tblPurchaseOrders Where status = 1 and po_type = 'PurchaseSS'");
			dtPO = new DAL.DALReports().GetDataTable(empty);
			DataRow dataRow = dtPO.NewRow();
			cboPO.DisplayMember = "po_no";
			cboPO.ValueMember = "poid";
			dataRow["poid"] = 0;
			dataRow["po_no"] = ModUtlVariables.gstrComboZeroIndexString;
			dtPO.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
			if (flag)
			{
				cboPO.DropDownList.Columns["UserType"].Visible = true;
				cboPO.DropDownList.Columns["po_id"].Visible = false;
				cboPO.DropDownList.Columns["UserType"].BoundMode = ColumnBoundMode.Bound;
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

	public void FillModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		try
		{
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
			supplierInvoice.transaction_time = Conversions.ToDate(Conversions.ToString(dtpDate.Value.Date) + " " + Conversions.ToString(supplierInvoice.transaction_time));
			supplierInvoice.invoice_id = Conversions.ToInteger(Interaction.IIf(Mode == 0, CommonDAL.GetInvoiceID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), intPkId));
			try
			{
				supplierInvoice.Supp_Account_id = Conversions.ToInteger(txtInvoiceNo.Tag);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			supplierInvoice.batch_no = Conversions.ToInteger(Interaction.IIf(Mode == 0, CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase), Strings.Trim(txtBatchNo.Text)));
			supplierInvoice.invoice_no = Strings.Trim(txtInvoiceNo.Text);
			supplierInvoice.invoice_date = Conversions.ToDate(Conversions.ToString(dtpDate.Value.Date) + " " + Strings.Format(dateTime2, "hh:mm:ss tt"));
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
			supplierInvoice.po_id = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(cboPO.Value))));
			supplierInvoice.sales_tax = Math.Round(Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.GRN_Comment = txtComments.Text;
			supplierInvoice.LoadingExp = Math.Round(Conversion.Val(txtLoadingExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.FreightExp = Math.Round(Conversion.Val(txtFreightExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.OtherExp = Math.Round(Conversion.Val(txtOtherExpense.Text), global::Utility.Utility.gintAmountRound);
			supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
			supplierInvoice.UserType = usertype;
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				supplierInvoice.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			dataTable = (DataTable)grdDtlRecords.DataSource;
			if (Mode == 0)
			{
				FillDetail(ref mobjModel, dataTable, "New");
			}
			else if (dataTable != null)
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
			}
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				supplierInvoice.DeletedIDs = strDeletedIds.Remove(0, 1);
			}
			supplierInvoice.User = ModUtlVariables.gObjUserInfo;
			supplierInvoice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			supplierInvoice.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
			supplierInvoice.ActivityLog.LogGroup = "Purchase";
			supplierInvoice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			supplierInvoice.ActivityLog.Source = "GRN Matrix";
			supplierInvoice = null;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetail(ref SupplierInvoice mObjModel, DataTable dtSet, string RowState)
	{
		int[] array = new int[1];
		int num = 0;
		checked
		{
			try
			{
				int length = Enum.GetValues(typeof(EnumDtlGrid)).Length;
				int num2 = grdDtlRecords.RootTable.Columns.Count - 3;
				int num3 = length;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDtlRecords.GetTotalRow().Cells[num3].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdDtlRecords.GetTotalRow().Cells[num3].Text) >= 0.0) ? true : false)
					{
						array[num] = num3;
						array = (int[])Utils.CopyArray(array, new int[array.GetUpperBound(0) + 1 + 1]);
						num++;
					}
					num3++;
				}
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				SupplierInvoice supplierInvoice = mObjModel;
				int num6 = dtSet.Rows.Count - 1;
				int num7 = 0;
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					int num9 = array.Length - 2;
					num = 0;
					while (true)
					{
						int num10 = num;
						num5 = num9;
						if (num10 > num5)
						{
							break;
						}
						string caption = dtSet.Columns[array[num]].Caption;
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID]= '", dtSet.Rows[num7]["product_id"]), "' And [Size]= '"), caption), "' And [Combinition Name]= '"), dtSet.Rows[num7]["Color"]), "'")));
						if (!((filterDataFromDataTable == null) | (filterDataFromDataTable.Count == 0)))
						{
							if (Mode == 0)
							{
								if ((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])) == 0.0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtSet.Rows[num7][array[num]].ToString(), "", TextCompare: false) == 0) ? true : false)
								{
									strDeletedIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strDeletedIds + ",", filterDataFromDataTable[0]["Product Item ID"]));
									goto IL_0ca1;
								}
							}
							else if (Mode == 1 && (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtSet.Rows[num7][array[num]].ToString(), "", TextCompare: false) == 0))
							{
								strDeletedIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strDeletedIds + ",", filterDataFromDataTable[0]["Product Item ID"]));
								goto IL_0ca1;
							}
							supplierInvoice.ProInv = new ProductionInventory();
							if (global::Utility.Utility.gblnMultiCurrencyON)
							{
								supplierInvoice.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
							}
							supplierInvoice.ProInv.transaction_date = mObjModel.invoice_date;
							supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							supplierInvoice.ProInv.Product_Item_ID = Conversions.ToInteger(filterDataFromDataTable[0]["Product Item ID"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dtSet.Rows[num7]["Qty/Unit"], 0, TextCompare: false))
							{
								supplierInvoice.ProInv.transfer_quantity = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dtSet.Rows[num7][array[num]], dtSet.Rows[num7]["Qty/Unit"]));
							}
							else
							{
								supplierInvoice.ProInv.transfer_quantity = Conversions.ToDouble(dtSet.Rows[num7][array[num]]);
							}
							supplierInvoice.ProInv.Purchase_qty = Conversions.ToDouble(dtSet.Rows[num7][array[num]]);
							supplierInvoice.ProInv.comments = dtSet.Rows[num7]["Comments"].ToString();
							supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
							supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])))
							{
								supplierInvoice.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])), global::Utility.Utility.gintAmountRound);
								supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])), global::Utility.Utility.gintAmountRound);
							}
							supplierInvoice.ProInv.product_ref_no = dtSet.Rows[num7]["FOC"].ToString();
							supplierInvoice.ProInv.expiry_date = expiry_date;
							bool[] array3;
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Disc%"])))
							{
								ProductionInventory proInv = supplierInvoice.ProInv;
								Type typeFromHandle = typeof(Math);
								object[] array2 = new object[2]
								{
									RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Disc%"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Disc%"]))),
									global::Utility.Utility.gintAmountRound
								};
								object[] arguments = array2;
								array3 = new bool[2] { false, true };
								object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array3);
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
								}
								proInv.Product_distcount = Conversions.ToDouble(value);
							}
							supplierInvoice.ProInv.Product_Sampling = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Sampling"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Sampling"]))));
							supplierInvoice.ProInv.Product_scheme = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Scheme"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Scheme"]))));
							supplierInvoice.ProInv.product_batch_no = dtSet.Rows[num7]["Product Batch No"].ToString();
							supplierInvoice.ProInv.Purchase_Unit = dtSet.Rows[num7]["Unit"].ToString();
							supplierInvoice.ProInv.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Qty/Unit"]));
							ProductionInventory proInv2 = supplierInvoice.ProInv;
							Type typeFromHandle2 = typeof(Math);
							object[] array4 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Disc Amt"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Disc Amt"]))),
								global::Utility.Utility.gintAmountRound
							};
							object[] arguments2 = array4;
							array3 = new bool[2] { false, true };
							object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array3);
							if (array3[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							proInv2.Product_Discount_amount = Conversions.ToDouble(value2);
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["ST Amt"])))
							{
								supplierInvoice.ProInv.Sale_Tax_Amount = 0.0;
							}
							else
							{
								Type typeFromHandle3 = typeof(Math);
								object[] array2 = new object[2];
								object[] array5 = array2;
								DataRow dataRow = dtSet.Rows[num7];
								string columnName = "ST Amt";
								array5[0] = RuntimeHelpers.GetObjectValue(dataRow[columnName]);
								array2[1] = global::Utility.Utility.gintAmountRound;
								array4 = array2;
								object[] arguments3 = array4;
								array3 = new bool[2] { true, true };
								NewLateBinding.LateCall(null, typeFromHandle3, "Round", arguments3, null, null, array3, IgnoreReturn: true);
								if (array3[0])
								{
									dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
								}
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Tax At Retail Price"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Tax At Retail Price"])) == 0.0)
							{
								supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
							}
							else
							{
								supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
							}
							ProductionInventory proInv3 = supplierInvoice.ProInv;
							Type typeFromHandle4 = typeof(Math);
							array4 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["R Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["R Price"]))),
								global::Utility.Utility.gintAmountRound
							};
							object[] arguments4 = array4;
							array3 = new bool[2] { false, true };
							object value3 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array3);
							if (array3[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							proInv3.price = Conversions.ToDouble(value3);
							ProductionInventory proInv4 = supplierInvoice.ProInv;
							Type typeFromHandle5 = typeof(Math);
							array4 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["N Rate"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["N Rate"]))),
								global::Utility.Utility.gintAmountRound
							};
							object[] arguments5 = array4;
							array3 = new bool[2] { false, true };
							object value4 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array3);
							if (array3[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							proInv4.N_Rate = Conversions.ToDouble(value4);
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(44))))
							{
								supplierInvoice.ProInv.pro_Weight = 0;
							}
							else
							{
								supplierInvoice.ProInv.pro_Weight = (int)Math.Round(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(44))), global::Utility.Utility.gintQtyRound));
							}
							supplierInvoice.ProInv.Total_Amount = supplierInvoice.ProInv.Purchase_qty * supplierInvoice.ProInv.N_Rate;
							supplierInvoice.ProInv.RowState = RowState;
							supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
						}
						goto IL_0ca1;
						IL_0ca1:
						num++;
					}
					num7++;
				}
				supplierInvoice = null;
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

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		DataRow dataRow = null;
		try
		{
			text = " Where (tblSupplierInvoice.shop_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "') AND (tblSupplierInvoice.invoice_no <> 'ClosingInv') ";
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchNofrom.Text, string.Empty, TextCompare: false) != 0 && Conversions.ToInteger(txtBatchNofrom.Text) > 0)
			{
				text = text + " AND tblSupplierInvoice.batch_No  >= " + Conversions.ToString(Conversions.ToInteger(txtBatchNofrom.Text));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchNoTo.Text, string.Empty, TextCompare: false) != 0 && Conversions.ToInteger(txtBatchNoTo.Text) > 0)
			{
				text = text + " AND tblSupplierInvoice.batch_No  <= " + Conversions.ToString(Conversions.ToInteger(txtBatchNoTo.Text));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSupplierInvoice.invoice_no  = '" + txtInvNo.Text.Trim() + "'";
			}
			if (!rdbBoth.Checked)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND tblSupplierInvoice.payment_mode = '", Interaction.IIf(optCash.Checked, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), global::Utility.Utility.EnumSaleTransactionType.Credit.ToString())), "'")));
			}
			if (dataRow == null)
			{
				text = text + " AND  convert(datetime, convert(varchar , left(tblSupplierInvoice.invoice_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			text += " AND tblSupplierInvoice.IsAssembly = 0";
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
		bool result = default(bool);
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cboSupplier.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					cboSupplier.Focus();
					result = false;
					return result;
				}
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
					result = false;
					return result;
				}
				if (Conversion.Val(txtBatchNo.Text) == 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchCntZero"));
					txtBatchNo.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtInvoiceNo.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidInvNo"));
					txtInvoiceNo.Focus();
					result = false;
					return result;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && grdDtlRecords.RecordCount == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					uiCtrlProductCode.Focus();
					result = false;
					return result;
				}
				if (Conversion.Val(txtAdjustmentAmount.Text) > Conversion.Val(txtInvoiceAmount.Text))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAdjAmtValidation"));
					txtAdjustmentAmount.Focus();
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
					if (DateTime.Compare(dtpDate.Value.Date, dtpDueDate.Value.Date) > 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDueDtMustGrtThnInvDt"));
						dtpDueDate.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoadingExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtLoadingExpense.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNumericRequired"));
						txtLoadingExpense.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFreightExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtFreightExpense.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNumericRequired"));
						txtFreightExpense.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOtherExpense.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtOtherExpense.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNumericRequired"));
						txtOtherExpense.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdjustmentAmount.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtAdjustmentAmount.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNumericRequired"));
						txtAdjustmentAmount.Focus();
						result = false;
						return result;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSalesTaxPercent.Text, "", TextCompare: false) != 0) & !Versioned.IsNumeric(txtSalesTaxPercent.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNumericRequired"));
						txtSalesTaxPercent.Focus();
						result = false;
						return result;
					}
					if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ZeroRate()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
					{
						result = false;
						return result;
					}
				}
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns["Total Quantity"], AggregateFunction.Sum), 0, TextCompare: false)) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterPackQty"));
				result = false;
				return result;
			}
			FillModel();
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierGrnMatrix"));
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
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)) && !new GRNDAL().IsGRNEditingAllow(IsGRN: true, Conversions.ToInteger(Strings.Trim(txtBatchNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgOldGRNNotAllowed"));
				result = false;
				return result;
			}
			result = new GRNDAL().IsValidateForSave(ref mobjModel);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Invoice No. can not be duplicated against supplier", TextCompare: false) == 0)
			{
				txtInvoiceNo.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		return result;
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
			rdbBoth.Checked = true;
			Mode = 0;
			chkPOHistory.Visible = true;
			strDeletedIds = "";
			grdDtlRecords.DataSource = null;
			cboSupplier.SelectedIndex = 0;
			if (cboSupplier.Items.Count == 2)
			{
				cboSupplier.SelectedIndex = 1;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpHolding.Visible = false;
			}
			else
			{
				CheckFileNumberForButtonDisable();
			}
			intPkId = 0;
			txtAdjustmentAmount.Text = string.Empty;
			txtBillNo.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtFreightExpense.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			txtLoadingExpense.Text = string.Empty;
			txtOtherExpense.Text = string.Empty;
			txtSalesTax.Text = string.Empty;
			txtSalesTaxPercent.Text = string.Empty;
			txtSalesTaxPercent.Text = string.Empty;
			txtTotalAmount.Text = string.Empty;
			cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
			cboPO.Enabled = true;
			dtpBillDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpDueDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			chkPOHistory.Checked = false;
			rdoCash.Checked = true;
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
			txtInvoiceNo.Text = txtBatchNo.Text;
			btnRates.Visible = EditableRateGRNM;
			cboLineItem.Enabled = true;
			gboxProduct.Enabled = true;
			TabGRN.TabIndex = 0;
			PrevInvDate = dtpDate.Value.Date;
			cboSupplier.Focus();
			FillPO();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] == null))
				{
					uiCtrlProductCode.Enabled = false;
					cboPO.Enabled = false;
				}
				else if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] != null))
				{
					uiCtrlProductCode.Enabled = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
					{
						uiCtrlProductCode.Enabled = false;
					}
					cboPO.Enabled = true;
				}
				else
				{
					uiCtrlProductCode.Enabled = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
					{
						uiCtrlProductCode.Enabled = false;
					}
					cboPO.Enabled = true;
				}
			}
			TabGRN.SelectTab(0);
			btnRates.Enabled = false;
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				rdoCash.Checked = true;
				ProjectData.ClearProjectError();
			}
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
					ModUtlGlobalFunctions.ShowErrorMessage("You can not save GRN Matrix when Posting exists");
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new GRNDAL().Add(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-GRNM-001;SMS-GRNM-004", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModel.po_id.ToString()), ";?BatchNo?="), mobjModel.batch_no.ToString()), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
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
						DeleteFiles();
						ReSetControls(Conversions.ToString(0));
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
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
				btnPOMatrix.Visible = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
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
					ModUtlGlobalFunctions.ShowErrorMessage("You can not update GRN Matrix when Posting exists");
				}
				else
				{
					if (!new GRNDAL().IsPosting_Exists(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtBatchNo.Text), ForSave: true, dtpDate.Value))
					{
						goto IL_00d9;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("You can not update GRN Matrix when Posting exists");
				}
				goto end_IL_0002;
				IL_00d9:
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new GRNDAL().Update(mobjModel, strPreviousMode))
					{
						try
						{
							objdall.SendSMS("SMS-GRNM-002;SMS-GRNM-005", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModel.po_id.ToString()), ";?BatchNo?="), mobjModel.batch_no.ToString()), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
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
				end_IL_0002:;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					txtInvoiceNo.Focus();
				}
				else
				{
					txtInvoiceNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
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

	private void frmGRNMatrix_Activated(object sender, EventArgs e)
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmGRNMatrix_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmGRNMatrix_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.Focus();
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
			else if ((e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F2))
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F6)
			{
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyVersion, "1", TextCompare: false) == 0) & Basic))
				{
					uiCtrlProductCode.Focus();
					uiCtrlProductCode.txtProductCode.SelectAll();
				}
			}
			else if (e.Alt & (e.KeyCode == Keys.H))
			{
				if (btnHold.Enabled & grpHolding.Visible)
				{
					btnHold_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			else if (e.Alt & (e.KeyCode == Keys.T))
			{
				if (btnHIRetrieve.Enabled & grpHolding.Visible)
				{
					btnHIRetrieve_Click(RuntimeHelpers.GetObjectValue(sender), e);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "GRN Matrix");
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

	private void frmGRNMatrix_Load(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				ModUtlGlobalFunctions.ApplyRTL(this);
			}
			MyVersion = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out Basic);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			UiCtrlScreenLock1.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			TempFileMaster = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileMaster.xml";
			TempFileDetail = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileDetail.xml";
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			GetAllRecords();
			EditableRateGRNM = Conversions.ToBoolean(Interaction.IIf(mobjControlList["EditableRateGRNM"] == null, false, true));
			blnEditablePrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"), "True", TextCompare: false) == 0, true, false));
			blnIsEnblePurchaseAtReplicatedShop = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("IsEnblePurchaseAtReplicatedShop")) != 0.0;
			chkProductDetail.Checked = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")) != 0.0;
			chkFOC.Visible = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Is_Show_Foc")) != 0.0;
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime();
			if (blnIsEnblePurchaseAtReplicatedShop)
			{
				if (Conversions.ToBoolean("Not Publisher"))
				{
					uiCtrlProductCode.Enabled = false;
					chkKeepFocus.Visible = false;
					blnEditablePrice = false;
					rdoCash.Enabled = false;
					rdoCredit.Checked = true;
				}
				if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("HO")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("Admin")))
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
			}
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("TimeStampForAutoSave"), out time);
			chkPrintPreview.Checked = true;
			ReSetControls();
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			SetConfigurationBaseSetting();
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
			UiCtrlGridBar1.txtGridTitle.Text = "Goods Receipt Notes Matrix";
			UiCtrlGridBar2.txtGridTitle.Text = "Goods Receipt Notes Matrix";
			chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "True", TextCompare: false) == 0, true, false));
			try
			{
				ValidateSubscriptionExpiry();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			if ((mobjControlList["RestrictCreditEntry"] != null && mobjControlList["RestrictCashEntry"] != null) ? true : false)
			{
				throw new Exception("You do not have rights to save GRN on any MOP.");
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				txtInvoiceAmount.PasswordChar = '*';
				txtSalesTaxPercent.PasswordChar = '*';
				txtSalesTax.PasswordChar = '*';
				txtTotalAmount.PasswordChar = '*';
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount != 0)
			{
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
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
		checked
		{
			try
			{
				grdDtlRecords.SetValue(grdDtlRecords.RootTable.Columns.Count - 1, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(grdDtlRecords.RootTable.Columns.Count - 2), grdDtlRecords.GetValue(11)));
				grdDtlRecords.Refresh();
				grdDtlRecords.UpdateData();
				CalcInvAmt();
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

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				uiCtrlProductCode.ProductID = 0;
				uiCtrlProductCode.SizeID = 0;
				uiCtrlProductCode.CombinitionID = 0;
				uiCtrlProductCode.ProductItemID = 0;
				if (Mode == 1)
				{
					string empty = string.Empty;
					short num = (short)Enum.GetValues(typeof(EnumDtlGrid)).Length;
					short num2 = (short)(grdDtlRecords.CurrentRow.Cells.Count - 3);
					short num3 = num;
					while (true)
					{
						short num4 = num3;
						short num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblProductItem.Product_Item_ID FROM         tblProductItem INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id WHERE     (tblProductItem.Product_ID = ", grdDtlRecords.CurrentRow.Cells[2].Value), ") AND (tblDefSizes.field_code = '"), grdDtlRecords.RootTable.Columns[num3].Caption), "') AND (tblDefCombinitions.field_name = '"), grdDtlRecords.CurrentRow.Cells[6].Value), "') AND "), " (tblDefSizes.line_item_id = "), cboLineItem.SelectedValue), ") AND (tblDefCombinitions.line_item_id = "), cboLineItem.SelectedValue), ")"));
						int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						if (num6 != 0)
						{
							strDeletedIds = strDeletedIds + "," + num6;
						}
						num3 = (short)unchecked(num3 + 1);
					}
				}
				grdDtlRecords.AllowDelete = InheritableBoolean.True;
				if (grdDtlRecords.RecordCount == 1)
				{
					grdDtlRecords.DataSource = null;
					txtInvoiceAmount.Text = string.Empty;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && !btnUpdate.Enabled)
					{
						uiCtrlProductCode.Enabled = false;
					}
				}
				else
				{
					grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
					grdDtlRecords.Delete();
					grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
				}
				CalcInvAmt();
				if (grdDtlRecords.RecordCount > 0)
				{
					btnRates.Enabled = true;
				}
				else
				{
					btnRates.Enabled = false;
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			cboPO.Text = ModUtlVariables.gstrComboZeroIndexString;
			int num = 0;
			string text = cboPO.Text;
			num = grdDtlRecords.RowCount;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     tblDefSizes.field_code       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.product_id ='" + Conversions.ToString(uiCtrlProductCode.ProductID), "') AND (tblDefProducts.line_item_id IN ("), cboLineItem.SelectedValue), ")) AND (tblDefCombinitions.field_name = '"), uiCtrlProductCode.CombinitionName.Replace("'", "''")), "') AND (tblDefProductPrice.end_date is Null ) And "), " (tblDefSizes.field_Code = '"), uiCtrlProductCode.SizeCode), "') "));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeNotExisitsValidation"));
				return;
			}
			GetDetailRecords();
			if (num == grdDtlRecords.RecordCount)
			{
				cboPO.Text = text;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0) ? true : false)
			{
				cboPO.Text = LoadedPOValue;
			}
			if (!chkKeepFocus.Checked)
			{
				chkHoldProduct.Focus();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				btnRates.Enabled = true;
			}
			else
			{
				btnRates.Enabled = false;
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

	private void chkFOC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[30].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[32].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[31].Visible = chkFOC.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkConversionDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[9].Visible = chkConversionDetail.Checked;
			grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
			grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
			grdDtlRecords.RootTable.Columns[17].Visible = chkDiscount.Checked;
			grdDtlRecords.RootTable.Columns[18].Visible = chkDiscount.Checked;
			grdDtlRecords.RootTable.Columns[20].Visible = chkDiscount.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkPOHistory_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RootTable != null && grdDtlRecords.RootTable.Columns.Count != 0)
			{
				grdDtlRecords.RootTable.Columns[23].Visible = chkPOHistory.Checked;
				grdDtlRecords.RootTable.Columns[24].Visible = chkPOHistory.Checked;
				grdDtlRecords.RootTable.Columns[25].Visible = chkPOHistory.Checked;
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

	private void txtLoadingExpense_TextChanged(object sender, EventArgs e)
	{
		CalcInvAmt();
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				Mode = 1;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			int num = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells["shop_Id"].Value);
			string batch_no = " and shop_id=" + Conversions.ToString(num);
			string value = Conversions.ToString(grdAllRecords.CurrentRow.Cells["invoice no"].Value);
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
			TabGRN.SelectedIndex = 0;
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

	private void cboSupplierRecords_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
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

	private void TabGRN_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
			{
				Mode = 1;
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			}
			else
			{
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

	private void chkLastClosing_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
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

	private void btnReportNew_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			FillModel();
			GRNDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
			FunAddReportNewPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			FillModel();
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateBarcode_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				if (grdDtlRecords.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSeelctBatchForLables"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtBatchNo.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSeelctBatchForLables"));
				}
				else
				{
					if (grdDtlRecords.RowCount > 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBarcodePrinting"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
					{
						return;
					}
					ModUtlGlobalFunctions.ShowProgressBar("Generating Barcode...");
					if (rdoCustomTemp.Checked)
					{
						dtCopy = new GRNDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDouble(txtBatchNo.Text), blnMatrix: true);
						if (ddlbarcodes.DataSource == null)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
							ddlbarcodes.Focus();
							return;
						}
						dtProducts = (DataTable)grdDtlRecords.DataSource;
						strProductItemIds = string.Empty;
						lstQty.Clear();
						int[] array = new int[1];
						int num = 0;
						dtProductsNew = dtProducts.Clone();
						int length = Enum.GetValues(typeof(EnumDtlGrid)).Length;
						int num2 = grdDtlRecords.RootTable.Columns.Count - 3;
						int num3 = length;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDtlRecords.GetTotalRow().Cells[num3].Text, "", TextCompare: false) != 0 && Conversion.Val(grdDtlRecords.GetTotalRow().Cells[num3].Text) > 0.0) ? true : false)
							{
								array[num] = num3;
								array = (int[])Utils.CopyArray(array, new int[array.GetUpperBound(0) + 1 + 1]);
								num++;
							}
							num3++;
						}
						DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
						int num6 = dtProducts.Rows.Count - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							int num9 = array.Length - 2;
							num = 0;
							while (true)
							{
								int num10 = num;
								num5 = num9;
								if (num10 > num5)
								{
									break;
								}
								string caption = dtProducts.Columns[array[num]].Caption;
								DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID]= '", dtProducts.Rows[num7]["product_id"]), "' And [Size]= '"), caption), "' And [Combinition Name]= '"), dtProducts.Rows[num7]["Color"]), "'")));
								if (!((filterDataFromDataTable == null) | (filterDataFromDataTable.Count == 0)))
								{
									DataRow dataRow = dtProductsNew.NewRow();
									dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product Item ID"]);
									dataRow["Product"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product Item ID"]);
									dataRow["Color"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product Item ID"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dtProducts.Rows[num7]["Qty/Unit"], 0, TextCompare: false))
									{
										dataRow["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(dtProducts.Rows[num7][array[num]].ToString()), dtProducts.Rows[num7]["Qty/Unit"]);
									}
									else
									{
										dataRow["Total Qty"] = Conversion.Val(dtProducts.Rows[num7][array[num]].ToString());
									}
									if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Total Qty"])) > 0.0)
									{
										string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(Barcode_Print,0) Barcode_Print FROM tbldefproducts inner join tblProductItem on tbldefproducts.product_id = tblProductItem.product_id where Product_Item_ID = ", dataRow["Product_Item_ID"]), ""));
										DALReports dALReports = new DALReports();
										DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
										if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow2[0], 0, TextCompare: false))
										{
											dtProductsNew.Rows.Add(dataRow);
										}
									}
								}
								num++;
							}
							num7++;
						}
						foreach (DataRow row in dtProductsNew.Rows)
						{
							strProductItemIds = strProductItemIds + "," + Convert.ToString(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
							lstQty.Add(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Total Qty"])));
						}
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
					FillModel();
					DataRowView dataRowView = (DataRowView)ddlbarcodes.SelectedItem;
					GRNDAL.GenerateGRNBarcode(MaxProCode: (!Conversions.ToBoolean(dataRowView["with_size_color"])) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) : (Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) + 8), mobjModel: mobjModel, IsBarCodeWithSizeAndColor: Conversions.ToBoolean(dataRowView["with_size_color"]));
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
			if (chkKeepFocus.Checked)
			{
				uiCtrlProductCode.Focus();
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

	private void cboSupplier_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cboSupplier.FindStringExact(cboSupplier.Text) < 0)
			{
				cboSupplier.SelectedIndex = 0;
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			cboLineItem.Enabled = false;
			if ((TabGRN.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			checked
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row -= 1;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				txtInvoiceNo.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(14).ToString()))));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), "", grdAllRecords.GetValue(5).ToString()));
				txtBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), "", grdAllRecords.GetValue(12).ToString()));
				txtBillNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), "", grdAllRecords.GetValue(10).ToString()));
				dtpDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				PrevInvDate = dtpDate.Value;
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
				cboPO.ComboStyle = ComboStyle.DropDownList;
				cboPO.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(15).ToString()));
				cboPO.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(18).ToString()));
				cboPO.ComboStyle = ComboStyle.Combo;
				cboPO.Enabled = false;
				DataTable dataTable = new GRNDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDouble(txtBatchNo.Text), blnMatrix: true);
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				string text = default(string);
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", dataTable.Rows[num3]["product_id"]));
					num3++;
				}
				text = text.Remove(0, 1);
				string text2 = "Select Count(Distinct(line_item_id)) AS LineItemCount from tbldefProducts where product_id in (" + text + ")";
				DataTable dataTable2 = (DataTable)new GRNDAL().GetLineItemCount(text);
				if (dataTable2.Rows.Count >= 2)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGRNCantOpen"));
					ReSetControls();
					return;
				}
				if ((dataTable2.Rows.Count != 0) | (dataTable2 != null))
				{
					cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["LineItem"]);
				}
				if (Mode == 1)
				{
					cboLineItem.Enabled = false;
				}
				DataTable dataTable3 = dataTable.Clone();
				dataTable3.Clear();
				text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, field_Code as size, line_item_id  From tblDefSizes  Where (line_item_id in (", cboLineItem.SelectedValue), ")) "), " Order By tblDefSizes.sort_order,  tblDefSizes.field_code asc"));
				DataTable dataTable4 = new DALReports().GetDataTable(text2);
				foreach (DataRow row in dataTable4.Rows)
				{
					DataColumn dataColumn = new DataColumn(Conversions.ToString(row["Size"]), typeof(double));
					DataColumn dataColumn2 = new DataColumn(Conversions.ToString(row["Size"]), typeof(double));
					if (!dataTable.Columns.Contains(dataColumn.ColumnName))
					{
						dataTable.Columns.Add(dataColumn);
					}
					if (!dataTable3.Columns.Contains(dataColumn2.ColumnName))
					{
						dataTable3.Columns.Add(dataColumn2);
					}
				}
				dataTable3.Columns.Add("Total Quantity", typeof(double));
				dataTable3.Columns.Add("Total Amount", typeof(double), "isnull([Total Quantity],0) * isnull([Rate],0)");
				dataTable.Columns.Add("Total Quantity", typeof(double));
				dataTable.Columns.Add("Total Amount", typeof(double), "isnull([Total Quantity],0) * isnull([Rate],0)");
				string[] array = new string[2];
				dataTable3.PrimaryKey = new DataColumn[2]
				{
					dataTable3.Columns["Product"],
					dataTable3.Columns["Color"]
				};
				int num6 = dataTable.Rows.Count - 1;
				int num7 = 0;
				bool flag = default(bool);
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (dataTable3.Rows.Count != 0)
					{
						array[0] = Conversions.ToString(dataTable.Rows[num7]["Product"]);
						array[1] = Conversions.ToString(dataTable.Rows[num7]["Color"]);
						flag = false;
						DataRow dataRow2 = dataTable3.Rows.Find(array);
						if (dataRow2 != null)
						{
							NewLateBinding.LateSet(dataRow2, null, "Item", new object[2]
							{
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Size"]),
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Pack Qty"])
							}, null, null);
							dataRow2["Total Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Total Quantity"], dataTable.Rows[num7]["Pack Qty"]);
							flag = true;
						}
					}
					if (!flag)
					{
						DataRow dataRow3 = dataTable3.NewRow();
						dataRow3.ItemArray = dataTable.Rows[num7].ItemArray;
						dataTable3.Rows.Add(dataRow3);
						array[0] = Conversions.ToString(dataTable.Rows[num7]["Product"]);
						array[1] = Conversions.ToString(dataTable.Rows[num7]["Color"]);
						DataRow dataRow4 = dataTable3.Rows.Find(array);
						if (dataRow4 != null)
						{
							NewLateBinding.LateSet(dataRow4, null, "Item", new object[2]
							{
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Size"]),
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Pack Qty"])
							}, null, null);
							dataRow4["Total Quantity"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Pack Qty"]);
						}
					}
					num7++;
				}
				grdDtlRecords.ClearStructure();
				grdDtlRecords.DataSource = dataTable3;
				grdDtlRecords.RetrieveStructure();
				Mode = 1;
				chkPOHistory.Checked = false;
				ApplyDetailGridSettings();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				btnRates.Enabled = true;
			}
			else
			{
				btnRates.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(grdAllRecords.GetValue(8).ToString()), global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: false) == 0)
			{
				rdoCash.Checked = true;
			}
			else
			{
				rdoCredit.Checked = true;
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
				txtInvoiceAmount.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[checked(grdDtlRecords.RootTable.Columns.Count - 1)], AggregateFunction.Sum))));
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecords(int PONo = 0, int SKU = 0, string Condition = "")
	{
		int num = 6;
		int num2 = 0;
		try
		{
			num2 = Conversions.ToInteger(Interaction.IIf(Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(cboPO.Value)), RuntimeHelpers.GetObjectValue(cboPO.Value), 0));
			DataRowView dataRowView = default(DataRowView);
			if ((((DataView)cboPO.DataSource).Count > 0 && cboPO.SelectedIndex >= 0) ? true : false)
			{
				dataRowView = ((DataView)cboPO.DataSource)[cboPO.SelectedIndex];
			}
			if (dataRowView != null)
			{
				usertype = Conversions.ToString(dataRowView["User Type"]);
				num2 = Conversions.ToInteger(dataRowView["po_id"]);
			}
			int noOfSKUs = new GRNDAL().GetNoOfSKUs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), num2, usertype);
			if (noOfSKUs <= 0)
			{
				if (num2 != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOClosedOrNotExist"));
				}
				cboPO.Text = "";
				grdDtlRecords.DataSource = null;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				grdDtlRecords.ClearStructure();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				grdDtlRecords.MoveFirst();
			}
			int num3 = checked(grdDtlRecords.RecordCount - 1);
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (((double)uiCtrlProductCode.ProductID == Conversions.ToDouble(grdDtlRecords.GetValue(2).ToString())) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.CombinitionName, grdDtlRecords.GetValue(6).ToString(), TextCompare: false) == 0))
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdDtlRecords.DataSource;
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num4][uiCtrlProductCode.SizeCode])))
					{
						dataTable.Rows[num4][uiCtrlProductCode.SizeCode] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
					}
					else
					{
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
						{
							num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAlreadyExistsGRN") + " ", dataTable.Rows[num4][uiCtrlProductCode.SizeCode]), ","), ModUtlGlobalFunctions.GetMessageString("gMsgAddMoreQty"))), ModUtlGlobalFunctions.GetMessageString("gMsgConfirmation"), MessageBoxButtons.YesNo);
						}
						if (num == 6)
						{
							dataTable.Rows[num4][uiCtrlProductCode.SizeCode] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num4][uiCtrlProductCode.SizeCode], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
						}
					}
					dataTable.Rows[num4]["Total Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num4]["Total Quantity"], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
					grdDtlRecords.RootTable.Columns[uiCtrlProductCode.SizeCode.ToString()].Visible = true;
					grdDtlRecords.DataSource = dataTable;
					grdDtlRecords.Refresh();
					CalcInvAmt();
					return;
				}
				grdDtlRecords.MoveNext();
				num4 = checked(num4 + 1);
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0 && mobjControlList["productEntryOnPO"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoadedPoNum, string.Empty, TextCompare: false) != 0 && uiCtrlProductCode.txtProductCode.Text.Length > 0) ? true : false) && !new GRNDAL().IsPrdExistInPo(uiCtrlProductCode.ProductItemID, Conversions.ToInteger(LoadedPoId), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductGRN"));
				return;
			}
			DataTable dataTable2 = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) != 0 || mobjControlList["productEntryOnPO"] == null) && 0 == 0) ? new GRNDAL().GetDetail(Conversions.ToInteger(cboLineItem.SelectedValue), uiCtrlProductCode.ProductItemID, dtpDate.Value, noOfSKUs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2, "", uiCtrlProductCode.Qty, usertype) : new GRNDAL().GetDetail(Conversions.ToInteger(cboLineItem.SelectedValue), uiCtrlProductCode.ProductItemID, dtpDate.Value, noOfSKUs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2, "", uiCtrlProductCode.Qty, usertype, poBasedGrn: true));
			if ((dataTable2.Rows.Count > 0 && num2 != 0) ? true : false)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID] = ", dataTable2.Rows[0]["product_id"])));
				if (filterDataFromDataTable.Count != 0)
				{
					cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0][0]);
				}
			}
			DataTable dataTable3 = new DataTable();
			if (grdDtlRecords.RowCount == 0)
			{
				grdDtlRecords.ClearStructure();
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
					grdDtlRecords.RootTable.Columns[num2].Selectable = false;
					num2++;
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
					grdDtlRecords.RootTable.Columns[num2].FormatString = "";
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[3].Visible = true;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[6].Visible = true;
				grdDtlRecords.RootTable.Columns[8].Visible = true;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[11].Visible = true;
				grdDtlRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
				{
					grdDtlRecords.RootTable.Columns[23].Visible = chkPOHistory.Checked;
					grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[24].Visible = chkPOHistory.Checked;
					grdDtlRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[25].Visible = chkPOHistory.Checked;
					grdDtlRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
					grdDtlRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
					grdDtlRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[23].Visible = false;
					grdDtlRecords.RootTable.Columns[24].Visible = false;
					grdDtlRecords.RootTable.Columns[25].Visible = false;
				}
				foreach (GridEXColumn column in grdDtlRecords.RootTable.Columns)
				{
					if (column.Index <= Enum.GetValues(typeof(EnumDtlGrid)).Length - 1)
					{
						continue;
					}
					column.Visible = true;
					if (column.Index < grdDtlRecords.RootTable.Columns.Count - 2)
					{
						column.Selectable = true;
						column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						column.TextAlignment = TextAlignment.Far;
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						if (Mode != 1)
						{
							continue;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[column.Index], AggregateFunction.Sum), 0, TextCompare: false))
						{
							grdDtlRecords.RootTable.Columns[column.Index].Visible = false;
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
						{
							if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] == null))
							{
								grdDtlRecords.RootTable.Columns[column.Index].EditType = EditType.NoEdit;
							}
							else if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] != null))
							{
								grdDtlRecords.RootTable.Columns[column.Index].EditType = EditType.TextBox;
							}
							else
							{
								grdDtlRecords.RootTable.Columns[column.Index].EditType = EditType.TextBox;
							}
						}
						else
						{
							grdDtlRecords.RootTable.Columns[column.Index].EditType = EditType.TextBox;
						}
					}
					else
					{
						column.TextAlignment = TextAlignment.Far;
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					}
				}
				grdDtlRecords.RootTable.Columns[3].Width = 130;
				grdDtlRecords.RootTable.Columns[4].Width = 220;
				grdDtlRecords.RootTable.Columns[6].Width = 75;
				grdDtlRecords.RootTable.Columns[8].Width = 75;
				grdDtlRecords.RootTable.Columns[11].Width = 75;
				if (EditableRateGRNM)
				{
					grdDtlRecords.RootTable.Columns[11].Selectable = true;
					grdDtlRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				if (blnEditablePrice)
				{
					grdDtlRecords.RootTable.Columns[8].Selectable = true;
				}
				grdDtlRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[39].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[40].Selectable = true;
				grdDtlRecords.RootTable.Columns[40].ButtonStyle = ButtonStyle.ButtonCell;
				int num7 = grdDtlRecords.RootTable.Columns.Count - 1;
				num2 = 43;
				while (true)
				{
					int num8 = num2;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					grdDtlRecords.RootTable.Columns[num2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[num2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDtlRecords.RootTable.Columns[num2].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[11].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				CalcInvAmt();
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] == null))
					{
						grdDtlRecords.RootTable.Columns[8].Visible = true;
						grdDtlRecords.RootTable.Columns[11].Visible = true;
						grdDtlRecords.AllowDelete = InheritableBoolean.False;
						grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = true;
					}
					else if (ModUtlVariables.gObjUserInfo.IsCostUser & (mobjControlList["QtyToCostMatrix"] != null))
					{
						grdDtlRecords.RootTable.Columns[8].Visible = true;
						grdDtlRecords.RootTable.Columns[11].Visible = true;
						grdDtlRecords.AllowDelete = InheritableBoolean.True;
						grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = true;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[8].Visible = false;
						grdDtlRecords.RootTable.Columns[11].Visible = false;
						grdDtlRecords.AllowDelete = InheritableBoolean.True;
						grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = false;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[8].Visible = true;
					grdDtlRecords.RootTable.Columns[11].Visible = true;
					grdDtlRecords.AllowDelete = InheritableBoolean.True;
					grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = true;
				}
				grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[40].Position = grdDtlRecords.RootTable.Columns.Count - 1;
				grdDtlRecords.RootTable.Columns[40].Visible = true;
				grdDtlRecords.RootTable.Columns[40].ButtonDisplayMode = CellButtonDisplayMode.Always;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					if (grdAllRecords.Row < grdAllRecords.RowCount - 1)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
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

	private void cboLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				if (dataTable != null && var)
				{
					string text = string.Empty;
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
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", dataTable.Rows[num2]["product_id"]));
						num2++;
					}
					text = text.Remove(0, 1);
					DataTable dataTable2 = (DataTable)new GRNDAL().GetLineItemCount(text);
					if (!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboLineItem.SelectedValue, dataTable2.Rows[0]["LineItem"], TextCompare: false))))
					{
						return;
					}
					if ((cboLineItem.Enabled && grdDtlRecords.RowCount != 0) ? true : false)
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you shure you want to clear the grid?", MessageBoxDefaultButton.Button1);
						}
						if (dialogResult != DialogResult.Yes)
						{
							var = false;
							cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["LineItem"]);
							return;
						}
					}
					grdDtlRecords.DataSource = null;
				}
				var = true;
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

	private void grdDtlRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		checked
		{
			try
			{
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(e.Value, 0, TextCompare: false))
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
					return;
				}
				if (num > 1)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				if (e.Column.Index == 11)
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
				}
				if ((e.Column.Index > Enum.GetValues(typeof(EnumDtlGrid)).Length - 1) & (e.Column.Index < grdDtlRecords.RootTable.Columns.Count - 2))
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
					{
						e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintQtyRound);
					}
				}
				if (e.Column.Index >= Enum.GetValues(typeof(EnumDtlGrid)).Length)
				{
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     tblDefSizes.field_code       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.product_id ='" + e.Column.GridEX.GetRow().Cells[2].Value.ToString(), "') AND (tblDefProducts.line_item_id IN ("), cboLineItem.SelectedValue), ")) AND (tblDefCombinitions.field_name = '"), e.Column.GridEX.GetRow().Cells[6].Value.ToString()), "') AND (tblDefProductPrice.end_date is Null ) And "), " (tblDefSizes.field_Code = '"), e.Column.Caption), "') "));
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeorPriceValidation"));
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					}
					int num6 = Enum.GetValues(typeof(EnumDtlGrid)).Length - 1;
					int num7 = grdDtlRecords.RootTable.Columns.Count - 3;
					int num8 = num6;
					double num11 = default(double);
					while (true)
					{
						int num9 = num8;
						int num10 = num7;
						if (num9 > num10)
						{
							break;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(e.Value, 0, TextCompare: false))
						{
							Type typeFromHandle = typeof(Math);
							object[] array = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), 0, RuntimeHelpers.GetObjectValue(e.Value))),
								global::Utility.Utility.gintQtyRound
							};
							bool[] array2 = new bool[2] { false, true };
							object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							e.Value = RuntimeHelpers.GetObjectValue(obj);
						}
						num11 = ((num8 != e.Column.Index) ? (num11 + Conversion.Val(grdDtlRecords.GetRow().Cells[num8].Text)) : (num11 + Conversion.Val(e.Value.ToString())));
						num8++;
					}
					grdDtlRecords.GetRow().Cells["Total Quantity"].Value = num11;
				}
				if (e.Column.Index != 11)
				{
					return;
				}
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + Strings.Replace(grdDtlRecords.GetValue(4).ToString(), "'", "''") + "'");
				if (filterDataFromDataTable.Count == 0)
				{
					if (ModUtlGlobalFunctions.ShowInformationMessage("Some of newly defined products not load in system. Click OK to load these products") == DialogResult.OK)
					{
						Cursor = Cursors.WaitCursor;
						ModUtlGlobalFunctions.ShowProgressBar("Refreshing Collections", this);
						Application.DoEvents();
						ModUtlGlobalFunctions.FillApplicationHashTable();
						ModUtlGlobalFunctions.EndProgressBar(this);
						Application.DoEvents();
						Cursor = Cursors.Default;
						e.Cancel = true;
						return;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0][20], 2, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPercCostNotChange"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(10), e.Value, TextCompare: false) && ModUtlGlobalFunctions.ShowConfirmationMessage("Cost Price is greater than Retail Price. Do you want to proceed?", MessageBoxDefaultButton.Button2) == DialogResult.No)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					e.Cancel = true;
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

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (dtPO == null)
			{
				return;
			}
			if (cboSupplier.SelectedIndex > 0)
			{
				if ((mobjControlList["RestrictCreditEntry"] == null && mobjControlList["RestrictCashEntry"] == null) ? true : false)
				{
					GRNDAL gRNDAL = new GRNDAL();
					if (gRNDAL.getSupplierLastPaymentMode(Conversions.ToInteger(cboSupplier.SelectedValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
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
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPO.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0))
			{
				grdDtlRecords.DataSource = null;
				txtInvoiceAmount.Text = string.Empty;
				txtTotalAmount.Text = string.Empty;
				txtSalesTax.Text = string.Empty;
			}
			DataRow dataRow = dtPO.NewRow();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtPO, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" (supplier_id = ", cboSupplier.SelectedValue), " OR po_id=0) AND shop_id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")));
			cboPO.DataSource = filterDataFromDataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: false) == 0)
			{
				uiCtrlProductCode.Enabled = false;
			}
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			grdDtlRecords.DataSource = null;
			uiCtrlProductCode.Text = "";
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			GetDetailRecords();
			if (cboSupplier.SelectedIndex > 0 && (object)cboPO.Text != string.Empty)
			{
				if (!new GRNDAL().IsValidPo(Conversions.ToInteger(cboPO.Value.ToString().Substring(0, cboPO.Value.ToString().IndexOf(" "))), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), usertype))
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
					}
					else
					{
						uiCtrlProductCode.Enabled = false;
					}
				}
			}
			btnRates.Enabled = true;
			LoadedPOValue = cboPO.Text;
			LoadedPoNum = cboPO.Text.Split(' ')[0];
			GRNDAL gRNDAL = new GRNDAL();
			LoadedPoId = Conversions.ToString(gRNDAL.GetPOIdAgainstPONo(Conversions.ToInteger(LoadedPoNum), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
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
			if (e.KeyCode == Keys.Return)
			{
				TabGRN.SelectedIndex = 0;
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

	private void TabGRN_MouseDown(object sender, MouseEventArgs e)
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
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

	private void grdDtlRecords_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			grdDtlRecords_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
			e.Cancel = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		dataRow[1] = dtpDueDate.Value.ToString("yyyy-MM-dd");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpDate.Name;
		dataRow[1] = dtpDate.Value.ToString("yyyy-MM-dd");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtBillNo.Name;
		dataRow[1] = txtBillNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpBillDate.Name;
		dataRow[1] = dtpBillDate.Value.ToString("yyyy-MM-dd");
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
		dataRow[0] = cboLineItem.Name;
		dataRow[1] = cboLineItem.Text;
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		int maxNoOfXML = ModUtlGlobalFunctions.GetMaxNoOfXML(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0)
		{
			CurrentFile = "M-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-GRNM-" + Conversions.ToString(checked(maxNoOfXML + 1)) + ".xml";
		}
		string[] array = CurrentFile.Split('-');
		try
		{
			MakeXMLFile(CurrentFile, "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-GRNM-" + array[3]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, TempFileMaster, TextCompare: false) != 0)
			{
				object right = CurrentFile.Replace(".xml", "");
				MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Your GRN Matrix has been saved as ", right), ". ")), "GRN Matrix", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (File.Exists(FilePath + TempFileMaster))
				{
					File.Delete(FilePath + TempFileMaster);
					File.Delete(FilePath + TempFileDetail);
				}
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

	private void btnHIRetrieve_Click(object sender, EventArgs e)
	{
		try
		{
			frmSearchXMLFile frmSearchXMLFile2 = new frmSearchXMLFile();
			frmSearchXMLFile2.enumForms = global::Utility.Utility.EnumProjectForms.frmSuppPurchaseSpreadSheet;
			frmSearchXMLFile2.FormText = Text;
			if (frmSearchXMLFile2.ShowDialog() == DialogResult.OK)
			{
				string[] array = (string[])NewLateBinding.LateGet(frmSearchXMLFile2.Tag, null, "Split", new object[1] { "-" }, null, null, null);
				CurrentFile = Conversions.ToString(frmSearchXMLFile2.Tag);
				loadXMLfiles(Conversions.ToString(frmSearchXMLFile2.Tag), "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-GRNM-" + array[3]);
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
		DataSet dataSet = new DataSet();
		dataSet.ReadXml(FilePath + MasterFile);
		DataTable dataTable = dataSet.Tables[0];
		cboSupplier.Text = dataTable.Rows[0][1].ToString();
		txtBatchNo.Text = dataTable.Rows[1][1].ToString();
		dtpDueDate.Text = dataTable.Rows[2][1].ToString();
		dtpDate.Text = dataTable.Rows[3][1].ToString();
		txtBillNo.Text = dataTable.Rows[4][1].ToString();
		dtpBillDate.Text = dataTable.Rows[5][1].ToString();
		rdoCash.Checked = Conversions.ToBoolean(dataTable.Rows[6][1].ToString());
		rdoCredit.Checked = Conversions.ToBoolean(dataTable.Rows[7][1].ToString());
		txtComments.Text = Conversions.ToString(dataTable.Rows[8][1]);
		txtInvoiceNo.Text = Conversions.ToString(dataTable.Rows[9][1]);
		txtInvoiceAmount.Text = Conversions.ToString(dataTable.Rows[10][1]);
		txtLoadingExpense.Text = Conversions.ToString(dataTable.Rows[11][1]);
		txtFreightExpense.Text = Conversions.ToString(dataTable.Rows[12][1]);
		txtOtherExpense.Text = dataTable.Rows[13][1].ToString();
		txtAdjustmentAmount.Text = Conversions.ToString(dataTable.Rows[14][1]);
		txtSalesTaxPercent.Text = Conversions.ToString(dataTable.Rows[15][1]);
		txtSalesTax.Text = Conversions.ToString(dataTable.Rows[16][1]);
		txtTotalAmount.Text = dataTable.Rows[17][1].ToString();
		cboLineItem.Text = Conversions.ToString(dataTable.Rows[18][1]);
		cboPO.Text = Conversions.ToString(dataTable.Rows[19][1]);
		DataSet dataSet2 = new DataSet();
		if (File.Exists(FilePath + DetailFile))
		{
			dataSet2.ReadXml(FilePath + DetailFile);
			try
			{
				DataTable dataSource = dataSet2.Tables[0];
				grdDtlRecords.DataSource = dataSource;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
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
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) != 0)
		{
			File.Delete(FilePath + CurrentFile);
			string[] array = CurrentFile.Split('-');
			File.Delete(FilePath + "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-GRNM-" + array[3]);
		}
		CurrentFile = "";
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

	private void CheckFileNumberForButtonDisable()
	{
		int noOFFiles = ModUtlGlobalFunctions.GETNoOFFiles(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (noOFFiles == 0)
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
			grpHolding.Text = array[0] + "[" + Conversions.ToString(noOFFiles) + "]";
		}
		else
		{
			grpHolding.Text = grpHolding.Text + "[" + Conversions.ToString(noOFFiles) + "]";
		}
	}

	private void frmGRNMatrix_Shown(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				ModUtlGlobalFunctions.ApplyRTL(this);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchNofrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57))
		{
			e.Handled = true;
		}
		if (Strings.Asc(e.KeyChar) == 8)
		{
			e.Handled = false;
		}
	}

	private void txtBatchNoTo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57))
		{
			e.Handled = true;
		}
		if (Strings.Asc(e.KeyChar) == 8)
		{
			e.Handled = false;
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
				string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode where barcode_name <> 'Barcode with Encrypted Price(3*2)' and barcode_name <> 'Barcode with Encrypted Price(1.9*0.9)' order by  is_active desc";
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

	/// <summary>
	/// </summary>
	/// <remarks>added against 6326</remarks>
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

	private void PrintDocumentCustomTemp_PrintPage(object sender, PrintPageEventArgs e)
	{
		try
		{
			BP.PrintGenericBarcode(strProductItemIds, lstQty, mNDBCtemplate, dtTemplates, e, dtProductsNew, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), dtpDate.Value.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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

	private void ValidateSubscriptionExpiry()
	{
		try
		{
			string[] array = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("License_Model"), "f").Split('|');
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0].ToString(), "Subscription", TextCompare: false) == 0)
			{
				string[] array2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: false) != 0)
				{
					dtpDate.MaxDate = Conversions.ToDate(Conversions.ToDate(array2[0]).ToString("dd-MMM-yyyy 23:59:59"));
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

	private void btnCheckSizes_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				grdDtlRecords.Refresh();
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				dataTable.AcceptChanges();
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
					DataRow dataRow = dataTable.Rows[num2];
					int num5 = Conversions.ToInteger(dataRow[1]);
					int comnitionId = new GRNDAL().GetComnitionId(Conversions.ToInteger(dataRow[1]));
					DataTable productSKUs = new GRNDAL().GetProductSKUs(Conversions.ToInteger(dataRow[2]), comnitionId);
					int num6 = dataTable.Columns.Count - 8;
					int num7 = dataTable.Columns.Count - 1;
					int num8 = num6;
					while (true)
					{
						int num9 = num8;
						num4 = num7;
						if (num9 > num4)
						{
							break;
						}
						foreach (DataRow row in productSKUs.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Columns[num8].Caption, row[0], TextCompare: false) && ((dataTable.Rows[num2][num8] == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][num8]))))
							{
								dataTable.Rows[num2][num8] = 0;
							}
						}
						num8++;
					}
					dataTable.AcceptChanges();
					num2++;
				}
				dataTable.AcceptChanges();
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyDetailGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void TabPgPurchaseOrder_Click(object sender, EventArgs e)
	{
	}

	private void rdoCustomTemp_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void txtOtherExpense_TextChanged(object sender, EventArgs e)
	{
	}

	private void ddlbarcodes_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void GroupBox2_Enter(object sender, EventArgs e)
	{
	}

	private void Label8_Click(object sender, EventArgs e)
	{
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
			mDIParent.ShowForm(MyProject.Forms.frmPurchaseReturnMatrix);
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

	private void btnpoMatarix_Click(object sender, EventArgs e)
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
