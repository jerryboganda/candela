using System;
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
public class frmSalespersonPayment : Form, IGeneral
{
	private enum EnumGridSalespersonReceipt
	{
		CustomerReceiptID,
		ReceiptNo,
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
		CreditCardID,
		CreditCard,
		CashAmount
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

	[AccessedThroughProperty("TabCustomerReceipt")]
	private TabControl _TabCustomerReceipt;

	[AccessedThroughProperty("TabPgCustomerReceipt")]
	private TabPage _TabPgCustomerReceipt;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblReceiptAmt")]
	private Label _lblReceiptAmt;

	[AccessedThroughProperty("lblReceiptNo")]
	private Label _lblReceiptNo;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtReceiptAmt")]
	private TextBox _txtReceiptAmt;

	[AccessedThroughProperty("txtReceiptNo")]
	private TextBox _txtReceiptNo;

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

	[AccessedThroughProperty("grpReceiptDtl")]
	private GroupBox _grpReceiptDtl;

	[AccessedThroughProperty("txtBalanceReceivable")]
	private TextBox _txtBalanceReceivable;

	[AccessedThroughProperty("lblBalanceReceivable")]
	private Label _lblBalanceReceivable;

	[AccessedThroughProperty("txtReceivedAmt")]
	private TextBox _txtReceivedAmt;

	[AccessedThroughProperty("lblReceivedAmt")]
	private Label _lblReceivedAmt;

	[AccessedThroughProperty("txtTotalPurchase")]
	private TextBox _txtTotalPurchase;

	[AccessedThroughProperty("lblTotalPurchase")]
	private Label _lblTotalPurchase;

	[AccessedThroughProperty("lblReceiptDate")]
	private Label _lblReceiptDate;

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

	[AccessedThroughProperty("cboPaymentType")]
	private ComboBox _cboPaymentType;

	[AccessedThroughProperty("lblPaymentType")]
	private Label _lblPaymentType;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("dtpReceiptDate")]
	private DateTimePicker _dtpReceiptDate;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnPaymDetails")]
	private Button _btnPaymDetails;

	[AccessedThroughProperty("txtEmployeeCode")]
	private uiCtrlEmployeeCode _txtEmployeeCode;

	[AccessedThroughProperty("txtEmployeeName")]
	private TextBox _txtEmployeeName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnA11Report")]
	private ToolStripMenuItem _btnA11Report;

	public DataTable dtTenderPaymentDetails;

	public bool isMultiPaymentSaveClick;

	private double cashAmt;

	private NameValueCollection mobjControlList;

	private SalespersonPaymentModel mobjModel;

	private int intPKID;

	private double VarOpeningBalance;

	private DateTime VarClosingDate;

	private DateTime DBTransDate;

	private DataTable ObjReportDataTable;

	private SMSConfigurationDAL objdall;

	private string PaymentID;

	private string ResponseCode;

	private string ResponseMessage;

	private string ReferenceNum;

	internal virtual TabControl TabCustomerReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerReceipt = value;
		}
	}

	internal virtual TabPage TabPgCustomerReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerReceipt = value;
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

	internal virtual Label lblReceiptAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiptAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiptAmt = value;
		}
	}

	internal virtual Label lblReceiptNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiptNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiptNo = value;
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

	internal virtual TextBox txtReceiptAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceiptAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtReceiptAmt_Leave;
			KeyPressEventHandler value3 = txtReceiptAmt_KeyPress;
			if (_txtReceiptAmt != null)
			{
				_txtReceiptAmt.Leave -= value2;
				_txtReceiptAmt.KeyPress -= value3;
			}
			_txtReceiptAmt = value;
			if (_txtReceiptAmt != null)
			{
				_txtReceiptAmt.Leave += value2;
				_txtReceiptAmt.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtReceiptNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceiptNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReceiptNo = value;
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

	internal virtual TextBox txtBalanceReceivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalanceReceivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalanceReceivable = value;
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

	internal virtual Label lblReceiptDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiptDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiptDate = value;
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

	internal virtual DateTimePicker dtpReceiptDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReceiptDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReceiptDate = value;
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
			EventHandler value2 = ddlCreditCard_SelectedIndexChanged;
			if (_ddlCreditCard != null)
			{
				_ddlCreditCard.SelectedIndexChanged -= value2;
			}
			_ddlCreditCard = value;
			if (_ddlCreditCard != null)
			{
				_ddlCreditCard.SelectedIndexChanged += value2;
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

	internal virtual uiCtrlEmployeeCode txtEmployeeCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlEmployeeCode.Employee obj = txtEmployeeCode_GetEmployee;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee -= obj;
			}
			_txtEmployeeCode = value;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee += obj;
			}
		}
	}

	internal virtual TextBox txtEmployeeName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmployeeName = value;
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

	internal virtual ToolStripMenuItem btnA11Report
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnA11Report;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnA11Report_Click;
			if (_btnA11Report != null)
			{
				_btnA11Report.Click -= value2;
			}
			_btnA11Report = value;
			if (_btnA11Report != null)
			{
				_btnA11Report.Click += value2;
			}
		}
	}

	public frmSalespersonPayment()
	{
		base.FormClosing += frmSalespersonPayment_FormClosing;
		base.Leave += frmSalespersonPayment_Leave;
		base.Resize += frmSalespersonPayment_Resize;
		base.Load += frmSalespersonPayment_Load;
		base.Activated += frmSalespersonPayment_Activated;
		base.KeyDown += frmSalespersonPayment_KeyDown;
		__ENCAddToList(this);
		isMultiPaymentSaveClick = false;
		cashAmt = 0.0;
		objdall = new SMSConfigurationDAL();
		PaymentID = string.Empty;
		ResponseCode = string.Empty;
		ResponseMessage = string.Empty;
		ReferenceNum = string.Empty;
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
		this.TabCustomerReceipt = new System.Windows.Forms.TabControl();
		this.TabPgCustomerReceipt = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtEmployeeName = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnPaymDetails = new System.Windows.Forms.Button();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.dtpReceiptDate = new System.Windows.Forms.DateTimePicker();
		this.cboPaymentType = new System.Windows.Forms.ComboBox();
		this.lblPaymentType = new System.Windows.Forms.Label();
		this.grpChequeDtl = new System.Windows.Forms.GroupBox();
		this.txtChequeNumber = new System.Windows.Forms.TextBox();
		this.lblNumber = new System.Windows.Forms.Label();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.lblBankName = new System.Windows.Forms.Label();
		this.lblReceiptDate = new System.Windows.Forms.Label();
		this.grpReceiptDtl = new System.Windows.Forms.GroupBox();
		this.txtBalanceReceivable = new System.Windows.Forms.TextBox();
		this.lblBalanceReceivable = new System.Windows.Forms.Label();
		this.txtReceivedAmt = new System.Windows.Forms.TextBox();
		this.lblReceivedAmt = new System.Windows.Forms.Label();
		this.txtTotalPurchase = new System.Windows.Forms.TextBox();
		this.lblTotalPurchase = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblReceiptAmt = new System.Windows.Forms.Label();
		this.lblReceiptNo = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtReceiptAmt = new System.Windows.Forms.TextBox();
		this.txtReceiptNo = new System.Windows.Forms.TextBox();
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
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnA11Report = new System.Windows.Forms.ToolStripMenuItem();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.txtEmployeeCode = new Candela.uiCtrlEmployeeCode();
		this.TabCustomerReceipt.SuspendLayout();
		this.TabPgCustomerReceipt.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpChequeDtl.SuspendLayout();
		this.grpReceiptDtl.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerReceipt.Controls.Add(this.TabPgCustomerReceipt);
		System.Windows.Forms.TabControl tabCustomerReceipt = this.TabCustomerReceipt;
		System.Drawing.Point location = new System.Drawing.Point(2, 0);
		tabCustomerReceipt.Location = location;
		System.Windows.Forms.TabControl tabCustomerReceipt2 = this.TabCustomerReceipt;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerReceipt2.Margin = margin;
		this.TabCustomerReceipt.Name = "TabCustomerReceipt";
		System.Windows.Forms.TabControl tabCustomerReceipt3 = this.TabCustomerReceipt;
		location = new System.Drawing.Point(0, 0);
		tabCustomerReceipt3.Padding = location;
		this.TabCustomerReceipt.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerReceipt4 = this.TabCustomerReceipt;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabCustomerReceipt4.Size = size;
		this.TabCustomerReceipt.TabIndex = 0;
		this.TabPgCustomerReceipt.Controls.Add(this.GroupBox2);
		this.TabPgCustomerReceipt.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerReceipt = this.TabPgCustomerReceipt;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerReceipt.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerReceipt2 = this.TabPgCustomerReceipt;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerReceipt2.Margin = margin;
		this.TabPgCustomerReceipt.Name = "TabPgCustomerReceipt";
		System.Windows.Forms.TabPage tabPgCustomerReceipt3 = this.TabPgCustomerReceipt;
		size = new System.Drawing.Size(1020, 530);
		tabPgCustomerReceipt3.Size = size;
		this.TabPgCustomerReceipt.TabIndex = 0;
		this.TabPgCustomerReceipt.Text = "Salesperson Payment";
		this.TabPgCustomerReceipt.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 284);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 241);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtEmployeeName);
		this.GroupBox1.Controls.Add(this.txtEmployeeCode);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.ddlCreditCard);
		this.GroupBox1.Controls.Add(this.dtpReceiptDate);
		this.GroupBox1.Controls.Add(this.cboPaymentType);
		this.GroupBox1.Controls.Add(this.lblPaymentType);
		this.GroupBox1.Controls.Add(this.grpChequeDtl);
		this.GroupBox1.Controls.Add(this.lblReceiptDate);
		this.GroupBox1.Controls.Add(this.grpReceiptDtl);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblReceiptAmt);
		this.GroupBox1.Controls.Add(this.lblReceiptNo);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtReceiptAmt);
		this.GroupBox1.Controls.Add(this.txtReceiptNo);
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
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(10, 15);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(84, 15);
		label2.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "Salesperson";
		System.Windows.Forms.TextBox textBox = this.txtEmployeeName;
		location = new System.Drawing.Point(322, 12);
		textBox.Location = location;
		this.txtEmployeeName.MaxLength = 50;
		this.txtEmployeeName.Name = "txtEmployeeName";
		System.Windows.Forms.TextBox textBox2 = this.txtEmployeeName;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtEmployeeName.TabIndex = 18;
		this.txtEmployeeName.Tag = "ReadOnly";
		this.GroupBox3.Controls.Add(this.btnPaymDetails);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(97, 149);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(167, 64);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 16;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnPaymDetails;
		location = new System.Drawing.Point(15, 19);
		button.Location = location;
		this.btnPaymDetails.Name = "btnPaymDetails";
		System.Windows.Forms.Button button2 = this.btnPaymDetails;
		size = new System.Drawing.Size(139, 31);
		button2.Size = size;
		this.btnPaymDetails.TabIndex = 1;
		this.btnPaymDetails.Text = "Multi Payments";
		this.btnPaymDetails.UseVisualStyleBackColor = true;
		this.ddlCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCreditCard.Enabled = false;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCreditCard;
		location = new System.Drawing.Point(204, 115);
		comboBox.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCreditCard;
		size = new System.Drawing.Size(105, 21);
		comboBox2.Size = size;
		this.ddlCreditCard.TabIndex = 10;
		this.dtpReceiptDate.CustomFormat = "dd/MM/yyyy";
		this.dtpReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpReceiptDate;
		location = new System.Drawing.Point(97, 89);
		dateTimePicker.Location = location;
		this.dtpReceiptDate.Name = "dtpReceiptDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpReceiptDate;
		size = new System.Drawing.Size(212, 20);
		dateTimePicker2.Size = size;
		this.dtpReceiptDate.TabIndex = 7;
		this.cboPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPaymentType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboPaymentType;
		location = new System.Drawing.Point(97, 115);
		comboBox3.Location = location;
		this.cboPaymentType.Name = "cboPaymentType";
		System.Windows.Forms.ComboBox comboBox4 = this.cboPaymentType;
		size = new System.Drawing.Size(105, 21);
		comboBox4.Size = size;
		this.cboPaymentType.TabIndex = 9;
		this.cboPaymentType.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblPaymentType;
		location = new System.Drawing.Point(9, 118);
		label3.Location = location;
		this.lblPaymentType.Name = "lblPaymentType";
		System.Windows.Forms.Label label4 = this.lblPaymentType;
		size = new System.Drawing.Size(84, 15);
		label4.Size = size;
		this.lblPaymentType.TabIndex = 8;
		this.lblPaymentType.Text = "Payment Type";
		this.grpChequeDtl.Controls.Add(this.txtChequeNumber);
		this.grpChequeDtl.Controls.Add(this.lblNumber);
		this.grpChequeDtl.Controls.Add(this.txtBankName);
		this.grpChequeDtl.Controls.Add(this.lblBankName);
		System.Windows.Forms.GroupBox groupBox7 = this.grpChequeDtl;
		location = new System.Drawing.Point(4, 149);
		groupBox7.Location = location;
		this.grpChequeDtl.Name = "grpChequeDtl";
		System.Windows.Forms.GroupBox groupBox8 = this.grpChequeDtl;
		size = new System.Drawing.Size(262, 65);
		groupBox8.Size = size;
		this.grpChequeDtl.TabIndex = 13;
		this.grpChequeDtl.TabStop = false;
		this.grpChequeDtl.Text = "Cheque Detail";
		System.Windows.Forms.TextBox textBox3 = this.txtChequeNumber;
		location = new System.Drawing.Point(92, 40);
		textBox3.Location = location;
		this.txtChequeNumber.MaxLength = 25;
		this.txtChequeNumber.Name = "txtChequeNumber";
		System.Windows.Forms.TextBox textBox4 = this.txtChequeNumber;
		size = new System.Drawing.Size(168, 20);
		textBox4.Size = size;
		this.txtChequeNumber.TabIndex = 3;
		this.txtChequeNumber.Tag = "";
		System.Windows.Forms.Label label5 = this.lblNumber;
		location = new System.Drawing.Point(10, 40);
		label5.Location = location;
		this.lblNumber.Name = "lblNumber";
		System.Windows.Forms.Label label6 = this.lblNumber;
		size = new System.Drawing.Size(93, 16);
		label6.Size = size;
		this.lblNumber.TabIndex = 2;
		this.lblNumber.Text = "Number";
		System.Windows.Forms.TextBox textBox5 = this.txtBankName;
		location = new System.Drawing.Point(92, 16);
		textBox5.Location = location;
		this.txtBankName.MaxLength = 25;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox6 = this.txtBankName;
		size = new System.Drawing.Size(168, 20);
		textBox6.Size = size;
		this.txtBankName.TabIndex = 1;
		this.txtBankName.Tag = "";
		System.Windows.Forms.Label label7 = this.lblBankName;
		location = new System.Drawing.Point(9, 19);
		label7.Location = location;
		this.lblBankName.Name = "lblBankName";
		System.Windows.Forms.Label label8 = this.lblBankName;
		size = new System.Drawing.Size(93, 16);
		label8.Size = size;
		this.lblBankName.TabIndex = 0;
		this.lblBankName.Text = "Bank Name";
		System.Windows.Forms.Label label9 = this.lblReceiptDate;
		location = new System.Drawing.Point(9, 92);
		label9.Location = location;
		this.lblReceiptDate.Name = "lblReceiptDate";
		System.Windows.Forms.Label label10 = this.lblReceiptDate;
		size = new System.Drawing.Size(80, 15);
		label10.Size = size;
		this.lblReceiptDate.TabIndex = 6;
		this.lblReceiptDate.Text = "Receipt Date";
		this.grpReceiptDtl.Controls.Add(this.txtBalanceReceivable);
		this.grpReceiptDtl.Controls.Add(this.lblBalanceReceivable);
		this.grpReceiptDtl.Controls.Add(this.txtReceivedAmt);
		this.grpReceiptDtl.Controls.Add(this.lblReceivedAmt);
		this.grpReceiptDtl.Controls.Add(this.txtTotalPurchase);
		this.grpReceiptDtl.Controls.Add(this.lblTotalPurchase);
		System.Windows.Forms.GroupBox groupBox9 = this.grpReceiptDtl;
		location = new System.Drawing.Point(574, 11);
		groupBox9.Location = location;
		this.grpReceiptDtl.Name = "grpReceiptDtl";
		System.Windows.Forms.GroupBox groupBox10 = this.grpReceiptDtl;
		size = new System.Drawing.Size(355, 136);
		groupBox10.Size = size;
		this.grpReceiptDtl.TabIndex = 0;
		this.grpReceiptDtl.TabStop = false;
		this.grpReceiptDtl.Text = "Receipt Detail";
		System.Windows.Forms.TextBox textBox7 = this.txtBalanceReceivable;
		location = new System.Drawing.Point(127, 84);
		textBox7.Location = location;
		this.txtBalanceReceivable.MaxLength = 50;
		this.txtBalanceReceivable.Name = "txtBalanceReceivable";
		this.txtBalanceReceivable.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtBalanceReceivable;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtBalanceReceivable.TabIndex = 12;
		this.txtBalanceReceivable.TabStop = false;
		this.txtBalanceReceivable.Tag = "";
		this.txtBalanceReceivable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label11 = this.lblBalanceReceivable;
		location = new System.Drawing.Point(6, 86);
		label11.Location = location;
		this.lblBalanceReceivable.Name = "lblBalanceReceivable";
		System.Windows.Forms.Label label12 = this.lblBalanceReceivable;
		size = new System.Drawing.Size(118, 16);
		label12.Size = size;
		this.lblBalanceReceivable.TabIndex = 11;
		this.lblBalanceReceivable.Text = "Balance Receivable";
		System.Windows.Forms.TextBox textBox9 = this.txtReceivedAmt;
		location = new System.Drawing.Point(127, 56);
		textBox9.Location = location;
		this.txtReceivedAmt.MaxLength = 50;
		this.txtReceivedAmt.Name = "txtReceivedAmt";
		this.txtReceivedAmt.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtReceivedAmt;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtReceivedAmt.TabIndex = 8;
		this.txtReceivedAmt.TabStop = false;
		this.txtReceivedAmt.Tag = "";
		this.txtReceivedAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label13 = this.lblReceivedAmt;
		location = new System.Drawing.Point(6, 55);
		label13.Location = location;
		this.lblReceivedAmt.Name = "lblReceivedAmt";
		System.Windows.Forms.Label label14 = this.lblReceivedAmt;
		size = new System.Drawing.Size(118, 16);
		label14.Size = size;
		this.lblReceivedAmt.TabIndex = 7;
		this.lblReceivedAmt.Text = "Received Amount";
		System.Windows.Forms.TextBox textBox11 = this.txtTotalPurchase;
		location = new System.Drawing.Point(127, 30);
		textBox11.Location = location;
		this.txtTotalPurchase.MaxLength = 50;
		this.txtTotalPurchase.Name = "txtTotalPurchase";
		this.txtTotalPurchase.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtTotalPurchase;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtTotalPurchase.TabIndex = 6;
		this.txtTotalPurchase.TabStop = false;
		this.txtTotalPurchase.Tag = "";
		this.txtTotalPurchase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label15 = this.lblTotalPurchase;
		location = new System.Drawing.Point(6, 29);
		label15.Location = location;
		this.lblTotalPurchase.Name = "lblTotalPurchase";
		System.Windows.Forms.Label label16 = this.lblTotalPurchase;
		size = new System.Drawing.Size(118, 16);
		label16.Size = size;
		this.lblTotalPurchase.TabIndex = 5;
		this.lblTotalPurchase.Text = "Total Sale";
		System.Windows.Forms.Label label17 = this.lblComments;
		location = new System.Drawing.Point(582, 167);
		label17.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label18 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblComments.TabIndex = 14;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label19 = this.lblReceiptAmt;
		location = new System.Drawing.Point(9, 67);
		label19.Location = location;
		this.lblReceiptAmt.Name = "lblReceiptAmt";
		System.Windows.Forms.Label label20 = this.lblReceiptAmt;
		size = new System.Drawing.Size(84, 15);
		label20.Size = size;
		this.lblReceiptAmt.TabIndex = 4;
		this.lblReceiptAmt.Text = "Receipt Amount";
		System.Windows.Forms.Label label21 = this.lblReceiptNo;
		location = new System.Drawing.Point(9, 41);
		label21.Location = location;
		this.lblReceiptNo.Name = "lblReceiptNo";
		System.Windows.Forms.Label label22 = this.lblReceiptNo;
		size = new System.Drawing.Size(84, 15);
		label22.Size = size;
		this.lblReceiptNo.TabIndex = 2;
		this.lblReceiptNo.Text = "Receipt No.";
		System.Windows.Forms.TextBox textBox13 = this.txtComments;
		location = new System.Drawing.Point(697, 167);
		textBox13.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox14 = this.txtComments;
		size = new System.Drawing.Size(214, 57);
		textBox14.Size = size;
		this.txtComments.TabIndex = 15;
		System.Windows.Forms.TextBox textBox15 = this.txtReceiptAmt;
		location = new System.Drawing.Point(97, 64);
		textBox15.Location = location;
		this.txtReceiptAmt.MaxLength = 9;
		this.txtReceiptAmt.Name = "txtReceiptAmt";
		System.Windows.Forms.TextBox textBox16 = this.txtReceiptAmt;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtReceiptAmt.TabIndex = 5;
		this.txtReceiptAmt.Tag = "IsRequired";
		this.txtReceiptAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtReceiptNo;
		location = new System.Drawing.Point(97, 38);
		textBox17.Location = location;
		this.txtReceiptNo.MaxLength = 15;
		this.txtReceiptNo.Name = "txtReceiptNo";
		System.Windows.Forms.TextBox textBox18 = this.txtReceiptNo;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtReceiptNo.TabIndex = 3;
		this.txtReceiptNo.Tag = "IsRequired";
		this.txtReceiptNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 4;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 1;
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
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 2;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 3;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 0;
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
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.ToolTip1.AutoPopDelay = 2000;
		this.ToolTip1.InitialDelay = 500;
		this.ToolTip1.ReshowDelay = 100;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(648, 1);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnA11Report });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnA11Report.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnA11Report.Name = "btnA11Report";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnA11Report;
		size = new System.Drawing.Size(241, 22);
		toolStripMenuItem.Size = size;
		this.btnA11Report.Text = "A-11 Salesperson Ledger Report";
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
		this.txtEmployeeCode.EmployeeID = 0;
		this.txtEmployeeCode.EmployeeName = null;
		this.txtEmployeeCode.EmployeeShopID = 0;
		this.txtEmployeeCode.EmployeeType = null;
		this.txtEmployeeCode.FilterByShopID = 0;
		Candela.uiCtrlEmployeeCode obj = this.txtEmployeeCode;
		location = new System.Drawing.Point(99, 12);
		obj.Location = location;
		Candela.uiCtrlEmployeeCode obj2 = this.txtEmployeeCode;
		margin = new System.Windows.Forms.Padding(4);
		obj2.Margin = margin;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		this.txtEmployeeCode.SelectedCustomerShopID = 0;
		this.txtEmployeeCode.ShowSalesPersonOnly = false;
		Candela.uiCtrlEmployeeCode obj3 = this.txtEmployeeCode;
		size = new System.Drawing.Size(212, 20);
		obj3.Size = size;
		this.txtEmployeeCode.TabIndex = 17;
		this.txtEmployeeCode.Tag = null;
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerReceipt);
		this.KeyPreview = true;
		this.Name = "frmSalespersonPayment";
		this.Text = "Salesperson Payment";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerReceipt.ResumeLayout(false);
		this.TabPgCustomerReceipt.ResumeLayout(false);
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
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 150;
			grdAllRecords.RootTable.Columns[2].Width = 160;
			grdAllRecords.RootTable.Columns[3].Width = 140;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[5].Width = 120;
			grdAllRecords.RootTable.Columns[7].Width = 120;
			grdAllRecords.RootTable.Columns[8].Width = 450;
			grdAllRecords.RootTable.Columns[14].Width = 120;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[1].Caption = "Receipt No.";
			grdAllRecords.RootTable.Columns[2].Caption = "Receipt Date";
			grdAllRecords.RootTable.Columns[3].Caption = "Amount";
			grdAllRecords.RootTable.Columns[15].Visible = false;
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
					if (dialogResult == DialogResult.Yes && new SalespersonPaymentDal().Deleted(mobjModel))
					{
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
			filterDataFromDataTable = null;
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
			mobjModel = new SalespersonPaymentModel();
			SalespersonPaymentModel salespersonPaymentModel = mobjModel;
			salespersonPaymentModel.SalespersonPaymentID = intPKID;
			salespersonPaymentModel.SalespersonID = txtEmployeeCode.EmployeeID;
			salespersonPaymentModel.SalespersonName = funFilterReserveText(txtEmployeeCode.EmployeeName);
			salespersonPaymentModel.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			salespersonPaymentModel.ReceiptNO = funFilterReserveText(txtReceiptNo.Text);
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			salespersonPaymentModel.TransactionDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpReceiptDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			salespersonPaymentModel.Amount = Conversions.ToDouble(txtReceiptAmt.Text);
			salespersonPaymentModel.BankName = funFilterReserveText(txtBankName.Text);
			salespersonPaymentModel.ChequeNo = funFilterReserveText(txtChequeNumber.Text);
			salespersonPaymentModel.PaymentTypeID = Conversions.ToInteger(cboPaymentType.SelectedValue);
			salespersonPaymentModel.Comments = funFilterReserveText(txtComments.Text);
			salespersonPaymentModel.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				salespersonPaymentModel.ActivityLog.ShopID = -1;
			}
			else
			{
				salespersonPaymentModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				salespersonPaymentModel.ExchanageRate = ModUtlVariables.ExchangeRate;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ResponseCode, "0", TextCompare: false) == 0)
			{
				salespersonPaymentModel.PaymentID = PaymentID;
			}
			salespersonPaymentModel.ActivityLog.ScreenTitle = TabPgCustomerReceipt.Text;
			salespersonPaymentModel.ActivityLog.LogGroup = "Shop Activities";
			salespersonPaymentModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			salespersonPaymentModel.CreditCard.CreditCardID = Conversions.ToInteger(ddlCreditCard.SelectedValue);
			salespersonPaymentModel.ActivityLog.Source = "Salesperson Payment";
			salespersonPaymentModel.CashAmount = cashAmt;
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
						salespersonPaymentModel.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
			}
			salespersonPaymentModel = null;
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
			DataTable all = new SalespersonPaymentDal().GetAll(txtEmployeeCode.EmployeeID, txtEmployeeCode.EmployeeShopID);
			grdAllRecords.DataSource = all;
			grdAllRecords.ClearStructure();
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
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			if (intPKID != 0)
			{
				serverDateTime = Conversions.ToDate(Strings.Format(DBTransDate, "dd/MMM/yyyy hh:mm:ss tt"));
			}
			else
			{
				serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpReceiptDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			}
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSalespersonValidation"));
					txtEmployeeCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtReceiptNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNoRequire"));
					txtReceiptNo.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpReceiptDate.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					dtpReceiptDate.Focus();
				}
				else
				{
					if (!Versioned.IsNumeric(txtReceiptAmt.Text))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustReceiptAmountNotNo"));
						txtReceiptAmt.Focus();
						return false;
					}
					if (Conversions.ToInteger(txtReceiptAmt.Text) < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyCustReceiptAmout"));
						txtReceiptAmt.Focus();
						return false;
					}
					if (cboPaymentType.SelectedIndex < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmpyCustPaymentType"));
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				FillModel();
				new SalespersonPaymentDal().IsValidateForUpdateDelete(mobjModel, Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Value), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, txtEmployeeCode.EmployeeShopID);
			}
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				new SalespersonPaymentDal().IsValidateForSave(mobjModel, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, txtEmployeeCode.EmployeeShopID);
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				new SalespersonPaymentDal().IsValidateForUpdateDelete(mobjModel, Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Value), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, txtEmployeeCode.EmployeeShopID);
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
				txtEmployeeCode.Text = string.Empty;
				txtReceivedAmt.Text = Conversions.ToString(0);
				txtTotalPurchase.Text = Conversions.ToString(0);
				txtBalanceReceivable.Text = Conversions.ToString(0);
				txtEmployeeCode.EmployeeName = string.Empty;
			}
			txtReceiptNo.Text = string.Empty;
			dtpReceiptDate.Text = string.Empty;
			txtBankName.Text = string.Empty;
			txtChequeNumber.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtReceiptAmt.Text = Strings.Format(Math.Abs(0), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			dtpReceiptDate.Text = string.Empty;
			txtReceiptNo.Text = Conversions.ToString(CommonDAL.GetReceiptNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			cboPaymentType.SelectedIndex = 0;
			dtpReceiptDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
				if (dialogResult == DialogResult.Yes && new SalespersonPaymentDal().Add(mobjModel))
				{
					GetAllRecords();
					grdAllRecords_SelectionChanged(null, null);
					btnSave_Click(btnNew, null);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ResponseCode, "0", TextCompare: false) == 0)
			{
				string text = "**********************************************************\r\n";
				text = text + "Following is the latest Return Payment ID of Salesperson \r\n**********************************************************\r\n" + PaymentID;
				SavePaymentIDInCaseOFError(text);
				ModUtlGlobalFunctions.ShowInformationMessage("PaymentID of latest transaction can be seen at the following path." + Application.StartupPath + "\\543PayTransaction.txt");
			}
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
					if (dialogResult == DialogResult.Yes && new SalespersonPaymentDal().Update(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-CR-003;SMS-CR-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?PaymentType?=" + cboPaymentType.Text + ";?Amount?=" + txtReceiptAmt.Text.Trim() + ";?SalespersonName?=" + txtEmployeeCode.EmployeeName + ";?ReceiptNo?=" + txtReceiptNo.Text.Trim() + " ", 0, "", txtEmployeeCode.Text);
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.SalespersonPaymentID, TextCompare: false))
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
						txtEmployeeCode_GetEmployee(null);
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

	private void frmSalespersonPayment_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmSalespersonPayment_Leave(object sender, EventArgs e)
	{
	}

	private void frmSalespersonPayment_Resize(object sender, EventArgs e)
	{
	}

	private void frmSalespersonPayment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmCustomerReceipt.ToString());
			txtEmployeeCode.FilterByShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			txtEmployeeCode.ShowSalesPersonOnly = true;
			FillCombos();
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

	private void frmSalespersonPayment_Activated(object sender, EventArgs e)
	{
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
				txtReceiptAmt.Focus();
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
			txtEmployeeCode.EmployeeID = Conversions.ToInteger(grdAllRecords.GetValue(11).ToString());
			txtEmployeeCode.EmployeeName = grdAllRecords.GetValue(9).ToString();
			txtEmployeeCode.Text = grdAllRecords.GetValue(12).ToString();
			txtReceiptNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
			txtReceiptAmt.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(3).ToString()))));
			dtpReceiptDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
			DBTransDate = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
			txtBankName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
			txtChequeNumber.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
			cboPaymentType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), 0, grdAllRecords.GetValue(6).ToString()));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Credit Card", TextCompare: false) == 0)
			{
				ddlCreditCard.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(13).ToString(), "", TextCompare: false) == 0), 0, grdAllRecords.GetValue(13).ToString()));
			}
			else
			{
				ddlCreditCard.SelectedIndex = 0;
			}
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
			txtEmployeeCode.Text = txtEmployeeCode.Text;
			SalespersonPaymentModel ObjModalReceipt = new SalespersonPaymentModel();
			SalespersonPaymentModel salespersonPaymentModel = ObjModalReceipt;
			salespersonPaymentModel.SalespersonID = txtEmployeeCode.EmployeeID;
			salespersonPaymentModel.MemberShopID = txtEmployeeCode.EmployeeShopID;
			salespersonPaymentModel = null;
			double closingBalance = new SalespersonPaymentDal().GetClosingBalance(ref ObjModalReceipt);
			txtBalanceReceivable.Text = Strings.Format(Math.Abs(closingBalance), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtTotalPurchase.Text = Strings.Format(Math.Abs(ObjModalReceipt.SaleAmount), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtReceivedAmt.Text = Strings.Format(Math.Abs(ObjModalReceipt.ReceiveAmount), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtReceiptAmt.Text = Strings.Format(Math.Abs(Convert.ToDouble(txtReceiptAmt.Text)), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			dtTenderPaymentDetails = (DataTable)new SalespersonPaymentDal().GetMultiPaymentDetail(txtEmployeeCode.EmployeeID, intPKID);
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
			SalespersonPaymentModel ObjModalReceipt = null;
		}
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
	}

	private void frmSalespersonPayment_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Receipt");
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
				ddlCreditCard.Enabled = false;
				grpChequeDtl.Visible = false;
				GroupBox3.Visible = false;
				txtReceiptAmt.Enabled = true;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Multi Payments", TextCompare: false) == 0)
			{
				GroupBox3.Visible = true;
				txtReceiptAmt.Enabled = false;
				grpChequeDtl.Visible = false;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPaymentType.Text, "Bank Transfer", TextCompare: false) == 0)
			{
				grpChequeDtl.Visible = true;
				GroupBox3.Visible = false;
				txtReceiptAmt.Enabled = true;
				return;
			}
			grpChequeDtl.Visible = false;
			GroupBox3.Visible = false;
			txtReceiptAmt.Enabled = true;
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

	protected virtual void Finalize()
	{
	}

	private void txtReceiptAmt_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8)
		{
			string @string = "01234567890.";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0 && Strings.InStr(txtReceiptAmt.Text, ".") > 0)
			{
				e.Handled = true;
			}
			else if (Strings.InStr(1, @string, Conversions.ToString(e.KeyChar)) == 0)
			{
				e.Handled = true;
			}
		}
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
		frmPaymetOptions2.formLoadName = "SalespersonPayment";
		frmPaymetOptions2.ShowDialog();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmPaymetOptions2.RespCode, "0", TextCompare: false) == 0)
		{
			ResponseCode = frmPaymetOptions2.RespCode;
			ResponseMessage = frmPaymetOptions2.RespMessage;
			PaymentID = frmPaymetOptions2.PaymentID;
			ReferenceNum = frmPaymetOptions2.ReferenceNum;
			btnSave.PerformClick();
		}
		if (frmPaymetOptions2.DialogResult != DialogResult.Cancel)
		{
			cashAmt = Conversions.ToDouble(frmPaymetOptions2.txtCashPayment.Text);
			txtReceiptAmt.Text = frmPaymetOptions2.TextBox1.Text;
			frmPaymetOptions2.formLoadName = " ";
		}
	}

	private void ddlCreditCard_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlCreditCard.Text, "543Pay", TextCompare: false) == 0 && intPKID == 0) ? true : false)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableMobilePayments").ToUpper(), "TRUE", TextCompare: false) != 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MobilePaymentMode"), "543Pay", TextCompare: false) != 0)
				{
					return;
				}
				if ((Conversions.ToDouble(txtReceiptAmt.Text) == 0.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtReceiptAmt.Text, string.Empty, TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyCustReceiptAmout"));
					ddlCreditCard.SelectedIndex = 0;
					txtReceiptAmt.Focus();
					return;
				}
				if (txtEmployeeCode.EmployeeID <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCust"));
					ddlCreditCard.SelectedIndex = 0;
					txtEmployeeCode.Focus();
					return;
				}
				frmPaymentThrough543Pay frmPaymentThrough543Pay2 = new frmPaymentThrough543Pay();
				frmPaymentThrough543Pay2.TransAmount = Conversions.ToDecimal(txtReceiptAmt.Text);
				frmPaymentThrough543Pay2.isAllowReversePayment = false;
				frmPaymentThrough543Pay2.ShowDialog();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmPaymentThrough543Pay2.ResponseCode, "0", TextCompare: false) == 0)
				{
					PaymentID = frmPaymentThrough543Pay2.PaymentID;
					ResponseCode = frmPaymentThrough543Pay2.ResponseCode;
					ResponseMessage = frmPaymentThrough543Pay2.ResponseMessage;
					ReferenceNum = frmPaymentThrough543Pay2.RefNum;
					btnSave.PerformClick();
				}
				else
				{
					PaymentID = string.Empty;
					ResponseCode = string.Empty;
					ResponseMessage = string.Empty;
					ReferenceNum = string.Empty;
				}
			}
			else
			{
				PaymentID = string.Empty;
				ResponseCode = string.Empty;
				ResponseMessage = string.Empty;
				ReferenceNum = string.Empty;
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

	private void SavePaymentIDInCaseOFError(string paymentID)
	{
		try
		{
			try
			{
				object obj = Application.StartupPath + "\\543PayTransaction.txt";
				StreamWriter streamWriter = new StreamWriter(Conversions.ToString(obj), append: false);
				streamWriter.WriteLine(paymentID);
				streamWriter.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				FileInfo fileInfo = null;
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

	private void txtEmployeeCode_GetEmployee(uiCtrlEmployeeCode sender)
	{
		try
		{
			if ((txtEmployeeCode.EmployeeID > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeCode.EmployeeType, "Salesperson", TextCompare: false) == 0) ? true : false)
			{
				txtEmployeeName.Text = txtEmployeeCode.EmployeeName;
				SalespersonPaymentModel ObjModalReceipt = new SalespersonPaymentModel();
				SalespersonPaymentModel salespersonPaymentModel = ObjModalReceipt;
				salespersonPaymentModel.SalespersonID = txtEmployeeCode.EmployeeID;
				salespersonPaymentModel.MemberShopID = txtEmployeeCode.EmployeeShopID;
				salespersonPaymentModel = null;
				double closingBalance = new SalespersonPaymentDal().GetClosingBalance(ref ObjModalReceipt);
				txtBalanceReceivable.Text = Strings.Format(Math.Abs(closingBalance), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtTotalPurchase.Text = Strings.Format(Math.Abs(ObjModalReceipt.SaleAmount), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtReceivedAmt.Text = Strings.Format(Math.Abs(ObjModalReceipt.ReceiveAmount), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GetAllRecords();
				btnSave_Click(btnNew, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtReceiptAmt_Leave(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtReceiptAmt.Text, "", TextCompare: false) != 0 && Versioned.IsNumeric(txtReceiptAmt.Text)) ? true : false)
			{
				txtReceiptAmt.Text = Strings.Format(Math.Abs(Convert.ToDouble(txtReceiptAmt.Text)), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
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

	private void btnA11Report_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.rptSalespersonLedger);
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
