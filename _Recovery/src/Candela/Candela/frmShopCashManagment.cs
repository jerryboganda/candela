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
using System.Runtime.InteropServices;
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
public class frmShopCashManagment : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAllRecords
	{
		shopcashid,
		shopid,
		starttime,
		endtime,
		close_status,
		openingcash,
		Customer_Reciept,
		From_Ho,
		From_bank,
		Expenses,
		Supplier_Payment,
		Cash_to_Ho,
		Cash_to_bank,
		Skimmed_cash,
		Cash_to_POS,
		system_cash,
		Physical_cash,
		Difference,
		Cash_submitted,
		Closing_cash_in_shop,
		Closing_cash_in_POS,
		Cash_difference_at_POS,
		Cash_Difference_at_shop,
		Cash_Counted,
		Cash_submitted_to_bank,
		Cash_Submitted_to_HO,
		pos_submitted_cash,
		ShowVoucher,
		Misc_Income,
		Other_InFlow,
		Other_OutFlow
	}

	private enum EnumReport
	{
		landscapeReport,
		rpt3inchReport,
		rpt3inchReportMalaysia
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabShopCashManagement")]
	private TabControl _tabShopCashManagement;

	[AccessedThroughProperty("tabPgNewShopCashManagment")]
	private TabPage _tabPgNewShopCashManagment;

	[AccessedThroughProperty("tabpgSearch")]
	private TabPage _tabpgSearch;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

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

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lblOpeningCash")]
	private Label _lblOpeningCash;

	[AccessedThroughProperty("btnCashcounted")]
	private Button _btnCashcounted;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtCashSubmmitedToHO")]
	private TextBox _txtCashSubmmitedToHO;

	[AccessedThroughProperty("txtCashSubmittedToBank")]
	private TextBox _txtCashSubmittedToBank;

	[AccessedThroughProperty("lblCashSubmitedtoHO")]
	private Label _lblCashSubmitedtoHO;

	[AccessedThroughProperty("lblCashSubmittedTobank")]
	private Label _lblCashSubmittedTobank;

	[AccessedThroughProperty("txtCashCounted")]
	private TextBox _txtCashCounted;

	[AccessedThroughProperty("lblCashCounted")]
	private Label _lblCashCounted;

	[AccessedThroughProperty("txtOpeningCash")]
	private TextBox _txtOpeningCash;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtDifference")]
	private TextBox _txtDifference;

	[AccessedThroughProperty("lblDifference")]
	private Label _lblDifference;

	[AccessedThroughProperty("txtCashSubmitted")]
	private TextBox _txtCashSubmitted;

	[AccessedThroughProperty("txtPhysicalCash")]
	private TextBox _txtPhysicalCash;

	[AccessedThroughProperty("lblPhysicalCash")]
	private Label _lblPhysicalCash;

	[AccessedThroughProperty("txtSystemCash")]
	private TextBox _txtSystemCash;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("lblSystemCash")]
	private Label _lblSystemCash;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("pnlDetail")]
	private Panel _pnlDetail;

	[AccessedThroughProperty("btnShowDetail")]
	private Button _btnShowDetail;

	[AccessedThroughProperty("txtSystemCashes")]
	private TextBox _txtSystemCashes;

	[AccessedThroughProperty("txtTotalOutflo")]
	private TextBox _txtTotalOutflo;

	[AccessedThroughProperty("lblTotalOutflows")]
	private Label _lblTotalOutflows;

	[AccessedThroughProperty("txtTotalInflo")]
	private TextBox _txtTotalInflo;

	[AccessedThroughProperty("lblTotalFlows")]
	private Label _lblTotalFlows;

	[AccessedThroughProperty("lblEqual")]
	private Label _lblEqual;

	[AccessedThroughProperty("lblPlus")]
	private Label _lblPlus;

	[AccessedThroughProperty("lbimin")]
	private Label _lbimin;

	[AccessedThroughProperty("lblClosingDate")]
	private Label _lblClosingDate;

	[AccessedThroughProperty("dtClosingDate")]
	private DateTimePicker _dtClosingDate;

	[AccessedThroughProperty("chkDetailReport")]
	private CheckBox _chkDetailReport;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grpSearch")]
	private GroupBox _grpSearch;

	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[AccessedThroughProperty("lblShopName")]
	private Label _lblShopName;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("pnlDetailHiding")]
	private Panel _pnlDetailHiding;

	[AccessedThroughProperty("grpShopCashDiffDetail")]
	private GroupBox _grpShopCashDiffDetail;

	[AccessedThroughProperty("btnCashDifferenceAtTillDetail")]
	private Button _btnCashDifferenceAtTillDetail;

	[AccessedThroughProperty("lblCashDiffAtShop")]
	private Label _lblCashDiffAtShop;

	[AccessedThroughProperty("lblCashDifferenceAtTill")]
	private Label _lblCashDifferenceAtTill;

	[AccessedThroughProperty("txtCashDifferenceAtTill")]
	private TextBox _txtCashDifferenceAtTill;

	[AccessedThroughProperty("txtTotalCashDifference")]
	private TextBox _txtTotalCashDifference;

	[AccessedThroughProperty("txtCashDifferenceAtShop")]
	private TextBox _txtCashDifferenceAtShop;

	[AccessedThroughProperty("totalCashDifference")]
	private Label _totalCashDifference;

	[AccessedThroughProperty("grpShopCashDetail")]
	private GroupBox _grpShopCashDetail;

	[AccessedThroughProperty("btnClosingCashInTillsDetail")]
	private Button _btnClosingCashInTillsDetail;

	[AccessedThroughProperty("txtTotalCashAtShop")]
	private TextBox _txtTotalCashAtShop;

	[AccessedThroughProperty("lblTotalCashAtShop")]
	private Label _lblTotalCashAtShop;

	[AccessedThroughProperty("txtClosingCashInTills")]
	private TextBox _txtClosingCashInTills;

	[AccessedThroughProperty("lblClosingCashIntills")]
	private Label _lblClosingCashIntills;

	[AccessedThroughProperty("txtClosingCashInShop")]
	private TextBox _txtClosingCashInShop;

	[AccessedThroughProperty("lblClosingCashInShop")]
	private Label _lblClosingCashInShop;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("txtOtherOutFlow")]
	private TextBox _txtOtherOutFlow;

	[AccessedThroughProperty("lblOtherOutFlow")]
	private Label _lblOtherOutFlow;

	[AccessedThroughProperty("txtTotalOutFlow")]
	private TextBox _txtTotalOutFlow;

	[AccessedThroughProperty("btn_cashtoPOS")]
	private Button _btn_cashtoPOS;

	[AccessedThroughProperty("lblTotaloutFlow")]
	private Label _lblTotaloutFlow;

	[AccessedThroughProperty("txtCashToBank")]
	private TextBox _txtCashToBank;

	[AccessedThroughProperty("lblCashtoBank")]
	private Label _lblCashtoBank;

	[AccessedThroughProperty("txtCashToHO")]
	private TextBox _txtCashToHO;

	[AccessedThroughProperty("txtCashtoPOS")]
	private TextBox _txtCashtoPOS;

	[AccessedThroughProperty("lblCashtoHo")]
	private Label _lblCashtoHo;

	[AccessedThroughProperty("txtSupplierPayment")]
	private TextBox _txtSupplierPayment;

	[AccessedThroughProperty("lblCashToPOS")]
	private Label _lblCashToPOS;

	[AccessedThroughProperty("lblSupplierPayment")]
	private Label _lblSupplierPayment;

	[AccessedThroughProperty("txtExpenses")]
	private TextBox _txtExpenses;

	[AccessedThroughProperty("lblExpenses")]
	private Label _lblExpenses;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtOtherInFlow")]
	private TextBox _txtOtherInFlow;

	[AccessedThroughProperty("lblOtherInFlow")]
	private Label _lblOtherInFlow;

	[AccessedThroughProperty("txtMiscIncome")]
	private TextBox _txtMiscIncome;

	[AccessedThroughProperty("lblMiscIncome")]
	private Label _lblMiscIncome;

	[AccessedThroughProperty("btnPOSSubmittedCashDetail")]
	private Button _btnPOSSubmittedCashDetail;

	[AccessedThroughProperty("txtTotalInflow")]
	private TextBox _txtTotalInflow;

	[AccessedThroughProperty("txtPOSSubmittedCash")]
	private TextBox _txtPOSSubmittedCash;

	[AccessedThroughProperty("lblTotalInflow")]
	private Label _lblTotalInflow;

	[AccessedThroughProperty("lblPOSSubmittedCash")]
	private Label _lblPOSSubmittedCash;

	[AccessedThroughProperty("txtFromBank")]
	private TextBox _txtFromBank;

	[AccessedThroughProperty("btnSkimmedCashDetail")]
	private Button _btnSkimmedCashDetail;

	[AccessedThroughProperty("lblFromBank")]
	private Label _lblFromBank;

	[AccessedThroughProperty("txtFromHO")]
	private TextBox _txtFromHO;

	[AccessedThroughProperty("lblFromHO")]
	private Label _lblFromHO;

	[AccessedThroughProperty("txtCustomerReceipt")]
	private TextBox _txtCustomerReceipt;

	[AccessedThroughProperty("lblCustomerReceiptAndFee")]
	private Label _lblCustomerReceiptAndFee;

	[AccessedThroughProperty("txtSkimmedCash")]
	private TextBox _txtSkimmedCash;

	[AccessedThroughProperty("lblSkimmedCash")]
	private Label _lblSkimmedCash;

	[AccessedThroughProperty("pnlWipeData")]
	private Panel _pnlWipeData;

	[AccessedThroughProperty("btnDeleteData")]
	private Button _btnDeleteData;

	[AccessedThroughProperty("dtpDeleteData")]
	private DateTimePicker _dtpDeleteData;

	[AccessedThroughProperty("lbldeletedata")]
	private Label _lbldeletedata;

	[AccessedThroughProperty("btnTouchPOS")]
	private Button _btnTouchPOS;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("lblOpeningDAte")]
	private Label _lblOpeningDAte;

	[AccessedThroughProperty("dtOpeningDate")]
	private DateTimePicker _dtOpeningDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("SRLabel")]
	private Label _SRLabel;

	[AccessedThroughProperty("POSReportBox")]
	private GroupBox _POSReportBox;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("rptlandscapeReport")]
	private ToolStripMenuItem _rptlandscapeReport;

	[AccessedThroughProperty("GenerateZReport")]
	private ToolStripMenuItem _GenerateZReport;

	[AccessedThroughProperty("rpt3inchReport")]
	private ToolStripMenuItem _rpt3inchReport;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("btnPrint1")]
	private ToolStripSplitButton _btnPrint1;

	[AccessedThroughProperty("ToolStripMenuItem1")]
	private ToolStripMenuItem _ToolStripMenuItem1;

	[AccessedThroughProperty("rpt3inchReport1")]
	private ToolStripMenuItem _rpt3inchReport1;

	[AccessedThroughProperty("chkDetailReport1")]
	private CheckBox _chkDetailReport1;

	[AccessedThroughProperty("rpt3inchReportMalaysia")]
	private ToolStripMenuItem _rpt3inchReportMalaysia;

	private ShopCashManagmentDAL objDal;

	private DataTable mobjDTShopCash;

	private ShopCashManagment mobjModel;

	private NameValueCollection mobjControlList;

	private double Id;

	private double shopcashid;

	private int shopId;

	private int shpcashid;

	private ShopCashManagment OpenShop;

	private SMSConfigurationDAL objdall;

	private bool Confirmation;

	private DateTime PosOpeningTime;

	private string FocusedControl;

	private Process OSK;

	public const int DTM_FIRST = 4096;

	public const int DTM_GETMONTHCAL = 4104;

	private const int McmFirst = 4096;

	private const int McmGetminreqrect = 4105;

	internal virtual TabControl tabShopCashManagement
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabShopCashManagement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabShopCashManagement_SelectedIndexChanged;
			if (_tabShopCashManagement != null)
			{
				_tabShopCashManagement.SelectedIndexChanged -= value2;
			}
			_tabShopCashManagement = value;
			if (_tabShopCashManagement != null)
			{
				_tabShopCashManagement.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage tabPgNewShopCashManagment
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgNewShopCashManagment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgNewShopCashManagment = value;
		}
	}

	internal virtual TabPage tabpgSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgSearch = value;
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
			EventHandler value3 = grdAllRecords_DoubleClick;
			EventHandler value4 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.Click -= value3;
				_grdAllRecords.DoubleClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.Click += value3;
				_grdAllRecords.DoubleClick += value4;
			}
		}
	}

	internal virtual Label lblOpeningCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningCash = value;
		}
	}

	internal virtual Button btnCashcounted
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCashcounted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCashcounted_Click;
			if (_btnCashcounted != null)
			{
				_btnCashcounted.Click -= value2;
			}
			_btnCashcounted = value;
			if (_btnCashcounted != null)
			{
				_btnCashcounted.Click += value2;
			}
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

	internal virtual TextBox txtCashSubmmitedToHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashSubmmitedToHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCashSubmmitedToHO_KeyPress;
			EventHandler value3 = txtCashSubmmitedToHO_TextChanged;
			EventHandler value4 = txtCashSubmmitedToHO_GotFocus;
			if (_txtCashSubmmitedToHO != null)
			{
				_txtCashSubmmitedToHO.KeyPress -= value2;
				_txtCashSubmmitedToHO.TextChanged -= value3;
				_txtCashSubmmitedToHO.GotFocus -= value4;
			}
			_txtCashSubmmitedToHO = value;
			if (_txtCashSubmmitedToHO != null)
			{
				_txtCashSubmmitedToHO.KeyPress += value2;
				_txtCashSubmmitedToHO.TextChanged += value3;
				_txtCashSubmmitedToHO.GotFocus += value4;
			}
		}
	}

	internal virtual TextBox txtCashSubmittedToBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashSubmittedToBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCashSubmittedToBank_KeyPress;
			EventHandler value3 = txtCashSubmittedToBank_TextChanged;
			EventHandler value4 = txtCashSubmittedToBank_GotFocus;
			if (_txtCashSubmittedToBank != null)
			{
				_txtCashSubmittedToBank.KeyPress -= value2;
				_txtCashSubmittedToBank.TextChanged -= value3;
				_txtCashSubmittedToBank.GotFocus -= value4;
			}
			_txtCashSubmittedToBank = value;
			if (_txtCashSubmittedToBank != null)
			{
				_txtCashSubmittedToBank.KeyPress += value2;
				_txtCashSubmittedToBank.TextChanged += value3;
				_txtCashSubmittedToBank.GotFocus += value4;
			}
		}
	}

	internal virtual Label lblCashSubmitedtoHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashSubmitedtoHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashSubmitedtoHO = value;
		}
	}

	internal virtual Label lblCashSubmittedTobank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashSubmittedTobank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashSubmittedTobank = value;
		}
	}

	internal virtual TextBox txtCashCounted
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashCounted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCashCounted_KeyPress;
			EventHandler value3 = txtCashCounted_LostFocus;
			EventHandler value4 = txtCashCounted_GotFocus;
			EventHandler value5 = txtCashCounted_TextChanged;
			if (_txtCashCounted != null)
			{
				_txtCashCounted.KeyPress -= value2;
				_txtCashCounted.LostFocus -= value3;
				_txtCashCounted.GotFocus -= value4;
				_txtCashCounted.TextChanged -= value5;
			}
			_txtCashCounted = value;
			if (_txtCashCounted != null)
			{
				_txtCashCounted.KeyPress += value2;
				_txtCashCounted.LostFocus += value3;
				_txtCashCounted.GotFocus += value4;
				_txtCashCounted.TextChanged += value5;
			}
		}
	}

	internal virtual Label lblCashCounted
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashCounted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashCounted = value;
		}
	}

	internal virtual TextBox txtOpeningCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpeningCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpeningCash = value;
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

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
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

	internal virtual TextBox txtDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDifference = value;
		}
	}

	internal virtual Label lblDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDifference = value;
		}
	}

	internal virtual TextBox txtCashSubmitted
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashSubmitted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashSubmitted = value;
		}
	}

	internal virtual TextBox txtPhysicalCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhysicalCash_TextChanged;
			if (_txtPhysicalCash != null)
			{
				_txtPhysicalCash.TextChanged -= value2;
			}
			_txtPhysicalCash = value;
			if (_txtPhysicalCash != null)
			{
				_txtPhysicalCash.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblPhysicalCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhysicalCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhysicalCash = value;
		}
	}

	internal virtual TextBox txtSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSystemCash = value;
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

	internal virtual Label lblSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSystemCash = value;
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

	internal virtual Panel pnlDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlDetail = value;
		}
	}

	internal virtual Button btnShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowDetail_Click;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click -= value2;
			}
			_btnShowDetail = value;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSystemCashes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSystemCashes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSystemCashes = value;
		}
	}

	internal virtual TextBox txtTotalOutflo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalOutflo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalOutflo = value;
		}
	}

	internal virtual Label lblTotalOutflows
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalOutflows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalOutflows = value;
		}
	}

	internal virtual TextBox txtTotalInflo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalInflo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalInflo = value;
		}
	}

	internal virtual Label lblTotalFlows
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalFlows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalFlows = value;
		}
	}

	internal virtual Label lblEqual
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEqual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEqual = value;
		}
	}

	internal virtual Label lblPlus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPlus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPlus = value;
		}
	}

	internal virtual Label lbimin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbimin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbimin = value;
		}
	}

	internal virtual Label lblClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingDate = value;
		}
	}

	internal virtual DateTimePicker dtClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtClosingDate_Leave;
			EventHandler value3 = dtOpeningDate_DropDown;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.Leave -= value2;
				_dtClosingDate.DropDown -= value3;
			}
			_dtClosingDate = value;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.Leave += value2;
				_dtClosingDate.DropDown += value3;
			}
		}
	}

	internal virtual CheckBox chkDetailReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDetailReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDetailReport_CheckedChanged;
			if (_chkDetailReport != null)
			{
				_chkDetailReport.CheckedChanged -= value2;
			}
			_chkDetailReport = value;
			if (_chkDetailReport != null)
			{
				_chkDetailReport.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual GroupBox grpSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearch = value;
		}
	}

	internal virtual GroupBox grpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDate = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtOpeningDate_DropDown;
			if (_dtpFrom != null)
			{
				_dtpFrom.DropDown -= value2;
			}
			_dtpFrom = value;
			if (_dtpFrom != null)
			{
				_dtpFrom.DropDown += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtOpeningDate_DropDown;
			if (_dtpTo != null)
			{
				_dtpTo.DropDown -= value2;
			}
			_dtpTo = value;
			if (_dtpTo != null)
			{
				_dtpTo.DropDown += value2;
			}
		}
	}

	internal virtual Label lblTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTo = value;
		}
	}

	internal virtual Label lblFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFrom = value;
		}
	}

	internal virtual Label lblShopName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopName = value;
		}
	}

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlShop_SelectedIndexChanged;
			if (_ddlShop != null)
			{
				_ddlShop.SelectedIndexChanged -= value2;
			}
			_ddlShop = value;
			if (_ddlShop != null)
			{
				_ddlShop.SelectedIndexChanged += value2;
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

	internal virtual Panel pnlDetailHiding
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDetailHiding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlDetailHiding = value;
		}
	}

	internal virtual GroupBox grpShopCashDiffDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopCashDiffDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopCashDiffDetail = value;
		}
	}

	internal virtual Button btnCashDifferenceAtTillDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCashDifferenceAtTillDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCashDifferenceAtTillDetail_Click;
			if (_btnCashDifferenceAtTillDetail != null)
			{
				_btnCashDifferenceAtTillDetail.Click -= value2;
			}
			_btnCashDifferenceAtTillDetail = value;
			if (_btnCashDifferenceAtTillDetail != null)
			{
				_btnCashDifferenceAtTillDetail.Click += value2;
			}
		}
	}

	internal virtual Label lblCashDiffAtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashDiffAtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashDiffAtShop = value;
		}
	}

	internal virtual Label lblCashDifferenceAtTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashDifferenceAtTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashDifferenceAtTill = value;
		}
	}

	internal virtual TextBox txtCashDifferenceAtTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashDifferenceAtTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashDifferenceAtTill = value;
		}
	}

	internal virtual TextBox txtTotalCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalCashDifference = value;
		}
	}

	internal virtual TextBox txtCashDifferenceAtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashDifferenceAtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashDifferenceAtShop = value;
		}
	}

	internal virtual Label totalCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _totalCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_totalCashDifference = value;
		}
	}

	internal virtual GroupBox grpShopCashDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopCashDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopCashDetail = value;
		}
	}

	internal virtual Button btnClosingCashInTillsDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClosingCashInTillsDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClosingCashInTillsDetail_Click;
			if (_btnClosingCashInTillsDetail != null)
			{
				_btnClosingCashInTillsDetail.Click -= value2;
			}
			_btnClosingCashInTillsDetail = value;
			if (_btnClosingCashInTillsDetail != null)
			{
				_btnClosingCashInTillsDetail.Click += value2;
			}
		}
	}

	internal virtual TextBox txtTotalCashAtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalCashAtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalCashAtShop = value;
		}
	}

	internal virtual Label lblTotalCashAtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalCashAtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalCashAtShop = value;
		}
	}

	internal virtual TextBox txtClosingCashInTills
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingCashInTills;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingCashInTills = value;
		}
	}

	internal virtual Label lblClosingCashIntills
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingCashIntills;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingCashIntills = value;
		}
	}

	internal virtual TextBox txtClosingCashInShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingCashInShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingCashInShop = value;
		}
	}

	internal virtual Label lblClosingCashInShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingCashInShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingCashInShop = value;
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

	internal virtual TextBox txtOtherOutFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOtherOutFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOtherOutFlow = value;
		}
	}

	internal virtual Label lblOtherOutFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOtherOutFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOtherOutFlow = value;
		}
	}

	internal virtual TextBox txtTotalOutFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalOutFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalOutFlow = value;
		}
	}

	internal virtual Button btn_cashtoPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_cashtoPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_cashtoPOS_Click;
			if (_btn_cashtoPOS != null)
			{
				_btn_cashtoPOS.Click -= value2;
			}
			_btn_cashtoPOS = value;
			if (_btn_cashtoPOS != null)
			{
				_btn_cashtoPOS.Click += value2;
			}
		}
	}

	internal virtual Label lblTotaloutFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotaloutFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotaloutFlow = value;
		}
	}

	internal virtual TextBox txtCashToBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashToBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashToBank = value;
		}
	}

	internal virtual Label lblCashtoBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashtoBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashtoBank = value;
		}
	}

	internal virtual TextBox txtCashToHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashToHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashToHO = value;
		}
	}

	internal virtual TextBox txtCashtoPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashtoPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashtoPOS = value;
		}
	}

	internal virtual Label lblCashtoHo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashtoHo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashtoHo = value;
		}
	}

	internal virtual TextBox txtSupplierPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSupplierPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSupplierPayment = value;
		}
	}

	internal virtual Label lblCashToPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashToPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashToPOS = value;
		}
	}

	internal virtual Label lblSupplierPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierPayment = value;
		}
	}

	internal virtual TextBox txtExpenses
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtExpenses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtExpenses = value;
		}
	}

	internal virtual Label lblExpenses
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExpenses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExpenses = value;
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

	internal virtual TextBox txtOtherInFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOtherInFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOtherInFlow = value;
		}
	}

	internal virtual Label lblOtherInFlow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOtherInFlow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOtherInFlow = value;
		}
	}

	internal virtual TextBox txtMiscIncome
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMiscIncome;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMiscIncome = value;
		}
	}

	internal virtual Label lblMiscIncome
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMiscIncome;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMiscIncome = value;
		}
	}

	internal virtual Button btnPOSSubmittedCashDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOSSubmittedCashDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPOSSubmittedCashDetail_Click;
			if (_btnPOSSubmittedCashDetail != null)
			{
				_btnPOSSubmittedCashDetail.Click -= value2;
			}
			_btnPOSSubmittedCashDetail = value;
			if (_btnPOSSubmittedCashDetail != null)
			{
				_btnPOSSubmittedCashDetail.Click += value2;
			}
		}
	}

	internal virtual TextBox txtTotalInflow
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalInflow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalInflow = value;
		}
	}

	internal virtual TextBox txtPOSSubmittedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSSubmittedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPOSSubmittedCash = value;
		}
	}

	internal virtual Label lblTotalInflow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalInflow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalInflow = value;
		}
	}

	internal virtual Label lblPOSSubmittedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSSubmittedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSSubmittedCash = value;
		}
	}

	internal virtual TextBox txtFromBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFromBank = value;
		}
	}

	internal virtual Button btnSkimmedCashDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSkimmedCashDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSkimmedCashDetail_Click;
			if (_btnSkimmedCashDetail != null)
			{
				_btnSkimmedCashDetail.Click -= value2;
			}
			_btnSkimmedCashDetail = value;
			if (_btnSkimmedCashDetail != null)
			{
				_btnSkimmedCashDetail.Click += value2;
			}
		}
	}

	internal virtual Label lblFromBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromBank = value;
		}
	}

	internal virtual TextBox txtFromHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFromHO = value;
		}
	}

	internal virtual Label lblFromHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromHO = value;
		}
	}

	internal virtual TextBox txtCustomerReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerReceipt = value;
		}
	}

	internal virtual Label lblCustomerReceiptAndFee
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerReceiptAndFee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerReceiptAndFee = value;
		}
	}

	internal virtual TextBox txtSkimmedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSkimmedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSkimmedCash = value;
		}
	}

	internal virtual Label lblSkimmedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSkimmedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSkimmedCash = value;
		}
	}

	internal virtual Panel pnlWipeData
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlWipeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlWipeData = value;
		}
	}

	internal virtual Button btnDeleteData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteData_Click;
			if (_btnDeleteData != null)
			{
				_btnDeleteData.Click -= value2;
			}
			_btnDeleteData = value;
			if (_btnDeleteData != null)
			{
				_btnDeleteData.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDeleteData
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeleteData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeleteData = value;
		}
	}

	internal virtual Label lbldeletedata
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbldeletedata;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbldeletedata = value;
		}
	}

	internal virtual Button btnTouchPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTouchPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTouchPOS_Click;
			if (_btnTouchPOS != null)
			{
				_btnTouchPOS.Click -= value2;
			}
			_btnTouchPOS = value;
			if (_btnTouchPOS != null)
			{
				_btnTouchPOS.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual Label lblOpeningDAte
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningDAte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningDAte = value;
		}
	}

	internal virtual DateTimePicker dtOpeningDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtOpeningDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtOpeningDate_DropDown;
			EventHandler value3 = dtOpeningDate_ValueChanged;
			if (_dtOpeningDate != null)
			{
				_dtOpeningDate.DropDown -= value2;
				_dtOpeningDate.Leave -= value3;
			}
			_dtOpeningDate = value;
			if (_dtOpeningDate != null)
			{
				_dtOpeningDate.DropDown += value2;
				_dtOpeningDate.Leave += value3;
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

	internal virtual Label SRLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _SRLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SRLabel = value;
		}
	}

	internal virtual GroupBox POSReportBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _POSReportBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_POSReportBox = value;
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

	internal virtual ToolStripMenuItem rptlandscapeReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rptlandscapeReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint_ButtonClick;
			if (_rptlandscapeReport != null)
			{
				_rptlandscapeReport.Click -= value2;
			}
			_rptlandscapeReport = value;
			if (_rptlandscapeReport != null)
			{
				_rptlandscapeReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GenerateZReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _GenerateZReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GenerateZReport_Click;
			if (_GenerateZReport != null)
			{
				_GenerateZReport.Click -= value2;
			}
			_GenerateZReport = value;
			if (_GenerateZReport != null)
			{
				_GenerateZReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rpt3inchReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rpt3inchReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint_ButtonClick;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click -= value2;
			}
			_rpt3inchReport = value;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click += value2;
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

	internal virtual ToolStripSplitButton btnPrint1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint1_ButtonClick;
			if (_btnPrint1 != null)
			{
				_btnPrint1.ButtonClick -= value2;
			}
			_btnPrint1 = value;
			if (_btnPrint1 != null)
			{
				_btnPrint1.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem1 = value;
		}
	}

	internal virtual ToolStripMenuItem rpt3inchReport1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rpt3inchReport1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint1_ButtonClick;
			if (_rpt3inchReport1 != null)
			{
				_rpt3inchReport1.Click -= value2;
			}
			_rpt3inchReport1 = value;
			if (_rpt3inchReport1 != null)
			{
				_rpt3inchReport1.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkDetailReport1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDetailReport1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDetailReport1_CheckedChanged;
			if (_chkDetailReport1 != null)
			{
				_chkDetailReport1.CheckedChanged -= value2;
			}
			_chkDetailReport1 = value;
			if (_chkDetailReport1 != null)
			{
				_chkDetailReport1.CheckedChanged += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rpt3inchReportMalaysia
	{
		[DebuggerNonUserCode]
		get
		{
			return _rpt3inchReportMalaysia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint_ButtonClick;
			if (_rpt3inchReportMalaysia != null)
			{
				_rpt3inchReportMalaysia.Click -= value2;
			}
			_rpt3inchReportMalaysia = value;
			if (_rpt3inchReportMalaysia != null)
			{
				_rpt3inchReportMalaysia.Click += value2;
			}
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
		this.tabShopCashManagement = new System.Windows.Forms.TabControl();
		this.tabPgNewShopCashManagment = new System.Windows.Forms.TabPage();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblOpeningDAte = new System.Windows.Forms.Label();
		this.dtOpeningDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.lblCashSubmitedtoHO = new System.Windows.Forms.Label();
		this.txtCashSubmmitedToHO = new System.Windows.Forms.TextBox();
		this.lblCashSubmittedTobank = new System.Windows.Forms.Label();
		this.txtPhysicalCash = new System.Windows.Forms.TextBox();
		this.txtCashSubmittedToBank = new System.Windows.Forms.TextBox();
		this.txtCashSubmitted = new System.Windows.Forms.TextBox();
		this.lblSystemCash = new System.Windows.Forms.Label();
		this.txtSystemCash = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.lblClosingDate = new System.Windows.Forms.Label();
		this.dtClosingDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblEqual = new System.Windows.Forms.Label();
		this.lblPlus = new System.Windows.Forms.Label();
		this.lbimin = new System.Windows.Forms.Label();
		this.txtDifference = new System.Windows.Forms.TextBox();
		this.btnShowDetail = new System.Windows.Forms.Button();
		this.lblDifference = new System.Windows.Forms.Label();
		this.lblPhysicalCash = new System.Windows.Forms.Label();
		this.txtSystemCashes = new System.Windows.Forms.TextBox();
		this.txtTotalOutflo = new System.Windows.Forms.TextBox();
		this.lblTotalOutflows = new System.Windows.Forms.Label();
		this.txtTotalInflo = new System.Windows.Forms.TextBox();
		this.lblTotalFlows = new System.Windows.Forms.Label();
		this.txtCashCounted = new System.Windows.Forms.TextBox();
		this.txtOpeningCash = new System.Windows.Forms.TextBox();
		this.lblOpeningCash = new System.Windows.Forms.Label();
		this.lblCashCounted = new System.Windows.Forms.Label();
		this.btnCashcounted = new System.Windows.Forms.Button();
		this.pnlDetail = new System.Windows.Forms.Panel();
		this.pnlDetailHiding = new System.Windows.Forms.Panel();
		this.grpShopCashDiffDetail = new System.Windows.Forms.GroupBox();
		this.btnCashDifferenceAtTillDetail = new System.Windows.Forms.Button();
		this.lblCashDiffAtShop = new System.Windows.Forms.Label();
		this.lblCashDifferenceAtTill = new System.Windows.Forms.Label();
		this.txtCashDifferenceAtTill = new System.Windows.Forms.TextBox();
		this.txtTotalCashDifference = new System.Windows.Forms.TextBox();
		this.txtCashDifferenceAtShop = new System.Windows.Forms.TextBox();
		this.totalCashDifference = new System.Windows.Forms.Label();
		this.grpShopCashDetail = new System.Windows.Forms.GroupBox();
		this.btnClosingCashInTillsDetail = new System.Windows.Forms.Button();
		this.txtTotalCashAtShop = new System.Windows.Forms.TextBox();
		this.lblTotalCashAtShop = new System.Windows.Forms.Label();
		this.txtClosingCashInTills = new System.Windows.Forms.TextBox();
		this.lblClosingCashIntills = new System.Windows.Forms.Label();
		this.txtClosingCashInShop = new System.Windows.Forms.TextBox();
		this.lblClosingCashInShop = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.txtOtherOutFlow = new System.Windows.Forms.TextBox();
		this.lblOtherOutFlow = new System.Windows.Forms.Label();
		this.txtTotalOutFlow = new System.Windows.Forms.TextBox();
		this.btn_cashtoPOS = new System.Windows.Forms.Button();
		this.lblTotaloutFlow = new System.Windows.Forms.Label();
		this.txtCashToBank = new System.Windows.Forms.TextBox();
		this.lblCashtoBank = new System.Windows.Forms.Label();
		this.txtCashToHO = new System.Windows.Forms.TextBox();
		this.txtCashtoPOS = new System.Windows.Forms.TextBox();
		this.lblCashtoHo = new System.Windows.Forms.Label();
		this.txtSupplierPayment = new System.Windows.Forms.TextBox();
		this.lblCashToPOS = new System.Windows.Forms.Label();
		this.lblSupplierPayment = new System.Windows.Forms.Label();
		this.txtExpenses = new System.Windows.Forms.TextBox();
		this.lblExpenses = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtOtherInFlow = new System.Windows.Forms.TextBox();
		this.lblOtherInFlow = new System.Windows.Forms.Label();
		this.txtMiscIncome = new System.Windows.Forms.TextBox();
		this.lblMiscIncome = new System.Windows.Forms.Label();
		this.btnPOSSubmittedCashDetail = new System.Windows.Forms.Button();
		this.txtTotalInflow = new System.Windows.Forms.TextBox();
		this.txtPOSSubmittedCash = new System.Windows.Forms.TextBox();
		this.lblTotalInflow = new System.Windows.Forms.Label();
		this.lblPOSSubmittedCash = new System.Windows.Forms.Label();
		this.txtFromBank = new System.Windows.Forms.TextBox();
		this.btnSkimmedCashDetail = new System.Windows.Forms.Button();
		this.lblFromBank = new System.Windows.Forms.Label();
		this.txtFromHO = new System.Windows.Forms.TextBox();
		this.lblFromHO = new System.Windows.Forms.Label();
		this.txtCustomerReceipt = new System.Windows.Forms.TextBox();
		this.lblCustomerReceiptAndFee = new System.Windows.Forms.Label();
		this.txtSkimmedCash = new System.Windows.Forms.TextBox();
		this.lblSkimmedCash = new System.Windows.Forms.Label();
		this.btnTouchPOS = new System.Windows.Forms.Button();
		this.pnlWipeData = new System.Windows.Forms.Panel();
		this.btnDeleteData = new System.Windows.Forms.Button();
		this.dtpDeleteData = new System.Windows.Forms.DateTimePicker();
		this.lbldeletedata = new System.Windows.Forms.Label();
		this.tabpgSearch = new System.Windows.Forms.TabPage();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.POSReportBox = new System.Windows.Forms.GroupBox();
		this.chkDetailReport1 = new System.Windows.Forms.CheckBox();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.btnPrint1 = new System.Windows.Forms.ToolStripSplitButton();
		this.ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.rpt3inchReport1 = new System.Windows.Forms.ToolStripMenuItem();
		this.SRLabel = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.grpDate = new System.Windows.Forms.GroupBox();
		this.lblTo = new System.Windows.Forms.Label();
		this.lblFrom = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.lblShopName = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnOSK = new System.Windows.Forms.Button();
		this.chkDetailReport = new System.Windows.Forms.CheckBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.rptlandscapeReport = new System.Windows.Forms.ToolStripMenuItem();
		this.rpt3inchReport = new System.Windows.Forms.ToolStripMenuItem();
		this.GenerateZReport = new System.Windows.Forms.ToolStripMenuItem();
		this.rpt3inchReportMalaysia = new System.Windows.Forms.ToolStripMenuItem();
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
		this.tabShopCashManagement.SuspendLayout();
		this.tabPgNewShopCashManagment.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.TableLayoutPanel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.pnlDetail.SuspendLayout();
		this.pnlDetailHiding.SuspendLayout();
		this.grpShopCashDiffDetail.SuspendLayout();
		this.grpShopCashDetail.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.pnlWipeData.SuspendLayout();
		this.tabpgSearch.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.POSReportBox.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.grpDate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.tabShopCashManagement.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabShopCashManagement.Controls.Add(this.tabPgNewShopCashManagment);
		this.tabShopCashManagement.Controls.Add(this.tabpgSearch);
		System.Windows.Forms.TabControl tabControl = this.tabShopCashManagement;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabShopCashManagement;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabShopCashManagement.Name = "tabShopCashManagement";
		this.tabShopCashManagement.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl3 = this.tabShopCashManagement;
		System.Drawing.Size size = new System.Drawing.Size(1028, 551);
		tabControl3.Size = size;
		this.tabShopCashManagement.TabIndex = 0;
		this.tabPgNewShopCashManagment.Controls.Add(this.FlowLayoutPanel1);
		System.Windows.Forms.TabPage tabPage = this.tabPgNewShopCashManagment;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgNewShopCashManagment.Name = "tabPgNewShopCashManagment";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgNewShopCashManagment;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgNewShopCashManagment;
		size = new System.Drawing.Size(1020, 525);
		tabPage3.Size = size;
		this.tabPgNewShopCashManagment.TabIndex = 0;
		this.tabPgNewShopCashManagment.Text = "New Shop Cash Management";
		this.tabPgNewShopCashManagment.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.FlowLayoutPanel1.Controls.Add(this.TableLayoutPanel1);
		this.FlowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(3, 3);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(1014, 519);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 0;
		this.FlowLayoutPanel1.WrapContents = false;
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3998f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.6002f));
		this.TableLayoutPanel1.Controls.Add(this.Panel2, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.pnlDetail, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		location = new System.Drawing.Point(3, 3);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 209f));
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		size = new System.Drawing.Size(1006, 513);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 8;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.Panel2.Controls.Add(this.lblOpeningDAte);
		this.Panel2.Controls.Add(this.dtOpeningDate);
		this.Panel2.Controls.Add(this.GroupBox4);
		this.Panel2.Controls.Add(this.lblClosingDate);
		this.Panel2.Controls.Add(this.dtClosingDate);
		this.Panel2.Controls.Add(this.GroupBox2);
		this.Panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(3, 3);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(330, 507);
		panel2.Size = size;
		this.Panel2.TabIndex = 9;
		this.lblOpeningDAte.AutoSize = true;
		System.Windows.Forms.Label label = this.lblOpeningDAte;
		location = new System.Drawing.Point(6, 5);
		label.Location = location;
		this.lblOpeningDAte.Name = "lblOpeningDAte";
		System.Windows.Forms.Label label2 = this.lblOpeningDAte;
		size = new System.Drawing.Size(91, 16);
		label2.Size = size;
		this.lblOpeningDAte.TabIndex = 42;
		this.lblOpeningDAte.Text = "Opening Date";
		this.dtOpeningDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtOpeningDate.Enabled = false;
		this.dtOpeningDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtOpeningDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtOpeningDate;
		location = new System.Drawing.Point(99, -2);
		dateTimePicker.Location = location;
		this.dtOpeningDate.Name = "dtOpeningDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtOpeningDate;
		size = new System.Drawing.Size(231, 27);
		dateTimePicker2.Size = size;
		this.dtOpeningDate.TabIndex = 41;
		this.GroupBox4.Controls.Add(this.Panel3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(7, 308);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(319, 188);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 40;
		this.GroupBox4.TabStop = false;
		this.Panel3.Controls.Add(this.lblCashSubmitedtoHO);
		this.Panel3.Controls.Add(this.txtCashSubmmitedToHO);
		this.Panel3.Controls.Add(this.lblCashSubmittedTobank);
		this.Panel3.Controls.Add(this.txtPhysicalCash);
		this.Panel3.Controls.Add(this.txtCashSubmittedToBank);
		this.Panel3.Controls.Add(this.txtCashSubmitted);
		this.Panel3.Controls.Add(this.lblSystemCash);
		this.Panel3.Controls.Add(this.txtSystemCash);
		this.Panel3.Controls.Add(this.Label14);
		this.Panel3.Controls.Add(this.Label16);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(1, 7);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(312, 175);
		panel4.Size = size;
		this.Panel3.TabIndex = 40;
		System.Windows.Forms.Label label3 = this.lblCashSubmitedtoHO;
		location = new System.Drawing.Point(2, 48);
		label3.Location = location;
		this.lblCashSubmitedtoHO.Name = "lblCashSubmitedtoHO";
		System.Windows.Forms.Label label4 = this.lblCashSubmitedtoHO;
		size = new System.Drawing.Size(121, 13);
		label4.Size = size;
		this.lblCashSubmitedtoHO.TabIndex = 20;
		this.lblCashSubmitedtoHO.Text = "Submitted To HO :";
		this.txtCashSubmmitedToHO.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCashSubmmitedToHO.HideSelection = false;
		System.Windows.Forms.TextBox textBox = this.txtCashSubmmitedToHO;
		location = new System.Drawing.Point(156, 43);
		textBox.Location = location;
		this.txtCashSubmmitedToHO.MaxLength = 12;
		this.txtCashSubmmitedToHO.Name = "txtCashSubmmitedToHO";
		System.Windows.Forms.TextBox textBox2 = this.txtCashSubmmitedToHO;
		size = new System.Drawing.Size(139, 27);
		textBox2.Size = size;
		this.txtCashSubmmitedToHO.TabIndex = 35;
		this.txtCashSubmmitedToHO.Tag = "IsRequired";
		this.txtCashSubmmitedToHO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCashSubmittedTobank.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblCashSubmittedTobank;
		location = new System.Drawing.Point(2, 14);
		label5.Location = location;
		this.lblCashSubmittedTobank.Name = "lblCashSubmittedTobank";
		System.Windows.Forms.Label label6 = this.lblCashSubmittedTobank;
		size = new System.Drawing.Size(128, 16);
		label6.Size = size;
		this.lblCashSubmittedTobank.TabIndex = 19;
		this.lblCashSubmittedTobank.Text = "Submitted To Bank :";
		this.txtPhysicalCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPhysicalCash;
		location = new System.Drawing.Point(156, 108);
		textBox3.Location = location;
		this.txtPhysicalCash.Name = "txtPhysicalCash";
		this.txtPhysicalCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtPhysicalCash;
		size = new System.Drawing.Size(139, 27);
		textBox4.Size = size;
		this.txtPhysicalCash.TabIndex = 13;
		this.txtPhysicalCash.TabStop = false;
		this.txtPhysicalCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashSubmittedToBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtCashSubmittedToBank;
		location = new System.Drawing.Point(156, 11);
		textBox5.Location = location;
		this.txtCashSubmittedToBank.MaxLength = 12;
		this.txtCashSubmittedToBank.Name = "txtCashSubmittedToBank";
		System.Windows.Forms.TextBox textBox6 = this.txtCashSubmittedToBank;
		size = new System.Drawing.Size(139, 27);
		textBox6.Size = size;
		this.txtCashSubmittedToBank.TabIndex = 34;
		this.txtCashSubmittedToBank.Tag = "IsRequired";
		this.txtCashSubmittedToBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashSubmitted.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtCashSubmitted;
		location = new System.Drawing.Point(156, 76);
		textBox7.Location = location;
		this.txtCashSubmitted.Name = "txtCashSubmitted";
		this.txtCashSubmitted.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCashSubmitted;
		size = new System.Drawing.Size(139, 27);
		textBox8.Size = size;
		this.txtCashSubmitted.TabIndex = 30;
		this.txtCashSubmitted.TabStop = false;
		this.txtCashSubmitted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblSystemCash.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblSystemCash;
		location = new System.Drawing.Point(4, 141);
		label7.Location = location;
		this.lblSystemCash.Name = "lblSystemCash";
		System.Windows.Forms.Label label8 = this.lblSystemCash;
		size = new System.Drawing.Size(93, 16);
		label8.Size = size;
		this.lblSystemCash.TabIndex = 9;
		this.lblSystemCash.Text = "System Cash :";
		this.lblSystemCash.Visible = false;
		this.txtSystemCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtSystemCash;
		location = new System.Drawing.Point(156, 140);
		textBox9.Location = location;
		this.txtSystemCash.Name = "txtSystemCash";
		this.txtSystemCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtSystemCash;
		size = new System.Drawing.Size(139, 27);
		textBox10.Size = size;
		this.txtSystemCash.TabIndex = 12;
		this.txtSystemCash.TabStop = false;
		this.txtSystemCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtSystemCash.Visible = false;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label14;
		location = new System.Drawing.Point(4, 81);
		label9.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label10 = this.Label14;
		size = new System.Drawing.Size(142, 16);
		label10.Size = size;
		this.Label14.TabIndex = 24;
		this.Label14.Text = "Total Cash Submitted :";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label16;
		location = new System.Drawing.Point(4, 111);
		label11.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label12 = this.Label16;
		size = new System.Drawing.Size(155, 16);
		label12.Size = size;
		this.Label16.TabIndex = 25;
		this.Label16.Text = "Closing Cash (Manager):";
		this.lblClosingDate.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblClosingDate;
		location = new System.Drawing.Point(6, 33);
		label13.Location = location;
		this.lblClosingDate.Name = "lblClosingDate";
		System.Windows.Forms.Label label14 = this.lblClosingDate;
		size = new System.Drawing.Size(88, 16);
		label14.Size = size;
		this.lblClosingDate.TabIndex = 39;
		this.lblClosingDate.Text = "Closing Date ";
		this.dtClosingDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtClosingDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtClosingDate;
		location = new System.Drawing.Point(99, 29);
		dateTimePicker3.Location = location;
		this.dtClosingDate.Name = "dtClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtClosingDate;
		size = new System.Drawing.Size(231, 27);
		dateTimePicker4.Size = size;
		this.dtClosingDate.TabIndex = 38;
		this.GroupBox2.Controls.Add(this.lblEqual);
		this.GroupBox2.Controls.Add(this.lblPlus);
		this.GroupBox2.Controls.Add(this.lbimin);
		this.GroupBox2.Controls.Add(this.txtDifference);
		this.GroupBox2.Controls.Add(this.btnShowDetail);
		this.GroupBox2.Controls.Add(this.lblDifference);
		this.GroupBox2.Controls.Add(this.lblPhysicalCash);
		this.GroupBox2.Controls.Add(this.txtSystemCashes);
		this.GroupBox2.Controls.Add(this.txtTotalOutflo);
		this.GroupBox2.Controls.Add(this.lblTotalOutflows);
		this.GroupBox2.Controls.Add(this.txtTotalInflo);
		this.GroupBox2.Controls.Add(this.lblTotalFlows);
		this.GroupBox2.Controls.Add(this.txtCashCounted);
		this.GroupBox2.Controls.Add(this.txtOpeningCash);
		this.GroupBox2.Controls.Add(this.lblOpeningCash);
		this.GroupBox2.Controls.Add(this.lblCashCounted);
		this.GroupBox2.Controls.Add(this.btnCashcounted);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(1, 56);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(324, 253);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Cash Summary";
		this.lblEqual.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblEqual;
		location = new System.Drawing.Point(266, 95);
		label15.Location = location;
		this.lblEqual.Name = "lblEqual";
		System.Windows.Forms.Label label16 = this.lblEqual;
		size = new System.Drawing.Size(15, 16);
		label16.Size = size;
		this.lblEqual.TabIndex = 39;
		this.lblEqual.Text = "=";
		this.lblPlus.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblPlus;
		location = new System.Drawing.Point(265, 33);
		label17.Location = location;
		this.lblPlus.Name = "lblPlus";
		System.Windows.Forms.Label label18 = this.lblPlus;
		size = new System.Drawing.Size(15, 16);
		label18.Size = size;
		this.lblPlus.TabIndex = 15;
		this.lblPlus.Text = "+";
		this.lbimin.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lbimin;
		location = new System.Drawing.Point(267, 67);
		label19.Location = location;
		this.lbimin.Name = "lbimin";
		System.Windows.Forms.Label label20 = this.lbimin;
		size = new System.Drawing.Size(12, 16);
		label20.Size = size;
		this.lbimin.TabIndex = 38;
		this.lbimin.Text = "-";
		this.txtDifference.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtDifference;
		location = new System.Drawing.Point(103, 168);
		textBox11.Location = location;
		this.txtDifference.Name = "txtDifference";
		this.txtDifference.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtDifference;
		size = new System.Drawing.Size(154, 27);
		textBox12.Size = size;
		this.txtDifference.TabIndex = 11;
		this.txtDifference.TabStop = false;
		this.txtDifference.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button = this.btnShowDetail;
		location = new System.Drawing.Point(103, 199);
		button.Location = location;
		this.btnShowDetail.Name = "btnShowDetail";
		System.Windows.Forms.Button button2 = this.btnShowDetail;
		size = new System.Drawing.Size(100, 46);
		button2.Size = size;
		this.btnShowDetail.TabIndex = 37;
		this.btnShowDetail.Text = "Show Detail";
		this.btnShowDetail.UseVisualStyleBackColor = true;
		this.lblDifference.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblDifference;
		location = new System.Drawing.Point(1, 169);
		label21.Location = location;
		this.lblDifference.Name = "lblDifference";
		System.Windows.Forms.Label label22 = this.lblDifference;
		size = new System.Drawing.Size(109, 16);
		label22.Size = size;
		this.lblDifference.TabIndex = 10;
		this.lblDifference.Text = "Cash Difference :";
		this.lblPhysicalCash.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblPhysicalCash;
		location = new System.Drawing.Point(2, 111);
		label23.Location = location;
		this.lblPhysicalCash.Name = "lblPhysicalCash";
		System.Windows.Forms.Label label24 = this.lblPhysicalCash;
		size = new System.Drawing.Size(93, 16);
		label24.Size = size;
		this.lblPhysicalCash.TabIndex = 8;
		this.lblPhysicalCash.Text = "System Cash :";
		this.txtSystemCashes.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtSystemCashes;
		location = new System.Drawing.Point(103, 107);
		textBox13.Location = location;
		this.txtSystemCashes.Name = "txtSystemCashes";
		this.txtSystemCashes.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtSystemCashes;
		size = new System.Drawing.Size(154, 27);
		textBox14.Size = size;
		this.txtSystemCashes.TabIndex = 11;
		this.txtSystemCashes.TabStop = false;
		this.txtSystemCashes.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtTotalOutflo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtTotalOutflo;
		location = new System.Drawing.Point(103, 76);
		textBox15.Location = location;
		this.txtTotalOutflo.Name = "txtTotalOutflo";
		this.txtTotalOutflo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtTotalOutflo;
		size = new System.Drawing.Size(154, 27);
		textBox16.Size = size;
		this.txtTotalOutflo.TabIndex = 11;
		this.txtTotalOutflo.TabStop = false;
		this.txtTotalOutflo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTotalOutflows.AutoSize = true;
		this.lblTotalOutflows.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label25 = this.lblTotalOutflows;
		location = new System.Drawing.Point(1, 79);
		label25.Location = location;
		this.lblTotalOutflows.Name = "lblTotalOutflows";
		System.Windows.Forms.Label label26 = this.lblTotalOutflows;
		size = new System.Drawing.Size(91, 16);
		label26.Size = size;
		this.lblTotalOutflows.TabIndex = 10;
		this.lblTotalOutflows.Text = "Total Outflow :";
		this.txtTotalInflo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtTotalInflo;
		location = new System.Drawing.Point(103, 44);
		textBox17.Location = location;
		this.txtTotalInflo.Name = "txtTotalInflo";
		this.txtTotalInflo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtTotalInflo;
		size = new System.Drawing.Size(154, 27);
		textBox18.Size = size;
		this.txtTotalInflo.TabIndex = 11;
		this.txtTotalInflo.TabStop = false;
		this.txtTotalInflo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTotalFlows.AutoSize = true;
		this.lblTotalFlows.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label27 = this.lblTotalFlows;
		location = new System.Drawing.Point(1, 47);
		label27.Location = location;
		this.lblTotalFlows.Name = "lblTotalFlows";
		System.Windows.Forms.Label label28 = this.lblTotalFlows;
		size = new System.Drawing.Size(81, 16);
		label28.Size = size;
		this.lblTotalFlows.TabIndex = 10;
		this.lblTotalFlows.Text = "Total Inflow :";
		this.txtCashCounted.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtCashCounted;
		location = new System.Drawing.Point(103, 137);
		textBox19.Location = location;
		this.txtCashCounted.MaxLength = 12;
		this.txtCashCounted.Name = "txtCashCounted";
		System.Windows.Forms.TextBox textBox20 = this.txtCashCounted;
		size = new System.Drawing.Size(154, 27);
		textBox20.Size = size;
		this.txtCashCounted.TabIndex = 37;
		this.txtCashCounted.Tag = "IsRequired";
		this.txtCashCounted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpeningCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtOpeningCash;
		location = new System.Drawing.Point(103, 13);
		textBox21.Location = location;
		this.txtOpeningCash.Name = "txtOpeningCash";
		this.txtOpeningCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtOpeningCash;
		size = new System.Drawing.Size(154, 27);
		textBox22.Size = size;
		this.txtOpeningCash.TabIndex = 14;
		this.txtOpeningCash.TabStop = false;
		this.txtOpeningCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblOpeningCash.AccessibleDescription = "true";
		this.lblOpeningCash.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblOpeningCash;
		location = new System.Drawing.Point(0, 16);
		label29.Location = location;
		this.lblOpeningCash.Name = "lblOpeningCash";
		System.Windows.Forms.Label label30 = this.lblOpeningCash;
		size = new System.Drawing.Size(99, 16);
		label30.Size = size;
		this.lblOpeningCash.TabIndex = 7;
		this.lblOpeningCash.Text = "Opening Cash :";
		this.lblCashCounted.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblCashCounted;
		location = new System.Drawing.Point(1, 138);
		label31.Location = location;
		this.lblCashCounted.Name = "lblCashCounted";
		System.Windows.Forms.Label label32 = this.lblCashCounted;
		size = new System.Drawing.Size(99, 16);
		label32.Size = size;
		this.lblCashCounted.TabIndex = 23;
		this.lblCashCounted.Text = "Physical Cash :";
		System.Windows.Forms.Button button3 = this.btnCashcounted;
		location = new System.Drawing.Point(261, 137);
		button3.Location = location;
		this.btnCashcounted.Name = "btnCashcounted";
		System.Windows.Forms.Button button4 = this.btnCashcounted;
		size = new System.Drawing.Size(56, 27);
		button4.Size = size;
		this.btnCashcounted.TabIndex = 36;
		this.btnCashcounted.Text = "Detail";
		this.btnCashcounted.UseVisualStyleBackColor = true;
		this.pnlDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pnlDetail.Controls.Add(this.pnlDetailHiding);
		this.pnlDetail.Controls.Add(this.btnTouchPOS);
		this.pnlDetail.Controls.Add(this.pnlWipeData);
		System.Windows.Forms.Panel panel5 = this.pnlDetail;
		location = new System.Drawing.Point(339, 3);
		panel5.Location = location;
		this.pnlDetail.Name = "pnlDetail";
		System.Windows.Forms.Panel panel6 = this.pnlDetail;
		size = new System.Drawing.Size(664, 507);
		panel6.Size = size;
		this.pnlDetail.TabIndex = 10;
		this.pnlDetailHiding.Controls.Add(this.grpShopCashDiffDetail);
		this.pnlDetailHiding.Controls.Add(this.grpShopCashDetail);
		this.pnlDetailHiding.Controls.Add(this.GroupBox5);
		System.Windows.Forms.Panel panel7 = this.pnlDetailHiding;
		location = new System.Drawing.Point(3, 55);
		panel7.Location = location;
		this.pnlDetailHiding.Name = "pnlDetailHiding";
		System.Windows.Forms.Panel panel8 = this.pnlDetailHiding;
		size = new System.Drawing.Size(669, 435);
		panel8.Size = size;
		this.pnlDetailHiding.TabIndex = 10;
		this.pnlDetailHiding.Visible = false;
		this.grpShopCashDiffDetail.Controls.Add(this.btnCashDifferenceAtTillDetail);
		this.grpShopCashDiffDetail.Controls.Add(this.lblCashDiffAtShop);
		this.grpShopCashDiffDetail.Controls.Add(this.lblCashDifferenceAtTill);
		this.grpShopCashDiffDetail.Controls.Add(this.txtCashDifferenceAtTill);
		this.grpShopCashDiffDetail.Controls.Add(this.txtTotalCashDifference);
		this.grpShopCashDiffDetail.Controls.Add(this.txtCashDifferenceAtShop);
		this.grpShopCashDiffDetail.Controls.Add(this.totalCashDifference);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopCashDiffDetail;
		location = new System.Drawing.Point(335, 297);
		groupBox5.Location = location;
		this.grpShopCashDiffDetail.Name = "grpShopCashDiffDetail";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopCashDiffDetail;
		size = new System.Drawing.Size(323, 125);
		groupBox6.Size = size;
		this.grpShopCashDiffDetail.TabIndex = 10;
		this.grpShopCashDiffDetail.TabStop = false;
		this.grpShopCashDiffDetail.Text = "Shop Cash Difference Detail";
		System.Windows.Forms.Button button5 = this.btnCashDifferenceAtTillDetail;
		location = new System.Drawing.Point(136, 47);
		button5.Location = location;
		this.btnCashDifferenceAtTillDetail.Name = "btnCashDifferenceAtTillDetail";
		System.Windows.Forms.Button button6 = this.btnCashDifferenceAtTillDetail;
		size = new System.Drawing.Size(50, 28);
		button6.Size = size;
		this.btnCashDifferenceAtTillDetail.TabIndex = 16;
		this.btnCashDifferenceAtTillDetail.Text = "Detail";
		this.btnCashDifferenceAtTillDetail.UseVisualStyleBackColor = true;
		this.lblCashDiffAtShop.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblCashDiffAtShop;
		location = new System.Drawing.Point(6, 19);
		label33.Location = location;
		this.lblCashDiffAtShop.Name = "lblCashDiffAtShop";
		System.Windows.Forms.Label label34 = this.lblCashDiffAtShop;
		size = new System.Drawing.Size(130, 13);
		label34.Size = size;
		this.lblCashDiffAtShop.TabIndex = 17;
		this.lblCashDiffAtShop.Text = "Cash Difference At Shop :";
		this.lblCashDifferenceAtTill.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblCashDifferenceAtTill;
		location = new System.Drawing.Point(6, 50);
		label35.Location = location;
		this.lblCashDifferenceAtTill.Name = "lblCashDifferenceAtTill";
		System.Windows.Forms.Label label36 = this.lblCashDifferenceAtTill;
		size = new System.Drawing.Size(118, 13);
		label36.Size = size;
		this.lblCashDifferenceAtTill.TabIndex = 21;
		this.lblCashDifferenceAtTill.Text = "Cash Difference At Till :";
		this.txtCashDifferenceAtTill.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtCashDifferenceAtTill;
		location = new System.Drawing.Point(188, 48);
		textBox23.Location = location;
		this.txtCashDifferenceAtTill.Name = "txtCashDifferenceAtTill";
		this.txtCashDifferenceAtTill.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtCashDifferenceAtTill;
		size = new System.Drawing.Size(131, 27);
		textBox24.Size = size;
		this.txtCashDifferenceAtTill.TabIndex = 33;
		this.txtCashDifferenceAtTill.TabStop = false;
		this.txtCashDifferenceAtTill.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtTotalCashDifference.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtTotalCashDifference;
		location = new System.Drawing.Point(137, 81);
		textBox25.Location = location;
		this.txtTotalCashDifference.Name = "txtTotalCashDifference";
		this.txtTotalCashDifference.ReadOnly = true;
		System.Windows.Forms.TextBox textBox26 = this.txtTotalCashDifference;
		size = new System.Drawing.Size(182, 27);
		textBox26.Size = size;
		this.txtTotalCashDifference.TabIndex = 31;
		this.txtTotalCashDifference.TabStop = false;
		this.txtTotalCashDifference.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashDifferenceAtShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtCashDifferenceAtShop;
		location = new System.Drawing.Point(137, 15);
		textBox27.Location = location;
		this.txtCashDifferenceAtShop.Name = "txtCashDifferenceAtShop";
		this.txtCashDifferenceAtShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.txtCashDifferenceAtShop;
		size = new System.Drawing.Size(182, 27);
		textBox28.Size = size;
		this.txtCashDifferenceAtShop.TabIndex = 37;
		this.txtCashDifferenceAtShop.TabStop = false;
		this.txtCashDifferenceAtShop.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.totalCashDifference.AutoSize = true;
		System.Windows.Forms.Label label37 = this.totalCashDifference;
		location = new System.Drawing.Point(6, 84);
		label37.Location = location;
		this.totalCashDifference.Name = "totalCashDifference";
		System.Windows.Forms.Label label38 = this.totalCashDifference;
		size = new System.Drawing.Size(119, 13);
		label38.Size = size;
		this.totalCashDifference.TabIndex = 27;
		this.totalCashDifference.Text = "Total Cash Difference  :";
		this.grpShopCashDetail.Controls.Add(this.btnClosingCashInTillsDetail);
		this.grpShopCashDetail.Controls.Add(this.txtTotalCashAtShop);
		this.grpShopCashDetail.Controls.Add(this.lblTotalCashAtShop);
		this.grpShopCashDetail.Controls.Add(this.txtClosingCashInTills);
		this.grpShopCashDetail.Controls.Add(this.lblClosingCashIntills);
		this.grpShopCashDetail.Controls.Add(this.txtClosingCashInShop);
		this.grpShopCashDetail.Controls.Add(this.lblClosingCashInShop);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopCashDetail;
		location = new System.Drawing.Point(0, 294);
		groupBox7.Location = location;
		this.grpShopCashDetail.Name = "grpShopCashDetail";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopCashDetail;
		size = new System.Drawing.Size(330, 128);
		groupBox8.Size = size;
		this.grpShopCashDetail.TabIndex = 9;
		this.grpShopCashDetail.TabStop = false;
		this.grpShopCashDetail.Text = "Shop Cash Detail";
		System.Windows.Forms.Button button7 = this.btnClosingCashInTillsDetail;
		location = new System.Drawing.Point(133, 53);
		button7.Location = location;
		this.btnClosingCashInTillsDetail.Name = "btnClosingCashInTillsDetail";
		System.Windows.Forms.Button button8 = this.btnClosingCashInTillsDetail;
		size = new System.Drawing.Size(50, 29);
		button8.Size = size;
		this.btnClosingCashInTillsDetail.TabIndex = 14;
		this.btnClosingCashInTillsDetail.Text = "Detail";
		this.btnClosingCashInTillsDetail.UseVisualStyleBackColor = true;
		this.txtTotalCashAtShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtTotalCashAtShop;
		location = new System.Drawing.Point(134, 87);
		textBox29.Location = location;
		this.txtTotalCashAtShop.Name = "txtTotalCashAtShop";
		this.txtTotalCashAtShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.txtTotalCashAtShop;
		size = new System.Drawing.Size(190, 27);
		textBox30.Size = size;
		this.txtTotalCashAtShop.TabIndex = 28;
		this.txtTotalCashAtShop.TabStop = false;
		this.txtTotalCashAtShop.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTotalCashAtShop.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblTotalCashAtShop;
		location = new System.Drawing.Point(10, 90);
		label39.Location = location;
		this.lblTotalCashAtShop.Name = "lblTotalCashAtShop";
		System.Windows.Forms.Label label40 = this.lblTotalCashAtShop;
		size = new System.Drawing.Size(105, 13);
		label40.Size = size;
		this.lblTotalCashAtShop.TabIndex = 26;
		this.lblTotalCashAtShop.Text = "Total Cash At Shop :";
		this.txtClosingCashInTills.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtClosingCashInTills;
		location = new System.Drawing.Point(189, 55);
		textBox31.Location = location;
		this.txtClosingCashInTills.Name = "txtClosingCashInTills";
		this.txtClosingCashInTills.ReadOnly = true;
		System.Windows.Forms.TextBox textBox32 = this.txtClosingCashInTills;
		size = new System.Drawing.Size(135, 27);
		textBox32.Size = size;
		this.txtClosingCashInTills.TabIndex = 38;
		this.txtClosingCashInTills.TabStop = false;
		this.txtClosingCashInTills.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblClosingCashIntills.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblClosingCashIntills;
		location = new System.Drawing.Point(10, 56);
		label41.Location = location;
		this.lblClosingCashIntills.Name = "lblClosingCashIntills";
		System.Windows.Forms.Label label42 = this.lblClosingCashIntills;
		size = new System.Drawing.Size(108, 13);
		label42.Size = size;
		this.lblClosingCashIntills.TabIndex = 18;
		this.lblClosingCashIntills.Text = "Closing Cash At Tills :";
		this.txtClosingCashInShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtClosingCashInShop;
		location = new System.Drawing.Point(134, 21);
		textBox33.Location = location;
		this.txtClosingCashInShop.Name = "txtClosingCashInShop";
		this.txtClosingCashInShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox34 = this.txtClosingCashInShop;
		size = new System.Drawing.Size(190, 27);
		textBox34.Size = size;
		this.txtClosingCashInShop.TabIndex = 32;
		this.txtClosingCashInShop.TabStop = false;
		this.txtClosingCashInShop.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblClosingCashInShop.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblClosingCashInShop;
		location = new System.Drawing.Point(10, 24);
		label43.Location = location;
		this.lblClosingCashInShop.Name = "lblClosingCashInShop";
		System.Windows.Forms.Label label44 = this.lblClosingCashInShop;
		size = new System.Drawing.Size(125, 13);
		label44.Size = size;
		this.lblClosingCashInShop.TabIndex = 22;
		this.lblClosingCashInShop.Text = "Closing Cash (Manager) :";
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.GroupBox7);
		this.GroupBox5.Controls.Add(this.GroupBox6);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(0, 2);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(659, 339);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 8;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Shop Cash";
		this.GroupBox7.Controls.Add(this.txtOtherOutFlow);
		this.GroupBox7.Controls.Add(this.lblOtherOutFlow);
		this.GroupBox7.Controls.Add(this.txtTotalOutFlow);
		this.GroupBox7.Controls.Add(this.btn_cashtoPOS);
		this.GroupBox7.Controls.Add(this.lblTotaloutFlow);
		this.GroupBox7.Controls.Add(this.txtCashToBank);
		this.GroupBox7.Controls.Add(this.lblCashtoBank);
		this.GroupBox7.Controls.Add(this.txtCashToHO);
		this.GroupBox7.Controls.Add(this.txtCashtoPOS);
		this.GroupBox7.Controls.Add(this.lblCashtoHo);
		this.GroupBox7.Controls.Add(this.txtSupplierPayment);
		this.GroupBox7.Controls.Add(this.lblCashToPOS);
		this.GroupBox7.Controls.Add(this.lblSupplierPayment);
		this.GroupBox7.Controls.Add(this.txtExpenses);
		this.GroupBox7.Controls.Add(this.lblExpenses);
		this.GroupBox7.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(338, 15);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(320, 274);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 1;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Out Flows";
		this.txtOtherOutFlow.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtOtherOutFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox35 = this.txtOtherOutFlow;
		location = new System.Drawing.Point(133, 173);
		textBox35.Location = location;
		this.txtOtherOutFlow.Name = "txtOtherOutFlow";
		this.txtOtherOutFlow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox36 = this.txtOtherOutFlow;
		size = new System.Drawing.Size(182, 27);
		textBox36.Size = size;
		this.txtOtherOutFlow.TabIndex = 46;
		this.txtOtherOutFlow.TabStop = false;
		this.txtOtherOutFlow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblOtherOutFlow.AutoSize = true;
		this.lblOtherOutFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label45 = this.lblOtherOutFlow;
		location = new System.Drawing.Point(7, 178);
		label45.Location = location;
		this.lblOtherOutFlow.Name = "lblOtherOutFlow";
		System.Windows.Forms.Label label46 = this.lblOtherOutFlow;
		size = new System.Drawing.Size(39, 13);
		label46.Size = size;
		this.lblOtherOutFlow.TabIndex = 45;
		this.lblOtherOutFlow.Text = "Other :";
		this.txtTotalOutFlow.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTotalOutFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox37 = this.txtTotalOutFlow;
		location = new System.Drawing.Point(133, 204);
		textBox37.Location = location;
		this.txtTotalOutFlow.Name = "txtTotalOutFlow";
		this.txtTotalOutFlow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox38 = this.txtTotalOutFlow;
		size = new System.Drawing.Size(182, 27);
		textBox38.Size = size;
		this.txtTotalOutFlow.TabIndex = 42;
		this.txtTotalOutFlow.TabStop = false;
		this.txtTotalOutFlow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btn_cashtoPOS.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button9 = this.btn_cashtoPOS;
		location = new System.Drawing.Point(131, 140);
		button9.Location = location;
		this.btn_cashtoPOS.Name = "btn_cashtoPOS";
		System.Windows.Forms.Button button10 = this.btn_cashtoPOS;
		size = new System.Drawing.Size(50, 28);
		button10.Size = size;
		this.btn_cashtoPOS.TabIndex = 11;
		this.btn_cashtoPOS.Text = "Detail";
		this.btn_cashtoPOS.UseVisualStyleBackColor = true;
		this.lblTotaloutFlow.AutoSize = true;
		this.lblTotaloutFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label47 = this.lblTotaloutFlow;
		location = new System.Drawing.Point(7, 209);
		label47.Location = location;
		this.lblTotaloutFlow.Name = "lblTotaloutFlow";
		System.Windows.Forms.Label label48 = this.lblTotaloutFlow;
		size = new System.Drawing.Size(76, 13);
		label48.Size = size;
		this.lblTotaloutFlow.TabIndex = 41;
		this.lblTotaloutFlow.Text = "Total Outflow :";
		this.txtCashToBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCashToBank.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox39 = this.txtCashToBank;
		location = new System.Drawing.Point(131, 107);
		textBox39.Location = location;
		this.txtCashToBank.Name = "txtCashToBank";
		this.txtCashToBank.ReadOnly = true;
		System.Windows.Forms.TextBox textBox40 = this.txtCashToBank;
		size = new System.Drawing.Size(185, 27);
		textBox40.Size = size;
		this.txtCashToBank.TabIndex = 40;
		this.txtCashToBank.TabStop = false;
		this.txtCashToBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCashtoBank.AutoSize = true;
		this.lblCashtoBank.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label49 = this.lblCashtoBank;
		location = new System.Drawing.Point(7, 111);
		label49.Location = location;
		this.lblCashtoBank.Name = "lblCashtoBank";
		System.Windows.Forms.Label label50 = this.lblCashtoBank;
		size = new System.Drawing.Size(81, 13);
		label50.Size = size;
		this.lblCashtoBank.TabIndex = 39;
		this.lblCashtoBank.Text = "Cash To Bank :";
		this.txtCashToHO.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCashToHO.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox41 = this.txtCashToHO;
		location = new System.Drawing.Point(131, 75);
		textBox41.Location = location;
		this.txtCashToHO.Name = "txtCashToHO";
		this.txtCashToHO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox42 = this.txtCashToHO;
		size = new System.Drawing.Size(185, 27);
		textBox42.Size = size;
		this.txtCashToHO.TabIndex = 38;
		this.txtCashToHO.TabStop = false;
		this.txtCashToHO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashtoPOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCashtoPOS.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox43 = this.txtCashtoPOS;
		location = new System.Drawing.Point(185, 141);
		textBox43.Location = location;
		this.txtCashtoPOS.Name = "txtCashtoPOS";
		this.txtCashtoPOS.ReadOnly = true;
		System.Windows.Forms.TextBox textBox44 = this.txtCashtoPOS;
		size = new System.Drawing.Size(130, 27);
		textBox44.Size = size;
		this.txtCashtoPOS.TabIndex = 9;
		this.txtCashtoPOS.TabStop = false;
		this.txtCashtoPOS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCashtoHo.AutoSize = true;
		this.lblCashtoHo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label51 = this.lblCashtoHo;
		location = new System.Drawing.Point(7, 79);
		label51.Location = location;
		this.lblCashtoHo.Name = "lblCashtoHo";
		System.Windows.Forms.Label label52 = this.lblCashtoHo;
		size = new System.Drawing.Size(72, 13);
		label52.Size = size;
		this.lblCashtoHo.TabIndex = 37;
		this.lblCashtoHo.Text = "Cash To HO :";
		this.txtSupplierPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSupplierPayment.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox45 = this.txtSupplierPayment;
		location = new System.Drawing.Point(131, 43);
		textBox45.Location = location;
		this.txtSupplierPayment.Name = "txtSupplierPayment";
		this.txtSupplierPayment.ReadOnly = true;
		System.Windows.Forms.TextBox textBox46 = this.txtSupplierPayment;
		size = new System.Drawing.Size(185, 27);
		textBox46.Size = size;
		this.txtSupplierPayment.TabIndex = 36;
		this.txtSupplierPayment.TabStop = false;
		this.txtSupplierPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCashToPOS.AutoSize = true;
		this.lblCashToPOS.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label53 = this.lblCashToPOS;
		location = new System.Drawing.Point(7, 145);
		label53.Location = location;
		this.lblCashToPOS.Name = "lblCashToPOS";
		System.Windows.Forms.Label label54 = this.lblCashToPOS;
		size = new System.Drawing.Size(78, 13);
		label54.Size = size;
		this.lblCashToPOS.TabIndex = 3;
		this.lblCashToPOS.Text = "Cash To POS :";
		this.lblSupplierPayment.AutoSize = true;
		this.lblSupplierPayment.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label55 = this.lblSupplierPayment;
		location = new System.Drawing.Point(7, 47);
		label55.Location = location;
		this.lblSupplierPayment.Name = "lblSupplierPayment";
		System.Windows.Forms.Label label56 = this.lblSupplierPayment;
		size = new System.Drawing.Size(95, 13);
		label56.Size = size;
		this.lblSupplierPayment.TabIndex = 35;
		this.lblSupplierPayment.Text = "Supplier Payment :";
		this.txtExpenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtExpenses.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox47 = this.txtExpenses;
		location = new System.Drawing.Point(131, 11);
		textBox47.Location = location;
		this.txtExpenses.Name = "txtExpenses";
		this.txtExpenses.ReadOnly = true;
		System.Windows.Forms.TextBox textBox48 = this.txtExpenses;
		size = new System.Drawing.Size(185, 27);
		textBox48.Size = size;
		this.txtExpenses.TabIndex = 34;
		this.txtExpenses.TabStop = false;
		this.txtExpenses.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblExpenses.AutoSize = true;
		this.lblExpenses.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label57 = this.lblExpenses;
		location = new System.Drawing.Point(7, 15);
		label57.Location = location;
		this.lblExpenses.Name = "lblExpenses";
		System.Windows.Forms.Label label58 = this.lblExpenses;
		size = new System.Drawing.Size(59, 13);
		label58.Size = size;
		this.lblExpenses.TabIndex = 33;
		this.lblExpenses.Text = "Expenses :";
		this.GroupBox6.Controls.Add(this.txtOtherInFlow);
		this.GroupBox6.Controls.Add(this.lblOtherInFlow);
		this.GroupBox6.Controls.Add(this.txtMiscIncome);
		this.GroupBox6.Controls.Add(this.lblMiscIncome);
		this.GroupBox6.Controls.Add(this.btnPOSSubmittedCashDetail);
		this.GroupBox6.Controls.Add(this.txtTotalInflow);
		this.GroupBox6.Controls.Add(this.txtPOSSubmittedCash);
		this.GroupBox6.Controls.Add(this.lblTotalInflow);
		this.GroupBox6.Controls.Add(this.lblPOSSubmittedCash);
		this.GroupBox6.Controls.Add(this.txtFromBank);
		this.GroupBox6.Controls.Add(this.btnSkimmedCashDetail);
		this.GroupBox6.Controls.Add(this.lblFromBank);
		this.GroupBox6.Controls.Add(this.txtFromHO);
		this.GroupBox6.Controls.Add(this.lblFromHO);
		this.GroupBox6.Controls.Add(this.txtCustomerReceipt);
		this.GroupBox6.Controls.Add(this.lblCustomerReceiptAndFee);
		this.GroupBox6.Controls.Add(this.txtSkimmedCash);
		this.GroupBox6.Controls.Add(this.lblSkimmedCash);
		this.GroupBox6.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(3, 14);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(332, 275);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "In Flows";
		this.txtOtherInFlow.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtOtherInFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox49 = this.txtOtherInFlow;
		location = new System.Drawing.Point(131, 204);
		textBox49.Location = location;
		this.txtOtherInFlow.Name = "txtOtherInFlow";
		this.txtOtherInFlow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox50 = this.txtOtherInFlow;
		size = new System.Drawing.Size(198, 27);
		textBox50.Size = size;
		this.txtOtherInFlow.TabIndex = 44;
		this.txtOtherInFlow.TabStop = false;
		this.txtOtherInFlow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblOtherInFlow.AutoSize = true;
		this.lblOtherInFlow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label59 = this.lblOtherInFlow;
		location = new System.Drawing.Point(6, 208);
		label59.Location = location;
		this.lblOtherInFlow.Name = "lblOtherInFlow";
		System.Windows.Forms.Label label60 = this.lblOtherInFlow;
		size = new System.Drawing.Size(39, 13);
		label60.Size = size;
		this.lblOtherInFlow.TabIndex = 43;
		this.lblOtherInFlow.Text = "Other :";
		this.txtMiscIncome.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMiscIncome.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox51 = this.txtMiscIncome;
		location = new System.Drawing.Point(131, 172);
		textBox51.Location = location;
		this.txtMiscIncome.Name = "txtMiscIncome";
		this.txtMiscIncome.ReadOnly = true;
		System.Windows.Forms.TextBox textBox52 = this.txtMiscIncome;
		size = new System.Drawing.Size(198, 27);
		textBox52.Size = size;
		this.txtMiscIncome.TabIndex = 42;
		this.txtMiscIncome.TabStop = false;
		this.txtMiscIncome.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblMiscIncome.AutoSize = true;
		this.lblMiscIncome.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label61 = this.lblMiscIncome;
		location = new System.Drawing.Point(6, 178);
		label61.Location = location;
		this.lblMiscIncome.Name = "lblMiscIncome";
		System.Windows.Forms.Label label62 = this.lblMiscIncome;
		size = new System.Drawing.Size(76, 13);
		label62.Size = size;
		this.lblMiscIncome.TabIndex = 41;
		this.lblMiscIncome.Text = "Misc. Income :";
		this.btnPOSSubmittedCashDetail.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button11 = this.btnPOSSubmittedCashDetail;
		location = new System.Drawing.Point(130, 107);
		button11.Location = location;
		this.btnPOSSubmittedCashDetail.Name = "btnPOSSubmittedCashDetail";
		System.Windows.Forms.Button button12 = this.btnPOSSubmittedCashDetail;
		size = new System.Drawing.Size(50, 29);
		button12.Size = size;
		this.btnPOSSubmittedCashDetail.TabIndex = 12;
		this.btnPOSSubmittedCashDetail.Text = "Detail";
		this.btnPOSSubmittedCashDetail.UseVisualStyleBackColor = true;
		this.txtTotalInflow.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTotalInflow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox53 = this.txtTotalInflow;
		location = new System.Drawing.Point(131, 236);
		textBox53.Location = location;
		this.txtTotalInflow.Name = "txtTotalInflow";
		this.txtTotalInflow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox54 = this.txtTotalInflow;
		size = new System.Drawing.Size(198, 27);
		textBox54.Size = size;
		this.txtTotalInflow.TabIndex = 40;
		this.txtTotalInflow.TabStop = false;
		this.txtTotalInflow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPOSSubmittedCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPOSSubmittedCash.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox55 = this.txtPOSSubmittedCash;
		location = new System.Drawing.Point(186, 109);
		textBox55.Location = location;
		this.txtPOSSubmittedCash.Name = "txtPOSSubmittedCash";
		this.txtPOSSubmittedCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox56 = this.txtPOSSubmittedCash;
		size = new System.Drawing.Size(143, 27);
		textBox56.Size = size;
		this.txtPOSSubmittedCash.TabIndex = 10;
		this.txtPOSSubmittedCash.TabStop = false;
		this.txtPOSSubmittedCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTotalInflow.AutoSize = true;
		this.lblTotalInflow.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label63 = this.lblTotalInflow;
		location = new System.Drawing.Point(7, 236);
		label63.Location = location;
		this.lblTotalInflow.Name = "lblTotalInflow";
		System.Windows.Forms.Label label64 = this.lblTotalInflow;
		size = new System.Drawing.Size(68, 13);
		label64.Size = size;
		this.lblTotalInflow.TabIndex = 39;
		this.lblTotalInflow.Text = "Total Inflow :";
		this.lblPOSSubmittedCash.AutoSize = true;
		this.lblPOSSubmittedCash.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label65 = this.lblPOSSubmittedCash;
		location = new System.Drawing.Point(7, 115);
		label65.Location = location;
		this.lblPOSSubmittedCash.Name = "lblPOSSubmittedCash";
		System.Windows.Forms.Label label66 = this.lblPOSSubmittedCash;
		size = new System.Drawing.Size(112, 13);
		label66.Size = size;
		this.lblPOSSubmittedCash.TabIndex = 4;
		this.lblPOSSubmittedCash.Text = "POS Submitted Cash :";
		this.txtFromBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtFromBank.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox57 = this.txtFromBank;
		location = new System.Drawing.Point(131, 76);
		textBox57.Location = location;
		this.txtFromBank.Name = "txtFromBank";
		this.txtFromBank.ReadOnly = true;
		System.Windows.Forms.TextBox textBox58 = this.txtFromBank;
		size = new System.Drawing.Size(198, 27);
		textBox58.Size = size;
		this.txtFromBank.TabIndex = 38;
		this.txtFromBank.TabStop = false;
		this.txtFromBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btnSkimmedCashDetail.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button13 = this.btnSkimmedCashDetail;
		location = new System.Drawing.Point(130, 140);
		button13.Location = location;
		this.btnSkimmedCashDetail.Name = "btnSkimmedCashDetail";
		System.Windows.Forms.Button button14 = this.btnSkimmedCashDetail;
		size = new System.Drawing.Size(50, 28);
		button14.Size = size;
		this.btnSkimmedCashDetail.TabIndex = 13;
		this.btnSkimmedCashDetail.Text = "Detail";
		this.btnSkimmedCashDetail.UseVisualStyleBackColor = true;
		this.lblFromBank.AutoSize = true;
		this.lblFromBank.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label67 = this.lblFromBank;
		location = new System.Drawing.Point(7, 80);
		label67.Location = location;
		this.lblFromBank.Name = "lblFromBank";
		System.Windows.Forms.Label label68 = this.lblFromBank;
		size = new System.Drawing.Size(64, 13);
		label68.Size = size;
		this.lblFromBank.TabIndex = 37;
		this.lblFromBank.Text = "From Bank :";
		this.txtFromHO.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtFromHO.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox59 = this.txtFromHO;
		location = new System.Drawing.Point(131, 44);
		textBox59.Location = location;
		this.txtFromHO.Name = "txtFromHO";
		this.txtFromHO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox60 = this.txtFromHO;
		size = new System.Drawing.Size(198, 27);
		textBox60.Size = size;
		this.txtFromHO.TabIndex = 36;
		this.txtFromHO.TabStop = false;
		this.txtFromHO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblFromHO.AutoSize = true;
		this.lblFromHO.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label69 = this.lblFromHO;
		location = new System.Drawing.Point(7, 48);
		label69.Location = location;
		this.lblFromHO.Name = "lblFromHO";
		System.Windows.Forms.Label label70 = this.lblFromHO;
		size = new System.Drawing.Size(55, 13);
		label70.Size = size;
		this.lblFromHO.TabIndex = 35;
		this.lblFromHO.Text = "Form HO :";
		this.txtCustomerReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCustomerReceipt.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox61 = this.txtCustomerReceipt;
		location = new System.Drawing.Point(131, 12);
		textBox61.Location = location;
		this.txtCustomerReceipt.Name = "txtCustomerReceipt";
		this.txtCustomerReceipt.ReadOnly = true;
		System.Windows.Forms.TextBox textBox62 = this.txtCustomerReceipt;
		size = new System.Drawing.Size(198, 27);
		textBox62.Size = size;
		this.txtCustomerReceipt.TabIndex = 34;
		this.txtCustomerReceipt.TabStop = false;
		this.txtCustomerReceipt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCustomerReceiptAndFee.AutoSize = true;
		this.lblCustomerReceiptAndFee.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label71 = this.lblCustomerReceiptAndFee;
		location = new System.Drawing.Point(7, 16);
		label71.Location = location;
		this.lblCustomerReceiptAndFee.Name = "lblCustomerReceiptAndFee";
		System.Windows.Forms.Label label72 = this.lblCustomerReceiptAndFee;
		size = new System.Drawing.Size(126, 13);
		label72.Size = size;
		this.lblCustomerReceiptAndFee.TabIndex = 33;
		this.lblCustomerReceiptAndFee.Text = "Customer Receipt / Fee :";
		this.txtSkimmedCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSkimmedCash.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.TextBox textBox63 = this.txtSkimmedCash;
		location = new System.Drawing.Point(185, 141);
		textBox63.Location = location;
		this.txtSkimmedCash.Name = "txtSkimmedCash";
		this.txtSkimmedCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox64 = this.txtSkimmedCash;
		size = new System.Drawing.Size(144, 27);
		textBox64.Size = size;
		this.txtSkimmedCash.TabIndex = 8;
		this.txtSkimmedCash.TabStop = false;
		this.txtSkimmedCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblSkimmedCash.AutoSize = true;
		this.lblSkimmedCash.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label73 = this.lblSkimmedCash;
		location = new System.Drawing.Point(7, 144);
		label73.Location = location;
		this.lblSkimmedCash.Name = "lblSkimmedCash";
		System.Windows.Forms.Label label74 = this.lblSkimmedCash;
		size = new System.Drawing.Size(83, 13);
		label74.Size = size;
		this.lblSkimmedCash.TabIndex = 6;
		this.lblSkimmedCash.Text = "Skimmed Cash :";
		this.btnTouchPOS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnTouchPOS;
		location = new System.Drawing.Point(564, 0);
		button15.Location = location;
		this.btnTouchPOS.Name = "btnTouchPOS";
		System.Windows.Forms.Button button16 = this.btnTouchPOS;
		size = new System.Drawing.Size(100, 46);
		button16.Size = size;
		this.btnTouchPOS.TabIndex = 38;
		this.btnTouchPOS.Text = "Touch POS";
		this.btnTouchPOS.UseVisualStyleBackColor = true;
		this.btnTouchPOS.Visible = false;
		this.pnlWipeData.Controls.Add(this.btnDeleteData);
		this.pnlWipeData.Controls.Add(this.dtpDeleteData);
		this.pnlWipeData.Controls.Add(this.lbldeletedata);
		System.Windows.Forms.Panel panel9 = this.pnlWipeData;
		location = new System.Drawing.Point(0, 0);
		panel9.Location = location;
		this.pnlWipeData.Name = "pnlWipeData";
		System.Windows.Forms.Panel panel10 = this.pnlWipeData;
		size = new System.Drawing.Size(338, 43);
		panel10.Size = size;
		this.pnlWipeData.TabIndex = 11;
		this.pnlWipeData.Visible = false;
		this.btnDeleteData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		System.Windows.Forms.Button button17 = this.btnDeleteData;
		location = new System.Drawing.Point(232, 11);
		button17.Location = location;
		this.btnDeleteData.Name = "btnDeleteData";
		System.Windows.Forms.Button button18 = this.btnDeleteData;
		size = new System.Drawing.Size(50, 25);
		button18.Size = size;
		this.btnDeleteData.TabIndex = 50;
		this.btnDeleteData.Text = "Delete";
		this.btnDeleteData.UseVisualStyleBackColor = true;
		this.dtpDeleteData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		this.dtpDeleteData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDeleteData;
		location = new System.Drawing.Point(123, 12);
		dateTimePicker5.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDeleteData;
		System.DateTime minDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		dateTimePicker6.MinDate = minDate;
		this.dtpDeleteData.Name = "dtpDeleteData";
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpDeleteData;
		size = new System.Drawing.Size(100, 22);
		dateTimePicker7.Size = size;
		this.dtpDeleteData.TabIndex = 49;
		this.lbldeletedata.AutoSize = true;
		this.lbldeletedata.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		System.Windows.Forms.Label label75 = this.lbldeletedata;
		location = new System.Drawing.Point(12, 15);
		label75.Location = location;
		this.lbldeletedata.Name = "lbldeletedata";
		System.Windows.Forms.Label label76 = this.lbldeletedata;
		size = new System.Drawing.Size(106, 16);
		label76.Size = size;
		this.lbldeletedata.TabIndex = 48;
		this.lbldeletedata.Text = "Delete Data To :";
		this.tabpgSearch.Controls.Add(this.grpSearch);
		this.tabpgSearch.Controls.Add(this.grdAllRecords);
		this.tabpgSearch.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgSearch;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgSearch.Name = "tabpgSearch";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgSearch;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.tabpgSearch;
		size = new System.Drawing.Size(1020, 525);
		tabPage6.Size = size;
		this.tabpgSearch.TabIndex = 1;
		this.tabpgSearch.Text = "Search";
		this.tabpgSearch.UseVisualStyleBackColor = true;
		this.grpSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpSearch.Controls.Add(this.POSReportBox);
		this.grpSearch.Controls.Add(this.btnSearch);
		this.grpSearch.Controls.Add(this.ddlShop);
		this.grpSearch.Controls.Add(this.grpDate);
		this.grpSearch.Controls.Add(this.lblShopName);
		System.Windows.Forms.GroupBox groupBox15 = this.grpSearch;
		location = new System.Drawing.Point(3, 6);
		groupBox15.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox16 = this.grpSearch;
		size = new System.Drawing.Size(1014, 140);
		groupBox16.Size = size;
		this.grpSearch.TabIndex = 9;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search Criteria";
		this.POSReportBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.POSReportBox.Controls.Add(this.chkDetailReport1);
		this.POSReportBox.Controls.Add(this.ToolStrip2);
		this.POSReportBox.Controls.Add(this.SRLabel);
		System.Windows.Forms.GroupBox pOSReportBox = this.POSReportBox;
		location = new System.Drawing.Point(582, 83);
		pOSReportBox.Location = location;
		this.POSReportBox.Name = "POSReportBox";
		System.Windows.Forms.GroupBox pOSReportBox2 = this.POSReportBox;
		size = new System.Drawing.Size(344, 44);
		pOSReportBox2.Size = size;
		this.POSReportBox.TabIndex = 63;
		this.POSReportBox.TabStop = false;
		this.POSReportBox.Text = "POS Cash Flow Report";
		this.chkDetailReport1.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkDetailReport1.Checked = true;
		this.chkDetailReport1.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkDetailReport1;
		location = new System.Drawing.Point(127, 7);
		checkBox.Location = location;
		this.chkDetailReport1.Name = "chkDetailReport1";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDetailReport1;
		size = new System.Drawing.Size(40, 35);
		checkBox2.Size = size;
		this.chkDetailReport1.TabIndex = 64;
		this.chkDetailReport1.UseVisualStyleBackColor = true;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnPrint1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(271, 5);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 63;
		this.ToolStrip2.Text = "ToolStrip2";
		this.btnPrint1.AutoSize = false;
		this.btnPrint1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnPrint1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.ToolStripMenuItem1, this.rpt3inchReport1 });
		this.btnPrint1.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrint1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnPrint1.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnPrint1.Name = "btnPrint1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnPrint1;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnPrint1.Text = "Portrait Report";
		this.ToolStripMenuItem1.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem1.Name = "ToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.ToolStripMenuItem1;
		size = new System.Drawing.Size(151, 22);
		toolStripMenuItem.Size = size;
		this.ToolStripMenuItem1.Text = "Portrait Report";
		this.ToolStripMenuItem1.Visible = false;
		this.rpt3inchReport1.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rpt3inchReport1.Name = "rpt3inchReport1";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.rpt3inchReport1;
		size = new System.Drawing.Size(151, 22);
		toolStripMenuItem2.Size = size;
		this.rpt3inchReport1.Text = "3 Inch Report";
		this.SRLabel.AutoSize = true;
		System.Windows.Forms.Label sRLabel = this.SRLabel;
		location = new System.Drawing.Point(173, 18);
		sRLabel.Location = location;
		this.SRLabel.Name = "SRLabel";
		System.Windows.Forms.Label sRLabel2 = this.SRLabel;
		size = new System.Drawing.Size(85, 13);
		sRLabel2.Size = size;
		this.SRLabel.TabIndex = 62;
		this.SRLabel.Text = "Summary Report";
		System.Windows.Forms.Button button19 = this.btnSearch;
		location = new System.Drawing.Point(357, 80);
		button19.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button20 = this.btnSearch;
		size = new System.Drawing.Size(75, 48);
		button20.Size = size;
		this.btnSearch.TabIndex = 4;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.ddlShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(71, 93);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(211, 28);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 3;
		this.grpDate.Controls.Add(this.lblTo);
		this.grpDate.Controls.Add(this.lblFrom);
		this.grpDate.Controls.Add(this.dtpTo);
		this.grpDate.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox17 = this.grpDate;
		location = new System.Drawing.Point(4, 19);
		groupBox17.Location = location;
		this.grpDate.Name = "grpDate";
		System.Windows.Forms.GroupBox groupBox18 = this.grpDate;
		size = new System.Drawing.Size(619, 55);
		groupBox18.Size = size;
		this.grpDate.TabIndex = 0;
		this.grpDate.TabStop = false;
		this.grpDate.Text = "Date Range";
		this.lblTo.AutoSize = true;
		System.Windows.Forms.Label label77 = this.lblTo;
		location = new System.Drawing.Point(303, 23);
		label77.Location = location;
		this.lblTo.Name = "lblTo";
		System.Windows.Forms.Label label78 = this.lblTo;
		size = new System.Drawing.Size(20, 13);
		label78.Size = size;
		this.lblTo.TabIndex = 2;
		this.lblTo.Text = "To";
		this.lblFrom.AutoSize = true;
		System.Windows.Forms.Label label79 = this.lblFrom;
		location = new System.Drawing.Point(20, 23);
		label79.Location = location;
		this.lblFrom.Name = "lblFrom";
		System.Windows.Forms.Label label80 = this.lblFrom;
		size = new System.Drawing.Size(30, 13);
		label80.Size = size;
		this.lblFrom.TabIndex = 2;
		this.lblFrom.Text = "From";
		this.dtpTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpTo;
		location = new System.Drawing.Point(348, 19);
		dateTimePicker8.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpTo;
		size = new System.Drawing.Size(209, 27);
		dateTimePicker9.Size = size;
		this.dtpTo.TabIndex = 1;
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpFrom;
		location = new System.Drawing.Point(69, 19);
		dateTimePicker10.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpFrom;
		size = new System.Drawing.Size(209, 27);
		dateTimePicker11.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.lblShopName.AutoSize = true;
		System.Windows.Forms.Label label81 = this.lblShopName;
		location = new System.Drawing.Point(23, 95);
		label81.Location = location;
		this.lblShopName.Name = "lblShopName";
		System.Windows.Forms.Label label82 = this.lblShopName;
		size = new System.Drawing.Size(32, 13);
		label82.Size = size;
		this.lblShopName.TabIndex = 2;
		this.lblShopName.Text = "Shop";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 178);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1014, 342);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 149);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1014, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.btnOSK);
		this.Panel1.Controls.Add(this.chkDetailReport);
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
		System.Windows.Forms.Panel panel11 = this.Panel1;
		location = new System.Drawing.Point(0, 551);
		panel11.Location = location;
		System.Windows.Forms.Panel panel12 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel12.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel13 = this.Panel1;
		size = new System.Drawing.Size(1030, 55);
		panel13.Size = size;
		this.Panel1.TabIndex = 1;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label1;
		location = new System.Drawing.Point(781, 20);
		label83.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label84 = this.Label1;
		size = new System.Drawing.Size(85, 13);
		label84.Size = size;
		this.Label1.TabIndex = 60;
		this.Label1.Text = "Summary Report";
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button21 = this.btnOSK;
		location = new System.Drawing.Point(567, 1);
		button21.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button22 = this.btnOSK;
		size = new System.Drawing.Size(111, 44);
		button22.Size = size;
		this.btnOSK.TabIndex = 59;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.chkDetailReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkDetailReport.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkDetailReport.Checked = true;
		this.chkDetailReport.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDetailReport;
		location = new System.Drawing.Point(738, 9);
		checkBox3.Location = location;
		this.chkDetailReport.Name = "chkDetailReport";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDetailReport;
		size = new System.Drawing.Size(40, 35);
		checkBox4.Size = size;
		this.chkDetailReport.TabIndex = 56;
		this.chkDetailReport.UseVisualStyleBackColor = true;
		this.ToolStrip1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip3 = this.ToolStrip1;
		location = new System.Drawing.Point(901, 5);
		toolStrip3.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip4 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip4.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.rptlandscapeReport, this.rpt3inchReport, this.GenerateZReport, this.rpt3inchReportMalaysia });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2 = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton2.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.rptlandscapeReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rptlandscapeReport.Name = "rptlandscapeReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.rptlandscapeReport;
		size = new System.Drawing.Size(194, 22);
		toolStripMenuItem3.Size = size;
		this.rptlandscapeReport.Text = "Report";
		this.rpt3inchReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rpt3inchReport.Name = "rpt3inchReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.rpt3inchReport;
		size = new System.Drawing.Size(194, 22);
		toolStripMenuItem4.Size = size;
		this.rpt3inchReport.Text = "3 Inch Report";
		this.GenerateZReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.GenerateZReport.Name = "GenerateZReport";
		System.Windows.Forms.ToolStripMenuItem generateZReport = this.GenerateZReport;
		size = new System.Drawing.Size(194, 22);
		generateZReport.Size = size;
		this.GenerateZReport.Text = "Generate Z-Report";
		this.rpt3inchReportMalaysia.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rpt3inchReportMalaysia.Name = "rpt3inchReportMalaysia";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.rpt3inchReportMalaysia;
		size = new System.Drawing.Size(194, 22);
		toolStripMenuItem5.Size = size;
		this.rpt3inchReportMalaysia.Text = "Consolidated Z-Report";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button27 = this.btnCancel;
		location = new System.Drawing.Point(513, 0);
		button27.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button28 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnCancel.TabIndex = 2;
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
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button31 = this.btnDelete;
		location = new System.Drawing.Point(459, 0);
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button35 = this.btnUpdate;
		location = new System.Drawing.Point(405, 0);
		button35.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button36 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnUpdate.TabIndex = 4;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button39 = this.btnSave;
		location = new System.Drawing.Point(351, 0);
		button39.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button40 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button41 = this.btnNew;
		location = new System.Drawing.Point(297, 0);
		button41.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button42 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AccessibleDescription = "true";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 601);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabShopCashManagement);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopCashManagment";
		this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		this.Text = "Shop Cash Managment";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabShopCashManagement.ResumeLayout(false);
		this.tabPgNewShopCashManagment.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.TableLayoutPanel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.pnlDetail.ResumeLayout(false);
		this.pnlDetailHiding.ResumeLayout(false);
		this.grpShopCashDiffDetail.ResumeLayout(false);
		this.grpShopCashDiffDetail.PerformLayout();
		this.grpShopCashDetail.ResumeLayout(false);
		this.grpShopCashDetail.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.pnlWipeData.ResumeLayout(false);
		this.pnlWipeData.PerformLayout();
		this.tabpgSearch.ResumeLayout(false);
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.POSReportBox.ResumeLayout(false);
		this.POSReportBox.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.grpDate.ResumeLayout(false);
		this.grpDate.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	[DllImport("Uxtheme.dll", SetLastError = true)]
	public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	[DllImport("User32.dll", EntryPoint = "SendMessageW", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, IntPtr lParam);

	[DllImport("User32.dll")]
	private static extern int GetWindowLong(IntPtr handleToWindow, int offsetToValueToGet);

	[DllImport("User32.dll")]
	private static extern IntPtr GetParent(IntPtr h);

	[DllImport("User32.dll")]
	private static extern int SendMessage(IntPtr h, int msg, int param, ref Rectangle data);

	[DllImport("User32.dll")]
	private static extern int SetWindowLong(IntPtr h, int index, int value);

	[DllImport("User32.dll")]
	private static extern int MoveWindow(IntPtr h, int x, int y, int width, int height, bool repaint);

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[28].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[29].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[30].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[29].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[30].HeaderAlignment = TextAlignment.Far;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[27].Visible = false;
			grdAllRecords.AutoSizeColumns();
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			int num = 5;
			int num2;
			int num3;
			do
			{
				if ((grdAllRecords.RootTable.Columns[num].Index == 5) | (grdAllRecords.RootTable.Columns[num].Index == 6) | (grdAllRecords.RootTable.Columns[num].Index == 7) | (grdAllRecords.RootTable.Columns[num].Index == 8) | (grdAllRecords.RootTable.Columns[num].Index == 9) | (grdAllRecords.RootTable.Columns[num].Index == 10) | (grdAllRecords.RootTable.Columns[num].Index == 11) | (grdAllRecords.RootTable.Columns[num].Index == 12) | (grdAllRecords.RootTable.Columns[num].Index == 13) | (grdAllRecords.RootTable.Columns[num].Index == 14) | (grdAllRecords.RootTable.Columns[num].Index == 15) | (grdAllRecords.RootTable.Columns[num].Index == 16) | (grdAllRecords.RootTable.Columns[num].Index == 17) | (grdAllRecords.RootTable.Columns[num].Index == 18) | (grdAllRecords.RootTable.Columns[num].Index == 19) | (grdAllRecords.RootTable.Columns[num].Index == 20) | (grdAllRecords.RootTable.Columns[num].Index == 21) | (grdAllRecords.RootTable.Columns[num].Index == 22) | (grdAllRecords.RootTable.Columns[num].Index == 23) | (grdAllRecords.RootTable.Columns[num].Index == 24) | (grdAllRecords.RootTable.Columns[num].Index == 25) | (grdAllRecords.RootTable.Columns[num].Index == 26) | (grdAllRecords.RootTable.Columns[num].Index == 28) | (grdAllRecords.RootTable.Columns[num].Index == 29) | (grdAllRecords.RootTable.Columns[num].Index == 30))
				{
					grdAllRecords.RootTable.Columns[num].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				num = checked(num + 1);
				num2 = num;
				num3 = 30;
			}
			while (num2 <= num3);
			grdAllRecords.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdAllRecords.RootTable.RowHeight = 50;
			grdAllRecords.HeaderFormatStyle.FontSize = 13f;
			grdAllRecords.AutoSizeColumns();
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
			if (((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false) && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnReports.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else if (grdAllRecords.RecordCount > 0)
				{
					btnDelete.Enabled = true;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = false;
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
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				btnReports.Enabled = false;
			}
			if (mobjControlList["txtCashSubmittedToBK"] == null)
			{
				txtCashSubmittedToBank.Enabled = false;
			}
			if (mobjControlList["txtCashSubmmitedToHO"] == null)
			{
				txtCashSubmmitedToHO.Enabled = false;
			}
			if ((grdAllRecords.RowCount < 1) & (tabShopCashManagement.SelectedIndex == 1))
			{
				btnReports.Enabled = false;
			}
			else
			{
				btnReports.Enabled = true;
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Last shop closing will be deleted.\n" + ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				}
				int num = checked((int)Convert.ToInt64(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ShopCashManagmentDAL shopCashManagmentDAL = new ShopCashManagmentDAL();
				int lastClosedShopId = shopCashManagmentDAL.GetLastClosedShopId(num);
				if (dialogResult == DialogResult.Yes)
				{
					string text = "";
					if (new ShopCashManagmentDAL().DeleteLastShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
					{
						try
						{
							objdall.SendSMS("SMS-DCF-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PhysicalCash?=" + mobjModel.Physical_cash + ";?SubmittedCash?=" + mobjModel.PosSubmittedCash + ";?ClosingCash?=" + mobjModel.Closing_cash_in_shop + "");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						ReSetControls();
						GetAllRecords();
						return true;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("Could not delete the record");
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows.RemoveAt(0);
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = dataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
			}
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
		checked
		{
			try
			{
				mobjModel = new ShopCashManagment();
				DateTime value = dtClosingDate.Value;
				ShopCashManagment shopCashManagment = mobjModel;
				shopCashManagment.shopcashid = Id;
				shopCashManagment.shopid = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				shopCashManagment.starttime = dtOpeningDate.Value;
				shopCashManagment.openingcash = Conversion.Val(txtOpeningCash.Text);
				shopCashManagment.endtime = value;
				shopCashManagment.Skimmed_cash = Conversion.Val(txtSkimmedCash.Text);
				shopCashManagment.Cash_to_POS = Conversion.Val(txtCashtoPOS.Text);
				shopCashManagment.system_cash = Conversion.Val(txtSystemCash.Text);
				shopCashManagment.Physical_cash = Conversion.Val(txtCashCounted.Text);
				shopCashManagment.Difference = Conversion.Val(txtDifference.Text);
				shopCashManagment.Cash_submitted = Conversion.Val(txtCashSubmitted.Text);
				shopCashManagment.Closing_cash_in_shop = Conversion.Val(txtClosingCashInShop.Text);
				shopCashManagment.Closing_cash_in_POS = Conversion.Val(txtClosingCashInTills.Text);
				shopCashManagment.Cash_difference_at_POS = Conversion.Val(txtCashDifferenceAtTill.Text);
				shopCashManagment.Cash_Difference_at_shop = Conversion.Val(txtCashDifferenceAtShop.Text);
				shopCashManagment.Cash_Counted = Conversion.Val(txtCashCounted.Text);
				shopCashManagment.Cash_submitted_to_bank = Conversion.Val(txtCashSubmittedToBank.Text);
				shopCashManagment.Cash_Submitted_to_HO = Conversion.Val(txtCashSubmmitedToHO.Text);
				shopCashManagment.Customer_Reciept = Conversion.Val(txtCustomerReceipt.Text);
				shopCashManagment.From_Ho = Conversion.Val(txtFromHO.Text);
				shopCashManagment.From_bank = Conversion.Val(txtFromBank.Text);
				shopCashManagment.Expenses = Conversion.Val(txtExpenses.Text);
				shopCashManagment.Supplier_Payment = Conversion.Val(txtSupplierPayment.Text);
				shopCashManagment.Cash_to_Ho = Conversion.Val(txtCashToHO.Text);
				shopCashManagment.Cash_to_bank = Conversion.Val(txtCashToBank.Text);
				shopCashManagment.Bank_Account_Id = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(txtCashSubmittedToBank.Tag)));
				shopCashManagment.Headoffice_Account_Id = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(txtCashSubmmitedToHO.Tag)));
				shopCashManagment.PosSubmittedCash = Conversion.Val(txtPOSSubmittedCash.Text);
				shopCashManagment.MiscIncome = Conversion.Val(txtMiscIncome.Text);
				shopCashManagment.OtherInFlow = Conversion.Val(txtOtherInFlow.Text);
				shopCashManagment.OtherOutFlow = Conversion.Val(txtOtherOutFlow.Text);
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					shopCashManagment.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				shopCashManagment.ActivityLog = new ActivityLog();
				shopCashManagment.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				shopCashManagment.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				shopCashManagment.ActivityLog.ScreenTitle = Name;
				shopCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				shopCashManagment = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			if (IsValidate())
			{
				string strCondition = " AND convert(datetime, convert(varchar, left(End_Time,11),102),102) between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + "' ";
				int num = Conversions.ToInteger(ddlShop.SelectedValue);
				grdAllRecords.DataSource = null;
				mobjDTShopCash = ShopCashManagmentDAL.GetAll(num, strCondition);
				grdAllRecords.DataSource = mobjDTShopCash;
				grdAllRecords.RetrieveStructure();
				UiCtrlGridBar1.txtGridTitle.Text = string.Format("Shop Cash Management ", dtpFrom.Value.ToString("dd/MMM/yyyy"), dtpTo.Value.ToString("dd/MMM/yyyy"));
				ApplyGridSettings();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				tabShopCashManagement_SelectedIndexChanged(null, null);
			}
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			try
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					GetBalances();
					FillModel();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
					{
						DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
						if (DateTime.Compare(dtClosingDate.Value, serverDateTime) > 0)
						{
							if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidClosingDate"), MessageBoxDefaultButton.Button2) == DialogResult.No)
							{
								dtClosingDate.Focus();
								return false;
							}
							Confirmation = false;
						}
						else
						{
							Confirmation = true;
						}
					}
					if ((!new POSCashManagmentDAL().IsAnyPOSOpened((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "FALSE", TextCompare: false) == 0) ? true : false)
					{
						frmPOSdetail frmPOSdetail2 = new frmPOSdetail();
						ModUtlGlobalFunctions.ApplyStyleSheet(frmPOSdetail2, "frmPOSdetail");
						frmPOSdetail2.ShowInTaskbar = false;
						frmPOSdetail2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						frmPOSdetail2.ShopClosingID = (int)Math.Round(Id);
						frmPOSdetail2.ShowDialog();
						return false;
					}
				}
				if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
					dtpFrom.Focus();
					return false;
				}
				if (Conversion.Val(txtCashSubmitted.Text) > Conversion.Val(txtCashCounted.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValPhysicalCash"));
					txtCashCounted.Focus();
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
			dtpTo.Value = CBOCollectionDAL.GetServerDateTime();
			int result = 0;
			int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
			if ((result >= 7) | (result == 0))
			{
				dtpFrom.Value = dtpTo.Value.AddDays(-7.0);
			}
			txtOpeningCash.Text = "";
			txtSkimmedCash.Text = "";
			txtCashtoPOS.Text = "";
			txtSystemCash.Text = "";
			txtPhysicalCash.Text = "";
			txtDifference.Text = "";
			txtCashSubmitted.Text = "";
			txtClosingCashInShop.Text = "";
			txtPhysicalCash.Text = "";
			txtDifference.Text = "";
			txtCashSubmitted.Text = "";
			txtClosingCashInShop.Text = "";
			txtClosingCashInTills.Text = "";
			txtCashDifferenceAtTill.Text = "";
			txtCashDifferenceAtShop.Text = "";
			txtCashCounted.Text = "0";
			txtCashSubmittedToBank.Text = "0";
			txtCashSubmmitedToHO.Text = "0";
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			DataTable shopAccounts = new ShopAccountTransactionDAL().GetShopAccounts(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			shopAccounts.TableName = "Account";
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(shopAccounts, "[Account_Name]='Head office'");
			if (filterDataFromDataTable.Count != 0)
			{
				txtCashSubmmitedToHO.Tag = filterDataFromDataTable[0][1].ToString();
				txtCashSubmmitedToHO.Enabled = true;
			}
			else
			{
				txtCashSubmmitedToHO.Enabled = false;
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(shopAccounts, "[Account_Name]='Bank Account'");
			if (filterDataFromDataTable.Count != 0)
			{
				txtCashSubmittedToBank.Tag = filterDataFromDataTable[0][1].ToString();
				txtCashSubmittedToBank.Enabled = true;
			}
			else
			{
				txtCashSubmittedToBank.Enabled = false;
			}
			string strSql = "Select  * from tblShopCashManagement where ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This is very first closing, so you have to provide start date & time to proceed further");
				frmVeryFirstClosing frmVeryFirstClosing2 = new frmVeryFirstClosing();
				frmVeryFirstClosing2.StartPosition = FormStartPosition.CenterParent;
				DialogResult dialogResult = frmVeryFirstClosing2.ShowDialog();
				if (dialogResult == DialogResult.OK)
				{
					OpenShop = new ShopCashManagmentDAL().GetOpenShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, frmVeryFirstClosing2.dtpClosingDate.Value);
					dtOpeningDate.Enabled = true;
				}
				else
				{
					Close();
				}
			}
			else
			{
				OpenShop = new ShopCashManagmentDAL().GetOpenShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				if ((dataTable.Rows.Count == 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Close_status"], "False", TextCompare: false)) ? true : false)
				{
					dtOpeningDate.Enabled = true;
				}
				else
				{
					dtOpeningDate.Enabled = false;
				}
			}
			Id = OpenShop.shopcashid;
			txtOpeningCash.Text = OpenShop.openingcash.ToString();
			dtClosingDate.MinDate = (DateTime)OpenShop.starttime;
			dtOpeningDate.Value = (DateTime)OpenShop.starttime;
			GetBalances();
			Confirmation = true;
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
			string systemConfigurationValue;
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(ddlShop.SelectedValue), "isShopAutoClosing").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					string strSql = "SELECT COUNT(IsClosed) AS status FROM tblPOSCashManagement WHERE IsClosed = 1 AND Shopid = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " AND posdate between '" + Conversions.ToString(dtOpeningDate.Value) + "' and '" + Conversions.ToString(dtClosingDate.Value) + "'";
					DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (dataRow != null && Conversions.ToInteger(dataRow["status"].ToString()) == 0)
					{
						MessageBox.Show("Shop cannot be closed without closing the shift.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return false;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowOneStoreClosingPerDay").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					string closingDate = dtClosingDate.Value.Date.ToString("yyyy-MM-dd");
					if (new ShopCashManagmentDAL().validateShopClosing(closingDate, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Shop is already closed today. Multiple shop closings in a day are not allowed. ");
						return false;
					}
				}
				POSCashManagment pOSCashManagment = new POSCashManagment();
				pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				pOSCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				pOSCashManagment.OpeningTime = PosOpeningTime;
				DateTime value = dtClosingDate.Value;
				bool flag = new POSCashManagmentDAL().CheckPendingHoldInvoices(pOSCashManagment, value);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(checked((long)Math.Round(mobjModel.shopid)), "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: false) == 0 && ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction") != null)
				{
					int num = Conversions.ToInteger(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction"));
					if (flag)
					{
						switch (num)
						{
						case 1:
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHoldInvoiceWarning"));
							break;
						case 2:
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHoldInvoiceBlock"));
							goto end_IL_0002;
						}
					}
				}
				if (ModUtlVariables.gblnRestaurant_Sales && ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction") != null)
				{
					int num2 = Conversions.ToInteger(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction"));
					if (flag)
					{
						switch (num2)
						{
						case 1:
							ModUtlGlobalFunctions.ShowInformationMessage("WARNING..!! Some orders are busy Or in billing state on \"Sales And Return Touch\" screen between last Daily Cash Flow Closing Date And Current Daily Cash Flow Date.");
							break;
						case 2:
							ModUtlGlobalFunctions.ShowInformationMessage("Daily Cash Flow closing is BLOCKED!! Some orders are busy or in billing state on \"Sales And Return Touch\" screen between last Daily Cash Flow date and current Daily Cash Flow date.");
							goto end_IL_0002;
						}
					}
				}
				DateTime dateTime = default(DateTime);
				systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AutoDataDeletion");
				if (((global::Utility.Utility.gblnIsReplicatedShop && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue.ToUpper(), "True", TextCompare: false) == 0)
				{
					try
					{
						string text = global::Utility.Utility.GetSystemConfigurationValue("AutoDataDeletionDays").ToString();
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0) | (Conversion.Val(text) == 0.0)))
						{
							dateTime = dtClosingDate.Value.AddDays(0.0 - Conversion.Val(text));
							goto end_IL_03dd;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDeletionDays"));
						goto end_IL_0002;
						end_IL_03dd:;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (Confirmation)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue.ToUpper(), "TRUE", TextCompare: false) != 0)
					{
						goto IL_0573;
					}
					PhysicalInventoryChecks objPhysicalInventoryChecks = new PhysicalInventoryChecks();
					objPhysicalInventoryChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					objPhysicalInventoryChecks.CheckDate = dtClosingDate.Value;
					PhysicalAuditDAL physicalAuditDAL = new PhysicalAuditDAL();
					bool fromAudit = false;
					DataTable dataTable = physicalAuditDAL.IsValidateForOpenStrsAtReceiveShop(ref objPhysicalInventoryChecks, ref fromAudit);
					if (dataTable.Rows.Count <= 0)
					{
						goto IL_0573;
					}
					bool result = false;
					bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Res_Audit_ReceiveShop").ToString(), out result);
					if (result)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPendingStrs"));
					}
					else
					{
						dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgIsAuditProceed"), MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.Yes)
						{
							goto IL_0573;
						}
					}
				}
			}
			goto end_IL_0002;
			IL_0573:
			ShopCashManagmentDAL shopCashManagmentDAL = new ShopCashManagmentDAL();
			shopCashManagmentDAL.CloseShop(mobjModel);
			try
			{
				double totalSales = getTotalSales();
				objdall.SendSMS("SMS-DCF-001", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PhysicalCash?=" + mobjModel.Physical_cash + ";?SubmittedCash?=" + txtCashSubmitted.Text + ";?ClosingCash?=" + mobjModel.Closing_cash_in_shop + ";?NetAmount?=" + totalSales + ";?Date?=" + dtClosingDate.Value.ToString("MM/dd/yyyy hh: mm:ss tt"));
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (((global::Utility.Utility.gblnIsReplicatedShop && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false) && Conversions.ToBoolean(systemConfigurationValue))
			{
				btnDeleteData_Click(null, null);
			}
			ModUtlGlobalFunctions.ShowInformationMessage("Successfully saved.");
			ReSetControls();
			GetAllRecords();
			end_IL_0002:;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		bool result2 = default(bool);
		return result2;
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
			if ((Mode == global::Utility.Utility.EnumDataMode.Edit) & (grdAllRecords.RowCount > 0))
			{
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
			}
			else if (Mode == global::Utility.Utility.EnumDataMode.Disabled)
			{
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool GetBalances(string Condition = "")
	{
		ShopCashManagmentDAL shopCashManagmentDAL = new ShopCashManagmentDAL();
		checked
		{
			try
			{
				DateTime value = dtClosingDate.Value;
				double accountBalance = shopCashManagmentDAL.GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.Customer);
				accountBalance += shopCashManagmentDAL.GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, "Membership Cash");
				txtCustomerReceipt.Text = accountBalance.ToString();
				txtMiscIncome.Text = shopCashManagmentDAL.GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, "Misc Income").ToString();
				txtOtherInFlow.Text = shopCashManagmentDAL.GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, "Other", "IN FLOW").ToString();
				txtOtherOutFlow.Text = Conversions.ToString(shopCashManagmentDAL.GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, "Other", "OUT FLOW") * -1.0);
				txtFromHO.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.HO, "Plus"));
				txtFromBank.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.Bank, "Plus"));
				txtExpenses.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.Expense) * -1.0);
				txtSupplierPayment.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.Supplier) * -1.0);
				txtCashToHO.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.HO, "Minus") * -1.0);
				txtCashToBank.Text = Conversions.ToString(new ShopCashManagmentDAL().GetAccountBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, OpenShop.starttime.Value, value, ShopCashManagmentDAL.AccountHead.Bank, "Minus") * -1.0);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtCashtoPOS.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetCashToPOS((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value).Compute("Sum(Amount)", "").ToString()));
				}
				else
				{
					txtCashtoPOS.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetCashToPOS((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID).Compute("Sum(Amount)", "").ToString()));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtCashDifferenceAtTill.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetCashDifferenceAtTills((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value).Compute("Sum(CashDiff)", "").ToString()));
				}
				else
				{
					txtCashDifferenceAtTill.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetCashDifferenceAtTills(Id, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID).Compute("Sum(CashDiff)", "").ToString()));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtSkimmedCash.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetSkimmedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value).Compute("Sum(Amount)", "").ToString()));
				}
				else
				{
					txtSkimmedCash.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetSkimmedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID).Compute("Sum(Amount)", "").ToString()));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtPOSSubmittedCash.Text = Conversions.ToString(GetPOSSubmittedCash());
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtPOSSubmittedCash.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetPOSSubmittedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value).Compute("Sum(CashSubmitted)", "").ToString()));
				}
				else
				{
					txtPOSSubmittedCash.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetPOSSubmittedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID).Compute("Sum(CashSubmitted)", "").ToString()));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtClosingCashInTills.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetClosingCashInTills((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value).Compute("Sum(ClosingCash)", "").ToString()));
				}
				else
				{
					txtClosingCashInTills.Text = Conversions.ToString(Conversion.Val(new POSCashManagmentDAL().GetClosingCashInTills((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID).Compute("Sum(ClosingCash)", "").ToString()));
				}
				Gettotal();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool Gettotal(string Condition = "")
	{
		try
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			num2 = Convert.ToDouble(Conversion.Val(txtFromHO.Text)) + Convert.ToDouble(Conversion.Val(txtFromBank.Text)) + Convert.ToDouble(Conversion.Val(txtSkimmedCash.Text)) + Convert.ToDouble(Conversion.Val(txtPOSSubmittedCash.Text)) + Convert.ToDouble(Conversion.Val(txtCustomerReceipt.Text) + Convert.ToDouble(Conversion.Val(txtOtherInFlow.Text)) + Convert.ToDouble(Conversion.Val(txtMiscIncome.Text)));
			num3 = Convert.ToDouble(Conversion.Val(txtExpenses.Text)) + Convert.ToDouble(Conversion.Val(txtSupplierPayment.Text)) + Convert.ToDouble(Conversion.Val(txtCashToHO.Text)) + Convert.ToDouble(Conversion.Val(txtCashToBank.Text)) + Convert.ToDouble(Conversion.Val(txtCashtoPOS.Text) + Convert.ToDouble(Conversion.Val(txtOtherOutFlow.Text)));
			num = num2 - num3 + Convert.ToDouble(Conversion.Val(txtOpeningCash.Text));
			txtTotalInflow.Text = Conversion.Val(num2).ToString();
			txtTotalInflo.Text = Conversion.Val(num2).ToString();
			txtTotalOutflo.Text = Conversion.Val(num3).ToString();
			txtSystemCashes.Text = Conversion.Val(num).ToString();
			txtTotalOutFlow.Text = Conversion.Val(num3).ToString();
			txtSystemCash.Text = Conversion.Val(num).ToString();
			num4 = Convert.ToDouble(Conversion.Val(txtCashCounted.Text)) - Convert.ToDouble(Conversion.Val(txtCashSubmittedToBank.Text)) - Convert.ToDouble(Conversion.Val(txtCashSubmmitedToHO.Text));
			txtClosingCashInShop.Text = num4.ToString();
			num5 = Convert.ToDouble(Conversion.Val(txtCashSubmittedToBank.Text)) + Convert.ToDouble(Conversion.Val(txtCashSubmmitedToHO.Text));
			txtCashSubmitted.Text = num5.ToString();
			txtPhysicalCash.Text = Conversions.ToString(Convert.ToDouble(Conversion.Val(txtCashCounted.Text)) - Convert.ToDouble(Conversion.Val(txtCashSubmitted.Text)));
			num6 = Convert.ToDouble(Conversion.Val(txtCashCounted.Text)) - Convert.ToDouble(Conversion.Val(txtSystemCash.Text));
			txtDifference.Text = Conversions.ToString(Math.Round(Conversion.Val(num6.ToString()), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound))));
			txtCashDifferenceAtShop.Text = Conversions.ToString(Convert.ToDouble(Conversion.Val(txtDifference.Text)));
			num7 = Convert.ToDouble(Conversion.Val(txtCashDifferenceAtShop.Text)) + Convert.ToDouble(Conversion.Val(txtCashDifferenceAtTill.Text.Trim()));
			txtTotalCashDifference.Text = Conversions.ToString(Convert.ToDouble(Conversion.Val(num7.ToString())));
			num8 = Convert.ToDouble(Conversion.Val(txtClosingCashInShop.Text)) + Convert.ToDouble(Conversion.Val(txtClosingCashInTills.Text));
			txtTotalCashAtShop.Text = num8.ToString();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmShopCashManagment_Activated(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
	}

	private void frmShopCashManagment_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmShopCashManagment_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control && e.KeyCode == Keys.S) ? true : false)
			{
				if (btnSave.Enabled)
				{
					btnSave_Click(btnSave, null);
				}
				return;
			}
			if ((e.Control && e.KeyCode == Keys.D) ? true : false)
			{
				if (btnDelete.Enabled)
				{
					btnSave_Click(btnDelete, null);
				}
				return;
			}
			if ((e.Control && e.KeyCode == Keys.N) ? true : false)
			{
				btnSave_Click(btnNew, null);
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
			if ((e.Control && e.KeyCode == Keys.P) ? true : false)
			{
				if (grdAllRecords.RowCount <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataExists"));
				}
				else
				{
					btnReports_ButtonClick(btnReports, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Daily Cash Flow");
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
			if (e.KeyCode != Keys.Escape)
			{
				return;
			}
			try
			{
				OSK.Kill();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopCashManagment_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				int result = 0;
				int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
				if (result > 0)
				{
					NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
					if (formSecurityControls["DataViewLimitation"] != null)
					{
						dtpFrom.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(checked(result * -1));
						dtpFrom.MinDate = dtpFrom.MinDate;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				rpt3inchReportMalaysia.Visible = true;
			}
			else
			{
				rpt3inchReportMalaysia.Visible = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmShopDailyPOSClosing.Name.ToString());
			POSReportBox.Visible = false;
			btnReports.Enabled = false;
			string text = "rptlandscapeReport";
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
			lbldeletedata.Visible = false;
			dtpDeleteData.Visible = false;
			btnDeleteData.Visible = false;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID <= 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			dtClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
			ReSetControls();
			FillCombos();
			GetAllRecords();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				btnCashDifferenceAtTillDetail.Visible = false;
				btnClosingCashInTillsDetail.Visible = false;
				btnPOSSubmittedCashDetail.Visible = false;
				btnSkimmedCashDetail.Visible = false;
				btn_cashtoPOS.Visible = false;
				grpShopCashDetail.Visible = false;
				grpShopCashDiffDetail.Visible = false;
				txtCashtoPOS.Visible = false;
				lblCashToPOS.Visible = false;
				txtSkimmedCash.Visible = false;
				lblSkimmedCash.Visible = false;
			}
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			if (isPOSEnabled())
			{
				btnTouchPOS.Visible = true;
				lblCashDiffAtShop.Text = "Cash Difference At Shop:";
				SetControls();
			}
			dtOpeningDate.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			dtClosingDate.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtOpeningCash.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalInflo.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalOutflo.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtSystemCashes.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashCounted.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtDifference.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashSubmittedToBank.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashSubmmitedToHO.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashSubmitted.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtPhysicalCash.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtSystemCash.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCustomerReceipt.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtFromHO.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtFromBank.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtPOSSubmittedCash.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtSkimmedCash.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtMiscIncome.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtOtherInFlow.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalInflow.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtClosingCashInShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtClosingCashInTills.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalCashAtShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtExpenses.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtSupplierPayment.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashToHO.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashToBank.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashtoPOS.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtOtherOutFlow.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalOutFlow.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtClosingCashInShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtClosingCashInTills.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalCashAtShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashDifferenceAtShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtCashDifferenceAtTill.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			txtTotalCashDifference.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			dtpFrom.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			dtpTo.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			ddlShop.Font = new Font("Century Gothic", 13f, FontStyle.Regular, GraphicsUnit.Point);
			chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			Label1.Text = "Summary Report";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSkimmedCashDetail_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmCashToPosDetails frmCashToPosDetails2 = new frmCashToPosDetails();
				frmCashToPosDetails2.StartPosition = FormStartPosition.CenterParent;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmCashToPosDetails2, frmCashToPosDetails2.Name);
				frmCashToPosDetails2.Text = "Skimmed Cash";
				if (isPOSEnabled())
				{
					foreach (Control control3 in frmCashToPosDetails2.Controls)
					{
						control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
						foreach (Control control4 in control3.Controls)
						{
							control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetSkimmedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value);
				}
				else
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetSkimmedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				frmCashToPosDetails2.grdAllRecords.RetrieveStructure();
				frmCashToPosDetails2.ShowDialog();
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

	private void btn_cashtoPOS_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmCashToPosDetails frmCashToPosDetails2 = new frmCashToPosDetails();
				frmCashToPosDetails2.StartPosition = FormStartPosition.CenterParent;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmCashToPosDetails2, frmCashToPosDetails2.Name);
				frmCashToPosDetails2.Text = "Cash to POS";
				if (isPOSEnabled())
				{
					foreach (Control control3 in frmCashToPosDetails2.Controls)
					{
						control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
						foreach (Control control4 in control3.Controls)
						{
							control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetCashToPOS((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value);
				}
				else
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetCashToPOS((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				frmCashToPosDetails2.grdAllRecords.RetrieveStructure();
				frmCashToPosDetails2.ShowDialog();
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

	private void btnCashcounted_Click(object sender, EventArgs e)
	{
		try
		{
			frmCashFlowNotesEntry frmCashFlowNotesEntry2 = new frmCashFlowNotesEntry();
			frmCashFlowNotesEntry2.StartPosition = FormStartPosition.CenterParent;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmCashFlowNotesEntry2, frmCashFlowNotesEntry2.Name);
			if (isPOSEnabled())
			{
				foreach (Control control3 in frmCashFlowNotesEntry2.Controls)
				{
					control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
					foreach (Control control4 in control3.Controls)
					{
						control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
					}
				}
			}
			frmCashFlowNotesEntry2.NotesDetails = Conversions.ToString(Interaction.IIf(txtCashCounted.Tag == null, "", RuntimeHelpers.GetObjectValue(txtCashCounted.Tag)));
			frmCashFlowNotesEntry2.isPOSEnabled = isPOSEnabled();
			frmCashFlowNotesEntry2.ShowDialog();
			txtCashCounted.Tag = frmCashFlowNotesEntry2.NotesDetails.ToString();
			txtCashCounted.Text = frmCashFlowNotesEntry2.Amount.ToString();
			Gettotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tabShopCashManagement_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (tabShopCashManagement.SelectedIndex == 1)
			{
				if (mobjControlList["btnprint"] == null)
				{
					btnReports.Enabled = false;
				}
				else if (grdAllRecords.RowCount < 1)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
				}
				btnSave.Enabled = false;
			}
			else
			{
				if (mobjControlList["btnsave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnReports.Enabled = false;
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
				btnSave_Click(btnNew, e);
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
			Cursor = Cursors.Default;
		}
	}

	private void btnPOSSubmittedCashDetail_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmCashToPosDetails frmCashToPosDetails2 = new frmCashToPosDetails();
				frmCashToPosDetails2.StartPosition = FormStartPosition.CenterParent;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmCashToPosDetails2, frmCashToPosDetails2.Name);
				frmCashToPosDetails2.Text = "POS Submitted Cash";
				if (isPOSEnabled())
				{
					foreach (Control control3 in frmCashToPosDetails2.Controls)
					{
						control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
						foreach (Control control4 in control3.Controls)
						{
							control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetPOSSubmittedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value);
				}
				else
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetPOSSubmittedCash((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				frmCashToPosDetails2.grdAllRecords.RetrieveStructure();
				frmCashToPosDetails2.ShowDialog();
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

	private void btnClosingCashInTillsDetail_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmCashToPosDetails frmCashToPosDetails2 = new frmCashToPosDetails();
				frmCashToPosDetails2.StartPosition = FormStartPosition.CenterParent;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmCashToPosDetails2, frmCashToPosDetails2.Name);
				frmCashToPosDetails2.Text = "Closing Cash in Till";
				if (isPOSEnabled())
				{
					foreach (Control control3 in frmCashToPosDetails2.Controls)
					{
						control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
						foreach (Control control4 in control3.Controls)
						{
							control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetClosingCashInTills((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value);
				}
				else
				{
					frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetClosingCashInTills((int)Math.Round(Id), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				frmCashToPosDetails2.grdAllRecords.RetrieveStructure();
				frmCashToPosDetails2.grdAllRecords.RootTable.Columns["ShopClosingID"].Visible = false;
				frmCashToPosDetails2.grdAllRecords.RootTable.Columns["shopid"].Visible = false;
				frmCashToPosDetails2.ShowDialog();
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

	private void btnCashDifferenceAtTillDetail_Click(object sender, EventArgs e)
	{
		try
		{
			frmCashToPosDetails frmCashToPosDetails2 = new frmCashToPosDetails();
			frmCashToPosDetails2.StartPosition = FormStartPosition.CenterParent;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmCashToPosDetails2, frmCashToPosDetails2.Name);
			frmCashToPosDetails2.Text = "Cash Difference at Till";
			if (isPOSEnabled())
			{
				foreach (Control control3 in frmCashToPosDetails2.Controls)
				{
					control3.Font = new Font(control3.Font.FontFamily, control3.Font.Size, FontStyle.Bold);
					foreach (Control control4 in control3.Controls)
					{
						control4.Font = new Font(control4.Font.FontFamily, control4.Font.Size, FontStyle.Bold);
					}
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetCashDifferenceAtTills(checked((int)Math.Round(Id)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtClosingDate.Value);
			}
			else
			{
				frmCashToPosDetails2.grdAllRecords.DataSource = new POSCashManagmentDAL().GetCashDifferenceAtTills(Id, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			frmCashToPosDetails2.grdAllRecords.RetrieveStructure();
			frmCashToPosDetails2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmittedToBank_TextChanged(object sender, EventArgs e)
	{
		try
		{
			Gettotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmmitedToHO_TextChanged(object sender, EventArgs e)
	{
		try
		{
			Gettotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashCounted_LostFocus(object sender, EventArgs e)
	{
		try
		{
			txtCashCounted.Text = Conversions.ToString(Math.Round(Conversion.Val(txtCashCounted.Text.ToString()), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashCounted_TextChanged(object sender, EventArgs e)
	{
		try
		{
			Gettotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashCounted_KeyPress(object sender, KeyPressEventArgs e)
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
			if (e.KeyChar == '.')
			{
				if (txtCashCounted.Text.Contains("."))
				{
					e.Handled = true;
				}
				else
				{
					e.Handled = false;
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

	private void txtCashSubmittedToBank_KeyPress(object sender, KeyPressEventArgs e)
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
			if (e.KeyChar == '.')
			{
				e.Handled = false;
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

	private void txtCashSubmmitedToHO_KeyPress(object sender, KeyPressEventArgs e)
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
			if (e.KeyChar == '.')
			{
				e.Handled = false;
			}
			if (txtCashSubmmitedToHO.Text.Contains("."))
			{
				e.Handled = true;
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

	private void FunAddReportParameters(int Report)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			switch (Report)
			{
			case 0:
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
				{
					hashtable.Add("ShowHeader", true);
				}
				else
				{
					hashtable.Add("ShowHeader", false);
				}
				hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosDayEndClosingReport.rpt");
				break;
			case 1:
				hashtable.Add("ShowHeader1", true);
				hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosDayEndClosing3inchReport.rpt");
				break;
			case 2:
				hashtable.Add("ShowHeader1", true);
				hashtable.Add("ReportPath", "\\Shop Activiites\\ConsolidatedZReport.rdlc");
				break;
			}
			hashtable.Add("StrCompanyName", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintShopNameonReports").ToUpper(), "FALSE", TextCompare: false) == 0, global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)));
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] =", ddlShop.SelectedValue)));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				hashtable.Add("StrCompanyAddress", dataTable.Rows[0]["Address"].ToString());
			}
			else
			{
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress.ToString());
			}
			hashtable.Add("ShowPOSDetail", chkDetailReport.Checked);
			hashtable.Add("ShopID", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			try
			{
				hashtable.Add("ShowMultiplePayments", Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Allow_multiple_payments").ToString()));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				hashtable.Add("ShowMultiplePayments", false);
				ProjectData.ClearProjectError();
			}
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			DateTime dateTime = Conversions.ToDate(grdAllRecords.CurrentRow.Cells[2].Value);
			DateTime dateTime2 = Conversions.ToDate(grdAllRecords.CurrentRow.Cells[3].Value);
			int num5 = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells[0].Value);
			objDal = new ShopCashManagmentDAL();
			num = objDal.GetSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5);
			num += objDal.GetCashSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, objDal.GetGiftCardCashSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5)));
			}
			num2 = objDal.GetSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5, CustomerCredit: true);
			num3 = objDal.GetNetCCSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, objDal.GetGiftCardCCSales(dateTime, dateTime2, Conversions.ToInteger(ddlShop.SelectedValue), num5)));
			}
			hashtable.Add("NetCashSales", num);
			hashtable.Add("CustomerCreditSales", num2);
			hashtable.Add("CreditCardSales", num3);
			hashtable.Add("@ShopId", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("@Shopcashid", num5);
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
			switch (Report)
			{
			case 1:
			{
				hashtable.Add("CompanyName", hashtable["StrCompanyName"].ToString());
				hashtable.Add("Address", hashtable["StrCompanyAddress"].ToString());
				hashtable.Add("ShowPosDetails", hashtable["ShowPOSDetail"].ToString());
				hashtable.Add("ShopCashId", hashtable["@Shopcashid"].ToString());
				ReportViewerFor2005 reportViewerFor2 = new ReportViewerFor2005();
				reportViewerFor2.Print = false;
				reportViewerFor2.paramlist = hashtable;
				reportViewerFor2.InvoiceType = "POSDayEndClosing";
				reportViewerFor2.ShowDialog();
				reportViewerFor2.HideDetail = false;
				reportViewerFor2.Dispose();
				break;
			}
			case 2:
			{
				num4 = Conversions.ToDouble(grdAllRecords.CurrentRow.Cells[9].Value);
				num4 = Math.Round(num4, global::Utility.Utility.gintAmountRound);
				hashtable.Add("CompanyName", hashtable["StrCompanyName"].ToString());
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(hashtable["StrCompanyAddress"], "", TextCompare: false))
				{
					hashtable["StrCompanyAddress"] = " ";
				}
				hashtable.Add("Address", hashtable["StrCompanyAddress"].ToString());
				hashtable.Add("ShowPosDetails", hashtable["ShowPOSDetail"].ToString());
				hashtable.Add("ShopCashId", hashtable["@Shopcashid"].ToString());
				hashtable.Add("Expenses", num4);
				hashtable.Add("PointInValue", global::Utility.Utility.gintAmountRound);
				hashtable.Add("StartTime", dateTime);
				hashtable.Add("EndTime", dateTime2);
				ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
				reportViewerFor.Print = false;
				reportViewerFor.paramlist = hashtable;
				reportViewerFor.InvoiceType = "POSDayEndClosingMalaysia";
				reportViewerFor.ShowDialog();
				reportViewerFor.HideDetail = false;
				reportViewerFor.Dispose();
				break;
			}
			default:
			{
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
				break;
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

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable != null && grdAllRecords.RecordCount >= 1)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), rptlandscapeReport.Name, TextCompare: false) == 0)
				{
					FunAddReportParameters(0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), rpt3inchReport.Name, TextCompare: false) == 0)
				{
					FunAddReportParameters(1);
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

	private void rptprint_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable != null && grdAllRecords.RecordCount >= 1)
			{
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptlandscapeReport.Name, TextCompare: false) == 0)
				{
					FunAddReportParameters(0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rpt3inchReport.Name, TextCompare: false) == 0)
				{
					FunAddReportParameters(1);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rpt3inchReportMalaysia.Name, TextCompare: false) == 0)
				{
					FunAddReportParameters(2);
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

	private void btnShowDetail_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnShowDetail.Text, "Show Detail", TextCompare: false) == 0)
		{
			pnlDetailHiding.Visible = true;
			btnShowDetail.Text = "Hide Detail";
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnShowDetail.Text, "Hide Detail", TextCompare: false) == 0)
		{
			pnlDetailHiding.Visible = false;
			btnShowDetail.Text = "Show Detail";
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			string shopCashId = Conversions.ToString(grdAllRecords.CurrentRow.Cells["shopcashid"].Value);
			string voucherCode = new ShopCashManagmentDAL().GetVoucherCode(shopCashId);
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

	private void dtClosingDate_Leave(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Refreshing Values");
			GetBalances();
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

	private void txtPhysicalCash_TextChanged(object sender, EventArgs e)
	{
	}

	/// <summary>
	///  CR # 4872
	///  When Auto Closing is Enabled in Enhanced POS Closing then this func will be used to get pos submitted cash
	///  </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	private double GetPOSSubmittedCash()
	{
		try
		{
			POSCashManagment pOSCashManagment = new POSCashManagment();
			pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			pOSCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			pOSCashManagment.POSDate = dtClosingDate.Value;
			string strSql = "select max(posdate) from tblPOSCashManagement where isclosed=1 and Shopid = " + Conversions.ToString(pOSCashManagment.ShopID) + "";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					string s = dataRow[0].ToString();
					POSCashManagment pOSCashManagment2 = pOSCashManagment;
					DateTime result = pOSCashManagment2.OpeningTime;
					DateTime.TryParse(s, out result);
					pOSCashManagment2.OpeningTime = result;
					pOSCashManagment.OpeningTime = pOSCashManagment.OpeningTime.AddSeconds(1.0);
					PosOpeningTime = pOSCashManagment.OpeningTime.AddSeconds(1.0);
				}
				else
				{
					pOSCashManagment.OpeningTime = (DateTime)OpenShop.starttime;
					PosOpeningTime = (DateTime)OpenShop.starttime;
				}
			}
			else
			{
				pOSCashManagment.OpeningTime = (DateTime)OpenShop.starttime;
				PosOpeningTime = (DateTime)OpenShop.starttime;
			}
			DataTable dataTable = new POSCashManagmentDAL().GenerateXReport(pOSCashManagment, AutoShopClosing: true);
			return Conversion.Val(dataTable.Compute("Sum([Cash Received])", "").ToString());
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			GetAllRecords();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.MoveFirst();
			Application.DoEvents();
			Application.DoEvents();
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.MoveToRowIndex(0);
				SelectRowAndHandleDoubleClick();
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

	private void SelectRowAndHandleDoubleClick()
	{
		GridEXRow row = grdAllRecords.GetRow();
		if ((row != null && row.DataRow != null) ? true : false)
		{
			GridEXRow currentRow = grdAllRecords.CurrentRow;
			PosOpeningTime = Conversions.ToDate(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[3].Value);
			shopId = Conversions.ToInteger(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[1].Value);
			shopcashid = Conversions.ToDouble(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[0].Value);
		}
		Id = shopcashid;
		OpenShop = new ShopCashManagmentDAL().GetOpenShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		PosOpeningTime = (DateTime)OpenShop.starttime;
		shopcashid = OpenShop.shopcashid;
		Id = OpenShop.shopcashid;
	}

	public frmShopCashManagment()
	{
		base.Activated += frmShopCashManagment_Activated;
		base.FormClosing += frmShopCashManagment_FormClosing;
		base.KeyDown += frmShopCashManagment_KeyDown;
		base.Load += frmShopCashManagment_Load;
		__ENCAddToList(this);
		objdall = new SMSConfigurationDAL();
		Confirmation = true;
		FocusedControl = string.Empty;
		InitializeComponent();
	}

	private void btnDeleteData_Click(object sender, EventArgs e)
	{
		DateTime dateTime = default(DateTime);
		try
		{
			string text = global::Utility.Utility.GetSystemConfigurationValue("AutoDataDeletionDays").ToString();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0) | (Conversion.Val(text) == 0.0))
			{
				return;
			}
			dateTime = dtClosingDate.Value.AddDays(0.0 - Conversion.Val(text));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		ModUtlGlobalFunctions.ShowProgressBar("Processing...");
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (new PhysicalAuditDAL().PhysicalAudit(dateTime.Date, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sqlTransaction, ModUtlVariables.gObjUserInfo, ModUtlVariables.ExchangeRate, isDataLogEntry: true))
			{
				UtilityDAL.ShopDataDeletion(dateTime, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToBoolean(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3, false, ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)), sqlTransaction);
				sqlTransaction.Commit();
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar();
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar();
				sqlTransaction.Rollback();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
			{
				sqlConnection.Close();
			}
			btnDeleteData.Enabled = true;
		}
	}

	private double getTotalSales()
	{
		try
		{
			DateTime value = dtClosingDate.Value;
			string text = "SELECT     sum( NT_amount) AS NetAmount FROM         tblSales  WHERE shop_id =  " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "   and  (sale_date  BETWEEN '" + OpenShop.starttime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + value.ToString("yyyy-MM-dd hh:mm:ss tt") + "') ";
			DataTable dataTable = new DataTable();
			dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			if (dataTable.Rows.Count > 0)
			{
				return Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetControls()
	{
		foreach (Control control11 in Controls)
		{
			control11.Font = new Font(control11.Font.FontFamily, control11.Font.Size, FontStyle.Bold);
			foreach (Control control12 in control11.Controls)
			{
				control12.Font = new Font(control12.Font.FontFamily, control12.Font.Size, FontStyle.Bold);
			}
		}
		foreach (TabPage tabPage in tabShopCashManagement.TabPages)
		{
			tabPage.Font = new Font(tabPage.Font.FontFamily, tabPage.Font.Size, FontStyle.Bold);
			foreach (Control control13 in tabPage.Controls)
			{
				control13.Font = new Font(control13.Font.FontFamily, control13.Font.Size, FontStyle.Bold);
				foreach (Control control14 in control13.Controls)
				{
					control14.Font = new Font(control14.Font.FontFamily, control14.Font.Size, FontStyle.Bold);
					foreach (Control control15 in control14.Controls)
					{
						control15.Font = new Font(control15.Font.FontFamily, control15.Font.Size, FontStyle.Bold);
						foreach (Control control16 in control15.Controls)
						{
							control16.Font = new Font(control16.Font.FontFamily, control16.Font.Size, FontStyle.Bold);
							foreach (Control control17 in control16.Controls)
							{
								control17.Font = new Font(control17.Font.FontFamily, control17.Font.Size, FontStyle.Bold);
								foreach (Control control18 in control17.Controls)
								{
									control18.Font = new Font(control18.Font.FontFamily, control18.Font.Size, FontStyle.Bold);
									foreach (Control control19 in control18.Controls)
									{
										control19.Font = new Font(control19.Font.FontFamily, control19.Font.Size, FontStyle.Bold);
										foreach (Control control20 in control19.Controls)
										{
											control20.Font = new Font(control20.Font.FontFamily, control20.Font.Size, FontStyle.Bold);
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public bool isPOSEnabled()
	{
		bool flag = false;
		bool result = default(bool);
		try
		{
			object machineName = Environment.MachineName;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select IsTouchPOSEnabled from tblComputerList where computer_name = '", machineName), "' "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnTouchPOS_Click(object sender, EventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmPOS");
			if (formSecurityControls["View"] != null)
			{
				Close();
				MyProject.Forms.frmPOS.ShowDialog();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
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

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "SubmittedToHo", TextCompare: false) == 0)
			{
				txtCashSubmmitedToHO.Focus();
				FocusedControl = string.Empty;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "CashCounted", TextCompare: false) == 0)
			{
				txtCashCounted.Focus();
				FocusedControl = string.Empty;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "SubmittedToBank", TextCompare: false) == 0)
			{
				txtCashSubmittedToBank.Focus();
				FocusedControl = string.Empty;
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

	private void txtCashCounted_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "CashCounted";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmmitedToHO_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "SubmittedToHo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmittedToBank_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "SubmittedToBank";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtOpeningDate_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			OpenShop.starttime = dtOpeningDate.Value;
			ModUtlGlobalFunctions.ShowProgressBar("Refreshing Values");
			GetBalances();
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

	private void chkDetailReport_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDetailReport.Checked)
			{
				chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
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

	private void dtOpeningDate_DropDown(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DateTimePicker dateTimePicker = (DateTimePicker)sender;
				int value = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtOpeningDate.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtOpeningDate.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtClosingDate.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtClosingDate.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpFrom.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpFrom.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpTo.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpTo.Handle, 4104, 0, (IntPtr)0);
				}
				IntPtr intPtr = new IntPtr(value);
				SetWindowTheme(intPtr, "", "");
				int windowLong = GetWindowLong(intPtr, -16);
				SetWindowTheme(intPtr, "", "");
				Rectangle data = default(Rectangle);
				SendMessage(intPtr, 4105, 0, ref data);
				data.Width += 28;
				data.Height += 6;
				SetWindowLong(intPtr, -16, windowLong);
				MoveWindow(intPtr, 0, 0, data.Right, data.Bottom, repaint: true);
				object obj = GetParent(intPtr);
				IntPtr intPtr2 = default(IntPtr);
				MoveWindow((obj != null) ? ((IntPtr)obj) : intPtr2, 0, 0, data.Right, data.Bottom, repaint: true);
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

	private void GenerateZReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (Id == 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select a Record first");
				return;
			}
			object obj = ddlShop.Text;
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(obj, null, "Split", new object[1] { "   " }, null, null, null), new object[1] { 0 }, null), null, "Replace", new object[2] { "[", "" }, null, null, null));
			objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Replace", new object[2] { "]", "" }, null, null, null));
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Account Reports\\rptDailyZ01Report.rdlc");
			hashtable.Add("startDate", Strings.Format(PosOpeningTime, "yyyy-MM-dd"));
			hashtable.Add("endDate", Strings.Format(PosOpeningTime.AddDays(1.0), "yyyy-MM-dd"));
			hashtable.Add("shopId", shopId);
			hashtable.Add("shopName", RuntimeHelpers.GetObjectValue(obj));
			hashtable.Add("dateOnly", Strings.Format(PosOpeningTime, "dd/MM/yyyy").ToString());
			hashtable.Add("POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("shopCode", RuntimeHelpers.GetObjectValue(objectValue));
			hashtable.Add("PointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("PointInQty", global::Utility.Utility.gintQtyRound);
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
			reportViewerFor.InvoiceType = "DailyZ01Report";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPrint1_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnPrint1.ToolTipText, "Portrait Report", TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnPrint1.Tag.ToString(), rpt3inchReport.Name, TextCompare: false) == 0)
			{
				FunAddReport3inchPramaters();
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

	private void rptprint1_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptlandscapeReport.Name, TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rpt3inchReport1.Name, TextCompare: false) == 0)
			{
				FunAddReport3inchPramaters();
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

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			shpcashid = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells[0].Value);
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			hashtable.Add("ReportPath", "\\Shop Activiites\\rptPOSCashManagement.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] =", ddlShop.SelectedValue)));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				hashtable.Add("StrCompanyAddress", dataTable.Rows[0]["Address"].ToString());
			}
			else
			{
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress.ToString());
			}
			hashtable.Add("@POSCashID", shpcashid);
			hashtable.Add("@ShopID", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("SubreportView", chkDetailReport1.Checked);
			hashtable.Add("ShowSaleDetail", chkDetailReport1.Checked);
			hashtable.Add("@POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("ShowMultiplePayments", Conversions.ToBoolean("True"));
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void FunAddReport3inchPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			shpcashid = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells[0].Value);
			hashtable.Add("ReportPath", "\\Shop Activiites\\POSCashManagement.rdlc");
			hashtable.Add("CompanyNamePOS", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] =", ddlShop.SelectedValue)));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				hashtable.Add("AddressPOS", dataTable.Rows[0]["Address"].ToString());
			}
			else
			{
				hashtable.Add("AddressPOS", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress.ToString());
			}
			hashtable.Add("POSCashID", shpcashid);
			hashtable.Add("ShopIDPOS", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("SubreportShowPOS", chkDetailReport1.Checked);
			hashtable.Add("ShowSaleDetailPOS", chkDetailReport1.Checked);
			hashtable.Add("UserPOS", ModUtlVariables.gObjUserInfo.POSID);
			hashtable.Add("ShowMultiplePaymentsPOS", Conversions.ToBoolean("True"));
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "POSCashManagement";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string FunAddReportCriteria()
	{
		throw new NotImplementedException();
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	private void chkDetailReport1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDetailReport1.Checked)
			{
				chkDetailReport1.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				chkDetailReport1.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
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

	private void ddlShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(ddlShop.SelectedValue), "isShopAutoClosing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			POSReportBox.Visible = true;
		}
		else
		{
			POSReportBox.Visible = false;
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		GridEXRow row = grdAllRecords.GetRow();
		if ((row != null && row.DataRow != null) ? true : false)
		{
			GridEXRow currentRow = grdAllRecords.CurrentRow;
			PosOpeningTime = Conversions.ToDate(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[3].Value);
			shopId = Conversions.ToInteger(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[1].Value);
			shopcashid = Conversions.ToDouble(((GridEXCell[])((ICollection)currentRow.Cells).SyncRoot)[0].Value);
		}
		Id = shopcashid;
		OpenShop = new ShopCashManagmentDAL().GetOpenShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		PosOpeningTime = (DateTime)OpenShop.starttime;
		shopcashid = OpenShop.shopcashid;
		Id = OpenShop.shopcashid;
	}
}
