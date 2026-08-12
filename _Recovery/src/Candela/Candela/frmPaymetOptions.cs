using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.My;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPaymetOptions : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCashPayment")]
	private TextBox _txtCashPayment;

	[AccessedThroughProperty("txtCreditCardPayment")]
	private TextBox _txtCreditCardPayment;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtCreditPayment")]
	private TextBox _txtCreditPayment;

	[AccessedThroughProperty("txtBillAmount")]
	private TextBox _txtBillAmount;

	[AccessedThroughProperty("lblBalance")]
	private Label _lblBalance;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdCashTenders")]
	private GridEX _grdCashTenders;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("rdoOpen")]
	private RadioButton _rdoOpen;

	[AccessedThroughProperty("rdoFixedDen")]
	private RadioButton _rdoFixedDen;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtNetBlnc")]
	private TextBox _txtNetBlnc;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblPhn")]
	private Label _lblPhn;

	[AccessedThroughProperty("txtPhnNo")]
	private TextBox _txtPhnNo;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtGftCardPay")]
	private TextBox _txtGftCardPay;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("ScanCardSecurityTimer")]
	private Timer _ScanCardSecurityTimer;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("chkCurrency")]
	private CheckBox _chkCurrency;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("txtCardBalance")]
	private TextBox _txtCardBalance;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtScanCard")]
	private TextBox _txtScanCard;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CurrencyPanel")]
	private Panel _CurrencyPanel;

	[AccessedThroughProperty("LblCurrencyChange")]
	private Label _LblCurrencyChange;

	[AccessedThroughProperty("CmbCurrency")]
	private ComboBox _CmbCurrency;

	[AccessedThroughProperty("lblCurrency")]
	private Label _lblCurrency;

	[AccessedThroughProperty("lblDenomination")]
	private Label _lblDenomination;

	[AccessedThroughProperty("txtDenomination")]
	private TextBox _txtDenomination;

	[AccessedThroughProperty("btnGiftCardManual")]
	private Button _btnGiftCardManual;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("ChkMachineConfig")]
	private CheckBox _ChkMachineConfig;

	[AccessedThroughProperty("RadioButtonManualSearchGiftCard")]
	private RadioButton _RadioButtonManualSearchGiftCard;

	[AccessedThroughProperty("RadioButtonScanGiftCard")]
	private RadioButton _RadioButtonScanGiftCard;

	[AccessedThroughProperty("TextBoxForCustomerNameGiftCard")]
	private TextBox _TextBoxForCustomerNameGiftCard;

	[AccessedThroughProperty("LabelForCustomerNameGiftCard")]
	private Label _LabelForCustomerNameGiftCard;

	[AccessedThroughProperty("RadioButtonToSearchByPhoneNoGiftCard")]
	private RadioButton _RadioButtonToSearchByPhoneNoGiftCard;

	[AccessedThroughProperty("SearchManualGiftCard")]
	private Button _SearchManualGiftCard;

	private int CardId;

	private bool _AllowCreditSale;

	private bool _EnforceCreditLimit;

	private decimal _CreditLimit;

	private int _CreditCardId;

	public DataTable dtMobilePayment;

	private bool isAmountColumneditable;

	private int _SaleId;

	private int _SalePersonId;

	private bool _ScanCardSecurityFlag;

	private Stopwatch _ScanCardSecurityTimeSpanned;

	private long _ScanCardSecurityTimeOut;

	private bool _EnableScanCardSecurity;

	private int _keyNo;

	private NameValueCollection mobjControlList;

	private SaleAndReturn mobjModel;

	public string formLoadName;

	public string topUpAmount;

	public decimal trans543Pay;

	private bool alifPay;

	private bool AlifPayIntegration;

	private DataTable _GiftCardRecords;

	private string _IntegeratedAccountName;

	private string _NetTotal;

	private string _IntegeratedMachineName;

	private string _GiftCardStatus;

	private int _GiftCardID;

	private int _GiftCardNo;

	private string _GiftCardNoString;

	private decimal _GiftCardBlnc;

	/// this property will be used to disable Gift Card Field and Gift Card scanning fields in case of edit mode
	private string _Mode;

	private DataTable _dtGiftCardPayment;

	private string _PaymentID;

	private string _RespCode;

	private string _RespMessage;

	private string _ReferenceNum;

	private string _mobileNum;

	private bool _AllowManualGiftCardRedemption;

	private bool IsFormLoaded;

	private Process OSK;

	private string currentfocusMainScreen;

	public bool CalledFromTouchView;

	public double CurrentCurrencyRate;

	public bool IsFirstTimeLoad;

	private object LocY;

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

	internal virtual TextBox txtCashPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCashPayment_TextChanged;
			EventHandler value3 = txtCashPayment_Enter;
			EventHandler value4 = txtCashPayment_Leave;
			KeyEventHandler value5 = txtCashPayment_KeyDown;
			if (_txtCashPayment != null)
			{
				_txtCashPayment.TextChanged -= value2;
				_txtCashPayment.Enter -= value3;
				_txtCashPayment.Leave -= value4;
				_txtCashPayment.KeyDown -= value5;
			}
			_txtCashPayment = value;
			if (_txtCashPayment != null)
			{
				_txtCashPayment.TextChanged += value2;
				_txtCashPayment.Enter += value3;
				_txtCashPayment.Leave += value4;
				_txtCashPayment.KeyDown += value5;
			}
		}
	}

	internal virtual TextBox txtCreditCardPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditCardPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCreditCardPayment_Leave;
			if (_txtCreditCardPayment != null)
			{
				_txtCreditCardPayment.Leave -= value2;
			}
			_txtCreditCardPayment = value;
			if (_txtCreditCardPayment != null)
			{
				_txtCreditCardPayment.Leave += value2;
			}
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

	internal virtual TextBox txtCreditPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCreditPayment_TextChanged;
			EventHandler value3 = txtCreditPayment_Enter;
			EventHandler value4 = txtCreditPayment_Leave;
			KeyEventHandler value5 = txtCashPayment_KeyDown;
			if (_txtCreditPayment != null)
			{
				_txtCreditPayment.TextChanged -= value2;
				_txtCreditPayment.Enter -= value3;
				_txtCreditPayment.Leave -= value4;
				_txtCreditPayment.KeyDown -= value5;
			}
			_txtCreditPayment = value;
			if (_txtCreditPayment != null)
			{
				_txtCreditPayment.TextChanged += value2;
				_txtCreditPayment.Enter += value3;
				_txtCreditPayment.Leave += value4;
				_txtCreditPayment.KeyDown += value5;
			}
		}
	}

	internal virtual TextBox txtBillAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBillAmount = value;
		}
	}

	internal virtual Label lblBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBalance = value;
		}
	}

	internal virtual TextBox TextBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox8 = value;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual GridEX grdCashTenders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCashTenders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = grdCashTenders_KeyDown;
			ColumnActionEventHandler value3 = grdCashTenders_CellUpdated;
			if (_grdCashTenders != null)
			{
				_grdCashTenders.KeyDown -= value2;
				_grdCashTenders.CellUpdated -= value3;
			}
			_grdCashTenders = value;
			if (_grdCashTenders != null)
			{
				_grdCashTenders.KeyDown += value2;
				_grdCashTenders.CellUpdated += value3;
			}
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

	internal virtual RadioButton rdoOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoOpen = value;
		}
	}

	internal virtual RadioButton rdoFixedDen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoFixedDen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoFixedDen = value;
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

	internal virtual TextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAmount_Enter;
			KeyPressEventHandler value3 = txtAmount_KeyPress;
			EventHandler value4 = txtAmount_Leave;
			if (_txtAmount != null)
			{
				_txtAmount.Enter -= value2;
				_txtAmount.KeyPress -= value3;
				_txtAmount.Leave -= value4;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.Enter += value2;
				_txtAmount.KeyPress += value3;
				_txtAmount.Leave += value4;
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

	internal virtual TextBox txtNetBlnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetBlnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetBlnc = value;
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

	internal virtual Label lblPhn
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhn = value;
		}
	}

	internal virtual TextBox txtPhnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhnNo_Enter;
			if (_txtPhnNo != null)
			{
				_txtPhnNo.Enter -= value2;
			}
			_txtPhnNo = value;
			if (_txtPhnNo != null)
			{
				_txtPhnNo.Enter += value2;
			}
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

	internal virtual LinkLabel LinkLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LinkLabel1_Click;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.Click -= value2;
			}
			_LinkLabel1 = value;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.Click += value2;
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

	internal virtual TextBox txtGftCardPay
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGftCardPay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtGftCardPay_Enter;
			EventHandler value3 = txtGftCardPay_Leave;
			if (_txtGftCardPay != null)
			{
				_txtGftCardPay.Enter -= value2;
				_txtGftCardPay.Leave -= value3;
			}
			_txtGftCardPay = value;
			if (_txtGftCardPay != null)
			{
				_txtGftCardPay.Enter += value2;
				_txtGftCardPay.Leave += value3;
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

	internal virtual Timer ScanCardSecurityTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ScanCardSecurityTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ScanCardSecurityTimer_Tick;
			if (_ScanCardSecurityTimer != null)
			{
				_ScanCardSecurityTimer.Tick -= value2;
			}
			_ScanCardSecurityTimer = value;
			if (_ScanCardSecurityTimer != null)
			{
				_ScanCardSecurityTimer.Tick += value2;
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

	internal virtual CheckBox chkCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCurrency_CheckedChanged;
			if (_chkCurrency != null)
			{
				_chkCurrency.CheckedChanged -= value2;
			}
			_chkCurrency = value;
			if (_chkCurrency != null)
			{
				_chkCurrency.CheckedChanged += value2;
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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = GridEX1_CellUpdated;
			KeyPressEventHandler value3 = GridEX1_KeyPress;
			KeyEventHandler value4 = GridEX1_KeyUp;
			if (_GridEX1 != null)
			{
				_GridEX1.CellUpdated -= value2;
				_GridEX1.KeyPress -= value3;
				_GridEX1.KeyDown -= value4;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.CellUpdated += value2;
				_GridEX1.KeyPress += value3;
				_GridEX1.KeyDown += value4;
			}
		}
	}

	internal virtual TextBox txtCardBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCardBalance = value;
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

	internal virtual TextBox txtScanCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtScanCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtScanCard_Enter;
			PreviewKeyDownEventHandler value3 = txtScanCard_PreviewKeyDown;
			KeyPressEventHandler value4 = txtScanCard_KeyPress;
			KeyEventHandler value5 = txtScanCard_KeyDown;
			if (_txtScanCard != null)
			{
				_txtScanCard.Enter -= value2;
				_txtScanCard.PreviewKeyDown -= value3;
				_txtScanCard.KeyPress -= value4;
				_txtScanCard.KeyDown -= value5;
			}
			_txtScanCard = value;
			if (_txtScanCard != null)
			{
				_txtScanCard.Enter += value2;
				_txtScanCard.PreviewKeyDown += value3;
				_txtScanCard.KeyPress += value4;
				_txtScanCard.KeyDown += value5;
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

	internal virtual Panel CurrencyPanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _CurrencyPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CurrencyPanel = value;
		}
	}

	internal virtual Label LblCurrencyChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblCurrencyChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblCurrencyChange = value;
		}
	}

	internal virtual ComboBox CmbCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CmbCurrency_SelectedIndexChanged;
			if (_CmbCurrency != null)
			{
				_CmbCurrency.SelectedIndexChanged -= value2;
			}
			_CmbCurrency = value;
			if (_CmbCurrency != null)
			{
				_CmbCurrency.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrency = value;
		}
	}

	internal virtual Label lblDenomination
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDenomination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDenomination = value;
		}
	}

	internal virtual TextBox txtDenomination
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDenomination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtDenomination_Click;
			EventHandler value3 = txtDenomination_Leave;
			if (_txtDenomination != null)
			{
				_txtDenomination.Click -= value2;
				_txtDenomination.Leave -= value3;
			}
			_txtDenomination = value;
			if (_txtDenomination != null)
			{
				_txtDenomination.Click += value2;
				_txtDenomination.Leave += value3;
			}
		}
	}

	internal virtual Button btnGiftCardManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGiftCardManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGiftCardManual_Click;
			if (_btnGiftCardManual != null)
			{
				_btnGiftCardManual.Click -= value2;
			}
			_btnGiftCardManual = value;
			if (_btnGiftCardManual != null)
			{
				_btnGiftCardManual.Click += value2;
			}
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

	internal virtual CheckBox ChkMachineConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkMachineConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkMachineConfig_CheckedChanged;
			if (_ChkMachineConfig != null)
			{
				_ChkMachineConfig.CheckedChanged -= value2;
			}
			_ChkMachineConfig = value;
			if (_ChkMachineConfig != null)
			{
				_ChkMachineConfig.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton RadioButtonManualSearchGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButtonManualSearchGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButtonScanGiftCard_CheckedChanged;
			if (_RadioButtonManualSearchGiftCard != null)
			{
				_RadioButtonManualSearchGiftCard.CheckedChanged -= value2;
			}
			_RadioButtonManualSearchGiftCard = value;
			if (_RadioButtonManualSearchGiftCard != null)
			{
				_RadioButtonManualSearchGiftCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton RadioButtonScanGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButtonScanGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButtonScanGiftCard_CheckedChanged;
			if (_RadioButtonScanGiftCard != null)
			{
				_RadioButtonScanGiftCard.CheckedChanged -= value2;
			}
			_RadioButtonScanGiftCard = value;
			if (_RadioButtonScanGiftCard != null)
			{
				_RadioButtonScanGiftCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox TextBoxForCustomerNameGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBoxForCustomerNameGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TextBoxForCustomerNameGiftCard_Enter;
			if (_TextBoxForCustomerNameGiftCard != null)
			{
				_TextBoxForCustomerNameGiftCard.Enter -= value2;
			}
			_TextBoxForCustomerNameGiftCard = value;
			if (_TextBoxForCustomerNameGiftCard != null)
			{
				_TextBoxForCustomerNameGiftCard.Enter += value2;
			}
		}
	}

	internal virtual Label LabelForCustomerNameGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelForCustomerNameGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelForCustomerNameGiftCard = value;
		}
	}

	internal virtual RadioButton RadioButtonToSearchByPhoneNoGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButtonToSearchByPhoneNoGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButtonScanGiftCard_CheckedChanged;
			if (_RadioButtonToSearchByPhoneNoGiftCard != null)
			{
				_RadioButtonToSearchByPhoneNoGiftCard.CheckedChanged -= value2;
			}
			_RadioButtonToSearchByPhoneNoGiftCard = value;
			if (_RadioButtonToSearchByPhoneNoGiftCard != null)
			{
				_RadioButtonToSearchByPhoneNoGiftCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button SearchManualGiftCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _SearchManualGiftCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SearchManualGiftCard_Click;
			if (_SearchManualGiftCard != null)
			{
				_SearchManualGiftCard.Click -= value2;
			}
			_SearchManualGiftCard = value;
			if (_SearchManualGiftCard != null)
			{
				_SearchManualGiftCard.Click += value2;
			}
		}
	}

	public DataTable GiftCardRecords
	{
		get
		{
			return _GiftCardRecords;
		}
		set
		{
			_GiftCardRecords = value;
		}
	}

	public int SaleId
	{
		get
		{
			return _SaleId;
		}
		set
		{
			_SaleId = value;
		}
	}

	public string IntegeratedAccountName
	{
		get
		{
			return _IntegeratedAccountName;
		}
		set
		{
			_IntegeratedAccountName = value;
		}
	}

	public string NetTotal
	{
		get
		{
			return _NetTotal;
		}
		set
		{
			_NetTotal = value;
		}
	}

	public string IntegeratedMachineName
	{
		get
		{
			return _IntegeratedMachineName;
		}
		set
		{
			_IntegeratedMachineName = value;
		}
	}

	public bool AllowCreditSale
	{
		get
		{
			return _AllowCreditSale;
		}
		set
		{
			_AllowCreditSale = value;
		}
	}

	public int SalePersonId
	{
		get
		{
			return _SalePersonId;
		}
		set
		{
			_SalePersonId = value;
		}
	}

	public bool EnforceCreditLimit
	{
		get
		{
			return _EnforceCreditLimit;
		}
		set
		{
			_EnforceCreditLimit = value;
		}
	}

	public decimal CreditLimit
	{
		get
		{
			return _CreditLimit;
		}
		set
		{
			_CreditLimit = value;
		}
	}

	public int CreditCardId
	{
		get
		{
			return _CreditCardId;
		}
		set
		{
			_CreditCardId = value;
		}
	}

	public string GiftCardStatus
	{
		get
		{
			return _GiftCardStatus;
		}
		set
		{
			_GiftCardStatus = value;
		}
	}

	public int GiftCardID
	{
		get
		{
			return _GiftCardID;
		}
		set
		{
			_GiftCardID = value;
		}
	}

	public int GiftCardNo
	{
		get
		{
			return _GiftCardNo;
		}
		set
		{
			_GiftCardNo = value;
		}
	}

	public string GiftCardNoString
	{
		get
		{
			return _GiftCardNoString;
		}
		set
		{
			_GiftCardNoString = value;
		}
	}

	public decimal GiftCardBlnc
	{
		get
		{
			return _GiftCardBlnc;
		}
		set
		{
			_GiftCardBlnc = value;
		}
	}

	public string Mode
	{
		get
		{
			return _Mode;
		}
		set
		{
			_Mode = value;
		}
	}

	public DataTable dtGiftCardPayment
	{
		get
		{
			return _dtGiftCardPayment;
		}
		set
		{
			_dtGiftCardPayment = value;
		}
	}

	public string PaymentID
	{
		get
		{
			return _PaymentID;
		}
		set
		{
			_PaymentID = value;
		}
	}

	public string RespCode
	{
		get
		{
			return _RespCode;
		}
		set
		{
			_RespCode = value;
		}
	}

	public string RespMessage
	{
		get
		{
			return _RespMessage;
		}
		set
		{
			_RespMessage = value;
		}
	}

	public string ReferenceNum
	{
		get
		{
			return _ReferenceNum;
		}
		set
		{
			_ReferenceNum = value;
		}
	}

	public string mobileNum
	{
		get
		{
			return _mobileNum;
		}
		set
		{
			_mobileNum = value;
		}
	}

	public bool AllowManualGiftCardRedemption
	{
		get
		{
			return _AllowManualGiftCardRedemption;
		}
		set
		{
			_AllowManualGiftCardRedemption = value;
		}
	}

	public frmPaymetOptions()
	{
		base.FormClosing += frmPaymetOptions_FormClosing;
		base.Load += frmPaymetOptions_Load;
		base.KeyDown += frmPaymetOptions_KeyDown;
		__ENCAddToList(this);
		CardId = 0;
		_ScanCardSecurityFlag = true;
		_ScanCardSecurityTimeSpanned = new Stopwatch();
		_ScanCardSecurityTimeOut = 60L;
		_EnableScanCardSecurity = false;
		_keyNo = 1;
		formLoadName = " ";
		topUpAmount = string.Empty;
		trans543Pay = 0m;
		alifPay = false;
		AlifPayIntegration = false;
		_GiftCardStatus = string.Empty;
		_AllowManualGiftCardRedemption = false;
		IsFormLoaded = false;
		currentfocusMainScreen = string.Empty;
		CalledFromTouchView = false;
		CurrentCurrencyRate = 0.0;
		IsFirstTimeLoad = false;
		LocY = 3;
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
		this.components = new System.ComponentModel.Container();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtCashPayment = new System.Windows.Forms.TextBox();
		this.txtCreditCardPayment = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtCreditPayment = new System.Windows.Forms.TextBox();
		this.txtBillAmount = new System.Windows.Forms.TextBox();
		this.lblBalance = new System.Windows.Forms.Label();
		this.TextBox8 = new System.Windows.Forms.TextBox();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CurrencyPanel = new System.Windows.Forms.Panel();
		this.LblCurrencyChange = new System.Windows.Forms.Label();
		this.CmbCurrency = new System.Windows.Forms.ComboBox();
		this.lblCurrency = new System.Windows.Forms.Label();
		this.lblDenomination = new System.Windows.Forms.Label();
		this.txtDenomination = new System.Windows.Forms.TextBox();
		this.grdCashTenders = new Janus.Windows.GridEX.GridEX();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.SearchManualGiftCard = new System.Windows.Forms.Button();
		this.RadioButtonToSearchByPhoneNoGiftCard = new System.Windows.Forms.RadioButton();
		this.RadioButtonManualSearchGiftCard = new System.Windows.Forms.RadioButton();
		this.RadioButtonScanGiftCard = new System.Windows.Forms.RadioButton();
		this.btnGiftCardManual = new System.Windows.Forms.Button();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.txtCardBalance = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtScanCard = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.txtNetBlnc = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.rdoFixedDen = new System.Windows.Forms.RadioButton();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.rdoOpen = new System.Windows.Forms.RadioButton();
		this.Label6 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ChkMachineConfig = new System.Windows.Forms.CheckBox();
		this.chkCurrency = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtGftCardPay = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.TextBoxForCustomerNameGiftCard = new System.Windows.Forms.TextBox();
		this.LabelForCustomerNameGiftCard = new System.Windows.Forms.Label();
		this.txtPhnNo = new System.Windows.Forms.TextBox();
		this.lblPhn = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnOSK = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.ScanCardSecurityTimer = new System.Windows.Forms.Timer(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.GroupBox1.SuspendLayout();
		this.CurrencyPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCashTenders).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox7.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.SuspendLayout();
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(3, 12);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(112, 20);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Cash Payment";
		this.txtCashPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCashPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCashPayment;
		location = new System.Drawing.Point(119, 9);
		textBox.Location = location;
		this.txtCashPayment.Name = "txtCashPayment";
		System.Windows.Forms.TextBox textBox2 = this.txtCashPayment;
		size = new System.Drawing.Size(189, 33);
		textBox2.Size = size;
		this.txtCashPayment.TabIndex = 0;
		this.txtCashPayment.Text = "0";
		this.txtCashPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCreditCardPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtCreditCardPayment;
		location = new System.Drawing.Point(51, 574);
		textBox3.Location = location;
		this.txtCreditCardPayment.Name = "txtCreditCardPayment";
		this.txtCreditCardPayment.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCreditCardPayment;
		size = new System.Drawing.Size(118, 20);
		textBox4.Size = size;
		this.txtCreditCardPayment.TabIndex = 5;
		this.txtCreditCardPayment.Text = "0";
		this.txtCreditCardPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCreditCardPayment.Visible = false;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(392, 15);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(117, 20);
		label4.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Credit Payment";
		this.txtCreditPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCreditPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtCreditPayment;
		location = new System.Drawing.Point(509, 9);
		textBox5.Location = location;
		this.txtCreditPayment.Name = "txtCreditPayment";
		this.txtCreditPayment.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtCreditPayment;
		size = new System.Drawing.Size(167, 33);
		textBox6.Size = size;
		this.txtCreditPayment.TabIndex = 2;
		this.txtCreditPayment.TabStop = false;
		this.txtCreditPayment.Text = "0";
		this.txtCreditPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtBillAmount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtBillAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtBillAmount;
		location = new System.Drawing.Point(119, 12);
		textBox7.Location = location;
		this.txtBillAmount.Name = "txtBillAmount";
		this.txtBillAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtBillAmount;
		size = new System.Drawing.Size(236, 33);
		textBox8.Size = size;
		this.txtBillAmount.TabIndex = 0;
		this.txtBillAmount.TabStop = false;
		this.txtBillAmount.Text = "0";
		this.txtBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblBalance.AutoSize = true;
		this.lblBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblBalance;
		location = new System.Drawing.Point(364, 14);
		label5.Location = location;
		this.lblBalance.Name = "lblBalance";
		System.Windows.Forms.Label label6 = this.lblBalance;
		size = new System.Drawing.Size(65, 20);
		label6.Size = size;
		this.lblBalance.TabIndex = 5;
		this.lblBalance.Text = "Change";
		this.TextBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TextBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.TextBox8;
		location = new System.Drawing.Point(485, 11);
		textBox9.Location = location;
		this.TextBox8.Name = "TextBox8";
		this.TextBox8.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.TextBox8;
		size = new System.Drawing.Size(189, 33);
		textBox10.Size = size;
		this.TextBox8.TabIndex = 1;
		this.TextBox8.TabStop = false;
		this.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ddlCreditCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ddlCreditCard.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.ddlCreditCard.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCreditCard;
		location = new System.Drawing.Point(8, 548);
		comboBox.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCreditCard;
		size = new System.Drawing.Size(148, 21);
		comboBox2.Size = size;
		this.ddlCreditCard.TabIndex = 99;
		this.ddlCreditCard.Visible = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.CurrencyPanel);
		this.GroupBox1.Controls.Add(this.grdCashTenders);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtCreditPayment);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtCashPayment);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 412);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(685, 220);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.CurrencyPanel.Controls.Add(this.LblCurrencyChange);
		this.CurrencyPanel.Controls.Add(this.CmbCurrency);
		this.CurrencyPanel.Controls.Add(this.lblCurrency);
		this.CurrencyPanel.Controls.Add(this.lblDenomination);
		this.CurrencyPanel.Controls.Add(this.txtDenomination);
		System.Windows.Forms.Panel currencyPanel = this.CurrencyPanel;
		location = new System.Drawing.Point(6, 172);
		currencyPanel.Location = location;
		this.CurrencyPanel.Name = "CurrencyPanel";
		System.Windows.Forms.Panel currencyPanel2 = this.CurrencyPanel;
		size = new System.Drawing.Size(349, 43);
		currencyPanel2.Size = size;
		this.CurrencyPanel.TabIndex = 10;
		this.CurrencyPanel.Visible = false;
		this.LblCurrencyChange.AutoSize = true;
		this.LblCurrencyChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LblCurrencyChange.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label lblCurrencyChange = this.LblCurrencyChange;
		location = new System.Drawing.Point(425, 10);
		lblCurrencyChange.Location = location;
		this.LblCurrencyChange.Name = "LblCurrencyChange";
		System.Windows.Forms.Label lblCurrencyChange2 = this.LblCurrencyChange;
		size = new System.Drawing.Size(0, 17);
		lblCurrencyChange2.Size = size;
		this.LblCurrencyChange.TabIndex = 102;
		this.CmbCurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 16f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CmbCurrency.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cmbCurrency = this.CmbCurrency;
		location = new System.Drawing.Point(74, 4);
		cmbCurrency.Location = location;
		this.CmbCurrency.Name = "CmbCurrency";
		System.Windows.Forms.ComboBox cmbCurrency2 = this.CmbCurrency;
		size = new System.Drawing.Size(99, 33);
		cmbCurrency2.Size = size;
		this.CmbCurrency.TabIndex = 13;
		this.lblCurrency.AutoSize = true;
		this.lblCurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblCurrency;
		location = new System.Drawing.Point(0, 10);
		label7.Location = location;
		this.lblCurrency.Name = "lblCurrency";
		System.Windows.Forms.Label label8 = this.lblCurrency;
		size = new System.Drawing.Size(72, 20);
		label8.Size = size;
		this.lblCurrency.TabIndex = 12;
		this.lblCurrency.Text = "Currency";
		this.lblDenomination.AutoSize = true;
		this.lblDenomination.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblDenomination;
		location = new System.Drawing.Point(214, 10);
		label9.Location = location;
		this.lblDenomination.Name = "lblDenomination";
		System.Windows.Forms.Label label10 = this.lblDenomination;
		size = new System.Drawing.Size(65, 20);
		label10.Size = size;
		this.lblDenomination.TabIndex = 11;
		this.lblDenomination.Text = "Amount";
		this.txtDenomination.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDenomination.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtDenomination;
		location = new System.Drawing.Point(281, 4);
		textBox11.Location = location;
		this.txtDenomination.Name = "txtDenomination";
		System.Windows.Forms.TextBox textBox12 = this.txtDenomination;
		size = new System.Drawing.Size(57, 33);
		textBox12.Size = size;
		this.txtDenomination.TabIndex = 10;
		this.txtDenomination.Text = "1";
		this.txtDenomination.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grdCashTenders.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCashTenders.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdCashTenders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCashTenders.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdCashTenders;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdCashTenders.Name = "grdCashTenders";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdCashTenders;
		size = new System.Drawing.Size(671, 117);
		gridEX2.Size = size;
		this.grdCashTenders.TabIndex = 1;
		this.TextBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.TextBox1;
		location = new System.Drawing.Point(119, 11);
		textBox13.Location = location;
		this.TextBox1.Name = "TextBox1";
		this.TextBox1.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.TextBox1;
		size = new System.Drawing.Size(189, 33);
		textBox14.Size = size;
		this.TextBox1.TabIndex = 0;
		this.TextBox1.TabStop = false;
		this.TextBox1.Text = "0";
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(6, 14);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(110, 20);
		label12.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Total Payment";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(629, 9);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Tag = "Hide Text";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(570, 9);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 3;
		this.btnSave.Tag = "Hide Text";
		this.btnSave.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(706, 1000);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.FlowLayoutPanel1);
		this.TabPage1.Controls.Add(this.ddlCreditCard);
		this.TabPage1.Controls.Add(this.txtCreditCardPayment);
		this.TabPage1.Controls.Add(this.Label4);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(698, 974);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Payment Information";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox6);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox2);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox7);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox3);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox1);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox9);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox4);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox8);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox5);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(3, 6);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(688, 861);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 1;
		this.GroupBox6.Controls.Add(this.LinkLabel1);
		this.GroupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(683, 38);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 5;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Visible = false;
		this.LinkLabel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.LinkLabel1.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel1;
		location = new System.Drawing.Point(552, 16);
		linkLabel.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel1;
		size = new System.Drawing.Size(117, 20);
		linkLabel2.Size = size;
		this.LinkLabel1.TabIndex = 0;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "Show Gift Card";
		this.GroupBox2.Controls.Add(this.SearchManualGiftCard);
		this.GroupBox2.Controls.Add(this.RadioButtonToSearchByPhoneNoGiftCard);
		this.GroupBox2.Controls.Add(this.RadioButtonManualSearchGiftCard);
		this.GroupBox2.Controls.Add(this.RadioButtonScanGiftCard);
		this.GroupBox2.Controls.Add(this.btnGiftCardManual);
		this.GroupBox2.Controls.Add(this.GridEX1);
		this.GroupBox2.Controls.Add(this.txtCardBalance);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.txtScanCard);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 47);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(683, 220);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button searchManualGiftCard = this.SearchManualGiftCard;
		location = new System.Drawing.Point(603, 17);
		searchManualGiftCard.Location = location;
		this.SearchManualGiftCard.Name = "SearchManualGiftCard";
		System.Windows.Forms.Button searchManualGiftCard2 = this.SearchManualGiftCard;
		size = new System.Drawing.Size(73, 32);
		searchManualGiftCard2.Size = size;
		this.SearchManualGiftCard.TabIndex = 103;
		this.SearchManualGiftCard.Text = "Search";
		this.ToolTip2.SetToolTip(this.SearchManualGiftCard, "Load the next unused gift card");
		this.SearchManualGiftCard.UseVisualStyleBackColor = true;
		this.RadioButtonToSearchByPhoneNoGiftCard.AutoSize = true;
		this.RadioButtonToSearchByPhoneNoGiftCard.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButtonToSearchByPhoneNoGiftCard = this.RadioButtonToSearchByPhoneNoGiftCard;
		location = new System.Drawing.Point(266, 25);
		radioButtonToSearchByPhoneNoGiftCard.Location = location;
		this.RadioButtonToSearchByPhoneNoGiftCard.Name = "RadioButtonToSearchByPhoneNoGiftCard";
		System.Windows.Forms.RadioButton radioButtonToSearchByPhoneNoGiftCard2 = this.RadioButtonToSearchByPhoneNoGiftCard;
		size = new System.Drawing.Size(97, 24);
		radioButtonToSearchByPhoneNoGiftCard2.Size = size;
		this.RadioButtonToSearchByPhoneNoGiftCard.TabIndex = 102;
		this.RadioButtonToSearchByPhoneNoGiftCard.Text = "Phone No";
		this.RadioButtonToSearchByPhoneNoGiftCard.UseVisualStyleBackColor = true;
		this.RadioButtonManualSearchGiftCard.AutoSize = true;
		this.RadioButtonManualSearchGiftCard.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButtonManualSearchGiftCard = this.RadioButtonManualSearchGiftCard;
		location = new System.Drawing.Point(129, 25);
		radioButtonManualSearchGiftCard.Location = location;
		this.RadioButtonManualSearchGiftCard.Name = "RadioButtonManualSearchGiftCard";
		System.Windows.Forms.RadioButton radioButtonManualSearchGiftCard2 = this.RadioButtonManualSearchGiftCard;
		size = new System.Drawing.Size(79, 24);
		radioButtonManualSearchGiftCard2.Size = size;
		this.RadioButtonManualSearchGiftCard.TabIndex = 101;
		this.RadioButtonManualSearchGiftCard.Text = "Manual";
		this.RadioButtonManualSearchGiftCard.UseVisualStyleBackColor = true;
		this.RadioButtonScanGiftCard.AutoSize = true;
		this.RadioButtonScanGiftCard.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RadioButtonScanGiftCard.Checked = true;
		System.Windows.Forms.RadioButton radioButtonScanGiftCard = this.RadioButtonScanGiftCard;
		location = new System.Drawing.Point(4, 25);
		radioButtonScanGiftCard.Location = location;
		this.RadioButtonScanGiftCard.Name = "RadioButtonScanGiftCard";
		System.Windows.Forms.RadioButton radioButtonScanGiftCard2 = this.RadioButtonScanGiftCard;
		size = new System.Drawing.Size(64, 24);
		radioButtonScanGiftCard2.Size = size;
		this.RadioButtonScanGiftCard.TabIndex = 100;
		this.RadioButtonScanGiftCard.TabStop = true;
		this.RadioButtonScanGiftCard.Text = "Scan";
		this.RadioButtonScanGiftCard.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnGiftCardManual;
		location = new System.Drawing.Point(624, 53);
		button5.Location = location;
		this.btnGiftCardManual.Name = "btnGiftCardManual";
		System.Windows.Forms.Button button6 = this.btnGiftCardManual;
		size = new System.Drawing.Size(52, 32);
		button6.Size = size;
		this.btnGiftCardManual.TabIndex = 5;
		this.btnGiftCardManual.Text = "...";
		this.ToolTip2.SetToolTip(this.btnGiftCardManual, "Load the next unused gift card");
		this.btnGiftCardManual.UseVisualStyleBackColor = true;
		this.btnGiftCardManual.Visible = false;
		this.GridEX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(4, 91);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(673, 123);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 4;
		this.txtCardBalance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCardBalance.Enabled = false;
		this.txtCardBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtCardBalance;
		location = new System.Drawing.Point(155, 94);
		textBox15.Location = location;
		this.txtCardBalance.Name = "txtCardBalance";
		System.Windows.Forms.TextBox textBox16 = this.txtCardBalance;
		size = new System.Drawing.Size(522, 33);
		textBox16.Size = size;
		this.txtCardBalance.TabIndex = 1;
		this.txtCardBalance.Text = "0";
		this.txtCardBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(6, 98);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(134, 20);
		label14.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Available Balance";
		this.txtScanCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtScanCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtScanCard;
		location = new System.Drawing.Point(155, 52);
		textBox17.Location = location;
		this.txtScanCard.Name = "txtScanCard";
		this.txtScanCard.ShortcutsEnabled = false;
		System.Windows.Forms.TextBox textBox18 = this.txtScanCard;
		size = new System.Drawing.Size(463, 33);
		textBox18.Size = size;
		this.txtScanCard.TabIndex = 0;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(6, 57);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(43, 20);
		label16.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Card";
		this.GroupBox7.Controls.Add(this.txtNetBlnc);
		this.GroupBox7.Controls.Add(this.Label10);
		this.GroupBox7.Controls.Add(this.rdoFixedDen);
		this.GroupBox7.Controls.Add(this.txtAmount);
		this.GroupBox7.Controls.Add(this.rdoOpen);
		this.GroupBox7.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox7;
		location = new System.Drawing.Point(3, 273);
		groupBox7.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox7;
		size = new System.Drawing.Size(683, 73);
		groupBox8.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.txtNetBlnc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtNetBlnc.Enabled = false;
		this.txtNetBlnc.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtNetBlnc;
		location = new System.Drawing.Point(485, 35);
		textBox19.Location = location;
		this.txtNetBlnc.Name = "txtNetBlnc";
		System.Windows.Forms.TextBox textBox20 = this.txtNetBlnc;
		size = new System.Drawing.Size(189, 33);
		textBox20.Size = size;
		this.txtNetBlnc.TabIndex = 1;
		this.txtNetBlnc.Text = "0";
		this.txtNetBlnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(351, 39);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(96, 20);
		label18.Size = size;
		this.Label10.TabIndex = 9;
		this.Label10.Text = "Net Balance";
		this.rdoFixedDen.AutoSize = true;
		this.rdoFixedDen.Checked = true;
		this.rdoFixedDen.Enabled = false;
		this.rdoFixedDen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.rdoFixedDen;
		location = new System.Drawing.Point(119, 7);
		radioButton.Location = location;
		this.rdoFixedDen.Name = "rdoFixedDen";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoFixedDen;
		size = new System.Drawing.Size(168, 24);
		radioButton2.Size = size;
		this.rdoFixedDen.TabIndex = 5;
		this.rdoFixedDen.TabStop = true;
		this.rdoFixedDen.Text = "Fixed Denomination";
		this.rdoFixedDen.UseVisualStyleBackColor = true;
		this.txtAmount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtAmount;
		location = new System.Drawing.Point(119, 35);
		textBox21.Location = location;
		this.txtAmount.MaxLength = 20;
		this.txtAmount.Name = "txtAmount";
		this.txtAmount.ShortcutsEnabled = false;
		System.Windows.Forms.TextBox textBox22 = this.txtAmount;
		size = new System.Drawing.Size(189, 33);
		textBox22.Size = size;
		this.txtAmount.TabIndex = 0;
		this.txtAmount.Text = "0";
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.rdoOpen.AutoSize = true;
		this.rdoOpen.Enabled = false;
		this.rdoOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.rdoOpen;
		location = new System.Drawing.Point(354, 7);
		radioButton3.Location = location;
		this.rdoOpen.Name = "rdoOpen";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoOpen;
		size = new System.Drawing.Size(66, 24);
		radioButton4.Size = size;
		this.rdoOpen.TabIndex = 6;
		this.rdoOpen.Text = "Open";
		this.rdoOpen.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(6, 39);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(61, 20);
		label20.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "Top Up";
		this.GroupBox3.Controls.Add(this.ChkMachineConfig);
		this.GroupBox3.Controls.Add(this.chkCurrency);
		this.GroupBox3.Controls.Add(this.Label9);
		this.GroupBox3.Controls.Add(this.txtBillAmount);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(3, 352);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(685, 54);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox chkMachineConfig = this.ChkMachineConfig;
		location = new System.Drawing.Point(368, 19);
		chkMachineConfig.Location = location;
		this.ChkMachineConfig.Name = "ChkMachineConfig";
		System.Windows.Forms.CheckBox chkMachineConfig2 = this.ChkMachineConfig;
		size = new System.Drawing.Size(191, 17);
		chkMachineConfig2.Size = size;
		this.ChkMachineConfig.TabIndex = 102;
		this.ChkMachineConfig.Text = "Disabled Machine Configuration";
		this.ChkMachineConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCurrency;
		location = new System.Drawing.Point(570, 18);
		checkBox.Location = location;
		this.chkCurrency.Name = "chkCurrency";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCurrency;
		size = new System.Drawing.Size(106, 17);
		checkBox2.Size = size;
		this.chkCurrency.TabIndex = 0;
		this.chkCurrency.Text = "Foreign Currency";
		this.chkCurrency.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(6, 14);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(89, 20);
		label22.Size = size;
		this.Label9.TabIndex = 101;
		this.Label9.Text = "Bill Amount";
		this.GroupBox9.Controls.Add(this.Label8);
		this.GroupBox9.Controls.Add(this.txtGftCardPay);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox9;
		location = new System.Drawing.Point(3, 638);
		groupBox11.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox9;
		size = new System.Drawing.Size(683, 56);
		groupBox12.Size = size;
		this.GroupBox9.TabIndex = 5;
		this.GroupBox9.TabStop = false;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(6, 13);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(139, 20);
		label24.Size = size;
		this.Label8.TabIndex = 8;
		this.Label8.Text = "Gift Card Payment";
		this.txtGftCardPay.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGftCardPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtGftCardPay;
		location = new System.Drawing.Point(155, 12);
		textBox23.Location = location;
		this.txtGftCardPay.Name = "txtGftCardPay";
		this.txtGftCardPay.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtGftCardPay;
		size = new System.Drawing.Size(517, 33);
		textBox24.Size = size;
		this.txtGftCardPay.TabIndex = 0;
		this.txtGftCardPay.TabStop = false;
		this.txtGftCardPay.Text = "0";
		this.txtGftCardPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.TextBox1);
		this.GroupBox4.Controls.Add(this.lblBalance);
		this.GroupBox4.Controls.Add(this.TextBox8);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(3, 700);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(683, 52);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 6;
		this.GroupBox4.TabStop = false;
		this.GroupBox8.Controls.Add(this.TextBoxForCustomerNameGiftCard);
		this.GroupBox8.Controls.Add(this.LabelForCustomerNameGiftCard);
		this.GroupBox8.Controls.Add(this.txtPhnNo);
		this.GroupBox8.Controls.Add(this.lblPhn);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox8;
		location = new System.Drawing.Point(3, 758);
		groupBox15.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox8;
		size = new System.Drawing.Size(683, 51);
		groupBox16.Size = size;
		this.GroupBox8.TabIndex = 101;
		this.GroupBox8.TabStop = false;
		this.TextBoxForCustomerNameGiftCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBoxForCustomerNameGiftCard = this.TextBoxForCustomerNameGiftCard;
		location = new System.Drawing.Point(442, 12);
		textBoxForCustomerNameGiftCard.Location = location;
		this.TextBoxForCustomerNameGiftCard.MaxLength = 50;
		this.TextBoxForCustomerNameGiftCard.Name = "TextBoxForCustomerNameGiftCard";
		System.Windows.Forms.TextBox textBoxForCustomerNameGiftCard2 = this.TextBoxForCustomerNameGiftCard;
		size = new System.Drawing.Size(230, 33);
		textBoxForCustomerNameGiftCard2.Size = size;
		this.TextBoxForCustomerNameGiftCard.TabIndex = 10;
		this.LabelForCustomerNameGiftCard.AutoSize = true;
		this.LabelForCustomerNameGiftCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label labelForCustomerNameGiftCard = this.LabelForCustomerNameGiftCard;
		location = new System.Drawing.Point(319, 17);
		labelForCustomerNameGiftCard.Location = location;
		this.LabelForCustomerNameGiftCard.Name = "LabelForCustomerNameGiftCard";
		System.Windows.Forms.Label labelForCustomerNameGiftCard2 = this.LabelForCustomerNameGiftCard;
		size = new System.Drawing.Size(124, 20);
		labelForCustomerNameGiftCard2.Size = size;
		this.LabelForCustomerNameGiftCard.TabIndex = 9;
		this.LabelForCustomerNameGiftCard.Text = "Customer Name";
		this.txtPhnNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtPhnNo;
		location = new System.Drawing.Point(88, 12);
		textBox25.Location = location;
		this.txtPhnNo.MaxLength = 50;
		this.txtPhnNo.Name = "txtPhnNo";
		System.Windows.Forms.TextBox textBox26 = this.txtPhnNo;
		size = new System.Drawing.Size(230, 33);
		textBox26.Size = size;
		this.txtPhnNo.TabIndex = 8;
		this.lblPhn.AutoSize = true;
		this.lblPhn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.lblPhn;
		location = new System.Drawing.Point(6, 17);
		label25.Location = location;
		this.lblPhn.Name = "lblPhn";
		System.Windows.Forms.Label label26 = this.lblPhn;
		size = new System.Drawing.Size(83, 20);
		label26.Size = size;
		this.lblPhn.TabIndex = 7;
		this.lblPhn.Text = "Phone No.";
		this.GroupBox5.Controls.Add(this.btnOSK);
		this.GroupBox5.Controls.Add(this.btnPrint);
		this.GroupBox5.Controls.Add(this.btnSave);
		this.GroupBox5.Controls.Add(this.btnExit);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(3, 815);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(683, 67);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 4;
		this.GroupBox5.TabStop = false;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnOSK;
		location = new System.Drawing.Point(448, 9);
		button7.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button8 = this.btnOSK;
		size = new System.Drawing.Size(111, 44);
		button8.Size = size;
		this.btnOSK.TabIndex = 26;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnPrint.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrint;
		location = new System.Drawing.Point(9, 7);
		button9.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button10 = this.btnPrint;
		size = new System.Drawing.Size(52, 50);
		button10.Size = size;
		this.btnPrint.TabIndex = 5;
		this.btnPrint.Tag = "";
		this.btnPrint.Text = "Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Visible = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(7, 585);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(100, 13);
		label28.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Other Tender Total:";
		this.Label4.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(705, 933);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(349, 324);
		this.MinimumSize = size;
		this.Name = "frmPaymetOptions";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Payment Tender";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.CurrencyPanel.ResumeLayout(false);
		this.CurrencyPanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCashTenders).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmPaymetOptions_Load(object sender, EventArgs e)
	{
		try
		{
			isAmountColumneditable = true;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
			IsFormLoaded = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				if (string.IsNullOrEmpty(IntegeratedMachineName))
				{
					ChkMachineConfig.Visible = false;
					TextBox textBox = txtBillAmount;
					System.Drawing.Size size = new System.Drawing.Size(440, 33);
					textBox.Size = size;
				}
				else
				{
					ChkMachineConfig.Visible = true;
				}
				DataTable dataTable = new DataTable();
				CmbCurrency.DisplayMember = "Currency Name";
				CmbCurrency.ValueMember = "Currency ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString()]).Copy();
				CmbCurrency.DataSource = dataTable;
				lblDenomination.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				txtDenomination.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				lblCurrency.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				CmbCurrency.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				txtAmount.Enabled = true;
				txtBillAmount.Enabled = true;
				GroupBox1.Enabled = true;
				GroupBox4.Enabled = true;
				GroupBox8.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
				{
					MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails = null;
					txtCashPayment.Text = Conversions.ToString(0);
					TextBox1.Text = Conversions.ToString(0);
					TextBox8.Text = Conversions.ToString(0);
					btnSave.Enabled = true;
					btnPrint.Visible = true;
					GroupBox6.Visible = false;
					Text = "Gift Card Top Up";
					GridEX1.Visible = true;
					System.Drawing.Size size2 = new System.Drawing.Size(683, 300);
					GroupBox2.Size = size2;
					GridEX gridEX = GridEX1;
					System.Drawing.Size size = new System.Drawing.Size(683, 200);
					gridEX.Size = size;
					TabControl1.TabPages[0].Text = "Gift Card Top Up";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0)
					{
						txtAmount.Text = topUpAmount;
						txtAmount.Enabled = false;
						txtBillAmount.Enabled = false;
						GroupBox1.Enabled = false;
						GroupBox4.Enabled = false;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
				{
					GroupBox6.Visible = true;
					GridEX1.Visible = true;
					System.Drawing.Size size3 = new System.Drawing.Size(683, 200);
					GroupBox2.Size = size3;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0)
					{
						txtScanCard.Enabled = false;
						txtGftCardPay.Enabled = false;
					}
					else
					{
						txtScanCard.Enabled = true;
						txtGftCardPay.Enabled = true;
					}
				}
			}
			FillCombos();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
				{
					GiftCardNoString = txtScanCard.Text;
					GiftCardBlnc = new decimal(Conversion.Val(txtCardBalance.Text));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0)
					{
						if (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) != 0.0)
						{
							txtCashPayment.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtBillAmount.Text) - (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox8.Text.ToString().Replace(",", ""))), global::Utility.Utility.gintAmountRound));
						}
						else if (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) != 0.0)
						{
							txtCashPayment.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtBillAmount.Text) - (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox8.Text.ToString().Replace(",", ""))), global::Utility.Utility.gintAmountRound));
						}
						else
						{
							txtCashPayment.Text = Conversions.ToString(Conversion.Val(txtBillAmount.Text.ToString().Replace(",", "")));
						}
					}
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0) | (_SaleId > 0))
				{
					if (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) != 0.0)
					{
						txtCashPayment.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtBillAmount.Text) - (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox8.Text.ToString().Replace(",", ""))), global::Utility.Utility.gintAmountRound));
					}
					else
					{
						txtCashPayment.Text = txtBillAmount.Text;
					}
				}
			}
			txtCashPayment.Focus();
			txtCashPayment.SelectAll();
			if ((((!_EnforceCreditLimit) ? 1u : 0u) | (uint)((_AllowCreditSale && decimal.Compare(CreditLimit, 0m) > 0) ? 1 : 0)) != 0)
			{
				txtCreditPayment.ReadOnly = false;
				txtCreditPayment.TabStop = true;
			}
			else
			{
				txtCreditPayment.ReadOnly = true;
				txtCreditPayment.TabStop = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				CalculateTotal();
			}
			IsFormLoaded = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				Label9.Font = new Font(Label9.Font.FontFamily, 11f, FontStyle.Bold);
				txtBillAmount.Font = new Font(txtBillAmount.Font.FontFamily, 17f, FontStyle.Bold);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) == 0)
				{
					GroupBox2.Visible = false;
					GroupBox7.Visible = false;
					Height = 500;
					lblPhn.Visible = false;
					GroupBox8.Visible = false;
					GroupBox9.Visible = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
				{
					GroupBox2.Visible = true;
					GroupBox2.Visible = true;
					GroupBox3.Visible = false;
					Label5.Visible = false;
					txtCreditPayment.Visible = false;
					GroupBox1.Height = 165;
					GroupBox9.Visible = false;
					Height = 900;
					DataTable dataTable2 = new DataTable();
					dataTable2.Columns.Add("Card No.", typeof(string));
					dataTable2.Columns.Add("Denomination", typeof(string));
					dataTable2.Columns.Add("Available Balance", typeof(decimal));
					dataTable2.Columns.Add("Top-up Amount", typeof(decimal));
					dataTable2.Columns.Add("Net Balance", typeof(decimal));
					dataTable2.Columns.Add("GftCardID", typeof(int));
					dataTable2.Columns.Add("GftCardNo", typeof(int));
					dataTable2.Columns.Add("Net Balance Temp", typeof(decimal));
					GridEX1.FilterMode = FilterMode.None;
					GridEX1.DataSource = dataTable2;
					GridEX1.RetrieveStructure();
					ApplyTopUpGridSettings();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
				{
					GroupBox2.Visible = false;
					GroupBox7.Visible = false;
					Height = 520;
					lblPhn.Visible = false;
					GroupBox8.Visible = false;
					GroupBox9.Visible = false;
					if (dtGiftCardPayment == null)
					{
						DataTable dataTable3 = new DataTable();
						dataTable3.Columns.Add("Card No.", typeof(string));
						dataTable3.Columns.Add("Available Balance", typeof(decimal));
						dataTable3.Columns.Add("Amount", typeof(decimal));
						dataTable3.Columns.Add("GftCardID", typeof(int));
						dataTable3.Columns.Add("GftCardNo", typeof(int));
						GridEX1.FilterMode = FilterMode.None;
						GridEX1.DataSource = dataTable3;
						GridEX1.RetrieveStructure();
						ApplyGftCardGridSettings();
					}
					else
					{
						GridEX1.DataSource = dtGiftCardPayment;
						GridEX1.RetrieveStructure();
						ApplyGftCardGridSettings();
					}
					if (dtGiftCardPayment != null && dtGiftCardPayment.Rows.Count > 0)
					{
						LinkLabel1_Click(null, null);
					}
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SupplierPayment", TextCompare: false) == 0)
			{
				GroupBox2.Visible = false;
				GroupBox7.Visible = false;
				GroupBox3.Visible = false;
				GroupBox8.Visible = false;
				GroupBox9.Visible = false;
				TextBox8.Visible = false;
				lblBalance.Visible = false;
				Label5.Visible = false;
				txtCreditPayment.Visible = false;
				string left = MyProject.Forms.frmSupplierPayments.txtPaymentAmount.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
				{
					CalculateTotal();
					txtCashPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(MyProject.Forms.frmSupplierPayments.txtPaymentAmount.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox1.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
				}
				else
				{
					txtCashPayment.Text = MyProject.Forms.frmSupplierPayments.txtNetPayables.Text;
					TextBox1.Text = txtCashPayment.Text;
				}
				grdCashTenders.Height = 140;
				GroupBox4.Height = 55;
				Height = 440;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerReceipt", TextCompare: false) == 0)
			{
				GroupBox2.Visible = false;
				GroupBox7.Visible = false;
				GroupBox8.Visible = false;
				GroupBox9.Visible = false;
				GroupBox3.Visible = false;
				TextBox8.Visible = false;
				lblBalance.Visible = false;
				Label5.Visible = false;
				txtCreditPayment.Visible = false;
				string left2 = MyProject.Forms.frmCustomerReceipt.txtReceiptAmt.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "0", TextCompare: false) != 0)
				{
					CalculateTotal();
					txtCashPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(MyProject.Forms.frmCustomerReceipt.txtReceiptAmt.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox1.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
				}
				else
				{
					txtCashPayment.Text = MyProject.Forms.frmCustomerReceipt.txtBalanceReceivable.Text;
					TextBox1.Text = txtCashPayment.Text;
				}
				grdCashTenders.Height = 140;
				GroupBox4.Height = 55;
				Height = 430;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SalespersonPayment", TextCompare: false) == 0)
			{
				GroupBox2.Visible = false;
				GroupBox7.Visible = false;
				GroupBox8.Visible = false;
				GroupBox9.Visible = false;
				GroupBox3.Visible = false;
				TextBox8.Visible = false;
				lblBalance.Visible = false;
				Label5.Visible = false;
				txtCreditPayment.Visible = false;
				string left3 = MyProject.Forms.frmSalespersonPayment.txtReceiptAmt.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left3, "0", TextCompare: false) != 0)
				{
					CalculateTotal();
					txtCashPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(MyProject.Forms.frmSalespersonPayment.txtReceiptAmt.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox1.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
				}
				else
				{
					txtCashPayment.Text = MyProject.Forms.frmSalespersonPayment.txtBalanceReceivable.Text;
					TextBox1.Text = txtCashPayment.Text;
				}
				grdCashTenders.Height = 140;
				GroupBox4.Height = 55;
				Height = 430;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerPayment", TextCompare: false) == 0)
			{
				GroupBox2.Visible = false;
				GroupBox7.Visible = false;
				GroupBox3.Visible = false;
				GroupBox8.Visible = false;
				GroupBox9.Visible = false;
				TextBox8.Visible = false;
				lblBalance.Visible = false;
				Label5.Visible = false;
				txtCreditPayment.Visible = false;
				string left4 = MyProject.Forms.frmCustomerPayment.txtPaymentAmt.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left4, "0", TextCompare: false) != 0)
				{
					CalculateTotal();
					txtCashPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(MyProject.Forms.frmCustomerPayment.txtPaymentAmt.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox1.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
				}
				else
				{
					txtCashPayment.Text = MyProject.Forms.frmCustomerPayment.txtBalancePayable.Text;
					TextBox1.Text = txtCashPayment.Text;
				}
				grdCashTenders.Height = 140;
				GroupBox4.Height = 55;
				Height = 430;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerAdvanceOrder", TextCompare: false) == 0)
			{
				GroupBox2.Visible = false;
				GroupBox7.Visible = false;
				GroupBox3.Visible = false;
				GroupBox8.Visible = false;
				GroupBox9.Visible = false;
				TextBox8.Visible = false;
				lblBalance.Visible = false;
				object left5 = MyProject.Forms.frmLaywaymgmt.txtPayment.Text;
				if (MyProject.Forms.frmLaywaymgmt.rdbDelivered.Checked)
				{
					Label5.Visible = true;
					txtCreditPayment.Visible = true;
					if (!MyProject.Forms.frmLaywaymgmt.optCredit.Enabled)
					{
						txtCreditPayment.Enabled = false;
					}
					else
					{
						txtCreditPayment.Enabled = true;
						txtCreditPayment.ReadOnly = false;
					}
					GroupBox4.Height = 55;
					Height = 500;
				}
				else
				{
					Label5.Visible = false;
					txtCreditPayment.Visible = false;
					grdCashTenders.Height = 140;
					GroupBox4.Height = 55;
					Height = 430;
				}
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left5, "", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left5, "0", TextCompare: false)))))
				{
					CalculateTotal();
					if (MyProject.Forms.frmLaywaymgmt.rdbDelivered.Checked)
					{
						txtCreditPayment.Text = Conversions.ToString(MyProject.Forms.frmLaywaymgmt.tendorCreditAmt);
						txtCashPayment.Text = Conversions.ToString(MyProject.Forms.frmLaywaymgmt.tendorCashAmt);
						TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					}
					else
					{
						txtCashPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(MyProject.Forms.frmLaywaymgmt.txtPayment.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox1.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
						TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) + Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					}
				}
				else
				{
					txtCashPayment.Text = MyProject.Forms.frmLaywaymgmt.txtBalance.Text;
					TextBox1.Text = txtCashPayment.Text;
				}
			}
			else
			{
				GroupBox3.Visible = true;
				TextBox8.Visible = true;
				lblBalance.Visible = true;
				Label5.Visible = true;
				txtCreditPayment.Visible = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
				{
					GroupBox3.Visible = false;
					GroupBox7.Visible = false;
				}
			}
			GroupBox2.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label10.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label9.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label8.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label7.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblBalance.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblPhn.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtScanCard.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAmount.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNetBlnc.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtBillAmount.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtCashPayment.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCreditPayment.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtGftCardPay.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			TextBox1.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			TextBox8.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtPhnNo.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			TextBoxForCustomerNameGiftCard.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			LabelForCustomerNameGiftCard.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			RadioButtonScanGiftCard.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			RadioButtonManualSearchGiftCard.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			RadioButtonToSearchByPhoneNoGiftCard.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			SearchManualGiftCard.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCardBalance.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			LinkLabel1.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
			rdoFixedDen.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			rdoOpen.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0 && CalledFromTouchView) ? true : false)
			{
				if (Conversion.Val(txtCashPayment.Text) != 0.0)
				{
					txtCashPayment.Focus();
					txtCashPayment.SelectAll();
					txtCashPayment.TabStop = true;
					txtCashPayment.TabIndex = 0;
				}
				else if (Conversion.Val(txtCreditPayment.Text) != 0.0)
				{
					txtCreditPayment.TabStop = true;
					txtCreditPayment.Focus();
					txtCreditPayment.SelectAll();
					txtCreditPayment.TabIndex = 0;
				}
			}
			if (CalledFromTouchView)
			{
				BackColor = ColorTranslator.FromHtml("#c9e2d7");
				TabControl1.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox1.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox2.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox3.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox4.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox5.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox6.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox7.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox8.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				GroupBox9.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				TabPage1.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				FlowLayoutPanel1.BackColor = ColorTranslator.FromHtml("#c9e2d7");
				CurrencyPanel.BackColor = ColorTranslator.FromHtml("#c9e2d7");
			}
			CenterToParent();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				if (MyProject.Forms.frmSaleAndReturn.CurrencyId != 0)
				{
					CurrencyPanel.Visible = true;
					CmbCurrency.SelectedValue = MyProject.Forms.frmSaleAndReturn.CurrencyId;
					GroupBox groupBox = GroupBox1;
					System.Drawing.Size size = new System.Drawing.Size(685, 198);
					groupBox.Size = size;
					txtCashPayment.Visible = false;
					Label2.Visible = false;
					txtDenomination.Text = Conversions.ToString(MyProject.Forms.frmSaleAndReturn.CurrencyDenomination);
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblcurrencyrates where currency_id = ", CmbCurrency.SelectedValue), " and End_date is null"));
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						CurrentCurrencyRate = Conversions.ToDouble(dataRow["Exchange_Rate"]);
						string text = "" + txtDenomination.Text + " " + CmbCurrency.Text + " are equal to " + Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate) + " local currency.";
						LblCurrencyChange.Text = text;
						txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate);
						CalculateTotal();
					}
					IsFirstTimeLoad = true;
					chkCurrency.Checked = true;
					IsFirstTimeLoad = false;
				}
				else
				{
					txtDenomination.Text = Conversions.ToString(1);
					GroupBox groupBox2 = GroupBox1;
					System.Drawing.Size size = new System.Drawing.Size(685, 161);
					groupBox2.Size = size;
					CurrencyPanel.Visible = false;
				}
			}
			else
			{
				chkCurrency.Visible = false;
				TextBox textBox2 = txtBillAmount;
				System.Drawing.Size size = new System.Drawing.Size(555, 33);
				textBox2.Size = size;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGiftCardManualLoading").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0)
				{
					btnGiftCardManual.Visible = false;
				}
				else
				{
					btnGiftCardManual.Visible = true;
				}
			}
			else
			{
				TextBox textBox3 = txtScanCard;
				System.Drawing.Size size = new System.Drawing.Size(628, 33);
				textBox3.Size = size;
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

	public void FillCombos()
	{
		try
		{
			if (_SaleId <= 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SupplierPayment", TextCompare: false) == 0)
				{
					if (MyProject.Forms.frmSupplierPayments.dtTenderPaymentDetails == null)
					{
						grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Save", 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
					}
					else
					{
						grdCashTenders.DataSource = MyProject.Forms.frmSupplierPayments.dtTenderPaymentDetails;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerReceipt", TextCompare: false) == 0)
				{
					if (MyProject.Forms.frmCustomerReceipt.dtTenderPaymentDetails == null)
					{
						grdCashTenders.DataSource = RuntimeHelpers.GetObjectValue(new CustomerReceiptDAL().GetCreditCards());
					}
					else
					{
						grdCashTenders.DataSource = MyProject.Forms.frmCustomerReceipt.dtTenderPaymentDetails;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SalespersonPayment", TextCompare: false) == 0)
				{
					if (MyProject.Forms.frmSalespersonPayment.dtTenderPaymentDetails == null)
					{
						grdCashTenders.DataSource = RuntimeHelpers.GetObjectValue(new CustomerReceiptDAL().GetCreditCards());
					}
					else
					{
						grdCashTenders.DataSource = MyProject.Forms.frmSalespersonPayment.dtTenderPaymentDetails;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerPayment", TextCompare: false) == 0)
				{
					if (MyProject.Forms.frmCustomerPayment.dtTenderPaymentDetails == null)
					{
						grdCashTenders.DataSource = RuntimeHelpers.GetObjectValue(new CustomerReceiptDAL().GetCreditCards());
					}
					else
					{
						grdCashTenders.DataSource = MyProject.Forms.frmCustomerPayment.dtTenderPaymentDetails;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerAdvanceOrder", TextCompare: false) == 0)
				{
					if (MyProject.Forms.frmLaywaymgmt.dtTenderPaymentDetails == null)
					{
						grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Save", 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
					}
					else
					{
						grdCashTenders.DataSource = MyProject.Forms.frmLaywaymgmt.dtTenderPaymentDetails;
					}
				}
				else if (MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails == null)
				{
					grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Save", 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedAccountName, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedMachineName, "PaySys (Malaysia)", TextCompare: false) == 0))
					{
						DataTable dataTable = new DataTable();
						if (grdCashTenders.DataSource != null)
						{
							dataTable = grdCashTenders.DataSource as DataTable;
							foreach (DataRow row in dataTable.Rows)
							{
								string left = Conversions.ToString(row["Credit Card"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, IntegeratedAccountName, TextCompare: false) == 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCashPayment.Text, NetTotal.ToString(), TextCompare: false) != 0) & (Convert.ToDouble(NetTotal) > Convert.ToDouble(txtCashPayment.Text))) && Conversions.ToDouble(NetTotal) - Convert.ToDouble(txtCashPayment.Text) > 0.0)
								{
									row["Amount"] = Conversions.ToDouble(NetTotal) - Convert.ToDouble(txtCashPayment.Text);
								}
							}
						}
						grdCashTenders.DataSource = dataTable;
						isAmountColumneditable = false;
					}
				}
				else
				{
					grdCashTenders.DataSource = MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails;
				}
			}
			else
			{
				if (MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails == null)
				{
					grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Update", _SaleId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
				}
				else
				{
					grdCashTenders.DataSource = MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails;
				}
				ChkMachineConfig.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedMachineName, "PaySys (Malaysia)", TextCompare: false) == 0)
			{
				isAmountColumneditable = false;
			}
			else
			{
				isAmountColumneditable = true;
			}
			grdCashTenders.RetrieveStructure();
			ApplyGridSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void CalculateTotal()
	{
		try
		{
			grdCashTenders.UpdateData();
			TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")) + Conversions.ToDouble(grdCashTenders.GetTotal(grdCashTenders.RootTable.Columns["Amount"], AggregateFunction.Sum).ToString().Replace(",", "")) + Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0))
			{
				TextBox8.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) - Conversion.Val(txtBillAmount.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
			{
				TextBox1.Text = Conversions.ToString(Math.Round(Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")) + Conversions.ToDouble(grdCashTenders.GetTotal(grdCashTenders.RootTable.Columns["Amount"], AggregateFunction.Sum).ToString().Replace(",", "")) + Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
				TextBox8.Text = Conversions.ToString(Math.Round(Conversion.Val(TextBox1.Text.ToString().Replace(",", "")) - Conversion.Val(txtAmount.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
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

	private void txtCashPayment_Leave(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCashPayment.Text, "", TextCompare: false) == 0)
			{
				txtCashPayment.Text = "0";
			}
			CalculateTotal();
			grdCashTenders.Focus();
			GridEXRow row = grdCashTenders.GetRow();
			if (row.RowIndex == 0)
			{
				grdCashTenders.Row = 0;
				grdCashTenders.Col = 2;
			}
			else
			{
				grdCashTenders.Col = 2;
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

	private void ddlCreditCard_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (IsFormLoaded)
			{
				if (ddlCreditCard.SelectedIndex > 0)
				{
					txtCreditCardPayment.ReadOnly = false;
					txtCreditCardPayment.TabStop = true;
				}
				else
				{
					txtCreditCardPayment.ReadOnly = true;
					txtCreditCardPayment.Text = Conversions.ToString(0);
					txtCreditCardPayment.TabStop = false;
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

	private void txtCreditCardPayment_Leave(object sender, EventArgs e)
	{
		try
		{
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditPayment_Leave(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				if (!Versioned.IsNumeric(txtCreditPayment.Text))
				{
					txtCreditPayment.Text = "0";
				}
				if ((_EnforceCreditLimit && Conversions.ToDouble(txtCreditPayment.Text) > Convert.ToDouble(_CreditLimit)) ? true : false)
				{
					txtCreditPayment.Text = Conversions.ToString(_CreditLimit);
				}
			}
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPaymetOptions_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				if (OSK != null)
				{
					if (!OSK.HasExited)
					{
						OSK.Kill();
					}
					else
					{
						btnExit_Click(this, null);
					}
				}
				else
				{
					btnExit_Click(this, null);
				}
			}
			else if (e.KeyCode == Keys.Return)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) == 0)
				{
					btnSave.Focus();
					btnSave_Click(this, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
			else if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave.Focus();
				btnSave.PerformClick();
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
			grdCashTenders.Update();
			grdCashTenders.RetrieveStructure();
			ApplyGridSetting();
			txtCreditCardPayment.Text = Conversions.ToString(grdCashTenders.GetTotal(grdCashTenders.RootTable.Columns["Amount"], AggregateFunction.Sum));
			DataRow dataRow = new DALReports().ReturnDataRow("select * from tbldefCards where id=" + Conversions.ToString(CardId) + "");
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["Is_Fixed_den"], true, TextCompare: false) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Card_status"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["Card_status"], "Sold", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgFixedDenominationCards"));
				txtCashPayment.Text = Conversions.ToString(Math.Round(0m, global::Utility.Utility.gintAmountRound));
				txtCashPayment.Enabled = false;
				grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
				btnSave.Enabled = false;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) == 0)
				{
					if ((Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) > 0.0 && Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) > Conversion.Val(txtBillAmount.Text.Replace(",", "").ToString())) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Total of credit and credit card must be less than invoice total");
						return;
					}
					if (!(Conversion.Val(txtBillAmount.Text.Replace(",", "")) < 0.0) && Conversion.Val(TextBox1.Text) < Conversion.Val(txtBillAmount.Text.Replace(",", "")))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidatePayment"));
						return;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
				{
					GiftCardRecords = (DataTable)GridEX1.DataSource;
					if (((DataTable)GridEX1.DataSource).Rows.Count < 1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgScanCard"));
						txtScanCard.Focus();
						return;
					}
					if (rdoOpen.Checked)
					{
						if (Conversions.ToDouble(txtAmount.Text) == Convert.ToDouble(Math.Round(0m, global::Utility.Utility.gintAmountRound)))
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgTopUpAmt"));
							return;
						}
						if (Conversions.ToDouble(txtAmount.Text) < 0.0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCardTopUpAmt"));
							return;
						}
					}
					if (Conversions.ToDouble(TextBox1.Text) < Conversions.ToDouble(txtAmount.Text))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgPayedAmountOfGC"));
						return;
					}
					if ((Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) > 0.0 && Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) > Conversion.Val(txtAmount.Text.Replace(",", "").ToString())) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGCCreditAndCreditCard"));
						return;
					}
					foreach (DataRow row in GiftCardRecords.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Top-up Amount"], 0, TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Any gift card's Top-up amount cannot be zero");
							return;
						}
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) != 0)
				{
					if ((Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) > 0.0 && Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) > Conversion.Val(txtBillAmount.Text.Replace(",", "").ToString())) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Total of credit ,credit card and gift card must be less than invoice total");
						return;
					}
					if (Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) > Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[1], AggregateFunction.Sum))))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCardAmt"));
						return;
					}
					dtGiftCardPayment = (DataTable)GridEX1.DataSource;
					if (!(Conversion.Val(txtBillAmount.Text.Replace(",", "")) < 0.0) && Conversion.Val(TextBox1.Text) < Conversion.Val(txtBillAmount.Text.Replace(",", "")))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidatePayment"));
						return;
					}
				}
				MyProject.Forms.frmSaleAndReturn.CurrencyId = Conversions.ToInteger(CmbCurrency.SelectedValue);
				MyProject.Forms.frmSaleAndReturn.CurrencyDenomination = Conversions.ToDouble(txtDenomination.Text);
				MyProject.Forms.frmSaleAndReturn.IsMachineSale = ChkMachineConfig.Checked;
			}
			DataTable dataTable = (DataTable)grdCashTenders.DataSource;
			string left = default(string);
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row2["Amount"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(row2["Amount"])) == 0.0 || 1 == 0)
				{
					continue;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Credit Card"], "FonePay", TextCompare: false))
				{
					if (!MyProject.Forms.frmSaleAndReturn.Visible)
					{
						return;
					}
					if (AddMobiePayments("FonePay"))
					{
						MyProject.Forms.frmSaleAndReturn.dtMobilePayment = dtMobilePayment;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Credit Card"], "543Pay", TextCompare: false))
				{
					trans543Pay = Conversions.ToDecimal(row2["Amount"]);
					if (!(MyProject.Forms.frmSaleAndReturn.Visible | MyProject.Forms.frmCustomerReceipt.Visible))
					{
						return;
					}
					if (AddMobiePayments("543Pay"))
					{
						MyProject.Forms.frmSaleAndReturn.dtMobilePayment = dtMobilePayment;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Credit Card"], "AlifShop", TextCompare: false))
				{
					AddMobiePayments("AlifShop");
					if (!AlifPayIntegration)
					{
						return;
					}
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Conversion.Val(txtBillAmount.Text.Replace(",", "")), row2["Amount"], TextCompare: false))))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("The payment through AlifShop cannot be more or less than the Invoice amount");
						return;
					}
					if (_SalePersonId == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("SalesPerson is not selected");
						return;
					}
					DataTable dataTable2 = new ShopEmployeeDAL().RegistrationNoExist(_SalePersonId, global::Utility.Utility.gobjUserShopID);
					foreach (DataRow row3 in dataTable2.Rows)
					{
						left = row3["registrationnumber"].ToString();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("SalesPerson is not registered");
						return;
					}
					MyProject.Forms.frmSaleAndReturn.AlifPay = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SupplierPayment", TextCompare: false) == 0)
				{
					MyProject.Forms.frmSupplierPayments.dtTenderPaymentDetails = dataTable;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerReceipt", TextCompare: false) == 0)
				{
					MyProject.Forms.frmCustomerReceipt.dtTenderPaymentDetails = dataTable;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SalespersonPayment", TextCompare: false) == 0)
				{
					MyProject.Forms.frmSalespersonPayment.dtTenderPaymentDetails = dataTable;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerPayment", TextCompare: false) == 0)
				{
					MyProject.Forms.frmCustomerPayment.dtTenderPaymentDetails = dataTable;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerAdvanceOrder", TextCompare: false) == 0)
				{
					MyProject.Forms.frmLaywaymgmt.dtTenderPaymentDetails = dataTable;
				}
				else
				{
					MyProject.Forms.frmSaleAndReturn.dtTenderPaymentDetails = dataTable;
				}
				ddlCreditCard.Tag = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["CreditCardId"]));
			}
			DialogResult = DialogResult.OK;
			Close();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SupplierPayment", TextCompare: false) == 0)
			{
				MyProject.Forms.frmSupplierPayments.isMultiPaymentSaveClick = true;
				CalculateTotal();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerReceipt", TextCompare: false) == 0)
			{
				MyProject.Forms.frmCustomerReceipt.isMultiPaymentSaveClick = true;
				CalculateTotal();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "SalespersonPayment", TextCompare: false) == 0)
			{
				MyProject.Forms.frmSalespersonPayment.isMultiPaymentSaveClick = true;
				CalculateTotal();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerPayment", TextCompare: false) == 0)
			{
				MyProject.Forms.frmCustomerPayment.isMultiPaymentSaveClick = true;
				CalculateTotal();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, "CustomerAdvanceOrder", TextCompare: false) == 0)
			{
				MyProject.Forms.frmLaywaymgmt.isMultiPaymentSaveClick = true;
				CalculateTotal();
			}
			else
			{
				MyProject.Forms.frmSaleAndReturn.isMultiPaymentSaveClick = true;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Update", _SaleId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void grdCashTenders_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdCashTenders.Update();
			txtCreditCardPayment.Text = Conversions.ToString(grdCashTenders.GetTotal(grdCashTenders.RootTable.Columns["Amount"], AggregateFunction.Sum));
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSetting()
	{
		try
		{
			TextBox8.Font = new Font(TextBox8.Font, FontStyle.Bold);
			grdCashTenders.RootTable.Columns["CreditCardId"].Visible = false;
			grdCashTenders.RootTable.Columns["Amount"].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdCashTenders.RootTable.Columns["Amount"].Width = 120;
			grdCashTenders.RootTable.Columns["Ref No"].Width = 85;
			grdCashTenders.RootTable.Columns["Ref No"].MaxLength = 50;
			grdCashTenders.RootTable.Columns["Amount"].TextAlignment = TextAlignment.Far;
			grdCashTenders.RootTable.Columns["Credit Card"].EditType = EditType.NoEdit;
			grdCashTenders.RootTable.Columns["Credit Card"].Selectable = false;
			grdCashTenders.RootTable.Columns["Credit Card"].Caption = "Machine Bank";
			grdCashTenders.RootTable.Columns["CardType"].FormatString = "";
			grdCashTenders.RootTable.Columns["CardType"].Visible = false;
			grdCashTenders.RootTable.Columns["CardType"].EditType = EditType.NoEdit;
			grdCashTenders.RootTable.Columns["CardNo"].FormatString = $"000000******0000";
			grdCashTenders.RootTable.Columns["CardNo"].EditType = EditType.TextBox;
			grdCashTenders.RootTable.Columns["CardNo"].InputMask = "000000XXXXXX0000";
			grdCashTenders.RootTable.Columns["CardNo"].Width = 120;
			grdCashTenders.RootTable.Columns["CardNo"].TextAlignment = TextAlignment.Far;
			grdCashTenders.RootTable.Columns["CardHolderName"].FormatString = "";
			grdCashTenders.RootTable.Columns["CardHolderName"].EditType = EditType.TextBox;
			grdCashTenders.RootTable.Columns["CardHolderName"].Width = 160;
			grdCashTenders.RootTable.Columns["Credit Card"].Width = 160;
			grdCashTenders.ColumnHeaders = InheritableBoolean.True;
			grdCashTenders.AllowColumnDrag = false;
			grdCashTenders.RootTable.Columns["Ref No"].Caption = "Card Type";
			grdCashTenders.RootTable.Columns["CardNo"].Caption = "Card No.";
			grdCashTenders.RootTable.Columns["CardHolderName"].Caption = "Card Holder Name";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(formLoadName, " ", TextCompare: false) == 0)
			{
				grdCashTenders.RootTable.Columns["FinjaCard"].FormatString = "";
				grdCashTenders.RootTable.Columns["FinjaCard"].EditType = EditType.NoEdit;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0), 1, TextCompare: false))
				{
					grdCashTenders.RootTable.Columns["FinjaCard"].Visible = true;
					grdCashTenders.RootTable.Columns["FinjaCard"].Caption = "Finja Card";
				}
				else
				{
					grdCashTenders.RootTable.Columns["FinjaCard"].Visible = false;
				}
			}
			grdCashTenders.FilterMode = FilterMode.None;
			grdCashTenders.TotalRow = InheritableBoolean.False;
			grdCashTenders.RecordNavigator = false;
			if (!isAmountColumneditable & !ChkMachineConfig.Checked)
			{
				grdCashTenders.RootTable.Columns["Amount"].EditType = EditType.NoEdit;
			}
			grdCashTenders.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdCashTenders.RootTable.RowHeight = 42;
			grdCashTenders.HeaderFormatStyle.FontSize = 13f;
			DataRow integratedMachineName = new ShopDeviceConfigDAL().GetIntegratedMachineName(ModUtlVariables.gObjUserInfo.POSCode);
			grdCashTenders.RootTable.Columns["Ref No"].EditType = EditType.DropDownList;
			grdCashTenders.RootTable.Columns["Ref No"].FilterEditType = FilterEditType.DropDownList;
			FetchCreditCardInfo();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdCashTenders_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Escape) | (e.KeyCode == Keys.Return))
			{
				grdCashTenders.UpdateData();
				if (grdCashTenders.Col == grdCashTenders.RootTable.Columns["CardHolderName"].Index)
				{
					GridEXRow row = grdCashTenders.GetRow();
					if ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdCashTenders.GetTotal(grdCashTenders.RootTable.Columns["Amount"], AggregateFunction.Sum))) == 0) & string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)))))
					{
						row.BeginEdit();
						row.Cells["CardHolderName"].Value = "";
						row.EndEdit();
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row.Cells["CardType"].Value)), 0, RuntimeHelpers.GetObjectValue(row.Cells["CardType"].Value)), 1, TextCompare: false))
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(row.Cells["Amount"].Value, 0, TextCompare: false), string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)))))))
						{
							string[] array = row.Cells["CardHolderName"].Value.ToString().Split('^');
							if (array.Length > 1)
							{
								string text = array[0].Trim().Replace("%", "").Replace("B", "")
									.Trim();
								string text2 = text.Substring(0, 6);
								text2 = text2.PadRight(12, 'X');
								string text3 = text.Substring(12);
								row.BeginEdit();
								row.Cells["CardNo"].Value = text2 + text3;
								row.Cells["CardHolderName"].Value = array[1].Trim().Replace("/", "");
								row.EndEdit();
							}
						}
						else if (string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(row.Cells["CardNo"].Value)))) | string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row.Cells["CardHolderName"].Value)), "", RuntimeHelpers.GetObjectValue(row.Cells["CardHolderName"].Value)))))
						{
							row.BeginEdit();
							row.Cells["CardNo"].Value = "";
							row.Cells["CardHolderName"].Value = "";
							row.EndEdit();
						}
					}
					else
					{
						row.BeginEdit();
						row.Cells["CardNo"].Value = "";
						row.Cells["CardHolderName"].Value = "";
						row.EndEdit();
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) == 0)
				{
					frmPaymetOptions_KeyDown(RuntimeHelpers.GetObjectValue(sender), e);
				}
				else
				{
					btnSave.Focus();
					btnSave_Click(this, null);
				}
			}
			else if (e.KeyCode == Keys.Tab)
			{
				if (checked(grdCashTenders.GetRow().RowIndex == grdCashTenders.RowCount - 1 && grdCashTenders.Col == grdCashTenders.RootTable.Columns.Count - 1) ? true : false)
				{
					if (!txtCreditPayment.ReadOnly)
					{
						txtCreditPayment.Focus();
					}
					else
					{
						btnSave.Focus();
					}
				}
			}
			else if (e.Control & (e.KeyCode == Keys.S))
			{
				grdCashTenders.UpdateData();
				btnSave.PerformClick();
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

	private void txtScanCard_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				GiftCardData(txtScanCard.Text);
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

	private string GiftCardValidation()
	{
		DataRow dataRow = new DALReports().ReturnDataRow("Select CardExpiryDate  from tblgiftcardledger inner join tbldefcards on tbldefcards.id=tblgiftcardLedger.cardID where cardID= " + Conversions.ToString(GiftCardID) + " and isnull(CardExpiryDate,getdate()) >=Getdate() and sale_id is null  ");
		string left = "";
		if (dataRow == null)
		{
			left = "Expired";
		}
		DataRow dataRow2 = new DALReports().ReturnDataRow("Select Sum(isnull(Top_up_Amt,0))  from tblgiftcardledger inner join tbldefcards on tbldefcards.id=tblgiftcardLedger.cardID where cardID= " + Conversions.ToString(GiftCardID) + "   ");
		string left2 = "";
		if (Conversion.Val(dataRow2[0].ToString() + "") == 0.0)
		{
			left2 = "Balance";
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Expired", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "", TextCompare: false) == 0))
		{
			return "Expired";
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Expired", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Balance", TextCompare: false) == 0))
		{
			return "Balance";
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Balance", TextCompare: false) == 0))
		{
			return "Balance";
		}
		return string.Empty;
	}

	public void GiftCardData(string CardNo)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CardNo, "", TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Invalid gift card");
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0 && GridEX1.RowCount == 1)
			{
				txtScanCard.Text = string.Empty;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) == 0)
			{
				txtAmount.Text = Conversions.ToString(0);
			}
			object obj = "";
			obj = ((!RadioButtonToSearchByPhoneNoGiftCard.Checked) ? (" where alternate_card_no='" + CardNo + "'") : (" where PhoneMobile='" + CardNo + "'"));
			decimal num = Conversions.ToDecimal(txtCashPayment.Text);
			txtCashPayment.Text = Conversions.ToString(0);
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select id,card_no,Card_Status,MemberName,PhoneMobile from tbldefcards ", obj), "")));
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[2])))
					{
						txtCashPayment.Enabled = false;
						grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
						btnSave.Enabled = false;
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgNotSoldCard"));
					}
					txtCashPayment.Enabled = true;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.TextBox;
					btnSave.Enabled = true;
				}
				CardId = Conversions.ToInteger(dataRow[0]);
				GiftCardID = Conversions.ToInteger(dataRow[0]);
				GiftCardNo = Conversions.ToInteger(dataRow[1]);
				txtPhnNo.Text = Conversions.ToString(dataRow[3]);
				TextBoxForCustomerNameGiftCard.Text = Conversions.ToString(dataRow[4]);
			}
			else
			{
				string[] array = CardNo.Split('-');
				if (array.Length < 3)
				{
					txtCashPayment.Enabled = false;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
					btnSave.Enabled = false;
					txtScanCard.Text = string.Empty;
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCard"));
				}
				DataRow dataRow2 = new DALReports().ReturnDataRow("select shop_id from tbldefshops where shopmembershipcode='" + array[0] + "'");
				if (dataRow2 == null)
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCard"));
				}
				DataRow dataRow3 = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select Id,card_status from tbldefcards where card_no='" + Conversions.ToString(Conversions.ToInteger(array[1])), "' and shop_id="), dataRow2[0]), "")));
				if (dataRow3 == null)
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCard"));
				}
				DataRow dataRow4 = new DALReports().ReturnDataRow("select * from tbldefcardtype where code='" + array[2] + "'");
				if ((dataRow2 == null) | (dataRow3 == null) | (dataRow4 == null))
				{
					txtCashPayment.Enabled = false;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
					btnSave.Enabled = false;
					txtScanCard.Text = string.Empty;
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCard"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])))
				{
					txtCashPayment.Enabled = false;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
					btnSave.Enabled = false;
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgNotSoldCard"));
				}
				if (dataRow3 == null)
				{
					txtCashPayment.Enabled = false;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.NoEdit;
					btnSave.Enabled = false;
					txtScanCard.Text = string.Empty;
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCard"));
				}
				CardId = Conversions.ToInteger(dataRow3[0]);
				GiftCardID = CardId;
				GiftCardNo = Conversions.ToInteger(array[1]);
			}
			DataTable dataTable = new DALReports().GetDataTable("select Region_id from tblGiftCardRegions where GiftCardType_id=(select Card_type_id from tbldefCards where id=" + Conversions.ToString(CardId) + ")");
			bool flag = false;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				DataRow dataRow5 = new DALReports().ReturnDataRow("select shop_type from tbldefshops where shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "");
				DataRow[] array2 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Region_id=", dataRow5[0]), "")));
				if (array2 != null && array2.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(array2[0][0], 0, TextCompare: false))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGiftCardRegionVal"));
				txtScanCard.Text = string.Empty;
				return;
			}
			DataRow dataRow6 = new DALReports().ReturnDataRow("select * from tbldefCards where id=" + Conversions.ToString(CardId) + "");
			if (dataRow6 != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow6["Is_Fixed_den"], true, TextCompare: false))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCreditNote"));
						txtScanCard.Text = string.Empty;
						return;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow6["Card_status"])))
					{
						rdoFixedDen.Checked = true;
						txtAmount.Enabled = false;
						TextBox textBox = txtAmount;
						Type typeFromHandle = typeof(Math);
						object[] array3 = new object[2];
						object[] array4 = array3;
						DataRow dataRow7 = dataRow6;
						DataRow dataRow8 = dataRow7;
						string columnName = "amount";
						array4[0] = RuntimeHelpers.GetObjectValue(dataRow8[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array5 = array3;
						object[] arguments = array5;
						bool[] array6 = new bool[2] { true, true };
						object obj2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array6);
						if (array6[0])
						{
							dataRow7[columnName] = RuntimeHelpers.GetObjectValue(array5[0]);
						}
						if (array6[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
						}
						textBox.Text = Conversions.ToString(obj2);
						TextBox textBox2 = txtCashPayment;
						Type typeFromHandle2 = typeof(Math);
						array5 = new object[2];
						object[] array7 = array5;
						dataRow7 = dataRow6;
						DataRow dataRow9 = dataRow7;
						columnName = "amount";
						array7[0] = RuntimeHelpers.GetObjectValue(dataRow9[columnName]);
						array5[1] = global::Utility.Utility.gintAmountRound;
						array3 = array5;
						object[] arguments2 = array3;
						array6 = new bool[2] { true, true };
						object obj3 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array6);
						if (array6[0])
						{
							dataRow7[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array6[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						textBox2.Text = Conversions.ToString(obj3);
						txtCardBalance.Text = Conversions.ToString(0);
						txtCardBalance.Enabled = false;
						txtCashPayment.Enabled = true;
						grdCashTenders.RootTable.Columns[2].EditType = EditType.TextBox;
						btnSave.Enabled = true;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow6["Card_status"], "Sold", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgFixedDenominationCards"));
						if (GridEX1.RowCount > 0)
						{
							GridEX1_CellUpdated(null, null);
						}
						CardId = 0;
						txtScanCard.Text = string.Empty;
						return;
					}
				}
				else
				{
					rdoOpen.Checked = true;
					txtCashPayment.Text = Conversions.ToString(Math.Round(0m, global::Utility.Utility.gintAmountRound));
					txtCardBalance.Text = Conversions.ToString(0);
					txtCardBalance.Enabled = false;
					grdCashTenders.RootTable.Columns[2].EditType = EditType.TextBox;
					btnSave.Enabled = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) == 0)
					{
						txtAmount.Enabled = true;
						txtAmount.Text = Conversions.ToString(Math.Round(0m, global::Utility.Utility.gintAmountRound));
						txtCashPayment.Enabled = true;
					}
					else
					{
						txtAmount_Leave(null, null);
					}
				}
				ModUtlGlobalFunctions.ShowProgressBar("Fetching card balance......");
				if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
					{
						string text = GiftCardValidation();
						if (text.ToString().Contains("Balance"))
						{
							ModUtlGlobalFunctions.EndProgressBar();
							txtScanCard.Text = string.Empty;
							rdoFixedDen.Checked = true;
							txtCashPayment.Text = Conversions.ToString(num);
							throw new Exception("Gift Card balance is 0");
						}
						if (text.ToString().Contains("Expire"))
						{
							ModUtlGlobalFunctions.EndProgressBar();
							txtScanCard.Text = string.Empty;
							rdoFixedDen.Checked = true;
							txtCashPayment.Text = Conversions.ToString(num);
							throw new Exception("This card has been expired");
						}
					}
					DataRow dataRow10 = new DALReports().ReturnDataRow("Select isnull(Sum(isnull(Top_up_Amt,0)),0),isnull(isActive,0)  from tblgiftcardledger inner join tbldefcards on tbldefcards.id=tblgiftcardLedger.cardID where cardID=" + Conversions.ToString(GiftCardID) + " and isnull(CardExpiryDate,getdate()) >=Getdate()  Group by isActive ");
					if (dataRow10 != null)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow10[1], true, TextCompare: false))
						{
							ModUtlGlobalFunctions.EndProgressBar();
							txtScanCard.Text = string.Empty;
							rdoFixedDen.Checked = true;
							txtCashPayment.Text = Conversions.ToString(num);
							throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgDeactivatedCards"));
						}
						Math.Round(Conversion.Val(txtBillAmount.Text.Replace(",", "")) - (Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtCreditCardPayment.Text.ToString().Replace(",", "")) + Conversion.Val(txtGftCardPay.Text.ToString().Replace(",", "")) - Conversion.Val(TextBox8.Text.ToString().Replace(",", ""))), global::Utility.Utility.gintAmountRound);
						TextBox textBox3 = txtCardBalance;
						Type typeFromHandle3 = typeof(Math);
						object[] array5 = new object[2];
						object[] array8 = array5;
						DataRow dataRow7 = dataRow10;
						DataRow dataRow11 = dataRow7;
						int columnIndex = 0;
						array8[0] = RuntimeHelpers.GetObjectValue(dataRow11[columnIndex]);
						array5[1] = global::Utility.Utility.gintAmountRound;
						object[] array3 = array5;
						object[] arguments3 = array3;
						bool[] array6 = new bool[2] { true, true };
						object obj4 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array6);
						if (array6[0])
						{
							dataRow7[columnIndex] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array6[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						textBox3.Text = Conversions.ToString(obj4);
					}
					else
					{
						DataRow dataRow12 = new DALReports().ReturnDataRow("Select isnull(isActive,0)  from tbldefcards where ID=" + Conversions.ToString(GiftCardID) + " ");
						if (dataRow12 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow12[0], true, TextCompare: false))
						{
							ModUtlGlobalFunctions.EndProgressBar();
							txtScanCard.Text = string.Empty;
							rdoFixedDen.Checked = true;
							txtCashPayment.Text = Conversions.ToString(num);
							throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgDeactivatedCards"));
						}
						txtCardBalance.Text = Conversions.ToString(Math.Round(0m, global::Utility.Utility.gintAmountRound));
					}
				}
				else
				{
					double giftCardBlnc;
					try
					{
						Service service = new Service();
						giftCardBlnc = service.GetGiftCardBlnc(CardId);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.EndProgressBar();
						txtScanCard.Text = "";
						if (ex2.Message.Contains("This card has been expired"))
						{
							throw new Exception("This card has been expired");
						}
						if (ex2.Message.Contains("This card has been deactivated"))
						{
							throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgDeactivatedCards"));
						}
						throw new Exception("Link with server is down. Following could be the reasons:\r\n\r\n1. Internet connection is not working properly\r\n2. Web service path is not valid");
					}
					if (giftCardBlnc <= 0.0)
					{
						txtCardBalance.Text = Conversions.ToString(0);
					}
					else
					{
						txtCardBalance.Text = Conversions.ToString(Math.Round(giftCardBlnc, global::Utility.Utility.gintAmountRound));
					}
				}
			}
			ModUtlGlobalFunctions.EndProgressBar();
			txtNetBlnc.Text = Conversions.ToString(Math.Round(decimal.Add(Conversions.ToDecimal(txtCardBalance.Text), Conversions.ToDecimal(txtAmount.Text)), global::Utility.Utility.gintAmountRound));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
			{
				GiftCardNoString = txtScanCard.Text;
				GiftCardBlnc = new decimal(Conversion.Val(txtCardBalance.Text));
				DataTable dataTable2 = (DataTable)GridEX1.DataSource;
				DataRow[] array9 = default(DataRow[]);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					array9 = dataTable2.Select("[GftCardID] = " + Conversions.ToString(GiftCardID));
				}
				if (array9 != null && array9.Length > 0 && array9[0][0] != string.Empty)
				{
					txtScanCard.Text = string.Empty;
					throw new Exception("This card has already been scanned.");
				}
				DataRow dataRow13 = dataTable2.NewRow();
				dataRow13["Card No."] = GiftCardNoString;
				if (rdoFixedDen.Checked)
				{
					dataRow13["Denomination"] = "Fixed";
				}
				else
				{
					dataRow13["Denomination"] = "Open";
				}
				dataRow13["Available Balance"] = GiftCardBlnc;
				txtScanCard.Text = string.Empty;
				decimal value = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[4], AggregateFunction.Sum))));
				decimal num2 = 0m;
				if (Convert.ToDouble(GiftCardBlnc) >= Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value))
				{
					num2 = new decimal(Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value));
				}
				else if (Convert.ToDouble(GiftCardBlnc) < Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value))
				{
					num2 = GiftCardBlnc;
				}
				num2 = 0m;
				dataRow13["Top-up Amount"] = RuntimeHelpers.GetObjectValue(dataRow6["amount"]);
				dataRow13["Net Balance"] = GiftCardBlnc;
				dataRow13["Net Balance Temp"] = GiftCardBlnc;
				if (rdoFixedDen.Checked)
				{
					dataRow13["Net Balance"] = RuntimeHelpers.GetObjectValue(dataRow6["amount"]);
					dataRow13["Net Balance Temp"] = RuntimeHelpers.GetObjectValue(dataRow6["amount"]);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0)
				{
					dataRow13["Top-up Amount"] = topUpAmount;
				}
				dataRow13["GftCardID"] = GiftCardID;
				dataRow13["GftCardNo"] = GiftCardNo;
				dataTable2.Rows.Add(dataRow13);
				GridEX1.DataSource = null;
				GridEX1.DataSource = dataTable2;
				GridEX1.RetrieveStructure();
				ApplyTopUpGridSettings();
				txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[3], AggregateFunction.Sum))));
				decimal num3 = new decimal(Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[3], AggregateFunction.Sum))));
				GridEX1_CellUpdated(null, null);
				CalculateTotal();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Redeem", TextCompare: false) == 0)
			{
				GiftCardNoString = txtScanCard.Text;
				GiftCardBlnc = new decimal(Conversion.Val(txtCardBalance.Text));
				DataTable dataTable3 = (DataTable)GridEX1.DataSource;
				DataRow[] array10 = default(DataRow[]);
				if (dataTable3 != null && dataTable3.Rows.Count > 0)
				{
					array10 = dataTable3.Select("[GftCardID] = " + Conversions.ToString(GiftCardID));
				}
				if (array10 != null && array10.Length > 0 && array10[0][0] != string.Empty)
				{
					txtScanCard.Text = string.Empty;
					throw new Exception("This card has already been scanned.");
				}
				DataRow dataRow14 = dataTable3.NewRow();
				dataRow14["Card No."] = GiftCardNoString;
				dataRow14["Available Balance"] = GiftCardBlnc;
				txtScanCard.Text = string.Empty;
				decimal value2 = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				decimal num4 = 0m;
				if (Convert.ToDouble(GiftCardBlnc) >= Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value2))
				{
					num4 = new decimal(Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value2));
				}
				else if (Convert.ToDouble(GiftCardBlnc) < Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Convert.ToDouble(value2))
				{
					num4 = GiftCardBlnc;
				}
				dataRow14["Amount"] = num4;
				dataRow14["GftCardID"] = GiftCardID;
				dataRow14["GftCardNo"] = GiftCardNo;
				dataTable3.Rows.Add(dataRow14);
				txtGftCardPay.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				GridEX1.DataSource = null;
				GridEX1.DataSource = dataTable3;
				GridEX1.RetrieveStructure();
				ApplyGftCardGridSettings();
				txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				if (!isAmountColumneditable && Versioned.IsNumeric(txtCashPayment.Text))
				{
					double num5 = Convert.ToDouble(txtCashPayment.Text);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedAccountName, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedMachineName, "PaySys (Malaysia)", TextCompare: false) == 0))
					{
						DataTable dataTable4 = new DataTable();
						if (grdCashTenders.DataSource != null)
						{
							dataTable4 = grdCashTenders.DataSource as DataTable;
							foreach (DataRow row in dataTable4.Rows)
							{
								string left = Conversions.ToString(row["Credit Card"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, IntegeratedAccountName, TextCompare: false) == 0)
								{
									double num6 = Conversions.ToDouble(row["Amount"]);
									double num7 = num5;
									if (num7 > 0.0)
									{
										row["Amount"] = num7;
									}
									else
									{
										row["Amount"] = 0.0;
									}
								}
							}
							txtCashPayment.Text = Conversions.ToString(0);
						}
						grdCashTenders.DataSource = dataTable4;
						isAmountColumneditable = false;
					}
				}
				decimal num8 = new decimal(Conversion.Val(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				CalculateTotal();
			}
			if (txtScanCard.Text.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) == 0)
			{
				btnPrint.Enabled = true;
			}
			CalculateTotal();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtScanCard_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (_ScanCardSecurityFlag)
		{
			e.Handled = false;
			if (!((Strings.Asc(e.KeyChar) >= 45) | ((Strings.Asc(e.KeyChar) >= 97) & (Strings.Asc(e.KeyChar) <= 122)) | ((Strings.Asc(e.KeyChar) >= 64) & (Strings.Asc(e.KeyChar) <= 90))) && !(((Strings.Asc(e.KeyChar) >= 47) & (Strings.Asc(e.KeyChar) <= 58)) | (Strings.Asc(e.KeyChar) <= 8)))
			{
				e.KeyChar = '\0';
			}
		}
		else
		{
			e.Handled = true;
		}
	}

	private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-') & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) != 0))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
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

	private void txtAmount_Leave(object sender, EventArgs e)
	{
		try
		{
			txtAmount.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtAmount.Text), global::Utility.Utility.gintAmountRound));
			txtNetBlnc.Text = Conversions.ToString(Conversions.ToDouble(txtCardBalance.Text) + Conversions.ToDouble(txtAmount.Text));
			txtCashPayment.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtAmount.Text), global::Utility.Utility.gintAmountRound));
			CalculateTotal();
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
		checked
		{
			try
			{
				ReportDocument reportDocument = new ReportDocument();
				InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
				bool flag = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnExport"] == null, false, true));
				bool flag2 = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnPrint"] == null, false, true));
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				string text = ConfigurationManager.AppSettings["StrUserName"];
				string text2 = ConfigurationManager.AppSettings["StrPassword"];
				string text3 = ConfigurationManager.AppSettings["StrDBServerName"];
				string text4 = ConfigurationManager.AppSettings["StrDBName"];
				string text5 = ConfigurationManager.AppSettings["ReportPath"];
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtScanCard.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtScanCard.Text, "0", TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgScanGiftCard"));
					return;
				}
				bool flag3 = false;
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
				{
					flag3 = true;
				}
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
				DataRow dataRow = new DALReports().ReturnDataRow("select top 1 id,cardID,sale_date,Top_up_Amt,isnull(Cash_Amount,0) as Cash_Amt,isnull(Card_Amt,0) as Card_amt,CardExpiryDate from tblGiftCardLedger where cardID=" + Conversions.ToString(GiftCardID) + " and sale_shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and top_up_Amt > 0 order by sale_date desc");
				if (dataRow == null)
				{
					return;
				}
				new SaleAndReturnDAL().TempTableForGiftCardTopUp(dataRow, txtScanCard.Text);
				Hashtable hashtable = new Hashtable();
				hashtable.Add("ReportPath", "\\Gift Card Reports\\rptGiftCardReceipt.rpt");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowInvoiceHeader").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Print_Shop_Name_On_Invoice").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						hashtable.Add("@StrCompanyName", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
					}
					else
					{
						hashtable.Add("@StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
					}
				}
				else
				{
					hashtable.Add("@StrCompanyName", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
				}
				hashtable.Add("@StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("@AmountRound", global::Utility.Utility.gintAmountRound);
				hashtable.Add("@IsDup", true);
				hashtable.Add("PrintRights", true);
				hashtable.Add("ExportRights", true);
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				if (flag3)
				{
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
					Close();
					return;
				}
				string cON_STR = SQLHelper.CON_STR;
				if (cON_STR.Contains("Password"))
				{
					text = ConfigurationManager.AppSettings["StrUserName"];
					text2 = ConfigurationManager.AppSettings["StrPassword"];
					if (!text.Contains("sa"))
					{
						text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
					}
					if (!text2.Contains("lumensoft"))
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
					}
				}
				text5 = ModUtlVariables.gstrReportPath;
				ConnectionInfo connectionInfo = new ConnectionInfo();
				reportDocument.Load(ModUtlVariables.gstrReportPath + Conversions.ToString(hashtable["ReportPath"]));
				reportDocument.DataSourceConnections[0].SetConnection(text3, text4, useIntegratedSecurity: true);
				if (cON_STR.Contains("Password"))
				{
					reportDocument.DataSourceConnections[0].SetLogon(text, text2);
				}
				if (hashtable["DataTable"] != null)
				{
					reportDocument.SetDataSource(global::Utility.Utility.gReportDataTable);
				}
				ConnectionInfo connectionInfo2 = connectionInfo;
				if (cON_STR.Contains("Password"))
				{
					connectionInfo2.UserID = text;
					connectionInfo2.Password = text2;
				}
				connectionInfo2.ServerName = text3;
				connectionInfo2.DatabaseName = text4;
				connectionInfo2 = null;
				if (!cON_STR.Contains("Password"))
				{
					connectionInfo.IntegratedSecurity = true;
				}
				Database database = reportDocument.Database;
				Tables tables = database.Tables;
				foreach (Table item in tables)
				{
					TableLogOnInfo logOnInfo = item.LogOnInfo;
					logOnInfo.ConnectionInfo = connectionInfo;
					item.ApplyLogOnInfo(logOnInfo);
				}
				ParameterValues parameterValues = new ParameterValues();
				ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
				foreach (object key in hashtable.Keys)
				{
					string text6 = Conversions.ToString(key);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ReportPath", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ExportRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "PrintRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "DataTable", TextCompare: false) != 0))
					{
						parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(hashtable[text6]);
						ParameterFieldDefinitions parameterFields = reportDocument.DataDefinition.ParameterFields;
						ParameterFieldDefinition parameterFieldDefinition = parameterFields[text6];
						parameterValues.Add(parameterDiscreteValue);
						parameterFieldDefinition.ApplyCurrentValues(parameterValues);
					}
				}
				PageMargins margin = default(PageMargins);
				DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
				if (dataTable != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["InvoicePrinterName"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						margin.topMargin = Conversions.ToInteger(dataTable.Rows[0]["TopMargin"]);
						margin.bottomMargin = Conversions.ToInteger(dataTable.Rows[0]["BottomMargin"]);
						margin.leftMargin = Conversions.ToInteger(dataTable.Rows[0]["LeftMargin"]);
						margin.rightMargin = Conversions.ToInteger(dataTable.Rows[0]["RightMargin"]);
						reportDocument.PrintOptions.ApplyPageMargins(margin);
						reportDocument.PrintOptions.PrinterName = dataTable.Rows[0]["InvoicePrinterName"].ToString();
						PrinterSettings printerSettings = new PrinterSettings();
						printerSettings.PrinterName = dataTable.Rows[0]["InvoicePrinterName"].ToString();
						printerSettings.Collate = false;
						reportDocument.PrintToPrinter(printerSettings, new PageSettings(), reformatReportPageSettings: false);
					}
					else
					{
						margin.bottomMargin = Conversions.ToInteger(dataTable.Rows[0]["BottomMargin"]);
						margin.leftMargin = Conversions.ToInteger(dataTable.Rows[0]["LeftMargin"]);
						margin.rightMargin = Conversions.ToInteger(dataTable.Rows[0]["RightMargin"]);
						reportDocument.PrintOptions.ApplyPageMargins(margin);
						reportDocument.PrintToPrinter((int)Math.Round(Conversion.Val("")), collated: false, 1, 1);
					}
				}
				else
				{
					reportDocument.PrintToPrinter((int)Math.Round(Conversion.Val("")), collated: false, 1, 1);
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

	private bool AddMobiePayments(string MobilePaymentOption)
	{
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableMobilePayments").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MobilePaymentOption, "FonePay", TextCompare: false) == 0)
				{
					DataRow dataRow = new DALReports().ReturnDataRow("select isnull(merchantId,0) as MerchantId, isnull(Passcode,'') as Passcode from tblcomputerlist where pos_code='" + ModUtlVariables.gObjUserInfo.POSCode + "'");
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow["MerchantId"], 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MobilePaymentMode"), "FonePay", TextCompare: false) == 0)))
					{
						frmMobilePayment frmMobilePayment2 = new frmMobilePayment();
						frmMobilePayment2.MerchantId = Conversions.ToString(dataRow["MerchantId"]);
						frmMobilePayment2.Passcode = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataRow["Passcode"]), "f");
						frmMobilePayment2.ShowDialog();
						if (string.IsNullOrEmpty(frmMobilePayment2.TransactionId))
						{
							result = false;
							return result;
						}
						dtMobilePayment = new DataTable();
						dtMobilePayment.Columns.Add("TransactionId");
						dtMobilePayment.Columns.Add("Vendor");
						dtMobilePayment.Columns.Add("IsManual");
						DataRow dataRow2 = dtMobilePayment.NewRow();
						dataRow2["TransactionId"] = frmMobilePayment2.TransactionId;
						dataRow2["Vendor"] = "FonePay";
						dataRow2["IsManual"] = frmMobilePayment2.IsManual;
						dtMobilePayment.Rows.Add(dataRow2);
						result = true;
						return result;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MobilePaymentOption, "543Pay", TextCompare: false) == 0)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MobilePaymentMode"), "543Pay", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) != 0) ? true : false)
					{
						frmPaymentThrough543Pay frmPaymentThrough543Pay2 = new frmPaymentThrough543Pay();
						frmPaymentThrough543Pay2.TransAmount = trans543Pay;
						frmPaymentThrough543Pay2.isAllowReversePayment = false;
						frmPaymentThrough543Pay2.ShowDialog();
						if (string.IsNullOrEmpty(frmPaymentThrough543Pay2.PaymentID))
						{
							result = false;
							return result;
						}
						PaymentID = frmPaymentThrough543Pay2.PaymentID;
						RespCode = frmPaymentThrough543Pay2.ResponseCode;
						RespMessage = frmPaymentThrough543Pay2.ResponseMessage;
						ReferenceNum = frmPaymentThrough543Pay2.RefNo;
						mobileNum = frmPaymentThrough543Pay2.mobileNum;
						dtMobilePayment = new DataTable();
						dtMobilePayment.Columns.Add("PaymentId");
						dtMobilePayment.Columns.Add("ResponseCode");
						dtMobilePayment.Columns.Add("ResponseMessage");
						dtMobilePayment.Columns.Add("ReferenceNum");
						DataRow dataRow3 = dtMobilePayment.NewRow();
						dataRow3["PaymentId"] = frmPaymentThrough543Pay2.PaymentID;
						dataRow3["ResponseCode"] = frmPaymentThrough543Pay2.ResponseCode;
						dataRow3["ResponseMessage"] = frmPaymentThrough543Pay2.ResponseMessage;
						dataRow3["ReferenceNum"] = frmPaymentThrough543Pay2.RefNo;
						dtMobilePayment.Rows.Add(dataRow3);
						result = true;
						return result;
					}
					result = true;
					return result;
				}
				goto IL_0412;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MobilePaymentOption, "AlifShop", TextCompare: false) != 0)
			{
				result = true;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableAlifIntegration").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AlifApiUrl").ToUpper(), "", TextCompare: false) != 0)
				{
					AlifPayIntegration = true;
					goto IL_0412;
				}
				ModUtlGlobalFunctions.ShowInformationMessage("AlifShop API URL is required");
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Not integrated for AlifShop");
			}
			goto end_IL_0002;
			IL_0412:
			result = true;
			return result;
			end_IL_0002:;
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

	private void LinkLabel1_Click(object sender, EventArgs e)
	{
		try
		{
			btnGiftCardManual.Visible = false;
			TextBox textBox = txtScanCard;
			System.Drawing.Size size = new System.Drawing.Size(522, 33);
			textBox.Size = size;
			Point point = Location;
			if (point.Y != 3)
			{
				LocY = Location.Y;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LinkLabel1.Text, "Show Gift Card", TextCompare: false) == 0)
			{
				GroupBox2.Visible = true;
				GroupBox9.Visible = true;
				Height = 790;
				point = (Location = new Point(Location.X, 3));
				LinkLabel1.Text = "Hide Gift Card";
				RadioButtonToSearchByPhoneNoGiftCard.Visible = true;
				SearchManualGiftCard.Visible = false;
				RadioButtonScanGiftCard.Enabled = true;
				RadioButtonScanGiftCard.Checked = true;
				if (AllowManualGiftCardRedemption)
				{
					RadioButtonManualSearchGiftCard.Enabled = true;
					RadioButtonToSearchByPhoneNoGiftCard.Enabled = true;
					SearchManualGiftCard.Enabled = true;
				}
				else
				{
					RadioButtonManualSearchGiftCard.Enabled = false;
					RadioButtonToSearchByPhoneNoGiftCard.Enabled = false;
					SearchManualGiftCard.Enabled = false;
				}
				txtScanCard.Focus();
			}
			else
			{
				LinkLabel1.Text = "Show Gift Card";
				GroupBox2.Visible = false;
				GroupBox9.Visible = false;
				Height = 520;
				point = (Location = new Point(Location.X, Conversions.ToInteger(LocY)));
				grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Save", 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
				grdCashTenders.RetrieveStructure();
				ApplyGridSetting();
				txtCashPayment.Text = Conversions.ToString(Conversion.Val(txtBillAmount.Text.ToString().Replace(",", "")));
				txtScanCard.Text = string.Empty;
				txtCardBalance.Text = Conversions.ToString(0);
				txtCreditPayment.Text = Conversions.ToString(0);
				txtGftCardPay.Text = Conversions.ToString(0);
				CalculateTotal();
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

	private void txtGftCardPay_Leave(object sender, EventArgs e)
	{
		try
		{
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtScanCard_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		try
		{
			if (RadioButtonScanGiftCard.Checked)
			{
				bool flag = false;
				_ScanCardSecurityFlag = true;
				if (ScanCardSecurityTimer.Enabled)
				{
					ScanCardSecurityTimer.Enabled = false;
				}
				ScanCardSecurityTimer.Enabled = true;
				if (((e.Control && e.KeyCode == Keys.V) || (e.Control && e.KeyCode == Keys.C)) ? true : false)
				{
					_ScanCardSecurityFlag = false;
				}
				if ((e.KeyCode == Keys.Return) | (e.KeyCode == Keys.Tab))
				{
					ScanCardSecurityTimer.Enabled = false;
					_ScanCardSecurityTimeSpanned.Stop();
					_ScanCardSecurityTimeSpanned.Reset();
					flag = true;
					txtScanCard.Focus();
					_keyNo = 1;
				}
				if ((_keyNo == 2 && !flag) ? true : false)
				{
					_ScanCardSecurityTimeSpanned.Stop();
					_ScanCardSecurityTimeSpanned.Reset();
					_keyNo = 1;
				}
				if ((_keyNo == 1 && !flag) ? true : false)
				{
					_ScanCardSecurityTimeSpanned.Start();
					_keyNo = 2;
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

	private void ScanCardSecurityTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			if (_ScanCardSecurityTimeSpanned.ElapsedMilliseconds > _ScanCardSecurityTimeOut)
			{
				ScanCardSecurityTimer.Enabled = false;
				txtScanCard.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGftCardGridSettings()
	{
		try
		{
			DataTable dataTable = (DataTable)GridEX1.DataSource;
			if (dataTable != null)
			{
				GridEX1.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.TotalRow = InheritableBoolean.False;
				GridEX1.RecordNavigator = false;
				GridEX1.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				GridEX1.FilterMode = FilterMode.None;
				GridEX1.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GridEX1.RootTable.Columns[0].Width = 290;
				GridEX1.RootTable.Columns[1].Width = 180;
				GridEX1.RootTable.Columns[2].Width = 200;
				GridEX1.RootTable.Columns[0].EditType = EditType.NoEdit;
				GridEX1.RootTable.Columns[1].EditType = EditType.NoEdit;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0) & (Conversions.ToDouble(txtGftCardPay.Text) != 0.0))
				{
					GridEX1.RootTable.Columns[1].Visible = false;
					GridEX1.RootTable.Columns[2].EditType = EditType.NoEdit;
				}
				GridEX1.RootTable.Columns[3].Visible = false;
				GridEX1.RootTable.Columns[4].Visible = false;
				GridEX1.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				GridEX1.RootTable.RowHeight = 40;
				GridEX1.HeaderFormatStyle.FontSize = 13f;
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

	private void GridEX1_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GridEX1.GetValue(3))))
				{
					GridEX1.SetValue(3, 0);
					GridEX1.UpdateData();
				}
				GridEX1.SetValue(4, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(GridEX1.GetValue(7), GridEX1.GetValue(3)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GridEX1.GetValue(1), "Fixed", TextCompare: false))
				{
					GridEX1.SetValue(4, RuntimeHelpers.GetObjectValue(GridEX1.GetValue(3)));
				}
				GridEX1.UpdateData();
				txtAmount.Text = Conversions.ToString(GridEX1.GetTotal(GridEX1.RootTable.Columns[3], AggregateFunction.Sum));
				txtAmount.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtAmount.Text), global::Utility.Utility.gintAmountRound));
				txtNetBlnc.Text = Conversions.ToString(Conversions.ToDouble(txtCardBalance.Text) + Conversions.ToDouble(txtAmount.Text));
				txtCashPayment.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtAmount.Text), global::Utility.Utility.gintAmountRound));
				CalculateTotal();
				return;
			}
			GridEX1.UpdateData();
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GridEX1.GetValue(2))))
			{
				GridEX1.SetValue(2, 0);
				GridEX1.UpdateData();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(GridEX1.GetValue(2), GridEX1.GetValue(1), TextCompare: false))
			{
				GridEX1.SetValue(2, Math.Round(0m, global::Utility.Utility.gintAmountRound));
				GridEX1.UpdateData();
				txtGftCardPay.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
				CalculateTotal();
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidGftCardAmt"));
			}
			txtGftCardPay.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
			txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtBillAmount.Text.Replace(",", "")) - Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[2], AggregateFunction.Sum))));
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashPayment_TextChanged(object sender, EventArgs e)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (isAmountColumneditable)
		{
			return;
		}
		if (Versioned.IsNumeric(txtCashPayment.Text))
		{
			double num3 = Convert.ToDouble(txtCashPayment.Text);
			if (Versioned.IsNumeric(txtGftCardPay.Text))
			{
				num = Convert.ToDouble(txtGftCardPay.Text);
			}
			if (Versioned.IsNumeric(txtCreditPayment.Text))
			{
				num2 = Convert.ToDouble(txtCreditPayment.Text);
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedAccountName, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedMachineName, "PaySys (Malaysia)", TextCompare: false) == 0) & !ChkMachineConfig.Checked) || _SaleId > 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			if (grdCashTenders.DataSource != null)
			{
				dataTable = grdCashTenders.DataSource as DataTable;
				foreach (DataRow row in dataTable.Rows)
				{
					string left = Conversions.ToString(row["Credit Card"]);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, IntegeratedAccountName, TextCompare: false) == 0)
					{
						double num4 = Conversions.ToDouble(row["Amount"]);
						double num5 = Conversions.ToDouble(NetTotal) - num3 - num - num2;
						if (num5 > 0.0)
						{
							row["Amount"] = num5;
						}
						else
						{
							row["Amount"] = 0.0;
						}
					}
				}
			}
			grdCashTenders.DataSource = dataTable;
			isAmountColumneditable = false;
			return;
		}
		DataTable dataTable2 = new DataTable();
		if (grdCashTenders.DataSource == null)
		{
			return;
		}
		dataTable2 = grdCashTenders.DataSource as DataTable;
		foreach (DataRow row2 in dataTable2.Rows)
		{
			string left2 = Conversions.ToString(row2["Credit Card"]);
			if (Versioned.IsNumeric(txtGftCardPay.Text))
			{
				num = Convert.ToDouble(txtGftCardPay.Text);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, IntegeratedAccountName, TextCompare: false) == 0)
			{
				row2["Amount"] = Conversions.ToDouble(NetTotal) - num;
			}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtScanCard", TextCompare: false) == 0)
			{
				txtScanCard.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtAmount", TextCompare: false) == 0)
			{
				txtAmount.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCashPayment", TextCompare: false) == 0)
			{
				txtCashPayment.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCreditPayment", TextCompare: false) == 0)
			{
				txtCreditPayment.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtGftCardPay", TextCompare: false) == 0)
			{
				txtGftCardPay.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtPhnNo", TextCompare: false) == 0)
			{
				txtPhnNo.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "TextBoxForCustomerNameGiftCard", TextCompare: false) == 0)
			{
				TextBoxForCustomerNameGiftCard.Focus();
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

	private void txtScanCard_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtScanCard";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtAmount_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtAmount";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashPayment_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCashPayment";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditPayment_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCreditPayment";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtGftCardPay_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtGftCardPay";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPhnNo_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtPhnNo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TextBoxForCustomerNameGiftCard_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "TextBoxForCustomerNameGiftCard";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditPayment_TextChanged(object sender, EventArgs e)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (isAmountColumneditable || !Versioned.IsNumeric(txtCashPayment.Text))
		{
			return;
		}
		double num3 = Convert.ToDouble(txtCashPayment.Text);
		if (Versioned.IsNumeric(txtGftCardPay.Text))
		{
			num = Convert.ToDouble(txtGftCardPay.Text);
		}
		if (Versioned.IsNumeric(txtCreditPayment.Text))
		{
			num2 = Convert.ToDouble(txtCreditPayment.Text);
		}
		if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedAccountName, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IntegeratedMachineName, "PaySys (Malaysia)", TextCompare: false) == 0) & !ChkMachineConfig.Checked))
		{
			return;
		}
		DataTable dataTable = new DataTable();
		if (grdCashTenders.DataSource != null)
		{
			dataTable = grdCashTenders.DataSource as DataTable;
			foreach (DataRow row in dataTable.Rows)
			{
				string left = Conversions.ToString(row["Credit Card"]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, IntegeratedAccountName, TextCompare: false) == 0)
				{
					double num4 = Conversions.ToDouble(row["Amount"]);
					double num5 = Conversions.ToDouble(NetTotal) - num3 - num - num2;
					if (num5 > 0.0)
					{
						row["Amount"] = num5;
					}
					else
					{
						row["Amount"] = 0.0;
					}
				}
			}
		}
		grdCashTenders.DataSource = dataTable;
		isAmountColumneditable = false;
	}

	private void txtCashPayment_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, string.Empty, TextCompare: false) != 0 && e.KeyCode == Keys.Return)
			{
				btnSave.Focus();
				btnSave_Click(this, null);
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

	private void chkCurrency_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (chkCurrency.Checked)
			{
				CurrencyPanel.Visible = true;
				Panel currencyPanel = CurrencyPanel;
				int num = Label2.Location.X;
				Point point = Label2.Location;
				Point location = new Point(num, point.Y - 5);
				currencyPanel.Location = location;
				CurrencyPanel.BringToFront();
				txtCashPayment.Visible = false;
				Label2.Visible = false;
				point = (grdCashTenders.Location = new Point(grdCashTenders.Location.X, CurrencyPanel.Location.Y + CurrencyPanel.Height + 20));
				point = (LblCurrencyChange.Location = new Point(lblCurrency.Location.X, lblCurrency.Location.Y + lblCurrency.Height + 10));
				Panel currencyPanel2 = CurrencyPanel;
				System.Drawing.Size size = new System.Drawing.Size(390, 55);
				currencyPanel2.Size = size;
				GroupBox groupBox = GroupBox1;
				size = new System.Drawing.Size(685, 185);
				groupBox.Size = size;
				TextBox textBox = txtDenomination;
				size = new System.Drawing.Size(60, 33);
				textBox.Size = size;
				ComboBox cmbCurrency = CmbCurrency;
				size = new System.Drawing.Size(140, 33);
				cmbCurrency.Size = size;
				if (!IsFirstTimeLoad)
				{
					txtCashPayment.Text = Conversions.ToString(0);
					CalculateTotal();
				}
			}
			else
			{
				ResetCurrencyValue();
				txtDenomination.Text = Conversions.ToString(1);
				CmbCurrency.SelectedIndex = 0;
				CurrencyPanel.Visible = false;
				txtCashPayment.Visible = true;
				Label2.Visible = true;
				GroupBox groupBox2 = GroupBox1;
				System.Drawing.Size size = new System.Drawing.Size(685, 161);
				groupBox2.Size = size;
				GridEX gridEX = grdCashTenders;
				Point point = new Point(grdCashTenders.Location.X, Label2.Location.Y + Label2.Height + 15);
				gridEX.Location = point;
				CalculateTotal();
			}
		}
	}

	private void txtDenomination_Leave(object sender, EventArgs e)
	{
		txtDenomination.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDenomination.Text, "", TextCompare: false) == 0, 1, txtDenomination.Text));
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(CmbCurrency.SelectedValue, 0, TextCompare: false))
		{
			string text = "" + txtDenomination.Text + " " + CmbCurrency.Text + " are equal to " + Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate) + " local currency.";
			LblCurrencyChange.Text = text;
			txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate);
			CalculateTotal();
		}
		else
		{
			LblCurrencyChange.Text = "";
		}
	}

	private void CmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(CmbCurrency.SelectedValue, 0, TextCompare: false))
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblcurrencyrates where currency_id = ", CmbCurrency.SelectedValue), " and End_date is null"));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				CurrentCurrencyRate = Conversions.ToDouble(dataRow["Exchange_Rate"]);
				string text = "" + txtDenomination.Text + " " + CmbCurrency.Text + " are equal to " + Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate) + " local currency.";
				LblCurrencyChange.Text = text;
				txtCashPayment.Text = Conversions.ToString(Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate);
				CalculateTotal();
			}
			else
			{
				LblCurrencyChange.Text = "";
				ResetCurrencyValue();
			}
		}
		else
		{
			LblCurrencyChange.Text = "";
			ResetCurrencyValue();
		}
	}

	private void txtDenomination_Click(object sender, EventArgs e)
	{
		txtDenomination.SelectAll();
	}

	public void ResetCurrencyValue()
	{
		try
		{
			txtDenomination.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDenomination.Text, "", TextCompare: false) == 0, 1, txtDenomination.Text));
			TextBox1.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox1.Text, "", TextCompare: false) == 0, 0, TextBox1.Text), Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate));
			TextBox8.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox8.Text, "", TextCompare: false) == 0, 0, TextBox8.Text), Conversions.ToDouble(txtDenomination.Text) * CurrentCurrencyRate));
			txtCashPayment.Text = Conversions.ToString(0);
			CurrentCurrencyRate = 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGiftCardManual_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				dataTable = new SaleAndReturnDAL().GetUnSoldGiftCard();
			}
			else
			{
				Service service = new Service();
				dataTable = service.GetUnSoldGiftCard();
			}
			if (dataTable != null)
			{
				if (dataTable.Rows.Count != 0)
				{
					if ((object)dataTable.Rows[0]["Card_no"].ToString() != string.Empty)
					{
						txtScanCard.Text = Conversions.ToString(dataTable.Rows[0]["Card_no"]);
						GiftCardData(txtScanCard.Text);
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage("No card available");
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("No card available");
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage("No card available");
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

	public void FetchCreditCardInfo()
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new CreditCardDAL().GetAllCardType();
			foreach (DataRow row in dataTable.Rows)
			{
				string text = row[3].ToString();
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
			grdCashTenders.RootTable.Columns["Ref No"].HasValueList = true;
			grdCashTenders.RootTable.Columns["Ref No"].ValueList.PopulateValueList(filterDataFromDataTable, "CboID", "ENGL_US");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPaymetOptions_FormClosing(object sender, FormClosingEventArgs e)
	{
		ChkMachineConfig.Checked = false;
	}

	private void ChkMachineConfig_CheckedChanged(object sender, EventArgs e)
	{
		if (ChkMachineConfig.Checked)
		{
			grdCashTenders.RootTable.Columns["Amount"].EditType = EditType.TextBox;
			DataTable dataTable = new DataTable();
			if (grdCashTenders.DataSource != null)
			{
				dataTable = grdCashTenders.DataSource as DataTable;
				foreach (DataRow row in dataTable.Rows)
				{
					row["Amount"] = 0;
				}
			}
			grdCashTenders.DataSource = dataTable;
			txtCashPayment.Text = Conversions.ToString(0);
			txtCreditPayment.Text = Conversions.ToString(0);
			TextBox1.Text = Conversions.ToString(0);
		}
		else
		{
			grdCashTenders.RootTable.Columns["Amount"].EditType = EditType.NoEdit;
		}
	}

	public void ApplyTopUpGridSettings()
	{
		try
		{
			DataTable dataTable = (DataTable)GridEX1.DataSource;
			if (dataTable != null)
			{
				GridEX1.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				GridEX1.FilterMode = FilterMode.None;
				GridEX1.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GridEX1.RootTable.Columns[0].Width = 140;
				GridEX1.RootTable.Columns[1].Width = 115;
				GridEX1.RootTable.Columns[2].Width = 130;
				GridEX1.RootTable.Columns[3].Width = 130;
				GridEX1.RootTable.Columns[4].Width = 130;
				GridEX1.RootTable.Columns[0].EditType = EditType.NoEdit;
				GridEX1.RootTable.Columns[1].EditType = EditType.NoEdit;
				GridEX1.RootTable.Columns[2].EditType = EditType.NoEdit;
				GridEX1.RootTable.Columns[4].EditType = EditType.NoEdit;
				GridEX1.RootTable.Columns[5].Visible = false;
				GridEX1.RootTable.Columns[6].Visible = false;
				GridEX1.RootTable.Columns[7].Visible = false;
				GridEX1.Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0);
				GridEX1.RootTable.RowHeight = 40;
				GridEX1.HeaderFormatStyle.FontSize = 11f;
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

	private void GridEX1_KeyUp(object sender, KeyEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) != 0)
		{
			return;
		}
		GridEXRow currentRow = GridEX1.CurrentRow;
		GridEXColumn currentColumn = GridEX1.CurrentColumn;
		if (e.KeyCode != Keys.Tab)
		{
			if ((currentColumn.Index == 3 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(currentRow.Cells[1].Value, "Fixed", TextCompare: false)) ? true : false)
			{
				currentRow.Cells[3].Value = RuntimeHelpers.GetObjectValue(currentRow.Cells[3].Value);
				GridEX1_CellUpdated(null, null);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0)
			{
				currentRow.Cells[3].Value = RuntimeHelpers.GetObjectValue(currentRow.Cells[3].Value);
			}
		}
	}

	private void GridEX1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GiftCardStatus, "Sale", TextCompare: false) == 0)
		{
			GridEXRow currentRow = GridEX1.CurrentRow;
			GridEXColumn currentColumn = GridEX1.CurrentColumn;
			if ((currentColumn.Index == 3 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(currentRow.Cells[1].Value, "Fixed", TextCompare: false)) ? true : false)
			{
				currentRow.Cells[currentColumn].Value = RuntimeHelpers.GetObjectValue(currentRow.Cells[currentColumn].Value);
				GridEX1_CellUpdated(null, null);
				e.Handled = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(topUpAmount, string.Empty, TextCompare: false) != 0)
			{
				currentRow.Cells[currentColumn].Value = RuntimeHelpers.GetObjectValue(currentRow.Cells[currentColumn].Value);
				e.Handled = true;
			}
		}
	}

	private void SearchManualGiftCard_Click(object sender, EventArgs e)
	{
		GiftCardData(txtScanCard.Text);
	}

	private void RadioButtonScanGiftCard_CheckedChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), "Phone No", TextCompare: false) || (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), "Manual", TextCompare: false) ? true : false))
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), "Phone No", TextCompare: false))
			{
				Label7.Text = "Phone No";
			}
			else
			{
				Label7.Text = "Card";
			}
			SearchManualGiftCard.Visible = true;
		}
		else
		{
			Label7.Text = "Card";
			SearchManualGiftCard.Visible = false;
		}
	}
}
