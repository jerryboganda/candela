using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml;
using Candela.HOWebService;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmFindSSBErrors : Form, IGeneral
{
	private enum EnumGridSearchedSales
	{
		SelectChkBox,
		InvoiceNo,
		SaleID,
		SaleDate,
		NTAmount,
		ShopID
	}

	private enum EnumGrdSearchedSTRs
	{
		SelectChkBox,
		STRID,
		MasterID,
		STRNumber,
		STRStatus,
		IssueDate,
		DispatchStatus,
		DispatchDate,
		DispatchShopID,
		DispatchShop,
		ReceiveStatus,
		ReceiveDate,
		ReceiveShop,
		ReceiveShopID,
		DispatchShopBit,
		ReceiveShopBit
	}

	private enum EnumGridAccountingTransactions
	{
		SelectChkBox,
		AccountRecordID,
		TransactionDate,
		Amount,
		ShopID
	}

	private enum EnumGridPOS
	{
		SelectChkBox,
		POSCashManagementID,
		ShopID,
		ShopClosingID,
		POSCode,
		POSDate,
		CashSubmitted,
		ClosingCash,
		Isclosed,
		NetSales,
		Opening,
		OpeningTime,
		CashSkimmed,
		CashReceived,
		CashDifference,
		UserID,
		Exchange_Rate
	}

	public enum EnumProductCompletion
	{
		Tablename,
		ShopCount,
		ServerCount,
		Difference,
		Check
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnSearchSales")]
	private Button _btnSearchSales;

	[AccessedThroughProperty("btnCreateDataogSale")]
	private Button _btnCreateDataogSale;

	[AccessedThroughProperty("GrdSales")]
	private GridEX _GrdSales;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("InvoiceNo")]
	private Label _InvoiceNo;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("DateRange")]
	private Label _DateRange;

	[AccessedThroughProperty("txtInvoiceNoFrom")]
	private TextBox _txtInvoiceNoFrom;

	[AccessedThroughProperty("txtInvoiceNoTo")]
	private TextBox _txtInvoiceNoTo;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("GridEX2")]
	private GridEX _GridEX2;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("tabShopSTRUtility")]
	private TabPage _tabShopSTRUtility;

	[AccessedThroughProperty("btnCreateSTRLog")]
	private Button _btnCreateSTRLog;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("btnSearchSTRs")]
	private Button _btnSearchSTRs;

	[AccessedThroughProperty("dtpStrFrom")]
	private DateTimePicker _dtpStrFrom;

	[AccessedThroughProperty("GrdSearchedSTRs")]
	private GridEX _GrdSearchedSTRs;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TabAccountingTransactionUtility")]
	private TabPage _TabAccountingTransactionUtility;

	[AccessedThroughProperty("btnSearchAT")]
	private Button _btnSearchAT;

	[AccessedThroughProperty("btnCreateDatalogAC")]
	private Button _btnCreateDatalogAC;

	[AccessedThroughProperty("GrdAT")]
	private GridEX _GrdAT;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("dtpToDateAC")]
	private DateTimePicker _dtpToDateAC;

	[AccessedThroughProperty("dtpFromDateAC")]
	private DateTimePicker _dtpFromDateAC;

	[AccessedThroughProperty("TabSalesTransferUtiltiy")]
	private TabPage _TabSalesTransferUtiltiy;

	[AccessedThroughProperty("btnSalesSearch")]
	private Button _btnSalesSearch;

	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[AccessedThroughProperty("btnDataLogCreate")]
	private Button _btnDataLogCreate;

	[AccessedThroughProperty("dtpDateFrom")]
	private DateTimePicker _dtpDateFrom;

	[AccessedThroughProperty("grdSearchedSales")]
	private GridEX _grdSearchedSales;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("dtpDateTo")]
	private DateTimePicker _dtpDateTo;

	[AccessedThroughProperty("lblInvoiceNo")]
	private Label _lblInvoiceNo;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TabProductCompletionUtility")]
	private TabPage _TabProductCompletionUtility;

	[AccessedThroughProperty("RichTextBox1")]
	private RichTextBox _RichTextBox1;

	[AccessedThroughProperty("btnProductComplete")]
	private Button _btnProductComplete;

	[AccessedThroughProperty("btnConnectToServer")]
	private Button _btnConnectToServer;

	[AccessedThroughProperty("GrdProductCompletion")]
	private GridEX _GrdProductCompletion;

	[AccessedThroughProperty("TabPgServiceRelatedIssues")]
	private TabPage _TabPgServiceRelatedIssues;

	[AccessedThroughProperty("PnlReport")]
	private Panel _PnlReport;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtErrMessage")]
	private TextBox _txtErrMessage;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("btnResolve")]
	private Button _btnResolve;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("txtServiceSQL")]
	private TextBox _txtServiceSQL;

	[AccessedThroughProperty("BtnCheckIssue")]
	private Button _BtnCheckIssue;

	[AccessedThroughProperty("txtDataId")]
	private TextBox _txtDataId;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("LstShopsForService")]
	private ListBox _LstShopsForService;

	[AccessedThroughProperty("TabPgStrIssueSolution")]
	private TabPage _TabPgStrIssueSolution;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rdoReceivedSTR")]
	private RadioButton _rdoReceivedSTR;

	[AccessedThroughProperty("rdoDispatchedSTR")]
	private RadioButton _rdoDispatchedSTR;

	[AccessedThroughProperty("chkInsertDatalog")]
	private CheckBox _chkInsertDatalog;

	[AccessedThroughProperty("BtnCreateDataLog")]
	private Button _BtnCreateDataLog;

	[AccessedThroughProperty("GRPStrinformation")]
	private GroupBox _GRPStrinformation;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("dtpfromStr")]
	private DateTimePicker _dtpfromStr;

	[AccessedThroughProperty("GrdStrs")]
	private GridEX _GrdStrs;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("tab")]
	private TabControl _tab;

	[AccessedThroughProperty("dtpStrTo")]
	private DateTimePicker _dtpStrTo;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TableNameComboBox")]
	private ComboBox _TableNameComboBox;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtWhere")]
	private TextBox _txtWhere;

	[AccessedThroughProperty("btnShowRecord")]
	private Button _btnShowRecord;

	[AccessedThroughProperty("DeleteFromTable")]
	private Button _DeleteFromTable;

	[AccessedThroughProperty("DeleteFromDataLog")]
	private Button _DeleteFromDataLog;

	[AccessedThroughProperty("grdRecords")]
	private GridEX _grdRecords;

	[AccessedThroughProperty("txtWhereClause")]
	private TextBox _txtWhereClause;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("btnUpdateDataLog")]
	private Button _btnUpdateDataLog;

	[AccessedThroughProperty("tabPOSUtility")]
	private TabPage _tabPOSUtility;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DTPFromShopClosing")]
	private DateTimePicker _DTPFromShopClosing;

	[AccessedThroughProperty("DTPToShopClosing")]
	private DateTimePicker _DTPToShopClosing;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("BtnShopClosing")]
	private Button _BtnShopClosing;

	[AccessedThroughProperty("GridPOS")]
	private GridEX _GridPOS;

	[AccessedThroughProperty("BtnPOSCreateDatalog")]
	private Button _BtnPOSCreateDatalog;

	[AccessedThroughProperty("btnOpenSTR")]
	private Button _btnOpenSTR;

	[AccessedThroughProperty("TabProductDataLog")]
	private TabPage _TabProductDataLog;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnDataLog")]
	private Button _btnDataLog;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private Product objProduct;

	private ProductPrice objProductPrice;

	private int intSelectedCount;

	private DataTable dtSizes;

	private List<ProductAssembly> objProductAssembly;

	private DataTable dtAssembly;

	private string Application_Path;

	private List<string> lst1;

	private string path;

	public ImageList gobjMyImageListForOperationBar;

	public Dictionary<string, string> listOfConfigurationTables;

	private int ssbErrorID;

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
			EventHandler value2 = btnClear2_Click;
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
			_btnNew = value;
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

	internal virtual Button btnSearchSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnSearchSales = value;
		}
	}

	internal virtual Button btnCreateDataogSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreateDataogSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnCreateDataogSale = value;
		}
	}

	internal virtual GridEX GrdSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdSales = value;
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

	internal virtual Label InvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _InvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_InvoiceNo = value;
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

	internal virtual Label DateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateRange = value;
		}
	}

	internal virtual TextBox txtInvoiceNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNoFrom = value;
		}
	}

	internal virtual TextBox txtInvoiceNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNoTo = value;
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

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual GridEX GridEX2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX2 = value;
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

	internal virtual TabPage tabShopSTRUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabShopSTRUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabShopSTRUtility = value;
		}
	}

	internal virtual Button btnCreateSTRLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreateSTRLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreateSTRLog_Click;
			if (_btnCreateSTRLog != null)
			{
				_btnCreateSTRLog.Click -= value2;
			}
			_btnCreateSTRLog = value;
			if (_btnCreateSTRLog != null)
			{
				_btnCreateSTRLog.Click += value2;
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

	internal virtual Button btnSearchSTRs
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchSTRs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchSTRs_Click;
			if (_btnSearchSTRs != null)
			{
				_btnSearchSTRs.Click -= value2;
			}
			_btnSearchSTRs = value;
			if (_btnSearchSTRs != null)
			{
				_btnSearchSTRs.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpStrFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStrFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStrFrom = value;
		}
	}

	internal virtual GridEX GrdSearchedSTRs
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdSearchedSTRs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdSearchedSTRs = value;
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

	internal virtual TabPage TabAccountingTransactionUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAccountingTransactionUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAccountingTransactionUtility = value;
		}
	}

	internal virtual Button btnSearchAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchAT_Click;
			if (_btnSearchAT != null)
			{
				_btnSearchAT.Click -= value2;
			}
			_btnSearchAT = value;
			if (_btnSearchAT != null)
			{
				_btnSearchAT.Click += value2;
			}
		}
	}

	internal virtual Button btnCreateDatalogAC
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreateDatalogAC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreateDatalogAC_Click;
			if (_btnCreateDatalogAC != null)
			{
				_btnCreateDatalogAC.Click -= value2;
			}
			_btnCreateDatalogAC = value;
			if (_btnCreateDatalogAC != null)
			{
				_btnCreateDatalogAC.Click += value2;
			}
		}
	}

	internal virtual GridEX GrdAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdAT = value;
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

	internal virtual DateTimePicker dtpToDateAC
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDateAC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDateAC = value;
		}
	}

	internal virtual DateTimePicker dtpFromDateAC
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDateAC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDateAC = value;
		}
	}

	internal virtual TabPage TabSalesTransferUtiltiy
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSalesTransferUtiltiy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabSalesTransferUtiltiy_Click;
			if (_TabSalesTransferUtiltiy != null)
			{
				_TabSalesTransferUtiltiy.Click -= value2;
			}
			_TabSalesTransferUtiltiy = value;
			if (_TabSalesTransferUtiltiy != null)
			{
				_TabSalesTransferUtiltiy.Click += value2;
			}
		}
	}

	internal virtual Button btnSalesSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSalesSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSalesSearch_Click;
			if (_btnSalesSearch != null)
			{
				_btnSalesSearch.Click -= value2;
			}
			_btnSalesSearch = value;
			if (_btnSalesSearch != null)
			{
				_btnSalesSearch.Click += value2;
			}
		}
	}

	internal virtual Label lblDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateRange = value;
		}
	}

	internal virtual Button btnDataLogCreate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDataLogCreate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDataLogCreate_Click;
			if (_btnDataLogCreate != null)
			{
				_btnDataLogCreate.Click -= value2;
			}
			_btnDataLogCreate = value;
			if (_btnDataLogCreate != null)
			{
				_btnDataLogCreate.Click += value2;
			}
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

	internal virtual GridEX grdSearchedSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearchedSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearchedSales = value;
		}
	}

	internal virtual TextBox txtInvoiceTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceTo = value;
		}
	}

	internal virtual TextBox txtInvoiceFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceFrom = value;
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

	internal virtual Label lblInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceNo = value;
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

	internal virtual TabPage TabProductCompletionUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductCompletionUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductCompletionUtility = value;
		}
	}

	internal virtual RichTextBox RichTextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RichTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RichTextBox1 = value;
		}
	}

	internal virtual Button btnProductComplete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductComplete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductComplete_Click;
			if (_btnProductComplete != null)
			{
				_btnProductComplete.Click -= value2;
			}
			_btnProductComplete = value;
			if (_btnProductComplete != null)
			{
				_btnProductComplete.Click += value2;
			}
		}
	}

	internal virtual Button btnConnectToServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConnectToServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConnectToServer_Click;
			if (_btnConnectToServer != null)
			{
				_btnConnectToServer.Click -= value2;
			}
			_btnConnectToServer = value;
			if (_btnConnectToServer != null)
			{
				_btnConnectToServer.Click += value2;
			}
		}
	}

	internal virtual GridEX GrdProductCompletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdProductCompletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdProductCompletion = value;
		}
	}

	internal virtual TabPage TabPgServiceRelatedIssues
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgServiceRelatedIssues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgServiceRelatedIssues = value;
		}
	}

	internal virtual Panel PnlReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _PnlReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PnlReport = value;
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

	internal virtual TextBox txtErrMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtErrMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtErrMessage = value;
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

	internal virtual Button btnResolve
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResolve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResolve_Click;
			if (_btnResolve != null)
			{
				_btnResolve.Click -= value2;
			}
			_btnResolve = value;
			if (_btnResolve != null)
			{
				_btnResolve.Click += value2;
			}
		}
	}

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox txtServiceSQL
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServiceSQL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServiceSQL = value;
		}
	}

	internal virtual Button BtnCheckIssue
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCheckIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCheckIssue_Click;
			if (_BtnCheckIssue != null)
			{
				_BtnCheckIssue.Click -= value2;
			}
			_BtnCheckIssue = value;
			if (_BtnCheckIssue != null)
			{
				_BtnCheckIssue.Click += value2;
			}
		}
	}

	internal virtual TextBox txtDataId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDataId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtFilenos_KeyPress;
			if (_txtDataId != null)
			{
				_txtDataId.KeyPress -= value2;
			}
			_txtDataId = value;
			if (_txtDataId != null)
			{
				_txtDataId.KeyPress += value2;
			}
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

	internal virtual ListBox LstShopsForService
	{
		[DebuggerNonUserCode]
		get
		{
			return _LstShopsForService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LstShopsForService = value;
		}
	}

	internal virtual TabPage TabPgStrIssueSolution
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgStrIssueSolution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgStrIssueSolution = value;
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

	internal virtual RadioButton rdoReceivedSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReceivedSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoReceivedSTR = value;
		}
	}

	internal virtual RadioButton rdoDispatchedSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDispatchedSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDispatchedSTR = value;
		}
	}

	internal virtual CheckBox chkInsertDatalog
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInsertDatalog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInsertDatalog = value;
		}
	}

	internal virtual Button BtnCreateDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCreateDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCreateDataLog_Click;
			if (_BtnCreateDataLog != null)
			{
				_BtnCreateDataLog.Click -= value2;
			}
			_BtnCreateDataLog = value;
			if (_BtnCreateDataLog != null)
			{
				_BtnCreateDataLog.Click += value2;
			}
		}
	}

	internal virtual GroupBox GRPStrinformation
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRPStrinformation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRPStrinformation = value;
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

	internal virtual DateTimePicker dtpfromStr
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpfromStr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpfromStr = value;
		}
	}

	internal virtual GridEX GrdStrs
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdStrs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdStrs = value;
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

	internal virtual TabControl tab
	{
		[DebuggerNonUserCode]
		get
		{
			return _tab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tab_SelectedIndexChanged;
			if (_tab != null)
			{
				_tab.SelectedIndexChanged -= value2;
			}
			_tab = value;
			if (_tab != null)
			{
				_tab.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpStrTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStrTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DateTimePicker3_ValueChanged;
			if (_dtpStrTo != null)
			{
				_dtpStrTo.ValueChanged -= value2;
			}
			_dtpStrTo = value;
			if (_dtpStrTo != null)
			{
				_dtpStrTo.ValueChanged += value2;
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

	internal virtual ComboBox TableNameComboBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableNameComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TableNameComboBox_SelectedIndexChanged;
			if (_TableNameComboBox != null)
			{
				_TableNameComboBox.SelectedIndexChanged -= value2;
			}
			_TableNameComboBox = value;
			if (_TableNameComboBox != null)
			{
				_TableNameComboBox.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtWhere
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWhere;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPrimaryKey_TextChanged;
			KeyPressEventHandler value3 = txtPrimaryKey_KeyPress;
			if (_txtWhere != null)
			{
				_txtWhere.TextChanged -= value2;
				_txtWhere.KeyPress -= value3;
			}
			_txtWhere = value;
			if (_txtWhere != null)
			{
				_txtWhere.TextChanged += value2;
				_txtWhere.KeyPress += value3;
			}
		}
	}

	internal virtual Button btnShowRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowRecord_Click;
			if (_btnShowRecord != null)
			{
				_btnShowRecord.Click -= value2;
			}
			_btnShowRecord = value;
			if (_btnShowRecord != null)
			{
				_btnShowRecord.Click += value2;
			}
		}
	}

	internal virtual Button DeleteFromTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeleteFromTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DeleteFromTable_Click;
			if (_DeleteFromTable != null)
			{
				_DeleteFromTable.Click -= value2;
			}
			_DeleteFromTable = value;
			if (_DeleteFromTable != null)
			{
				_DeleteFromTable.Click += value2;
			}
		}
	}

	internal virtual Button DeleteFromDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeleteFromDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DeleteFromDataLog_Click;
			if (_DeleteFromDataLog != null)
			{
				_DeleteFromDataLog.Click -= value2;
			}
			_DeleteFromDataLog = value;
			if (_DeleteFromDataLog != null)
			{
				_DeleteFromDataLog.Click += value2;
			}
		}
	}

	internal virtual GridEX grdRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdRecords = value;
		}
	}

	internal virtual TextBox txtWhereClause
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWhereClause;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWhereClause = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Button btnUpdateDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateDataLog_Click;
			if (_btnUpdateDataLog != null)
			{
				_btnUpdateDataLog.Click -= value2;
			}
			_btnUpdateDataLog = value;
			if (_btnUpdateDataLog != null)
			{
				_btnUpdateDataLog.Click += value2;
			}
		}
	}

	internal virtual TabPage tabPOSUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPOSUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPOSUtility = value;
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

	internal virtual DateTimePicker DTPFromShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFromShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFromShopClosing = value;
		}
	}

	internal virtual DateTimePicker DTPToShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPToShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPToShopClosing = value;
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

	internal virtual Button BtnShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnShopClosing_Click;
			if (_BtnShopClosing != null)
			{
				_BtnShopClosing.Click -= value2;
			}
			_BtnShopClosing = value;
			if (_BtnShopClosing != null)
			{
				_BtnShopClosing.Click += value2;
			}
		}
	}

	internal virtual GridEX GridPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridPOS = value;
		}
	}

	internal virtual Button BtnPOSCreateDatalog
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnPOSCreateDatalog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_BtnPOSCreateDatalog != null)
			{
				_BtnPOSCreateDatalog.Click -= value2;
			}
			_BtnPOSCreateDatalog = value;
			if (_BtnPOSCreateDatalog != null)
			{
				_BtnPOSCreateDatalog.Click += value2;
			}
		}
	}

	internal virtual Button btnOpenSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOpenSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOpenSTR_Click;
			if (_btnOpenSTR != null)
			{
				_btnOpenSTR.Click -= value2;
			}
			_btnOpenSTR = value;
			if (_btnOpenSTR != null)
			{
				_btnOpenSTR.Click += value2;
			}
		}
	}

	internal virtual TabPage TabProductDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductDataLog = value;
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

	internal virtual Button btnDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDataLog_Click;
			if (_btnDataLog != null)
			{
				_btnDataLog.Click -= value2;
			}
			_btnDataLog = value;
			if (_btnDataLog != null)
			{
				_btnDataLog.Click += value2;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlProductCode1 = value;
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

	public frmFindSSBErrors()
	{
		base.KeyDown += frmFindSSBErrors_KeyDown;
		base.Load += frmFindSSBErrors_Load;
		__ENCAddToList(this);
		dtAssembly = new DataTable();
		Application_Path = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."));
		lst1 = new List<string>();
		path = "";
		listOfConfigurationTables = new Dictionary<string, string>();
		ssbErrorID = 0;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new Janus.Windows.GridEX.GridEXLayout();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.lblTitle = new System.Windows.Forms.Label();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnSearchSales = new System.Windows.Forms.Button();
		this.btnCreateDataogSale = new System.Windows.Forms.Button();
		this.GrdSales = new Janus.Windows.GridEX.GridEX();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.InvoiceNo = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.DateRange = new System.Windows.Forms.Label();
		this.txtInvoiceNoFrom = new System.Windows.Forms.TextBox();
		this.txtInvoiceNoTo = new System.Windows.Forms.TextBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Button4 = new System.Windows.Forms.Button();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.GridEX2 = new Janus.Windows.GridEX.GridEX();
		this.Label15 = new System.Windows.Forms.Label();
		this.tabShopSTRUtility = new System.Windows.Forms.TabPage();
		this.btnOpenSTR = new System.Windows.Forms.Button();
		this.btnCreateSTRLog = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.dtpStrTo = new System.Windows.Forms.DateTimePicker();
		this.Label18 = new System.Windows.Forms.Label();
		this.btnSearchSTRs = new System.Windows.Forms.Button();
		this.dtpStrFrom = new System.Windows.Forms.DateTimePicker();
		this.GrdSearchedSTRs = new Janus.Windows.GridEX.GridEX();
		this.Label12 = new System.Windows.Forms.Label();
		this.TabAccountingTransactionUtility = new System.Windows.Forms.TabPage();
		this.btnSearchAT = new System.Windows.Forms.Button();
		this.btnCreateDatalogAC = new System.Windows.Forms.Button();
		this.GrdAT = new Janus.Windows.GridEX.GridEX();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.dtpToDateAC = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDateAC = new System.Windows.Forms.DateTimePicker();
		this.TabSalesTransferUtiltiy = new System.Windows.Forms.TabPage();
		this.btnSalesSearch = new System.Windows.Forms.Button();
		this.lblDateRange = new System.Windows.Forms.Label();
		this.btnDataLogCreate = new System.Windows.Forms.Button();
		this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
		this.grdSearchedSales = new Janus.Windows.GridEX.GridEX();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
		this.lblInvoiceNo = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.TabProductCompletionUtility = new System.Windows.Forms.TabPage();
		this.RichTextBox1 = new System.Windows.Forms.RichTextBox();
		this.btnProductComplete = new System.Windows.Forms.Button();
		this.btnConnectToServer = new System.Windows.Forms.Button();
		this.GrdProductCompletion = new Janus.Windows.GridEX.GridEX();
		this.TabPgServiceRelatedIssues = new System.Windows.Forms.TabPage();
		this.PnlReport = new System.Windows.Forms.Panel();
		this.btnUpdateDataLog = new System.Windows.Forms.Button();
		this.txtWhereClause = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.grdRecords = new Janus.Windows.GridEX.GridEX();
		this.DeleteFromTable = new System.Windows.Forms.Button();
		this.DeleteFromDataLog = new System.Windows.Forms.Button();
		this.btnShowRecord = new System.Windows.Forms.Button();
		this.txtWhere = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.TableNameComboBox = new System.Windows.Forms.ComboBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtErrMessage = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.btnResolve = new System.Windows.Forms.Button();
		this.Label7 = new System.Windows.Forms.Label();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.txtServiceSQL = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.BtnCheckIssue = new System.Windows.Forms.Button();
		this.txtDataId = new System.Windows.Forms.TextBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.LstShopsForService = new System.Windows.Forms.ListBox();
		this.TabPgStrIssueSolution = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rdoReceivedSTR = new System.Windows.Forms.RadioButton();
		this.rdoDispatchedSTR = new System.Windows.Forms.RadioButton();
		this.chkInsertDatalog = new System.Windows.Forms.CheckBox();
		this.BtnCreateDataLog = new System.Windows.Forms.Button();
		this.GRPStrinformation = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.dtpfromStr = new System.Windows.Forms.DateTimePicker();
		this.GrdStrs = new Janus.Windows.GridEX.GridEX();
		this.Label6 = new System.Windows.Forms.Label();
		this.tab = new System.Windows.Forms.TabControl();
		this.tabPOSUtility = new System.Windows.Forms.TabPage();
		this.BtnPOSCreateDatalog = new System.Windows.Forms.Button();
		this.GridPOS = new Janus.Windows.GridEX.GridEX();
		this.BtnShopClosing = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.DTPFromShopClosing = new System.Windows.Forms.DateTimePicker();
		this.DTPToShopClosing = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabProductDataLog = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnDataLog = new System.Windows.Forms.Button();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSales).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).BeginInit();
		this.tabShopSTRUtility.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSearchedSTRs).BeginInit();
		this.TabAccountingTransactionUtility.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdAT).BeginInit();
		this.TabSalesTransferUtiltiy.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearchedSales).BeginInit();
		this.TabProductCompletionUtility.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdProductCompletion).BeginInit();
		this.TabPgServiceRelatedIssues.SuspendLayout();
		this.PnlReport.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRecords).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.TabPgStrIssueSolution.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GRPStrinformation.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdStrs).BeginInit();
		this.tab.SuspendLayout();
		this.tabPOSUtility.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridPOS).BeginInit();
		this.TabProductDataLog.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(460, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 21;
		this.lblTitle.Text = "Troubleshoot Data Synchronization";
		System.Windows.Forms.Button button = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button2 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button3.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button4 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button5.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button6 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button7.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button8 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button9.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button10 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.btnExit);
		this.Panel2.Controls.Add(this.btnFirst);
		this.Panel2.Controls.Add(this.btnCancel);
		this.Panel2.Controls.Add(this.btnPrevious);
		this.Panel2.Controls.Add(this.btnDelete);
		this.Panel2.Controls.Add(this.btnNext);
		this.Panel2.Controls.Add(this.btnUpdate);
		this.Panel2.Controls.Add(this.btnLast);
		this.Panel2.Controls.Add(this.btnSave);
		this.Panel2.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(3, 542);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel3 = this.Panel2;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel2.TabIndex = 19;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button21 = this.btnSearchSales;
		location = new System.Drawing.Point(434, 77);
		button21.Location = location;
		this.btnSearchSales.Name = "btnSearchSales";
		System.Windows.Forms.Button button22 = this.btnSearchSales;
		size = new System.Drawing.Size(75, 23);
		button22.Size = size;
		this.btnSearchSales.TabIndex = 33;
		this.btnSearchSales.Text = "Search";
		this.btnSearchSales.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCreateDataogSale;
		location = new System.Drawing.Point(779, 406);
		button23.Location = location;
		this.btnCreateDataogSale.Name = "btnCreateDataogSale";
		System.Windows.Forms.Button button24 = this.btnCreateDataogSale;
		size = new System.Drawing.Size(87, 23);
		button24.Size = size;
		this.btnCreateDataogSale.TabIndex = 32;
		this.btnCreateDataogSale.Text = "Create Dataog";
		this.btnCreateDataogSale.UseVisualStyleBackColor = true;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GrdSales.DesignTimeLayout = gridEXLayout;
		this.GrdSales.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.GrdSales.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.None;
		this.GrdSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdSales = this.GrdSales;
		location = new System.Drawing.Point(0, 115);
		grdSales.Location = location;
		this.GrdSales.Name = "GrdSales";
		Janus.Windows.GridEX.GridEX grdSales2 = this.GrdSales;
		size = new System.Drawing.Size(891, 268);
		grdSales2.Size = size;
		this.GrdSales.TabIndex = 30;
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(261, 30);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 29;
		this.InvoiceNo.AutoSize = true;
		System.Windows.Forms.Label invoiceNo = this.InvoiceNo;
		location = new System.Drawing.Point(21, 78);
		invoiceNo.Location = location;
		this.InvoiceNo.Name = "InvoiceNo";
		System.Windows.Forms.Label invoiceNo2 = this.InvoiceNo;
		size = new System.Drawing.Size(59, 13);
		invoiceNo2.Size = size;
		this.InvoiceNo.TabIndex = 28;
		this.InvoiceNo.Text = "Invoice No";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label10;
		location = new System.Drawing.Point(229, 82);
		label3.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label4 = this.Label10;
		size = new System.Drawing.Size(16, 13);
		label4.Size = size;
		this.Label10.TabIndex = 27;
		this.Label10.Text = "to";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label11;
		location = new System.Drawing.Point(229, 36);
		label5.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label6 = this.Label11;
		size = new System.Drawing.Size(16, 13);
		label6.Size = size;
		this.Label11.TabIndex = 26;
		this.Label11.Text = "to";
		this.DateRange.AutoSize = true;
		System.Windows.Forms.Label dateRange = this.DateRange;
		location = new System.Drawing.Point(21, 35);
		dateRange.Location = location;
		this.DateRange.Name = "DateRange";
		System.Windows.Forms.Label dateRange2 = this.DateRange;
		size = new System.Drawing.Size(65, 13);
		dateRange2.Size = size;
		this.DateRange.TabIndex = 25;
		this.DateRange.Text = "Date Range";
		System.Windows.Forms.TextBox textBox = this.txtInvoiceNoFrom;
		location = new System.Drawing.Point(101, 75);
		textBox.Location = location;
		this.txtInvoiceNoFrom.Name = "txtInvoiceNoFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceNoFrom;
		size = new System.Drawing.Size(110, 20);
		textBox2.Size = size;
		this.txtInvoiceNoFrom.TabIndex = 24;
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceNoTo;
		location = new System.Drawing.Point(261, 75);
		textBox3.Location = location;
		this.txtInvoiceNoTo.Name = "txtInvoiceNoTo";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceNoTo;
		size = new System.Drawing.Size(110, 20);
		textBox4.Size = size;
		this.txtInvoiceNoTo.TabIndex = 23;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(101, 29);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 22;
		System.Windows.Forms.Button button25 = this.Button4;
		location = new System.Drawing.Point(835, 40);
		button25.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button26 = this.Button4;
		size = new System.Drawing.Size(124, 23);
		button26.Size = size;
		this.Button4.TabIndex = 12;
		this.Button4.Text = "Check STR";
		this.Button4.UseVisualStyleBackColor = true;
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.DateTimePicker2;
		location = new System.Drawing.Point(131, 36);
		dateTimePicker5.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.DateTimePicker2;
		size = new System.Drawing.Size(158, 20);
		dateTimePicker6.Size = size;
		this.DateTimePicker2.TabIndex = 10;
		this.GridEX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX2;
		location = new System.Drawing.Point(22, 68);
		gridEX.Location = location;
		this.GridEX2.Name = "GridEX2";
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX2;
		size = new System.Drawing.Size(937, 318);
		gridEX2.Size = size;
		this.GridEX2.TabIndex = 9;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label15;
		location = new System.Drawing.Point(42, 41);
		label7.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label8 = this.Label15;
		size = new System.Drawing.Size(78, 16);
		label8.Size = size;
		this.Label15.TabIndex = 10;
		this.Label15.Text = "Select Date";
		this.tabShopSTRUtility.Controls.Add(this.btnOpenSTR);
		this.tabShopSTRUtility.Controls.Add(this.btnCreateSTRLog);
		this.tabShopSTRUtility.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage = this.tabShopSTRUtility;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabShopSTRUtility.Name = "tabShopSTRUtility";
		System.Windows.Forms.TabPage tabPage2 = this.tabShopSTRUtility;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabShopSTRUtility;
		size = new System.Drawing.Size(1020, 474);
		tabPage3.Size = size;
		this.tabShopSTRUtility.TabIndex = 9;
		this.tabShopSTRUtility.Text = "STR Status Update Utility";
		this.tabShopSTRUtility.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnOpenSTR;
		location = new System.Drawing.Point(720, 421);
		button27.Location = location;
		this.btnOpenSTR.Name = "btnOpenSTR";
		System.Windows.Forms.Button button28 = this.btnOpenSTR;
		size = new System.Drawing.Size(114, 46);
		button28.Size = size;
		this.btnOpenSTR.TabIndex = 22;
		this.btnOpenSTR.Text = "Open STR";
		this.btnOpenSTR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnCreateSTRLog;
		location = new System.Drawing.Point(879, 422);
		button29.Location = location;
		this.btnCreateSTRLog.Name = "btnCreateSTRLog";
		System.Windows.Forms.Button button30 = this.btnCreateSTRLog;
		size = new System.Drawing.Size(114, 46);
		button30.Size = size;
		this.btnCreateSTRLog.TabIndex = 21;
		this.btnCreateSTRLog.Text = "Create DataLog";
		this.btnCreateSTRLog.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.dtpStrTo);
		this.GroupBox6.Controls.Add(this.Label18);
		this.GroupBox6.Controls.Add(this.btnSearchSTRs);
		this.GroupBox6.Controls.Add(this.dtpStrFrom);
		this.GroupBox6.Controls.Add(this.GrdSearchedSTRs);
		this.GroupBox6.Controls.Add(this.Label12);
		this.GroupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(17, 15);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(976, 400);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 18;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "STR Information";
		this.dtpStrTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStrTo;
		location = new System.Drawing.Point(351, 35);
		dateTimePicker7.Location = location;
		this.dtpStrTo.Name = "dtpStrTo";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStrTo;
		size = new System.Drawing.Size(158, 22);
		dateTimePicker8.Size = size;
		this.dtpStrTo.TabIndex = 14;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label18;
		location = new System.Drawing.Point(310, 36);
		label9.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label10 = this.Label18;
		size = new System.Drawing.Size(19, 16);
		label10.Size = size;
		this.Label18.TabIndex = 13;
		this.Label18.Text = "to";
		System.Windows.Forms.Button button31 = this.btnSearchSTRs;
		location = new System.Drawing.Point(544, 33);
		button31.Location = location;
		this.btnSearchSTRs.Name = "btnSearchSTRs";
		System.Windows.Forms.Button button32 = this.btnSearchSTRs;
		size = new System.Drawing.Size(79, 23);
		button32.Size = size;
		this.btnSearchSTRs.TabIndex = 12;
		this.btnSearchSTRs.Text = "Search";
		this.btnSearchSTRs.UseVisualStyleBackColor = true;
		this.dtpStrFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpStrFrom;
		location = new System.Drawing.Point(131, 36);
		dateTimePicker9.Location = location;
		this.dtpStrFrom.Name = "dtpStrFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpStrFrom;
		size = new System.Drawing.Size(158, 22);
		dateTimePicker10.Size = size;
		this.dtpStrFrom.TabIndex = 10;
		this.GrdSearchedSTRs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdSearchedSTRs = this.GrdSearchedSTRs;
		location = new System.Drawing.Point(22, 68);
		grdSearchedSTRs.Location = location;
		this.GrdSearchedSTRs.Name = "GrdSearchedSTRs";
		Janus.Windows.GridEX.GridEX grdSearchedSTRs2 = this.GrdSearchedSTRs;
		size = new System.Drawing.Size(937, 318);
		grdSearchedSTRs2.Size = size;
		this.GrdSearchedSTRs.TabIndex = 9;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(42, 41);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(78, 16);
		label12.Size = size;
		this.Label12.TabIndex = 10;
		this.Label12.Text = "Select Date";
		this.TabAccountingTransactionUtility.Controls.Add(this.btnSearchAT);
		this.TabAccountingTransactionUtility.Controls.Add(this.btnCreateDatalogAC);
		this.TabAccountingTransactionUtility.Controls.Add(this.GrdAT);
		this.TabAccountingTransactionUtility.Controls.Add(this.Label16);
		this.TabAccountingTransactionUtility.Controls.Add(this.Label17);
		this.TabAccountingTransactionUtility.Controls.Add(this.dtpToDateAC);
		this.TabAccountingTransactionUtility.Controls.Add(this.dtpFromDateAC);
		System.Windows.Forms.TabPage tabAccountingTransactionUtility = this.TabAccountingTransactionUtility;
		location = new System.Drawing.Point(4, 22);
		tabAccountingTransactionUtility.Location = location;
		this.TabAccountingTransactionUtility.Name = "TabAccountingTransactionUtility";
		System.Windows.Forms.TabPage tabAccountingTransactionUtility2 = this.TabAccountingTransactionUtility;
		margin = new System.Windows.Forms.Padding(3);
		tabAccountingTransactionUtility2.Padding = margin;
		System.Windows.Forms.TabPage tabAccountingTransactionUtility3 = this.TabAccountingTransactionUtility;
		size = new System.Drawing.Size(1020, 474);
		tabAccountingTransactionUtility3.Size = size;
		this.TabAccountingTransactionUtility.TabIndex = 7;
		this.TabAccountingTransactionUtility.Text = "Accounting Transaction Utility";
		this.TabAccountingTransactionUtility.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnSearchAT;
		location = new System.Drawing.Point(469, 29);
		button33.Location = location;
		this.btnSearchAT.Name = "btnSearchAT";
		System.Windows.Forms.Button button34 = this.btnSearchAT;
		size = new System.Drawing.Size(75, 23);
		button34.Size = size;
		this.btnSearchAT.TabIndex = 41;
		this.btnSearchAT.Text = "Search";
		this.btnSearchAT.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnCreateDatalogAC;
		location = new System.Drawing.Point(902, 402);
		button35.Location = location;
		this.btnCreateDatalogAC.Name = "btnCreateDatalogAC";
		System.Windows.Forms.Button button36 = this.btnCreateDatalogAC;
		size = new System.Drawing.Size(99, 23);
		button36.Size = size;
		this.btnCreateDatalogAC.TabIndex = 40;
		this.btnCreateDatalogAC.Text = "Create Datalog";
		this.btnCreateDatalogAC.UseVisualStyleBackColor = true;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GrdAT.DesignTimeLayout = gridEXLayout2;
		this.GrdAT.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.GrdAT.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.None;
		this.GrdAT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		Janus.Windows.GridEX.GridEX grdAT = this.GrdAT;
		location = new System.Drawing.Point(-1, 70);
		grdAT.Location = location;
		this.GrdAT.Name = "GrdAT";
		Janus.Windows.GridEX.GridEX grdAT2 = this.GrdAT;
		size = new System.Drawing.Size(1015, 306);
		grdAT2.Size = size;
		this.GrdAT.TabIndex = 39;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label16;
		location = new System.Drawing.Point(261, 34);
		label13.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label14 = this.Label16;
		size = new System.Drawing.Size(16, 13);
		label14.Size = size;
		this.Label16.TabIndex = 38;
		this.Label16.Text = "to";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label17;
		location = new System.Drawing.Point(32, 33);
		label15.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label16 = this.Label17;
		size = new System.Drawing.Size(65, 13);
		label16.Size = size;
		this.Label17.TabIndex = 37;
		this.Label17.Text = "Date Range";
		this.dtpToDateAC.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDateAC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpToDateAC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpToDateAC;
		location = new System.Drawing.Point(293, 28);
		dateTimePicker11.Location = location;
		this.dtpToDateAC.Name = "dtpToDateAC";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpToDateAC;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker12.Size = size;
		this.dtpToDateAC.TabIndex = 36;
		this.dtpFromDateAC.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDateAC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpFromDateAC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpFromDateAC;
		location = new System.Drawing.Point(129, 27);
		dateTimePicker13.Location = location;
		this.dtpFromDateAC.Name = "dtpFromDateAC";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpFromDateAC;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker14.Size = size;
		this.dtpFromDateAC.TabIndex = 35;
		this.TabSalesTransferUtiltiy.Controls.Add(this.btnSalesSearch);
		this.TabSalesTransferUtiltiy.Controls.Add(this.lblDateRange);
		this.TabSalesTransferUtiltiy.Controls.Add(this.btnDataLogCreate);
		this.TabSalesTransferUtiltiy.Controls.Add(this.dtpDateFrom);
		this.TabSalesTransferUtiltiy.Controls.Add(this.grdSearchedSales);
		this.TabSalesTransferUtiltiy.Controls.Add(this.txtInvoiceTo);
		this.TabSalesTransferUtiltiy.Controls.Add(this.txtInvoiceFrom);
		this.TabSalesTransferUtiltiy.Controls.Add(this.dtpDateTo);
		this.TabSalesTransferUtiltiy.Controls.Add(this.lblInvoiceNo);
		this.TabSalesTransferUtiltiy.Controls.Add(this.Label14);
		this.TabSalesTransferUtiltiy.Controls.Add(this.Label13);
		System.Windows.Forms.TabPage tabSalesTransferUtiltiy = this.TabSalesTransferUtiltiy;
		location = new System.Drawing.Point(4, 22);
		tabSalesTransferUtiltiy.Location = location;
		this.TabSalesTransferUtiltiy.Name = "TabSalesTransferUtiltiy";
		System.Windows.Forms.TabPage tabSalesTransferUtiltiy2 = this.TabSalesTransferUtiltiy;
		margin = new System.Windows.Forms.Padding(3);
		tabSalesTransferUtiltiy2.Padding = margin;
		System.Windows.Forms.TabPage tabSalesTransferUtiltiy3 = this.TabSalesTransferUtiltiy;
		size = new System.Drawing.Size(1020, 474);
		tabSalesTransferUtiltiy3.Size = size;
		this.TabSalesTransferUtiltiy.TabIndex = 6;
		this.TabSalesTransferUtiltiy.Text = "Sales Transfer Utiltiy";
		this.TabSalesTransferUtiltiy.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnSalesSearch;
		location = new System.Drawing.Point(435, 67);
		button37.Location = location;
		this.btnSalesSearch.Name = "btnSalesSearch";
		System.Windows.Forms.Button button38 = this.btnSalesSearch;
		size = new System.Drawing.Size(77, 23);
		button38.Size = size;
		this.btnSalesSearch.TabIndex = 44;
		this.btnSalesSearch.Text = "Search";
		this.btnSalesSearch.UseVisualStyleBackColor = true;
		this.lblDateRange.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblDateRange;
		location = new System.Drawing.Point(22, 25);
		label17.Location = location;
		this.lblDateRange.Name = "lblDateRange";
		System.Windows.Forms.Label label18 = this.lblDateRange;
		size = new System.Drawing.Size(65, 13);
		label18.Size = size;
		this.lblDateRange.TabIndex = 37;
		this.lblDateRange.Text = "Date Range";
		System.Windows.Forms.Button button39 = this.btnDataLogCreate;
		location = new System.Drawing.Point(902, 407);
		button39.Location = location;
		this.btnDataLogCreate.Name = "btnDataLogCreate";
		System.Windows.Forms.Button button40 = this.btnDataLogCreate;
		size = new System.Drawing.Size(89, 23);
		button40.Size = size;
		this.btnDataLogCreate.TabIndex = 43;
		this.btnDataLogCreate.Text = "Create Dataog";
		this.btnDataLogCreate.UseVisualStyleBackColor = true;
		this.dtpDateFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpDateFrom;
		location = new System.Drawing.Point(102, 19);
		dateTimePicker15.Location = location;
		this.dtpDateFrom.Name = "dtpDateFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpDateFrom;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker16.Size = size;
		this.dtpDateFrom.TabIndex = 34;
		gridEXLayout3.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdSearchedSales.DesignTimeLayout = gridEXLayout3;
		this.grdSearchedSales.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdSearchedSales.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.None;
		this.grdSearchedSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSearchedSales;
		location = new System.Drawing.Point(1, 105);
		gridEX3.Location = location;
		this.grdSearchedSales.Name = "grdSearchedSales";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSearchedSales;
		size = new System.Drawing.Size(1008, 268);
		gridEX4.Size = size;
		this.grdSearchedSales.TabIndex = 42;
		System.Windows.Forms.TextBox textBox5 = this.txtInvoiceTo;
		location = new System.Drawing.Point(262, 65);
		textBox5.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox6 = this.txtInvoiceTo;
		size = new System.Drawing.Size(112, 20);
		textBox6.Size = size;
		this.txtInvoiceTo.TabIndex = 35;
		this.txtInvoiceFrom.AcceptsReturn = true;
		System.Windows.Forms.TextBox textBox7 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(102, 65);
		textBox7.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(112, 20);
		textBox8.Size = size;
		this.txtInvoiceFrom.TabIndex = 36;
		this.dtpDateTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker17 = this.dtpDateTo;
		location = new System.Drawing.Point(262, 20);
		dateTimePicker17.Location = location;
		this.dtpDateTo.Name = "dtpDateTo";
		System.Windows.Forms.DateTimePicker dateTimePicker18 = this.dtpDateTo;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker18.Size = size;
		this.dtpDateTo.TabIndex = 41;
		this.lblInvoiceNo.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblInvoiceNo;
		location = new System.Drawing.Point(22, 68);
		label19.Location = location;
		this.lblInvoiceNo.Name = "lblInvoiceNo";
		System.Windows.Forms.Label label20 = this.lblInvoiceNo;
		size = new System.Drawing.Size(59, 13);
		label20.Size = size;
		this.lblInvoiceNo.TabIndex = 40;
		this.lblInvoiceNo.Text = "Invoice No";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label14;
		location = new System.Drawing.Point(230, 26);
		label21.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label22 = this.Label14;
		size = new System.Drawing.Size(16, 13);
		label22.Size = size;
		this.Label14.TabIndex = 38;
		this.Label14.Text = "to";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label13;
		location = new System.Drawing.Point(230, 72);
		label23.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(16, 13);
		label24.Size = size;
		this.Label13.TabIndex = 39;
		this.Label13.Text = "to";
		this.TabProductCompletionUtility.Controls.Add(this.RichTextBox1);
		this.TabProductCompletionUtility.Controls.Add(this.btnProductComplete);
		this.TabProductCompletionUtility.Controls.Add(this.btnConnectToServer);
		this.TabProductCompletionUtility.Controls.Add(this.GrdProductCompletion);
		System.Windows.Forms.TabPage tabProductCompletionUtility = this.TabProductCompletionUtility;
		location = new System.Drawing.Point(4, 22);
		tabProductCompletionUtility.Location = location;
		this.TabProductCompletionUtility.Name = "TabProductCompletionUtility";
		System.Windows.Forms.TabPage tabProductCompletionUtility2 = this.TabProductCompletionUtility;
		size = new System.Drawing.Size(1020, 474);
		tabProductCompletionUtility2.Size = size;
		this.TabProductCompletionUtility.TabIndex = 5;
		this.TabProductCompletionUtility.Text = "Data Completion Utility";
		this.TabProductCompletionUtility.UseVisualStyleBackColor = true;
		this.RichTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RichTextBox1.ForeColor = System.Drawing.Color.Maroon;
		System.Windows.Forms.RichTextBox richTextBox = this.RichTextBox1;
		location = new System.Drawing.Point(771, 15);
		richTextBox.Location = location;
		this.RichTextBox1.Name = "RichTextBox1";
		this.RichTextBox1.ReadOnly = true;
		System.Windows.Forms.RichTextBox richTextBox2 = this.RichTextBox1;
		size = new System.Drawing.Size(238, 256);
		richTextBox2.Size = size;
		this.RichTextBox1.TabIndex = 12;
		this.RichTextBox1.Text = "It is recommended that you have to stop all transactions regarding Product Definition";
		System.Windows.Forms.Button button41 = this.btnProductComplete;
		location = new System.Drawing.Point(593, 226);
		button41.Location = location;
		this.btnProductComplete.Name = "btnProductComplete";
		System.Windows.Forms.Button button42 = this.btnProductComplete;
		size = new System.Drawing.Size(157, 45);
		button42.Size = size;
		this.btnProductComplete.TabIndex = 11;
		this.btnProductComplete.Text = "Complete Data";
		this.btnProductComplete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.btnConnectToServer;
		location = new System.Drawing.Point(593, 15);
		button43.Location = location;
		this.btnConnectToServer.Name = "btnConnectToServer";
		System.Windows.Forms.Button button44 = this.btnConnectToServer;
		size = new System.Drawing.Size(157, 45);
		button44.Size = size;
		this.btnConnectToServer.TabIndex = 10;
		this.btnConnectToServer.Text = "Connect";
		this.btnConnectToServer.UseVisualStyleBackColor = true;
		this.GrdProductCompletion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdProductCompletion = this.GrdProductCompletion;
		location = new System.Drawing.Point(13, 15);
		grdProductCompletion.Location = location;
		this.GrdProductCompletion.Name = "GrdProductCompletion";
		Janus.Windows.GridEX.GridEX grdProductCompletion2 = this.GrdProductCompletion;
		size = new System.Drawing.Size(574, 256);
		grdProductCompletion2.Size = size;
		this.GrdProductCompletion.TabIndex = 9;
		this.TabPgServiceRelatedIssues.Controls.Add(this.PnlReport);
		this.TabPgServiceRelatedIssues.Controls.Add(this.btnGenerateReport);
		this.TabPgServiceRelatedIssues.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabPgServiceRelatedIssues = this.TabPgServiceRelatedIssues;
		location = new System.Drawing.Point(4, 22);
		tabPgServiceRelatedIssues.Location = location;
		this.TabPgServiceRelatedIssues.Name = "TabPgServiceRelatedIssues";
		System.Windows.Forms.TabPage tabPgServiceRelatedIssues2 = this.TabPgServiceRelatedIssues;
		margin = new System.Windows.Forms.Padding(3);
		tabPgServiceRelatedIssues2.Padding = margin;
		System.Windows.Forms.TabPage tabPgServiceRelatedIssues3 = this.TabPgServiceRelatedIssues;
		size = new System.Drawing.Size(1020, 474);
		tabPgServiceRelatedIssues3.Size = size;
		this.TabPgServiceRelatedIssues.TabIndex = 4;
		this.TabPgServiceRelatedIssues.Text = "Resolve Service Issues ";
		this.TabPgServiceRelatedIssues.UseVisualStyleBackColor = true;
		this.PnlReport.Controls.Add(this.btnUpdateDataLog);
		this.PnlReport.Controls.Add(this.txtWhereClause);
		this.PnlReport.Controls.Add(this.Label22);
		this.PnlReport.Controls.Add(this.grdRecords);
		this.PnlReport.Controls.Add(this.DeleteFromTable);
		this.PnlReport.Controls.Add(this.DeleteFromDataLog);
		this.PnlReport.Controls.Add(this.btnShowRecord);
		this.PnlReport.Controls.Add(this.txtWhere);
		this.PnlReport.Controls.Add(this.Label20);
		this.PnlReport.Controls.Add(this.TableNameComboBox);
		this.PnlReport.Controls.Add(this.Label19);
		this.PnlReport.Controls.Add(this.Label9);
		this.PnlReport.Controls.Add(this.txtErrMessage);
		this.PnlReport.Controls.Add(this.Label8);
		this.PnlReport.Controls.Add(this.btnResolve);
		this.PnlReport.Controls.Add(this.Label7);
		this.PnlReport.Controls.Add(this.TextBox3);
		this.PnlReport.Controls.Add(this.txtServiceSQL);
		this.PnlReport.Controls.Add(this.Label5);
		this.PnlReport.Controls.Add(this.BtnCheckIssue);
		this.PnlReport.Controls.Add(this.txtDataId);
		System.Windows.Forms.Panel pnlReport = this.PnlReport;
		location = new System.Drawing.Point(272, 86);
		pnlReport.Location = location;
		this.PnlReport.Name = "PnlReport";
		System.Windows.Forms.Panel pnlReport2 = this.PnlReport;
		size = new System.Drawing.Size(742, 377);
		pnlReport2.Size = size;
		this.PnlReport.TabIndex = 10;
		System.Windows.Forms.Button button45 = this.btnUpdateDataLog;
		location = new System.Drawing.Point(564, 117);
		button45.Location = location;
		this.btnUpdateDataLog.Name = "btnUpdateDataLog";
		System.Windows.Forms.Button button46 = this.btnUpdateDataLog;
		size = new System.Drawing.Size(156, 23);
		button46.Size = size;
		this.btnUpdateDataLog.TabIndex = 21;
		this.btnUpdateDataLog.Text = "Update Data Log";
		this.btnUpdateDataLog.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtWhereClause;
		location = new System.Drawing.Point(157, 322);
		textBox9.Location = location;
		this.txtWhereClause.Name = "txtWhereClause";
		System.Windows.Forms.TextBox textBox10 = this.txtWhereClause;
		size = new System.Drawing.Size(563, 20);
		textBox10.Size = size;
		this.txtWhereClause.TabIndex = 20;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label22;
		location = new System.Drawing.Point(15, 322);
		label25.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label26 = this.Label22;
		size = new System.Drawing.Size(74, 13);
		label26.Size = size;
		this.Label22.TabIndex = 19;
		this.Label22.Text = "Where Clause";
		this.grdRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdRecords.EmptyRows = true;
		this.grdRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdRecords.GroupByBoxVisible = false;
		this.grdRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdRecords;
		location = new System.Drawing.Point(18, 171);
		gridEX5.Location = location;
		this.grdRecords.Name = "grdRecords";
		this.grdRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdRecords;
		size = new System.Drawing.Size(702, 141);
		gridEX6.Size = size;
		this.grdRecords.TabIndex = 18;
		this.grdRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button deleteFromTable = this.DeleteFromTable;
		location = new System.Drawing.Point(477, 345);
		deleteFromTable.Location = location;
		this.DeleteFromTable.Name = "DeleteFromTable";
		System.Windows.Forms.Button deleteFromTable2 = this.DeleteFromTable;
		size = new System.Drawing.Size(181, 23);
		deleteFromTable2.Size = size;
		this.DeleteFromTable.TabIndex = 17;
		this.DeleteFromTable.Text = "Delete From Table";
		this.DeleteFromTable.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button deleteFromDataLog = this.DeleteFromDataLog;
		location = new System.Drawing.Point(219, 345);
		deleteFromDataLog.Location = location;
		this.DeleteFromDataLog.Name = "DeleteFromDataLog";
		System.Windows.Forms.Button deleteFromDataLog2 = this.DeleteFromDataLog;
		size = new System.Drawing.Size(181, 23);
		deleteFromDataLog2.Size = size;
		this.DeleteFromDataLog.TabIndex = 16;
		this.DeleteFromDataLog.Text = "Delete From Data Log";
		this.DeleteFromDataLog.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button47 = this.btnShowRecord;
		location = new System.Drawing.Point(645, 142);
		button47.Location = location;
		this.btnShowRecord.Name = "btnShowRecord";
		System.Windows.Forms.Button button48 = this.btnShowRecord;
		size = new System.Drawing.Size(75, 23);
		button48.Size = size;
		this.btnShowRecord.TabIndex = 15;
		this.btnShowRecord.Text = "Show";
		this.btnShowRecord.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtWhere;
		location = new System.Drawing.Point(410, 145);
		textBox11.Location = location;
		this.txtWhere.Name = "txtWhere";
		System.Windows.Forms.TextBox textBox12 = this.txtWhere;
		size = new System.Drawing.Size(229, 20);
		textBox12.Size = size;
		this.txtWhere.TabIndex = 12;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label20;
		location = new System.Drawing.Point(373, 148);
		label27.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label28 = this.Label20;
		size = new System.Drawing.Size(39, 13);
		label28.Size = size;
		this.Label20.TabIndex = 11;
		this.Label20.Text = "Where";
		this.TableNameComboBox.FormattingEnabled = true;
		System.Windows.Forms.ComboBox tableNameComboBox = this.TableNameComboBox;
		location = new System.Drawing.Point(157, 146);
		tableNameComboBox.Location = location;
		this.TableNameComboBox.Name = "TableNameComboBox";
		System.Windows.Forms.ComboBox tableNameComboBox2 = this.TableNameComboBox;
		size = new System.Drawing.Size(210, 21);
		tableNameComboBox2.Size = size;
		this.TableNameComboBox.TabIndex = 10;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label19;
		location = new System.Drawing.Point(15, 148);
		label29.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label30 = this.Label19;
		size = new System.Drawing.Size(65, 13);
		label30.Size = size;
		this.Label19.TabIndex = 9;
		this.Label19.Text = "Table Name";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label9;
		location = new System.Drawing.Point(15, 47);
		label31.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label32 = this.Label9;
		size = new System.Drawing.Size(79, 13);
		label32.Size = size;
		this.Label9.TabIndex = 8;
		this.Label9.Text = "SQL Statement";
		System.Windows.Forms.TextBox textBox13 = this.txtErrMessage;
		location = new System.Drawing.Point(157, 315);
		textBox13.Location = location;
		this.txtErrMessage.Multiline = true;
		this.txtErrMessage.Name = "txtErrMessage";
		this.txtErrMessage.ReadOnly = true;
		this.txtErrMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox14 = this.txtErrMessage;
		size = new System.Drawing.Size(563, 53);
		textBox14.Size = size;
		this.txtErrMessage.TabIndex = 7;
		this.txtErrMessage.Visible = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label8;
		location = new System.Drawing.Point(15, 10);
		label33.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label34 = this.Label8;
		size = new System.Drawing.Size(100, 13);
		label34.Size = size;
		this.Label8.TabIndex = 6;
		this.Label8.Text = "Enter Statement_ID";
		System.Windows.Forms.Button button49 = this.btnResolve;
		location = new System.Drawing.Point(157, 169);
		button49.Location = location;
		this.btnResolve.Name = "btnResolve";
		System.Windows.Forms.Button button50 = this.btnResolve;
		size = new System.Drawing.Size(563, 40);
		button50.Size = size;
		this.btnResolve.TabIndex = 5;
		this.btnResolve.Text = "Resolve";
		this.btnResolve.UseVisualStyleBackColor = true;
		this.btnResolve.Visible = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label7;
		location = new System.Drawing.Point(46, 313);
		label35.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label36 = this.Label7;
		size = new System.Drawing.Size(75, 13);
		label36.Size = size;
		this.Label7.TabIndex = 6;
		this.Label7.Text = "Error Message";
		this.Label7.Visible = false;
		System.Windows.Forms.TextBox textBox15 = this.TextBox3;
		location = new System.Drawing.Point(157, 215);
		textBox15.Location = location;
		this.TextBox3.Multiline = true;
		this.TextBox3.Name = "TextBox3";
		this.TextBox3.ReadOnly = true;
		this.TextBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox16 = this.TextBox3;
		size = new System.Drawing.Size(563, 80);
		textBox16.Size = size;
		this.TextBox3.TabIndex = 4;
		this.TextBox3.Visible = false;
		System.Windows.Forms.TextBox textBox17 = this.txtServiceSQL;
		location = new System.Drawing.Point(157, 32);
		textBox17.Location = location;
		this.txtServiceSQL.Multiline = true;
		this.txtServiceSQL.Name = "txtServiceSQL";
		this.txtServiceSQL.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox18 = this.txtServiceSQL;
		size = new System.Drawing.Size(563, 83);
		textBox18.Size = size;
		this.txtServiceSQL.TabIndex = 3;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label5;
		location = new System.Drawing.Point(36, 231);
		label37.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label38 = this.Label5;
		size = new System.Drawing.Size(85, 13);
		label38.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Error Description";
		this.Label5.Visible = false;
		System.Windows.Forms.Button btnCheckIssue = this.BtnCheckIssue;
		location = new System.Drawing.Point(263, 5);
		btnCheckIssue.Location = location;
		this.BtnCheckIssue.Name = "BtnCheckIssue";
		System.Windows.Forms.Button btnCheckIssue2 = this.BtnCheckIssue;
		size = new System.Drawing.Size(75, 23);
		btnCheckIssue2.Size = size;
		this.BtnCheckIssue.TabIndex = 2;
		this.BtnCheckIssue.Text = "Check";
		this.BtnCheckIssue.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox19 = this.txtDataId;
		location = new System.Drawing.Point(157, 7);
		textBox19.Location = location;
		this.txtDataId.Name = "txtDataId";
		System.Windows.Forms.TextBox textBox20 = this.txtDataId;
		size = new System.Drawing.Size(100, 20);
		textBox20.Size = size;
		this.txtDataId.TabIndex = 1;
		System.Windows.Forms.Button button51 = this.btnGenerateReport;
		location = new System.Drawing.Point(269, 35);
		button51.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button52 = this.btnGenerateReport;
		size = new System.Drawing.Size(138, 45);
		button52.Size = size;
		this.btnGenerateReport.TabIndex = 9;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.LstShopsForService);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(8, 16);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(255, 447);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "List of shops";
		this.LstShopsForService.FormattingEnabled = true;
		System.Windows.Forms.ListBox lstShopsForService = this.LstShopsForService;
		location = new System.Drawing.Point(6, 19);
		lstShopsForService.Location = location;
		this.LstShopsForService.Name = "LstShopsForService";
		this.LstShopsForService.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox lstShopsForService2 = this.LstShopsForService;
		size = new System.Drawing.Size(243, 420);
		lstShopsForService2.Size = size;
		this.LstShopsForService.TabIndex = 0;
		this.TabPgStrIssueSolution.Controls.Add(this.GroupBox3);
		this.TabPgStrIssueSolution.Controls.Add(this.chkInsertDatalog);
		this.TabPgStrIssueSolution.Controls.Add(this.BtnCreateDataLog);
		this.TabPgStrIssueSolution.Controls.Add(this.GRPStrinformation);
		System.Windows.Forms.TabPage tabPgStrIssueSolution = this.TabPgStrIssueSolution;
		location = new System.Drawing.Point(4, 22);
		tabPgStrIssueSolution.Location = location;
		this.TabPgStrIssueSolution.Name = "TabPgStrIssueSolution";
		System.Windows.Forms.TabPage tabPgStrIssueSolution2 = this.TabPgStrIssueSolution;
		margin = new System.Windows.Forms.Padding(3);
		tabPgStrIssueSolution2.Padding = margin;
		System.Windows.Forms.TabPage tabPgStrIssueSolution3 = this.TabPgStrIssueSolution;
		size = new System.Drawing.Size(1020, 474);
		tabPgStrIssueSolution3.Size = size;
		this.TabPgStrIssueSolution.TabIndex = 3;
		this.TabPgStrIssueSolution.Text = "STR Solution Utility";
		this.TabPgStrIssueSolution.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rdoReceivedSTR);
		this.GroupBox3.Controls.Add(this.rdoDispatchedSTR);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(460, 427);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(284, 40);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 14;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Create Data Log";
		this.rdoReceivedSTR.AutoSize = true;
		this.rdoReceivedSTR.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoReceivedSTR;
		location = new System.Drawing.Point(18, 16);
		radioButton.Location = location;
		this.rdoReceivedSTR.Name = "rdoReceivedSTR";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoReceivedSTR;
		size = new System.Drawing.Size(93, 17);
		radioButton2.Size = size;
		this.rdoReceivedSTR.TabIndex = 13;
		this.rdoReceivedSTR.TabStop = true;
		this.rdoReceivedSTR.Text = "Receive Shop";
		this.rdoReceivedSTR.UseVisualStyleBackColor = true;
		this.rdoDispatchedSTR.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDispatchedSTR;
		location = new System.Drawing.Point(162, 16);
		radioButton3.Location = location;
		this.rdoDispatchedSTR.Name = "rdoDispatchedSTR";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDispatchedSTR;
		size = new System.Drawing.Size(95, 17);
		radioButton4.Size = size;
		this.rdoDispatchedSTR.TabIndex = 13;
		this.rdoDispatchedSTR.Text = "Dispatch Shop";
		this.rdoDispatchedSTR.UseVisualStyleBackColor = true;
		this.chkInsertDatalog.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkInsertDatalog;
		location = new System.Drawing.Point(756, 444);
		checkBox.Location = location;
		this.chkInsertDatalog.Name = "chkInsertDatalog";
		System.Windows.Forms.CheckBox checkBox2 = this.chkInsertDatalog;
		size = new System.Drawing.Size(99, 17);
		checkBox2.Size = size;
		this.chkInsertDatalog.TabIndex = 13;
		this.chkInsertDatalog.Text = "Insert Data Log";
		this.chkInsertDatalog.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnCreateDataLog = this.BtnCreateDataLog;
		location = new System.Drawing.Point(879, 422);
		btnCreateDataLog.Location = location;
		this.BtnCreateDataLog.Name = "BtnCreateDataLog";
		System.Windows.Forms.Button btnCreateDataLog2 = this.BtnCreateDataLog;
		size = new System.Drawing.Size(114, 46);
		btnCreateDataLog2.Size = size;
		this.BtnCreateDataLog.TabIndex = 21;
		this.BtnCreateDataLog.Text = "Create DataLog";
		this.BtnCreateDataLog.UseVisualStyleBackColor = true;
		this.GRPStrinformation.Controls.Add(this.Button1);
		this.GRPStrinformation.Controls.Add(this.dtpfromStr);
		this.GRPStrinformation.Controls.Add(this.GrdStrs);
		this.GRPStrinformation.Controls.Add(this.Label6);
		this.GRPStrinformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gRPStrinformation = this.GRPStrinformation;
		location = new System.Drawing.Point(17, 16);
		gRPStrinformation.Location = location;
		this.GRPStrinformation.Name = "GRPStrinformation";
		System.Windows.Forms.GroupBox gRPStrinformation2 = this.GRPStrinformation;
		size = new System.Drawing.Size(976, 400);
		gRPStrinformation2.Size = size;
		this.GRPStrinformation.TabIndex = 18;
		this.GRPStrinformation.TabStop = false;
		this.GRPStrinformation.Text = "STR Information";
		System.Windows.Forms.Button button53 = this.Button1;
		location = new System.Drawing.Point(835, 40);
		button53.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button54 = this.Button1;
		size = new System.Drawing.Size(124, 23);
		button54.Size = size;
		this.Button1.TabIndex = 12;
		this.Button1.Text = "Check STR";
		this.Button1.UseVisualStyleBackColor = true;
		this.dtpfromStr.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker19 = this.dtpfromStr;
		location = new System.Drawing.Point(131, 36);
		dateTimePicker19.Location = location;
		this.dtpfromStr.Name = "dtpfromStr";
		System.Windows.Forms.DateTimePicker dateTimePicker20 = this.dtpfromStr;
		size = new System.Drawing.Size(158, 22);
		dateTimePicker20.Size = size;
		this.dtpfromStr.TabIndex = 10;
		this.GrdStrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdStrs = this.GrdStrs;
		location = new System.Drawing.Point(22, 68);
		grdStrs.Location = location;
		this.GrdStrs.Name = "GrdStrs";
		Janus.Windows.GridEX.GridEX grdStrs2 = this.GrdStrs;
		size = new System.Drawing.Size(937, 318);
		grdStrs2.Size = size;
		this.GrdStrs.TabIndex = 9;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label6;
		location = new System.Drawing.Point(42, 41);
		label39.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label40 = this.Label6;
		size = new System.Drawing.Size(78, 16);
		label40.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "Select Date";
		this.tab.Controls.Add(this.TabPgStrIssueSolution);
		this.tab.Controls.Add(this.TabPgServiceRelatedIssues);
		this.tab.Controls.Add(this.TabProductCompletionUtility);
		this.tab.Controls.Add(this.TabSalesTransferUtiltiy);
		this.tab.Controls.Add(this.TabAccountingTransactionUtility);
		this.tab.Controls.Add(this.tabShopSTRUtility);
		this.tab.Controls.Add(this.tabPOSUtility);
		this.tab.Controls.Add(this.TabProductDataLog);
		System.Windows.Forms.TabControl tabControl = this.tab;
		location = new System.Drawing.Point(3, 42);
		tabControl.Location = location;
		this.tab.Name = "tab";
		this.tab.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tab;
		size = new System.Drawing.Size(1028, 500);
		tabControl2.Size = size;
		this.tab.TabIndex = 19;
		this.tabPOSUtility.Controls.Add(this.BtnPOSCreateDatalog);
		this.tabPOSUtility.Controls.Add(this.GridPOS);
		this.tabPOSUtility.Controls.Add(this.BtnShopClosing);
		this.tabPOSUtility.Controls.Add(this.Label2);
		this.tabPOSUtility.Controls.Add(this.DTPFromShopClosing);
		this.tabPOSUtility.Controls.Add(this.DTPToShopClosing);
		this.tabPOSUtility.Controls.Add(this.Label1);
		System.Windows.Forms.TabPage tabPage4 = this.tabPOSUtility;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabPOSUtility.Name = "tabPOSUtility";
		System.Windows.Forms.TabPage tabPage5 = this.tabPOSUtility;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.tabPOSUtility;
		size = new System.Drawing.Size(1020, 474);
		tabPage6.Size = size;
		this.tabPOSUtility.TabIndex = 10;
		this.tabPOSUtility.Text = "POS Closing Utility";
		this.tabPOSUtility.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnPOSCreateDatalog = this.BtnPOSCreateDatalog;
		location = new System.Drawing.Point(887, 398);
		btnPOSCreateDatalog.Location = location;
		this.BtnPOSCreateDatalog.Name = "BtnPOSCreateDatalog";
		System.Windows.Forms.Button btnPOSCreateDatalog2 = this.BtnPOSCreateDatalog;
		size = new System.Drawing.Size(114, 46);
		btnPOSCreateDatalog2.Size = size;
		this.BtnPOSCreateDatalog.TabIndex = 48;
		this.BtnPOSCreateDatalog.Text = "Create Datalog";
		this.BtnPOSCreateDatalog.UseVisualStyleBackColor = true;
		this.GridPOS.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout4.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GridPOS.DesignTimeLayout = gridEXLayout4;
		this.GridPOS.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.GridPOS.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.None;
		this.GridPOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridPOS = this.GridPOS;
		location = new System.Drawing.Point(6, 83);
		gridPOS.Location = location;
		this.GridPOS.Name = "GridPOS";
		Janus.Windows.GridEX.GridEX gridPOS2 = this.GridPOS;
		size = new System.Drawing.Size(1008, 288);
		gridPOS2.Size = size;
		this.GridPOS.TabIndex = 47;
		System.Windows.Forms.Button btnShopClosing = this.BtnShopClosing;
		location = new System.Drawing.Point(399, 30);
		btnShopClosing.Location = location;
		this.BtnShopClosing.Name = "BtnShopClosing";
		System.Windows.Forms.Button btnShopClosing2 = this.BtnShopClosing;
		size = new System.Drawing.Size(77, 23);
		btnShopClosing2.Size = size;
		this.BtnShopClosing.TabIndex = 46;
		this.BtnShopClosing.Text = "Search";
		this.BtnShopClosing.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label2;
		location = new System.Drawing.Point(12, 33);
		label41.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label42 = this.Label2;
		size = new System.Drawing.Size(65, 13);
		label42.Size = size;
		this.Label2.TabIndex = 45;
		this.Label2.Text = "Date Range";
		this.DTPFromShopClosing.CustomFormat = "dd/MMM/yyyy";
		this.DTPFromShopClosing.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFromShopClosing.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dTPFromShopClosing = this.DTPFromShopClosing;
		location = new System.Drawing.Point(97, 30);
		dTPFromShopClosing.Location = location;
		this.DTPFromShopClosing.Name = "DTPFromShopClosing";
		System.Windows.Forms.DateTimePicker dTPFromShopClosing2 = this.DTPFromShopClosing;
		size = new System.Drawing.Size(112, 20);
		dTPFromShopClosing2.Size = size;
		this.DTPFromShopClosing.TabIndex = 42;
		this.DTPToShopClosing.CustomFormat = "dd/MMM/yyyy";
		this.DTPToShopClosing.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPToShopClosing.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dTPToShopClosing = this.DTPToShopClosing;
		location = new System.Drawing.Point(257, 31);
		dTPToShopClosing.Location = location;
		this.DTPToShopClosing.Name = "DTPToShopClosing";
		System.Windows.Forms.DateTimePicker dTPToShopClosing2 = this.DTPToShopClosing;
		size = new System.Drawing.Size(112, 20);
		dTPToShopClosing2.Size = size;
		this.DTPToShopClosing.TabIndex = 44;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label1;
		location = new System.Drawing.Point(225, 37);
		label43.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label44 = this.Label1;
		size = new System.Drawing.Size(16, 13);
		label44.Size = size;
		this.Label1.TabIndex = 43;
		this.Label1.Text = "to";
		this.TabProductDataLog.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabProductDataLog = this.TabProductDataLog;
		location = new System.Drawing.Point(4, 22);
		tabProductDataLog.Location = location;
		this.TabProductDataLog.Name = "TabProductDataLog";
		System.Windows.Forms.TabPage tabProductDataLog2 = this.TabProductDataLog;
		margin = new System.Windows.Forms.Padding(3);
		tabProductDataLog2.Padding = margin;
		System.Windows.Forms.TabPage tabProductDataLog3 = this.TabProductDataLog;
		size = new System.Drawing.Size(1020, 474);
		tabProductDataLog3.Size = size;
		this.TabProductDataLog.TabIndex = 11;
		this.TabProductDataLog.Text = "Product Completion Utility";
		this.TabProductDataLog.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.btnDataLog);
		this.GroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(22, 37);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(976, 400);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 19;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox2.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(39, 22);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(311, 38);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 14;
		this.GroupBox2.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label3;
		location = new System.Drawing.Point(11, 16);
		label45.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label46 = this.Label3;
		size = new System.Drawing.Size(90, 16);
		label46.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Product Code";
		System.Windows.Forms.Button button55 = this.btnDataLog;
		location = new System.Drawing.Point(376, 31);
		button55.Location = location;
		this.btnDataLog.Name = "btnDataLog";
		System.Windows.Forms.Button button56 = this.btnDataLog;
		size = new System.Drawing.Size(112, 29);
		button56.Size = size;
		this.btnDataLog.TabIndex = 12;
		this.btnDataLog.Text = "Create DataLog";
		this.btnDataLog.UseVisualStyleBackColor = true;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = true;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(111, 12);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = true;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(163, 22);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 1;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 598);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.tab);
		this.KeyPreview = true;
		this.Name = "frmFindSSBErrors";
		this.Text = "Troubleshoot Data Synchronization";
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdSales).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).EndInit();
		this.tabShopSTRUtility.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSearchedSTRs).EndInit();
		this.TabAccountingTransactionUtility.ResumeLayout(false);
		this.TabAccountingTransactionUtility.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdAT).EndInit();
		this.TabSalesTransferUtiltiy.ResumeLayout(false);
		this.TabSalesTransferUtiltiy.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearchedSales).EndInit();
		this.TabProductCompletionUtility.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdProductCompletion).EndInit();
		this.TabPgServiceRelatedIssues.ResumeLayout(false);
		this.PnlReport.ResumeLayout(false);
		this.PnlReport.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRecords).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.TabPgStrIssueSolution.ResumeLayout(false);
		this.TabPgStrIssueSolution.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GRPStrinformation.ResumeLayout(false);
		this.GRPStrinformation.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdStrs).EndInit();
		this.tab.ResumeLayout(false);
		this.tabPOSUtility.ResumeLayout(false);
		this.tabPOSUtility.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridPOS).EndInit();
		this.TabProductDataLog.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void cleared()
	{
		lst1.Clear();
		Refresh();
	}

	public void LoadFileXML(string shop, string file)
	{
		try
		{
			string text = Application_Path + "\\Datalogfiles\\" + shop + "\\Received\\";
			if (!Directory.Exists(text))
			{
				text = Application_Path + "\\Datalogfiles\\HO\\Received\\";
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text + file + ".xml");
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/root/MsgBody");
			foreach (XmlNode item in xmlNodeList)
			{
				object innerText = item.ChildNodes.Item(0).InnerText;
				object innerText2 = item.ChildNodes.Item(1).InnerText;
				object innerText3 = item.ChildNodes.Item(2).InnerText;
				lst1.Add(Conversions.ToString(innerText3));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.Write(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnClear2_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(tab.SelectedTab.Name, TabPgServiceRelatedIssues.Name, TextCompare: false) != 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServiceSQL.Text, string.Empty, TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDataId.Text, string.Empty, TextCompare: false) == 0 || 1 == 0)
			{
				return;
			}
			uiCtrlLogin uiCtrlLogin2 = new uiCtrlLogin();
			uiCtrlLogin2.ShowDialog();
			if (uiCtrlLogin2.DialogResult != DialogResult.OK)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlLogin2.txtPwd.Text, "lumensoft2003", TextCompare: false) == 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					DeleteSSBErrorStatus(Conversions.ToInteger(txtDataId.Text));
					txtDataId.Text = string.Empty;
					txtServiceSQL.Text = string.Empty;
				}
			}
			else
			{
				uiCtrlLogin2.Close();
				ModUtlGlobalFunctions.ShowErrorMessage("Incorrect password");
				btnDelete.PerformClick();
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

	public byte[] CompressByte(byte[] byteSource)
	{
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
		gZipStream.Write(byteSource, 0, byteSource.Length);
		gZipStream.Dispose();
		memoryStream.Position = 0L;
		byte[] array = new byte[checked((int)memoryStream.Length + 1)];
		memoryStream.Read(array, 0, array.Length);
		memoryStream.Dispose();
		return array;
	}

	public void compress(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		try
		{
			try
			{
				if (File.Exists(path + ".zip"))
				{
					File.Delete(path + ".zip");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			byte[] byteSource = File.ReadAllBytes(path);
			byte[] bytes = CompressByte(byteSource);
			File.WriteAllBytes(path + ".zip", bytes);
			Interaction.MsgBox("File compressed successfully and placed in destination folder", MsgBoxStyle.OkOnly, "Compression");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Interaction.MsgBox("Compression failed. Reason: " + ex4.ToString());
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ProductCompletion", TextCompare: false) == 0)
			{
				GrdProductCompletion.RootTable.Columns[0].TextAlignment = TextAlignment.Near;
				GrdProductCompletion.RootTable.Columns[1].HeaderAlignment = TextAlignment.Center;
				GrdProductCompletion.RootTable.Columns[2].HeaderAlignment = TextAlignment.Center;
				GrdProductCompletion.RootTable.Columns[3].HeaderAlignment = TextAlignment.Center;
				GrdProductCompletion.RootTable.Columns[4].HeaderAlignment = TextAlignment.Center;
				GrdProductCompletion.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
				GrdProductCompletion.RootTable.Columns[0].EditType = EditType.NoEdit;
				GrdProductCompletion.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdProductCompletion.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdProductCompletion.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdProductCompletion.RootTable.Columns[4].ActAsSelector = true;
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ResolveServiceIssues", TextCompare: false) != 0)
				{
					return;
				}
				foreach (GridEXColumn column in grdRecords.RootTable.Columns)
				{
					column.FormatString = "";
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdRecords.Name, grdRecords);
			}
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
			TableNameComboBox.DataSource = GetTableNames();
			TableNameComboBox.AutoCompleteMode = AutoCompleteMode.Suggest;
			TableNameComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
			TableNameComboBox.DisplayMember = "Table Name";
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
		{
			BtnCreateDataLog.Enabled = true;
			return true;
		}
		BtnCreateDataLog.Enabled = false;
		return false;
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
			btnFirst.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(tab.SelectedTab.Name, TabPgServiceRelatedIssues.Name, TextCompare: false) == 0)
			{
				btnDelete.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Show", TextCompare: false) == 0)
				{
					txtWhere.Text = string.Empty;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "DeleteFromTable", TextCompare: false) == 0)
				{
					grdRecords.DataSource = null;
					txtWhereClause.Text = string.Empty;
				}
				else
				{
					txtDataId.Text = string.Empty;
					txtServiceSQL.Text = string.Empty;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.Write(ex2.ToString());
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public DataTable GetTableNames()
	{
		try
		{
			string strSql = "select name as [Table Name] from sys.tables order by name asc";
			return new DAL.DALReports().GetDataTable(strSql);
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void frmFindSSBErrors_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
				if (btnDelete.Enabled)
				{
					btnClear2_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
				if (btnExit.Enabled)
				{
					Close();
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			string text = "";
			text = "SELECT shop_id, shop_code,shop_name FROM tblDefShops   where IsReplecatedShop = 1 and closing_date is null ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "NotHO", TextCompare: false) == 0)
			{
				text = text + "and shop_id =  " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			LstShopsForService.DisplayMember = "shop_name";
			LstShopsForService.ValueMember = "shop_id";
			LstShopsForService.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	private void frmFindSSBErrors_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("3")) & !ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				tab.TabPages.Remove(TabProductCompletionUtility);
				tab.TabPages.Remove(TabSalesTransferUtiltiy);
				tab.TabPages.Remove(tabPOSUtility);
				tab.TabPages.Remove(tabShopSTRUtility);
			}
			else if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3")) & ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				tab.TabPages.Remove(TabPgStrIssueSolution);
				tab.TabPages.Remove(TabProductDataLog);
			}
			if (IsValidate())
			{
				GetAllRecords();
			}
			else
			{
				GetAllRecords("NotHO");
			}
			dtpfromStr.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			ReSetControls();
			listOfConfigurationTables.Add("tbldefproducts", "Product_id");
			listOfConfigurationTables.Add("tblproductitem", "Product_item_id");
			listOfConfigurationTables.Add("tbldefproductprice", "Product_price_id");
			listOfConfigurationTables.Add("tbldefsizes", "Size_id");
			listOfConfigurationTables.Add("tblDefCombinitions", "Combinition_id");
			listOfConfigurationTables.Add("tbldeflineitems", "line_item_id");
			listOfConfigurationTables.Add("tbldefproductAlternateBarcode", "Alternatebarcode_id");
			listOfConfigurationTables.Add("tblSecurityFormControl", "ControlID");
			listOfConfigurationTables.Add("tblSecurityUser", "User_id");
			listOfConfigurationTables.Add("tblSecurityForm", "FORM_ID");
			listOfConfigurationTables.Add("tblDefDiscounts", "discount_id");
			listOfConfigurationTables.Add("tblDefDiscountShops", "discount_shop_id");
			listOfConfigurationTables.Add("tblDefDiscountProducts", "discount_product_id");
			listOfConfigurationTables.Add("tblDefDiscountProductsTier", "tier_id");
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
			{
				btnConnectToServer.Enabled = false;
				btnProductComplete.Enabled = false;
			}
			else
			{
				btnConnectToServer.Enabled = true;
				btnProductComplete.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public int GETShopId(string shopname)
	{
		int result = default(int);
		try
		{
			object obj = "select shop_id from tblDefShops where shop_name='" + shopname + "'";
			DataTable dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
			int num = 0;
			if (dataTable != null)
			{
				num = Conversions.ToInteger(dataTable.Rows[0][0].ToString());
				result = num;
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

	public int CheckStatus(DataTable dt)
	{
		int result = default(int);
		try
		{
			if (dt == null)
			{
				result = 0;
				return result;
			}
			if (dt.Rows.Count > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(dt.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
				{
					result = 0;
					return result;
				}
				result = 1;
				return result;
			}
			result = 1;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void txtFilenos_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
	}

	private void tab_SelectedIndexChanged(object sender, EventArgs e)
	{
		ReSetControls();
	}

	private void BtnCreateDataLog_Click(object sender, EventArgs e)
	{
		try
		{
			object left = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to create data log for this STR number?", MessageBoxDefaultButton.Button1);
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			int num = 0;
			GridEXRow[] checkedRows = GrdStrs.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (new DAL.strBeforeGeneration().AddDAtaLogForSelectedStrNumber(Conversions.ToString(gridEXRow.Cells["STR ID"].Value), Conversions.ToInteger(gridEXRow.Cells["Dispatch Shop ID"].Value), Conversions.ToInteger(gridEXRow.Cells["Receive Shop ID"].Value), Conversions.ToBoolean(gridEXRow.Cells["Dispatch Shop Bit"].Value), Conversions.ToBoolean(gridEXRow.Cells["Receive Shop bit"].Value), Conversions.ToInteger(gridEXRow.Cells["Master ID"].Value), rdoDispatchedSTR.Checked, chkInsertDatalog.Checked))
				{
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				MessageBox.Show("Data log for the selected shop is created for the given STR number.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Please try again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void GetListOfStrs()
	{
		try
		{
			string strSql = " SELECT   '' as [Check] , tblStrs.str_id as [STR ID], tblStrs.str_master_id as [Master ID], tblStrs.str_number as  [STR Number], tblStrs.str_status as  [STR Status], tblStrs.issue_date as [Issue Date], tblStrs.dispatch_status as [Dispatch Status] , tblStrs.dispatch_date as [Dispatch Date],  tblStrs.dispatch_shop_id as [Dispatch Shop ID], tblDefShops.shop_name as [Dispatch Shop], tblStrs.receive_status as [Receive Status], tblStrs.receive_date as [Receive Date], tblDefShops_1.shop_name AS [Receive Shop],   tblStrs.receive_shop_id as [Receive Shop ID] , tblDefShops.IsReplecatedShop AS [Dispatch Shop Bit], tblDefShops_1.IsReplecatedShop AS [Receive Shop bit]  FROM         tblDefShops AS tblDefShops_1 INNER JOIN  tblStrs ON tblDefShops_1.shop_id = tblStrs.receive_shop_id INNER JOIN  tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id  where tblStrs.Issue_date >= '" + dtpfromStr.Value.ToString("d") + "'  ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				GrdStrs.DataSource = dataTable;
				GrdStrs.RetrieveStructure();
				GrdStrs.RootTable.Columns[0].TextAlignment = TextAlignment.Center;
				GrdStrs.RootTable.Columns[1].HeaderAlignment = TextAlignment.Center;
				GrdStrs.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
				GrdStrs.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[4].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[5].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[6].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[7].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[8].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[9].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[10].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[11].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[12].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[13].EditType = EditType.NoEdit;
				GrdStrs.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[5].FilterEditType = FilterEditType.Combo;
				GrdStrs.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[7].FilterEditType = FilterEditType.Combo;
				GrdStrs.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[10].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[11].FilterEditType = FilterEditType.Combo;
				GrdStrs.RootTable.Columns[12].FilterEditType = FilterEditType.TextBox;
				GrdStrs.RootTable.Columns[1].FormatString = "";
				GrdStrs.RootTable.Columns[2].FormatString = "";
				GrdStrs.RootTable.Columns[3].FormatString = "";
				GrdStrs.RootTable.Columns[4].FormatString = "";
				GrdStrs.RootTable.Columns[5].FormatString = "d";
				GrdStrs.RootTable.Columns[6].FormatString = "";
				GrdStrs.RootTable.Columns[7].FormatString = "d";
				GrdStrs.RootTable.Columns[8].FormatString = "";
				GrdStrs.RootTable.Columns[9].FormatString = "";
				GrdStrs.RootTable.Columns[10].FormatString = "";
				GrdStrs.RootTable.Columns[11].FormatString = "d";
				GrdStrs.RootTable.Columns[12].FormatString = "";
				GrdStrs.RootTable.Columns[13].FormatString = "";
				GrdStrs.RootTable.Columns[14].FormatString = "";
				GrdStrs.RootTable.Columns[15].FormatString = "";
				GrdStrs.RootTable.Columns[1].Visible = false;
				GrdStrs.RootTable.Columns[2].Visible = false;
				GrdStrs.RootTable.Columns[8].Visible = false;
				GrdStrs.RootTable.Columns[13].Visible = false;
				GrdStrs.RootTable.Columns[14].Visible = false;
				GrdStrs.RootTable.Columns[15].Visible = false;
				GrdStrs.RootTable.Columns[0].ActAsSelector = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			GetListOfStrs();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			GetServiceErrorrecord();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetServiceErrorrecord()
	{
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select top(1) ErrMsg , ErrDescription , SSB_Error_LogID  from tblssb_errorlog where shopid = ", LstShopsForService.SelectedValue), " and  ConversationHandler is null order by  timestamp desc  "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				txtErrMessage.Text = dataTable.Rows[0][0].ToString();
				ssbErrorID = Conversions.ToInteger(dataTable.Rows[0][2].ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetServiceErrorrecordFromDatalog(int dataid)
	{
		try
		{
			string strSql = "Select [sql_statement] from  [tblDataLogReceivedForExecution] where [pk_id] =    " + Conversions.ToString(dataid);
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			int num = 0;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				txtServiceSQL.Text = dataTable.Rows[0][0].ToString();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void BtnCheckIssue_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDataId.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("Please enter a valid Data ID.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				GetServiceErrorrecordFromDatalog(Conversions.ToInteger(txtDataId.Text));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnResolve_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServiceSQL.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("You can not insert empty string in data log. Please enter a valid String", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDataId.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("Please enter a valid Data ID.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			object left = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update data log ?", MessageBoxDefaultButton.Button1);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				UpdateSSbErrorStatus(ssbErrorID, txtServiceSQL.Text, Conversions.ToInteger(txtDataId.Text));
				ServiceClear();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ServiceClear()
	{
		try
		{
			txtServiceSQL.Text = "";
			txtDataId.Text = "";
			txtErrMessage.Text = "";
			ssbErrorID = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UpdateSSbErrorStatus(int ssbErrorID, string SqlQuery, int DataId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE [tblDataLogReceivedForExecution]  SET  sql_statement =  '" + SqlQuery.ToString().Replace("'", "''") + "'  where [pk_id] = " + Conversions.ToString(DataId);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			text = string.Empty;
			text = "UPDATE tblssb_errorlog  SET ConversationHandler = 'Solved' where SSB_Error_LogID =   " + Conversions.ToString(ssbErrorID);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void DeleteSSBErrorStatus(int DataId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "Delete from [tblDataLogReceivedForExecution] where [pk_id] = " + Conversions.ToString(DataId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void FillGrdProductCompletion()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Table Name", typeof(string));
				dataTable.Columns.Add("Shop Count", typeof(int));
				dataTable.Columns.Add("Server Count", typeof(int));
				dataTable.Columns.Add("Difference", typeof(int));
				dataTable.Columns.Add("Exist", typeof(bool));
				using (Service service = new Service())
				{
					foreach (string key in listOfConfigurationTables.Keys)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = key.ToString();
						dataRow[1] = GetCountOfTable(key.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						int num = (int)service.GetTableRecordCount(key.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						dataRow[2] = num;
						dataRow[3] = num - GetCountOfTable(key.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						dataRow[4] = true;
						dataTable.Rows.Add(dataRow);
					}
				}
				GrdProductCompletion.DataSource = dataTable;
				GrdProductCompletion.RetrieveStructure();
				ApplyGridSettings("ProductCompletion");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public int GetCountOfTable(string TableName, int ShopID)
	{
		int num = 0;
		DataTable dataTable = new DataTable();
		int result = default(int);
		try
		{
			string strSql = TableName switch
			{
				"tblDefDiscountShops" => "select Count(*) from " + TableName + " where shop_id = " + Conversions.ToString(ShopID), 
				"tblDefDiscountProducts" => "select Count(*) from " + TableName + " inner join tblDefDiscountShops on tblDefDiscountShops.discount_id = tblDefDiscountProducts.discount_id where shop_id = " + Conversions.ToString(ShopID), 
				"tblDefDiscountProductsTier" => "select Count(*) from " + TableName + " inner join tblDefDiscountShops on tblDefDiscountShops.discount_id = tbldefdiscountProductsTier.discount_id where shop_id = " + Conversions.ToString(ShopID), 
				_ => "select Count(*) from " + TableName, 
			};
			dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable != null)
			{
				num = checked((int)Math.Round(Conversion.Val(dataTable.Rows[0][0].ToString())));
			}
			result = num;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnConnectToServer_Click(object sender, EventArgs e)
	{
		try
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnConnectToServer.Text, "Connect", TextCompare: false) == 0)
				{
					btnConnectToServer.Enabled = false;
					try
					{
						Cursor = Cursors.WaitCursor;
						Service service = new Service();
						service.HelloWorld();
						btnConnectToServer.Text = "Disconnect";
						btnProductComplete.Enabled = true;
						FillGrdProductCompletion();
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
					finally
					{
						Cursor = Cursors.Default;
						btnConnectToServer.Enabled = true;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnConnectToServer.Text, "Disconnect", TextCompare: false) == 0)
				{
					btnConnectToServer.Text = "Connect";
					btnProductComplete.Enabled = false;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Cursor = Cursors.Default;
				Interaction.MsgBox(ex4.Message, MsgBoxStyle.Critical, "Error");
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	public bool IsPendingDataSync()
	{
		DataTable dataTable = new DataTable();
		bool result = default(bool);
		try
		{
			string strSql = "SELECT     pk_id                      FROM    tblDataLogReceivedForExecution                      WHERE     (  pk_id NOT IN                                               (SELECT     DataLogId                                                 FROM          tblDataLogReceivedForExecutionStatus))";
			dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string GetMissingIdsAtshop(string TableName, string ColumnName, string ServerIds)
	{
		string text = string.Empty;
		DataTable dataTable = new DataTable();
		string result = default(string);
		try
		{
			string strSql = "select " + ColumnName + " from " + TableName + " where  " + ColumnName + " in ( " + ServerIds + "  ) order by  " + ColumnName + "  desc   ";
			dataTable = new DAL.DALReports().GetDataTable(strSql);
			string[] array = ServerIds.Split(',');
			if (dataTable != null)
			{
				int count = dataTable.Rows.Count;
				if (count == 0)
				{
					result = ServerIds;
					return result;
				}
				if (array.Length == count)
				{
					result = "";
					return result;
				}
				int num = 0;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string filterExpression = ColumnName + " =  " + text2.ToString();
					string sort = ColumnName + " DESC";
					DataRow[] array3 = dataTable.Select(filterExpression, sort);
					if (array3.Length == 0)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0, "", text + " , "), text2.ToString()));
					}
				}
			}
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void InsertMissingEntries(DataTable dt, string tableName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.KeepIdentity, sqlTransaction))
			{
				foreach (DataColumn column in dt.Columns)
				{
					sqlBulkCopy.ColumnMappings.Add("[" + column.Caption.ToString() + "]", "[" + column.Caption.ToString() + "]");
				}
				sqlBulkCopy.DestinationTableName = tableName;
				sqlBulkCopy.WriteToServer(dt);
			}
			sqlTransaction.Commit();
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
			sqlConnection.Close();
		}
	}

	private void btnProductComplete_Click(object sender, EventArgs e)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				btnProductComplete.Enabled = false;
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Completing Product");
				frmProgressBar_Dynamic2.Show();
				string text = "";
				frmProgressBar_Dynamic2.PB.Maximum = 1;
				GridEXRow[] checkedRows = GrdProductCompletion.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (Conversion.Val(gridEXRow.Cells[2].Value.ToString().Trim()) != Conversion.Val(gridEXRow.Cells[1].Value.ToString().Trim()))
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString(), "", TextCompare: false) == 0, "", "" + text + ", "), "'"), gridEXRow.Cells[0].Value.ToString().Trim()), "'"));
						frmProgressBar_Dynamic2.PB.Maximum = frmProgressBar_Dynamic2.PB.Maximum + 2;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					return;
				}
				using (Service service = new Service())
				{
					if (IsPendingDataSync())
					{
						MessageBox.Show("Please sync the data first.");
						return;
					}
					if (!service.IsValidateForMissingRecords(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text))
					{
						MessageBox.Show("Please sync the data first.");
						return;
					}
					GridEXRow[] checkedRows2 = GrdProductCompletion.GetCheckedRows();
					foreach (GridEXRow gridEXRow2 in checkedRows2)
					{
						int num = 0;
						num = (int)Math.Round(Conversion.Val(gridEXRow2.Cells[3].Value.ToString().Trim()));
						frmProgressBar_Dynamic2.lblStatus.Text = gridEXRow2.Cells[0].Value.ToString().Trim();
						Application.DoEvents();
						if (num == 0)
						{
							continue;
						}
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
						int num2 = (int)Math.Round(Math.Ceiling(Conversion.Val(gridEXRow2.Cells[2].Value.ToString().Trim()) / 250.0));
						int num3 = 1;
						string empty = string.Empty;
						string empty2 = string.Empty;
						int num4 = 0;
						string empty3 = string.Empty;
						int num5 = num2 + 1;
						num3 = 1;
						while (true)
						{
							int num6 = num3;
							int num7 = num5;
							if (num6 > num7)
							{
								break;
							}
							empty3 = "";
							int num8 = 0;
							listOfConfigurationTables.TryGetValue(gridEXRow2.Cells[0].Value.ToString().Trim(), out empty3);
							empty = service.GetCommaSepratedIds(num4, gridEXRow2.Cells[0].Value.ToString().Trim(), empty3, 250, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
							num4 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: false) == 0) ? (num4 - 250) : ((int)Math.Round(Conversion.Val(empty.Substring(empty.LastIndexOf(",") + 1)))));
							frmProgressBar_Dynamic2.lblStatus.Text = "Getting Information from Server regaurding " + gridEXRow2.Cells[0].Value.ToString().Trim();
							Application.DoEvents();
							empty2 = GetMissingIdsAtshop(gridEXRow2.Cells[0].Value.ToString().Trim(), empty3, empty);
							frmProgressBar_Dynamic2.lblStatus.Text = "Checking Missing data at shop ";
							Application.DoEvents();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.ToString().Trim(), "", TextCompare: false) != 0)
							{
								frmProgressBar_Dynamic2.lblStatus.Text = "Inserting Missing data at shop ";
								Application.DoEvents();
								DataTable missingRecords = service.GetMissingRecords(gridEXRow2.Cells[0].Value.ToString().Trim(), empty3, empty2);
								num8 = missingRecords.Rows.Count;
								InsertMissingEntries(missingRecords, gridEXRow2.Cells[0].Value.ToString().Trim());
								if (num8 == num)
								{
									break;
								}
								if (num8 < num)
								{
									num -= num8;
								}
							}
							num3++;
						}
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
					}
				}
				UpdateGrid();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				frmProgressBar_Dynamic2?.Close();
				btnProductComplete.Enabled = true;
			}
		}
	}

	public void UpdateGrid()
	{
		try
		{
			DataTable dataTable = (DataTable)GrdProductCompletion.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				row[1] = GetCountOfTable(row[0].ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				row[3] = Conversion.Val(row[2].ToString()) - Conversion.Val(row[1].ToString());
			}
			GrdProductCompletion.DataSource = dataTable;
			GrdProductCompletion.RetrieveStructure();
			ApplyGridSettings("ProductCompletion");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void TabSalesTransferUtiltiy_Click(object sender, EventArgs e)
	{
	}

	private void btnSearchAT_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = "select '' as [Select], account_record_id, transaction_date, amount, shop_id from tblaccounttransactions where transaction_date between '" + dtpFromDateAC.Value.ToString("yyyy-MM-dd") + " 00:00:01' and '" + dtpToDateAC.Value.ToString("yyyy-MM-dd") + " 23:59:59'";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				GrdAT.DataSource = dataTable;
				GrdAT.RetrieveStructure();
				GrdAT.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
				GrdAT.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdAT.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdAT.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdAT.RootTable.Columns[4].EditType = EditType.NoEdit;
				GrdAT.RootTable.Columns[0].FilterEditType = FilterEditType.Custom;
				GrdAT.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				GrdAT.RootTable.Columns[2].FilterEditType = FilterEditType.SameAsEditType;
				GrdAT.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdAT.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				GrdAT.RootTable.Columns[1].FormatString = "";
				GrdAT.RootTable.Columns[2].FormatString = "dd/MMM/yyyy";
				GrdAT.RootTable.Columns[3].FormatString = "";
				GrdAT.RootTable.Columns[4].FormatString = "";
				GrdAT.RootTable.Columns[0].ActAsSelector = true;
				GrdAT.RootTable.Columns[4].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool AddDataLogForSelectedSaleID(string saleID, string shopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		SaleAndReturn saleAndReturn = new SaleAndReturn();
		try
		{
			string strSql = " Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblsales where sale_id = " + saleID + " and shop_id = " + shopID + "' ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			string text = "if not exists ( select sale_id from tblsales where  sale_id  = " + saleID + "  and shop_id  = " + shopID + " )";
			text += "\r\nBegin\r\n";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, dataTable.Rows[0][0]));
			text += "\r\nEND";
			saleAndReturn.ActivityLog.SQLType = "INSERT";
			saleAndReturn.ActivityLog.TableName = "TBLSALES";
			saleAndReturn.ActivityLog.SQL = text;
			saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
			UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			string strSql2 = "select sale_line_item_id from tblsaleslineitems where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
			string empty = string.Empty;
			string empty2 = string.Empty;
			foreach (DataRow row in dataTable2.Rows)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblsaleslineitems where sale_id = " + saleID, " and shop_id = "), shopID), " and sale_line_item_id = "), row[0]), " '"));
				DataTable dataTable3 = new DAL.DALReports().GetDataTable(empty);
				empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblsaleslineitems where sale_id = " + saleID, "  and shop_id = "), shopID), "  and sale_line_item_id = "), row[0]), "  )"));
				empty2 += "\r\nbegin\r\n";
				empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty2, dataTable3.Rows[0][0]));
				empty2 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblSalesLineItems";
				saleAndReturn.ActivityLog.SQL = empty2;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string strSql3 = "select account_record_id from tblaccounttransactions where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable4 = new DAL.DALReports().GetDataTable(strSql3);
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			foreach (DataRow row2 in dataTable4.Rows)
			{
				empty3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblaccounttransactions where sale_id = " + saleID, " and shop_id = "), shopID), " and account_record_id = "), row2[0]), " '"));
				DataTable dataTable5 = new DAL.DALReports().GetDataTable(empty3);
				empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblaccounttransactions where sale_id  = " + saleID, " and shop_id = "), shopID), "  and account_record_id = "), row2[0]), "  )"));
				empty4 += "\r\nbegin\r\n";
				empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty4, dataTable5.Rows[0][0]));
				empty4 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblaccounttransactions";
				saleAndReturn.ActivityLog.SQL = empty4;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
			string empty5 = string.Empty;
			string empty6 = string.Empty;
			empty3 = string.Empty;
			empty5 = "Select TenderId from tblsalescashtenders  where saleid = " + saleID + " and shopid = " + shopID + "";
			DataTable dataTable6 = new DAL.DALReports().GetDataTable(empty5);
			foreach (DataRow row3 in dataTable6.Rows)
			{
				empty3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblsalescashtenders where saleid = " + saleID, " and shopid = "), shopID), " and TenderId = "), row3[0]), " '"));
				DataTable dataTable7 = new DAL.DALReports().GetDataTable(empty3);
				empty6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select saleid from tblsalescashtenders where saleid  = " + saleID, " and shopid = "), shopID), "  and TenderId = "), row3[0]), "  )"));
				empty6 += "\r\nbegin\r\n";
				empty6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty6, dataTable7.Rows[0][0]));
				empty6 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblsalescashtenders";
				saleAndReturn.ActivityLog.SQL = empty6;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string empty7 = string.Empty;
			string empty8 = string.Empty;
			empty7 = "Select Product_Item_ID_Assembly,Product_Item_ID_Part,Sale_ID,Shop_ID,Quantity,Product_Price from tblSalesAssembly  where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable8 = new DAL.DALReports().GetDataTable(empty7);
			foreach (DataRow row4 in dataTable8.Rows)
			{
				empty8 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblSalesAssembly where sale_id  = " + saleID, " and shop_id = "), shopID), "  and Product_Item_ID_Assembly = "), row4[0]), " and Product_Item_ID_Part ="), row4[1]), ")"));
				empty8 += "\r\nbegin\r\n";
				empty8 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty8, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [Dbo].[tblSalesAssembly]([Sale_ID],[Shop_ID],[Product_Item_ID_Assembly],[Product_Item_ID_Part],[Quantity],[Product_Price]) Values( ", row4[2]), ","), row4[3]), ","), row4[0]), ","), row4[1]), ","), row4[4]), ","), row4[5]), ")")));
				empty8 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblSalesAssembly";
				saleAndReturn.ActivityLog.SQL = empty8;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string strSql4 = "select pk_id from tblSalesRestaurant where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable9 = new DAL.DALReports().GetDataTable(strSql4);
			string empty9 = string.Empty;
			string empty10 = string.Empty;
			foreach (DataRow row5 in dataTable9.Rows)
			{
				empty9 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblSalesRestaurant where sale_id = " + saleID, " and shop_id = "), shopID), " and pk_id = "), row5[0]), " '"));
				DataTable dataTable10 = new DAL.DALReports().GetDataTable(empty9);
				empty10 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblSalesRestaurant where sale_id = " + saleID, "  and shop_id = "), shopID), "  and pk_id = "), row5[0]), "  )"));
				empty10 += "\r\nbegin\r\n";
				empty10 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty10, dataTable10.Rows[0][0]));
				empty10 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblSalesRestaurant";
				saleAndReturn.ActivityLog.SQL = empty10;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string strSql5 = "select pk_id from tblSalesRestaurantDetail where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable11 = new DAL.DALReports().GetDataTable(strSql5);
			string empty11 = string.Empty;
			string empty12 = string.Empty;
			foreach (DataRow row6 in dataTable11.Rows)
			{
				empty11 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblSalesRestaurantDetail where sale_id = " + saleID, " and shop_id = "), shopID), " and pk_id = "), row6[0]), " '"));
				DataTable dataTable12 = new DAL.DALReports().GetDataTable(empty11);
				empty12 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblSalesRestaurantDetail where sale_id = " + saleID, "  and shop_id = "), shopID), "  and pk_id = "), row6[0]), "  )"));
				empty12 += "\r\nbegin\r\n";
				empty12 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty12, dataTable12.Rows[0][0]));
				empty12 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblSalesRestaurantDetail";
				saleAndReturn.ActivityLog.SQL = empty12;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string strSql6 = "select tenderid from tblCashTenders where transid = " + saleID + " and shopid = " + shopID + "";
			DataTable dataTable13 = new DAL.DALReports().GetDataTable(strSql6);
			string empty13 = string.Empty;
			string empty14 = string.Empty;
			foreach (DataRow row7 in dataTable13.Rows)
			{
				empty13 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblCashTenders where transid = " + saleID, " and shopid = "), shopID), " and tenderid = "), row7[0]), " '"));
				DataTable dataTable14 = new DAL.DALReports().GetDataTable(empty13);
				empty14 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select transid from tblCashTenders where transid = " + saleID, "  and shopid = "), shopID), "  and tenderid = "), row7[0]), "  )"));
				empty14 += "\r\nbegin\r\n";
				empty14 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty14, dataTable14.Rows[0][0]));
				empty14 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblCashTenders";
				saleAndReturn.ActivityLog.SQL = empty14;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string empty15 = string.Empty;
			string empty16 = string.Empty;
			empty15 = "Select Sale_id,shop_id,Msg_Type_identfr,Trans_Seq_No,Card_No,  Card_exp_date,Card_Holder_name,Amount,Respnc_code,Terminal_ID,Merchant_ID,Approval_code  ,Trans_Ref_no,Trans_Invc_No,Trans_Batch_No,Additional_Data_Field,ManualCharged,TestTransaction,trans_Date,credit_card_id,integrated_machine_id,Auth_no,Response,Credit_Card_Type,Credit_Card_Type_id  from tblcreditcardinfo where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable15 = new DAL.DALReports().GetDataTable(empty15);
			foreach (DataRow row8 in dataTable15.Rows)
			{
				empty16 = " if not exists (select sale_id from tblCreditCardInfo where sale_id  = " + saleID + " and shop_id = " + shopID + ")";
				empty16 += "\r\nbegin\r\n";
				empty16 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty16, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [Dbo].[tblCreditCardInfo]([sale_id],[shop_id],[Msg_Type_identfr],[Trans_Seq_No],[Card_No],[Card_exp_date],[Card_Holder_name],[Amount],[Respnc_code],[Terminal_ID],[Merchant_ID],[Approval_code],[Trans_Ref_no],[Trans_Invc_No],[Trans_Batch_No],[Additional_Data_Field],[ManualCharged],[TestTransaction],[trans_Date],[credit_card_id],[integrated_machine_id],[Auth_no],[Response],[Credit_Card_Type],[Credit_Card_Type_id]) Values( '", row8[0]), "','"), row8[1]), "','"), row8[2]), "','"), row8[3]), "','"), row8[4]), "','"), row8[5]), "','"), row8[6]), "','"), row8[7]), "','"), row8[8]), "','"), row8[9]), "','"), row8[10]), "','"), row8[11]), "','"), row8[12]), "','"), row8[13]), "','"), row8[14]), "','"), row8[15]), "','"), row8[16]), "','"), row8[17]), "','"), row8[18]), "','"), row8[19]), "','"), row8[20]), "','"), row8[21]), "','"), row8[22]), "','"), row8[23]), "','"), row8[24]), "')")));
				empty16 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblCreditCardInfo";
				saleAndReturn.ActivityLog.SQL = empty16;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			string strSql7 = "select redeemed_id from tblMemberPointsRedeemed where sale_id = " + saleID + " and shop_id = " + shopID + "";
			DataTable dataTable16 = new DAL.DALReports().GetDataTable(strSql7);
			string empty17 = string.Empty;
			string empty18 = string.Empty;
			foreach (DataRow row9 in dataTable16.Rows)
			{
				empty17 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblMemberPointsRedeemed where sale_id = " + saleID, " and shop_id = "), shopID), " and redeemed_id = "), row9[0]), " '"));
				DataTable dataTable17 = new DAL.DALReports().GetDataTable(empty17);
				empty18 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select sale_id from tblMemberPointsRedeemed where sale_id = " + saleID, "  and shop_id = "), shopID), "  and redeemed_id = "), row9[0]), "  )"));
				empty18 += "\r\nbegin\r\n";
				empty18 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty18, dataTable17.Rows[0][0]));
				empty18 += "\r\nend";
				saleAndReturn.ActivityLog.SQLType = "INSERT";
				saleAndReturn.ActivityLog.TableName = "tblMemberPointsRedeemed";
				saleAndReturn.ActivityLog.SQL = empty18;
				saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void btnSalesSearch_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "select '' as [Select], invoice_no, sale_id, sale_date, NT_Amount, shop_id from tblsales where sale_date between '" + dtpDateFrom.Value.ToString("yyyy-MM-dd") + " 00:00:01' and '" + dtpDateTo.Value.ToString("yyyy-MM-dd") + " 23:59:59 '";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvoiceNoFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and sale_id >= " + txtInvoiceFrom.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvoiceNoTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and sale_id <= " + txtInvoiceTo.Text;
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (dataTable.Rows.Count > 0)
			{
				grdSearchedSales.DataSource = dataTable;
				grdSearchedSales.RetrieveStructure();
				grdSearchedSales.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
				grdSearchedSales.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdSearchedSales.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdSearchedSales.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdSearchedSales.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdSearchedSales.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdSearchedSales.RootTable.Columns[0].FilterEditType = FilterEditType.Custom;
				grdSearchedSales.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdSearchedSales.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdSearchedSales.RootTable.Columns[3].FilterEditType = FilterEditType.SameAsEditType;
				grdSearchedSales.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdSearchedSales.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				grdSearchedSales.RootTable.Columns[1].FormatString = "";
				grdSearchedSales.RootTable.Columns[2].FormatString = "";
				grdSearchedSales.RootTable.Columns[3].FormatString = "dd/MMM/yyyy";
				grdSearchedSales.RootTable.Columns[4].FormatString = "";
				grdSearchedSales.RootTable.Columns[5].FormatString = "";
				grdSearchedSales.RootTable.Columns[0].ActAsSelector = true;
				grdSearchedSales.RootTable.Columns[5].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnDataLogCreate_Click(object sender, EventArgs e)
	{
		try
		{
			object left = MessageBox.Show("Do you want to create data log for these Sales?", "Create Datalog", MessageBoxButtons.YesNo);
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			string text = string.Empty;
			int num = 0;
			GridEXRow[] checkedRows = grdSearchedSales.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (AddDataLogForSelectedSaleID(Conversions.ToString(gridEXRow.Cells["sale_id"].Value), Conversions.ToString(gridEXRow.Cells["shop_id"].Value)))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells["sale_id"].Value, ", ")));
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				MessageBox.Show("Data log created for Selected Sale IDs " + text, "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Please try again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool AddDataLogForSelectedAT(string ATID, string shopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		SaleAndReturn saleAndReturn = new SaleAndReturn();
		try
		{
			string strSql = " Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblaccounttransactions where account_record_id = " + ATID + " and shop_id = " + shopID + " ' ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			string text = "if not exists ( select account_record_id from tblaccounttransactions where  account_record_id  = " + ATID + "  and shop_id  = " + shopID + "   )";
			text += "\r\nBegin\r\n";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, dataTable.Rows[0][0]));
			text += "\r\nEND";
			saleAndReturn.ActivityLog.SQLType = "INSERT";
			saleAndReturn.ActivityLog.TableName = "tblaccounttransactions";
			saleAndReturn.ActivityLog.SQL = text;
			saleAndReturn.ActivityLog.ShopID = Conversions.ToInteger(shopID);
			UtilityDAL.BuildSQLLog(saleAndReturn.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void btnCreateDatalogAC_Click(object sender, EventArgs e)
	{
		try
		{
			object left = MessageBox.Show("Do you want to create data log for these Account Transactions?", "Create Datalog", MessageBoxButtons.YesNo);
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			string text = string.Empty;
			int num = 0;
			GridEXRow[] checkedRows = GrdAT.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (AddDataLogForSelectedAT(Conversions.ToString(gridEXRow.Cells["account_record_id"].Value), Conversions.ToString(gridEXRow.Cells["shop_id"].Value)))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells["account_record_id"].Value, ", ")));
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				MessageBox.Show("Data log  created for Selected Account Transactions " + text, "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Please try again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void DateTimePicker3_ValueChanged(object sender, EventArgs e)
	{
	}

	private void btnSearchSTRs_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = " SELECT   '' as [Check] , tblStrs.str_id as [STR ID], tblStrs.str_master_id as [Master ID], tblStrs.str_number as  [STR Number], tblStrs.str_status as  [STR Status], tblStrs.issue_date as [Issue Date], tblStrs.dispatch_status as [Dispatch Status] , tblStrs.dispatch_date as [Dispatch Date],  tblStrs.dispatch_shop_id as [Dispatch Shop ID], tblDefShops.shop_name as [Dispatch Shop], tblStrs.receive_status as [Receive Status], tblStrs.receive_date as [Receive Date], tblDefShops_1.shop_name AS [Receive Shop],   tblStrs.receive_shop_id as [Receive Shop ID] , tblDefShops.IsReplecatedShop AS [Dispatch Shop Bit], tblDefShops_1.IsReplecatedShop AS [Receive Shop bit]  FROM         tblDefShops AS tblDefShops_1 INNER JOIN  tblStrs ON tblDefShops_1.shop_id = tblStrs.receive_shop_id INNER JOIN  tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id  where tblStrs.Issue_date between '" + dtpStrFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpStrTo.Value.ToString("yyyy-MM-dd") + " 23:59:59 '";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				GrdSearchedSTRs.DataSource = dataTable;
				GrdSearchedSTRs.RetrieveStructure();
				GrdSearchedSTRs.RootTable.Columns[0].TextAlignment = TextAlignment.Center;
				GrdSearchedSTRs.RootTable.Columns[1].HeaderAlignment = TextAlignment.Center;
				GrdSearchedSTRs.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
				GrdSearchedSTRs.RootTable.Columns[1].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[3].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[4].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[5].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[6].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[7].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[8].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[9].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[10].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[12].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[13].EditType = EditType.NoEdit;
				GrdSearchedSTRs.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[5].FilterEditType = FilterEditType.Combo;
				GrdSearchedSTRs.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[7].FilterEditType = FilterEditType.Combo;
				GrdSearchedSTRs.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[10].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[11].FilterEditType = FilterEditType.Combo;
				GrdSearchedSTRs.RootTable.Columns[12].FilterEditType = FilterEditType.TextBox;
				GrdSearchedSTRs.RootTable.Columns[1].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[2].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[3].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[4].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[5].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[6].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[7].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[8].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[9].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[10].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[12].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[13].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[14].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[15].FormatString = "";
				GrdSearchedSTRs.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				GrdSearchedSTRs.RootTable.Columns[1].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[2].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[8].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[13].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[14].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[15].Visible = false;
				GrdSearchedSTRs.RootTable.Columns[0].ActAsSelector = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  Function to create datelog ofo STRs
	///  </summary>
	/// <param name="STRID"></param>
	/// <param name="DispatchShopID"></param>
	/// <param name="ReceiveShopID"></param>
	/// <returns></returns>
	/// <remarks>CR # 6225</remarks>
	private bool AddDataLogForSelectedSTRs(string STRID, int DispatchShopID, int ReceiveShopID)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string strSql = string.Empty;
		DataTable dataTable2;
		try
		{
			empty2 = "select 'Update tblSTRs SET  STR_Status =''' + Convert ( varchar(40) ,  STR_Status ) + ''' ,  Dispatch_Date = '''+ isnull(convert ( varchar (30) , Dispatch_Date),'') +''', dispatch_status = '''+ convert ( varchar (40) , dispatch_status) +''',  Receive_Date = ''' + isnull(convert ( varchar(30), Receive_Date ),'')  + ''' ,  Receive_Status = ''' + convert ( varchar(40), Receive_Status )  + ''',  Comments = ''' + isnull (convert ( varchar(500), Comments ), '')  + ''' ,  Dispatch_Time = '''+ isnull(convert ( varchar (30) , Dispatch_Time),'') + ''' ,   Receive_Time = ''' + isnull(convert ( varchar (30) , Receive_Time),'') + ''' ,  SyncDate = ''' + isnull(convert ( varchar (30) , SyncDate),'') + ''' ,  LogisticPartnerID = ''' + isnull(convert ( varchar (30) , LogisticPartnerID),'') + ''',  ConsignmentNo = ''' + isnull(convert ( varchar (50) , ConsignmentNo),'') + ''',  DriverName = ''' + isnull(convert ( varchar (50) , DriverName),'') + ''',  VehicleNumber = ''' + isnull(convert ( varchar (50) , VehicleNumber),'') + ''',  NoOfBoxes = ''' + isnull(convert ( varchar (30) , NoOfBoxes),'') + ''',   WeightofShipment = ''' + isnull(convert ( varchar (30) , WeightofShipment),'') + ''', GatePassNumber = ''' + isnull(convert ( varchar (50) , GatePassNumber),'') + ''' WHERE Str_ID = ' + convert( varchar(15) , str_id )  from tblstrs  ";
			empty2 = empty2 + " where str_id  in  (   " + STRID + "     ) ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(empty2);
			if (dataTable.Rows.Count > 0)
			{
				empty = dataTable.Rows[0][0].ToString();
				if (DispatchShopID == ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)
				{
					strSql = " SELECT 'if not exists ( select * from tblstritems where str_id  in (  " + STRID + "      ) and str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''    )  begin  insert into tblstritems(str_item_id,str_id,product_Item_id, dispatch_quantity , Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate, net_dispatch_qty ) VALUES   ( ' + Convert ( varchar(100) ,str_item_id) + ' , ' +  Convert ( varchar(100) ,str_id) + ' , ' + Convert ( varchar(100) ,product_Item_id ) + ' ,' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ' , '  +  Convert ( varchar(100) ,Dispatch_Shop_ID) + ' , ' +   Convert ( varchar(100) ,Receive_Shop_ID) + ' , ' +  isnull(Convert ( varchar(100) ,product_price),0) + ' , ' +  isnull(Convert ( varchar(100) ,cost_price),0) + ' , ' +   Convert ( varchar(100) ,SourceShop_Exch_Rate) + ', ' + Convert ( varchar(100) ,DestinationShop_Exch_Rate) + ', '  + ISNULL(CONVERT(varchar(100), net_dispatch_qty), 0) + ' )  End else  BEGIN  update tblSTRitems SET dispatch_quantity   =''' +  isnull(Convert ( varchar(100) , dispatch_quantity),0)+ ''' , net_dispatch_qty   =''' + ISNULL(CONVERT(varchar(100), net_dispatch_qty), 0) + '''  where str_id  in ( " + STRID + "  ) and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''   End '  FROM   tblSTRitems where  str_id  in (  " + STRID + "   ) ";
				}
				else if (ReceiveShopID == ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)
				{
					strSql = " SELECT 'if not exists ( select * from tblstritems where str_id  in (  " + STRID + "      ) and str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''    )  begin  insert into tblstritems(str_item_id,str_id,product_Item_id, dispatch_quantity , Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate ) VALUES   ( ' + Convert ( varchar(100) ,str_item_id) + ' , ' +  Convert ( varchar(100) ,str_id) + ' , ' + Convert ( varchar(100) ,product_Item_id ) + ' ,' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ' , '  +  Convert ( varchar(100) ,Dispatch_Shop_ID) + ' , ' +   Convert ( varchar(100) ,Receive_Shop_ID) + ' , ' +  isnull(Convert ( varchar(100) ,product_price),0) + ' , ' +  isnull(Convert ( varchar(100) ,cost_price),0) + ' , ' +   isnull(Convert ( varchar(100) ,SourceShop_Exch_Rate),1) + ', ' + isnull(Convert ( varchar(100) ,DestinationShop_Exch_Rate),1) + ' )  End else  BEGIN  update tblSTRitems SET receive_quantity   =''' +  isnull(Convert ( varchar(100) , receive_quantity),0) + ''' where str_id  in ( " + STRID + "  ) and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''   End '  FROM   tblSTRitems where  str_id  in (  " + STRID + "   ) ";
				}
				dataTable2 = new DAL.DALReports().GetDataTable(strSql);
				goto IL_016f;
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
		IL_016f:
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		Model.strBeforeGeneration strBeforeGeneration2 = new Model.strBeforeGeneration();
		try
		{
			strBeforeGeneration2.ActivityLog.SQLType = "UPDATE";
			strBeforeGeneration2.ActivityLog.TableName = "TBLSTRS";
			strBeforeGeneration2.ActivityLog.SQL = empty;
			UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			foreach (DataRow row in dataTable2.Rows)
			{
				strBeforeGeneration2.ActivityLog.TableName = "TBLSTRITEMS";
				strBeforeGeneration2.ActivityLog.SQL = row[0].ToString();
				UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void btnCreateSTRLog_Click(object sender, EventArgs e)
	{
		try
		{
			object left = MessageBox.Show("Do you want to create data log for Selected STRs?", "Create Datalog", MessageBoxButtons.YesNo);
			GrdSearchedSTRs.UpdateData();
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			string text = string.Empty;
			int num = 0;
			GridEXRow[] checkedRows = GrdSearchedSTRs.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				bool flag = false;
				if (AddDataLogForSelectedSTRs(Conversions.ToString(gridEXRow.Cells["str id"].Value), Conversions.ToInteger(gridEXRow.Cells["Dispatch Shop ID"].Value), Conversions.ToInteger(gridEXRow.Cells["Receive Shop ID"].Value)))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells["str id"].Value, ", ")));
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				MessageBox.Show("Data log  created for Selected STRs " + text, "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Please try again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnShowRecord_Click(object sender, EventArgs e)
	{
		try
		{
			grdRecords.DataSource = FillGridRecord();
			grdRecords.RetrieveStructure();
			ApplyGridSettings("ResolveServiceIssues");
			ReSetControls("Show");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable FillGridRecord()
	{
		try
		{
			string text = TableNameComboBox.Text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWhere.Text, string.Empty, TextCompare: false) != 0)
			{
				string strSql = " Declare @TableName nvarchar(50)  DECLARE @execquery AS NVARCHAR(MAX)  Set @TableName='" + text + "'  SET @execquery = N'SELECT * FROM ' + QUOTENAME(@tablename)+ ' where ' + '" + txtWhere.Text + " ' EXECUTE sp_executesql @execquery ";
				return new DAL.DALReports().GetDataTable(strSql);
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataInWhereTextBox"));
			txtWhere.Focus();
			return new DataTable();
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

	private void DeleteFromTable_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWhereClause.Text, string.Empty, TextCompare: false) != 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					string text = TableNameComboBox.Text;
					string commandText = "Declare @Tablename as varchar(50)Declare @execquery as nvarchar(max)Set @Tablename='" + text + "'Set @execquery=  N'DELETE FROM ' + QUOTENAME(@tablename) + ' where ' + '" + txtWhereClause.Text + " ' EXECUTE sp_executesql @execquery ";
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					ReSetControls("DeleteFromTable");
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataInWhereTextBox"));
				txtWhereClause.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlTransaction.Commit();
		}
	}

	private void DeleteFromDataLog_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDataId.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataInDataIdTextBox"));
				txtDataId.Focus();
			}
			else
			{
				num = Convert.ToInt32(txtDataId.Text);
			}
			if (num != 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					string commandText = "Delete from tblDataLogReceivedForExecution where pk_id= " + Conversions.ToString(num) + "";
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlTransaction.Commit();
		}
	}

	private bool Validate_Where_TextBox()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWhere.Text, string.Empty, TextCompare: false) != 0)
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
	}

	private void txtPrimaryKey_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void txtShopId_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void TableNameComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void txtPrimaryKey_TextChanged(object sender, EventArgs e)
	{
	}

	private void btnUpdateDataLog_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServiceSQL.Text, string.Empty, TextCompare: false) == 0)
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				string commandText = "Update tblDataLogReceivedForExecution set sql_statement= '" + txtServiceSQL.Text.Replace("'", "''") + "' where pk_id= " + Conversions.ToString(Convert.ToInt64(txtDataId.Text.ToString())) + "";
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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

	private bool AddDataLogForPOS(string POSCashManagementID, string shopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		POSCashManagment pOSCashManagment = new POSCashManagment();
		try
		{
			string strSql = " Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblPOSCashManagement where POSCashManagementID = " + POSCashManagementID + " and shopID = " + shopID + " ' ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			string text = "if not exists ( select POSCashManagementID from tblPOSCashManagement where  POSCashManagementID = " + POSCashManagementID + "  and shopID  = " + shopID + "   )";
			text += "\r\nBegin\r\n";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, dataTable.Rows[0][0]));
			text += "\r\nEND";
			strSql = "select 'Update tblPOSCashManagement SET  ShopClosingID =''' + Convert ( varchar(100) ,  ShopClosingID ) + ''' ,  POSCode = ''' + convert ( varchar (100) , POSCode) + ''',   POSDate = ''' + isnull(convert ( varchar(30), POSDate ),'')  + ''' ,  CashCounted = ''' + convert ( varchar(100), CashCounted )  + ''',  CashSubmitted = ''' + convert ( varchar(100), CashSubmitted )  + ''',ClosingCash = ''' + convert ( varchar(100), ClosingCash )  + ''',Notes = ''' + convert ( varchar(1000), Notes )  + ''',IsClosed = ''' + convert ( varchar(100), IsClosed )  + ''',  NetSales = ''' + convert ( varchar(100), NetSales )  + ''' ,  Opening = ''' + convert ( varchar(100), Opening ) + ''',  OpeningTime = ''' + isnull(convert ( varchar(30), OpeningTime),'')  + ''',  CashSkimmed = ''' + convert ( varchar(100), CashSkimmed ) + ''',  CashReceived = ''' + convert ( varchar(100), CashReceived ) + ''',  CashDifference = ''' + convert ( varchar(100), CashDifference ) + ''',  UserID = ''' + convert ( varchar(100), UserID ) + ''' ,  Exchange_Rate = ''' + convert ( varchar(100), Exchange_Rate ) + ''' where POSCashManagementID =''' + Convert(varchar(15),POSCashManagementID) + ''' AND shopID =''' + Convert(varchar(15),shopID) +  '''' from tblPOSCashManagement ";
			strSql = strSql + " where POSCashManagementID = " + POSCashManagementID + " and shopID = " + shopID + "";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql);
			text += "\r\nElse\r\n";
			text += "\r\nBegin\r\n";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, dataTable2.Rows[0][0]));
			text += "\r\nEND";
			pOSCashManagment.ActivityLog = new Model.ActivityLog();
			pOSCashManagment.ActivityLog.SQLType = "INSERT";
			pOSCashManagment.ActivityLog.TableName = "tblPOSCashManagement";
			pOSCashManagment.ActivityLog.SQL = text;
			pOSCashManagment.ActivityLog.ShopID = Conversions.ToInteger(shopID);
			UtilityDAL.BuildSQLLog(pOSCashManagment.ActivityLog, sqlTransaction);
			string strSql2 = "select POSCashManagementDetailID from tblPOSCashManagementDetail where POSCashManagementID = " + POSCashManagementID + " and shopId = " + shopID + "";
			DataTable dataTable3 = new DAL.DALReports().GetDataTable(strSql2);
			string empty = string.Empty;
			string empty2 = string.Empty;
			foreach (DataRow row in dataTable3.Rows)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Exec [dbo].[SP_BuildInsertStatement]  'Dbo.tblPOSCashManagementDetail where POSCashManagementID = " + POSCashManagementID, " and ShopId = "), shopID), " and POSCashManagementDetailID = "), row[0]), " '"));
				DataTable dataTable4 = new DAL.DALReports().GetDataTable(empty);
				empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" if not exists (select POSCashManagementID from tblPOSCashManagementDetail where POSCashManagementID = " + POSCashManagementID, "  and ShopId = "), shopID), "  and POSCashManagementDetailID = "), row[0]), "  )"));
				empty2 += "\r\nbegin\r\n";
				empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty2, dataTable4.Rows[0][0]));
				empty2 += "\r\nend";
				strSql = "select 'Update tblPOSCashManagementDetail SET  ShopClosingID =''' + Convert ( varchar(100) ,  ShopClosingID ) + ''' , DetailDate = ''' + isnull(convert ( varchar(30), DetailDate ),'')  + ''' ,  Amount = ''' + convert ( varchar(100), Amount )  + ''',Notes = ''' + convert ( varchar(1000), Notes )  + ''',Type = ''' + convert ( varchar(100), Type )  + ''',  Exchange_Rate = ''' + convert ( varchar(100), Exchange_Rate )  + '''' from tblPOSCashManagementDetail ";
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "  where POSCashManagementID = ", POSCashManagementID), " and shopID = "), shopID), " and POSCashManagementDetailID = "), row[0]), " "));
				DataTable dataTable5 = new DAL.DALReports().GetDataTable(strSql);
				empty2 += "\r\nElse\r\n";
				empty2 += "\r\nBegin\r\n";
				empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(empty2, dataTable5.Rows[0][0]));
				empty2 += "\r\nEND";
				pOSCashManagment.ActivityLog = new Model.ActivityLog();
				pOSCashManagment.ActivityLog.SQLType = "INSERT";
				pOSCashManagment.ActivityLog.TableName = "tblPOSCashManagementDetail";
				pOSCashManagment.ActivityLog.SQL = empty2;
				pOSCashManagment.ActivityLog.ShopID = Conversions.ToInteger(shopID);
				UtilityDAL.BuildSQLLog(pOSCashManagment.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		try
		{
			if (GridPOS.GetCheckedRows().Length == 0)
			{
				MessageBox.Show("Please select atleast one POS closing first.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			object left = MessageBox.Show("Do you want to create data log for these POS closings?", "Create Datalog", MessageBoxButtons.YesNo);
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			string text = string.Empty;
			int num = 0;
			GridEXRow[] checkedRows = GridPOS.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (AddDataLogForPOS(Conversions.ToString(gridEXRow.Cells["POSCashManagementID"].Value), Conversions.ToString(gridEXRow.Cells["ShopID"].Value)))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells["POSCashManagementID"].Value, ", ")));
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				MessageBox.Show("Data log created for selected POS closing IDs  " + text, "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Please try again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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

	private void BtnShopClosing_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = "select '' As [Select],POSCashManagementID,ShopID,ShopClosingID,POSCode,convert(datetime ,  left(POSDate , 11)) as POSDate,CashSubmitted,ClosingCash,Isclosed,NetSales,Opening,OpeningTime,CashSkimmed,CashReceived,CashDifference,UserID,Exchange_Rate from tblPOSCashManagement where POSDate between '" + DTPFromShopClosing.Value.ToString("yyyy-MM-dd") + " 00:00:01' and '" + DTPToShopClosing.Value.ToString("yyyy-MM-dd") + " 23:59:59 '";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			GridPOS.DataSource = dataTable;
			GridPOS.RetrieveStructure();
			GridPOS.RootTable.Columns[0].HeaderAlignment = TextAlignment.Center;
			GridPOS.RootTable.Columns[0].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[4].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[6].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[7].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[8].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[9].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[10].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[11].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[12].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[13].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[14].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[15].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[16].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[3].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[5].EditType = EditType.NoEdit;
			GridPOS.RootTable.Columns[5].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			GridPOS.RootTable.Columns[4].FormatString = "";
			GridPOS.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[11].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
			GridPOS.RootTable.Columns[11].MaxLength = 350;
			GridPOS.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[8].FormatString = "";
			GridPOS.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[15].FormatString = "";
			GridPOS.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridPOS.RootTable.Columns[1].FormatString = "";
			GridPOS.RootTable.Columns[3].FormatString = "";
			GridPOS.RootTable.Columns[4].Caption = "POS Code";
			GridPOS.RootTable.Columns[5].Caption = "POS Date";
			GridPOS.RootTable.Columns[1].Caption = "POS Cash Management ID";
			GridPOS.RootTable.Columns[8].Caption = "Is Closed";
			GridPOS.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			GridPOS.RootTable.Columns[5].FilterEditType = FilterEditType.CalendarDropDown;
			GridPOS.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			GridPOS.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			GridPOS.RootTable.Columns[0].ActAsSelector = true;
			GridPOS.RootTable.Columns[2].Visible = false;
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
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks> Issue # 811 </remarks>
	private void btnOpenSTR_Click(object sender, EventArgs e)
	{
		try
		{
			if (GrdSearchedSTRs.GetCheckedRows().Length == 0)
			{
				MessageBox.Show("Please select at least one STR", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			object left = MessageBox.Show("Do you want to open selected STRs?", "Open STRs", MessageBoxButtons.YesNo);
			GrdSearchedSTRs.UpdateData();
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.Yes, TextCompare: false))
			{
				return;
			}
			string text = string.Empty;
			GridEXRow[] checkedRows = GrdSearchedSTRs.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, gridEXRow.Cells["Receive Shop ID"].Value, TextCompare: false))
				{
					text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", gridEXRow.Cells["str id"].Value))) : Conversions.ToString(gridEXRow.Cells["str id"].Value));
				}
			}
			if (text.Length > 0)
			{
				object obj = "update tblstrs set str_status = 'Open' , Receive_status = 'Awaited' where str_Id in (" + text + ")";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				MessageBox.Show("Status of STR Number: " + text + " has been change to Open", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("This utility opens only those STRs for which received shop belongs to logged-in user", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

	private void btnDataLog_Click(object sender, EventArgs e)
	{
		try
		{
			if (new ProductDAL().AddDatalog(UiCtrlProductCode1.ProductID, ModUtlVariables.gObjUserInfo.UserID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Data log created successfully");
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
