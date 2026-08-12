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
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerPayment : Form, IGeneral
{
	private enum EnumGridCustomerPayment
	{
		CustomerPaymentID,
		PaymentNo,
		TransactionDate,
		Amount,
		BankName,
		ChequeNo,
		PaymentTypeID,
		PaymentType,
		Comments,
		CustomerName,
		ShopID,
		CustomerID,
		CustomerCode,
		CreditLimit,
		CreditCardID,
		CreditCard
	}

	private enum EnumGridTenderPaymentDetails
	{
		CreditCardId,
		CreditCard,
		Amount,
		RefNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerPayment")]
	private TabControl _TabCustomerPayment;

	[AccessedThroughProperty("TabPgCustomerPayment")]
	private TabPage _TabPgCustomerPayment;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("cboPaymentType")]
	private ComboBox _cboPaymentType;

	[AccessedThroughProperty("lblPaymentType")]
	private Label _lblPaymentType;

	[AccessedThroughProperty("grpChequeDtl")]
	private GroupBox _grpChequeDtl;

	[AccessedThroughProperty("txtChequeNumber")]
	private TextBox _txtChequeNumber;

	[AccessedThroughProperty("lblNumber")]
	private Label _lblNumber;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("lblBankName")]
	private Label _lblBankName;

	[AccessedThroughProperty("lblPaymentDate")]
	private Label _lblPaymentDate;

	[AccessedThroughProperty("txtCreditLimit")]
	private TextBox _txtCreditLimit;

	[AccessedThroughProperty("lblCreditLimit")]
	private Label _lblCreditLimit;

	[AccessedThroughProperty("grpReceiptDtl")]
	private GroupBox _grpReceiptDtl;

	[AccessedThroughProperty("txtBalancePayable")]
	private TextBox _txtBalancePayable;

	[AccessedThroughProperty("lblBalanceReceivable")]
	private Label _lblBalanceReceivable;

	[AccessedThroughProperty("txtPaidAmt")]
	private TextBox _txtPaidAmt;

	[AccessedThroughProperty("lblPaidAmt")]
	private Label _lblPaidAmt;

	[AccessedThroughProperty("txtReceivedAmt")]
	private TextBox _txtReceivedAmt;

	[AccessedThroughProperty("lblReceivedAmt")]
	private Label _lblReceivedAmt;

	[AccessedThroughProperty("txtTotalPurchase")]
	private TextBox _txtTotalPurchase;

	[AccessedThroughProperty("lblTotalPurchase")]
	private Label _lblTotalPurchase;

	[AccessedThroughProperty("txtOpeningBalance")]
	private TextBox _txtOpeningBalance;

	[AccessedThroughProperty("lblOpeningBalance")]
	private Label _lblOpeningBalance;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblPaymentAmt")]
	private Label _lblPaymentAmt;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtPaymentAmt")]
	private TextBox _txtPaymentAmt;

	[AccessedThroughProperty("txtPaymentNo")]
	private TextBox _txtPaymentNo;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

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

	[AccessedThroughProperty("dtpPaymentDate")]
	private DateTimePicker _dtpPaymentDate;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnPaymDetails")]
	private Button _btnPaymDetails;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerDefinition")]
	private ToolStripMenuItem _btnCustomerDefinition;

	[AccessedThroughProperty("btnCustomerAccountOpeningToolStripMenuItem")]
	private ToolStripMenuItem _btnCustomerAccountOpeningToolStripMenuItem;

	public DataTable dtTenderPaymentDetails;

	public bool isMultiPaymentSaveClick;

	private double cashAmt;

	private NameValueCollection mobjControlList;

	private CustomerPayment mobjModel;

	private int intPKID;

	private double VarOpeningBalance;

	private DateTime VarClosingDate;

	private DateTime DBTransDate;

	private SMSConfigurationDAL objdall;

	private DataTable ObjReportDataTable;

	internal virtual TabControl TabCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerPayment = value;
		}
	}

	internal virtual TabPage TabPgCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerPayment = value;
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = UiCtrlCustomerCode_Load;
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode_GetCustomer;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.Load -= value2;
				_UiCtrlCustomerCode.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode = value;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.Load += value2;
				_UiCtrlCustomerCode.GetCustomer += obj;
			}
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
		}
	}

	internal virtual ComboBox cboPaymentType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPaymentType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPaymentType_SelectedIndexChanged;
			if (_cboPaymentType != null)
			{
				_cboPaymentType.SelectedIndexChanged -= value2;
			}
			_cboPaymentType = value;
			if (_cboPaymentType != null)
			{
				_cboPaymentType.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblPaymentType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentType = value;
		}
	}

	internal virtual GroupBox grpChequeDtl
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpChequeDtl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpChequeDtl = value;
		}
	}

	internal virtual TextBox txtChequeNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChequeNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtChequeNumber = value;
		}
	}

	internal virtual Label lblNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNumber = value;
		}
	}

	internal virtual TextBox txtBankName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBankName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBankName = value;
		}
	}

	internal virtual Label lblBankName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBankName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBankName = value;
		}
	}

	internal virtual Label lblPaymentDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentDate = value;
		}
	}

	internal virtual TextBox txtCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditLimit = value;
		}
	}

	internal virtual Label lblCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditLimit = value;
		}
	}

	internal virtual GroupBox grpReceiptDtl
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReceiptDtl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReceiptDtl = value;
		}
	}

	internal virtual TextBox txtBalancePayable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalancePayable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalancePayable = value;
		}
	}

	internal virtual Label lblBalanceReceivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBalanceReceivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBalanceReceivable = value;
		}
	}

	internal virtual TextBox txtPaidAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaidAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaidAmt = value;
		}
	}

	internal virtual Label lblPaidAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaidAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaidAmt = value;
		}
	}

	internal virtual TextBox txtReceivedAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceivedAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReceivedAmt = value;
		}
	}

	internal virtual Label lblReceivedAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceivedAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceivedAmt = value;
		}
	}

	internal virtual TextBox txtTotalPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalPurchase = value;
		}
	}

	internal virtual Label lblTotalPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalPurchase = value;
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

	internal virtual Label lblOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningBalance = value;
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

	internal virtual Label lblPaymentAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentAmt = value;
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

	internal virtual TextBox txtPaymentAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaymentAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaymentAmt = value;
		}
	}

	internal virtual TextBox txtPaymentNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaymentNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaymentNo = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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

	internal virtual DateTimePicker dtpPaymentDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPaymentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPaymentDate = value;
		}
	}

	internal virtual ComboBox ddlCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCreditCard = value;
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	internal virtual Button btnPaymDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPaymDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPaymDetails_Click;
			if (_btnPaymDetails != null)
			{
				_btnPaymDetails.Click -= value2;
			}
			_btnPaymDetails = value;
			if (_btnPaymDetails != null)
			{
				_btnPaymDetails.Click += value2;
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

	internal virtual ToolStripMenuItem btnCustomerDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerDefinition_Click;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click -= value2;
			}
			_btnCustomerDefinition = value;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerAccountOpeningToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerAccountOpeningToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerAccountOpeningToolStripMenuItem_Click;
			if (_btnCustomerAccountOpeningToolStripMenuItem != null)
			{
				_btnCustomerAccountOpeningToolStripMenuItem.Click -= value2;
			}
			_btnCustomerAccountOpeningToolStripMenuItem = value;
			if (_btnCustomerAccountOpeningToolStripMenuItem != null)
			{
				_btnCustomerAccountOpeningToolStripMenuItem.Click += value2;
			}
		}
	}

	public frmCustomerPayment()
	{
		base.FormClosing += frmCustomerPayment_FormClosing;
		base.Resize += frmCustomerPayment_Resize;
		base.Load += frmCustomerPayment_Load;
		base.Activated += frmCustomerPayment_Activated;
		base.KeyDown += frmCustomerPayment_KeyDown;
		__ENCAddToList(this);
		isMultiPaymentSaveClick = false;
		cashAmt = 0.0;
		objdall = new SMSConfigurationDAL();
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
		this.TabCustomerPayment = new System.Windows.Forms.TabControl();
		this.TabPgCustomerPayment = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnPaymDetails = new System.Windows.Forms.Button();
		this.cboPaymentType = new System.Windows.Forms.ComboBox();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.lblPaymentType = new System.Windows.Forms.Label();
		this.grpChequeDtl = new System.Windows.Forms.GroupBox();
		this.txtChequeNumber = new System.Windows.Forms.TextBox();
		this.lblNumber = new System.Windows.Forms.Label();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.lblBankName = new System.Windows.Forms.Label();
		this.lblPaymentDate = new System.Windows.Forms.Label();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.lblCreditLimit = new System.Windows.Forms.Label();
		this.grpReceiptDtl = new System.Windows.Forms.GroupBox();
		this.txtBalancePayable = new System.Windows.Forms.TextBox();
		this.lblBalanceReceivable = new System.Windows.Forms.Label();
		this.txtPaidAmt = new System.Windows.Forms.TextBox();
		this.lblPaidAmt = new System.Windows.Forms.Label();
		this.txtReceivedAmt = new System.Windows.Forms.TextBox();
		this.lblReceivedAmt = new System.Windows.Forms.Label();
		this.txtTotalPurchase = new System.Windows.Forms.TextBox();
		this.lblTotalPurchase = new System.Windows.Forms.Label();
		this.txtOpeningBalance = new System.Windows.Forms.TextBox();
		this.lblOpeningBalance = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblPaymentAmt = new System.Windows.Forms.Label();
		this.lblPayment = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtPaymentAmt = new System.Windows.Forms.TextBox();
		this.txtPaymentNo = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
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
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerAccountOpeningToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TabCustomerPayment.SuspendLayout();
		this.TabPgCustomerPayment.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpChequeDtl.SuspendLayout();
		this.grpReceiptDtl.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerPayment.Controls.Add(this.TabPgCustomerPayment);
		System.Windows.Forms.TabControl tabCustomerPayment = this.TabCustomerPayment;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		tabCustomerPayment.Location = location;
		System.Windows.Forms.TabControl tabCustomerPayment2 = this.TabCustomerPayment;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerPayment2.Margin = margin;
		this.TabCustomerPayment.Name = "TabCustomerPayment";
		System.Windows.Forms.TabControl tabCustomerPayment3 = this.TabCustomerPayment;
		location = new System.Drawing.Point(0, 0);
		tabCustomerPayment3.Padding = location;
		this.TabCustomerPayment.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerPayment4 = this.TabCustomerPayment;
		System.Drawing.Size size = new System.Drawing.Size(1028, 554);
		tabCustomerPayment4.Size = size;
		this.TabCustomerPayment.TabIndex = 0;
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox2);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerPayment = this.TabPgCustomerPayment;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerPayment.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerPayment2 = this.TabPgCustomerPayment;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerPayment2.Margin = margin;
		this.TabPgCustomerPayment.Name = "TabPgCustomerPayment";
		System.Windows.Forms.TabPage tabPgCustomerPayment3 = this.TabPgCustomerPayment;
		size = new System.Drawing.Size(1020, 528);
		tabPgCustomerPayment3.Size = size;
		this.TabPgCustomerPayment.TabIndex = 0;
		this.TabPgCustomerPayment.Text = "Customer Payment";
		this.TabPgCustomerPayment.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 281);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 236);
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
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.cboPaymentType);
		this.GroupBox1.Controls.Add(this.ddlCreditCard);
		this.GroupBox1.Controls.Add(this.dtpPaymentDate);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox1.Controls.Add(this.txtCustomerName);
		this.GroupBox1.Controls.Add(this.lblPaymentType);
		this.GroupBox1.Controls.Add(this.grpChequeDtl);
		this.GroupBox1.Controls.Add(this.lblPaymentDate);
		this.GroupBox1.Controls.Add(this.txtCreditLimit);
		this.GroupBox1.Controls.Add(this.lblCreditLimit);
		this.GroupBox1.Controls.Add(this.grpReceiptDtl);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblPaymentAmt);
		this.GroupBox1.Controls.Add(this.lblPayment);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtPaymentAmt);
		this.GroupBox1.Controls.Add(this.txtPaymentNo);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 234);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.btnPaymDetails);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(107, 164);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(172, 63);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 17;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnPaymDetails;
		location = new System.Drawing.Point(18, 17);
		button.Location = location;
		this.btnPaymDetails.Name = "btnPaymDetails";
		System.Windows.Forms.Button button2 = this.btnPaymDetails;
		size = new System.Drawing.Size(132, 34);
		button2.Size = size;
		this.btnPaymDetails.TabIndex = 1;
		this.btnPaymDetails.Text = "Multi Payments";
		this.btnPaymDetails.UseVisualStyleBackColor = true;
		this.cboPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPaymentType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboPaymentType;
		location = new System.Drawing.Point(107, 116);
		comboBox.Location = location;
		this.cboPaymentType.Name = "cboPaymentType";
		System.Windows.Forms.ComboBox comboBox2 = this.cboPaymentType;
		size = new System.Drawing.Size(88, 21);
		comboBox2.Size = size;
		this.cboPaymentType.TabIndex = 9;
		this.cboPaymentType.Tag = "IsRequired";
		this.ddlCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCreditCard.Enabled = false;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlCreditCard;
		location = new System.Drawing.Point(198, 116);
		comboBox3.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlCreditCard;
		size = new System.Drawing.Size(82, 21);
		comboBox4.Size = size;
		this.ddlCreditCard.TabIndex = 10;
		this.dtpPaymentDate.CustomFormat = "dd/MM/yyyy";
		this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpPaymentDate;
		location = new System.Drawing.Point(107, 89);
		dateTimePicker.Location = location;
		this.dtpPaymentDate.Name = "dtpPaymentDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpPaymentDate;
		size = new System.Drawing.Size(173, 20);
		dateTimePicker2.Size = size;
		this.dtpPaymentDate.TabIndex = 7;
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj2.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(107, 12);
		obj3.Location = location;
		this.UiCtrlCustomerCode.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.Mobile_Network = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		this.UiCtrlCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = true;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(192, 20);
		obj4.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 1;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		System.Windows.Forms.TextBox textBox = this.txtCustomerName;
		location = new System.Drawing.Point(303, 12);
		textBox.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtCustomerName;
		size = new System.Drawing.Size(165, 20);
		textBox2.Size = size;
		this.txtCustomerName.TabIndex = 14;
		this.txtCustomerName.TabStop = false;
		this.txtCustomerName.Tag = "";
		System.Windows.Forms.Label label = this.lblPaymentType;
		location = new System.Drawing.Point(9, 119);
		label.Location = location;
		this.lblPaymentType.Name = "lblPaymentType";
		System.Windows.Forms.Label label2 = this.lblPaymentType;
		size = new System.Drawing.Size(91, 15);
		label2.Size = size;
		this.lblPaymentType.TabIndex = 8;
		this.lblPaymentType.Text = "Payment Type";
		this.grpChequeDtl.Controls.Add(this.txtChequeNumber);
		this.grpChequeDtl.Controls.Add(this.lblNumber);
		this.grpChequeDtl.Controls.Add(this.txtBankName);
		this.grpChequeDtl.Controls.Add(this.lblBankName);
		System.Windows.Forms.GroupBox groupBox7 = this.grpChequeDtl;
		location = new System.Drawing.Point(5, 164);
		groupBox7.Location = location;
		this.grpChequeDtl.Name = "grpChequeDtl";
		System.Windows.Forms.GroupBox groupBox8 = this.grpChequeDtl;
		size = new System.Drawing.Size(281, 63);
		groupBox8.Size = size;
		this.grpChequeDtl.TabIndex = 13;
		this.grpChequeDtl.TabStop = false;
		this.grpChequeDtl.Text = "Cheque Detail";
		System.Windows.Forms.TextBox textBox3 = this.txtChequeNumber;
		location = new System.Drawing.Point(101, 39);
		textBox3.Location = location;
		this.txtChequeNumber.MaxLength = 25;
		this.txtChequeNumber.Name = "txtChequeNumber";
		System.Windows.Forms.TextBox textBox4 = this.txtChequeNumber;
		size = new System.Drawing.Size(173, 20);
		textBox4.Size = size;
		this.txtChequeNumber.TabIndex = 3;
		this.txtChequeNumber.Tag = "";
		this.txtChequeNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label3 = this.lblNumber;
		location = new System.Drawing.Point(9, 41);
		label3.Location = location;
		this.lblNumber.Name = "lblNumber";
		System.Windows.Forms.Label label4 = this.lblNumber;
		size = new System.Drawing.Size(82, 16);
		label4.Size = size;
		this.lblNumber.TabIndex = 2;
		this.lblNumber.Text = "Number";
		System.Windows.Forms.TextBox textBox5 = this.txtBankName;
		location = new System.Drawing.Point(101, 15);
		textBox5.Location = location;
		this.txtBankName.MaxLength = 25;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox6 = this.txtBankName;
		size = new System.Drawing.Size(173, 20);
		textBox6.Size = size;
		this.txtBankName.TabIndex = 1;
		this.txtBankName.Tag = "";
		System.Windows.Forms.Label label5 = this.lblBankName;
		location = new System.Drawing.Point(9, 17);
		label5.Location = location;
		this.lblBankName.Name = "lblBankName";
		System.Windows.Forms.Label label6 = this.lblBankName;
		size = new System.Drawing.Size(82, 16);
		label6.Size = size;
		this.lblBankName.TabIndex = 0;
		this.lblBankName.Text = "Bank Name";
		System.Windows.Forms.Label label7 = this.lblPaymentDate;
		location = new System.Drawing.Point(9, 93);
		label7.Location = location;
		this.lblPaymentDate.Name = "lblPaymentDate";
		System.Windows.Forms.Label label8 = this.lblPaymentDate;
		size = new System.Drawing.Size(93, 15);
		label8.Size = size;
		this.lblPaymentDate.TabIndex = 6;
		this.lblPaymentDate.Text = "Payment Date";
		System.Windows.Forms.TextBox textBox7 = this.txtCreditLimit;
		location = new System.Drawing.Point(107, 143);
		textBox7.Location = location;
		this.txtCreditLimit.MaxLength = 50;
		this.txtCreditLimit.Name = "txtCreditLimit";
		this.txtCreditLimit.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCreditLimit;
		size = new System.Drawing.Size(173, 20);
		textBox8.Size = size;
		this.txtCreditLimit.TabIndex = 12;
		this.txtCreditLimit.TabStop = false;
		this.txtCreditLimit.Tag = "";
		this.txtCreditLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.lblCreditLimit;
		location = new System.Drawing.Point(10, 145);
		label9.Location = location;
		this.lblCreditLimit.Name = "lblCreditLimit";
		System.Windows.Forms.Label label10 = this.lblCreditLimit;
		size = new System.Drawing.Size(87, 15);
		label10.Size = size;
		this.lblCreditLimit.TabIndex = 11;
		this.lblCreditLimit.Text = "Credit Limit";
		this.grpReceiptDtl.Controls.Add(this.txtBalancePayable);
		this.grpReceiptDtl.Controls.Add(this.lblBalanceReceivable);
		this.grpReceiptDtl.Controls.Add(this.txtPaidAmt);
		this.grpReceiptDtl.Controls.Add(this.lblPaidAmt);
		this.grpReceiptDtl.Controls.Add(this.txtReceivedAmt);
		this.grpReceiptDtl.Controls.Add(this.lblReceivedAmt);
		this.grpReceiptDtl.Controls.Add(this.txtTotalPurchase);
		this.grpReceiptDtl.Controls.Add(this.lblTotalPurchase);
		this.grpReceiptDtl.Controls.Add(this.txtOpeningBalance);
		this.grpReceiptDtl.Controls.Add(this.lblOpeningBalance);
		System.Windows.Forms.GroupBox groupBox9 = this.grpReceiptDtl;
		location = new System.Drawing.Point(475, 9);
		groupBox9.Location = location;
		this.grpReceiptDtl.Name = "grpReceiptDtl";
		System.Windows.Forms.GroupBox groupBox10 = this.grpReceiptDtl;
		size = new System.Drawing.Size(355, 149);
		groupBox10.Size = size;
		this.grpReceiptDtl.TabIndex = 0;
		this.grpReceiptDtl.TabStop = false;
		this.grpReceiptDtl.Text = "Payment Detail";
		System.Windows.Forms.TextBox textBox9 = this.txtBalancePayable;
		location = new System.Drawing.Point(127, 119);
		textBox9.Location = location;
		this.txtBalancePayable.MaxLength = 50;
		this.txtBalancePayable.Name = "txtBalancePayable";
		this.txtBalancePayable.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtBalancePayable;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtBalancePayable.TabIndex = 12;
		this.txtBalancePayable.TabStop = false;
		this.txtBalancePayable.Tag = "";
		this.txtBalancePayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label11 = this.lblBalanceReceivable;
		location = new System.Drawing.Point(9, 121);
		label11.Location = location;
		this.lblBalanceReceivable.Name = "lblBalanceReceivable";
		System.Windows.Forms.Label label12 = this.lblBalanceReceivable;
		size = new System.Drawing.Size(104, 16);
		label12.Size = size;
		this.lblBalanceReceivable.TabIndex = 11;
		this.lblBalanceReceivable.Text = "Balance Payable";
		System.Windows.Forms.TextBox textBox11 = this.txtPaidAmt;
		location = new System.Drawing.Point(127, 94);
		textBox11.Location = location;
		this.txtPaidAmt.MaxLength = 50;
		this.txtPaidAmt.Name = "txtPaidAmt";
		this.txtPaidAmt.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtPaidAmt;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtPaidAmt.TabIndex = 10;
		this.txtPaidAmt.TabStop = false;
		this.txtPaidAmt.Tag = "";
		this.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label13 = this.lblPaidAmt;
		location = new System.Drawing.Point(9, 96);
		label13.Location = location;
		this.lblPaidAmt.Name = "lblPaidAmt";
		System.Windows.Forms.Label label14 = this.lblPaidAmt;
		size = new System.Drawing.Size(104, 16);
		label14.Size = size;
		this.lblPaidAmt.TabIndex = 9;
		this.lblPaidAmt.Text = "Paid Amount";
		System.Windows.Forms.TextBox textBox13 = this.txtReceivedAmt;
		location = new System.Drawing.Point(127, 69);
		textBox13.Location = location;
		this.txtReceivedAmt.MaxLength = 50;
		this.txtReceivedAmt.Name = "txtReceivedAmt";
		this.txtReceivedAmt.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtReceivedAmt;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtReceivedAmt.TabIndex = 8;
		this.txtReceivedAmt.TabStop = false;
		this.txtReceivedAmt.Tag = "";
		this.txtReceivedAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label15 = this.lblReceivedAmt;
		location = new System.Drawing.Point(9, 71);
		label15.Location = location;
		this.lblReceivedAmt.Name = "lblReceivedAmt";
		System.Windows.Forms.Label label16 = this.lblReceivedAmt;
		size = new System.Drawing.Size(104, 16);
		label16.Size = size;
		this.lblReceivedAmt.TabIndex = 7;
		this.lblReceivedAmt.Text = "Received Amount";
		System.Windows.Forms.TextBox textBox15 = this.txtTotalPurchase;
		location = new System.Drawing.Point(127, 44);
		textBox15.Location = location;
		this.txtTotalPurchase.MaxLength = 50;
		this.txtTotalPurchase.Name = "txtTotalPurchase";
		this.txtTotalPurchase.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtTotalPurchase;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtTotalPurchase.TabIndex = 6;
		this.txtTotalPurchase.TabStop = false;
		this.txtTotalPurchase.Tag = "";
		this.txtTotalPurchase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label17 = this.lblTotalPurchase;
		location = new System.Drawing.Point(9, 46);
		label17.Location = location;
		this.lblTotalPurchase.Name = "lblTotalPurchase";
		System.Windows.Forms.Label label18 = this.lblTotalPurchase;
		size = new System.Drawing.Size(104, 16);
		label18.Size = size;
		this.lblTotalPurchase.TabIndex = 5;
		this.lblTotalPurchase.Text = "Total Purchase";
		System.Windows.Forms.TextBox textBox17 = this.txtOpeningBalance;
		location = new System.Drawing.Point(127, 19);
		textBox17.Location = location;
		this.txtOpeningBalance.MaxLength = 50;
		this.txtOpeningBalance.Name = "txtOpeningBalance";
		this.txtOpeningBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtOpeningBalance;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtOpeningBalance.TabIndex = 4;
		this.txtOpeningBalance.TabStop = false;
		this.txtOpeningBalance.Tag = "";
		this.txtOpeningBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label19 = this.lblOpeningBalance;
		location = new System.Drawing.Point(9, 21);
		label19.Location = location;
		this.lblOpeningBalance.Name = "lblOpeningBalance";
		System.Windows.Forms.Label label20 = this.lblOpeningBalance;
		size = new System.Drawing.Size(104, 16);
		label20.Size = size;
		this.lblOpeningBalance.TabIndex = 3;
		this.lblOpeningBalance.Text = "Opening Balance";
		System.Windows.Forms.Label label21 = this.lblComments;
		location = new System.Drawing.Point(484, 167);
		label21.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label22 = this.lblComments;
		size = new System.Drawing.Size(72, 15);
		label22.Size = size;
		this.lblComments.TabIndex = 15;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label23 = this.lblPaymentAmt;
		location = new System.Drawing.Point(9, 67);
		label23.Location = location;
		this.lblPaymentAmt.Name = "lblPaymentAmt";
		System.Windows.Forms.Label label24 = this.lblPaymentAmt;
		size = new System.Drawing.Size(97, 15);
		label24.Size = size;
		this.lblPaymentAmt.TabIndex = 4;
		this.lblPaymentAmt.Text = "Payment Amount";
		System.Windows.Forms.Label label25 = this.lblPayment;
		location = new System.Drawing.Point(9, 41);
		label25.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label26 = this.lblPayment;
		size = new System.Drawing.Size(91, 15);
		label26.Size = size;
		this.lblPayment.TabIndex = 2;
		this.lblPayment.Text = "Payment No";
		System.Windows.Forms.TextBox textBox19 = this.txtComments;
		location = new System.Drawing.Point(602, 164);
		textBox19.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox20 = this.txtComments;
		size = new System.Drawing.Size(212, 63);
		textBox20.Size = size;
		this.txtComments.TabIndex = 16;
		System.Windows.Forms.TextBox textBox21 = this.txtPaymentAmt;
		location = new System.Drawing.Point(107, 64);
		textBox21.Location = location;
		this.txtPaymentAmt.MaxLength = 9;
		this.txtPaymentAmt.Name = "txtPaymentAmt";
		System.Windows.Forms.TextBox textBox22 = this.txtPaymentAmt;
		size = new System.Drawing.Size(173, 20);
		textBox22.Size = size;
		this.txtPaymentAmt.TabIndex = 5;
		this.txtPaymentAmt.Tag = "IsRequired";
		this.txtPaymentAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox23 = this.txtPaymentNo;
		location = new System.Drawing.Point(107, 38);
		textBox23.Location = location;
		this.txtPaymentNo.MaxLength = 15;
		this.txtPaymentNo.Name = "txtPaymentNo";
		System.Windows.Forms.TextBox textBox24 = this.txtPaymentNo;
		size = new System.Drawing.Size(173, 20);
		textBox24.Size = size;
		this.txtPaymentNo.TabIndex = 3;
		this.txtPaymentNo.Tag = "IsRequired";
		this.txtPaymentNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label27 = this.lblName;
		location = new System.Drawing.Point(9, 15);
		label27.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label28 = this.lblName;
		size = new System.Drawing.Size(91, 15);
		label28.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Customer";
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnPrint);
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
		size = new System.Drawing.Size(1026, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(911, 0);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 2;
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
		this.btnPrevious.TabStop = false;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 4;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(681, 0);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 58;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnCustomerDefinition, this.btnCustomerAccountOpeningToolStripMenuItem });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerDefinition.Name = "btnCustomerDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerDefinition;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerDefinition.Text = "Customer Definition";
		this.btnCustomerAccountOpeningToolStripMenuItem.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerAccountOpeningToolStripMenuItem.Name = "btnCustomerAccountOpeningToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnCustomerAccountOpeningToolStripMenuItem;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem2.Size = size;
		this.btnCustomerAccountOpeningToolStripMenuItem.Text = "Customer Account Opening";
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerPayment);
		this.KeyPreview = true;
		this.Name = "frmCustomerPayment";
		this.Text = "Customer Payment";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerPayment.ResumeLayout(false);
		this.TabPgCustomerPayment.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.grpChequeDtl.ResumeLayout(false);
		this.grpChequeDtl.PerformLayout();
		this.grpReceiptDtl.ResumeLayout(false);
		this.grpReceiptDtl.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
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
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[0].Width = 30;
			grdAllRecords.RootTable.Columns[1].Width = 160;
			grdAllRecords.RootTable.Columns[2].Width = 140;
			grdAllRecords.RootTable.Columns[3].Width = 170;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[5].Width = 100;
			grdAllRecords.RootTable.Columns[7].Width = 110;
			grdAllRecords.RootTable.Columns[8].Width = 450;
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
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
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new CustomerPaymentDAL().Deleted(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-CP-002;SMS-CP-005", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PaymentType?=" + cboPaymentType.Text + ";?Amount?=" + txtPaymentAmt.Text.Trim() + ";?CustomerName?=" + txtCustomerName.Text.Trim() + "", Conversions.ToInteger(UiCtrlCustomerCode.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode.Text);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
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
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex4;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
			ddlCreditCard.DisplayMember = "Credit Card Name";
			ddlCreditCard.ValueMember = "Credit Card ID";
			ddlCreditCard.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetPaymentTypeList.ToString()], "");
			cboPaymentType.ValueMember = "Payment Type ID";
			cboPaymentType.DisplayMember = "Payment Type Name";
			cboPaymentType.DataSource = filterDataFromDataTable2;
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
			mobjModel = new CustomerPayment();
			CustomerPayment customerPayment = mobjModel;
			customerPayment.CustomerPaymentID = intPKID;
			customerPayment.Customer.MemberID = UiCtrlCustomerCode.CustomerID;
			customerPayment.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerPayment.PaymentNO = funFilterReserveText(txtPaymentNo.Text);
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			customerPayment.TransactionDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			customerPayment.Amount = Conversions.ToDouble(txtPaymentAmt.Text);
			customerPayment.BankName = funFilterReserveText(txtBankName.Text);
			customerPayment.ChequeNo = funFilterReserveText(txtChequeNumber.Text);
			customerPayment.PaymentTypeID = Conversions.ToInteger(cboPaymentType.SelectedValue);
			customerPayment.CreditLimit = Conversions.ToLong(txtCreditLimit.Text);
			customerPayment.Comments = funFilterReserveText(txtComments.Text);
			customerPayment.PostCode = ModUtlVariables.gObjUserInfo.POSCode;
			customerPayment.MemberShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				customerPayment.ActivityLog.ShopID = -1;
			}
			else
			{
				customerPayment.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			customerPayment.ActivityLog.ScreenTitle = TabPgCustomerPayment.Text;
			customerPayment.ActivityLog.LogGroup = "Shop Activities";
			customerPayment.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerPayment.CreditCard.CreditCardID = Conversions.ToInteger(ddlCreditCard.SelectedValue);
			customerPayment.CashAmount = cashAmt;
			if (dtTenderPaymentDetails != null)
			{
				foreach (DataRow row in dtTenderPaymentDetails.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[2])), 0, RuntimeHelpers.GetObjectValue(row[2])), 0, TextCompare: false))
					{
						TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
						TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
						tenderPaymentDetails2.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[0]));
						tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[2]));
						tenderPaymentDetails2.RefNo = Convert.ToString(RuntimeHelpers.GetObjectValue(row[3]));
						tenderPaymentDetails2.CardNo = row["CardNo"].ToString();
						tenderPaymentDetails2.CardHolderName = row["CardHolderName"].ToString();
						tenderPaymentDetails2 = null;
						customerPayment.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
			}
			customerPayment = null;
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
			DataTable all = new CustomerPaymentDAL().GetAll(UiCtrlCustomerCode.CustomerID, UiCtrlCustomerCode.SelectedCustomerShopID);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddEmployeeTypeListToHashTable();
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
		bool flag = false;
		CommonDAL commonDAL = new CommonDAL();
		bool check = true;
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = ((intPKID == 0) ? Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")) : Conversions.ToDate(Strings.Format(DBTransDate, "dd/MMM/yyyy hh:mm:ss tt")));
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					UiCtrlCustomerCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPaymentNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtPaymentNo.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpPaymentDate.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					dtpPaymentDate.Focus();
				}
				else
				{
					if (!Versioned.IsNumeric(txtPaymentAmt.Text))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtPaymentAmt.Focus();
						return false;
					}
					if (Conversions.ToInteger(txtPaymentAmt.Text) < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtPaymentAmt.Focus();
						return false;
					}
					if (cboPaymentType.SelectedIndex < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						cboPaymentType.Focus();
						return false;
					}
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboPaymentType.SelectedValue, 2, TextCompare: false), ddlCreditCard.SelectedIndex < 1)))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCreditCardValidation"));
						ddlCreditCard.Focus();
						return false;
					}
				}
				FillModel();
				if (Mode != global::Utility.Utility.EnumDataMode.New || commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
				{
					check = true;
					if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
					{
					}
					serverDateTime = CBOCollectionDAL.GetServerDateTime();
					serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
					if (!commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
					{
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				check = false;
				FillModel();
				new CustomerPaymentDAL().IsValidateForUpdateDelete(mobjModel, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Value), check);
				if (!commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
			}
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				new CustomerPaymentDAL().IsValidateForSave(mobjModel, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				new CustomerPaymentDAL().IsValidateForUpdateDelete(mobjModel, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Value), check);
				break;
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			SecurityUser securityUser = new SecurityUser();
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
			{
				if ((securityUser.GroupInfo.GroupType == 2 && securityUser.GroupInfo.GroupType == 1) ? true : false)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			intPKID = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
			{
				UiCtrlCustomerCode.Text = string.Empty;
				txtOpeningBalance.Text = Conversions.ToString(0);
				txtTotalPurchase.Text = Conversions.ToString(0);
				txtPaidAmt.Text = Conversions.ToString(0);
				txtBalancePayable.Text = Conversions.ToString(0);
				txtCustomerName.Text = string.Empty;
				txtCreditLimit.Text = Conversions.ToString(0);
				txtReceivedAmt.Text = Conversions.ToString(0);
			}
			txtPaymentNo.Text = string.Empty;
			dtpPaymentDate.Text = string.Empty;
			txtBankName.Text = string.Empty;
			txtChequeNumber.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtPaymentAmt.Text = Conversions.ToString(0);
			dtpPaymentDate.Text = string.Empty;
			txtPaymentNo.Text = Conversions.ToString(CommonDAL.GetLastPaymentNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			cboPaymentType.SelectedIndex = 0;
			dtpPaymentDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtTenderPaymentDetails = null;
			isMultiPaymentSaveClick = false;
			cashAmt = 0.0;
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new CustomerPaymentDAL().Add(mobjModel))
				{
					try
					{
						objdall.SendSMS("SMS-CP-001;SMS-CP-004", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PaymentType?=" + cboPaymentType.Text + ";?Amount?=" + txtPaymentAmt.Text.Trim() + ";?CustomerName?=" + txtCustomerName.Text.Trim() + "", Conversions.ToInteger(UiCtrlCustomerCode.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode.Text);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					GetAllRecords();
					grdAllRecords_SelectionChanged(null, null);
					btnSave_Click(btnNew, null);
					UiCtrlCustomerCode_GetCustomer(null);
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex4;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			}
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new CustomerPaymentDAL().Update(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-CP-003;SMS-CP-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PaymentType?=" + cboPaymentType.Text + ";?Amount?=" + txtPaymentAmt.Text.Trim() + ";?CustomerName?=" + txtCustomerName.Text.Trim() + "", Conversions.ToInteger(UiCtrlCustomerCode.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode.Text);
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.CustomerPaymentID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
						UiCtrlCustomerCode_GetCustomer(null);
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
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex4;
					}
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "", 1, -1, CompareMethod.Text);
	}

	private void frmCustomerPayment_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCustomerPayment_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerPayment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmCustomerPayment.ToString());
			FillCombos();
			UiCtrlCustomerCode.ShowTerminatedCustomers = false;
			UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerPayment_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				grdAllRecords_SelectionChanged(null, null);
				txtPaymentAmt.Focus();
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
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				return;
			}
			intPKID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
			UiCtrlCustomerCode.CustomerID = Conversions.ToInteger(grdAllRecords.GetValue(11).ToString());
			UiCtrlCustomerCode.CustomerName = grdAllRecords.GetValue(9).ToString();
			UiCtrlCustomerCode.Text = grdAllRecords.GetValue(12).ToString();
			txtPaymentNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
			txtPaymentAmt.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(3).ToString()))));
			txtCreditLimit.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(13).ToString()))));
			dtpPaymentDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
			DBTransDate = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
			txtBankName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
			txtChequeNumber.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
			cboPaymentType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), 0, grdAllRecords.GetValue(6).ToString()));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Credit Card", TextCompare: false) == 0)
			{
				ddlCreditCard.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString(), "", TextCompare: false) == 0), 0, grdAllRecords.GetValue(14).ToString()));
			}
			else
			{
				ddlCreditCard.SelectedIndex = 0;
			}
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
			txtCustomerName.Text = UiCtrlCustomerCode.CustomerName;
			VarClosingDate = new CustomerPaymentDAL().GetLastClosing(UiCtrlCustomerCode.CustomerID);
			double closingBalance = new CustomerPaymentDAL().GetClosingBalance(UiCtrlCustomerCode.CustomerID, VarClosingDate);
			txtOpeningBalance.Text = Conversions.ToString(closingBalance);
			CustomerPayment ObjModalPayment = new CustomerPayment();
			CustomerPayment customerPayment = ObjModalPayment;
			customerPayment.CustomerPaymentID = intPKID;
			customerPayment.Customer.MemberID = UiCtrlCustomerCode.CustomerID;
			customerPayment.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerPayment.PaymentNO = txtPaymentNo.Text;
			customerPayment.TransactionDate = VarClosingDate;
			customerPayment.PaymentTypeID = Conversions.ToInteger(cboPaymentType.SelectedValue);
			customerPayment.MemberShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
			customerPayment = null;
			if (new CustomerPaymentDAL().CalculateSalesAgainstCustomer(ref ObjModalPayment))
			{
				txtPaidAmt.Text = Conversions.ToString(ObjModalPayment.PaidAmount);
				txtReceivedAmt.Text = Conversions.ToString(ObjModalPayment.ReceiveAmount);
				txtTotalPurchase.Text = Conversions.ToString(ObjModalPayment.SaleAmount);
				double num = ObjModalPayment.ReceiveAmount - ObjModalPayment.PaidAmount - (Math.Round(Conversion.Val(txtOpeningBalance.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) + ObjModalPayment.SaleAmount);
				txtBalancePayable.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			dtTenderPaymentDetails = (DataTable)new CustomerPaymentDAL().GetMultiPaymentDetail(UiCtrlCustomerCode.CustomerID, intPKID);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), TextCompare: false) != 0)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			if (txtComments.Text.Contains("- AdvanceOrder -"))
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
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
			CustomerPayment ObjModalPayment = null;
		}
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
	}

	private void frmCustomerPayment_KeyDown(object sender, KeyEventArgs e)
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
					grdAllRecords_SelectionChanged(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Payment");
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

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			if (UiCtrlCustomerCode.CustomerID > 0)
			{
				txtCustomerName.Text = UiCtrlCustomerCode.CustomerName;
			}
			else
			{
				txtCustomerName.Text = "";
			}
			if (UiCtrlCustomerCode.Text.Length >= 1)
			{
				string[] array = Strings.Split(UiCtrlCustomerCode.Text, "-", -1, CompareMethod.Text);
				string text = array[0];
				GetAllRecords();
				txtPaymentNo.Text = string.Empty;
				txtPaymentAmt.Text = string.Empty;
				txtComments.Text = string.Empty;
				long customerCreditLimit = UiCtrlCustomerCode.CustomerCreditLimit;
				VarClosingDate = new CustomerPaymentDAL().GetLastClosing(UiCtrlCustomerCode.CustomerID, UiCtrlCustomerCode.SelectedCustomerShopID);
				if (DateTime.Compare(VarClosingDate, DateAndTime.Now.Date.AddYears(-100)) < 0)
				{
					VarClosingDate = Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"));
				}
				double closingBalance = new CustomerReceiptDAL().GetClosingBalance(UiCtrlCustomerCode.CustomerID, VarClosingDate, UiCtrlCustomerCode.SelectedCustomerShopID);
				txtCreditLimit.Text = Conversions.ToString(customerCreditLimit);
				txtOpeningBalance.Text = Conversions.ToString(closingBalance);
				CustomerPayment ObjModalPayment = new CustomerPayment();
				CustomerPayment customerPayment = ObjModalPayment;
				customerPayment.CustomerPaymentID = 0;
				customerPayment.Customer.MemberID = UiCtrlCustomerCode.CustomerID;
				customerPayment.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerPayment.PaymentNO = txtPaymentNo.Text;
				customerPayment.TransactionDate = VarClosingDate;
				customerPayment.PaymentTypeID = Conversions.ToInteger(cboPaymentType.SelectedValue);
				customerPayment.MemberShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				customerPayment = null;
				if (new CustomerPaymentDAL().CalculateSalesAgainstCustomer(ref ObjModalPayment))
				{
					txtPaidAmt.Text = Conversions.ToString(ObjModalPayment.PaidAmount);
					txtReceivedAmt.Text = Conversions.ToString(ObjModalPayment.ReceiveAmount);
					txtTotalPurchase.Text = Conversions.ToString(ObjModalPayment.SaleAmount);
					double num = ObjModalPayment.ReceiveAmount - ObjModalPayment.PaidAmount - (Math.Round(Conversion.Val(txtOpeningBalance.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) + ObjModalPayment.SaleAmount);
					txtBalancePayable.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					dtpPaymentDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime());
				}
				btnSave_Click(btnNew, null);
			}
			else
			{
				ReSetControls("Clear");
				grdAllRecords.DataSource = null;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
			CustomerPayment ObjModalPayment = null;
		}
	}

	private void cboPaymentType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboPaymentType.SelectedIndex >= 0)
			{
				ddlCreditCard.SelectedIndex = 0;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Cash", TextCompare: false) == 0)
			{
				grpChequeDtl.Visible = false;
				ddlCreditCard.Enabled = false;
				GroupBox3.Visible = false;
				txtPaymentAmt.Enabled = true;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Multi Payments", TextCompare: false) == 0)
			{
				GroupBox3.Visible = true;
				txtPaymentAmt.Enabled = false;
				grpChequeDtl.Visible = false;
				ddlCreditCard.Enabled = false;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Bank Transfer", TextCompare: false) == 0)
			{
				grpChequeDtl.Visible = true;
				GroupBox3.Visible = false;
				txtPaymentAmt.Enabled = true;
				return;
			}
			grpChequeDtl.Visible = false;
			GroupBox3.Visible = false;
			txtPaymentAmt.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Credit Card", TextCompare: false) == 0)
			{
				grpChequeDtl.Text = "Credit Card Detail";
				ddlCreditCard.Enabled = true;
			}
			else
			{
				grpChequeDtl.Text = "Cheque Detail";
				ddlCreditCard.Enabled = false;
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("There is no record in the grid");
				return;
			}
			AddreportParameters();
			FunAddReportCriteria();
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

	public object AddreportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Customer Reports\\rptCustomerCashpayments.rpt");
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@member_id", grdAllRecords.GetRow().Cells[11].Text);
			hashtable.Add("@shop_id", grdAllRecords.GetRow().Cells[10].Text);
			hashtable.Add("@date", VarClosingDate.ToString("yyyy-MM-dd"));
			hashtable.Add("@receipt_no", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(1)));
			hashtable.Add("@Shop_id", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10)));
			hashtable.Add("Payable", txtBalancePayable.Text);
			hashtable.Add("blnAmountVal", global::Utility.Utility.gintAmountRound);
			hashtable.Add("@Transaction_type", "CustPayment");
			hashtable.Add("@cust_name", grdAllRecords.GetRow().Cells[9].Text);
			global::Utility.Utility.gReportDataTable = ObjReportDataTable;
			hashtable.Add("DataTable", global::Utility.Utility.gReportDataTable);
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			object result = default(object);
			return result;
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
		string result = default(string);
		return result;
	}

	private void UiCtrlCustomerCode_Load(object sender, EventArgs e)
	{
	}

	private void btnPaymDetails_Click(object sender, EventArgs e)
	{
		try
		{
			CallPaymentDistribution();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void CallPaymentDistribution()
	{
		frmPaymetOptions frmPaymetOptions2 = new frmPaymetOptions();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmPaymetOptions2, MyProject.Forms.frmPaymetOptions.Name);
		frmPaymetOptions2.formLoadName = "CustomerPayment";
		frmPaymetOptions2.ShowDialog();
		if (frmPaymetOptions2.DialogResult != DialogResult.Cancel)
		{
			cashAmt = Conversions.ToDouble(frmPaymetOptions2.txtCashPayment.Text);
			txtPaymentAmt.Text = frmPaymetOptions2.TextBox1.Text;
			frmPaymetOptions2.formLoadName = " ";
		}
	}

	private void btnCustomerDefinition_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCustomerInfo);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerAccountOpeningToolStripMenuItem_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCustomerAccountClosing);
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
