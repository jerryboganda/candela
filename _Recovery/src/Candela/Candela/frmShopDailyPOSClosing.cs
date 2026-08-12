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
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopDailyPOSClosing : Form, IGeneral, IReportsInterface
{
	private enum GridCol
	{
		colSDRID,
		colShopID,
		colShiftName,
		colShop,
		colSDRDate,
		colComments,
		colDate,
		colOpeningBalance,
		colPhysicalCash,
		colSubmittedCash,
		colClosingBalance,
		colSystemCash,
		colCashDifference
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDaySummaryReport")]
	private TabControl _TabDaySummaryReport;

	[AccessedThroughProperty("TabPgDaySummaryReport")]
	private TabPage _TabPgDaySummaryReport;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkSystemCash")]
	private CheckBox _chkSystemCash;

	[AccessedThroughProperty("fraSysCash")]
	private GroupBox _fraSysCash;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("txtCashDifference")]
	private TextBox _txtCashDifference;

	[AccessedThroughProperty("txtCash")]
	private TextBox _txtCash;

	[AccessedThroughProperty("txtSystemCash")]
	private TextBox _txtSystemCash;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("txtMessage")]
	private TextBox _txtMessage;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtSDRDate")]
	private DateTimePicker _dtSDRDate;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("UilstShop")]
	private uiListControl _UilstShop;

	[AccessedThroughProperty("grpBoxDateRange")]
	private GroupBox _grpBoxDateRange;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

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

	[AccessedThroughProperty("btnReport")]
	private Button _btnReport;

	[AccessedThroughProperty("txtClosing")]
	private TextBox _txtClosing;

	[AccessedThroughProperty("txtCashSubmitted")]
	private TextBox _txtCashSubmitted;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtPhysicalCash")]
	private TextBox _txtPhysicalCash;

	[AccessedThroughProperty("txtOpeningBalance")]
	private TextBox _txtOpeningBalance;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private NameValueCollection mobjControlList;

	private ModelPOSClosing mobjModel;

	private double dblCreditCardCommission;

	private double dblCreditCardOpeningBalance;

	private double dblCreditCardCurrentBalance;

	private double dblCreditCardClosingBalance;

	private double dblCheckDepositedOrReceived;

	private double dblCurrentCreditCardClosing;

	private double dblShopTotExpenses;

	public double dblGlobal_POSCreditCardCommission;

	public double dblGlobal_POSCreditCardOpeningBalance;

	public double dblGlobal_POSCurrentCreditCardBalance;

	public double dblGlobal_POSChequeRecivedDeposited;

	private double dblGlobal_POSCreditCardClosingBalance;

	private double dblGlobal_CreditCardCommission;

	private double dblGlobal_CreditCardOpeningBalance;

	private double dblGlobal_CurrentCreditCardBalance;

	private double dblGlobal_ChequeRecivedDeposited;

	private double dblGlobal_CreditCardClosingBalance;

	private double dblGlobal_CashSales;

	private double dblGlobal_CashSalesReturn;

	private double dblGlobal_CreditSalesReturn;

	private double dblGlobal_CashDifference;

	private double dblGlobal_PhysicalCash;

	private double dblGlobal_Expense;

	private double dblGlobal_CashSubmitted;

	public double dblGlobal_CashMemberShipFee;

	public double dblGlobal_MemberShipFeeOnCreditCard;

	private double dblGlobal_CreditCardSales;

	private double dblGlobal_CreditSales;

	private double dblGlobal_VendorPayments;

	private double dblGlobal_VendorBankPayments;

	private double dblGlobal_CustomerSales;

	private double dblGlobal_FromHOAccount;

	private double dblGlobal_FromBankAccount;

	private double dblGlobal_FromOtherAccount;

	private double dblGlobal_ToHOAccount;

	private double dblGlobal_ToBankAccount;

	private double dblGlobal_ToOtherAccount;

	private string dblGlobal_ExpenseString;

	public double dblGlobal_OpeningPayableTOHO;

	public double dblGlobal_NetCashSales;

	public double dblGlobal_FranchiseGrossMargin_HO;

	public double dblGlobal_FranchiseGrossMargin_Franchise;

	public double dblGlobal_GrossSalesShare_HO;

	public double dblGlobal_FranchiseExpenseReceivableFromHO;

	public double dblGlobal_AmountReceivedFromHO;

	public double dblGlobal_AmountPaidToHO;

	private double dblGlobal_CashProductDiscount;

	private double dblGlobal_CreditProductDiscount;

	public double dblGlobal_ProductDiscount_HO;

	public double dblGlobal_ProductDiscount_Franchise;

	public double dblGlobal_CashMembershipDiscount;

	public double dblGlobal_CreditMembershipDiscount;

	public double dblGlobal_MembershipDiscountHO;

	public double dblGlobal_MembershipDiscountFranchise;

	public double dblGlobal_CashDiscountHO;

	public double dblGlobal_CashDiscountFranchise;

	public double dblGlobal_DisocuntFranchiseFinal;

	public double dblGlobal_DiscountHOFinal;

	public double dblGlobal_FranchiseNetMargin;

	public double dblGlobal_FranchiseNetMargin_HO;

	private double dblGlobal_POSIncome;

	private double dblGlobal_Income;

	private double dblGlobal_POSSubmittedCash;

	internal virtual TabControl TabDaySummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDaySummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDaySummaryReport = value;
		}
	}

	internal virtual TabPage TabPgDaySummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgDaySummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgDaySummaryReport = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			RowLoadEventHandler value3 = grdAllRecords_FormattingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.FormattingRow -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.FormattingRow += value3;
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

	internal virtual CheckBox chkSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSystemCash_CheckedChanged;
			if (_chkSystemCash != null)
			{
				_chkSystemCash.CheckedChanged -= value2;
			}
			_chkSystemCash = value;
			if (_chkSystemCash != null)
			{
				_chkSystemCash.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox fraSysCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _fraSysCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_fraSysCash = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual TextBox txtCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashDifference = value;
		}
	}

	internal virtual TextBox txtCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCash_TextChanged;
			if (_txtCash != null)
			{
				_txtCash.TextChanged -= value2;
			}
			_txtCash = value;
			if (_txtCash != null)
			{
				_txtCash.TextChanged += value2;
			}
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

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual TextBox txtMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMessage = value;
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

	internal virtual DateTimePicker dtSDRDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSDRDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtSDRDate_Validated;
			EventHandler value3 = dtSDRDate_ValueChanged;
			if (_dtSDRDate != null)
			{
				_dtSDRDate.Validated -= value2;
				_dtSDRDate.ValueChanged -= value3;
			}
			_dtSDRDate = value;
			if (_dtSDRDate != null)
			{
				_dtSDRDate.Validated += value2;
				_dtSDRDate.ValueChanged += value3;
			}
		}
	}

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual uiListControl UilstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _UilstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = UilstShop_SelectedIndexChaned;
			EventHandler value2 = UilstShop_Load;
			if (_UilstShop != null)
			{
				_UilstShop.SelectedIndexChaned -= obj;
				_UilstShop.Load -= value2;
			}
			_UilstShop = value;
			if (_UilstShop != null)
			{
				_UilstShop.SelectedIndexChaned += obj;
				_UilstShop.Load += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxDateRange = value;
		}
	}

	internal virtual DateTimePicker dtToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dtToDate_Validating;
			EventHandler value3 = dtToDate_LostFocus;
			if (_dtToDate != null)
			{
				_dtToDate.Validating -= value2;
				_dtToDate.Validated -= value3;
			}
			_dtToDate = value;
			if (_dtToDate != null)
			{
				_dtToDate.Validating += value2;
				_dtToDate.Validated += value3;
			}
		}
	}

	internal virtual Label lblSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeparator = value;
		}
	}

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dtFromDate_Validating;
			EventHandler value3 = dtFromDate_LostFocus;
			if (_dtFromDate != null)
			{
				_dtFromDate.Validating -= value2;
				_dtFromDate.Validated -= value3;
			}
			_dtFromDate = value;
			if (_dtFromDate != null)
			{
				_dtFromDate.Validating += value2;
				_dtFromDate.Validated += value3;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = Button1_Click;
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

	internal virtual TextBox txtClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosing = value;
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
			_txtPhysicalCash = value;
		}
	}

	internal virtual TextBox txtOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpeningBalance = value;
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

	[DebuggerNonUserCode]
	public frmShopDailyPOSClosing()
	{
		base.Activated += frmShopDailyPOSClosing_Activated;
		base.FormClosing += frmShopDailyPOSClosing_FormClosing;
		base.KeyDown += frmShopDailyPOSClosing_KeyDown;
		base.Load += frmShopDailyPOSClosing_Load;
		__ENCAddToList(this);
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
		this.TabDaySummaryReport = new System.Windows.Forms.TabControl();
		this.TabPgDaySummaryReport = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnReport = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtClosing = new System.Windows.Forms.TextBox();
		this.txtCashSubmitted = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtPhysicalCash = new System.Windows.Forms.TextBox();
		this.txtOpeningBalance = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.chkSystemCash = new System.Windows.Forms.CheckBox();
		this.fraSysCash = new System.Windows.Forms.GroupBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.txtCashDifference = new System.Windows.Forms.TextBox();
		this.txtCash = new System.Windows.Forms.TextBox();
		this.txtSystemCash = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.txtMessage = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtSDRDate = new System.Windows.Forms.DateTimePicker();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.UilstShop = new Candela.uiListControl();
		this.grpBoxDateRange = new System.Windows.Forms.GroupBox();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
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
		this.TabDaySummaryReport.SuspendLayout();
		this.TabPgDaySummaryReport.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.fraSysCash.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.grpBoxDateRange.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabDaySummaryReport.Controls.Add(this.TabPgDaySummaryReport);
		System.Windows.Forms.TabControl tabDaySummaryReport = this.TabDaySummaryReport;
		System.Drawing.Point location = new System.Drawing.Point(2, 4);
		tabDaySummaryReport.Location = location;
		System.Windows.Forms.TabControl tabDaySummaryReport2 = this.TabDaySummaryReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDaySummaryReport2.Margin = margin;
		this.TabDaySummaryReport.Name = "TabDaySummaryReport";
		System.Windows.Forms.TabControl tabDaySummaryReport3 = this.TabDaySummaryReport;
		location = new System.Drawing.Point(0, 0);
		tabDaySummaryReport3.Padding = location;
		this.TabDaySummaryReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDaySummaryReport4 = this.TabDaySummaryReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 553);
		tabDaySummaryReport4.Size = size;
		this.TabDaySummaryReport.TabIndex = 4;
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox2);
		this.TabPgDaySummaryReport.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDaySummaryReport = this.TabPgDaySummaryReport;
		location = new System.Drawing.Point(4, 22);
		tabPgDaySummaryReport.Location = location;
		System.Windows.Forms.TabPage tabPgDaySummaryReport2 = this.TabPgDaySummaryReport;
		margin = new System.Windows.Forms.Padding(0);
		tabPgDaySummaryReport2.Margin = margin;
		this.TabPgDaySummaryReport.Name = "TabPgDaySummaryReport";
		System.Windows.Forms.TabPage tabPgDaySummaryReport3 = this.TabPgDaySummaryReport;
		size = new System.Drawing.Size(1020, 527);
		tabPgDaySummaryReport3.Size = size;
		this.TabPgDaySummaryReport.TabIndex = 0;
		this.TabPgDaySummaryReport.Text = "Daily Cash Flow";
		this.TabPgDaySummaryReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnReport);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 287);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 237);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button = this.btnReport;
		location = new System.Drawing.Point(802, 214);
		button.Location = location;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.Button button2 = this.btnReport;
		size = new System.Drawing.Size(185, 23);
		button2.Size = size;
		this.btnReport.TabIndex = 1;
		this.btnReport.Text = "Report";
		this.btnReport.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 167);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 275);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.txtClosing);
		this.GroupBox3.Controls.Add(this.txtCashSubmitted);
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.txtPhysicalCash);
		this.GroupBox3.Controls.Add(this.txtOpeningBalance);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.chkSystemCash);
		this.GroupBox3.Controls.Add(this.fraSysCash);
		this.GroupBox3.Controls.Add(this.txtMessage);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.dtSDRDate);
		this.GroupBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(421, 12);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(566, 257);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 16;
		this.GroupBox3.TabStop = false;
		this.txtClosing.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox = this.txtClosing;
		location = new System.Drawing.Point(418, 159);
		textBox.Location = location;
		this.txtClosing.MaxLength = 50;
		this.txtClosing.Name = "txtClosing";
		this.txtClosing.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtClosing;
		size = new System.Drawing.Size(117, 21);
		textBox2.Size = size;
		this.txtClosing.TabIndex = 27;
		this.txtClosing.Tag = "";
		this.txtClosing.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashSubmitted.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox3 = this.txtCashSubmitted;
		location = new System.Drawing.Point(418, 135);
		textBox3.Location = location;
		this.txtCashSubmitted.MaxLength = 50;
		this.txtCashSubmitted.Name = "txtCashSubmitted";
		this.txtCashSubmitted.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCashSubmitted;
		size = new System.Drawing.Size(117, 21);
		textBox4.Size = size;
		this.txtCashSubmitted.TabIndex = 26;
		this.txtCashSubmitted.Tag = "";
		this.txtCashSubmitted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(294, 162);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(49, 13);
		label2.Size = size;
		this.Label6.TabIndex = 25;
		this.Label6.Text = "Closing";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(293, 138);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(98, 13);
		label4.Size = size;
		this.Label5.TabIndex = 24;
		this.Label5.Text = "Cash Submitted";
		this.txtPhysicalCash.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox5 = this.txtPhysicalCash;
		location = new System.Drawing.Point(129, 161);
		textBox5.Location = location;
		this.txtPhysicalCash.MaxLength = 50;
		this.txtPhysicalCash.Name = "txtPhysicalCash";
		this.txtPhysicalCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtPhysicalCash;
		size = new System.Drawing.Size(133, 21);
		textBox6.Size = size;
		this.txtPhysicalCash.TabIndex = 23;
		this.txtPhysicalCash.Tag = "";
		this.txtPhysicalCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpeningBalance.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox7 = this.txtOpeningBalance;
		location = new System.Drawing.Point(129, 138);
		textBox7.Location = location;
		this.txtOpeningBalance.MaxLength = 50;
		this.txtOpeningBalance.Name = "txtOpeningBalance";
		this.txtOpeningBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtOpeningBalance;
		size = new System.Drawing.Size(133, 21);
		textBox8.Size = size;
		this.txtOpeningBalance.TabIndex = 22;
		this.txtOpeningBalance.Tag = "";
		this.txtOpeningBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(19, 162);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(86, 13);
		label6.Size = size;
		this.Label4.TabIndex = 21;
		this.Label4.Text = "Physical Cash";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(19, 138);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(103, 13);
		label8.Size = size;
		this.Label3.TabIndex = 20;
		this.Label3.Text = "Opening Balance";
		this.chkSystemCash.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSystemCash;
		location = new System.Drawing.Point(98, 108);
		checkBox.Location = location;
		this.chkSystemCash.Name = "chkSystemCash";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSystemCash;
		size = new System.Drawing.Size(137, 17);
		checkBox2.Size = size;
		this.chkSystemCash.TabIndex = 2;
		this.chkSystemCash.Text = "Show System Cash";
		this.chkSystemCash.UseVisualStyleBackColor = true;
		this.chkSystemCash.Visible = false;
		this.fraSysCash.Controls.Add(this.Label24);
		this.fraSysCash.Controls.Add(this.txtCashDifference);
		this.fraSysCash.Controls.Add(this.txtCash);
		this.fraSysCash.Controls.Add(this.txtSystemCash);
		this.fraSysCash.Controls.Add(this.Label22);
		this.fraSysCash.Controls.Add(this.Label23);
		System.Windows.Forms.GroupBox groupBox7 = this.fraSysCash;
		location = new System.Drawing.Point(10, 193);
		groupBox7.Location = location;
		this.fraSysCash.Name = "fraSysCash";
		System.Windows.Forms.GroupBox groupBox8 = this.fraSysCash;
		size = new System.Drawing.Size(550, 51);
		groupBox8.Size = size;
		this.fraSysCash.TabIndex = 18;
		this.fraSysCash.TabStop = false;
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label24;
		location = new System.Drawing.Point(391, 21);
		label9.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label10 = this.Label24;
		size = new System.Drawing.Size(60, 13);
		label10.Size = size;
		this.Label24.TabIndex = 59;
		this.Label24.Text = "Cash Diff";
		this.txtCashDifference.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox9 = this.txtCashDifference;
		location = new System.Drawing.Point(457, 21);
		textBox9.Location = location;
		this.txtCashDifference.MaxLength = 50;
		this.txtCashDifference.Name = "txtCashDifference";
		this.txtCashDifference.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtCashDifference;
		size = new System.Drawing.Size(87, 21);
		textBox10.Size = size;
		this.txtCashDifference.TabIndex = 2;
		this.txtCashDifference.Tag = "";
		this.txtCashDifference.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCash.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox11 = this.txtCash;
		location = new System.Drawing.Point(95, 21);
		textBox11.Location = location;
		this.txtCash.MaxLength = 50;
		this.txtCash.Name = "txtCash";
		this.txtCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtCash;
		size = new System.Drawing.Size(99, 21);
		textBox12.Size = size;
		this.txtCash.TabIndex = 1;
		this.txtCash.Tag = "";
		this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtSystemCash.BackColor = System.Drawing.SystemColors.Window;
		System.Windows.Forms.TextBox textBox13 = this.txtSystemCash;
		location = new System.Drawing.Point(287, 21);
		textBox13.Location = location;
		this.txtSystemCash.MaxLength = 50;
		this.txtSystemCash.Name = "txtSystemCash";
		this.txtSystemCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtSystemCash;
		size = new System.Drawing.Size(99, 21);
		textBox14.Size = size;
		this.txtSystemCash.TabIndex = 0;
		this.txtSystemCash.Tag = "";
		this.txtSystemCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label22;
		location = new System.Drawing.Point(4, 21);
		label11.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label12 = this.Label22;
		size = new System.Drawing.Size(86, 13);
		label12.Size = size;
		this.Label22.TabIndex = 19;
		this.Label22.Text = "Physical Cash";
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label23;
		location = new System.Drawing.Point(199, 21);
		label13.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label14 = this.Label23;
		size = new System.Drawing.Size(83, 13);
		label14.Size = size;
		this.Label23.TabIndex = 18;
		this.Label23.Text = "System Cash";
		System.Windows.Forms.TextBox textBox15 = this.txtMessage;
		location = new System.Drawing.Point(98, 53);
		textBox15.Location = location;
		this.txtMessage.MaxLength = 50;
		this.txtMessage.Multiline = true;
		this.txtMessage.Name = "txtMessage";
		System.Windows.Forms.TextBox textBox16 = this.txtMessage;
		size = new System.Drawing.Size(437, 46);
		textBox16.Size = size;
		this.txtMessage.TabIndex = 1;
		this.txtMessage.Tag = "";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(16, 53);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label16.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Message";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(16, 29);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(66, 13);
		label18.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "SDR Date";
		this.dtSDRDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss";
		this.dtSDRDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtSDRDate;
		location = new System.Drawing.Point(98, 29);
		dateTimePicker.Location = location;
		this.dtSDRDate.Name = "dtSDRDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtSDRDate;
		size = new System.Drawing.Size(437, 21);
		dateTimePicker2.Size = size;
		this.dtSDRDate.TabIndex = 0;
		this.grpBoxSearchCriteria.Controls.Add(this.UilstShop);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxDateRange);
		this.grpBoxSearchCriteria.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 12);
		groupBox9.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(409, 257);
		groupBox10.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.grpBoxSearchCriteria.Text = "Search Criteria";
		this.UilstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UilstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UilstShop.BackColor = System.Drawing.Color.Transparent;
		this.UilstShop.disableWhenChecked = false;
		this.UilstShop.HeadingLabelName = null;
		this.UilstShop.HeadingText = "Shop Info";
		Candela.uiListControl uilstShop = this.UilstShop;
		location = new System.Drawing.Point(26, 79);
		uilstShop.Location = location;
		this.UilstShop.Name = "UilstShop";
		this.UilstShop.ShopOwnerID = null;
		this.UilstShop.ShowAddNewButton = false;
		this.UilstShop.ShowInverse = false;
		this.UilstShop.ShowMagnifierButton = false;
		this.UilstShop.ShowNoCheck = false;
		this.UilstShop.ShowResetAllButton = false;
		this.UilstShop.ShowSelectall = false;
		Candela.uiListControl uilstShop2 = this.UilstShop;
		size = new System.Drawing.Size(395, 160);
		uilstShop2.Size = size;
		this.UilstShop.TabIndex = 0;
		this.UilstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpBoxDateRange.Controls.Add(this.dtToDate);
		this.grpBoxDateRange.Controls.Add(this.lblSeparator);
		this.grpBoxDateRange.Controls.Add(this.dtFromDate);
		System.Windows.Forms.GroupBox groupBox11 = this.grpBoxDateRange;
		location = new System.Drawing.Point(11, 21);
		groupBox11.Location = location;
		this.grpBoxDateRange.Name = "grpBoxDateRange";
		System.Windows.Forms.GroupBox groupBox12 = this.grpBoxDateRange;
		size = new System.Drawing.Size(391, 53);
		groupBox12.Size = size;
		this.grpBoxDateRange.TabIndex = 7;
		this.grpBoxDateRange.TabStop = false;
		this.grpBoxDateRange.Text = "Date Range";
		this.dtToDate.CustomFormat = "dd-MMM-yyyy";
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtToDate;
		location = new System.Drawing.Point(213, 20);
		dateTimePicker3.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtToDate;
		size = new System.Drawing.Size(167, 21);
		dateTimePicker4.Size = size;
		this.dtToDate.TabIndex = 1;
		this.lblSeparator.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblSeparator;
		location = new System.Drawing.Point(188, 24);
		label19.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label20 = this.lblSeparator;
		size = new System.Drawing.Size(22, 13);
		label20.Size = size;
		this.lblSeparator.TabIndex = 2;
		this.lblSeparator.Text = "---";
		this.dtFromDate.CustomFormat = "dd-MMM-yyyy";
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtFromDate;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker5.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtFromDate;
		size = new System.Drawing.Size(167, 21);
		dateTimePicker6.Size = size;
		this.dtFromDate.TabIndex = 0;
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
		this.Panel1.TabIndex = 16;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDaySummaryReport);
		this.KeyPreview = true;
		this.Name = "frmShopDailyPOSClosing";
		this.Text = "Daily Cash Flow";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabDaySummaryReport.ResumeLayout(false);
		this.TabPgDaySummaryReport.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.fraSysCash.ResumeLayout(false);
		this.fraSysCash.PerformLayout();
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxDateRange.ResumeLayout(false);
		this.grpBoxDateRange.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].Caption = "SDR ID";
		grdAllRecords.RootTable.Columns[1].Caption = "Shop ID";
		grdAllRecords.RootTable.Columns[2].Caption = "Shift Name";
		grdAllRecords.RootTable.Columns[3].Caption = "Shop Code";
		grdAllRecords.RootTable.Columns[4].Caption = "SDR Date";
		grdAllRecords.RootTable.Columns[5].Caption = "Comments";
		grdAllRecords.RootTable.Columns[6].Caption = "Transaction Time";
		grdAllRecords.RootTable.Columns[7].Caption = "Opening Cash";
		grdAllRecords.RootTable.Columns[8].Caption = "Physical Cash";
		grdAllRecords.RootTable.Columns[9].Caption = "Submitted Cash";
		grdAllRecords.RootTable.Columns[10].Caption = "Closing Balance";
		grdAllRecords.RootTable.Columns[11].Caption = "System Cash";
		grdAllRecords.RootTable.Columns[12].Caption = "Cash Difference";
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[1].FormatString = "";
		grdAllRecords.RootTable.Columns[2].FormatString = "";
		grdAllRecords.RootTable.Columns[3].FormatString = "";
		grdAllRecords.RootTable.Columns[4].FormatString = "";
		grdAllRecords.RootTable.Columns[5].FormatString = "";
		grdAllRecords.RootTable.Columns[6].FormatString = "";
		grdAllRecords.RootTable.Columns[7].FormatString = "";
		grdAllRecords.RootTable.Columns[8].FormatString = "";
		grdAllRecords.RootTable.Columns[9].FormatString = "";
		grdAllRecords.RootTable.Columns[10].FormatString = "";
		grdAllRecords.RootTable.Columns[11].FormatString = "";
		grdAllRecords.RootTable.Columns[12].FormatString = "";
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[1].Visible = false;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
		grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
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
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					grdAllRecords.Enabled = true;
					return;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.ShopInfo.shopGroup.ShopGroupID == 1 && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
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
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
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
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		try
		{
			mobjModel = new ModelPOSClosing();
			mobjModel.SDRID = funGetPosRefNo(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value));
			int num = checked((int)Convert.ToInt64(grdAllRecords.GetRow().Cells[1].Text));
			mobjModel.Shop.ShopID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text);
			mobjModel.SDRDate = dtSDRDate.Value;
			mobjModel.ActivityLog.LogGroup = "Shop Activities";
			mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			mobjModel.ActivityLog.ScreenTitle = Text;
			shopDailyPOSClosing.DeleteData(mobjModel);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			shopDailyPOSClosing = null;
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
		string text = "";
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				UilstShop.ListItem.DataSource = null;
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlGlobalFunctions.GetMessageString("gstrComboZeroIndexString"), TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				UilstShop.ListItem.DataSource = dataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				UilstShop.ListItem.DataSource = null;
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlGlobalFunctions.GetMessageString("gstrComboZeroIndexString"), TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				UilstShop.ListItem.DataSource = dataTable;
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
			text = null;
			DataTable dataTable = null;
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
		bool result = true;
		if ((!Information.IsDate(dtSDRDate.Value.Date) && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSDRDateValidation"));
			dtSDRDate.Focus();
			result = false;
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UilstShop.SelectedIDs, "", TextCompare: false) == 0 && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
			UilstShop.Focus();
			result = false;
		}
		else if ((funIsAlreadyExists() && Mode == global::Utility.Utility.EnumDataMode.New) ? true : false)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSDRExisitsValidatin"));
			dtSDRDate.Focus();
			result = false;
		}
		else
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
			{
				DateTime lastClosing = GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs));
				string strSql = " SELECT '' As BeginingDateTime, MAX(Dated) AS LastShopClosing, Pos_name POSName, SUM(PHYSICAL_CASH) AS PhysicalCash, SUM(Cash_Difference) AS CashDifference FROM tblPosOpeningBalance  WHERE (Dated > '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND DATED <='" + dtSDRDate.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + UilstShop.SelectedIDs + " GROUP BY Pos_name ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopnotClose"));
					result = false;
				}
				break;
			}
			case global::Utility.Utility.EnumDataMode.Edit:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss AMPM"), Strings.Format(GetShopLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)), "yyyy-MM-dd hh:mm:ss AMPM"), TextCompare: false) < 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMgDelShopClosingNotAllowed"));
					result = false;
				}
				break;
			}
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
		dtFromDate.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, CBOCollectionDAL.GetServerDateTime());
		dtToDate.Value = CBOCollectionDAL.GetServerDateTime();
		dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
		txtMessage.Text = "";
		txtSystemCash.Text = "";
		txtCash.Text = "";
		txtCashDifference.Text = "";
		dtSDRDate_Validated(dtSDRDate, new EventArgs());
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		try
		{
			mobjModel = new ModelPOSClosing();
			mobjModel.Shop.ShopID = Conversions.ToInteger(UilstShop.SelectedIDs);
			mobjModel.SDRDate = dtSDRDate.Value;
			mobjModel.Message = txtMessage.Text.Trim();
			mobjModel.UpdatedOn = dtSDRDate.Value;
			mobjModel.TransactionDate = dtSDRDate.Value;
			mobjModel.ShiftName = GetShiftCode();
			mobjModel.PhysicalCash10 = Conversions.ToDouble(txtOpeningBalance.Text);
			mobjModel.PhysicalCashOther = Conversions.ToDouble(txtPhysicalCash.Text);
			mobjModel.PhysicalCash100 = Conversions.ToDouble(txtCashSubmitted.Text);
			mobjModel.ClosingBalance = Conversions.ToDouble(txtClosing.Text);
			mobjModel.PhysicalCash1000 = Conversions.ToDouble(txtSystemCash.Text);
			mobjModel.CashDifference = Conversions.ToDouble(txtCashDifference.Text);
			mobjModel.PhysicalCash5 = dblCurrentCreditCardClosing;
			mobjModel.PhysicalCash50 = GetFranchiseClosing(dtSDRDate.Value, Conversions.ToInteger(UilstShop.SelectedIDs));
			mobjModel.ActivityLog.LogGroup = "Shop Activities";
			mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			mobjModel.ActivityLog.ScreenTitle = Text;
			shopDailyPOSClosing.InsertData(mobjModel);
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
			shopDailyPOSClosing = null;
		}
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ShowResult()
	{
		try
		{
			string text = "";
			DALReports dALReports = new DALReports();
			try
			{
				text = " SELECT tblShopDailyReport.SDR_ID, tblShopDailyReport.Shop_ID, tblShopDailyReport.shift_name, tblDefShops.shop_code, tblShopDailyReport.SDR_Date,  tblShopDailyReport.Franchise_Msg, tblShopDailyReport.Updated_On as Transaction_Time, tblDefShopOpenBalance.cash_difference, tblDefShopOpenBalance.closing_balance, isnull(tblDefShopOpenBalance.opening_balance,0)  FROM tblShopDailyReport INNER JOIN tblDefShopOpenBalance ON tblShopDailyReport.Shop_ID = tblDefShopOpenBalance.shop_id AND  tblShopDailyReport.SDR_ID = tblDefShopOpenBalance.sdr_ref_id INNER JOIN tblDefShops ON tblShopDailyReport.Shop_ID = tblDefShops.shop_id  WHERE (tblShopDailyReport.Shop_ID = " + UilstShop.SelectedIDs + ") AND convert(datetime, convert(varchar,left(tblShopDailyReport.SDR_Date,11),102),102) BETWEEN '" + Strings.Format(dtFromDate.Value, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtToDate.Value, "yyyy-MM-dd") + "'";
				text = " SELECT  tblShopDailyReport.SDR_ID, tblShopDailyReport.Shop_ID, tblShopDailyReport.shift_name,  tblDefShops.shop_code, tblShopDailyReport.SDR_Date,  tblShopDailyReport.Franchise_Msg, tblShopDailyReport.Updated_On as Transaction_Time, tblDefShopOpenBalance.opening_balance,  tblDefShopOpenBalance.Physical_Cash, tblDefShopOpenBalance.Cash_Submitted, tblDefShopOpenBalance.closing_balance,  tblDefShopOpenBalance.System_Cash, tblDefShopOpenBalance.cash_difference  FROM tblShopDailyReport INNER JOIN  tblDefShopOpenBalance ON tblShopDailyReport.Shop_ID = tblDefShopOpenBalance.shop_id AND  tblShopDailyReport.SDR_ID = tblDefShopOpenBalance.sdr_ref_id INNER JOIN  tblDefShops ON tblShopDailyReport.Shop_ID = tblDefShops.shop_id  WHERE (tblShopDailyReport.Shop_ID = " + UilstShop.SelectedIDs + ") AND convert(datetime, convert(varchar,left(tblShopDailyReport.SDR_Date,11),102),102) BETWEEN '" + Strings.Format(dtFromDate.Value, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtToDate.Value, "yyyy-MM-dd") + "' Order by tblShopDailyReport.SDR_ID desc";
				DataTable dataTable = dALReports.GetDataTable(text);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		UilstShop_SelectedIndexChaned(null, null);
		if (grdAllRecords.RowCount <= 0)
		{
			btnDelete.Enabled = false;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		if ((grdAllRecords.RowCount > 0 && grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(checked(grdAllRecords.RowCount - 1))) ? true : false)
		{
			fillObjects();
		}
	}

	public void fillObjects()
	{
		txtMessage.Text = "";
		txtSystemCash.Text = "";
		txtCash.Text = "";
		txtCashDifference.Text = "";
		if ((grdAllRecords.RecordCount == 0) & !btnNew.Enabled)
		{
			ReSetControls();
		}
		else if (grdAllRecords.RowCount > 0)
		{
			dtSDRDate.Value = Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value);
			txtMessage.Text = grdAllRecords.GetRow().Cells[5].Text;
			txtOpeningBalance.Text = "";
			txtPhysicalCash.Text = "";
			txtCashSubmitted.Text = "";
			txtClosing.Text = "";
			txtCashDifference.Text = "";
			txtCash.Text = "";
			txtSystemCash.Text = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[7].Value)))
			{
				txtOpeningBalance.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[7].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value)))
			{
				txtPhysicalCash.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[9].Value)))
			{
				txtCashSubmitted.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[10].Value)))
			{
				txtClosing.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[10].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value)))
			{
				txtCashDifference.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value)))
			{
				txtCash.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[11].Value)))
			{
				txtSystemCash.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[11].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "0", "0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (grdAllRecords.RowCount <= 0)
				{
					return;
				}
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
					if ((grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(grdAllRecords.RowCount - 2)) ? true : false)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = (int)Math.Round(Conversion.Val(grdAllRecords.RowCount - 1));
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

	private void UilstShop_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1 || btnNew.Enabled)
		{
			ShowResult();
			fillObjects();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0 && IsValidate(global::Utility.Utility.EnumDataMode.New)) ? true : false)
		{
			DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrmsgsave"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				Save();
				dtFromDate.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, CBOCollectionDAL.GetServerDateTime());
				dtToDate.Value = CBOCollectionDAL.GetServerDateTime();
				dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
				ShowResult();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				ReSetControls();
			}
		}
		else
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 || !IsValidate(global::Utility.Utility.EnumDataMode.Edit) || 1 == 0)
			{
				return;
			}
			DialogResult dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
			if (dialogResult2 == DialogResult.Yes)
			{
				Delete();
				ShowResult();
				if ((grdAllRecords.RowCount > 0 && grdAllRecords.Row >= 0 && (double)grdAllRecords.Row <= Conversion.Val(checked(grdAllRecords.RowCount - 1))) ? true : false)
				{
					fillObjects();
				}
				else
				{
					ReSetControls();
				}
			}
		}
	}

	public string GetShiftCode()
	{
		string text = "";
		DALReports dALReports = new DALReports();
		string result = default(string);
		try
		{
			text = " SELECT MAX (shift_name) + 1  FROM tblShopDailyReport  WHERE  (Shop_id = '" + UilstShop.SelectedIDs + "') ";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				result = Strings.Format(1, "00000");
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: false))
			{
				result = Strings.Format(1, "00000");
				return result;
			}
			result = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[0]), "00000");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			text = null;
			dALReports = null;
		}
		return result;
	}

	private bool funIsAlreadyExists()
	{
		string strSql = " SELECT Shop_ID, SDR_Date FROM tblShopDailyReport  WHERE  (Shop_ID = " + UilstShop.SelectedIDs + ") AND (SDR_Date >= '" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "')";
		DALReports dALReports = new DALReports();
		DataTable dataTable = dALReports.GetDataTable(strSql);
		if (dataTable.Rows.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void frmShopDailyPOSClosing_Activated(object sender, EventArgs e)
	{
	}

	private void frmShopDailyPOSClosing_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmShopDailyPOSClosing_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control && e.KeyCode == Keys.S) ? true : false)
			{
				if (btnSave.Enabled)
				{
					btnSave_Click(btnSave, null);
				}
			}
			else if ((e.Control && e.KeyCode == Keys.D) ? true : false)
			{
				if (btnDelete.Enabled)
				{
					btnSave_Click(btnDelete, null);
				}
			}
			else if ((e.Control && e.KeyCode == Keys.N) ? true : false)
			{
				btnNew_Click(null, null);
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.Control && e.KeyCode == Keys.P) ? true : false)
			{
				if (grdAllRecords.RowCount <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataExists"));
				}
				else
				{
					ReportCalling();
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopDailyPOSClosing_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtFromDate.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, CBOCollectionDAL.GetServerDateTime());
			dtToDate.Value = CBOCollectionDAL.GetServerDateTime();
			FillCombos();
			dtSDRDate.Value = CBOCollectionDAL.GetServerDateTime();
			UilstShop.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			btnNew_Click(btnNew, new EventArgs());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ShowSystemCalculation()
	{
		try
		{
			proSetPosCashNew(dtSDRDate.Value);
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

	public double funGetCustomerBalance()
	{
		DALReports dALReports = new DALReports();
		double result = default(double);
		try
		{
			string strSql = " SELECT SUM(amount) AS total_receipts  From tblMemberReceipts  WHERE (transaction_type = 'CustReceipt') AND (transaction_time  > '" + Conversions.ToString(GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs))) + "') and transaction_time <='" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "' ";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			double num = ((dataRow == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0]))) ? Conversions.ToDouble(dataRow[0]) : 0.0));
			strSql = " SELECT SUM(amount) AS total_payments  From tblMemberReceipts  WHERE (transaction_type = 'CustPayment')  AND (transaction_time  > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)), "yyyy-MM-dd hh:mm:ss tt") + "') and transaction_time <=' " + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "' ";
			DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
			double num2 = ((dataRow2 == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[0]))) ? Conversions.ToDouble(dataRow2[0]) : 0.0));
			double num3 = num - num2;
			result = num3;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			dALReports = null;
			DataRow dataRow = null;
			DataRow dataRow2 = null;
		}
		return result;
	}

	public double GetTotalTransValue()
	{
		DALReports dALReports = new DALReports();
		double result = default(double);
		try
		{
			string strSql = " SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id ='" + UilstShop.SelectedIDs + "'  And b.transaction_time >'" + Strings.Format(GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)), "yyyy-MM-dd hh:mm:ss tt") + "' and b.transaction_date <='" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "' AND (isCreditSales IS NULL)  group by shop_id ";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = 0.0;
					return result;
				}
				result = Conversions.ToDouble(dataRow[0]);
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public DateTime GetLastClosing(int ShopID, string SourceDate = "")
	{
		DALReports dALReports = new DALReports();
		DateTime result = default(DateTime);
		try
		{
			string strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceDate, "", TextCompare: false) == 0) ? (" Select max(Dated) as Closing_Date from tblDefShopOpenBalance Where shop_id = '" + Conversions.ToString(ShopID) + "' AND closing_balance is not null GROUP BY shop_id ") : (" Select max(Dated) as closing_date from tblDefShopOpenBalance  Where Dated <'" + Strings.Format(Conversions.ToDate(SourceDate), "yyyy-MM-dd hh:mm:ss tt") + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "'"));
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
					return result;
				}
				result = Conversions.ToDate(dataRow[0]);
				return result;
			}
			result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public double GetTotalCreditTransValue()
	{
		DALReports dALReports = new DALReports();
		double result = default(double);
		try
		{
			string strSql = " SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id ='" + UilstShop.SelectedIDs + "'  and b.account_id  in(select account_id from tblDefAccountHeads where field_name in('Credit Card') )  And b.transaction_date >'" + Strings.Format(GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)), "yyyy-MM-dd hh:mm:ss tt") + "' and b.transaction_date <='" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "'  group by shop_id ";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToDouble(dataRow[0]);
					return result;
				}
				result = 0.0;
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public double funGetLastClosingBalance(int ShopID, DateTime CurrentClosing)
	{
		DALReports dALReports = new DALReports();
		double result = default(double);
		try
		{
			string strSql = " Select TOP 1 closing_balance, cash_difference, dated AS ClosingDate  From tblDefShopOpenBalance Where shop_id = " + Conversions.ToString(ShopID) + " AND (Dated < '" + CurrentClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "')   Order by dated desc ";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(dataRow["ClosingDate"], dtSDRDate.Value, TextCompare: false))
				{
					result = 0.0;
					return result;
				}
				double num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Closing_Balance"]))) ? Conversions.ToDouble(dataRow["Closing_Balance"]) : 0.0);
				double num2 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Cash_difference"]))) ? Conversions.ToDouble(dataRow["Cash_difference"]) : 0.0);
				double num3 = num + num2;
				result = Conversions.ToDouble(dataRow[0]);
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			string strSql = null;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
		}
		return result;
	}

	private void chkSystemCash_CheckedChanged(object sender, EventArgs e)
	{
	}

	private double proSetPosCashReport()
	{
		DALReports dALReports = new DALReports();
		string text = "";
		double result = default(double);
		try
		{
			text = " SELECT SUM(tblPosOpeningBalance.closing_balance) AS PosCash  From tblPosOpeningBalance Where   (Pos_open_balance_id IN (  SELECT Max(tblPosOpeningBalance.Pos_open_balance_id)  From tblPosOpeningBalance INNER JOIN tblPosCashFlowReport ON tblPosOpeningBalance.Pos_Ref_no = tblPosCashFlowReport.SDR_ID  WHERE (tblPosOpeningBalance.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text + ") AND (tblPosOpeningBalance.Dated <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "') AND (tblPosOpeningBalance.Dated > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "')  GROUP BY tblPosCashFlowReport.POS_name)) ";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = 0.0;
					return result;
				}
				result = Conversions.ToDouble(dataRow[0]);
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			text = null;
		}
		return result;
	}

	private double proSetPosCash()
	{
		DALReports dALReports = new DALReports();
		string text = "";
		double result = default(double);
		try
		{
			text = " SELECT SUM(ISNULL(closing_balance, 0) + ISNULL(CurrentAmount, 0)) AS CPOS  FROM (SELECT     ISNULL(A.closing_balance, 0) AS closing_balance,  (SELECT SUM(ISNULL(Amount, 0))  From tblAccountTransactions  WHERE (tblAccountTransactions.shop_id = " + grdAllRecords.GetRow().Cells[1].Text + ") And A.Pos_name = tblAccountTransactions.Pos_Code AND tblAccountTransactions.transaction_time > A.Dated AND (tblAccountTransactions.comments <> 'Customer Sales'))  AS CurrentAmount, A.Dated As transaction_time  FROM tblPosOpeningBalance A RIGHT OUTER JOIN  tblAccountTransactions ON A.shop_id = tblAccountTransactions.shop_id  WHERE (A.shop_id = " + grdAllRecords.GetRow().Cells[1].Text + ") AND (A.comments <> 'Customer Sales') AND (A.Pos_open_balance_id IN  (SELECT MAX(tblPosOpeningBalance.Pos_open_balance_id)  FROM tblPosOpeningBalance INNER JOIN  tblPosCashFlowReport ON tblPosOpeningBalance.Pos_Ref_no = tblPosCashFlowReport.SDR_ID  WHERE (tblPosOpeningBalance.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text + ")GROUP BY tblPosOpeningBalance.Pos_name))  GROUP BY A.Pos_name, A.closing_balance, A.Dated) Final ";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = 0.0;
					return result;
				}
				result = Conversions.ToDouble(dataRow[0]);
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			text = null;
		}
		return result;
	}

	public double funGetMiscIncome(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string strSql = " Select sum(amount) From tblAccountTransactions Where Shop_ID = " + ShopID + "  AND pos_code = '" + POSCode + "' AND ( transaction_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND transaction_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )  AND account_id = (Select account_id From tbldefAccountHeads Where field_Name like 'Misc Income') ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public void CalculateOpeningHOPayable(DateTime dt, int ShopID)
	{
		dblGlobal_OpeningPayableTOHO = 0.0;
		string strSql = "Select frenchise_closing_payableTo_Ho From tblDefShopOpenBalance Where dated = '" + Conversions.ToString(GetLastClosing(ShopID, Conversions.ToString(dt))) + "' AND shop_ID = " + Conversions.ToString(ShopID);
		DALReports dALReports = new DALReports();
		try
		{
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					dblGlobal_OpeningPayableTOHO = 0.0;
				}
				else
				{
					dblGlobal_OpeningPayableTOHO = Conversions.ToDouble(dataRow[0]);
				}
			}
			else
			{
				dblGlobal_OpeningPayableTOHO = 0.0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			strSql = null;
		}
	}

	public void gettingPOS()
	{
		CalculateOpeningHOPayable(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), Conversions.ToInteger(UilstShop.SelectedIDs));
		dblGlobal_CashSalesReturn = 0.0;
		dblGlobal_CashSales = 0.0;
		dblGlobal_CashDifference = 0.0;
		dblGlobal_PhysicalCash = 0.0;
		dblGlobal_Expense = 0.0;
		dblGlobal_CashMemberShipFee = 0.0;
		dblGlobal_CreditCardSales = 0.0;
		dblGlobal_CreditSales = 0.0;
		dblGlobal_MemberShipFeeOnCreditCard = 0.0;
		dblGlobal_CreditCardCommission = 0.0;
		dblGlobal_VendorPayments = 0.0;
		dblGlobal_VendorBankPayments = 0.0;
		dblGlobal_FromHOAccount = 0.0;
		dblGlobal_FromBankAccount = 0.0;
		dblGlobal_FromOtherAccount = 0.0;
		dblGlobal_ToHOAccount = 0.0;
		dblGlobal_ToBankAccount = 0.0;
		dblGlobal_ToOtherAccount = 0.0;
		dblGlobal_ExpenseString = "";
		dblGlobal_CreditCardCommission = 0.0;
		dblGlobal_CreditCardOpeningBalance = 0.0;
		dblGlobal_CurrentCreditCardBalance = 0.0;
		dblGlobal_ChequeRecivedDeposited = 0.0;
		dblGlobal_CreditCardClosingBalance = 0.0;
		dblGlobal_CustomerSales = 0.0;
		dblGlobal_ProductDiscount_HO = 0.0;
		dblGlobal_CreditProductDiscount = 0.0;
		dblGlobal_CashMembershipDiscount = 0.0;
		dblGlobal_CreditMembershipDiscount = 0.0;
		dblGlobal_CashDiscountHO = 0.0;
		dblGlobal_CashDiscountFranchise = 0.0;
		dblGlobal_DisocuntFranchiseFinal = 0.0;
		dblGlobal_DiscountHOFinal = 0.0;
		dblGlobal_FranchiseExpenseReceivableFromHO = 0.0;
		dblGlobal_AmountReceivedFromHO = 0.0;
		dblGlobal_AmountPaidToHO = 0.0;
		dblGlobal_CashProductDiscount = 0.0;
		dblGlobal_CreditProductDiscount = 0.0;
		dblGlobal_Income = 0.0;
		dblGlobal_POSSubmittedCash = 0.0;
		string text = "";
		DateTime lastClosing = GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value));
		DateTime currentClosingDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value);
		string selectedIDs = UilstShop.SelectedIDs;
		text = " Select '' As BeginingDateTime, Dated AS LastShopClosing, Pos_name POSName, PHYSICAL_CASH AS PhysicalCash  From tblPosOpeningBalance Where Pos_open_balance_id In (SELECT Max(Pos_open_balance_id) FROM tblPosOpeningBalance  WHERE (Dated BETWEEN '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + currentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + selectedIDs + " GROUP BY Pos_name )";
		dblGlobal_POSSubmittedCash = funGETPOSSubmitted(selectedIDs, Conversions.ToDate(currentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt")), Conversions.ToDate(lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt")));
		object obj = " SELECT Sum(Cash_Difference) CashDifference FROM tblPosOpeningBalance  WHERE (Dated > '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND  Dated <= '" + currentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + selectedIDs + "  ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = dALReports.GetDataTable(Conversions.ToString(obj));
		DALReports dALReports2 = new DALReports();
		string left = "";
		DataTable dataTable2 = dALReports2.GetDataTable(text);
		dblGlobal_NetCashSales = 0.0;
		dblGlobal_FranchiseGrossMargin_HO = 0.0;
		dblGlobal_FranchiseGrossMargin_Franchise = 0.0;
		dblGlobal_GrossSalesShare_HO = 0.0;
		dblGlobal_FranchiseExpenseReceivableFromHO = 0.0;
		dblGlobal_AmountReceivedFromHO = 0.0;
		dblGlobal_AmountPaidToHO = 0.0;
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		int num = 0;
		checked
		{
			int num2 = dataTable2.Rows.Count - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) == 0)
				{
					left = Conversions.ToString(lastClosing);
				}
				dataTable2.Rows[num]["BeginingDateTime"] = lastClosing;
				dblGlobal_CashSales += proSetCashSales(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditCardSales += gettingCreditCardSales(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditSales += gettingMemberCreditSale(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashSalesReturn += proSetCashSalesReturn(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditSalesReturn += proSetCreditSalesReturn(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashProductDiscount += SetCashProductDisc(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditProductDiscount += SetCreditProductDisc(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashMembershipDiscount += SetCashMemberDisc(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditMembershipDiscount += SetCreditMemberDisc(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				setCashDiscountFranchise(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_AmountReceivedFromHO += setFindingCameAmtFromHO(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_FranchiseExpenseReceivableFromHO += setFindingExpenseSharedByHO(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_AmountPaidToHO += setFindingPaidToHO(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["CashDifference"])))
				{
					dblGlobal_CashDifference = 0.0;
				}
				else
				{
					dblGlobal_CashDifference = Conversions.ToDouble(dataTable.Rows[0]["CashDifference"]);
				}
				dblGlobal_PhysicalCash = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_PhysicalCash, dataTable2.Rows[num]["PhysicalCash"]));
				dblGlobal_Expense += getExpenses(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashMemberShipFee += getCashMemberFee(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_MemberShipFeeOnCreditCard += getMemberShipFeeOnCreditCard(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_VendorPayments += getVendorPayments(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_VendorBankPayments += getVendorBankPayments(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CustomerSales += getCustomerSales(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_Income += funGetMiscIncome(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				gettingOtherCashFlows(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, Conversions.ToDate(dataTable2.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_ExpenseString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(dblGlobal_ExpenseString + " ", " SELECT tblDefAccountHeads.field_name, Abs(SUM(tblAccountTransactions.amount)) AS TotAmount "), " FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id "), " WHERE tblAccountTransactions.transaction_time < '"), dataTable2.Rows[num]["LastShopClosing"]), "' And transaction_time > '"), dataTable2.Rows[num]["BeginingDateTime"]), "' "), " AND tblAccountTransactions.shop_id = "), selectedIDs), " AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims' "), " And (tblAccountTransactions.pos_code = '"), dataTable2.Rows[num]["POSName"]), "')"), " GROUP BY tblDefAccountHeads.field_name "), " UNION "));
				dblGlobal_POSCreditCardCommission = 0.0;
				dblGlobal_POSCreditCardOpeningBalance = 0.0;
				dblGlobal_POSCurrentCreditCardBalance = 0.0;
				dblGlobal_POSChequeRecivedDeposited = 0.0;
				gettingOpeningCreditCardBalances(Conversions.ToString(dataTable2.Rows[num]["POSName"]), selectedIDs, currentClosingDate, Conversions.ToDate(dataTable2.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditCardCommission += dblGlobal_POSCreditCardCommission;
				dblGlobal_CurrentCreditCardBalance += dblGlobal_POSCurrentCreditCardBalance;
				dblGlobal_ChequeRecivedDeposited += dblGlobal_POSChequeRecivedDeposited;
				left = Conversions.ToString(dataTable2.Rows[num]["LastShopClosing"]);
				num++;
			}
			dblGlobal_CashSubmitted = getSubmittedCash(Conversions.ToInteger(selectedIDs), currentClosingDate, lastClosing);
			dblGlobal_NetCashSales = dblGlobal_CashSales + dblGlobal_CreditSales + dblGlobal_CreditCardSales;
			dblGlobal_GrossSalesShare_HO = funGetDiscount(1L, selectedIDs, currentClosingDate);
			dblGlobal_FranchiseGrossMargin_HO = dblGlobal_NetCashSales * funGetDiscount(1L, selectedIDs, currentClosingDate);
			dblGlobal_FranchiseGrossMargin_Franchise = dblGlobal_NetCashSales - dblGlobal_FranchiseGrossMargin_HO;
			dblGlobal_ProductDiscount_HO = (dblGlobal_CashProductDiscount + dblGlobal_CreditProductDiscount) * funGetDiscount(3L, selectedIDs, currentClosingDate);
			dblGlobal_ProductDiscount_Franchise = dblGlobal_CashProductDiscount + dblGlobal_CreditProductDiscount - dblGlobal_ProductDiscount_HO;
			dblGlobal_MembershipDiscountHO = (dblGlobal_CashMembershipDiscount + dblGlobal_CreditMembershipDiscount) * funGetDiscount(2L, selectedIDs, currentClosingDate);
			dblGlobal_MembershipDiscountFranchise = dblGlobal_CashMembershipDiscount + dblGlobal_CreditMembershipDiscount - dblGlobal_MembershipDiscountHO;
			dblGlobal_DisocuntFranchiseFinal = dblGlobal_ProductDiscount_Franchise + dblGlobal_MembershipDiscountFranchise + dblGlobal_CashDiscountFranchise;
			dblGlobal_DiscountHOFinal += dblGlobal_ProductDiscount_HO + dblGlobal_MembershipDiscountHO + dblGlobal_CashDiscountHO;
			dblGlobal_FranchiseNetMargin = dblGlobal_FranchiseGrossMargin_Franchise - dblGlobal_DisocuntFranchiseFinal;
			dblGlobal_FranchiseNetMargin_HO = dblGlobal_FranchiseGrossMargin_HO - dblGlobal_DiscountHOFinal;
		}
	}

	public double GetFranchiseClosing(DateTime dt, int shopID)
	{
		CalculateOpeningHOPayable(dt, shopID);
		gettingFranchiseInformation(dt, shopID);
		return dblGlobal_OpeningPayableTOHO + dblGlobal_FranchiseNetMargin_HO + dblGlobal_CashMemberShipFee + dblGlobal_MemberShipFeeOnCreditCard + dblGlobal_AmountReceivedFromHO - dblGlobal_AmountPaidToHO * -1.0;
	}

	public double gettingFranchiseInformation(DateTime dt, int shopID)
	{
		dblGlobal_CashDiscountHO = 0.0;
		dblGlobal_CashDiscountFranchise = 0.0;
		dblGlobal_AmountReceivedFromHO = 0.0;
		dblGlobal_FranchiseExpenseReceivableFromHO = 0.0;
		dblGlobal_AmountPaidToHO = 0.0;
		dblGlobal_CashSales = 0.0;
		dblGlobal_CreditCardSales = 0.0;
		dblGlobal_CreditSales = 0.0;
		dblGlobal_CashSalesReturn = 0.0;
		dblGlobal_CreditSalesReturn = 0.0;
		dblGlobal_FranchiseGrossMargin_HO = 0.0;
		dblGlobal_FranchiseGrossMargin_Franchise = 0.0;
		dblGlobal_NetCashSales = 0.0;
		dblGlobal_ProductDiscount_HO = 0.0;
		dblGlobal_ProductDiscount_Franchise = 0.0;
		dblGlobal_CashDiscountHO = 0.0;
		dblGlobal_CashDiscountFranchise = 0.0;
		dblGlobal_DisocuntFranchiseFinal = 0.0;
		dblGlobal_DiscountHOFinal = 0.0;
		dblGlobal_FranchiseNetMargin = 0.0;
		dblGlobal_FranchiseNetMargin_HO = 0.0;
		dblGlobal_CashMemberShipFee = 0.0;
		dblGlobal_MemberShipFeeOnCreditCard = 0.0;
		dblGlobal_CashProductDiscount = 0.0;
		dblGlobal_CreditProductDiscount = 0.0;
		dblGlobal_CashMembershipDiscount = 0.0;
		dblGlobal_CreditMembershipDiscount = 0.0;
		string text = "";
		DateTime lastClosing = GetLastClosing(shopID, Conversions.ToString(dt));
		DateTime currentClosingDate = dt;
		string text2 = Conversions.ToString(shopID);
		text = " Select '' As BeginingDateTime, Dated AS LastShopClosing, Pos_name POSName, PHYSICAL_CASH AS PhysicalCash  From tblPosOpeningBalance Where Pos_open_balance_id In (SELECT Max(Pos_open_balance_id) FROM tblPosOpeningBalance  WHERE (Dated BETWEEN '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + currentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + text2 + " GROUP BY Pos_name )";
		DALReports dALReports = new DALReports();
		string left = "";
		DataTable dataTable = dALReports.GetDataTable(text);
		int num = 0;
		checked
		{
			int num2 = dataTable.Rows.Count - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) == 0)
				{
					left = Conversions.ToString(lastClosing);
				}
				dataTable.Rows[num]["BeginingDateTime"] = lastClosing;
				dblGlobal_CashProductDiscount += SetCashProductDisc(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditProductDiscount += SetCreditProductDisc(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashMembershipDiscount += SetCashMemberDisc(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditMembershipDiscount += SetCreditMemberDisc(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				setCashDiscountFranchise(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_AmountReceivedFromHO += setFindingCameAmtFromHO(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_FranchiseExpenseReceivableFromHO += setFindingExpenseSharedByHO(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_AmountPaidToHO += setFindingPaidToHO(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashSales += proSetCashSales(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditCardSales += gettingCreditCardSales(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditSales += gettingMemberCreditSale(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashSalesReturn += proSetCashSalesReturn(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CreditSalesReturn += proSetCreditSalesReturn(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_CashMemberShipFee += getCashMemberFee(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				dblGlobal_MemberShipFeeOnCreditCard += getMemberShipFeeOnCreditCard(Conversions.ToString(dataTable.Rows[num]["POSName"]), text2, Conversions.ToDate(dataTable.Rows[num]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num]["BeginingDateTime"]));
				num++;
			}
			dblGlobal_NetCashSales = dblGlobal_CashSales + dblGlobal_CreditSales + dblGlobal_CreditCardSales;
			dblGlobal_FranchiseGrossMargin_HO = dblGlobal_NetCashSales * funGetDiscount(1L, text2, currentClosingDate);
			dblGlobal_FranchiseGrossMargin_Franchise = dblGlobal_NetCashSales - dblGlobal_FranchiseGrossMargin_HO;
			dblGlobal_ProductDiscount_HO = (dblGlobal_CashProductDiscount + dblGlobal_CreditProductDiscount) * funGetDiscount(3L, text2, currentClosingDate);
			dblGlobal_ProductDiscount_Franchise = dblGlobal_CashProductDiscount + dblGlobal_CreditProductDiscount - dblGlobal_ProductDiscount_HO;
			dblGlobal_MembershipDiscountHO = (dblGlobal_CashMembershipDiscount + dblGlobal_CreditMembershipDiscount) * funGetDiscount(2L, text2, currentClosingDate);
			dblGlobal_MembershipDiscountFranchise = dblGlobal_CashMembershipDiscount + dblGlobal_CreditMembershipDiscount - dblGlobal_MembershipDiscountHO;
			dblGlobal_DisocuntFranchiseFinal = dblGlobal_ProductDiscount_Franchise + dblGlobal_MembershipDiscountFranchise + dblGlobal_CashDiscountFranchise;
			dblGlobal_DiscountHOFinal += dblGlobal_ProductDiscount_HO + dblGlobal_MembershipDiscountHO + dblGlobal_CashDiscountHO;
			dblGlobal_FranchiseNetMargin = dblGlobal_FranchiseGrossMargin_Franchise - dblGlobal_DisocuntFranchiseFinal;
			dblGlobal_FranchiseNetMargin_HO = dblGlobal_FranchiseGrossMargin_HO - dblGlobal_DiscountHOFinal;
			double result = default(double);
			return result;
		}
	}

	private double proSetNetCashDiff(int ShopID, DateTime SDRDate)
	{
		DALReports dALReports = new DALReports();
		string text = "";
		double result = default(double);
		try
		{
			text = " SELECT Sum(Cash_Difference) as Cash_Difference  FROM tblPosOpeningBalance  WHERE (Shop_ID = " + Conversions.ToString(ShopID) + ") AND (Dated <= '" + Strings.Format(SDRDate, "yyyy-MM-dd hh:mm:ss tt") + "') AND (Dated > '" + Strings.Format(GetLastClosing(ShopID, Conversions.ToString(SDRDate)), "yyyy-MM-dd hh:mm:ss tt") + "') ";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = 0.0;
					return result;
				}
				result = Conversions.ToDouble(dataRow[0]);
				return result;
			}
			result = 0.0;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			text = null;
		}
		return result;
	}

	public string funGetPosRefNo(DateTime SDRDate)
	{
		DALReports dALReports = new DALReports();
		string result = default(string);
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT SDR_ID FROM tblShopDailyReport  WHERE (Shop_id = '", grdAllRecords.GetRow().Cells[1].Value), "') "), " AND sdr_date = '"), Strings.Format(SDRDate, "yyyy-MM-dd hh:mm:ss tt")), "'"));
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToString(0);
					return result;
				}
				result = Conversions.ToString(dataRow[0]);
				return result;
			}
			result = Conversions.ToString(0);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			dALReports = null;
			DataRow dataRow = null;
			string strSql = null;
		}
		return result;
	}

	private double proSetNetCashSales()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(tblSalesLineItems.mem_discount_amount * tblSalesLineItems.qty)  + SUM(tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty)) AS CashSales  FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE  (tblSales.credit_card_id IS NULL) And (isCreditSale is NULL)  AND tblSales.sale_date <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "'  and tblSales.sale_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		double num = ((dataRow == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0]))) ? Conversions.ToDouble(dataRow[0]) : 0.0));
		strSql = " SELECT SUM(tblSales.Mark_Discount) + SUM(adjustment_amount) AS CashDisc FROM tblSales WHERE tblSales.credit_card_id IS NULL And (isCreditSale is NULL) AND tblSales.sale_date <= '" + Strings.Format(dtSDRDate.Value, "yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		dataRow = dALReports.ReturnDataRow(strSql);
		double num2 = ((dataRow == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0]))) ? Conversions.ToDouble(dataRow[0]) : 0.0));
		return num + num2;
	}

	private double proSetCashMemFee()
	{
		DALReports dALReports = new DALReports();
		string strSql = "SELECT SUM(tblAccountTransactions.amount) AS CashMemFee  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE tblDefAccountHeads.field_name = 'Membership Cash'  AND tblAccountTransactions.transaction_time <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private double proSetNetCreditSales()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM(IsNuLL(tblSales. NT_amount,0)) AS CreditSales  FROM tblSales  WHERE tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private double proSetCustomerSales()
	{
		DALReports dALReports = new DALReports();
		string text = "SELECT SUM(CASE WHEN Sale_ID IS NULL THEN amount END) AS  CustomerSales FROM  tblAccountTransactions WHERE credit_for = 'Customer Sales' and transaction_time  <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "'  And transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "' and account_id  Not in (select account_id from tblDefAccountHeads where field_name in('Credit Card','Bank Cheque') )  AND Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		text = " SELECT  Sum(amount) FROM tblAccountTransactions WHERE (credit_for = 'Customer Sales') AND  (transaction_time <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "') AND (transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "') AND  (shop_id = " + grdAllRecords.GetRow().Cells[1].Text + ") AND (amount > 0) AND (Sale_ID IS NULL) ";
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private double proSetVendor()
	{
		DALReports dALReports = new DALReports();
		string strSql = "SELECT SUM(amount) AS  Vendor FROM  tblAccountTransactions WHERE account_id = 8  and transaction_time  <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Bank Cheque') )  AND (Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text + "  )";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private double gettingCreditCardCommission(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM(cc_commission) AS Cc_Commission  FROM tblAccountTransactions  WHERE shop_id = " + ShopID + " AND account_id IN ( SELECT Account_ID FROM tblDefAccountHeads WHERE Field_Name = 'Credit Card' ) AND transaction_time <= '" + Strings.Format(CurrentClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "' and transaction_time > '" + Strings.Format(LastClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "' AND tblAccountTransactions.pos_code = '" + POSCode + "'";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private void gettingOpeningBalanceForCreditCard(int ShopID, DateTime ShopClosingDate)
	{
		string strSql = " SELECT MAX(Dated) AS LastClosing, Pos_name POSName, SUM(PHYSICAL_CASH) AS PhysicalCash, SUM(Cash_Difference) AS CashDifference FROM tblPosOpeningBalance  WHERE (Dated BETWEEN '" + global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM ' AND '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + Conversions.ToString(ShopID) + " GROUP BY Pos_name ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = dALReports.GetDataTable(strSql);
		DateTime dateTime = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM ");
		double num = 0.0;
		int num2 = 0;
		checked
		{
			int num3 = dataTable.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num4 = num2;
				int num5 = num3;
				if (num4 <= num5)
				{
					DateTime dateTime2 = Conversions.ToDate(dataTable.Rows[num2]["LastShopClosing"]);
					strSql = " SELECT SUM(cc_commission) AS CreditCardCommission  FROM tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(ShopID) + " AND account_id IN ( SELECT Account_ID FROM tblDefAccountHeads WHERE Field_Name = 'Credit Card' ) AND tblAccountTransactions.transaction_time <= '" + Conversions.ToString(dateTime2) + "' And transaction_time > '" + Conversions.ToString(dateTime) + "'  AND shop_id = " + Conversions.ToString(ShopID) + " AND (tblAccountTransactions.pos_code = '" + dataTable.Rows[num2]["POSName"].ToString() + "')";
					DataRow dataRow = dALReports.ReturnDataRow(strSql);
					if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						num += Conversions.ToDouble(dataRow[0]);
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void gettingOpeningCreditCardBalances(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		DALReports dALReports = new DALReports();
		string strSql = " Select Physical_Cash_5 FROM tblShopDailyReport  WHERE  SDR_Date = '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND shop_id = " + ShopID;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				dblGlobal_CreditCardOpeningBalance = 0.0;
			}
			else
			{
				dblGlobal_CreditCardOpeningBalance = Conversions.ToDouble(dataRow[0]);
			}
		}
		else
		{
			dblGlobal_CreditCardOpeningBalance = 0.0;
		}
		strSql = " SELECT SUM(cc_commission) AS CreditCardCommission  FROM tblAccountTransactions  WHERE shop_id = " + ShopID + " AND account_id IN ( SELECT Account_ID FROM tblDefAccountHeads WHERE Field_Name = 'Credit Card' ) AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND shop_id = " + ShopID + " AND (tblAccountTransactions.pos_code = '" + POSCode + "')";
		dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				dblGlobal_POSCreditCardCommission = 0.0;
			}
			else
			{
				dblGlobal_POSCreditCardCommission = Conversions.ToDouble(dataRow[0]);
			}
		}
		else
		{
			dblGlobal_POSCreditCardCommission = 0.0;
		}
		strSql = " Select sum(amount) as ChequeReceivedDeposited  FROM tblAccountTransactions  WHERE account_id = (select account_id from tblDefAccountHeads where field_name = 'Credit Card' ) AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND shop_id = " + ShopID + " AND (tblAccountTransactions.pos_code = '" + POSCode + "') AND (tblAccountTransactions.sale_id IS NULL) AND Credit_for = '' ";
		dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				dblGlobal_POSChequeRecivedDeposited = 0.0;
			}
			else
			{
				dblGlobal_POSChequeRecivedDeposited = Conversions.ToDouble(dataRow[0]);
			}
		}
		else
		{
			dblGlobal_POSChequeRecivedDeposited = 0.0;
		}
	}

	private double proSetSubmittedCash()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM(Submitted_Cash) AS SubmittedCash  From tblPosCashFlowReport  WHERE (Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text + ") AND (Dated <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "') AND (Dated > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "') ";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private double proSetCreditMemFee()
	{
		DALReports dALReports = new DALReports();
		string strSql = "SELECT SUM(tblAccountTransactions.amount) AS CreditMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Credit Card' AND tblAccountTransactions.credit_for = 'Credit Membership' AND tblAccountTransactions.transaction_time <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "' AND tblAccountTransactions.shop_id = " + grdAllRecords.GetRow().Cells[1].Text;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private void gettingOtherCashFlows(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		string strSQL = " SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS FromAmount  FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id  WHERE tblAccountTransactions.amount > 0  AND tblAccountTransactions.shop_id = " + ShopID + " AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND (tblAccountTransactions.pos_code = '" + POSCode + "') GROUP BY tblDefAccountHeads.field_name  HAVING tblDefAccountHeads.field_name = 'Head Office'  OR tblDefAccountHeads.field_name = 'Bank Account'  OR tblDefAccountHeads.field_name = 'Other' ";
		DataTable all = shopDailyPOSClosing.GetAll(strSQL);
		checked
		{
			int num = all.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Head Office", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromHOAccount = 0.0;
					}
					else
					{
						dblGlobal_FromHOAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_FromHOAccount, all.Rows[num2]["FromAmount"]));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Bank Account", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromBankAccount = 0.0;
					}
					else
					{
						dblGlobal_FromBankAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_FromBankAccount, all.Rows[num2]["FromAmount"]));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Other", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["FromAmount"])))
					{
						dblGlobal_FromOtherAccount = 0.0;
					}
					else
					{
						dblGlobal_FromOtherAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_FromOtherAccount, all.Rows[num2]["FromAmount"]));
					}
				}
				num2++;
			}
			strSQL = "SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS ToAmount FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id WHERE tblAccountTransactions.amount < 0 AND tblAccountTransactions.shop_id = " + ShopID + " AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND (tblAccountTransactions.pos_code = '" + POSCode + "') AND (tblAccountTransactions.Comments <> 'Cash From POS')  GROUP BY tblDefAccountHeads.field_name HAVING tblDefAccountHeads.field_name = 'Head Office' OR tblDefAccountHeads.field_name = 'Bank Account' OR tblDefAccountHeads.field_name = 'Other'";
			all = shopDailyPOSClosing.GetAll(strSQL);
			int num5 = all.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Head Office", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToHOAccount = 0.0;
					}
					else
					{
						dblGlobal_ToHOAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_ToHOAccount, all.Rows[num2]["ToAmount"]));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Bank Account", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToBankAccount = 0.0;
					}
					else
					{
						dblGlobal_ToBankAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_ToBankAccount, all.Rows[num2]["ToAmount"]));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(all.Rows[num2]["field_name"], "Other", TextCompare: false))
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["ToAmount"])))
					{
						dblGlobal_ToOtherAccount = 0.0;
					}
					else
					{
						dblGlobal_ToOtherAccount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dblGlobal_ToOtherAccount, all.Rows[num2]["ToAmount"]));
					}
				}
				num2++;
			}
		}
	}

	private void GettingExpensesAndCreatingView()
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		string text = " SELECT tblDefAccountHeads.field_name, Abs(SUM(tblAccountTransactions.amount)) AS TotAmount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE tblAccountTransactions.transaction_time < '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.shop_id = " + grdAllRecords.GetRow().Cells[1].Text + " AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims'  GROUP BY tblDefAccountHeads.field_name ";
		string strCreateView = "Create VIEW vwExpense AS  " + text;
		text += " ORDER BY tblDefAccountHeads.field_name ";
		DataTable all = shopDailyPOSClosing.GetAll(text);
		checked
		{
			int num = all.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(all.Rows[num2]["TotAmount"])))
				{
					dblShopTotExpenses += 0.0;
				}
				else
				{
					dblShopTotExpenses += Conversion.Val(RuntimeHelpers.GetObjectValue(all.Rows[num2]["TotAmount"]));
				}
				num2++;
			}
			string strDropView = " Drop VIEW vwExpense ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
		}
	}

	public void POSCash()
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		string text = " SELECT tblPosCashFlowReport.shift_name , A.Dated AS Closing_Time, A.Opening_Balance, A.System_cash, A.Physical_Cash, A.Cash_Difference, A.closing_balance,  ISNULL((SELECT SUM(Amount) FROM tblAccountTransactions WHERE A.Pos_name = tblAccountTransactions.Pos_Code AND tblAccountTransactions.transaction_time > A.Dated And (comments <> 'Customer Sales') AND (A.Dated < '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "'))  ,0) AS CurrentAmount FROM  tblPosOpeningBalance A INNER JOIN  tblPosCashFlowReport ON A.Pos_Ref_no = tblPosCashFlowReport.SDR_ID WHERE (A.shop_id = " + grdAllRecords.GetRow().Cells[1].Text + ") AND ( A.Dated > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "') AND ( A.Dated < '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "')  GROUP BY A.Pos_name, A.closing_balance, A.Dated, A.Opening_Balance, A.Physical_Cash, A.Cash_Difference, A.System_cash, tblPosCashFlowReport.shift_name ";
		string strCreateView = "Create VIEW vwPosCash AS  " + text;
		string strDropView = " Drop VIEW vwPosCash ";
		shopDailyPOSClosing.CreateView(strCreateView, strDropView);
	}

	public void POSCashFlowMaster()
	{
		ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
		gettingPOS();
		checked
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("  SELECT '[ ' + tblDefShops.shop_code + ' ]  ' + tblDefShops.shop_name AS Shop,CONVERT(Varchar, tblShopDailyReport.Updated_On, 100) As SDR_Date, " + Conversions.ToString((int)Math.Round(getShopFranchiseStatus(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text)))), " As Pos_Msg, tblShopDailyReport.Physical_Cash_5000, tblShopDailyReport.Physical_Cash_1000, "), "  tblShopDailyReport.Physical_Cash_500, tblShopDailyReport.Physical_Cash_100, tblShopDailyReport.Physical_Cash_50, "), "  tblShopDailyReport.Physical_Cash_10, tblShopDailyReport.Physical_Cash_5, tblShopDailyReport.Physical_Cash_Other, "), "  tblShopDailyReport.Checked, tblShopDailyReport.Checked_Date,'"), ModUtlVariables.gObjUserInfo.UserName), "' As UserName , "), "  '"), Conversions.ToString(dblGlobal_CashSubmitted)), "' as Submitted_Cash, tblShopDailyReport.shift_name, "), Conversions.ToString(funGetLastClosingBalance(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value)))), " As Opening_Balance, "), "  "), Conversions.ToString(dblGlobal_PhysicalCash)), " as Physical_Cash,"), Conversions.ToString(dblGlobal_CashDifference)), " as Cash_Difference, 0 As closing_balance, "), Conversions.ToString(dblGlobal_CashSales)), " AS CashSales, "), "  "), Conversions.ToString(dblGlobal_CashMemberShipFee)), " AS CashMembeFee, "), Conversions.ToString(dblGlobal_CreditCardSales)), " AS CreditSales, "), Conversions.ToString(dblGlobal_MemberShipFeeOnCreditCard)), " AS CMembeFee, "), Conversions.ToString(dblGlobal_CreditCardCommission)), " As CcCommission , "), Conversions.ToString(dblGlobal_CreditCardOpeningBalance)), " as CcOpeningBalance , "), Conversions.ToString(dblGlobal_CreditCardClosingBalance)), " As CcClosingBalance , "), Interaction.IIf(dblGlobal_ChequeRecivedDeposited < 0.0, dblGlobal_ChequeRecivedDeposited * -1.0, dblGlobal_ChequeRecivedDeposited)), " as CcCheckRecDep , "), Interaction.IIf(dblGlobal_FromHOAccount < 0.0, dblGlobal_FromHOAccount * -1.0, dblGlobal_FromHOAccount)), " As FromHo, "), "  "), Interaction.IIf(dblGlobal_FromBankAccount < 0.0, dblGlobal_FromBankAccount * -1.0, dblGlobal_FromBankAccount)), " As FromBank, "), Interaction.IIf(dblGlobal_FromOtherAccount < 0.0, dblGlobal_FromOtherAccount * -1.0, dblGlobal_FromOtherAccount)), " As FromOther, "), Interaction.IIf(dblGlobal_ToHOAccount < 0.0, dblGlobal_ToHOAccount * -1.0, dblGlobal_ToHOAccount)), " As ToHo "), "  ,"), Interaction.IIf(dblGlobal_ToBankAccount < 0.0, dblGlobal_ToBankAccount * -1.0, dblGlobal_ToBankAccount)), " As ToBank, "), Interaction.IIf(dblGlobal_ToOtherAccount < 0.0, dblGlobal_ToOtherAccount * -1.0, dblGlobal_ToOtherAccount)), " As ToOther , "), Interaction.IIf(dblGlobal_VendorPayments < 0.0, dblGlobal_VendorPayments * -1.0, dblGlobal_VendorPayments)), " As NetVender , "), proSetCustomerSales()), " As NetCustomer  ,"), dblGlobal_Expense), " As NetExpense "), "   FROM tblShopDailyReport INNER JOIN "), "   tblDefShops ON tblShopDailyReport.Shop_ID = tblDefShops.shop_id "), "   Where (tblShopDailyReport.SDR_ID = "), grdAllRecords.GetRow().Cells[0].Text), ") And (tblShopDailyReport.shop_id = "), grdAllRecords.GetRow().Cells[1].Text), ")"));
			string strCreateView = "Create VIEW vwPosCashFlowMaster AS  " + text;
			string strDropView = " Drop VIEW vwPosCashFlowMaster ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
			text = " SELECT tblPosCashFlowReport.shift_name, tblPosOpeningBalance.Opening_Balance, tblPosOpeningBalance.System_cash,  tblPosOpeningBalance.Physical_Cash, tblPosOpeningBalance.Cash_Difference, tblPosOpeningBalance.closing_balance  FROM tblPosOpeningBalance INNER JOIN  tblPosCashFlowReport ON tblPosOpeningBalance.Pos_name = tblPosCashFlowReport.POS_name AND  tblPosOpeningBalance.Pos_Ref_no = tblPosCashFlowReport.SDR_ID AND dbo.tblPosOpeningBalance.shop_id = dbo.tblPosCashFlowReport.Shop_ID  WHERE(tblPosOpeningBalance.shop_id = " + grdAllRecords.GetRow().Cells[1].Text + ") AND (tblPosOpeningBalance.Dated > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "') AND (tblPosOpeningBalance.Dated <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "') ";
			strCreateView = "Create VIEW vwPosCash AS  " + text;
			strDropView = " Drop VIEW vwPosCash ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
			if (Strings.Len(dblGlobal_ExpenseString) > 6)
			{
				text = Strings.Mid(dblGlobal_ExpenseString, 1, Strings.Len(dblGlobal_ExpenseString) - 6);
			}
			strCreateView = "Create VIEW vwExpense AS  " + text;
			strDropView = " Drop VIEW vwExpense ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
		}
	}

	public void ReportCalling()
	{
		POSCashFlowMaster();
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosCashFlowSummaryReport.rpt");
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
		{
			hashtable.Add("ShowHeader", true);
		}
		else
		{
			hashtable.Add("ShowHeader", false);
		}
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
		{
			hashtable.Add("ShowAddress", true);
		}
		else
		{
			hashtable.Add("ShowAddress", false);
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
		hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		hashtable.Add("StrCashPurchase", funGetCashPurchse());
		hashtable.Add("StrCreditPurchase", funGetCreditPurchse());
		hashtable.Add("strNetCustomerSales", dblGlobal_CustomerSales);
		hashtable.Add("StrVersionType", global::Utility.Utility.GetSystemConfigurationValue("Version"));
		hashtable.Add("miscIncome", dblGlobal_Income);
		hashtable.Add("POSSubmittedCash", dblGlobal_POSSubmittedCash);
		hashtable.Add("strVendorPaymentsBankTransfer", dblGlobal_VendorBankPayments);
		hashtable.Add("GrossFranchiseMargin", dblGlobal_FranchiseGrossMargin_Franchise);
		hashtable.Add("FranchiseDiscount_GV_Cont", dblGlobal_DisocuntFranchiseFinal);
		hashtable.Add("NetFranchiseMargin", dblGlobal_FranchiseNetMargin);
		hashtable.Add("GrossHoMargin", dblGlobal_FranchiseGrossMargin_HO);
		hashtable.Add("HODiscGVCont", dblGlobal_DiscountHOFinal);
		hashtable.Add("NetHOMargin", dblGlobal_FranchiseNetMargin_HO);
		hashtable.Add("OpeningPayabletoHO", dblGlobal_OpeningPayableTOHO);
		hashtable.Add("MembershipFee", dblGlobal_CashMemberShipFee + dblGlobal_MemberShipFeeOnCreditCard);
		hashtable.Add("FromHeadOffice", dblGlobal_AmountReceivedFromHO);
		hashtable.Add("PaidToHO", dblGlobal_AmountPaidToHO * -1.0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	public double funGETPOSSubmitted(string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT SUM((tblAccountTransactions.amount)) AS CashSubmitted  FROM tblAccountTransactions  WHERE (credit_for = 'POS CASH')  AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.Shop_ID = " + UilstShop.SelectedIDs + "  ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		double num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	public double funGetCashPurchse()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM( isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0) + isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0)  * isnull(tblSupplierInvoice.sales_tax, 0) / 100) AS Amount  FROM tblSupplierInvoice  Where tblSupplierInvoice.payment_mode = 'Cash' And  invoice_date  <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd HH:mm:ss") + "' And  invoice_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd HH:mm:ss") + "' and (shop_id ='" + grdAllRecords.GetRow().Cells[1].Text + "') ";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	public double funGetCreditPurchse()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM( isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0) + isnull(tblSupplierInvoice.invoice_amount + adjustment_amount, 0)  * isnull(tblSupplierInvoice.sales_tax, 0) / 100) AS Amount   FROM tblSupplierInvoice   Where tblSupplierInvoice.payment_mode = 'Credit' And  invoice_date  <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd HH:mm:ss") + "' And  invoice_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd HH:mm:ss") + "' and (shop_id ='" + grdAllRecords.GetRow().Cells[1].Text + "')";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	public double funGetNetCreditSales()
	{
		DALReports dALReports = new DALReports();
		string strSql = " SELECT SUM(ISNUll(tblSales. NT_amount,0)) AS CashSales  FROM tblSales  WHERE  (tblSales.credit_card_id IS NULL) And (isCreditSale  is Not NULL)  AND tblSales.sale_date <= '" + Strings.Format(Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value), "yyyy-MM-dd hh:mm:ss tt") + "'  and tblSales.sale_date > '" + Strings.Format(GetLastClosing(Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text), Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value)), "yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.Shop_ID = " + grdAllRecords.GetRow().Cells[1].Text;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return 0.0;
			}
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataExists"));
		}
		else
		{
			ReportCalling();
		}
	}

	private void UilstShop_Load(object sender, EventArgs e)
	{
	}

	private void proSetPosCashNew(DateTime UpToDateTime)
	{
		try
		{
			string text = "";
			DALReports dALReports = new DALReports();
			text = " Select Closing_Balance, Frenchise_Closing_PayableTo_HO From tblDefShopOpenBalance Where Dated = '" + GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)).ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataRow dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Closing_Balance"])))
				{
					txtOpeningBalance.Text = "0";
				}
				else
				{
					txtOpeningBalance.Text = Conversions.ToString(dataRow["Closing_Balance"]);
				}
			}
			else
			{
				txtOpeningBalance.Text = "0";
			}
			text = " Select Sum(Submitted_Cash) Submited_Cash FROM tblPosCashFlowReport  WHERE (SDR_Date > CONVERT(DATETIME, '" + GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)).ToString("yyyy-MM-dd hh:mm:ss tt") + "', 102) AND SDR_Date <= CONVERT(DATETIME, '" + UpToDateTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "', 102))  AND Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Submited_Cash"])))
				{
					txtCashSubmitted.Text = "0";
				}
				else
				{
					txtCashSubmitted.Text = Conversions.ToString(dataRow["Submited_Cash"]);
				}
			}
			else
			{
				txtCashSubmitted.Text = "0";
			}
			text = " Select Sum(System_Cash) System_Cash, Sum(Physical_Cash) Phy_Cash From tblPosOpeningBalance  WHERE (Dated > CONVERT(DATETIME, '" + GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)).ToString("yyyy-MM-dd hh:mm:ss tt") + "', 102) AND Dated <= CONVERT(DATETIME, '" + UpToDateTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "', 102))  And Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			dataRow = dALReports.ReturnDataRow(text);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Phy_Cash"])))
				{
					txtPhysicalCash.Text = "0";
					txtCash.Text = "0";
				}
				else
				{
					txtPhysicalCash.Text = Conversions.ToString(dataRow["Phy_Cash"]);
					txtCash.Text = Conversions.ToString(dataRow["Phy_Cash"]);
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["System_Cash"])))
				{
					txtSystemCash.Text = "0";
				}
				else
				{
					txtSystemCash.Text = Conversions.ToString(dataRow["System_Cash"]);
				}
			}
			else
			{
				txtSystemCash.Text = "0";
				txtCash.Text = "0";
				txtCashDifference.Text = "0";
			}
			txtCashDifference.Text = Conversions.ToString(Conversions.ToDouble(txtCash.Text) - Conversions.ToDouble(txtSystemCash.Text));
			txtClosing.Text = Conversions.ToString(Conversions.ToDouble(txtPhysicalCash.Text) - Conversions.ToDouble(txtCashSubmitted.Text));
			dblCurrentCreditCardClosing = getCreditCardCurrentClosing();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public double getCreditCardCurrentClosing()
	{
		dblCurrentCreditCardClosing = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		DALReports dALReports = new DALReports();
		string strSql = " Select Physical_Cash_5 From tblShopDailyReport Where SDR_Date = '" + GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs)).ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		num = ((dataRow == null) ? 0.0 : ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Physical_Cash_5"]))) ? Conversions.ToDouble(dataRow["Physical_Cash_5"]) : Conversions.ToDouble("0")));
		DateTime lastClosing = GetLastClosing(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToString(dtSDRDate.Value));
		DateTime value = dtSDRDate.Value;
		strSql = " Select '' As BeginingDateTime, Dated AS LastShopClosing, Pos_name POSName, PHYSICAL_CASH AS PhysicalCash  From tblPosOpeningBalance Where Pos_open_balance_id In (SELECT Max(Pos_open_balance_id) FROM tblPosOpeningBalance  WHERE (Dated > '" + lastClosing.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Dated <= '" + value.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND SHOP_Id = " + UilstShop.SelectedIDs + " GROUP BY Pos_name )";
		DALReports dALReports2 = new DALReports();
		DataTable dataTable = dALReports2.GetDataTable(strSql);
		dblGlobal_CreditCardSales = 0.0;
		dblGlobal_MemberShipFeeOnCreditCard = 0.0;
		dblGlobal_CreditCardCommission = 0.0;
		dblGlobal_CurrentCreditCardBalance = 0.0;
		dblGlobal_ChequeRecivedDeposited = 0.0;
		int num3 = 0;
		checked
		{
			int num4 = dataTable.Rows.Count - 1;
			num3 = 0;
			while (true)
			{
				int num5 = num3;
				int num6 = num4;
				if (num5 > num6)
				{
					break;
				}
				dataTable.Rows[num3]["BeginingDateTime"] = lastClosing;
				dblGlobal_CreditCardSales += gettingCreditCardSales(Conversions.ToString(dataTable.Rows[num3]["POSName"]), UilstShop.SelectedIDs, Conversions.ToDate(dataTable.Rows[num3]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num3]["BeginingDateTime"]));
				dblGlobal_MemberShipFeeOnCreditCard += getMemberShipFeeOnCreditCard(Conversions.ToString(dataTable.Rows[num3]["POSName"]), UilstShop.SelectedIDs, Conversions.ToDate(dataTable.Rows[num3]["LastShopClosing"]), Conversions.ToDate(dataTable.Rows[num3]["BeginingDateTime"]));
				dblGlobal_POSCreditCardCommission = 0.0;
				dblGlobal_POSCreditCardOpeningBalance = 0.0;
				dblGlobal_POSCurrentCreditCardBalance = 0.0;
				dblGlobal_POSChequeRecivedDeposited = 0.0;
				gettingOpeningCreditCardBalances(Conversions.ToString(dataTable.Rows[num3]["POSName"]), UilstShop.SelectedIDs, value, Conversions.ToDate(dataTable.Rows[num3]["BeginingDateTime"]));
				dblGlobal_CreditCardCommission += dblGlobal_POSCreditCardCommission;
				dblGlobal_ChequeRecivedDeposited += dblGlobal_POSChequeRecivedDeposited;
				num3++;
			}
			return num + dblGlobal_CreditCardSales - dblGlobal_ChequeRecivedDeposited + dblGlobal_MemberShipFeeOnCreditCard - dblGlobal_CreditCardCommission;
		}
	}

	private void dtSDRDate_Validated(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1 || Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				ShowSystemCalculation();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private double funGetDiscount(long intDiscountID, string ShopID, DateTime CurrentClosingDate)
	{
		string strSql = " SELECT discount_percentage FROM  tblDefShopCommissionSharing  WHERE (shop_id = " + ShopID + ") AND (start_date =  (SELECT MAX(start_date) FROM tblDefShopCommissionSharing  WHERE (start_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "') AND (discount_id = " + Conversions.ToString(intDiscountID) + ") AND (shop_id = " + ShopID + "))) AND (discount_id = " + Conversions.ToString(intDiscountID) + ")";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		double num = default(double);
		if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
		{
			num = Conversions.ToDouble(dataRow[0]);
		}
		return (100.0 - num) / 100.0;
	}

	private double setFindingPaidToHO(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string strSql = " SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS ToAmount  FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id  WHERE tblAccountTransactions.amount < 0  And tblAccountTransactions.shop_id = " + ShopID + " AND tblAccountTransactions.transaction_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblAccountTransactions.transaction_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' GROUP BY tblDefAccountHeads.field_name HAVING tblDefAccountHeads.field_name = 'Head Office'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[1])))
			{
				return Conversions.ToDouble(dataRow[1]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double setFindingCameAmtFromHO(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string strSql = " Select sum(amount) as FromHo  FROM tblAccountTransactions  WHERE account_id = (select account_id from tblDefAccountHeads where field_name ='Head Office')  AND transaction_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND  transaction_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  And Amount > 0 AND shop_id = " + ShopID + " AND POs_Code = '" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double setFindingExpenseSharedByHO(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string strSql = " SELECT Sum(ShopSharing) From ( SELECT a.field_name, a.ShopExpSharing * (100 - b.sharing_percentage) / 100 AS ShopSharing  FROM ( SELECT   tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount * - 1) AS ShopExpSharing, tblDefAccountHeads.account_id,  tblAccountTransactions.shop_id FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE (tblDefAccountHeads.account_type = 'Expense') AND (tblAccountTransactions.shop_id = " + ShopID + ")  AND (tblAccountTransactions.pos_code = '" + POSCode + "') GROUP BY tblAccountTransactions.shop_id, tblDefAccountHeads.field_name, tblAccountTransactions.transaction_date,  tblDefAccountHeads.account_id HAVING (SUM(tblAccountTransactions.amount) < 0) AND (tblAccountTransactions.transaction_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND  tblAccountTransactions.transaction_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')) AS a INNER JOIN ( SELECT a.account_id, a.sharing_percentage  FROM ( SELECT account_id, sharing_percentage, start_date FROM tblDefShopExpenseSharing  WHERE (shop_id = " + ShopID + ")) AS a INNER JOIN ( SELECT MAX(start_date) AS start_date, account_id  FROM tblDefShopExpenseSharing WHERE (start_date <= '') AND (shop_id = " + ShopID + ")  GROUP BY account_id) AS b ON a.start_date = b.start_date AND a.account_id = b.account_id ) AS b  ON a.account_id = b.account_id) dt ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double setCashDiscountFranchise(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		DALReports dALReports = new DALReports();
		text = " SELECT Sum (tblSales.Mark_Discount ) AS ShopPercentage  FROM tblSales  WHERE tblSales.shop_id = " + ShopID + " AND tblSales.Pos_Code = '" + POSCode + "' AND (tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "') ";
		DataRow dataRow = dALReports.ReturnDataRow(text);
		double num = default(double);
		if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
		{
			num = Conversions.ToDouble(dataRow[0]);
		}
		double num2 = 0.0;
		double num3 = 0.0;
		num3 = num * funGetDiscount(4L, ShopID, CurrentClosingDate);
		num2 = num - num3;
		dblGlobal_CashDiscountHO += num3;
		dblGlobal_CashDiscountFranchise += num2;
		double result = default(double);
		return result;
	}

	private double SetCreditMemberDisc(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT sum(tblSalesLineItems.mem_discount_amount * tblSalesLineItems.qty)  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE (tblSales.credit_card_id IS NOT NULL) AND ( tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND (tblSales.shop_id = " + ShopID + ") AND tblSales.Pos_Code = '" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double SetCashMemberDisc(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT sum(tblSalesLineItems.mem_discount_amount * tblSalesLineItems.qty)  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE (tblSales.credit_card_id IS NULL) AND ( tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  AND (tblSales.shop_id = " + ShopID + ") AND tblSales.Pos_Code = '" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double SetCreditProductDisc(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT ( SUM(tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty) -  ( SELECT sum(tblSales.adjustment_amount) AS adjust  From tblSales WHERE tblSales.credit_card_id IS NOT NULL AND tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  And tblSales.shop_id = " + ShopID + " AND tblSales.Pos_Code = '" + POSCode + "')) AS CashProductDisc FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE(tblSales.credit_card_id IS NOT NULL) AND tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND (tblSales.shop_id = " + ShopID + ") AND tblSales.Pos_Code = '" + POSCode + "' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double SetCashProductDisc(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT ( SUM(tblSalesLineItems.product_discount_amount * tblSalesLineItems.qty) -  ( SELECT sum(tblSales.adjustment_amount) AS adjust  From tblSales WHERE tblSales.credit_card_id IS NULL AND tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  And tblSales.shop_id = " + ShopID + " AND tblSales.Pos_Code = '" + POSCode + "')) AS CashProductDisc FROM tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE(tblSales.credit_card_id Is NULL) AND tblSales.sale_date >= '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND (tblSales.shop_id = " + ShopID + ") AND tblSales.Pos_Code = '" + POSCode + "' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double proSetCashSales(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		text = " SELECT  SUM(NT_amount) AS CashSales  FROM tblSales  WHERE  tblSales.credit_card_id IS NULL And isCreditSale is NULL  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		text = " SELECT SUM(Cash_amt) AS Amount  FROM tblSales  WHERE  (isMixSale = 1)  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.sale_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "'";
		dataRow = dALReports.ReturnDataRow(text);
		num2 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num + num2;
	}

	private double proSetCashSalesReturn(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN tblSalesLineItems.qty * tblSalesLineItems.Unit_price END) AS CashSalesReturn  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE  tblSales.credit_card_id IS NULL  AND tblSales.sale_date <= '" + Strings.Format(CurrentClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + Strings.Format(LastClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	private double proSetCreditSalesReturn(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN tblSalesLineItems.qty * tblSalesLineItems.Unit_price END) AS CashSalesReturn  FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  WHERE  tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '" + Strings.Format(CurrentClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + Strings.Format(LastClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCustomerSales(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(ISNUll(tblSales. NT_amount,0)) AS CashSales  FROM tblSales  WHERE  (tblSales.credit_card_id IS NULL) And (isCreditSale IS NOT NULL)  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and tblSales.sale_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblSales.Shop_ID = " + ShopID + " And (tblSales.pos_code = '" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getShopFranchiseStatus(int ShopID)
	{
		string strSql = " SELECT OwnerShip  FROM tblDefShops  WHERE shop_ID =  " + Conversions.ToString(ShopID) + "";
		DALReports dALReports = new DALReports();
		double num = 0.0;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getSubmittedCash(int ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string strSql = " SELECT SUM(Submitted_Cash) AS SubmittedCash  FROM tblPosCashFlowReport  WHERE Updated_On > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND Updated_On <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND (Shop_ID = " + Conversions.ToString(ShopID) + ")";
		DALReports dALReports = new DALReports();
		double num = 0.0;
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getCashDifference(int ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		string text = "";
		text = " SELECT Sum(Cash_Difference) as Cash_Difference  FROM tblPosOpeningBalance  WHERE (Shop_ID = " + Conversions.ToString(ShopID) + ") AND (Dated <= '" + Strings.Format(CurrentClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "') AND (Dated > '" + Strings.Format(LastClosingDate, "yyyy-MM-dd hh:mm:ss tt") + "') ";
		DALReports dALReports = new DALReports();
		double num = 0.0;
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getExpenses(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = "SELECT Abs(SUM(tblAccountTransactions.amount)) AS TotAmount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE tblAccountTransactions.transaction_time < '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.shop_id = " + ShopID + " And (tblAccountTransactions.pos_code ='" + POSCode + "') AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCashMemberFee(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(tblAccountTransactions.amount) AS CashMemFee  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Membership Cash' AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.Shop_ID = " + ShopID + " And (tblAccountTransactions.pos_code = '" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double gettingMemberCreditSale(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(NT_amount) AS CreditSales  FROM tblSales  WHERE tblSales.isCreditSale IS NOT NULL  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double gettingCreditCardSales(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		text = " SELECT SUM (tblSales.Card_amt) AS CreditSales  FROM tblSales  WHERE tblSales.credit_card_id IS NOT NULL  AND tblSales.sale_date <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and tblSales.sale_date > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblSales.Shop_ID = " + ShopID + " AND tblSales.pos_code = '" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getMemberShipFeeOnCreditCard(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(tblAccountTransactions.amount) AS CreditMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Credit Card' AND tblAccountTransactions.credit_for In ('Credit Membership', 'Customer Sales') AND tblAccountTransactions.transaction_time <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND tblAccountTransactions.shop_id = " + ShopID + " And (tblAccountTransactions.pos_code = '" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getVendorBankPayments(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(Isnull(amount,0)) AS  Vendor FROM  tblAccountTransactions WHERE account_id = 13 and transaction_time  <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Customer / Vendor Checks') )  AND (Shop_ID = " + ShopID + "  )And (tblAccountTransactions.pos_code ='" + POSCode + "') AND Credit_For = 'Vendor Cash Purchase' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	private double getVendorPayments(string POSCode, string ShopID, DateTime CurrentClosingDate, DateTime LastClosingDate)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(Isnull(amount,0)) AS  Vendor FROM  tblAccountTransactions WHERE account_id = (Select account_id From tblDefAccountHeads Where field_name like 'Vendor Purchase') and transaction_time  <= '" + CurrentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + LastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Customer / Vendor Checks') )  AND (Shop_ID = " + ShopID + "  )And (tblAccountTransactions.pos_code ='" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	private void dtSDRDate_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			ShowSystemCalculation();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtFromDate_LostFocus(object sender, EventArgs e)
	{
	}

	private void txtCash_TextChanged(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void dtToDate_LostFocus(object sender, EventArgs e)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public bool ValidateGLUpdationForClosing(int shopid, string closingid)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
		{
			string text = MyProject.Application.Info.Version.ToString();
			text = text.Replace(".", "");
			GRNDAL gRNDAL = new GRNDAL();
			DataRow dataRow = FetchVoucherReferenceForClosing(shopid, closingid);
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (dataRow != null)
			{
				empty = Conversions.ToString(dataRow["VOUCHER_LST"]);
				empty2 = Conversions.ToString(dataRow["VOUCHER_CODE_LST"]);
				if ((empty.ToString().Length > 0 && empty2.ToString().Length > 0) ? true : false)
				{
					return true;
				}
				if (empty.ToString().Length > 0)
				{
					if (Convert.ToInt64(text) >= 7009)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdateTo7008OrLess"));
						return false;
					}
				}
				else if (empty2.ToString().Length > 0 && Convert.ToInt64(text) <= 7008)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdateTo7009OrHigher"));
					return false;
				}
			}
		}
		return true;
	}

	private DataRow FetchVoucherReferenceForClosing(int Shop_ID, string Invoice_Id)
	{
		try
		{
			long num = FetchInvoiceID(Shop_ID);
			string strSql = "SELECT ISNULL(VOUCHER_LIST_NEW,'') AS VOUCHER_LST,ISNULL(VOUCHER_CODE_LST,'') as VOUCHER_CODE_LST FROM TBLDEFSHOPOPENBALANCE WHERE SHOP_OPEN_BALANCE_ID=" + Conversions.ToString(num) + " AND SHOP_ID=" + Conversions.ToString(Shop_ID) + "";
			return new DALReports().ReturnDataRow(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long FetchInvoiceID(int Shop_ID)
	{
		try
		{
			string strSql = "SELECT shop_open_balance_id from tblDefShopOpenBalance where shop_open_balance_id = (select max(shop_open_balance_id ) from tblDefShopOpenBalance  where Shop_ID = " + Conversions.ToString(Shop_ID) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			return Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DateTime GetShopLastClosing(int ShopID)
	{
		DALReports dALReports = new DALReports();
		DateTime result = default(DateTime);
		try
		{
			string strSql = " Select max(SDR_Date) as closing_date from tblShopDailyReport  Where shop_id ='" + Conversions.ToString(ShopID) + "'";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
					return result;
				}
				result = Conversions.ToDate(dataRow[0]);
				return result;
			}
			result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	private void dtToDate_Validating(object sender, CancelEventArgs e)
	{
		if (DateTime.Compare(dtFromDate.Value, dtToDate.Value) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			dtFromDate.Focus();
			return;
		}
		ShowResult();
		fillObjects();
		if (grdAllRecords.RowCount == 0)
		{
			btnDelete.Enabled = false;
		}
	}

	private void dtFromDate_Validating(object sender, CancelEventArgs e)
	{
		if (DateTime.Compare(dtFromDate.Value, dtToDate.Value) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			dtFromDate.Focus();
			return;
		}
		ShowResult();
		fillObjects();
		if (grdAllRecords.RowCount == 0)
		{
			btnDelete.Enabled = false;
		}
	}
}
